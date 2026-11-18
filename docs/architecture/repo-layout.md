# Repo layout

Decided 2026-11-01: feature-first, with solution folders that mirror the file system.

```
GSBC.ChurchApp.slnx            solution folders = the folders below
Directory.Build.props          shared settings, the AOT rules (SPEC §9)
Directory.Build.targets        AOT scope per project kind, trimmer rooting for page modules
Directory.Packages.props       every package version, in one place
global.json                    the SDK (10.0.401, Homebrew's; SPEC §9)

src/
  Platform/                    what every feature stands on; never feature code
    GSBC.ChurchApp.Platform.Common          (AOT) church time, small shared types, QR codes and PDFs
    GSBC.ChurchApp.Platform.Permissions     (AOT) permission nodes, scopes, the matcher
    GSBC.ChurchApp.Platform.Contracts       (AOT) Sync contracts, service tiers
    GSBC.ChurchApp.Platform.Client          (AOT) module registration, sync reader, access checks
    GSBC.ChurchApp.Platform.Ui              (AOT) the shared component library
    GSBC.ChurchApp.Platform.Api             gRPC hosting, tiers, access enforcement, Sync
    GSBC.ChurchApp.Platform.Data            EF Core conventions, the feed change log, NOTIFY
    GSBC.ChurchApp.Platform.Storage         S3-compatible blobs (R2), Dropbox
  Features/
    Accounts/                  sign-in state, passkeys, sessions, invitations
    Access/                    roles, assignments, the permission catalogue
    <Feature>/
      GSBC.ChurchApp.Features.<Feature>.Contracts   (AOT) messages, [Service] interfaces, permissions
      GSBC.ChurchApp.Features.<Feature>.Api         services, EF Core, feeds
      GSBC.ChurchApp.Features.<Feature>.Client      (AOT) calls, feed readers, shared components
      GSBC.ChurchApp.Features.<Feature>.App         (AOT) phone pages
      GSBC.ChurchApp.Features.<Feature>.Admin       (AOT-checked) desktop staff pages
  Hosts/
    GSBC.ChurchApp.Hosts.Gateway            YARP BFF, passkey ceremonies, serves Admin
    GSBC.ChurchApp.Hosts.Api                cluster-internal gRPC API
    GSBC.ChurchApp.Hosts.Migrator           applies every feature's migrations, then exits
    GSBC.ChurchApp.Hosts.Admin              Blazor WASM, not AOT
    GSBC.ChurchApp.Hosts.AppHost            Aspire, local development only
    App/
      GSBC.ChurchApp.Hosts.App              Blazor WASM AOT
      shell/                                Capacitor (iOS now; Android later); ios/environments/ per app
      native/data-layer/                    the one native plugin (SPEC §5)

tests/                         mirrors src/
  Architecture/GSBC.ChurchApp.Architecture.Tests     the rules below, as tests
  Platform/GSBC.ChurchApp.Platform.<X>.Tests
  Features/<Feature>/GSBC.ChurchApp.Features.<Feature>.<Part>.Tests
  Testing/GSBC.ChurchApp.Testing                     shared by the tests: databases, buckets, the clock (testing.md)

tools/access/                  make-owner.sh makes the first Owner (access.md)
tools/aot-warnings/            check.sh publishes the app and checks its warning baseline (SPEC §9)
tools/containers/              publish.sh builds the API, gateway, migrator and website images (environments.md)
tools/dev/                     copy-main-db.sh copies the main checkout's database into a worktree; feed.sh
tools/dev-proxy/               the dev tunnel and check-caching.sh (offline-and-caching.md)
tools/docs/                    architecture.py redraws the picture below; check-links.py checks the docs' links and paths
tools/health/                  errors.sh reads App health from the terminal (analytics.md)
tools/ios/                     deploy.sh installs GSBC Dev on a phone; environment-icons.py
tools/release-notes/           release.sh and the TestFlight What to Test tools (changelog.md)
changelog/                     release notes, one file per change (changelog.md)
.github/workflows/             ci.yml, uat-backend.yml, testflight-uat.yml (environments.md)
.config/dotnet-tools.json      dotnet-ef
.editorconfig                  code style and the IDE's warning levels; GSBC.ChurchApp.slnx.DotSettings holds Rider's
docs/                          architecture/, features/ (one per feature), the spec's detail
DESIGN.md, PRODUCT.md          the design system and the product brief
spikes/                        frozen; reference only, not in the solution
reference/                     gitignored; the church's own files (logo pack, flyers, site plan)
```

## The projects

![How the pieces fit: the phone and the admin panel call the gateway, which forwards gRPC to the API and Postgres; the code is split into features and platform](architecture.svg)

The picture is drawn from the projects on disk by `tools/docs/architecture.py`; run it after adding,
removing or renaming a project. `Architecture.Tests` (`ProjectMapRules`) keeps all of this current: a
project missing from the picture, the diagram or the table below, or shown but gone, fails the
build. In the diagram below, arrows are project references.

