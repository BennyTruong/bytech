namespace Bytech.Web.Content;

/// <summary>A numbered step beside the map: a short heading and what happens there.</summary>
public sealed record TraceStep(string Title, string Text);

/// <summary>
/// One path through the platform. <paramref name="Id"/> picks what the map lights up, see
/// PlatformMap and portfolio.css, and is the same in both languages.
/// </summary>
public sealed record Trace(string Id, string Label, IReadOnlyList<TraceStep> Steps);

/// <summary>A row in the firewall table.</summary>
public sealed record FirewallRule(string From, string To, string Rule, bool Allowed);

/// <summary>One figure in the 3-2-1-1 backup strategy.</summary>
public sealed record BackupRule(int Count, string Title, string Text);

/// <summary>A group of tools. The names of the tools are the same in both languages.</summary>
public sealed record ToolGroup(string Title, IReadOnlyList<string> Tools);

/// <summary>
/// The labels on the map. Names of tools and parts of the platform are written straight into
/// PlatformMap, since they are the same in both languages; this is the rest.
/// </summary>
public sealed record MapText
{
    public required string Description { get; init; }
    public required string ServerNetwork { get; init; }
    public required string HomeNetwork { get; init; }
    public required string SecondSite { get; init; }
    public required string Separation1 { get; init; }
    public required string Separation2 { get; init; }
    public required string Visitor { get; init; }
    public required string VisitorNote { get; init; }
    public required string CloudflareNote { get; init; }
    public required string TraefikNote { get; init; }
    public required string Subdomains { get; init; }
    public required string ActionsNote { get; init; }
    public required string RegistryNote { get; init; }
    public required string KeelNote { get; init; }
    public required string StagingNote { get; init; }
    public required string Device1 { get; init; }
    public required string Device2 { get; init; }
    public required string DeviceNote { get; init; }
    public required string LibraryNote { get; init; }
    public required string OfflineNote { get; init; }
    public required string BackupNote { get; init; }
}

/// <summary>
/// All copy on the portfolio (portfolio.bytech.se), in one place per language. Names, tools and
/// technologies stay in English in both, because that is what people know them by. The copy is
/// written without "I", and leaves out addresses, locations and anything about clients' systems.
/// </summary>
public sealed record PortfolioText
{
    public required string PageTitle { get; init; }
    public required string MetaDescription { get; init; }

    public required string NavProjects { get; init; }
    public required string NavTools { get; init; }
    public required string NavContact { get; init; }

    public required string HeroTitle { get; init; }
    public required string HeroLead { get; init; }
    public required string TraceLabel { get; init; }
    public required IReadOnlyList<Trace> Traces { get; init; }
    public required MapText Map { get; init; }

    public required string ProjectsHeading { get; init; }

    public required string ReleaseHeading { get; init; }
    public required IReadOnlyList<string> ReleaseParagraphs { get; init; }
    public required string ReleaseLink { get; init; }
    public required string ReleaseCaption { get; init; }

    public required string BookingHeading { get; init; }
    public required IReadOnlyList<string> BookingParagraphs { get; init; }
    public required string BookingLink { get; init; }
    public required string BookingImageAlt { get; init; }
    public required string BookingCaption { get; init; }

    public required string SecurityHeading { get; init; }
    public required string SecurityLead { get; init; }
    public required IReadOnlyList<string> SecurityParagraphs { get; init; }
    public required string FirewallCaption { get; init; }
    public required string FirewallFrom { get; init; }
    public required string FirewallTo { get; init; }
    public required string FirewallRuleLabel { get; init; }
    public required IReadOnlyList<FirewallRule> FirewallRules { get; init; }

    public required string BackupHeading { get; init; }
    public required IReadOnlyList<string> BackupParagraphs { get; init; }
    public required IReadOnlyList<BackupRule> BackupRules { get; init; }

    public required string ToolsHeading { get; init; }
    public required IReadOnlyList<ToolGroup> ToolGroups { get; init; }

    public required string ContactHeading { get; init; }
    public required string ContactLead { get; init; }
    public required string ContactCta { get; init; }
    public required string RecommendationsCta { get; init; }
    public required string CodeCta { get; init; }

