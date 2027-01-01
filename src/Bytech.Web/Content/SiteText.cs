using Microsoft.AspNetCore.Components;

namespace Bytech.Web.Content;

/// <summary>One area of expertise. The title is always English, by design.</summary>
public sealed record Expertise(string Id, string Title, string Text, string Keywords);

/// <summary>A period of work, described by role only. Employers are left out on purpose.</summary>
public sealed record Experience(string Role, string Period, string Text);

/// <summary>
/// A client or partner, shown as a logo. Width and height are the logo's own proportions.
/// Logos are drawn as a single dark tone; set <paramref name="KeepTones"/> for marks that
/// would turn into a solid block that way.
/// </summary>
public sealed record Client(string Name, string File, int Width, int Height, bool KeepTones = false);

/// <summary>
/// A recommendation, quoted as it was given. <paramref name="Title"/> is the role it was
/// given from, always English, like the expertise titles. In <paramref name="Body"/>, a
/// line that starts with "- " is a bullet; the rest are paragraphs.
/// </summary>
public sealed record Recommendation(string Name, string Title, IReadOnlyList<string> Body)
{
    /// <summary>Initials for the avatar, e.g. "Benny Truong" becomes "BT".</summary>
    public string Initials =>
        string.Concat(Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(word => word[0]));

    /// <summary>
    /// The body as blocks to render: a run of bullet lines becomes one list, every other
    /// run becomes paragraphs. The "- " marker is stripped.
    /// </summary>
    public IEnumerable<(bool IsList, IReadOnlyList<string> Lines)> Blocks()
    {
        var lines = new List<string>();
        bool? bullets = null;

        foreach (var line in Body)
        {
            var isBullet = line.StartsWith("- ", StringComparison.Ordinal);

            if (bullets is { } open && open != isBullet)
            {
                yield return (open, lines.ToArray());
                lines.Clear();
            }

            bullets = isBullet;
            lines.Add(isBullet ? line[2..] : line);
        }

        if (bullets is { } last)
        {
            yield return (last, lines.ToArray());
        }
    }
}

/// <summary>
/// All copy on the site, in one place per language. Swedish is served on "/",
/// English on "/en".
/// </summary>
public sealed record SiteText
{
    public const string LinkedInUrl = "https://www.linkedin.com/in/bennytruong/";

    /// <summary>Company registration number. The same in both languages; the label differs.</summary>
    public const string OrgNumber = "559321-6731";

    public required string Lang { get; init; }
    public required string BasePath { get; init; }
    public required string OtherLangPath { get; init; }
    public required string SwitchLanguageLabel { get; init; }

    public required string PageTitle { get; init; }
    public required string MetaDescription { get; init; }

    public required string NavExpertise { get; init; }
    public required string NavAbout { get; init; }
    public required string NavExperience { get; init; }
    public required string NavContact { get; init; }
    public required string MenuLabel { get; init; }

    public required string HeroEyebrow { get; init; }
    public required string HeroTitle { get; init; }
    public required string HeroTitleAccent { get; init; }
    public required string HeroLead { get; init; }
    public required string HeroCta { get; init; }

    public required string ExpertiseHeading { get; init; }
    public required string ExpertiseLead { get; init; }
    public required IReadOnlyList<Expertise> Areas { get; init; }

    public required string AboutHeading { get; init; }
    public required string AboutStatement { get; init; }
    public required IReadOnlyList<string> AboutParagraphs { get; init; }

    public required string ExperienceHeading { get; init; }
    public required string ExperienceLead { get; init; }
    public required IReadOnlyList<Experience> Roles { get; init; }

    public required string ClientsHeading { get; init; }

    public required string RecommendationsHeading { get; init; }
    public required string RecommendationsLead { get; init; }
    public required IReadOnlyList<Recommendation> Recommendations { get; init; }

    public required string ContactHeading { get; init; }
    public required string ContactLead { get; init; }
    public required string ContactCta { get; init; }

    public required string FooterBlurb { get; init; }
    public required string FooterLocation { get; init; }
    public required string FooterOrgLabel { get; init; }
    public required string FooterTaxStatus { get; init; }

