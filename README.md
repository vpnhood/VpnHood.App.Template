# VpnHood App Template

Your own VPN app on VpnHood, for Android (Google Play, Galaxy Store and your website), iOS and the Apple
TV (App Store), Windows and Linux. Everything VpnHood comes from NuGet: this repository holds only your app.

## Make it your app

Change what's in `app/`:

1. **`app/app.props`**: your app's id base and name, your company, and its version. Every build
   takes its ids from them (the Android packages, the iOS bundles and App Group, the Windows and
   Linux ids), and the name it shows. Make the base your domain reversed, then the app's name, as
   VpnHood's own apps do (`com.vpnhood.connect`): `com.example.myvpn` is My VPN from example.com.
   Each build adds its platform and store to it (`com.example.myvpn.android` on Google Play,
   `com.example.myvpn.android.samsung` on Galaxy Store, `com.example.myvpn.android.web` for your
   website's APK), so every id says which app and which build it is: keep the ids the build makes. Choose the base before your first release: the stores
   and every install know your app by these ids, so they can't change later. `Company` is you as
   the app's maker, named in the consent summary, the other documents the app shows and the
   executables' details.

   `Version` is three numbers, and its third counts your releases: 1 for the first, as it stands,
   and one more for each after it, committed with the release. Never set it back, even when you raise the first two
   (1.0.7, then 1.1.8): it's Android's version code and iOS's build number, which the stores take
   only higher, and a phone installs no update from your website with a lower one.

   The iOS network extension builds its bundle id, its name, its versions and the App Group from
   these values in its own project (`src/VpnApp.Ios.Extension`). Leave those lines as they are: iOS
   accepts the extension only under an id that starts with the app's, App Store Connect wants its
   versions to be the app's, and the app and the extension share their data only through that one
   App Group.
2. **`app/appsettings.json`**: your settings. A key you leave out, or set to `null`, is off.

   | Key | What it is |
   | --- | --- |
   | `UiTheme` | `violet`, `blue`, or the name of [a look of your own](#a-look-of-your-own). |
   | `DefaultAccessKey` | The access key of your server, the one the app connects to. A Debug build without one uses VpnHood's test server. |
   | `Links` | The pages the app links to: `PrivacyPolicy` and `TermsOfUse` (the paywall, Settings > Privacy and the first run), and the menu's `Website`, `WhatsNew`, `Feedback`, `LinkedIn`, `Facebook`, `Instagram` and `X`. A link left out isn't shown. Without `TermsOfUse`, the App Store build links Apple's standard EULA; your terms, once set, have to name that EULA as the licence of a copy from the App Store, or be registered in App Store Connect as the app's own. |
   | `ShowPoweredBy` | The menu's "Powered by VpnHood! ENGINE" and the engine's card on the Credits page; `false` hides both. The engine's license, the LGPL 2.1, asks an app built on it to say so and name the license: an app that hides them says it elsewhere, such as in its documentation. |
   | `PoweredByText` | Words of your own after "Powered by", such as your company's name, in place of "VpnHood! ENGINE". The Credits page keeps the engine's card. |
   | `WebHostPort` | The port of the app's local web host, which a paired phone's address names; two apps on one device need two. Left out, 9090, and 9091 in a Debug build. |
   | `PortalBaseUri` | Your portal, for sign-in, plans and purchases. Without it the app has no accounts. |
   | `GoogleSignInClientId` | Google sign-in on the Play and Galaxy Store builds. Without it they offer your portal's own sign-in alone. Google knows each of the two by an Android OAuth client of its own, for its package and signing key, made for this one client id. |
   | `RemoteSettingsUrl` | Settings the app fetches while it runs. |
   | `Ga4MeasurementId`, `AllowEndPointTracker` | Analytics, off unless set. The App Store build never sends any. |
   | `UpdateInfoBaseUrl` | Where the website APK's update feeds are ([Publish the website build](#publish-the-website-build)). Left out, that build hears of no update. |

   An `appsettings.Debug.json` or `appsettings.Release.json` beside it overrides the keys it names,
   in that configuration only.
3. **`app/branding/`**: what the app shows as its own. Each file here replaces the VpnHood UI's file
   of the same path.

   | File | What it is |
   | --- | --- |
   | `images/logo.png` | Your logo: a square PNG, 150×150 or larger. The app shows it at 50×50. |
   | `content/en/privacy-consent.md` | The summary the app shows on first run, with `{appName}` and `{companyName}` filled in. It's legal text, so make it say what you and your servers actually do. For another language, add `content/<language>/privacy-consent.md`; a language without one shows English. |
   | `themes/<name>/manifest.json` | [A look of your own](#a-look-of-your-own): your colours, and how the home page is laid out. |

### A look of your own

`violet` and `blue` are VpnHood's looks. For your own colours and layout, add `app/branding/themes/acme/manifest.json`, `acme`
being any name you like, and set `UiTheme` to that name:

```json
{
  "schemaVersion": 1,
  "basedOn": "blue",
  "home": "globe",
  "settings": "buttons",
  "menu": "bottom",
  "tones": {
    "Blue20": "#eceef6",
    "Blue50": "#9da9ff",
    "Blue100": "#848fff",
    "Blue200": "#3c37af",
    "Blue280": "#2c278a",
    "Blue290": "#25207a",
    "Blue300": "#221d71",
    "Blue330": "#1c185e",
    "Blue400": "#130e4a",
    "Blue500": "#0a0830",
    "Green100": "#b6c0ff"
  },
  "colors": {
    "windowBackground": "#3c37af",
    "navigationBar": "#221d71",
    "progressBar": "#848fff"
  }
}
```

| Name | What it is |
| --- | --- |
| `basedOn` | `blue` or `violet`: the look yours starts from. |
| `home` | The home page: `classic`, `map`, `globe`, `switch` or `cards`. |
| `settings` | How the home page shows the location, the splits and the protocol: `rows`, `buttons` or `drawer`. |
| `menu` | Where the menu is: `drawer`, or `bottom` for a bar at the foot of the app. |
| `tones` | Your colours, each in place of VpnHood's colour of that name. The names are in VpnHood's [Colors.axaml](https://github.com/vpnhood/VpnHood/blob/main/src/libs/AppUi/VpnHood.AppUi.Avalonia.Classic/Styles/Colors.axaml). From light to dark is the easiest order to keep: `Blue200` to `Blue500` are backgrounds, and `Blue100` and `Green100` stand out on them. |
| `colors` | What's around the pages: the window before the first page is drawn, Android's navigation bar and the progress bar. |

`home`, `settings` and `menu` may be left out, and so may any tone: the app then keeps VpnHood's.

The access key gives access to your servers, so keep it out of a public repository.

The menu's Credits page shows IP2Location's credit in your app's name. The app's country data is
free under CC BY-SA 4.0 on that condition
([licensing notes](https://github.com/vpnhood/VpnHood.Net.IpLocations.Assets.Ip2LocationLite#licensing--read-this-before-you-ship)).

Then replace the icons, which are neutral placeholders, with yours: four SVGs in `app/icons/`, from
which the build draws every size Android, iOS and the Apple TV ask for, and the Windows and Linux
builds' icon beside them.

| File | What it is |
| --- | --- |
| `icon_background.svg` | The icon's background, full bleed. Keep it opaque; iOS rounds the corners itself, and the Apple TV's icon, wider than high, shows a band across its middle. |
| `icon_foreground.svg` | Your logo at full size. Android shows it at 64%: keep it inside the circle that touches the square's sides, which a round launcher shows whole. iOS shows the whole square, and the Apple TV the whole logo, in the middle of its icon. |
| `icon_monochrome.svg` | Your logo in one colour, which the system paints: Android's notifications, Quick Settings tile and themed icon. |
| `banner.svg` | The wide banner, 16:9, that Android TV shows, and the Apple TV's top shelf, which shows only its middle: keep what it shows within the middle 55% of its height. |
| `app.ico` | The Windows and Linux builds' icon: the executable's, the tray's and the Linux menu's. Store its 256 px picture as PNG, as icon editors do: the Linux build reads that one. Store its smaller pictures as PNG too, and the Linux menu and tray and the Store package's small logos use each at its size, as Windows does, where they would shrink the 256 px one: so a detail too small to see, a name in the logo, can be left out of them. |

## Android settings

Each Android head (`src/VpnApp.Android.Google`, `src/VpnApp.Android.Samsung`, `src/VpnApp.Android.Web`) has two
files of its own:

| File | What it is |
| --- | --- |
| `Properties/AndroidManifest.xml` | The Android version the app is written for, and the files below that it uses. |
| `Resources/xml/locales_config.xml` | The languages Android's per-app language setting offers. Name only the languages your app's words come in. |

The VpnHood packages give the rest, and a head changes any of it by adding a file of the same name
to its `Resources/xml/`. That file takes the place of the package's whole, so start from a copy of
the package's (in VpnHood's `src/libs/AppLogic/VpnHood.AppLogic.App.Android/Resources/xml/`):

| File | What it is |
| --- | --- |
| `backup_rules.xml` | What Android's backup leaves out, on Android 11 and older. |
| `data_extraction_rules.xml` | What Android's backup and a move to a new phone leave out, on Android 12 and newer. The package's leave out what belongs to one install only: an SDK's ids and unsent reports. |
| `network_security_config.xml` | Which servers the app may reach without TLS (only the device itself), and the certificate roots it trusts beyond the phone's own: Let's Encrypt's, which Android 7.0 lacks. |

Each head's `App.cs` sets the app's switches in its `[Application]` attribute: backup on or off, the
network security config, right-to-left layouts. The VPN's permissions come with the packages: every
VPN app needs them.

## Build

| Build | Project | Needs |
| --- | --- | --- |
| Google Play | `src/VpnApp.Android.Google` | .NET 11 SDK with the `android` workload |
| Galaxy Store | `src/VpnApp.Android.Samsung` | .NET 11 SDK with the `android` workload |
| Website APK | `src/VpnApp.Android.Web` | .NET 11 SDK with the `android` workload |
| App Store | `src/VpnApp.Ios.Apple` (bundles `src/VpnApp.Ios.Extension`), one app for iOS and the Apple TV | .NET 11 SDK with the `ios` and `tvos` workloads, and a Mac with Xcode to sign and run it |
| Windows | `src/VpnApp.Windows.Web` (with `src/VpnApp.Windows.VpnHost`, the VPN service's own process) | .NET 11 SDK |
| Linux | `src/VpnApp.Linux.Web` (with `src/VpnApp.Linux.VpnHost`, the VPN service's own process) | .NET 11 SDK |

For example, `dotnet build src/VpnApp.Windows.Web`. The App Store build makes both apps; `-f net11.0-ios`
or `-f net11.0-tvos` makes one.

A Debug build of the Windows or Linux app is called by the short name and `Debug` (`MyVPNDebug`), its
service and VPN host too, so it runs beside an installed release of your app. Run from your IDE, it starts with
`dev`, which runs the service and the window in one process, so a debugger needs no installed service.

The VpnHood packages come at the version this template names. To take another, a newer VpnHood for
example, add `<VpnHoodVersion>9.2.900</VpnHoodVersion>` to `app/app.props`, with the version you want.

## Publish the website build

A publish signs the website APK and, once `UpdateInfoBaseUrl` is set, writes its update feed beside
it, in the project's `publish` folder. Each release takes two:

```shell
dotnet publish src/VpnApp.Android.Web -c Release <signing>
dotnet publish src/VpnApp.Android.Web -c Release -p:VpnAppArm64Apk=true <signing>
```

The first makes `<title>-android-web.apk`, for every phone, and its feed `<title>-android-web.json`;
the second the arm64 APK, a third the size, and `<title>-android-web-arm64.json`. Put all four at
`UpdateInfoBaseUrl` with every release: a phone with an arm64 processor, which most are, reads only
the arm64 feed, and any other only the universal one. `<signing>` names your keystore
(`-p:AndroidKeyStore=true -p:AndroidSigningKeyStore=… -p:AndroidSigningKeyAlias=…
-p:AndroidSigningStorePass=… -p:AndroidSigningKeyPass=…`). Sign every release with the same key:
Android installs an update only over a copy signed with it.

## What the template leaves to you

- Ads, crash reports, and install attribution.
- The Windows and Linux builds' installers and their update feeds.
- Publishing to the stores: VpnHood's [publishing guides](https://github.com/vpnhood/VpnHood/blob/develop/docs/publish-your-app/README.md#7-creating-the-app-in-each-store)
  have each store's steps.
