using System.Net;
using System.Text;
using Microsoft.AspNetCore.Components;

namespace Bytech.Web.Content;

/// <summary>
/// The map on the portfolio, drawn as SVG. It is built as a string rather than in a component,
/// because Razor gives the SVG element &lt;text&gt; a meaning of its own. Every part carries the
/// ids of the traces it belongs to as class names, and portfolio.css lights up the chosen one.
/// </summary>
public static class PlatformMap
{
    private const int LineHeight = 19;
    private const int NoteHeight = 17;

    public static MarkupString Svg(MapText t)
    {
        var svg = new StringBuilder();
        svg.Append($"<svg class=\"map\" viewBox=\"-1 0 778 580\" role=\"img\" aria-label=\"{Encode(t.Description)}\">");
        svg.Append("<defs><marker id=\"map-arrow\" viewBox=\"0 0 8 8\" refX=\"7\" refY=\"4\" markerWidth=\"7\" markerHeight=\"7\" orient=\"auto\"><path class=\"map-arrow\" d=\"M0 0L8 4L0 8Z\"/></marker></defs>");

        Zone(svg, "map-premises", 372, 2, 404, 438, "On premises");
        Zone(svg, "map-zone", 384, 36, 380, 212, t.ServerNetwork);
        Zone(svg, "map-zone", 384, 306, 380, 122, t.HomeNetwork);
        // This label starts further in, to leave room for the arrow that comes down into the site.
        Zone(svg, "map-zone", 384, 470, 380, 108, t.SecondSite, labelX: 500);
        Label(svg, 494, 272, t.Separation1);
        Label(svg, 494, 290, t.Separation2);

        Node(svg, "visit", 0, 74, 132, 58, [t.Visitor], [t.VisitorNote]);
        Node(svg, "visit", 186, 74, 148, 58, ["Cloudflare"], [t.CloudflareNote]);
        Node(svg, "visit", 398, 74, 152, 58, ["Traefik"], [t.TraefikNote]);
        Node(svg, "visit release", 604, 66, 148, 76, ["Production"], ["bytech.se", t.Subdomains]);

        Node(svg, "release", 0, 163, 132, 76, ["Development", "Environment"], ["git push"]);
        Node(svg, "release", 186, 172, 148, 58, ["GitHub Actions"], [t.ActionsNote]);
        Node(svg, "release", 186, 256, 148, 58, ["Docker Hub"], [t.RegistryNote]);
        Node(svg, "release", 398, 172, 152, 58, ["Keel"], [t.KeelNote]);
        Node(svg, "release", 604, 178, 148, 58, ["Staging"], [t.StagingNote]);

        Node(svg, "backup", 0, 343, 132, 76, [t.Device1, t.Device2], [t.DeviceNote]);
        Node(svg, "backup", 186, 352, 148, 58, ["Tailscale VPN"], ["MagicDNS"]);
        Node(svg, "backup", 398, 343, 152, 76, ["NAS Server"], ["Docker", t.LibraryNote]);
        Node(svg, "backup", 604, 352, 148, 58, ["Offline disk"], [t.OfflineNote]);
        Node(svg, "backup", 398, 504, 152, 58, ["Pi server"], ["subnet router"]);
        Node(svg, "backup", 604, 504, 148, 58, ["Backup NAS"], [t.BackupNote]);

        // The numbers match the steps written out beside the map.
        Edge(svg, "visit", 1, "M132 103H182", 155, 103);
        Edge(svg, "visit", 2, "M334 103H394", 353, 103);
        Edge(svg, "visit", 3, "M550 103H600", 573, 103);

        Edge(svg, "release", 1, "M132 201H182", 155, 201);
        Edge(svg, "release", 2, "M260 230V252", 284, 243);
        Edge(svg, "release", 3, "M334 285H474V234", 353, 285);
        Edge(svg, "release", 4, "M550 214H600", 573, 214);
        Edge(svg, "release", 5, "M550 186H577V124H600", 577, 155);

        Edge(svg, "backup", 1, "M132 381H182", 155, 381);
        Edge(svg, "backup", 2, "M334 381H394", 353, 381);
        Edge(svg, "backup", 3, "M474 419V500", 474, 455);
        Edge(svg, "backup", 4, "M550 533H600", 573, 533);
        Edge(svg, "backup", 5, "M550 381H600", 573, 381);

        svg.Append("</svg>");
        return new MarkupString(svg.ToString());
    }

    private static void Zone(StringBuilder svg, string css, int x, int y, int width, int height, string label, int? labelX = null)
    {
        svg.Append($"<rect class=\"{css}\" x=\"{x}\" y=\"{y}\" width=\"{width}\" height=\"{height}\" rx=\"14\"/>");
        Label(svg, labelX ?? x + 14, y + 22, label);
    }

    private static void Label(StringBuilder svg, int x, int y, string text) =>
        svg.Append($"<text class=\"map-label\" x=\"{x}\" y=\"{y}\">{Encode(text)}</text>");

    private static void Node(StringBuilder svg, string traces, int x, int y, int width, int height, string[] title, string[] notes)
    {
        svg.Append($"<g class=\"map-node {traces}\"><rect x=\"{x}\" y=\"{y}\" width=\"{width}\" height=\"{height}\" rx=\"9\"/>");

        var line = y + 24;
        foreach (var text in title)
        {
            svg.Append($"<text class=\"map-title\" x=\"{x + 12}\" y=\"{line}\">{Encode(text)}</text>");
            line += LineHeight;
        }

        foreach (var text in notes)
        {
            svg.Append($"<text class=\"map-note\" x=\"{x + 12}\" y=\"{line}\">{Encode(text)}</text>");
            line += NoteHeight;
        }

        svg.Append("</g>");
    }

    private static void Edge(StringBuilder svg, string trace, int number, string path, int x, int y) =>
        svg.Append($"<g class=\"map-edge {trace}\"><path d=\"{path}\" marker-end=\"url(#map-arrow)\"/><circle cx=\"{x}\" cy=\"{y}\" r=\"11\"/><text x=\"{x}\" y=\"{y + 5}\">{number}</text></g>");

    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}