    public required string CodeHeading { get; init; }
    public required string CodeNote { get; init; }
    public required string CodeFilesLabel { get; init; }
    public required string CodeClose { get; init; }

    /// <summary>The live booking system that one of the projects is about.</summary>
    public const string BookingUrl = "https://mchyra.bytech.se/";

    private static readonly string[] DeliveryTools =
        ["K3s", "Docker", "Traefik", "cert-manager, Let's Encrypt", "GitHub Actions", "Keel"];

    private static readonly string[] NetworkTools =
        ["UniFi, VLAN", "Zone-based firewall", "Cloudflare Tunnel, DNS", "Tailscale, MagicDNS", "WireGuard", "nftables"];

    private static readonly string[] SoftwareTools =
        ["C#, .NET 10", "Blazor", "Python", "Django", "SQLite", "Bash"];

    private static readonly string[] StorageTools =
        ["Linux, systemd", "Raspberry Pi, arm64", "Asustor NAS, Synology NAS", "RAID 5, rsync", "Immich, Portainer", "Hermes Agent"];

    public static PortfolioText For(SiteText text) => text.IsEnglish ? En : Sv;

    public static PortfolioText Sv { get; } = new()
    {
        PageTitle = "Portfolio | Egenbyggda system i daglig drift – Bytech",
        MetaDescription = "Servrar, nätverk och webbplatser som Benny Truong har byggt och driver: Kubernetes, CI/CD, brandvägg, backup och ett bokningssystem i drift.",

        NavProjects = "Projekt",
        NavTools = "Teknik",
        NavContact = "Kontakt",

        HeroTitle = "Egenbyggda system i daglig drift",
        HeroLead = "Benny Truong är systemarkitekt och R&D-chef i Stockholm. Bytechs webbplatser och ett bokningssystem körs på en egenbyggd plattform på egna servrar, från brandväggsregler till driftsättning.",
        TraceLabel = "Följ en väg genom plattformen:",
        Traces =
        [
            new("visit", "Någon öppnar en webbplats",
            [
                new("Besökare till Cloudflare", "Webbläsaren pratar med Cloudflare och ser aldrig serverns egen adress."),
                new("Cloudflare till klustret", "Klustret öppnar tunneln inifrån, så webbplatserna behöver ingen öppen port i routern."),
                new("Traefik till rätt webbplats", "Traefik läser värdnamnet och skickar besökaren till rätt app: .NET för Bytechs webbplatser, Django för bokningar."),
            ]),
            new("release", "En ändring släpps",
            [
                new("Push till main", "Varje push startar bygget i GitHub Actions."),
                new("Ett enda bygge", "Imagen byggs direkt på arm64 och märks med sin commit."),
                new("Keel hämtar", "Keel kontrollerar Docker Hub varannan minut, så inget utifrån behöver åtkomst till klustret."),
                new("Staging först", "Den nya versionen körs först på staging, som har samma uppsättning som production."),
                new("Production efter godkännande", "Efter manuellt godkännande får production exakt samma image."),
            ]),
            new("backup", "Ett foto säkerhetskopieras",
            [
                new("Valfri enhet till Tailscale", "Immich-biblioteket nås genom Tailscale VPN, från alla mobiler och datorer som är inloggade i det privata nätverket."),
                new("MagicDNS hittar NAS:en", "MagicDNS ger NAS Server ett namn som fungerar var som helst ifrån. Biblioteket ligger inte öppet på internet."),
                new("NAS till den andra platsen", "rsync skickar en kopia genom den krypterade tunneln till en annan ort."),
                new("Wi-Fi till kabel", "Där finns inget trådbundet nätverk. En liten Pi-server ansluter till Wi-Fi och förmedlar trafiken till Backup NAS."),
                new("En kopia som ingen når", "Den sista kopian ligger på en disk som bara är inkopplad medan en backup körs. Tillsammans blir det en backupstrategi enligt 3-2-1-1."),
            ]),
        ],
        Map = new()
        {
            Description = "Karta över plattformen. På den egna platsen ligger ett servernät och ett hemnät i separata VLAN. Besökare och ny kod når servrarna från vänster. En andra plats under dem har backupkopian.",
            ServerNetwork = "Servernät, K3s på egen Linux-server",
            HomeNetwork = "Hemnät",
            SecondSite = "Andra platsen, nås via Tailscale",
            Separation1 = "Separata VLAN med",
            Separation2 = "en brandvägg emellan",
            Visitor = "Besökare",
            VisitorNote = "valfri browser",
            CloudflareNote = "DNS och tunnel",
            TraefikNote = "styr på värdnamn",
            Subdomains = "subdomäner",
            ActionsNote = "bygger för arm64",
            RegistryNote = "sparar alla byggen",
            KeelNote = "rullar ut images",
            StagingNote = "som production",
            Device1 = "Valfri mobil",
            Device2 = "eller dator",
            DeviceNote = "foton och filer",
            LibraryNote = "Immich-bibliotek",
            OfflineNote = "normalt urkopplad",
            BackupNote = "på annan ort",
        },

        ProjectsHeading = "Fyra projekt, alla i drift idag",

        ReleaseHeading = "Den testade imagen är den som går live",
        ReleaseParagraphs =
        [
            "Ett nytt bygge inför production kan få med något som staging aldrig såg. Den här pipelinen bygger en enda gång. Efter godkännande pekas production-taggen mot exakt den image som kom ur det bygget.",
            "Om två versioner väntar avbryter den nyare den äldre, så att ett inaktuellt bygge inte kan godkännas av misstag. Ett tidigare bygge kan tas tillbaka utan att byggas om, bakom samma godkännande.",
        ],
        ReleaseLink = "Visa pipeline-koden",
        ReleaseCaption = "Steget som släpper till production, förkortat",

        BookingHeading = "Ett bokningssystem för motorcykeluthyrning",
        BookingParagraphs =
        [
            "Kunden väljer motorcykel, datum och tider. Bekräftade bokningar spärrar dagarna för just den motorcykeln, och priset följer hyrestiden, med lägre dagspris från tre och sju dagar.",
            "Bokningar, betalningar och recensioner hanteras i en adminvy, och en recension visas först när den har godkänts. Den första versionen skrevs i oktober 2024. Webbplatsen körs nu på Kubernetes och lagrar sina data i en SQLite-databas på en persistent volume.",
        ],
        BookingLink = "Öppna bokningssidan",
        BookingImageAlt = "Startsidan för motorcykeluthyrningen, med rubrik och en knapp för bokning",
        BookingCaption = "Webbplatsen i drift. Byggd med Python, Django och en SQLite-databas.",

        SecurityHeading = "Säkerhetssegmentering",
        SecurityLead = "En hackad webbserver ska inte nå hemnätverket",
        SecurityParagraphs =
        [
            "Containrar räcker inte som skydd på egen hand. Därför ligger de publika servrarna och hemnätverket i separata VLAN med en brandvägg emellan. Om en server tas över når den inte datorerna hemma, NAS:en eller routerns inställningar.",
            "NAS-administrationen och fotobiblioteket ligger också bakom Tailscale. Deras port forwards är borttagna och tillverkarens fjärråtkomst är avstängd.",
        ],
        FirewallCaption = "Vad brandväggen släpper igenom",
        FirewallFrom = "Från",
        FirewallTo = "Till",
        FirewallRuleLabel = "Regel",
        FirewallRules =
        [
            new("Internet", "Webbplatser", "Bara genom tunneln", true),
            new("Hem-VLAN", "Server-VLAN", "SSH och webb", true),
            new("Server-VLAN", "Internet", "Tillåtet", true),
            new("Server-VLAN", "Hem-VLAN", "Blockerat", false),
            new("Server-VLAN", "Routerns inställningar", "Blockerat", false),
        ],

        BackupHeading = "Backupstrategi 3-2-1-1",
        BackupParagraphs =
        [
            "Den andra platsen har ett eget fysiskt nätverk. En liten Pi-server där fungerar som subnet router och förmedlar Backup NAS genom Tailscale. Backuper kan då köras som om platserna delade nätverk, utan att någon av NAS-servrarna öppnas mot internet.",
            "Båda NAS-servrarna använder RAID 5, så en trasig disk kan bytas utan dataförlust eller driftstopp. RAID håller servrarna igång, och de separata kopiorna täcker det som RAID inte klarar.",
        ],
        BackupRules =
        [
            new(3, "kopior av alla data", "På NAS Server, på den andra platsen och på en separat disk."),
            new(2, "typer av lagring", "NVMe i NAS Server, hårddiskar för de andra två kopiorna."),
            new(1, "kopia på annan ort", "Skickas med rsync. Skyddar mot brand, stöld och en trasig NAS."),
            new(1, "kopia offline", "Urkopplad utom när en backup körs. Skyddar mot ransomware och oavsiktlig radering."),
        ],

        ToolsHeading = "Tekniken bakom",
        ToolGroups =
        [
            new("Kubernetes och CI/CD", DeliveryTools),
            new("Nätverk och säkerhet", NetworkTools),
            new("Mjukvara", SoftwareTools),
            new("Servrar och lagring", StorageTools),
        ],

        ContactHeading = "Behövs någon som kan både designa och driva?",
        ContactLead = "Uppdrag tas via Bytech. Några rader om behovet räcker för att komma igång.",
        ContactCta = "Ta kontakt på LinkedIn",
        RecommendationsCta = "Läs rekommendationer",
        CodeCta = "Visa koden",

        CodeHeading = "Pipeline-kod",
        CodeNote = "En kopia från 30 december 2026. Värdnamn och kontonamn är utbytta, och några kommentarer är förkortade.",
        CodeFilesLabel = "Filer",
        CodeClose = "Stäng",
    };

