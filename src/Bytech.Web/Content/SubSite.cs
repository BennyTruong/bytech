namespace Bytech.Web.Content;

/// <summary>
/// A site with its own address that is served by this same app, next to bytech.se. On its own
/// host the page is the start page ("/" in Swedish, "/en" in English). Everywhere else, that is
/// on staging and in local runs, it is opened on <paramref name="PathSv"/> and
/// <paramref name="PathEn"/>, which are also the routes of the page.
/// </summary>
public sealed record SubSite(string Host, string PathSv, string PathEn)
{
    /// <summary>The consultant profile, see Components/Pages/Profile.razor.</summary>
    public static SubSite Profile { get; } = new("benny.bytech.se", "/benny", "/en/benny");

    /// <summary>The technical portfolio, see Components/Pages/Portfolio.razor.</summary>
    public static SubSite Portfolio { get; } = new("portfolio.bytech.se", "/portfolio", "/en/portfolio");

    private static readonly SubSite[] All = [Profile, Portfolio];

    public string Url => "https://" + Host;

    /// <summary>The site that owns a host name, or null for the main site and staging.</summary>
    public static SubSite? ForHost(string host) =>
        All.FirstOrDefault(site => host.Equals(site.Host, StringComparison.OrdinalIgnoreCase));

    /// <summary>The site that a route belongs to, or null for the main site's own pages.</summary>
    public static SubSite? ForPath(string path) => All.FirstOrDefault(site => site.ToPublicPath(path) is not null);

    /// <summary>The route to serve for a path on the site's own host, or null if it has none of its own.</summary>
    public string? ToRoute(string path) => Normalize(path) switch
    {
        "" => PathSv,
        "/en" => PathEn,
        _ => null,
    };

    /// <summary>The path on the site's own host for one of its routes, or null for any other path.</summary>
    public string? ToPublicPath(string path)
    {
        var route = Normalize(path);
        return route == PathSv ? "/" : route == PathEn ? "/en" : null;
    }

    private static string Normalize(string path) => path.TrimEnd('/').ToLowerInvariant();
}
