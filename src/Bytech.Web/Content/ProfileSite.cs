namespace Bytech.Web.Content;

/// <summary>
/// Where the consultant profile lives. The same app serves both sites: on benny.bytech.se the
/// profile is the start page ("/" in Swedish, "/en" in English). Everywhere else, that is on
/// staging and in local runs, it can be opened on "/benny" and "/en/benny".
/// </summary>
public static class ProfileSite
{
    public const string Host = "benny.bytech.se";
    public const string Url = "https://" + Host;

    /// <summary>The routes of the profile page, see Components/Pages/Profile.razor.</summary>
    public const string PathSv = "/benny";
    public const string PathEn = "/en/benny";

    public static bool IsHost(string host) => host.Equals(Host, StringComparison.OrdinalIgnoreCase);

    public static bool IsPath(string path) => ToPublicPath(path) is not null;

    /// <summary>The route to serve for a path on the profile host, or null if it has none of its own.</summary>
    public static string? ToRoute(string path) => Normalize(path) switch
    {
        "" => PathSv,
        "/en" => PathEn,
        _ => null,
    };

    /// <summary>The path on the profile host for one of the profile's routes, or null for any other path.</summary>
    public static string? ToPublicPath(string path) => Normalize(path) switch
    {
        PathSv => "/",
        PathEn => "/en",
        _ => null,
    };

    private static string Normalize(string path) => path.TrimEnd('/').ToLowerInvariant();
}