    public required string NotFoundHeading { get; init; }
    public required string NotFoundText { get; init; }
    public required string NotFoundCta { get; init; }

    public bool IsEnglish => Lang == "en";

    /// <summary>
    /// The site the page belongs to when it is not the main one. These sites share header, footer
    /// and copy with the main site.
    /// </summary>
    public SubSite? Site { get; private init; }

    /// <summary>Start page of the main site. The same as <see cref="BasePath"/>, except on the other sites.</summary>
    public string MainPath { get => field ?? BasePath; private init; }

    /// <summary>Image shown when the page is shared in social media and chat apps (1200 × 630).</summary>
    public string ShareImagePath => IsEnglish ? "/img/share-en.png" : "/img/share-sv.png";

    /// <summary>Clients and partners, the same in both languages. Files live in wwwroot/img/clients.</summary>
    public static IReadOnlyList<Client> Clients { get; } =
    [
        new("Toptracer", "toptracer.png", 420, 53),
        new("Topgolf", "topgolf.svg", 360, 52),
        new("Mycronic", "mycronic.svg", 223, 32),
        new("X Shore", "x-shore.png", 640, 128),
        new("Kvadrat", "kvadrat.svg", 214, 40),
        new("Alten", "alten.svg", 165, 36, KeepTones: true),
        new("Scania", "scania.svg", 567, 94),
        new("Traton", "traton.svg", 648, 110),
        new("Assa Abloy", "assa-abloy.svg", 189, 28),
        new("Volvo", "volvo.svg", 800, 110),
    ];

    /// <summary>Link to a section on the start page. Absolute, because of &lt;base href="/"&gt;.</summary>
    public string Anchor(string id) => $"{BasePath}#{id}";

    /// <summary>Link to a section on the main site's start page, also from the other sites.</summary>
    public string MainAnchor(string id) => $"{MainPath}#{id}";

    /// <summary>
    /// True when the page is served on bytech.se or on one of the sites' own hosts. The sites then
    /// link to each other's addresses; on staging and in local runs they link to each other's paths.
    /// </summary>
    public bool OnPublicHosts { get; private init; }

    /// <summary>Start page of a site in this page's language, or of the main site for null.</summary>
    public string SitePath(SubSite? site) =>
        site is null ? MainPath
        : OnPublicHosts ? site.Url + (IsEnglish ? "/en" : "/")
        : IsEnglish ? site.PathEn : site.PathSv;

