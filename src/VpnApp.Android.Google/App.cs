using Android.Runtime;
using VpnHood.AppLogic.Accounts.Google.Android;
using VpnHood.AppLogic.App;
using VpnHood.AppLogic.App.Android.Constants;
using VpnHood.AppLogic.App.Services.Updaters;
using VpnHood.AppLogic.Portal;
using VpnHood.AppLogic.Stores.GooglePlay;
using VpnHood.AppLogic.Stores.GooglePlay.Billing;
using VpnHood.AppHosting.Avalonia.Android;
using VpnHood.AppUi.Avalonia.Classic;

namespace VpnApp.Android.Google;

[Application(
    Label = AppConstants.AppName,
    Icon = AndroidAppConstants.Icon,
    Banner = AndroidAppConstants.Banner,
    NetworkSecurityConfig = AndroidAppConstants.NetworkSecurityConfig,
    SupportsRtl = AndroidAppConstants.SupportsRtl,
    Debuggable = AppConstants.IsDebugMode,
    AllowBackup = AndroidAppConstants.AllowBackup)]
// The Google Play build: the app starts from the params below, then the UI, which MainActivity shows.
public class App(IntPtr javaReference, JniHandleOwnership transfer)
    : AndroidAvaloniaApplication<ClassicAvaloniaApp>(javaReference, transfer)
{
    // Called by the platform only in the app's own process: never in the VPN service's or the tile's.
    protected override AppInitParams CreateInitParams()
    {
        return new AppInitParams {
            AppId = PackageName ?? throw new InvalidOperationException("The app has no package name."),
            AppName = AppConstants.AppName,
            AppVersion = Version.Parse(AppConstants.AppVersion),
            StorageFolderName = "app", // never renamed once shipped: a new name is an empty folder
            AppOptionsFactory = CreateAppOptions
        };
    }

    // The app's options, and Google Play's lines on top.
    private static AppOptions CreateAppOptions(AppOptionsContext context)
    {
        var appConfigs = VpnAppConfigs.Load();
        var options = VpnAppOptions.Create(context, appConfigs);
        options.UserReviewProvider = new GooglePlayInAppUserReviewProvider();
        // Google sign-in, Play's billing, and your portal behind both: the portal maps each store product
        // to the plan it redeems. Without a portal the app has no account.
        options.AccountProvider = PortalAccountProvider.Create(new PortalAccountOptions {
            PortalBaseUrl = appConfigs.PortalBaseUri,
            PackageName = context.AppId,
            Storage = context.NoBackupStorage,
            AuthenticationExternalProviders = [new GoogleAuthenticationProvider(appConfigs.GoogleSignInClientId)],
            RestoreCredentialProvider = new GoogleRestoreCredentialProvider(),
            BillingProvider = new GooglePlayBillingProvider()
        });
        // A premium code may be typed in here; buying in your own shop may not: Play forbids steering
        // a buyer out of the store.
        options.Premium = VpnAppOptions.CreatePremium(allowImportAccessCode: true, isPurchaseUrlSupported: false);
        options.UpdaterOptions = new AppUpdaterOptions {
            UpdaterProvider = new GooglePlayAppUpdaterProvider(),
            // Play's own update gets its chance first: its screen comes once this phone's Play has
            // known the update for 3 days, counted by Play itself
            PromptDelay = TimeSpan.FromDays(3)
        };
        return options;
    }
}
