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

// One address per site for search engines: https://bytech.se and, for the consultant profile,
// https://benny.bytech.se. Traefik terminates TLS and passes on the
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

// benny.bytech.se is served by this same app, with the profile as its start page. The path is
// rewritten before routing, so the visitor keeps the short address. The profile's own routes
// are sent to that address in production, and stay as they are on staging and in local runs.
app.Use(async (context, next) =>
{
    var request = context.Request;
    var isProfileHost = ProfileSite.IsHost(request.Host.Host);
    var isMainHost = request.Host.Host.Equals("bytech.se", StringComparison.OrdinalIgnoreCase);

    if ((isProfileHost || isMainHost) && ProfileSite.ToPublicPath(request.Path) is { } publicPath)
    {
        context.Response.Redirect($"{ProfileSite.Url}{publicPath}{request.QueryString}", permanent: true);
        return;
    }

    if (isProfileHost && ProfileSite.ToRoute(request.Path) is { } route)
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