    public static SiteText For(NavigationManager nav)
    {
        var path = nav.ToBaseRelativePath(nav.Uri).Split('?', '#')[0].Trim('/');
        var english = path.Equals("en", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("en/", StringComparison.OrdinalIgnoreCase);
        var host = new Uri(nav.Uri).Host;
        var text = (english ? En : Sv) with
        {
            OnPublicHosts = host.Equals("bytech.se", StringComparison.OrdinalIgnoreCase) || SubSite.ForHost(host) is not null,
        };

        // On its own host a site owns "/" and "/en", and the main site is another address.
        if (SubSite.ForHost(host) is { } hostSite)
        {
            return text with { Site = hostSite, MainPath = StructuredData.SiteUrl + text.BasePath };
        }

        // On staging and in local runs it sits next to the main site.
        if (SubSite.ForPath("/" + path) is { } site)
        {
            return text with
            {
                Site = site,
                MainPath = text.BasePath,
                BasePath = english ? site.PathEn : site.PathSv,
                OtherLangPath = english ? site.PathSv : site.PathEn,
            };
        }

        return text;
    }

    public static SiteText Sv { get; } = new()
    {
        Lang = "sv",
        BasePath = "/",
        OtherLangPath = "/en",
        SwitchLanguageLabel = "Switch to English",

        PageTitle = "Bytech | Benny Truong – Teknikkonsult inom IT och mjukvara",
        MetaDescription = "Bytech är Benny Truongs konsultbolag i Stockholm. Teknikkonsult inom tekniskt ledarskap, mjukvaruutveckling, systemarkitektur, IT-infrastruktur, DevOps och R&D.",

        NavExpertise = "Kompetens",
        NavAbout = "Om",
        NavExperience = "Erfarenhet",
        NavContact = "Kontakt",
        MenuLabel = "Meny",

        HeroEyebrow = "Benny Truong · Teknikkonsult inom IT och mjukvara",
        HeroTitle = "Teknisk expertkompetens,",
        HeroTitleAccent = "som driver idé till färdig produkt i komplexa organisationer.",
        HeroLead = "Bytech hjälper organisationer att bygga mjukvara, team och plattformar som håller över tid.",
        HeroCta = "Ta kontakt",

        ExpertiseHeading = "Kompetens",
        ExpertiseLead = "Fyra områden där jag gör störst skillnad.",
        Areas =
        [
            new("tech-lead", "Tech Lead / Engineering Management",
                "Jag har lett agila, tvärfunktionella team som R&D-chef, konsultchef och teknisk ledare – och knyter ihop vision, roadmap och backlog till leveranser som håller.",
                "Ledarskap · Produktägarskap · Scrum & SAFe"),
            new("software", "Software Development",
                "Från realtidsmjukvara i C för elektrifierade fordon till fullstack-webb i Python. Arkitektur, krav och kod som går att testa och förvalta.",
                "Systemarkitektur · Python & C · Inbyggda system"),
            new("infrastructure", "IT Infrastructure",
                "Molnbaserade plattformar och utvecklarmiljöer byggda som kod – med tydlig styrning och säkerhet i linje med NIS2 och CRA.",
                "Kubernetes & Azure · Infrastructure as Code · CI/CD"),
            new("data-ai", "Data & AI",
                "Gemensamma data- och analysplattformar med tydligt ägarskap och styrning – grunden som krävs för att data och AI ska ge verklig nytta.",
                "Dataplattformar · Analys · Datastyrning"),
        ],

        AboutHeading = "Om Bytech",
        AboutStatement = "Bakom Bytech står Benny Truong – civilingenjör från KTH med över 13 års erfarenhet av mjukvaruutveckling och IT-infrastruktur.",
        AboutParagraphs =
        [
            "Kombinerar hands-on förmåga att kunna programmera och sätta upp servrar med systemarkitektur och förmågan att bygga och leda tekniskt tunga team med både seniora och unga utvecklare.",
            "Kombinerar tekniskt ledarskap med ett pragmatiskt ingenjörsperspektiv och har erfarenhet inom IT-infrastruktur, DevOps, IT-säkerhet samt att driva monitorering, loggning, backup och att drifta IT-tjänster och servrar.",
            "Har många års erfarenhet av att leda agila, tvärfunktionella team, driva igenom arkitekturbeslut, förbättra utvecklingsprocesser samt omsätta verksamhetsbehov till skalbara tekniska lösningar.",
            "Bytech tar konsultuppdrag inom arkitektur, utveckling och tekniskt ledarskap. Förmågan att kunna koordinera och kommunicera i en komplex organisation och skapa personliga kontaktytor skapar en effektiv balans mellan människa och teknik.",
        ],

        ExperienceHeading = "Erfarenhet",
        ExperienceLead = "Över tretton år i roller mellan kod, arkitektur och ledning.",
        Roles =
        [
            new("Technical Project Management Office - IT Infrastructure", "2026 –",
                "Leder och samordnar tekniska IT-infrastrukturprojekt – från behov och beslutsunderlag till införande och uppföljning."),
            new("Senior systemarkitekt", "2026",
                "Drev mjukvaruförändringar från idé till överenskommen systemlösning i en fordonsplattform som delas av flera varumärken."),
            new("R&D-chef, Data & IT-infrastruktur", "2021 – 2026",
                "Byggde upp team och molnbaserade data- och utvecklarplattformar, och ledde IT-styrningen över flera divisioner."),
            new("Konsultchef & teknisk ledare", "2019 – 2021",
                "Ledde seniora mjukvarukonsulter och tog en helt eldriven båtprototyp från integration till första demo för investerare."),
            new("Mjukvaruutvecklare & arkitekt", "2013 – 2019",
                "Styrsystem och mjukvaruarkitektur för el- och hybridfordon – från arbetsmaskiner till lastbilar på elväg – och en patenterad metod för bromsstyrning."),
        ],

        ClientsHeading = "Kunder, Partners & Tidigare bolag",

        RecommendationsHeading = "Rekommendationer",
        RecommendationsLead = "Ord från kollegor, medarbetare och beställare jag har arbetat med.",
        Recommendations =
        [
            new("Christian Westlund", "Senior/Lead Software & Systems Engineer",
            [
                "Jag hade förmånen att ha Benny som chef under min tid som seniorkonsult på ALTEN Sweden.",
                "Det som utmärker Benny är hans öppna sinne, genuina omtanke om människor och förmåga att skapa en arbetsmiljö där andra kan utvecklas och prestera på hög nivå. Han strävade alltid efter att underlätta för mig, såväl professionellt som privat och ge mig bästa möjliga förutsättningar att nå min fulla potential.",
                "Ett konkret exempel som jag uppskattar särskilt är hur han genom sin förståelse och flexibilitet hjälpte mig att hitta ett arbetsupplägg som underlättade min dåvarande familjesituation, samtidigt som jag kunde fortsätta leverera på hög nivå för våra kunder. Hans stöd och förtroende betydde mycket för mig.",
                "För mig är detta ett tydligt exempel på gott ledarskap – att förstå individens behov, undanröja hinder och skapa förutsättningar för andra att prestera på hög nivå. Bennys ledarskap gav mig det stöd och förtroende jag behövde för att fokusera på att leverera högkvalitativa lösningar och skapa värde för våra kunder.",
                "Benny är inte bara en mycket bra chef, utan också en genuint sympatisk och prestigelös person. Jag kan varmt rekommendera Benny som chef och teknisk ledare till organisationer som värdesätter ett modernt, förtroendebaserat ledarskap där människors välmående och starka affärsresultat går hand i hand.",
            ]),
            new("Christer Thorén", "Project Leader",
            [
                "I vår utveckling av lastbilar för elvägar har Benny utvecklat en helt ny styrenhet som är vital för dessa bilar. Dessa lastbilar går nu i trafik med gott resultat. Benny har varit mycket noggrann och samtidigt snabb och lösningsinriktad. Vi är mycket nöjda med hans insats på Scania och kan ge våra fullaste rekommendationer.",
            ]),
            new("Atahan Tolunay", "Head of Engineering",
            [
                "Jag har jobbat med Benny i flera roller: som chefskollega på Alten, tekniskt i produktutvecklingsprojekt som X-Shore, och på senare tid som leverantör till honom för mjukvaruprojekt och -konsulter.",
                "Benny kombinerar ett tydligt och handlingskraftigt ledarskap med en ovanlig helhetsförståelse för teknik, från mjukvara och data till IT-infrastruktur. Han har alltid varit den som identifierat de viktiga sakerna att förbättra i de organisationer han har jobbat i och prioriterat dem. Som beställare är han en av de tydligaste jag har samarbetat med, vilket gör det lätt att leverera rätt team och lösning.",
                "Jag rekommenderar Benny varmt, både som teknisk ledare och som samarbetspartner.",
            ]),
            new("Henrik Berghäll", "Head of Electrical Distribution Systems",
            [
                "Bennys huvudsakliga arbetsuppgifter har varit:",
                "- Funktionsutveckling av regleralgoritmer för drivlina i hjullastare inom underområdet Electromobility",
                "- Kravställning av funktioner och lösningar",
                "- Implementation och test av fordonsburen mjukvara med Matlab/Simulink och relaterade verktyg i Mathworks verktygskedja",
                "Benny har arbetat som utvecklare inom ramen för ett större utvecklingsprojekt. Detta har inneburit självständig planering och drivning av egna arbetsuppgifter inom tilldelat område. Det har också inneburit nära samarbete med medarbetare och projektledare inom såväl egen avdelning som andra avdelningar.",
                "Benny har utfört samtliga ovanstående arbetsuppgifter på ett mycket bra sätt. Jag ger Benny våra allra bästa rekommendationer.",
            ]),
        ],

        ContactHeading = "Har du ett uppdrag i tankarna?",
        ContactLead = "Hör av dig, så tar vi det därifrån.",
        ContactCta = "Kontakta mig på LinkedIn",

        FooterBlurb = "Benny Truongs konsultbolag inom tekniskt ledarskap, mjukvaruutveckling och IT-infrastruktur – med bas i Stockholm.",
        FooterLocation = "Stockholm, Sverige",
        FooterOrgLabel = "Org.nr",
        FooterTaxStatus = "Godkänd för F-skatt",

        NotFoundHeading = "Sidan finns inte",
        NotFoundText = "Sidan du letar efter har flyttat eller har aldrig funnits.",
        NotFoundCta = "Till startsidan",
    };

    public static SiteText En { get; } = new()
    {
        Lang = "en",
        BasePath = "/en",
        OtherLangPath = "/",
        SwitchLanguageLabel = "Byt till svenska",

        PageTitle = "Bytech | Benny Truong – IT & Software Engineering Consultant",
        MetaDescription = "Bytech is Benny Truong's consultancy in Stockholm, Sweden: technical leadership, software development, system architecture, IT infrastructure, DevOps and R&D.",

        NavExpertise = "Expertise",
        NavAbout = "About",
        NavExperience = "Experience",
        NavContact = "Contact",
        MenuLabel = "Menu",

        HeroEyebrow = "Benny Truong · IT and software engineering consultant",
        HeroTitle = "Technical expertise,",
        HeroTitleAccent = "driving ideas to finished products in complex organisations.",
        HeroLead = "Bytech helps organisations build software, teams and platforms that stand the test of time.",
        HeroCta = "Get in touch",

        ExpertiseHeading = "Expertise",
        ExpertiseLead = "Four areas where I make the biggest difference.",
        Areas =
        [
            new("tech-lead", "Tech Lead / Engineering Management",
                "I have led agile, cross-functional teams as R&D manager, consulting manager and technical lead – tying vision, roadmap and backlog into deliveries that hold up.",
                "Leadership · Product ownership · Scrum & SAFe"),
            new("software", "Software Development",
                "From real-time software in C for electrified vehicles to full-stack web in Python. Architecture, requirements and code that can be tested and maintained.",
                "System architecture · Python & C · Embedded systems"),
            new("infrastructure", "IT Infrastructure",
                "Cloud-based platforms and developer environments built as code – with clear governance and security in line with NIS2 and CRA.",
                "Kubernetes & Azure · Infrastructure as Code · CI/CD"),
            new("data-ai", "Data & AI",
                "Shared data and analytics platforms with clear ownership and governance – the foundation data and AI need to create real value.",
                "Data platforms · Analytics · Data governance"),
        ],

        AboutHeading = "About Bytech",
        AboutStatement = "Behind Bytech is Benny Truong – an M.Sc. engineer from KTH with more than 13 years of experience in software development and IT infrastructure.",
        AboutParagraphs =
        [
            "Combines the hands-on ability to write code and set up servers with system architecture and the ability to build and lead technically heavy teams of both senior and junior developers.",
            "Combines technical leadership with a pragmatic engineering perspective, with experience in IT infrastructure, DevOps and IT security, as well as running monitoring, logging, backup and the operation of IT services and servers.",
            "Has many years of experience leading agile, cross-functional teams, driving architecture decisions, improving development processes and turning business needs into scalable technical solutions.",
            "Bytech takes on consulting assignments in architecture, development and technical leadership. The ability to coordinate and communicate in a complex organisation and to build personal relationships creates an effective balance between people and technology.",
        ],

        ExperienceHeading = "Experience",
        ExperienceLead = "More than thirteen years in roles spanning code, architecture and management.",
        Roles =
        [
            new("Technical Project Management Office - IT Infrastructure", "2026 –",
                "Leading and coordinating technical IT infrastructure projects – from needs and decision support to rollout and follow-up."),
            new("Senior Systems Architect", "2026",
                "Drove software changes from idea to agreed system solution in a vehicle platform shared by several brands."),
            new("R&D Manager, Data & IT Infrastructure", "2021 – 2026",
                "Built up teams and cloud-based data and developer platforms, and led IT governance across several divisions."),
            new("Consulting Manager & Technical Lead", "2019 – 2021",
                "Led senior software consultants and took a fully electric boat prototype from integration to its first investor demo."),
            new("Software Developer & Architect", "2013 – 2019",
                "Control systems and software architecture for electric and hybrid vehicles – from construction machines to trucks on electric roads – and a patented brake control method."),
        ],

        ClientsHeading = "Clients, Partners & Previous Companies",

        RecommendationsHeading = "Recommendations",
        RecommendationsLead = "Words from colleagues, team members and clients I have worked with.",
        Recommendations =
        [
            new("Christian Westlund", "Senior/Lead Software & Systems Engineer",
            [
                "I had the privilege of having Benny as my manager during my time as a senior consultant at ALTEN Sweden.",
                "What sets Benny apart is his open mind, his genuine care for people and his ability to create a working environment where others can grow and perform at a high level. He always sought to make things easier for me, professionally as well as privately, and to give me the best possible conditions to reach my full potential.",
                "One concrete example I appreciate in particular is how his understanding and flexibility helped me find a way of working that eased my family situation at the time, while I could keep delivering at a high level for our clients. His support and trust meant a great deal to me.",
                "To me this is a clear example of good leadership – understanding the needs of the individual, removing obstacles and creating the conditions for others to perform at a high level. Benny's leadership gave me the support and trust I needed to focus on delivering high-quality solutions and creating value for our clients.",
                "Benny is not only a very good manager, but also a genuinely likeable and unpretentious person. I warmly recommend Benny as a manager and technical lead to organisations that value modern, trust-based leadership where people's well-being and strong business results go hand in hand.",
            ]),
            new("Christer Thorén", "Project Leader",
            [
                "In our development of trucks for electric roads, Benny developed an entirely new control unit that is vital to these vehicles. The trucks are now running in traffic with good results. Benny has been very thorough and at the same time fast and solution-oriented. We are very pleased with his work at Scania and can give him our fullest recommendation.",
            ]),
            new("Atahan Tolunay", "Head of Engineering",
            [
                "I have worked with Benny in several roles: as a fellow manager at Alten, technically in product development projects such as X-Shore, and more recently as a supplier to him for software projects and consultants.",
                "Benny combines clear and decisive leadership with an unusually complete understanding of technology, from software and data to IT infrastructure. He has always been the one to identify the important things to improve in the organisations he has worked in, and to prioritise them. As a client he is one of the clearest I have worked with, which makes it easy to deliver the right team and the right solution.",
                "I warmly recommend Benny, both as a technical lead and as a partner.",
            ]),
            new("Henrik Berghäll", "Head of Electrical Distribution Systems",
            [
                "Benny's main responsibilities have been:",
                "- Function development of driveline control algorithms for wheel loaders within the Electromobility area",
                "- Specifying requirements for functions and solutions",
                "- Implementation and testing of in-vehicle software with Matlab/Simulink and related tools in the Mathworks toolchain",
                "Benny has worked as a developer within a larger development project. This has meant independently planning and driving his own tasks within his assigned area. It has also meant close collaboration with colleagues and project managers, both within his own department and in others.",
                "Benny has carried out all of the above tasks very well. I give Benny our very best recommendation.",
            ]),
        ],

        ContactHeading = "Have an assignment in mind?",
        ContactLead = "Get in touch and we'll take it from there.",
        ContactCta = "Contact me on LinkedIn",

        FooterBlurb = "Benny Truong's consultancy in technical leadership, software development and IT infrastructure – based in Stockholm.",
        FooterLocation = "Stockholm, Sweden",
        FooterOrgLabel = "Company reg. no.",
        FooterTaxStatus = "Approved for Swedish F-tax",

        NotFoundHeading = "Page not found",
        NotFoundText = "The page you are looking for has moved or never existed.",
        NotFoundCta = "Back to start",
    };
}
