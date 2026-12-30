using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace Bytech.Web.Content;

/// <summary>A file in the code window on the portfolio.</summary>
public sealed record CodeFile(string Id, string Title, string Path, string Code);

/// <summary>
/// The code that visitors to the portfolio can read without leaving the page. It is a copy from
/// 30 December 2026, not the live files: host and account names are replaced, and comments that
/// point to the repository are shortened. When the copy is renewed, change the date in
/// PortfolioText.CodeNote as well.
/// </summary>
public static partial class PipelineCode
{
    public static IReadOnlyList<CodeFile> Files { get; } =
    [
        new("build", "Build and release", "workflows/docker-publish.yml",
            """
            name: Build, stage and promote

            # Build once, promote the same image:
            #   push to main -> image tagged :staging -> Keel rolls it out on subdomain.bytech.se
            #   approve the "production" environment -> :production is pointed at that same image
            #   -> Keel rolls it out on bytech.se
            on:
              push:
                branches: [main]
              workflow_dispatch:

            env:
              # Change if the Docker Hub repository name differs from the GitHub repo name
              IMAGE_NAME: ${{ secrets.DOCKERHUB_USERNAME }}/bytech

            jobs:
              build:
                # Native arm64 runner, so no emulation is needed
                runs-on: ubuntu-24.04-arm
                outputs:
                  digest: ${{ steps.push.outputs.digest }}
                steps:
                  - uses: actions/checkout@v4

                  - uses: docker/setup-buildx-action@v3

                  - uses: docker/login-action@v3
                    with:
                      username: ${{ secrets.DOCKERHUB_USERNAME }}
                      password: ${{ secrets.DOCKERHUB_TOKEN }}

                  - id: meta
                    uses: docker/metadata-action@v5
                    with:
                      images: ${{ env.IMAGE_NAME }}
                      # :staging moves with main; sha-<commit> stays put and is what rollback uses
                      tags: |
                        type=raw,value=staging,enable={{is_default_branch}}
                        type=sha,format=short

                  - id: push
                    uses: docker/build-push-action@v6
                    with:
                      context: .
                      platforms: linux/arm64
                      push: true
                      tags: ${{ steps.meta.outputs.tags }}
                      labels: ${{ steps.meta.outputs.labels }}
                      cache-from: type=gha
                      cache-to: type=gha,mode=max

              promote:
                needs: build
                # Only images built from main can reach production
                if: github.ref == 'refs/heads/main'
                runs-on: ubuntu-latest
                # Waits for approval by a required reviewer (Settings -> Environments -> production)
                environment: production
                # A newer run replaces an older one that is still waiting for approval, so an old
                # image cannot be approved by mistake after a newer one
                concurrency:
                  group: promote-production
                  cancel-in-progress: true
                steps:
                  - uses: docker/setup-buildx-action@v3

                  - uses: docker/login-action@v3
                    with:
                      username: ${{ secrets.DOCKERHUB_USERNAME }}
                      password: ${{ secrets.DOCKERHUB_TOKEN }}

                  # Retags inside the registry by digest: no rebuild, and :production gets exactly the
                  # image this run built, even if :staging has moved on since
                  - name: Point production at the image built in this run
                    env:
                      DIGEST: ${{ needs.build.outputs.digest }}
                    run: docker buildx imagetools create --tag "$IMAGE_NAME:production" "$IMAGE_NAME@$DIGEST"
            """),
        new("rollback", "Rollback", "workflows/rollback.yml",
            """
            name: Roll back production

            # Points :production at an image that was built earlier. Every build is kept on Docker Hub
            # as sha-<short commit>, so any earlier version can be put back without a rebuild.
            on:
              workflow_dispatch:
                inputs:
                  tag:
                    description: "Tag to point production at, for example sha-c17e8a7"
                    required: true
                    type: string

            env:
              # Change if the Docker Hub repository name differs from the GitHub repo name
              IMAGE_NAME: ${{ secrets.DOCKERHUB_USERNAME }}/bytech

            jobs:
              rollback:
                runs-on: ubuntu-latest
                # Same approval as a normal promotion
                environment: production
                steps:
                  - uses: docker/setup-buildx-action@v3

                  - uses: docker/login-action@v3
                    with:
                      username: ${{ secrets.DOCKERHUB_USERNAME }}
                      password: ${{ secrets.DOCKERHUB_TOKEN }}

                  - name: Point production at the chosen tag
                    env:
                      SOURCE_TAG: ${{ inputs.tag }}
                    run: docker buildx imagetools create --tag "$IMAGE_NAME:production" "$IMAGE_NAME:$SOURCE_TAG"
            """),
        new("image", "Container image", "Dockerfile",
            """
            # Build stage runs on the build platform (arm64 in the GitHub workflow)
            FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
            WORKDIR /src

            # Restore first so the layer is cached when only source files change
            COPY src/Bytech.Web/Bytech.Web.csproj src/Bytech.Web/
            RUN dotnet restore src/Bytech.Web/Bytech.Web.csproj

            COPY src/Bytech.Web/ src/Bytech.Web/
            RUN dotnet publish src/Bytech.Web/Bytech.Web.csproj -c Release -o /app --no-restore

            FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
            WORKDIR /app
            COPY --from=build /app .

            # aspnet images run as a non-root user and listen on 8080 by default
            ENV ASPNETCORE_HTTP_PORTS=8080
            EXPOSE 8080
            ENTRYPOINT ["dotnet", "Bytech.Web.dll"]
            """),
        new("kubernetes", "Kubernetes", "k8s/bytech.yaml",
            """
            # Replaces the old traefik/whoami placeholder in the existing "bytech" namespace.
            # Names (deployment, service, ingress, TLS secret) match the existing setup, so
            # certificates and domains are kept.
            #
            # Apply on the cluster machine:
            #   kubectl apply -f k8s/bytech.yaml
            apiVersion: apps/v1
            kind: Deployment
            metadata:
              name: bytech
              namespace: bytech
              annotations:
                # Keel: poll Docker Hub and roll out when the digest behind :production changes
                keel.sh/policy: force
                keel.sh/match-tag: "true"
                keel.sh/trigger: poll
                keel.sh/pollSchedule: "@every 2m"
            spec:
              replicas: 1
              selector:
                matchLabels:
                  app: bytech
              template:
                metadata:
                  labels:
                    app: bytech
                spec:
                  nodeSelector:
                    kubernetes.io/arch: arm64
                  containers:
                    - name: bytech-app
                      image: account/bytech:production
                      imagePullPolicy: Always
                      ports:
                        - containerPort: 8080
                      readinessProbe:
                        httpGet:
                          path: /
                          port: 8080
                        initialDelaySeconds: 3
                        periodSeconds: 10
                      livenessProbe:
                        httpGet:
                          path: /
                          port: 8080
                        initialDelaySeconds: 10
                        periodSeconds: 20
                      resources:
                        requests:
                          cpu: 50m
                          memory: 96Mi
                        limits:
                          cpu: 500m
                          memory: 256Mi
            ---
            apiVersion: v1
            kind: Service
            metadata:
              name: bytech-service
              namespace: bytech
            spec:
              selector:
                app: bytech
              ports:
                - port: 80
                  targetPort: 8080
            ---
            apiVersion: networking.k8s.io/v1
            kind: Ingress
            metadata:
              name: bytech-ingress
              namespace: bytech
              annotations:
                cert-manager.io/cluster-issuer: letsencrypt-prod
                traefik.ingress.kubernetes.io/router.entrypoints: web,websecure
            spec:
              ingressClassName: traefik
              rules:
                - host: bytech.se
                  http:
                    paths:
                      - path: /
                        pathType: Prefix
                        backend:
                          service:
                            name: bytech-service
                            port:
                              number: 80
                - host: www.bytech.se
                  http:
                    paths:
                      - path: /
                        pathType: Prefix
                        backend:
                          service:
                            name: bytech-service
                            port:
                              number: 80
                - host: subdomain.bytech.se
                  http:
                    paths:
                      - path: /
                        pathType: Prefix
                        backend:
                          service:
                            name: bytech-service
                            port:
                              number: 80
              tls:
                - hosts:
                    - bytech.se
                    - www.bytech.se
                    - subdomain.bytech.se
                  secretName: bytech-se-tls
            """),
    ];

    /// <summary>The shortened step that is shown on the page itself.</summary>
    public const string Promotion =
        """
        promote:
          needs: build
          # waits for manual approval
          environment: production
          concurrency:
            group: promote-production
            cancel-in-progress: true
          steps:
            # no rebuild: retag by digest
            - run: docker buildx imagetools create
                --tag "$IMAGE_NAME:production"
                "$IMAGE_NAME@$DIGEST"
        """;

    /// <summary>The code as HTML, with comments and YAML keys marked so that they can be coloured.</summary>
    public static MarkupString Highlight(string code) =>
        new(string.Join('\n', code.ReplaceLineEndings("\n").Split('\n').Select(HighlightLine)));

    private static string HighlightLine(string line)
    {
        var html = WebUtility.HtmlEncode(line);

        return line.TrimStart().StartsWith('#')
            ? $"<i>{html}</i>"
            : YamlKey().Replace(html, "$1<b>$2</b>");
    }

    [GeneratedRegex(@"^(\s*(?:- )?)([\w./-]+:)(?=\s|$)")]
    private static partial Regex YamlKey();
}
