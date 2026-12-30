using Bytech.Web.Components;
using Bytech.Web.Content;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

// One address per site for search engines: https://bytech.se and the addresses in
// Content/SubSite.cs. Traefik terminates TLS and passes on the
// original scheme in X-Forwarded-Proto, so plain-HTTP and www requests are sent to the
// canonical address. Requests without that header (health probes, local runs) pass through.
app.Use(async (context, next) =>
{
    var request = context.Request;
    var host = request.Host.Host;
    var isSiteHost = host.Equals("bytech.se", StringComparison.OrdinalIgnoreCase)
        || host.EndsWith(".bytech.se", StringComparison.OrdinalIgnoreCase);
    var isWww = host.Equals("www.bytech.se", StringComparison.OrdinalIgnoreCase);
    var isPlainHttp = request.Headers["X-Forwarded-Proto"].ToString()
        .Equals("http", StringComparison.OrdinalIgnoreCase);

    if (isSiteHost && (isWww || isPlainHttp)
        && (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method))
        && !request.Path.StartsWithSegments("/.well-known"))
    {
        var target = isWww ? "bytech.se" : host;
        context.Response.Redirect($"https://{target}{request.Path}{request.QueryString}", permanent: true);
        return;
    }

    await next();
});

// The consultant profile and the portfolio are served by this same app, each as the start page of
// its own address (see SubSite). The path is rewritten before routing, so the visitor keeps the
// short address. Their own routes are sent to those addresses in production, and stay as they are
// on staging and in local runs.
app.Use(async (context, next) =>
{
    var request = context.Request;
    var hostSite = SubSite.ForHost(request.Host.Host);
    var isMainHost = request.Host.Host.Equals("bytech.se", StringComparison.OrdinalIgnoreCase);

    if ((hostSite is not null || isMainHost) && SubSite.ForPath(request.Path) is { } site)
    {
        context.Response.Redirect($"{site.Url}{site.ToPublicPath(request.Path)}{request.QueryString}", permanent: true);
        return;
    }

    if (hostSite?.ToRoute(request.Path) is { } route)
    {
        request.Path = route;
    }

    await next();
});

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
// Placed here by hand: by default routing runs first, before the rewrite above.
app.UseRouting();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>();

app.Run();