    public static PortfolioText En { get; } = new()
    {
        PageTitle = "Portfolio | Self-built systems in daily use – Bytech",
        MetaDescription = "Servers, network and websites built and run by Benny Truong: Kubernetes, CI/CD, firewall, backup and a booking system in production.",

        NavProjects = "Projects",
        NavTools = "Tools",
        NavContact = "Contact",

        HeroTitle = "Self-built systems in daily use",
        HeroLead = "Benny Truong is a systems architect and R&D manager in Stockholm. The Bytech websites and a booking system run on a self-built, self-hosted platform, from the firewall rules to the deployment pipeline.",
        TraceLabel = "Follow one path through it:",
        Traces =
        [
            new("visit", "Someone opens a site",
            [
                new("Visitor to Cloudflare", "The browser talks to Cloudflare and never sees the server's own address."),
                new("Cloudflare to the cluster", "The cluster opens the tunnel from the inside, so the websites need no open port on the router."),
                new("Traefik to the right site", "Traefik reads the hostname and passes the visitor to the right app: .NET for the Bytech sites, Django for bookings."),
            ]),
            new("release", "A change is released",
            [
                new("Push to main", "Every push starts the build in GitHub Actions."),
                new("Build once", "The image is built on a native arm64 runner and tagged with its commit."),
                new("Keel picks it up", "Keel checks Docker Hub every two minutes, so nothing outside needs access to the cluster."),
                new("Staging first", "The new version goes live on a staging copy with the same setup as production."),
                new("Production after approval", "After manual approval, production gets that same image."),
            ]),
            new("backup", "A photo gets backed up",
            [
                new("Any device to Tailscale", "The Immich library is reached through Tailscale VPN, from any phone or computer signed in to the private network."),
                new("MagicDNS finds the NAS", "MagicDNS gives the NAS Server a name that works from anywhere. The library is not on the public internet."),
                new("NAS to the second site", "rsync sends a copy through the encrypted tunnel to another town."),
                new("Wi-Fi to cable", "That site has no wired network. A small Pi server joins the Wi-Fi and relays the traffic to the Backup NAS."),
                new("A copy nobody can reach", "The last copy is on a disk that is unplugged except while a backup runs. Together this makes a 3-2-1-1 backup strategy."),
            ]),
        ],
        Map = new()
        {
            Description = "Map of the platform. On the premises, a server network and a home network sit in separate VLANs. Visitors and new code reach the servers from the left. A second site below holds the off-site backup.",
            ServerNetwork = "Server network, K3s on self-hosted Linux server",
            HomeNetwork = "Home network",
            SecondSite = "Second site, reached through Tailscale",
            Separation1 = "Separate VLANs with",
            Separation2 = "a firewall between them",
            Visitor = "Visitor",
            VisitorNote = "any browser",
            CloudflareNote = "DNS and tunnel",
            TraefikNote = "routes by name",
            Subdomains = "subdomains",
            ActionsNote = "builds for arm64",
            RegistryNote = "keeps every build",
            KeelNote = "rolls out images",
            StagingNote = "copy of production",
            Device1 = "Any phone",
            Device2 = "or computer",
            DeviceNote = "photos and files",
            LibraryNote = "Immich library",
            OfflineNote = "kept unplugged",
            BackupNote = "off-site copy",
        },

        ProjectsHeading = "Four projects, all in use today",

        ReleaseHeading = "The tested image is the image that goes live",
        ReleaseParagraphs =
        [
            "Rebuilding for production can bring in something that staging never saw. This pipeline builds once. After approval it points the production tag at the exact image from that run.",
            "If two releases are waiting, the newer one cancels the older, so an outdated build can't be approved by mistake. Any earlier build can be put back without a rebuild, behind the same approval.",
        ],
        ReleaseLink = "Read the pipeline code",
        ReleaseCaption = "The promotion step, shortened",

        BookingHeading = "A booking system for motorcycle rental",
        BookingParagraphs =
        [
            "Customers choose a motorcycle, dates and times. Confirmed bookings block those days for that motorcycle, and the price follows the length of the rental, with lower rates from three and seven days.",
            "Bookings, payments and reviews are handled in an admin view, and a review is only shown once it has been approved. The first version was written in October 2024. The site now runs on Kubernetes and stores its data in a SQLite database on a persistent volume.",
        ],
        BookingLink = "Open the live booking site",
        BookingImageAlt = "Start page of the motorcycle rental site, with a headline and a button for booking",
        BookingCaption = "The live site. Built with Python, Django and a SQLite database.",

        SecurityHeading = "Security segmentation",
        SecurityLead = "A hacked web server should not reach the home network",
        SecurityParagraphs =
        [
            "Containers alone are a weak wall, so the public servers and the home network are in separate VLANs with a firewall between them. If a server is taken over, it can't reach the home computers, the NAS or the router's settings.",
            "NAS administration and the photo library are also kept behind Tailscale. Their port forwards are removed and the manufacturer's remote access is turned off.",
        ],
        FirewallCaption = "What the firewall lets through",
        FirewallFrom = "From",
        FirewallTo = "To",
        FirewallRuleLabel = "Rule",
        FirewallRules =
        [
            new("Internet", "Websites", "Only through the tunnel", true),
            new("Home VLAN", "Server VLAN", "SSH and web", true),
            new("Server VLAN", "Internet", "Allowed", true),
            new("Server VLAN", "Home VLAN", "Blocked", false),
            new("Server VLAN", "Router settings", "Blocked", false),
        ],

        BackupHeading = "Backup strategy 3-2-1-1",
        BackupParagraphs =
        [
            "The second site is on a different physical network. A small Pi server there acts as a subnet router and relays the Backup NAS through Tailscale. Backups can then run as if both sites shared one network, without opening either NAS to the internet.",
            "Both NAS servers use RAID 5, so a failed drive can be replaced without data loss or downtime. RAID keeps the servers running, and the separate copies cover everything it can't.",
        ],
        BackupRules =
        [
            new(3, "copies of the data", "On the NAS Server, at the second site and on a separate disk."),
            new(2, "types of storage", "NVMe drives in the NAS Server, hard disks for the other two copies."),
            new(1, "copy off site", "Sent with rsync to another town. Covers fire, theft and a failed NAS."),
            new(1, "copy offline", "Unplugged except while a backup runs. Covers ransomware and accidental deletion."),
        ],

        ToolsHeading = "What it is built with",
        ToolGroups =
        [
            new("Kubernetes and CI/CD", DeliveryTools),
            new("Network and security", NetworkTools),
            new("Software", SoftwareTools),
            new("Servers and storage", StorageTools),
        ],

        ContactHeading = "Need someone who can both design it and run it?",
        ContactLead = "Assignments are taken on through Bytech. A few lines about what is needed is enough to get started.",
        ContactCta = "Get in touch on LinkedIn",
        RecommendationsCta = "Read recommendations",
        CodeCta = "See the code",

        CodeHeading = "Pipeline code",
        CodeNote = "A copy from 30 December 2026. Host and account names are replaced, and some comments are shortened.",
        CodeFilesLabel = "Files",
        CodeClose = "Close",
    };
}
