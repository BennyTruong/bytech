namespace Bytech.Web.Content;

/// <summary>A short fact under the profile heading, e.g. "13+ år" with a line of explanation.</summary>
public sealed record ProfileFact(string Value, string Label);

/// <summary>A box in the summary with a heading and a sentence.</summary>
public sealed record ProfileStrength(string Icon, string Title, string Text);

/// <summary>
/// An assignment or a position, shown as a box that opens. <paramref name="Id"/> is the same in
/// both languages, so that open boxes stay open when the language is switched.
/// </summary>
public sealed record ProfileJob(
    string Id, string Company, string Role, string Period, string Summary,
    IReadOnlyList<string> Highlights, string? Result, IReadOnlyList<string> Tags)
{
    /// <summary>The logo from the client list on the main site, or null if there is none.</summary>
    public Client? Logo => SiteText.Clients.FirstOrDefault(client => client.Name == Company);
}

/// <summary>A box of related skills.</summary>
public sealed record ProfileSkillGroup(string Title, IReadOnlyList<string> Skills);

/// <summary>A course or certification. The names are the providers' own, the same in both languages.</summary>
public sealed record ProfileCourse(int Year, string Name, string Area);

/// <summary>
/// All copy on the consultant profile (benny.bytech.se), in one place per language. Shorter than
/// the CV it is based on: contact goes through LinkedIn, and names of suppliers and internal
/// systems at clients are left out.
/// </summary>
public sealed record ProfileText
{
    public required string PageTitle { get; init; }
    public required string MetaDescription { get; init; }

    public required string NavProfile { get; init; }
    public required string NavExperience { get; init; }
    public required string NavSkills { get; init; }
    public required string NavEducation { get; init; }
    public required string NavContact { get; init; }

    public required string HeroEyebrow { get; init; }
    public required string HeroRole { get; init; }
    public required string HeroLead { get; init; }
    public required string HeroPrimaryCta { get; init; }
    public required string HeroSecondaryCta { get; init; }
    public required string PhotoAlt { get; init; }
    public required IReadOnlyList<ProfileFact> Facts { get; init; }

    public required string SummaryHeading { get; init; }
    public required string SummaryStatement { get; init; }
    public required IReadOnlyList<string> SummaryParagraphs { get; init; }
    public required string RolesHeading { get; init; }
    public required IReadOnlyList<string> Roles { get; init; }
    public required string IndustriesHeading { get; init; }
    public required IReadOnlyList<string> Industries { get; init; }
    public required IReadOnlyList<ProfileStrength> Strengths { get; init; }

    public required string ExperienceHeading { get; init; }
    public required string ExperienceLead { get; init; }
    public required string ExpandAll { get; init; }
    public required string CollapseAll { get; init; }
    public required string ResultLabel { get; init; }
    public required IReadOnlyList<ProfileJob> Jobs { get; init; }

    public required string SkillsHeading { get; init; }
    public required string SkillsLead { get; init; }
    public required IReadOnlyList<ProfileSkillGroup> SkillGroups { get; init; }

    public required string SideContactHeading { get; init; }
    public required string SideContactText { get; init; }

    public required string EducationHeading { get; init; }
    public required string EducationLead { get; init; }
    public required string DegreeLabel { get; init; }
    public required string DegreeTitle { get; init; }
    public required string DegreeText { get; init; }
    public required string PatentLabel { get; init; }
    public required string PatentTitle { get; init; }
    public required string PatentText { get; init; }
    public required string CoursesHeading { get; init; }
    public required IReadOnlyList<ProfileCourse> Courses { get; init; }

    public required string ContactHeading { get; init; }
    public required string ContactLead { get; init; }
    public required string RecommendationsCta { get; init; }

    public static ProfileText For(SiteText t) => t.IsEnglish ? En : Sv;