```mermaid
flowchart LR
    subgraph Hosts
        HostsApp["Hosts.App"]
        HostsAdmin["Hosts.Admin"]
        HostsGateway["Hosts.Gateway"]
        HostsApi["Hosts.Api"]
        HostsMigrator["Hosts.Migrator"]
        HostsWebsite["Hosts.Website"]
        HostsAppHost["Hosts.AppHost"]
    end

    subgraph Accounts["Features / Accounts"]
        AccountsApp["Features.Accounts.App"]
        AccountsAdmin["Features.Accounts.Admin"]
        AccountsClient["Features.Accounts.Client"]
        AccountsApi["Features.Accounts.Api"]
        AccountsData["Features.Accounts.Data"]
        AccountsGateway["Features.Accounts.Gateway"]
        AccountsContracts["Features.Accounts.Contracts"]
    end

    subgraph Access["Features / Access"]
        AccessAdmin["Features.Access.Admin"]
        AccessClient["Features.Access.Client"]
        AccessApi["Features.Access.Api"]
        AccessContracts["Features.Access.Contracts"]
    end

    subgraph Configuration["Features / Configuration"]
        ConfigurationApp["Features.Configuration.App"]
        ConfigurationAdmin["Features.Configuration.Admin"]
        ConfigurationClient["Features.Configuration.Client"]
        ConfigurationApi["Features.Configuration.Api"]
        ConfigurationContracts["Features.Configuration.Contracts"]
    end

    subgraph Media["Features / Media"]
        MediaAdmin["Features.Media.Admin"]
        MediaClient["Features.Media.Client"]
        MediaApi["Features.Media.Api"]
        MediaContracts["Features.Media.Contracts"]
    end

    subgraph Analytics["Features / Analytics"]
        AnalyticsApp["Features.Analytics.App"]
        AnalyticsAdmin["Features.Analytics.Admin"]
        AnalyticsClient["Features.Analytics.Client"]
        AnalyticsApi["Features.Analytics.Api"]
        AnalyticsContracts["Features.Analytics.Contracts"]
    end

    subgraph Notifications["Features / Notifications"]
        NotificationsApp["Features.Notifications.App"]
        NotificationsAdmin["Features.Notifications.Admin"]
        NotificationsClient["Features.Notifications.Client"]
        NotificationsApi["Features.Notifications.Api"]
        NotificationsContracts["Features.Notifications.Contracts"]
    end

    subgraph Ministries["Features / Ministries"]
        MinistriesApp["Features.Ministries.App"]
        MinistriesAdmin["Features.Ministries.Admin"]
        MinistriesClient["Features.Ministries.Client"]
        MinistriesApi["Features.Ministries.Api"]
        MinistriesContracts["Features.Ministries.Contracts"]
    end

    subgraph News["Features / News"]
        NewsApp["Features.News.App"]
        NewsAdmin["Features.News.Admin"]
        NewsClient["Features.News.Client"]
        NewsApi["Features.News.Api"]
        NewsContracts["Features.News.Contracts"]
    end

    subgraph Prayer["Features / Prayer"]
        PrayerApp["Features.Prayer.App"]
        PrayerAdmin["Features.Prayer.Admin"]
        PrayerClient["Features.Prayer.Client"]
        PrayerApi["Features.Prayer.Api"]
        PrayerContracts["Features.Prayer.Contracts"]
    end

    subgraph Outreach["Features / Outreach"]
        OutreachApp["Features.Outreach.App"]
        OutreachAdmin["Features.Outreach.Admin"]
        OutreachClient["Features.Outreach.Client"]
        OutreachApi["Features.Outreach.Api"]
        OutreachContracts["Features.Outreach.Contracts"]
        OutreachMapsApi["Features.Outreach.Maps.Api"]
        OutreachMapsContracts["Features.Outreach.Maps.Contracts"]
        OutreachRouting["Features.Outreach.Routing"]
    end

    subgraph Feedback["Features / Feedback"]
        FeedbackApp["Features.Feedback.App"]
        FeedbackAdmin["Features.Feedback.Admin"]
        FeedbackClient["Features.Feedback.Client"]
        FeedbackApi["Features.Feedback.Api"]
        FeedbackContracts["Features.Feedback.Contracts"]
    end

    subgraph Rosters["Features / Rosters"]
        RostersApp["Features.Rosters.App"]
        RostersAdmin["Features.Rosters.Admin"]
        RostersClient["Features.Rosters.Client"]
        RostersApi["Features.Rosters.Api"]
        RostersContracts["Features.Rosters.Contracts"]
    end

    subgraph Chats["Features / Chats"]
        ChatsApp["Features.Chats.App"]
        ChatsAdmin["Features.Chats.Admin"]
        ChatsClient["Features.Chats.Client"]
        ChatsApi["Features.Chats.Api"]
        ChatsContracts["Features.Chats.Contracts"]
    end

    subgraph People["Features / People"]
        PeopleApp["Features.People.App"]
        PeopleAdmin["Features.People.Admin"]
        PeopleClient["Features.People.Client"]
        PeopleApi["Features.People.Api"]
        PeopleContracts["Features.People.Contracts"]
    end

    subgraph Sermons["Features / Sermons"]
        SermonsApp["Features.Sermons.App"]
        SermonsAdmin["Features.Sermons.Admin"]
        SermonsClient["Features.Sermons.Client"]
        SermonsApi["Features.Sermons.Api"]
        SermonsContracts["Features.Sermons.Contracts"]
        SermonsImportAdmin["Features.Sermons.Import.Admin"]
        SermonsImportApi["Features.Sermons.Import.Api"]
        SermonsImportContracts["Features.Sermons.Import.Contracts"]
    end

    subgraph Events["Features / Events"]
        EventsApp["Features.Events.App"]
        EventsAdmin["Features.Events.Admin"]
        EventsClient["Features.Events.Client"]
        EventsApi["Features.Events.Api"]
        EventsGateway["Features.Events.Gateway"]
        EventsContracts["Features.Events.Contracts"]
    end

    subgraph ReleaseNotes["Features / ReleaseNotes"]
        ReleaseNotesApp["Features.ReleaseNotes.App"]
        ReleaseNotesGenerator["Features.ReleaseNotes.Generator"]
    end

    subgraph Platform
        PlatformUi["Platform.Ui"]
        PlatformClient["Platform.Client"]
        PlatformApi["Platform.Api"]
        PlatformData["Platform.Data"]
        PlatformContracts["Platform.Contracts"]
        PlatformPermissions["Platform.Permissions"]
        PlatformCommon["Platform.Common"]
        PlatformStorage["Platform.Storage"]
    end

    subgraph Tests
        ArchitectureTests["Architecture.Tests"]
        PermissionsTests["Platform.Permissions.Tests"]
        CommonTests["Platform.Common.Tests"]
        ContractsTests["Platform.Contracts.Tests"]
        ApiTests["Platform.Api.Tests"]
        GatewayTests["Features.Accounts.Gateway.Tests"]
        AccountsApiTests["Features.Accounts.Api.Tests"]
        AccessTests["Features.Access.Api.Tests"]
        ConfigurationTests["Features.Configuration.Api.Tests"]
        MediaTests["Features.Media.Api.Tests"]
        AnalyticsTests["Features.Analytics.Api.Tests"]
        NotificationsTests["Features.Notifications.Api.Tests"]
        PeopleTests["Features.People.Api.Tests"]
        MinistriesTests["Features.Ministries.Api.Tests"]
        NewsTests["Features.News.Api.Tests"]
        NewsClientTests["Features.News.Client.Tests"]
        PrayerTests["Features.Prayer.Api.Tests"]
        OutreachTests["Features.Outreach.Api.Tests"]
        FeedbackTests["Features.Feedback.Api.Tests"]
        RostersTests["Features.Rosters.Api.Tests"]
        ChatsTests["Features.Chats.Api.Tests"]
        SermonsTests["Features.Sermons.Api.Tests"]
        SermonsImportTests["Features.Sermons.Import.Api.Tests"]
        EventsTests["Features.Events.Api.Tests"]
        EventsClientTests["Features.Events.Client.Tests"]
        ReleaseNotesTests["Features.ReleaseNotes.App.Tests"]
        OutreachClientTests["Features.Outreach.Client.Tests"]
        OutreachMapsTests["Features.Outreach.Maps.Api.Tests"]
        OutreachRoutingTests["Features.Outreach.Routing.Tests"]
        WebsiteTests["Hosts.Website.Tests"]
        Testing["Testing"]
    end

    HostsAppHost --> HostsApi & HostsGateway & HostsMigrator & HostsWebsite
    HostsWebsite --> SermonsClient & EventsClient
    HostsGateway --> HostsAdmin & AccountsGateway & EventsGateway
    HostsApp --> AccountsApp & AccessClient & PeopleApp & MinistriesApp & NewsApp & PrayerApp & OutreachApp & FeedbackApp & RostersApp & ConfigurationApp & PlatformUi & MediaClient & ReleaseNotesApp & AnalyticsApp & NotificationsApp & SermonsApp & EventsApp
    HostsAdmin --> PlatformUi & AccountsAdmin & AccessAdmin & PeopleAdmin & MinistriesAdmin & NewsAdmin & PrayerAdmin & OutreachAdmin & FeedbackAdmin & RostersAdmin & ConfigurationAdmin & MediaAdmin & AnalyticsAdmin & NotificationsAdmin & SermonsAdmin & SermonsImportAdmin & EventsAdmin
    HostsApi --> AccountsApi & AccessApi & PeopleApi & MinistriesApi & NewsApi & PrayerApi & OutreachApi & FeedbackApi & RostersApi & ConfigurationApi & MediaApi & AnalyticsApi & NotificationsApi & SermonsApi & SermonsImportApi & EventsApi & OutreachMapsApi & PlatformApi
    HostsMigrator --> PlatformData & AccountsData & AccessApi & PeopleApi & MinistriesApi & NewsApi & PrayerApi & OutreachApi & FeedbackApi & RostersApi & ConfigurationApi & MediaApi & AnalyticsApi & NotificationsApi & SermonsApi & SermonsImportApi & EventsApi & OutreachMapsApi
    HostsApp --> AccountsApp & AccessClient & PeopleApp & MinistriesApp & ChatsApp & ConfigurationApp & PlatformUi & MediaClient & ReleaseNotesApp & AnalyticsApp & NotificationsApp & SermonsApp & EventsApp
    HostsAdmin --> PlatformUi & AccountsAdmin & AccessAdmin & PeopleAdmin & MinistriesAdmin & ChatsAdmin & ConfigurationAdmin & MediaAdmin & AnalyticsAdmin & NotificationsAdmin & SermonsAdmin & SermonsImportAdmin & EventsAdmin
    HostsApi --> AccountsApi & AccessApi & PeopleApi & MinistriesApi & ChatsApi & ConfigurationApi & MediaApi & AnalyticsApi & NotificationsApi & SermonsApi & SermonsImportApi & EventsApi & OutreachMapsApi & PlatformApi
    HostsMigrator --> PlatformData & AccountsData & AccessApi & PeopleApi & MinistriesApi & ChatsApi & ConfigurationApi & MediaApi & AnalyticsApi & NotificationsApi & SermonsApi & SermonsImportApi & EventsApi & OutreachMapsApi

    AccountsApp --> AccountsClient
    AccountsAdmin --> AccountsClient
    AccountsClient --> AccountsContracts & PlatformClient & PlatformUi
    AccountsApi --> AccountsContracts & AccountsData & PlatformApi
    AccountsGateway --> AccountsData
    AccountsContracts --> PlatformContracts
    AccountsData --> PlatformData & AccountsContracts

    AccessAdmin --> AccessClient
    AccessClient --> AccessContracts & PlatformClient & PlatformUi
    AccessApi --> AccessContracts & PlatformApi
    AccessContracts --> PlatformContracts

    ConfigurationApp --> ConfigurationClient
    ConfigurationAdmin --> ConfigurationClient
    ConfigurationClient --> ConfigurationContracts & PlatformClient & PlatformUi & PlatformCommon
    ConfigurationApi --> ConfigurationContracts & PlatformApi
    ConfigurationContracts --> PlatformContracts
    MediaAdmin --> MediaClient
    MediaClient --> MediaContracts & PlatformClient & PlatformUi
    MediaApi --> MediaContracts & PlatformApi & PlatformStorage
    MediaContracts --> PlatformContracts
    NotificationsApp --> NotificationsClient
    NotificationsAdmin --> NotificationsClient
    NotificationsClient --> NotificationsContracts & PlatformClient & PlatformUi & PlatformCommon
    NotificationsApi --> NotificationsContracts & PlatformApi & PlatformCommon
    NotificationsContracts --> PlatformContracts

    AnalyticsApp --> AnalyticsClient
    AnalyticsAdmin --> AnalyticsClient
    AnalyticsClient --> AnalyticsContracts & PlatformClient & PlatformUi & PlatformCommon
    AnalyticsApi --> AnalyticsContracts & PlatformApi & PlatformCommon
    AnalyticsContracts --> PlatformContracts

    PeopleApp --> PeopleClient
    PeopleAdmin --> PeopleClient
    PeopleClient --> PeopleContracts & PlatformClient & PlatformUi & PlatformCommon
    PeopleApi --> PeopleContracts & PlatformApi & PlatformCommon
    PeopleContracts --> PlatformContracts
    MinistriesApp --> MinistriesClient
    MinistriesAdmin --> MinistriesClient
    MinistriesClient --> MinistriesContracts & PlatformClient & PlatformUi & PlatformCommon
    MinistriesApi --> MinistriesContracts & PlatformApi & PlatformCommon
    MinistriesContracts --> PlatformContracts

    NewsApp --> NewsClient
    NewsAdmin --> NewsClient
    NewsClient --> NewsContracts & PlatformClient & PlatformUi & PlatformCommon
    NewsApi --> NewsContracts & PlatformApi & PlatformCommon
    NewsContracts --> PlatformContracts

    PrayerApp --> PrayerClient
    PrayerAdmin --> PrayerClient
    PrayerClient --> PrayerContracts & PlatformClient & PlatformUi & PlatformCommon
    PrayerApi --> PrayerContracts & PlatformApi & PlatformCommon
    PrayerContracts --> PlatformContracts
    OutreachApp --> OutreachClient
    OutreachAdmin --> OutreachClient
    OutreachClient --> OutreachContracts & OutreachMapsContracts & OutreachRouting & PlatformClient & PlatformUi & PlatformCommon
    OutreachApi --> OutreachContracts & OutreachMapsContracts & OutreachRouting & PlatformApi & PlatformCommon
    OutreachContracts --> PlatformContracts
    FeedbackApp --> FeedbackClient
    FeedbackAdmin --> FeedbackClient
    FeedbackClient --> FeedbackContracts & PlatformClient & PlatformUi & PlatformCommon
    FeedbackApi --> FeedbackContracts & PlatformApi & PlatformCommon
    FeedbackContracts --> PlatformContracts

    RostersApp --> RostersClient
    RostersAdmin --> RostersClient
    RostersClient --> RostersContracts & PlatformClient & PlatformUi & PlatformCommon
    RostersApi --> RostersContracts & PlatformApi & PlatformCommon
    RostersContracts --> PlatformContracts
    ChatsApp --> ChatsClient
    ChatsAdmin --> ChatsClient
    ChatsClient --> ChatsContracts & PlatformClient & PlatformUi & PlatformCommon
    ChatsApi --> ChatsContracts & PlatformApi & PlatformCommon
    ChatsContracts --> PlatformContracts
    SermonsApp --> SermonsClient
    SermonsAdmin --> SermonsClient
    SermonsClient --> SermonsContracts & PlatformClient & PlatformUi & PlatformCommon
    SermonsApi --> SermonsContracts & PlatformApi & PlatformCommon & PlatformStorage
    SermonsContracts --> PlatformContracts
    SermonsImportAdmin --> SermonsImportContracts & PlatformClient & PlatformUi
    SermonsImportApi --> SermonsImportContracts & SermonsApi
    OutreachMapsApi --> OutreachRouting & OutreachMapsContracts & PlatformApi & PlatformStorage
    OutreachMapsContracts --> PlatformContracts
    SermonsImportContracts --> PlatformContracts

    EventsApp --> EventsClient
    EventsAdmin --> EventsClient
    EventsClient --> EventsContracts & PlatformClient & PlatformUi & PlatformCommon
    EventsApi --> EventsContracts & PlatformApi & PlatformCommon
    EventsGateway --> EventsContracts
    EventsContracts --> PlatformContracts

    ReleaseNotesApp --> PlatformUi & ReleaseNotesGenerator

    PlatformUi --> PlatformClient & PlatformCommon
    PlatformClient --> PlatformContracts
    PlatformApi --> PlatformContracts & PlatformData
    PlatformContracts --> PlatformPermissions

    ArchitectureTests --> HostsApi & HostsGateway & HostsWebsite & HostsAdmin & PlatformUi & MinistriesClient
    PermissionsTests --> PlatformPermissions
    CommonTests --> PlatformCommon
    ContractsTests --> PlatformContracts
    ApiTests --> PlatformApi & PlatformClient & Testing
    GatewayTests --> AccountsGateway & Testing
    AccountsApiTests --> AccountsApi & Testing
    AccessTests --> AccessApi & Testing
    ConfigurationTests --> ConfigurationApi & Testing
    MediaTests --> MediaApi & Testing
    AnalyticsTests --> AnalyticsApi & Testing
    NotificationsTests --> NotificationsApi & Testing
    PeopleTests --> PeopleApi & Testing
    MinistriesTests --> MinistriesApi & MinistriesClient & Testing
    NewsTests --> NewsApi & Testing
    PrayerTests --> PrayerApi & Testing
    OutreachTests --> OutreachApi & Testing
    FeedbackTests --> FeedbackApi & Testing
    RostersTests --> RostersApi & Testing
    ChatsTests --> ChatsApi & Testing
    SermonsTests --> SermonsApi & Testing
    SermonsImportTests --> SermonsImportApi & Testing
    EventsTests --> EventsApi & Testing
    EventsClientTests --> EventsClient
    NewsClientTests --> NewsClient
    WebsiteTests --> HostsWebsite
    ReleaseNotesTests --> ReleaseNotesApp & ReleaseNotesGenerator
    OutreachClientTests --> OutreachClient & OutreachAdmin
    OutreachMapsTests --> OutreachMapsApi & Testing
    OutreachRoutingTests --> OutreachRouting
```