    public static ProfileText Sv { get; } = new()
    {
        PageTitle = "Benny Truong – Konsultprofil | Bytech",
        MetaDescription = "Konsultprofil för Benny Truong på Bytech: R&D-chef, systemarkitekt och teknisk projektledare i Stockholm med över 13 års erfarenhet av mjukvara, data och IT-infrastruktur.",

        NavProfile = "Profil",
        NavExperience = "Erfarenhet",
        NavSkills = "Kompetens",
        NavEducation = "Utbildning",
        NavContact = "Kontakt",

        HeroEyebrow = "Konsultprofil",
        HeroRole = "R&D-chef, systemarkitekt och teknisk projektledare",
        HeroLead = "Jag leder tekniska team, tar ansvar för arkitekturen och går själv ner i detaljerna när det behövs.",
        HeroPrimaryCta = "Ta kontakt",
        HeroSecondaryCta = "Se erfarenhet",
        PhotoAlt = "Porträtt av Benny Truong",
        Facts =
        [
            new("13+ år", "inom mjukvara, data och IT"),
            new("Civilingenjör", "KTH, Software Engineering"),
            new("Stockholm", "är min bas"),
            new("Svenska & engelska", "modersmål och flytande"),
        ],

        SummaryHeading = "Profil",
        SummaryStatement = "Jag har arbetat som utvecklare, arkitekt och chef, och rör mig vant mellan rollerna.",
        SummaryParagraphs =
        [
            "Jag började med styrsystem för elfordon och har sedan dess lett konsulter, utvecklingsteam och en R&D-grupp. Därför kan jag prata kod med utvecklare, krav med projektledare och prioriteringar med ledningen.",
            "De senaste åren har jag framför allt byggt gemensamma dataplattformar och IT-infrastruktur, med ansvar för både teamen och de tekniska vägvalen.",
        ],
        RolesHeading = "Roller jag tar",
        Roles = ["Teknisk projektledare", "Systemarkitekt", "R&D-chef", "Tech lead", "Produktägare"],
        IndustriesHeading = "Branscher jag kan",
        Industries = ["Fordon", "Elektronikproduktion", "Anläggningsmaskiner", "Eldrivna båtar", "Sportteknik"],
        Strengths =
        [
            new("team", "Leder team",
                "Prioriterar backloggen, håller i sprintplaneringen och ser till att roadmap och team drar åt samma håll."),
            new("blueprint", "Sätter arkitekturen",
                "Gör behov till krav, gränssnitt och en systemlösning som både utvecklare och beställare står bakom."),
            new("server", "Bygger plattformar",
                "Kubernetes, CI/CD och infrastruktur som kod, med övervakning, loggning, backup och säkerhet på plats."),
        ],

        ExperienceHeading = "Erfarenhet",
        ExperienceLead = "Öppna en roll för att se vad jag gjorde och vad det ledde till.",
        ExpandAll = "Visa alla",
        CollapseAll = "Dölj alla",
        ResultLabel = "Resultat",
        Jobs =
        [
            new("toptracer", "Toptracer", "Teknisk projektledare, IT", "Okt 2026 – pågående",
                "Bygger upp processen som kvalificerar IT-infrastrukturen bakom bollspårning i realtid, innan den når drift och kunder.",
                [
                    "Tog fram en kvalificeringsprocess i fem faser med beslutsgrindar, tydliga leveranser och en väg för omkvalificering.",
                    "Samordnar infrastruktur, drift, algoritm- och hårdvaruteam, produktledning och leverantörer utan formellt mandat.",
                    "Byggde en testrigg för två nya serverplattformar och mätte dem under realistisk last för att hitta flaskhalsarna.",
                    "Skrev kravspecifikationen för IT-infrastrukturen utifrån mätdata, med tydliga verifieringsmetoder.",
                ],
                null,
                ["Kravspecifikation", "Prestandaanalys", "K3s & Helm", "Nätverk", "Leverantörsdialog"]),

            new("traton", "Traton", "Senior systemarkitekt", "Jun 2026 – nov 2026",
                "Drev mjukvaruförändringar från idé till överenskommen systemlösning i en fordonsplattform som delas av Scania, MAN och International.",
                [
                    "Ledde diskussionerna om vad som skulle ändras, vilka system som påverkades och hur bakåtkompatibiliteten skulle säkras.",
                    "Tog fram systemkoncept med principer, gränssnitt och meddelanden som utvecklare och beställare kunde enas kring.",
                    "Dokumenterade besluten i kundens arkitekturverktyg så att de går att spåra vid nästa förändring.",
                    "Gjorde komplexa systemfrågor begripliga för både tekniska och mindre tekniska intressenter.",
                ],
                null,
                ["Systemarkitektur", "Software Defined Vehicle", "CAN & Ethernet", "SAFe"]),

            new("bytech", "Bytech", "Grundare", "Mar 2026 – pågående",
                "Driver eget teknik- och konsultbolag som också utvecklar användarvänliga bokningssystem online.",
                [
                    "Utvecklar och driftar containeriserade fullstack-tjänster och webbplatser.",
                    "Bygger centraliserade lösningar för media och lagring.",
                    "Håller tjänsterna säkra med minimal exponering, segmentering, backup och ändringar som går att rulla tillbaka.",
                ],
                null,
                ["Blazor & .NET", "Kubernetes", "Docker", "Traefik", "Cloudflare", "Linux"]),

            new("mycronic", "Mycronic", "R&D-chef, Data & IT-infrastruktur", "Aug 2021 – jun 2026",
                "Byggde upp och ledde team inom mjukvara, data och IT-infrastruktur på en global leverantör till elektronikindustrin.",
                [
                    "Skalade upp teamen bakom utvecklarplattformar och kundnära system, med fokus på personalledning och struktur.",
                    "Ledde utvecklingen av molnbaserade plattformar i Azure med Python, C, Terraform, Ansible och Kubernetes.",
                    "Ledde styrgruppen för IT governance, med frågor som datapolicyer, informationssäkerhet och ansvarsfördelning.",
                    "Såg till att produktkrav och arbetssätt låg i linje med CRA och NIS2.",
                    "Var produktägare och leveransansvarig: prioriterade backloggen, ritade systemarkitekturer och godkände kravdokument.",
                ],
                "Högre utvecklarproduktivitet, plattformar som gick att skala och robusta, datadrivna lösningar till kund.",
                ["Personalledning", "Produktägarskap", "Azure", "Terraform & Ansible", "IT governance", "CRA & NIS2"]),

            new("alten", "Alten", "Konsultchef, mjukvara & inbyggda system", "Jan 2019 – aug 2021",
                "Ledde seniora mjukvarukonsulter och hjälpte kunder att göra behov till strukturerade mjukvaruleveranser.",
                [
                    "Ledde och coachade seniora konsulter i utvecklingsprojekt för mjukvara och inbyggda system.",
                    "Höll tekniska workshops där system- och funktionsbehov blev krav och arkitekturinriktning.",
                    "Hade affärsansvar för ett mjukvaruteam som levererade till IT- och teknikkunder.",
                ],
                "Mer förutsägbara leveranser och bättre samordning mellan tekniska lösningar och kundernas mål.",
                ["Konsultledning", "Affärsansvar", "Workshops", "Kravställning"]),

            new("x-shore", "X Shore", "Teknisk ledare", "Aug 2020 – maj 2021",
                "Ledde systemintegrationen av bolagets första helt eldrivna båtprototyp, som en del av chefsrollen på Alten.",
                [
                    "Integrerade batterihantering, elmotordrift och styrmjukvara över CAN.",
                    "Utvecklade inbyggd mjukvara i C och Python.",
                    "Samordnade valideringen i testriggar och i praktiska tester.",
                ],
                "Den allra första demoprototypen blev klar och visades upp för investerare i Palma, Spanien.",
                ["Systemintegration", "C & Python", "CAN", "Batterihantering"]),

            new("scania", "Scania", "Mjukvaruutvecklare & arkitekt", "Feb 2017 – jan 2019",
                "Utvecklade styrsystem för el- och hybridfordon och ansvarade för mjukvaruarkitekturen i ellastbilarna på tyska elvägar.",
                [
                    "Designade mjukvaruarkitektur och styrlogik för CAN- och AUTOSAR-baserade fordonsnätverk.",
                    "Utvecklade realtidsmjukvara i C och Python, inklusive diagnostik över OBD och CAN.",
                    "Arbetade med kravhantering och funktionell säkerhet enligt ISO 26262.",
                    "Validerade med SIL och HIL, på testbana och i verkliga fordon.",
                ],
                "Robust och testbar styrmjukvara för tunga elfordon, både i prototyper och i produktionsnära miljö.",
                ["C & Python", "AUTOSAR", "ISO 26262", "MATLAB/Simulink", "CANoe"]),

            new("volvo", "Volvo", "Mjukvaruutvecklare", "Jun 2013 – feb 2017",
                "Utvecklade mjukvara och algoritmer för eldrivna arbetsmaskiner och var systemägare för Traction Control.",
                [
                    "Skrev mjukvara i C för elektriska drivlinor, med kommunikation över CAN och LIN.",
                    "Designade och verifierade funktioner i MATLAB/Simulink i linje med AUTOSAR.",
                    "Testade med SIL och HIL och arbetade enligt ISO 26262 och MISRA.",
                ],
                "Bättre fordonsprestanda och bidrag till patenterad drivlinefunktionalitet.",
                ["C", "MATLAB/Simulink", "Regleralgoritmer", "SIL & HIL", "MISRA"]),

            new("assa-abloy", "Assa Abloy", "Testutvecklare, praktik", "Maj 2012 – sep 2012",
                "Utvecklade en testrigg för hållbarhetstest av dörrlås och cylindrar.",
                [
                    "Drev projektet individuellt, med fokus på repeterbara tester (HIL).",
                ],
                null,
                ["Testrigg", "HIL"]),
        ],

        SkillsHeading = "Kompetens",
        SkillsLead = "Verktyg, tekniker och metoder jag har arbetat med.",
        SkillGroups =
        [
            new("Ledarskap & metod",
                ["Teamledarskap", "Produktägarskap", "Teknisk projektledning", "Roadmap & backlogg", "Kravställning", "Scrum", "SAFe", "Jira"]),
            new("Arkitektur & utveckling",
                ["Systemarkitektur", "Mjukvaruarkitektur", "Python", "C", "Django", "Blazor & .NET", "Git & GitLab"]),
            new("Infrastruktur & DevOps",
                ["Kubernetes", "Docker", "Azure", "Terraform", "Ansible", "Helm", "CI/CD", "Traefik", "Linux"]),
            new("Data & AI",
                ["Dataplattformar", "Datastyrning", "Dashboards", "Claude Code", "ChatGPT & Codex", "Ollama", "LM Studio"]),
            new("Inbyggda system & fordon",
                ["Realtidsmjukvara", "CAN & LIN", "AUTOSAR", "MATLAB/Simulink", "SIL & HIL", "CANoe & CANalyzer"]),
            new("Säkerhet & drift",
                ["IT governance", "NIS2", "CRA", "ISO 26262", "Nätverk & VLAN", "Övervakning & loggning", "Backup"]),
        ],

        SideContactHeading = "Behöver ni någon som kan både tekniken och teamet?",
        SideContactText = "Jag tar konsultuppdrag via Bytech.",

        EducationHeading = "Utbildning & utveckling",
        EducationLead = "En teknisk grund från KTH, påbyggd med ledarskap och systems engineering.",
        DegreeLabel = "KTH Kungliga Tekniska högskolan · 2009\u00A0–\u00A02014",
        DegreeTitle = "Civilingenjör, Software Engineering",
        DegreeText = "Masterexamen med ett examensarbete som lade grunden till en uppfinning.",
        PatentLabel = "Uppfinning · 2016",
        PatentTitle = "Metod för styrning av bromskrafter hos en arbetsmaskin",
        PatentText = "Bygger på resultaten från mitt examensarbete.",
        CoursesHeading = "Kurser & certifieringar",
        Courses =
        [
            new(2016, "Systems Engineering Basics (INCOSE CSEP)", "Systems engineering"),
            new(2020, "Project Management Fundamentals", "Projektledning"),
            new(2022, "Emerge Leadership Program", "Ledarskap"),
            new(2023, "Tailored Leadership & Communication Program", "Ledarskap & kommunikation"),
            new(2025, "Personal Leadership – The Art of Leading", "Ledarskap"),
        ],

        ContactHeading = "Ska vi arbeta tillsammans?",
        ContactLead = "Berätta kort om uppdraget, så återkommer jag.",
        RecommendationsCta = "Läs rekommendationer",
    };

    public static ProfileText En { get; } = new()
    {
        PageTitle = "Benny Truong – Consultant Profile | Bytech",
        MetaDescription = "Consultant profile of Benny Truong at Bytech: R&D manager, systems architect and technical project manager in Stockholm with more than 13 years in software, data and IT infrastructure.",

        NavProfile = "Profile",
        NavExperience = "Experience",
        NavSkills = "Skills",
        NavEducation = "Education",
        NavContact = "Contact",

        HeroEyebrow = "Consultant profile",
        HeroRole = "R&D manager, systems architect and technical project manager",
        HeroLead = "I lead technical teams, take responsibility for the architecture and get into the details myself when it is needed.",
        HeroPrimaryCta = "Get in touch",
        HeroSecondaryCta = "See experience",
        PhotoAlt = "Portrait of Benny Truong",
        Facts =
        [
            new("13+ years", "in software, data and IT"),
            new("M.Sc. engineer", "KTH, Software Engineering"),
            new("Stockholm", "is where I am based"),
            new("Swedish & English", "native and fluent"),
        ],

        SummaryHeading = "Profile",
        SummaryStatement = "I have worked as a developer, an architect and a manager, and I move easily between the roles.",
        SummaryParagraphs =
        [
            "I started out with control systems for electric vehicles and have since led consultants, development teams and an R&D group. That is why I can talk code with developers, requirements with project managers and priorities with senior management.",
            "In recent years I have mainly built shared data platforms and IT infrastructure, responsible for both the teams and the technical choices.",
        ],
        RolesHeading = "Roles I take on",
        Roles = ["Technical project manager", "Systems architect", "R&D manager", "Tech lead", "Product owner"],
        IndustriesHeading = "Industries I know",
        Industries = ["Automotive", "Electronics manufacturing", "Construction machines", "Electric boats", "Sports technology"],
        Strengths =
        [
            new("team", "Leading teams",
                "I prioritise the backlog, run sprint planning and keep the roadmap and the teams pulling in the same direction."),
            new("blueprint", "Setting the architecture",
                "I turn needs into requirements, interfaces and a system solution that developers and clients both stand behind."),
            new("server", "Building platforms",
                "Kubernetes, CI/CD and infrastructure as code, with monitoring, logging, backup and security in place."),
        ],

        ExperienceHeading = "Experience",
        ExperienceLead = "Open a role to see what I did and what it led to.",
        ExpandAll = "Show all",
        CollapseAll = "Hide all",
        ResultLabel = "Result",
        Jobs =
        [
            new("toptracer", "Toptracer", "Technical Project Manager, IT", "Oct 2026 – present",
                "Building the process that qualifies the IT infrastructure behind real-time ball tracking, before it reaches operations and customers.",
                [
                    "Developed a five-phase qualification process with decision gates, clear deliverables and a path for requalification.",
                    "Coordinate infrastructure, operations, algorithm and hardware teams, product management and suppliers without formal authority.",
                    "Built a test rig for two new server platforms and measured them under realistic load to find the bottlenecks.",
                    "Wrote the requirements specification for the IT infrastructure from measured data, with clear verification methods.",
                ],
                null,
                ["Requirements", "Performance analysis", "K3s & Helm", "Networking", "Supplier dialogue"]),

            new("traton", "Traton", "Senior Systems Architect", "Jun 2026 – Nov 2026",
                "Drove software changes from idea to agreed system solution in a vehicle platform shared by Scania, MAN and International.",
                [
                    "Led the discussions on what had to change, which systems were affected and how to secure backward compatibility.",
                    "Developed system concepts with principles, interfaces and messages that developers and requesters could agree on.",
                    "Documented the decisions in the client's architecture tools so they can be traced when the next change comes.",
                    "Made complex system issues clear to both technical and less technical stakeholders.",
                ],
                null,
                ["System architecture", "Software Defined Vehicle", "CAN & Ethernet", "SAFe"]),

            new("bytech", "Bytech", "Founder", "Mar 2026 – present",
                "Running my own technology and consulting company, which also develops user-friendly online booking systems.",
                [
                    "Develop and operate containerised full-stack services and websites.",
                    "Build centralised solutions for media and storage.",
                    "Keep the services secure with minimal exposure, segmentation, backups and changes that can be rolled back.",
                ],
                null,
                ["Blazor & .NET", "Kubernetes", "Docker", "Traefik", "Cloudflare", "Linux"]),

            new("mycronic", "Mycronic", "R&D Manager, Data & IT Infrastructure", "Aug 2021 – Jun 2026",
                "Built up and led teams in software, data and IT infrastructure at a global supplier to the electronics industry.",
                [
                    "Scaled up the teams behind developer platforms and customer-oriented systems, with a focus on people management and structure.",
                    "Led the development of cloud-based platforms in Azure with Python, C, Terraform, Ansible and Kubernetes.",
                    "Led the IT governance steering group, covering data policies, information security and the division of responsibilities.",
                    "Made sure product requirements and ways of working were in line with the CRA and NIS2.",
                    "Served as product owner and delivery manager: prioritised the backlog, designed system architectures and approved requirements.",
                ],
                "Higher developer productivity, platforms that could scale and robust, data-driven solutions for customers.",
                ["People management", "Product ownership", "Azure", "Terraform & Ansible", "IT governance", "CRA & NIS2"]),

            new("alten", "Alten", "Consulting Manager, Software & Embedded Systems", "Jan 2019 – Aug 2021",
                "Led senior software consultants and helped clients turn needs into structured software deliveries.",
                [
                    "Led and coached senior consultants in development projects for software and embedded systems.",
                    "Ran technical workshops where system and functional needs became requirements and architectural direction.",
                    "Held business responsibility for a software team delivering to IT and technology clients.",
                ],
                "More predictable deliveries and better alignment between technical solutions and the clients' goals.",
                ["Consulting management", "Business responsibility", "Workshops", "Requirements"]),

            new("x-shore", "X Shore", "Technical Lead", "Aug 2020 – May 2021",
                "Led the system integration of the company's first fully electric boat prototype, as part of the manager role at Alten.",
                [
                    "Integrated battery management, electric motor drives and control software over CAN.",
                    "Developed embedded software in C and Python.",
                    "Coordinated validation on test rigs and in practical trials.",
                ],
                "The very first demo prototype was completed and presented to investors in Palma, Spain.",
                ["System integration", "C & Python", "CAN", "Battery management"]),

            new("scania", "Scania", "Software Developer & Architect", "Feb 2017 – Jan 2019",
                "Developed control systems for electric and hybrid vehicles and was responsible for the software architecture of the electric trucks on German eHighways.",
                [
                    "Designed software architecture and control logic for CAN- and AUTOSAR-based vehicle networks.",
                    "Developed real-time software in C and Python, including diagnostics over OBD and CAN.",
                    "Worked with requirements management and functional safety according to ISO 26262.",
                    "Validated with SIL and HIL, on a test track and in real vehicles.",
                ],
                "Robust and testable control software for heavy electric vehicles, in prototypes and in production-oriented environments.",
                ["C & Python", "AUTOSAR", "ISO 26262", "MATLAB/Simulink", "CANoe"]),

            new("volvo", "Volvo", "Software Developer", "Jun 2013 – Feb 2017",
                "Developed software and algorithms for electric construction machines and was system owner for Traction Control.",
                [
                    "Wrote software in C for electric powertrains, communicating over CAN and LIN.",
                    "Designed and verified functions in MATLAB/Simulink in line with AUTOSAR.",
                    "Tested with SIL and HIL and worked according to ISO 26262 and MISRA.",
                ],
                "Better vehicle performance and contributions to patented powertrain functionality.",
                ["C", "MATLAB/Simulink", "Control algorithms", "SIL & HIL", "MISRA"]),

            new("assa-abloy", "Assa Abloy", "Test Developer, internship", "May 2012 – Sep 2012",
                "Developed a test rig for durability testing of door locks and cylinders.",
                [
                    "Ran the project individually, with a focus on repeatable testing (HIL).",
                ],
                null,
                ["Test rig", "HIL"]),
        ],

        SkillsHeading = "Skills",
        SkillsLead = "Tools, technologies and methods I have worked with.",
        SkillGroups =
        [
            new("Leadership & methods",
                ["Team leadership", "Product ownership", "Technical project management", "Roadmap & backlog", "Requirements", "Scrum", "SAFe", "Jira"]),
            new("Architecture & development",
                ["System architecture", "Software architecture", "Python", "C", "Django", "Blazor & .NET", "Git & GitLab"]),
            new("Infrastructure & DevOps",
                ["Kubernetes", "Docker", "Azure", "Terraform", "Ansible", "Helm", "CI/CD", "Traefik", "Linux"]),
            new("Data & AI",
                ["Data platforms", "Data governance", "Dashboards", "Claude Code", "ChatGPT & Codex", "Ollama", "LM Studio"]),
            new("Embedded systems & vehicles",
                ["Real-time software", "CAN & LIN", "AUTOSAR", "MATLAB/Simulink", "SIL & HIL", "CANoe & CANalyzer"]),
            new("Security & operations",
                ["IT governance", "NIS2", "CRA", "ISO 26262", "Networks & VLAN", "Monitoring & logging", "Backup"]),
        ],

        SideContactHeading = "Need someone who knows both the technology and the team?",
        SideContactText = "I take on consulting assignments through Bytech.",

        EducationHeading = "Education & development",
        EducationLead = "A technical foundation from KTH, extended with leadership and systems engineering.",
        DegreeLabel = "KTH Royal Institute of Technology · 2009\u00A0–\u00A02014",
        DegreeTitle = "M.Sc. in Engineering, Software Engineering",
        DegreeText = "A master's degree with a thesis that laid the foundation for an invention.",
        PatentLabel = "Invention · 2016",
        PatentTitle = "Method for controlling brake forces of a working machine",
        PatentText = "Based on the results of my master's thesis.",
        CoursesHeading = "Courses & certifications",
        Courses =
        [
            new(2016, "Systems Engineering Basics (INCOSE CSEP)", "Systems engineering"),
            new(2020, "Project Management Fundamentals", "Project management"),
            new(2022, "Emerge Leadership Program", "Leadership"),
            new(2023, "Tailored Leadership & Communication Program", "Leadership & communication"),
            new(2025, "Personal Leadership – The Art of Leading", "Leadership"),
        ],

        ContactHeading = "Shall we work together?",
        ContactLead = "Tell me briefly about the assignment and I will get back to you.",
        RecommendationsCta = "Read recommendations",
    };
}