At run time:

```mermaid
flowchart LR
    subgraph Phone["iPhone (Hosts.App in the Capacitor shell)"]
        Blazor["Blazor WASM (AOT)"] -- "NativeCallInvoker" --> Plugin["data-layer plugin (Swift)"]
    end
    Browser["Browser (Hosts.Admin)"]
    Plugin -- "gRPC-Web now; native gRPC later" --> Gateway
    Browser -- "gRPC-Web" --> Gateway
    Gateway["Hosts.Gateway (YARP)"] -- "/gsbc.* only" --> Api["Hosts.Api"]
    Gateway -. "serves" .-> Browser
    Api --> Postgres[("Postgres")]
    Migrator["Hosts.Migrator"] -- "before the API starts" --> Postgres
    Postgres -. "NOTIFY on each feed change" .-> Api
```

| Project | What it is and does | AOT |
|---|---|---|
| `GSBC.ChurchApp.Platform.Common` | Church time (`Australia/Brisbane`), small shared types, and printing: QR codes (`QrCode`) and simple vector PDFs (`PdfDocument`: A4 pages, lines, shapes, Helvetica text) | Yes |
| `GSBC.ChurchApp.Platform.Permissions` | Permission nodes, scopes, patterns and the grant matcher; the same code decides on server and phone | Yes |
| `GSBC.ChurchApp.Platform.Contracts` | Tier attributes (`[Public]`, `[SignedIn]`, `[Requires]`, `[AppInstall]`), the Sync service contract, and configuration's descriptors (areas, surfaces, setting fields, audiences, layout composition, and the Hub area), `MediaRef` (how any feature's record points at an image or file), rich text (`RichText`, its parser and save rules), the Hub's tiles, grid and icon cleaning (`HubGrid`, `SvgIcons`), places (`DestinationPage`, `DestinationKind`), notification kinds, and usage measures | Yes |
| `GSBC.ChurchApp.Platform.Client` | Client plumbing: module registry and startup tasks, `IAccess`, the session signal and `IPeopleDirectory` (how features cooperate without referencing each other), `PersonTab` and `AccountSection` (what features add to a person's page and to your Account page), the native bridge, local feed reads (`ILocalFeeds`), the outbox (`IOutbox`, with quiet entries that never show), `IClientDiagnostics` and `CurrentPage` (errors and failed calls, seen by the channel every feature calls through), `ISurfaceLayout` (an area as staff arranged it), `ClientSignals` (every change the client knows about, in one event), media files (`IMediaFiles`: the phone's file cache, or the URL in a browser; `MediaPrefetch` rules; the `MediaPicker` registration), and the audio player (`IAudioPlayer`: the native player on the phone, an audio element in a browser, with a playback journal that survives the app being closed) | Yes |
| `GSBC.ChurchApp.Platform.Ui` | The design system: tokens, fonts and the mark (static web assets both hosts link), the phone shell (`Page`, `Masthead`, `ModuleNav` as tab bar or More list, `ModuleRouter`), `LiveData` and `RefreshOn` (screens that update themselves), generic building blocks (`Section`, `Card`, `ListGroup`/`ListRow`, `PullToRefresh`, `Sheet`, `EmptyState`, `DateLine`, `SyncIndicator`, `Button`, fields, `Segmented`, `Skeleton`), the admin panel's building blocks (`DataTable`, `SplitView`, `SearchField`, `FilterChips`, `DayRail`, `TitleBand`, `SelectionTray`), Home (`Surfaces/`: `HomeScreen`, `HubTile`, `PhoneFrame`), places (`Destinations/`: `PlaceField`, `LinkOpener`, the directory and explorer), the theme (`AppTheme`, `Appearance`), the `Can` permission gate, `MediaImage`, and in `Content/` `RichTextView`, `RichTextEditor`, `MediaChooser` and `AudiencePicker`; `ChipPicker` (search and choose several, shown as chips); `PersonFinder` (find someone by name and act on them, used by the People sheet and a person's Family tab); `VideoEmbed` (YouTube played inline from the app host's static `embed/youtube.html`) | Yes |
| `GSBC.ChurchApp.Platform.Api` | Server plumbing: gRPC hosting and ports, the fail-closed tier interceptor, the permission catalogue and system roles, feeds, the Sync service, one `LISTEN` connection for every notification channel, email delivery, rate limits, health, `IPermissionHolders` and `IAccountEmails` (who holds a node, and their addresses), `IPeopleAccounts` (how People adds and removes an account without sign-in for a child, and makes its sign-in code), `IMediaReferences` (the check features call on every `MediaRef` they save), `IMediaSystemFolders` (with `KeepAsync` and `KeepStoredAsync`, how a feature keeps the files it makes or has already stored), `INotifications`, the places directory (`gsbc.destinations.Destinations`), and the App Attest install check behind `[AppInstall]` | No |
| `GSBC.ChurchApp.Platform.Data` | EF Core base for feature schemas, the `sync.feed_changes` log and its `NOTIFY` trigger, the outgoing-email queue, migration targets | No |
| `GSBC.ChurchApp.Platform.Storage` | `IBlobStore` over the S3 API (R2 in production, SeaweedFS in development): public and private buckets, signed links, copies with cache headers, content-addressed keys | No |
| `GSBC.ChurchApp.Features.Accounts.Contracts` | The `Session` service contract and Accounts' permission nodes | Yes |
| `GSBC.ChurchApp.Features.Accounts.Data` | The `accounts` schema: Identity users and passkeys, sessions, one-time codes, audit log; shared by the API and the gateway | No |
| `GSBC.ChurchApp.Features.Accounts.Api` | `SessionService` (who is calling) and `AccountsService` (sign-up, recovery, profile, passkeys, sessions, invitations); validates the gateway's tokens | No |
| `GSBC.ChurchApp.Features.Accounts.Gateway` | The passkey ceremonies (the approved non-gRPC paths), server-side sessions, and the session-to-token swap on every proxied call | No |
| `GSBC.ChurchApp.Features.Accounts.Client` | Accounts' generated gRPC proxies, `AccountsClient`, the browser passkey ceremonies, and the shared `SignIn`, `Welcome` and `AccountDetails` components | Yes |
| `GSBC.ChurchApp.Features.Accounts.App` | The phone's Account page and its navigation entry | Yes |
| `GSBC.ChurchApp.Features.Accounts.Admin` | The admin panel's Account and Welcome pages, built from the Client's components | Yes |
| `GSBC.ChurchApp.Features.Access.Contracts` | The `Access` service, its messages and the `access.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Access.Api` | Roles, assignments and the catalogue (schema `access`); the cached `AccessEvaluator` behind every `[Requires]`; reconciling system roles; the escalation and last-owner guards | No |
| `GSBC.ChurchApp.Features.Access.Client` | Access's gRPC proxies, and loading your grants into `IAccess`: from `Access.GetMine` in the admin panel, from the private `access.grants` feed on the phone (offline too) | Yes |
| `GSBC.ChurchApp.Features.Access.Admin` | The Roles and Who-holds-what pages | Yes |
| `GSBC.ChurchApp.Features.Configuration.Contracts` | The `Configuration` service, its messages and the placements feed | Yes |
| `GSBC.ChurchApp.Features.Configuration.Api` | Placements and their audit (schema `config`): validates against descriptors, checks each area's permission, writes the feed, rolls back | No |
| `GSBC.ChurchApp.Features.Configuration.Client` | The gRPC proxies, `ISurfaceLayout` over the phone's store (`LocalSurfaceLayout`), App styling (`StylingWorkspace`), the phone canvas and its settings (`StylingPhone`, `TileSettings`), and the generic setting inputs | Yes |
| `GSBC.ChurchApp.Features.Configuration.App` | The phone's Previews page (More → Previews) and the *coming soon* page | Yes |
| `GSBC.ChurchApp.Features.Configuration.Admin` | The admin panel's Drafts workbench and its pop-out phone preview, and the drafts waiting for Home's week | Yes |
| `GSBC.ChurchApp.Features.Media.Contracts` | The `Media` service, its messages, the accepted file types and the `media.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Media.Api` | Uploads through signed R2 links, checked and named by their SHA-256, with dimensions read from the bytes; signed links to private media for whoever holds its audience; `IMediaReferences` and which records use which file; deleting unused files (schema `media`) | No |
| `GSBC.ChurchApp.Features.Media.Client` | Media's gRPC proxies, uploading, private links behind `IPrivateMediaLinks`, and the shared `MediaUpload`, `MediaLibrary` and `MediaChoice` components (`MediaChoice` is the `MediaPicker`) | Yes |
| `GSBC.ChurchApp.Features.Media.Admin` | The Media library page | Yes |
| `GSBC.ChurchApp.Features.Analytics.Contracts` | The `Diagnostics` and `Health` services, their messages, `StackSummary` (an exception's type and our method names, with no paths or messages) and the `analytics.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Analytics.Api` | Error reports grouped into kinds, failed calls from the server's own interceptor and from the phones, an email to `analytics.health.view` holders when a new kind appears, the Insights viewer role, and pruning (schema `analytics`) | No |
| `GSBC.ChurchApp.Features.Analytics.Client` | The error reporter behind `IClientDiagnostics` (unhandled exceptions, failed calls, native crashes, sent through the quiet outbox on the phone), the "Help improve the app" consent, and Analytics' gRPC proxies | Yes |
| `GSBC.ChurchApp.Features.Analytics.App` | The phone's "Help improve the app" page: the switch and the privacy notice | Yes |
| `GSBC.ChurchApp.Features.Analytics.Admin` | The App health and Insights pages (admin panel only) | Yes |
| `GSBC.ChurchApp.Features.Notifications.Contracts` | The `Notifications` and `Announcements` services, the inbox, kinds and preferences feeds, the announcement kinds and the `notifications.announcements.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Notifications.Api` | `INotifications`: audiences through Access, the inbox feeds, preferences, pacing, quiet hours; push through APNs with retries and dead tokens dropped; the silent push for sync; announcements and their schedule (schema `notifications`) | No |
| `GSBC.ChurchApp.Features.Notifications.Client` | The inbox (`Inbox`, also the bell's `IInboxCount`), push registration, preferences, and the shared `InboxView`, `NotificationSettings` and `AnnouncementsDesk` components | Yes |
| `GSBC.ChurchApp.Features.Notifications.App` | The phone's Notifications list (from the bell) and More → Notifications | Yes |
| `GSBC.ChurchApp.Features.Notifications.Admin` | The Announcements page | Yes |
| `GSBC.ChurchApp.Features.People.Contracts` | The `People` service, family and safeguarding messages, the age rule (`Ages`), blue card statuses and the flag rule (`SafeguardingFlags`), feeds, notification kinds and the `people.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.People.Api` | Birth dates, family links and asks, and blue cards and Safe Ministry training (schema `people`); a child a parent adds is an account without sign-in, made through `IPeopleAccounts`; the hidden *Parent or guardian* role given at the child until they turn 18; forgetting a deleted person and the children left with no one | No |
| `GSBC.ChurchApp.Features.People.Client` | People's gRPC calls and the Account page's *Your family* and *Blue card and training* (an `AccountSection`): adding a child, sign-in codes, asking and answering a parent, the blue card | Yes |
| `GSBC.ChurchApp.Features.People.App` | Registers People on the phone and syncs the own-records feed that keeps the Account page current | Yes |
| `GSBC.ChurchApp.Features.Ministries.Contracts` | The `Ministries` and `Leading` services, ministry, post, file, calendar and Life Groups messages, the audiences (`Audiences`), joining and roles in words, the `ministries` feed, Hub tiles, places and the `ministries.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Ministries.Api` | Ministries to any depth (schema `ministries`), asks to join, posts and files for an audience, Life Groups' Sundays; who's on a ministry is only Access roles (Leader, Admin, Team, Attendee and an attendee's parents); its calendars through `IMinistryCalendars`; deleting a ministry; dev sample ministries | No |
| `GSBC.ChurchApp.Features.Ministries.Client` | Ministries' gRPC calls and every screen shared by the phone and the admin panel: the directory, a ministry's areas (About, News, Calendar, Files, Sundays, People, Settings), joining, the leader's sheets, Life Groups, the Hub tiles | Yes |
| `GSBC.ChurchApp.Features.Ministries.App` | The phone's pages: `/ministries`, `/ministries/{id}` and its areas, `/life-groups` | Yes |
| `GSBC.ChurchApp.Features.Chats.Contracts` | The `Chats` and `Oversight` services, chat, message and report messages, the per-person `chats.chats` and `chats.messages` feeds and the `chats.oversight` markers, notification kinds and the `chats.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Chats.Api` | Chats in a ministry (schema `chats`): who's in each is worked out from Access (an audience at the ministry, or *Chat member* at the chat) with the minors' rules (a parent's yes, parents reading, two adults with a blue card), and every message is written to each recipient's own Sync rows; every version kept; logged checks, reports and pausing (*Chats paused* role); the full audit | No |
| `GSBC.ChurchApp.Features.Chats.Client` | The phone's chats from the local store (`ChatsStore`: the list, a conversation with pending and failed sends, every write through the outbox) and the shared screens: the list, a conversation (bubbles, replies, reactions, mentions, read receipts, a parent's yes, reporting), starting a chat, the Hub tile; the admin panel's `OversightClient` (`[AdminOnly]`) | Yes |
| `GSBC.ChurchApp.Features.Chats.App` | The phone's pages: `/chats` and `/chats/{id}` | Yes |
| `GSBC.ChurchApp.Features.Chats.Admin` | The admin panel's Chats (your own chats on a computer) and Chat safety: reports, chats you may check (reading one is logged with a reason), paused people and the checks log | Yes |
| `GSBC.ChurchApp.Features.Ministries.Admin` | The admin panel's Ministries page (the tree beside the chosen ministry) and Life Groups set-up for staff | Yes |
| `GSBC.ChurchApp.Features.News.Contracts` | The `News` service (save, publish or schedule, ask to publish, answer a ministry's ask, delete, try on my phone, the desk and reach), the post message, the `news.posts`, `news.posts.private` and `news.desk` feeds, places, notification kinds and the `news.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.News.Api` | Church news (schema `news`): drafts, scheduled and published posts with their notification, ministries' posts shared in through `IChurchNews` (asked, shared, kept in the ministry), recalling a deleted post's notification, the Church news Writer and Publisher roles that took over the announcement roles | No |
| `GSBC.ChurchApp.Features.News.Client` | The phone's church news reader (its store) and the admin panel's (online), writes through `IWrites` and the outbox with files waiting to upload | Yes |
| `GSBC.ChurchApp.Features.News.App` | The phone's pages: `/news` (the church, and your ministries' news), `/news/{id}` | Yes |
| `GSBC.ChurchApp.Features.News.Admin` | The admin panel's Church news desk | Yes |
| `GSBC.ChurchApp.Features.Prayer.Contracts` | The `Prayer` (app writes) and `Pastoral` (staff) services, request, wall and inbox messages, the `prayer.wall`, `prayer.mine` and `prayer.inbox` feeds, the Hub tile, places, notification kinds and the `prayer.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Prayer.Api` | Prayer requests (schema `prayer`): sending from the app (rate-limited per phone), the pastoral team's notes, the moderated prayer wall and its expiry, "I prayed", keeping requests a year; dev sample requests | No |
| `GSBC.ChurchApp.Features.Prayer.Client` | The phone's prayer store reader and outbox writes (with what this phone sent kept on it), the wall row, the Hub tile, and the pastoral gRPC calls for the admin panel | Yes |
| `GSBC.ChurchApp.Features.Prayer.App` | The phone's pages: `/prayer`, `/prayer/ask`, `/prayer/yours/{id}` | Yes |
| `GSBC.ChurchApp.Features.Prayer.Admin` | The admin panel's Prayer page: the pastoral inbox and choosing what the prayer wall shows | Yes |
| `GSBC.ChurchApp.Features.Outreach.Contracts` | The `Outreach` (app writes: walks recorded as they go, No junk mail, doors, reports, route claims) and `OutreachAdmin` (staff) services, the settings the route engine runs on, campaigns, coverage, days and routes, the `outreach.*` feeds and permission nodes, the shared rules (dates, polygons, stretches) | Yes |
| `GSBC.ChurchApp.Features.Outreach.Api` | Outreach (schema `outreach`): campaigns with their own coverage, settings, walks and their plausibility, coverage per street side and its rest period and expiry, No junk mail and hostile marks, doorknock records, conversations with their follow-ups and the prayer list, logged outreach, goals (their progress over an area worked out with the route engine) and saved lines, old records, reports with a photo, exclusions, outreach days, routes and claims, totals, the `reporting` views for Metabase, the Outreach ministry's roles, forgetting a deleted person | No |
| `GSBC.ChurchApp.Features.Outreach.Client` | Outreach's gRPC calls for the admin panel, map areas included, and loading a region's streets (`StreetGraphLoader`) for the planner and the coverage map; `EngineInputs`, which turns synced or fetched records into the route engine's inputs and back (stretches, coverage, marks, settings, addresses); the day planner and the printed route maps; on the phone, the outreach store, regions kept as files, planning a walk, the walk session that records as it goes, claims, reports and the Home tile | Yes |
| `GSBC.ChurchApp.Features.Outreach.App` | Outreach on the phone: the Outreach page, planning a walk from your door, the walk and its end, doorknocking, outreach days and a route from its QR code, My outreach and Offline maps; syncs the outreach feeds and regions | Yes |
| `GSBC.ChurchApp.Features.Outreach.Admin` | The admin panel's Outreach page: campaigns and settings | Yes |
| `GSBC.ChurchApp.Features.Feedback.Contracts` | The `Feedback` (sending from the app) and `Desk` (staff) services, tickets, statuses and limits, the `feedback.desk` feed, the `feedback.*` permissions and the new-feedback notification | Yes |
| `GSBC.ChurchApp.Features.Feedback.Api` | Feedback from the app (schema `feedback`): sending with screenshots, videos, the phone's state and a copy of its store, per-phone limits and blocks, the board's statuses and notes, deleting files when a ticket closes and old tickets later; dev sample tickets | No |
| `GSBC.ChurchApp.Features.Feedback.Client` | The phone's sender (through the outbox with its files), the phone's state report, the page you came from, and the board's gRPC calls for the admin panel | Yes |
| `GSBC.ChurchApp.Features.Feedback.App` | The phone's `/feedback/send`, reached from More with the Feedback role or three taps on the church logo | Yes |
| `GSBC.ChurchApp.Features.Feedback.Admin` | The admin panel's Feedback board, with tickets docked beside it or as their own page | Yes |
| `GSBC.ChurchApp.Features.Rosters.Contracts` | The `Rosters` service, the roster messages (a person's view of a ministry's roster, positions, dates, answers, swaps, days away), the `rosters.*` feeds, the Hub tile and the `ministries.roster.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Rosters.Api` | Rosters (schema `rosters`): positions and what they need, dates against any event (`IRosterableEvents`), who's on, answers, swaps the ways a ministry allows, days away; each person's view written to their own Sync rows, following *who sees*; requirement flags from `ISafeguardingStandings`; reaching young people through `IFamilies`; reminders and nudges | No |
| `GSBC.ChurchApp.Features.Rosters.Client` | The Roster tab (a ministry's `MinistryPartView`), its sheets and grid, the Hub tile; reads from the phone's store, writes through `IWrites` | Yes |
| `GSBC.ChurchApp.Features.Rosters.App` | Registers the roster's private feeds and the phone's store reads | Yes |
| `GSBC.ChurchApp.Features.Rosters.Admin` | The admin panel's online reads for the Roster tab | Yes |
| `GSBC.ChurchApp.Features.People.Admin` | A person's Family and Safeguarding tabs (`PersonTab`), the Safeguarding page of who's flagged, and its lines in Home's *Needs you* | Yes |
| `GSBC.ChurchApp.Features.Sermons.Contracts` | The `Sermons` and `Library` services, the sermon, series, speaker and listening messages, the progress merge rule (`ListeningProgress`), YouTube links, feeds, places and the `sermons.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Sermons.Api` | Sermons uploaded in the admin panel, with their audio and pictures kept in Media, the catalogue, series and speaker feeds, the podcast feed, and listening history merged per person (schema `sermons`) | No |
| `GSBC.ChurchApp.Features.Sermons.Client` | The catalogue read from the phone's store (`SermonCatalogue`), listening history from the native journal and the account's feed, sent through the outbox (`Listening`), the sermon player over `IAudioPlayer`, and the Home tile *Latest sermon* | Yes |
| `GSBC.ChurchApp.Features.Sermons.App` | The phone's Sermons tab: the latest and what you're part-way through, series, speakers, search, a sermon with its audio and video | Yes |
| `GSBC.ChurchApp.Features.Sermons.Import.Contracts` | **Temporary, removed after go-live** ([sermons-import.md](../features/sermons-import.md)): the `Import` service, its progress messages, its feed and the `sermons.import` permission | Yes |
| `GSBC.ChurchApp.Features.Sermons.Import.Api` | **Temporary:** reads every sermon off the old website (its listing pages, each sermon's page and its series pages), copies the audio and pictures into our storage and adds the sermons through Sermons.Api, skipping what it brought across before (schema `sermons_import`) | No |
| `GSBC.ChurchApp.Features.Outreach.Maps.Contracts` | Outreach regions: the `outreach.regions` feed's record (a region's bounds, version and its streets and map files), the admin `Maps` service for the areas maps cover (finding a place, an area's grid of regions, switching regions on and off), `IRegionUses` (Outreach answers what uses a region before it goes), and the `outreach.maps.manage` permission | Yes |
| `GSBC.ChurchApp.Features.Outreach.Maps.Api` | Builds each area's regions (schema `outreach_maps`): fetches OpenStreetMap streets and paths, Queensland addresses and council land use, places letterboxes on their street's side, writes each region's `.streets` file through the route engine and cuts its map (PMTiles) from the Protomaps planet, stores both in the public media bucket and publishes `outreach.regions` ([outreach.md](../features/outreach.md), *Regions and maps*) | No |
| `GSBC.ChurchApp.Features.Outreach.Routing` | The outreach route engine, shared by the phone, the admin panel and the API (goal progress): the street graph of a region and its compact file (`.streets`), Walk now loops, reach and "start somewhere better", coverage per campaign, the area splitter and its edits, route summaries, and following a walk from GPS ([outreach.md](../features/outreach.md), *The route engine*) | Yes |
| `GSBC.ChurchApp.Features.Sermons.Import.Admin` | **Temporary:** the admin panel's *Import from the website* page: start, live progress, failures to try again | Yes |
| `GSBC.ChurchApp.Features.Events.Contracts` | The `Events`, `Editing`, `Setup` and `CalendarFiles` services, the iCal link paths, calendars, events, regular events and their patterns, specials, breaks, the dated rows phones hold, the *in your week* rule (`CalendarChoices`), feeds, places and the `events.*` permission nodes | Yes |
| `GSBC.ChurchApp.Features.Events.Api` | Calendars, one-off and regular events, specials, breaks and showing on other calendars (schema `events`); each regular event worked out into dated rows for 30 days back and 12 months ahead, public calendars' rows in a public feed and the rest in per-row-audience feeds; Ask to publish, *Tell people* and *Needs details*; iCal files for calendar apps and their secret links, calendars copied from an iCal address, and reminders to organisers for missing details | No |
| `GSBC.ChurchApp.Features.Events.Gateway` | The four iCal links (approved non-gRPC paths): each asks the API's `CalendarFiles` service for the file and sets its caching | No |
| `GSBC.ChurchApp.Features.Events.Client` | The Events gRPC clients and places, for the phone and the admin panel | Yes |
| `GSBC.ChurchApp.Features.Events.App` | The phone's calendar: *This week* (`/week`), an event and a calendar (a placeholder until the screens are built) | Yes |
| `GSBC.ChurchApp.Features.Events.Admin` | The admin panel's Calendar workbench (empty until the screens are built) | Yes |
| `GSBC.ChurchApp.Features.Sermons.Admin` | The admin panel's Sermons page: checking and correcting sermons, series and speakers, uploading | Yes |
| `GSBC.ChurchApp.Features.ReleaseNotes.Generator` | Build time only: a source generator that reads `changelog/`, checks every note, and writes the notes for this build's audience (staff for dev and UAT, everyone for Release) into the app as C# ([changelog.md](changelog.md)) | No (runs in the compiler) |
| `GSBC.ChurchApp.Features.ReleaseNotes.App` | What's new: the highlights shown once after an update, and the What's new page under More, from the notes built into the app | Yes |
| `GSBC.ChurchApp.Hosts.App` | The phone app: Blazor WASM, AOT in Release, packaged by `shell/` with `native/data-layer` | Yes |
| `GSBC.ChurchApp.Hosts.Admin` | The staff admin panel: Blazor WASM, not AOT, served by the gateway | No |
| `GSBC.ChurchApp.Hosts.Gateway` | The only public entry: proxies gRPC and gRPC-Web to the API with a short-lived token, serves the admin panel, hosts the passkey ceremonies | No |
| `GSBC.ChurchApp.Hosts.Api` | The cluster-internal gRPC API: maps every feature's services | No |
| `GSBC.ChurchApp.Hosts.Migrator` | Applies every feature's migrations, then exits | No |
| `GSBC.ChurchApp.Hosts.Website` | The website embeds at `embed.baptist.com.au` (approved non-gRPC pages): events and sermons for the church website's iframes, rendered on the server from the public feeds it watches over `Sync.Watch` ([website.md](../features/website.md)) | No |
| `GSBC.ChurchApp.Hosts.AppHost` | Aspire, local development only: Postgres, a SeaweedFS S3 store for media, migrator, API and gateway together, plus the Cloudflare tunnel when this Mac has one | No |
| `GSBC.ChurchApp.Architecture.Tests` | The rules: feature isolation, gRPC-only endpoints, one tier per method, admin areas the server knows, this map | No |
| `GSBC.ChurchApp.Platform.Permissions.Tests` | How grants resolve: scope, most specific wins, deny wins a tie | No |
| `GSBC.ChurchApp.Features.Accounts.Gateway.Tests` | The real passkey ceremonies with a software authenticator, against Postgres: sign-up, sign-in, tokens, ending sessions, replay, origin, disabled accounts | No |
| `GSBC.ChurchApp.Features.Accounts.Api.Tests` | Against Postgres: a review sign-in code works only while live, never reaches an account that isn't a demo account, and wrong guesses are throttled. App Attest: a genuine attestation is accepted, and refused for another challenge, app or root; an assertion only for its own request, once | No |
| `GSBC.ChurchApp.Features.Access.Api.Tests` | Against Postgres: scopes, includes, denies and expiry decide access; nobody can hand out permissions they don't hold | No |
| `GSBC.ChurchApp.Features.Configuration.Api.Tests` | Against Postgres: only the area's permission at its scope arranges it; descriptors validate every value; saves reach the feed; stale saves are refused; rollback restores; images in settings are the library's; unsafe rich text is never stored | No |
| `GSBC.ChurchApp.Features.Media.Api.Tests` | Against Postgres and an S3 store (in containers): a file's name is its content, files that aren't what they claim are refused, private media is only linked while you hold its audience, a saved `MediaRef` is the library's, dimensions come from the bytes, files in use can't be deleted | No |
| `GSBC.ChurchApp.Features.Analytics.Api.Tests` | Against Postgres: one kind per error however many phones report it, a resent report counts once, the owner hears once per new kind, only the app and admin panel may report and only about recent days, failed calls add up, errors go after 30 days; stack summaries keep no paths or build numbers | No |
| `GSBC.ChurchApp.Features.Notifications.Api.Tests` | Against Postgres: a notification about a thing must link to it, followers and members hear from their ministry (a phone without signing in), preferences stop the push but not the inbox and safety notices always push, overnight pushes wait unless urgent, pacing collapses into a summary, dead tokens are dropped and failures retried, reading reaches the other devices | No |
| `GSBC.ChurchApp.Platform.Api.Tests` | Against a real Postgres (in a container): Sync's pruning, compaction and resets converge every phone, and a phone from another database or ahead of it starts again; the admin panel's live watch hears only what it may see, catches up after a drop, and a stream ends with its sign-in; queued email waits out its backoff and then goes | No |
| `GSBC.ChurchApp.Features.Events.Api.Tests` | Unit: each repeat pattern's dates, breaks and dates not on, specials, the 30-day/12-month window, which feed each row goes in and with which audience, contact details, audiences together and when showing elsewhere widens them; only a publisher shows an event on a calendar that needs one or changes it once shown; this date only vs every date; a calendar for signed-in people can't be added or told to a signed-out phone; reading iCal (repeats, skipped and changed dates, other time zones) and asking with its ETag; addresses on private networks never read; writing calendar files; reminders due at 7 and 2 days and when they settle. Against Postgres: publishing sends a date leaving the window, or a calendar turning private, as deletes; Ask to publish reaches the publishers and publishing shows it; an editor can't reach another calendar's events; a copy on another calendar follows the home event; a private calendar's iCal file only through a valid link of someone it's for (not after their role goes, nor to a signed-out phone with a stale *Calendar added*); a reset link refused | No |
| `GSBC.ChurchApp.Features.Ministries.Api.Tests` | Unit: ministries nest to any depth and can't loop; who sees each audience; joining follows the setting; a ministry without attendees posts only for everyone or its team; your place in words. Against Postgres: deleting a ministry moves its teams up and removes what's its own; a team-only post never reaches the phone of someone not on the team; a ministry, the directory and Life Groups open from a phone's store exactly as the server shows them | No |
| `GSBC.ChurchApp.Features.News.Api.Tests` | Against Postgres: a draft never reaches readers and each audience gets its own feed; publishing tells people once, scheduled posts go out once even with two servers; writers can't publish or change what's published; deleting recalls the notification; a ministry's ask, a yes or no, its edits flowing through, and withdrawing it | No |
| `GSBC.ChurchApp.Features.News.Client.Tests` | Unit tests, no I/O: Home's News tile counts posts after your last look at News as new (the last week before your first), and keeps a post urgent today apart from the newest | No |
| `GSBC.ChurchApp.Features.Outreach.Api.Tests` | Unit: the newest walk of a street wins, doubtful walks, what a door keeps with and without consent, a conversation's contact and the prayer list, goals and the squares an area touches, totals from every way of doing outreach, campaign dates. Against Postgres: coverage per campaign, a walk cut short still counts, the rest period from settings, expiry, deleting a campaign keeps its history, keeping deletes nothing, hostile and No junk mail marks, follow-ups only with consent, old records, goals over real streets, the prayer list, deleting an account, migrating to v2 and every reporting view read as the reader | No |
| `GSBC.ChurchApp.Features.Prayer.Api.Tests` | Unit: whose request it is; staff can hide a name but never show one. Against Postgres: nothing reaches the wall until staff show it, names stay off it, private requests reach only their person's feed, the wall's expiry, per-phone limits, deleting a request or an account | No |
| `GSBC.ChurchApp.Features.Feedback.Api.Tests` | Unit: who may send and how many a day, when a closed ticket goes. Against Postgres: limits and blocks, a resent ticket stored once, closing deletes the files, deleting an account, the phone's data only for those who may read it | No |
| `GSBC.ChurchApp.Features.Rosters.Api.Tests` | Unit: unmet requirements are flagged in words; who sees how much of a date; who may answer; an archived roster can't change; swaps only the ways allowed, and only an approved one waits for a leader; reminders and nudges come once. Against Postgres: a leader puts someone on over days away and missing requirements and sees it flagged; a parent answers for their child and nobody else can; each phone's row holds only what the ministry lets them see; forgetting someone takes them off dates to come | No |
| `GSBC.ChurchApp.Features.Chats.Api.Tests` | Unit: who's in a chat, the paused left out, a young person only after a parent's yes while the parent reads, the two-adults flag, who may write and post in a channel, a grant everywhere isn't membership. Against Postgres: messages reach only their recipients' rows and Sync gives a phone only its own; a parent's yes brings the history; edits and deletes keep every version for a logged check; a paused person can't send and loses the chat; leaving the audience takes the chat away; asking to join reaches only the leaders; a deleted account's messages stay | No |
| `GSBC.ChurchApp.Features.People.Api.Tests` | Unit: someone is under 18 until their birthday; which blue cards and training are flagged and when; who may unlink whom; who is left alone when a parent goes. Against Postgres: deleting a parent removes the children left with no parent and no sign-in, and forgets every link, ask and record of whoever goes | No |
| `GSBC.ChurchApp.Features.Sermons.Api.Tests` | Against Postgres: phones hold the newest 400; listening progress merges by the rule, in any order, and reaches only its person; uploaded audio is stored once; deletes move or release what used the deleted thing; the app-only migration wipes the website's sermons | No |
| `GSBC.ChurchApp.Features.Sermons.Import.Api.Tests` | Unit, against saved sample pages with made-up names: listing pages, a sermon's page, a series page, a guest speaker's name and honorific out of the title, the service from old and new labels. Against Postgres: a re-run skips what was brought across and retries only what failed; one recording under two addresses is one sermon | No |
| `GSBC.ChurchApp.Features.Outreach.Client.Tests` | Unit, over the Albany Creek fixture: records and the engine agree both ways (stretches, marks), and the printed route maps; the admin map's drawing where map areas overlap | No |
| `GSBC.ChurchApp.Features.Outreach.Maps.Api.Tests` | Unit: an address lands on its own street's side; businesses skipped and mixed use checked; footpaths beside a road left out and those through a park kept; a rebuilt region's version; a region's map file holds exactly its tiles | No |
| `GSBC.ChurchApp.Features.Outreach.Routing.Tests` | Unit, over real Albany Creek streets from the POC (`Fixtures/albany-creek.streets`, made by `tools/outreach/poc-fixture.cs`): the file reads back exactly, loops cover both sides, the doc's rules (main roads kept in the network, no empty walking, reach), coverage per campaign, the splitter and its edits, following recorded and synthetic GPS tracks; and the benchmark | No |
| `GSBC.ChurchApp.Features.Events.Client.Tests` | Unit tests, no I/O: Coming up leaves ordinary regular dates out; a date edited on its own starts from the regular event with only what its special changed, and never changes every date; a date not on says why on its own line; the widening sentence is one full sentence, and silent when nothing widens | No |
| `GSBC.ChurchApp.Features.ReleaseNotes.App.Tests` | Highlights show once after an update and never on a fresh install; a production build carries no staff notes or staff wording | No |
| `GSBC.ChurchApp.Hosts.Website.Tests` | Unit tests, no I/O: an event or calendar the API takes away leaves the website, a reset feed forgets what it held, ready only after the first full read; an embed limited to calendars includes events shown on them; weeks and what's still ahead; each page's share address on the website; caching and framing headers | No |
| `GSBC.ChurchApp.Platform.Common.Tests` | Unit: QR codes match a reference encoder module for module, and a printed PDF is well formed with its pages, text and fonts | No |
| `GSBC.ChurchApp.Platform.Contracts.Tests` | Sync's wire format, pinned as bytes the Swift codec's tests decode too; how the phone composes an area from defaults, placements, dates and audience; rich text refuses unsafe links and foreign images, and HTML is only text | No |
| `GSBC.ChurchApp.Testing` | What the tests share ([testing.md](testing.md)): `TestDatabase` gives each test its own database on one Postgres for the whole run, which every test project joins and which stops by itself once no test has used it for 30 seconds; `TestBuckets` gives each test its own buckets on one S3 server; `TestClock` is the time tests run at | No |

Not .NET projects: `src/Hosts/App/shell` (the Capacitor iOS project) and `src/Hosts/App/native/data-layer`
(the Capacitor plugin: `DataLayerCore` holds the gRPC-Web transport, GRDB store, sync engine and outbox,
the media file cache, with its own tests (`xcodebuild test -scheme GsbcDataLayer-Package`); `DataLayerPlugin` is the thin Capacitor
bridge over it; Kotlin is stubbed until Android).

## Naming

`GSBC.ChurchApp.<Area>.<Name>[.<Part>]`. The folder is the project name, and the root namespace is
the project name. A solution folder exists only where a file-system folder does.

## A feature's parts

A feature has only the parts it needs.

| Part | Holds | References | Ships in |
|---|---|---|---|
| **Contracts** | Messages, `[Service]` interfaces, `[ProtoModel]`, its permission nodes and feed names | Platform.Contracts, Platform.Permissions | Everything |
| **Data** (optional) | Its `DbContext` and migrations, when the gateway needs the same state as the API (only Accounts so far) | Platform.Data | Api, Gateway, Hosts.Migrator |
| **Api** | Service implementations, its `DbContext` and migrations (or its Data part's), its feeds, its seeded roles | Its Contracts, Platform.Api, Platform.Data, Platform.Storage | Hosts.Api, Hosts.Migrator |
| **Generator** (optional) | A source generator the feature's own projects run at build time (only ReleaseNotes so far) | Roslyn only | Nothing: it runs in the compiler |
| **Gateway** (optional) | What the feature needs at the gateway: Accounts' passkey ceremonies and sessions | Its Contracts and Data | Hosts.Gateway |
| **Client** | Its `[ProtoGrpc]`, typed calls, feed readers, and every component shown in more than one host | Its Contracts, Platform.Client, Platform.Ui | App, Admin |
| **App** | Phone pages and navigation entries | Its Client | Hosts.App |
| **Admin** | Desktop-only staff pages (bulk editing, configuration) | Its Client | Hosts.Admin |

**Admin isn't a host, it's a permission** (requirement A). A Life Group leader editing their group's
notices on the phone and a staff member doing it in the browser use the same component, from the
feature's Client, shown wherever the user holds the permission. Admin only holds what genuinely
needs a desk: wide tables, bulk edits, configuration. So:

- a management component starts in Client, gated by a permission check, never in App or Admin;
- moving a component from Admin to the phone is a page change, not a rewrite;
- the server enforces every permission; hiding UI is a courtesy.

### The admin sidebar

Each feature's Admin part declares its own sidebar entries (`NavEntry` in its `ClientModule`): a title, the page, an
icon, the permission that shows it, a one-line `Summary` for Home's *Your areas*, and the **area** it belongs in
(`NavArea`, from `NavAreas` in Platform.Client). The host adds nothing per feature; `ModuleNav` builds the sidebar from
what the person's permissions allow.

Areas are cut by the job staff are doing, in the order staff reach for them: what they do most comes first (owner's
pick on the decision page, 2026-11-12, after "People" had become a catch-all): **Sundays & sermons** (Sermons, Import
from the website), **This week** (Announcements, Calendar, Prayer, Weekly digest), **Ministries & groups** (Chats, Life
Groups, Ministries; Rosters joins it when it has a page), **Safety** (Safe Ministry Check, Safeguarding), **People &
access** (People, where roles are given too, and App review), **The app** (App styling, Insights, Media, Places in the
app), **Technical** (App health, Design gallery, Feedback), and **You** (Account) at the foot. A new area is a new
`NavAreas` entry with its place in the order.

How it behaves (owner's pick, 2026-11-09, "your pages pinned, then areas folded"):

- **Pinned** at the top: the pages someone pins, in the order they pinned them, kept with their account so they follow
  them to any computer ([accounts.md](../features/accounts.md), *Pinned pages*). A pinned page their role no longer
  allows isn't shown.
- **Everything else in areas that fold.** Each area's head folds and unfolds it, and the choice is remembered on that
  computer (browser storage). An area starts open when the person sees 8 pages or fewer, folded otherwise; the area of
  the page you're on opens by itself. A folded area shows the orange count of what's waiting inside it, or how many
  pages it has. Pages in an area are in alphabetical order.
- **Jump to** (⌘K or Ctrl K, or the field at the top) finds any page the person can open by its name, area or summary.
- **On a narrow window** (900px and under) the sidebar is a strip with the mark and a Menu button that opens the same
  sidebar over the page.

## Rules, enforced by `Architecture.Tests`

- Features never reference each other, only Platform. Cross-feature display goes through a small
  interface in Platform (the home card pattern, SPEC §8).
- Platform never references a feature.
- Every server endpoint is a gRPC method, static files, or an approved path in AGENTS.md. gRPC's
  catch-all "unknown service" endpoints are switched off (`IgnoreUnknownServices`), so at the
  gateway they can't swallow calls meant for the proxy.
- Every gRPC method declares exactly one tier, and any permission it names exists (SPEC §6,
  [permissions.md](permissions.md)).
- [The projects](#the-projects) lists every project, and its diagram's arrows are the real project
  references.

Not tests, because the build does them by project name, so a new module can't forget:
`Directory.Build.props` puts the app's projects in AOT scope (`IsAotCompatible`), `Directory.Build.targets`
roots every `.App` module the app host references for the trimmer, and every `.Contracts` project gets
`CompatibilityLevel.Level300`.

## Hosts and ports

The API and the gateway each listen on two ports, because h2c can't share one with HTTP/1.1
(SPEC §10): `Ports:Web` (HTTP/1.1 + HTTP/2, gRPC-Web and the admin panel) and `Ports:Grpc` (HTTP/2
only, native gRPC). Containers use 8080/8081; locally the gateway is 5300/5301 and the website embeds
5320/5321. The gateway sends
`/gsbc.{service}/{method}` to the API by content type, gRPC-Web to its web port and gRPC to its gRPC
port, and nothing else.

## Adding a feature

1. Create `src/Features/<Feature>/` with the parts it needs, named as above, and add them to the
   solution under the same folders.
2. Contracts: services named `gsbc.<feature>.<Service>` (the gateway only routes `/gsbc.*`), a tier
   attribute on every method, permission nodes in a static class, a `[ProtoModel]`.
3. Api: `AddXxxApi()` registers its permissions, feeds and `DbContext` (its own schema, via
   `AddFeatureDbContext`); `MapXxxApi()` maps its services. Add both to Hosts.Api, and its data to
   Hosts.Migrator.
4. Client/App/Admin: `AddXxxApp()` / `AddXxxAdmin()` registers pages, navigation and surfaces.
5. Write `docs/features/<feature>.md` before the code. Add tests where a rule would otherwise go
   unguarded; not for coverage.
6. Add the projects to `GSBC.ChurchApp.slnx` under folders that match their paths.
7. Add each project, and its references as arrows, to [The projects](#the-projects), and run
   `tools/docs/architecture.py` to redraw the picture.
