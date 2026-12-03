using Android.Runtime;
using Microsoft.Extensions.Logging;
using VpnHood.AppLogic.Abstractions.Accounts;
using VpnHood.AppLogic.Abstractions.Billing;
using VpnHood.AppLogic.Accounts.Google.Android;
using VpnHood.AppLogic.App;
using VpnHood.AppLogic.App.Android.Constants;
using VpnHood.AppLogic.App.Services.Updaters;
using VpnHood.AppLogic.Portal;
using VpnHood.AppLogic.Stores.GalaxyStore;
using VpnHood.AppLogic.Stores.GalaxyStore.Billing;
using VpnHood.AppHosting.Avalonia.Android;
using VpnHood.AppUi.Avalonia.Classic;
using VpnHood.Net.Toolkit.Logging;

namespace VpnApp.Android.Samsung;

[Application(
    Label = AppConstants.AppName,
    Icon = AndroidAppConstants.Icon,
    Banner = AndroidAppConstants.Banner,
    NetworkSecurityConfig = AndroidAppConstants.NetworkSecurityConfig,
    SupportsRtl = AndroidAppConstants.SupportsRtl,
    Debuggable = AppConstants.IsDebugMode,
    AllowBackup = AndroidAppConstants.AllowBackup)]
// The Galaxy Store build: the app starts from the params below, then the UI, which MainActivity shows.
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

    // The app's options, and Galaxy Store's lines on top. The licence agreement stays on, as
    // VpnAppOptions has it: Galaxy Store's install takes no acceptance of yours, and Samsung wants the
    // privacy policy shown in the app.
    private static AppOptions CreateAppOptions(AppOptionsContext context)
    {
        var appConfigs = VpnAppConfigs.Load();
        var options = VpnAppOptions.Create(context, appConfigs);
        options.UserReviewProvider = new GalaxyStoreInAppUserReviewProvider();
        options.AccountProvider = CreateAccountProvider(appConfigs, context);
        // A premium code may be typed in here; buying in your own shop may not: Samsung wants its own
        // checkout for what the app sells.
        options.Premium = VpnAppOptions.CreatePremium(allowImportAccessCode: true, isPurchaseUrlSupported: false);
        options.UpdaterOptions = new AppUpdaterOptions {
            // the version Galaxy Store sells, whose page the notice opens: Samsung allows no update from
            // outside the store
            UpdaterProvider = new GalaxyStoreAppUpdaterProvider(options.AppVersion, context.AppId),
            // Galaxy Store's own update gets its chance first, as Play's does in the Play build
            PromptDelay = TimeSpan.FromDays(3)
        };
        return options;
    }

    private static IAccountProvider? CreateAccountProvider(VpnAppConfigs appConfigs, AppOptionsContext context)
    {
        try {
            // no portal: the app has no account at all rather than half of one
            if (appConfigs.PortalBaseUri == null)
                return null;

            // Google knows this build by an OAuth client of its own (this package and its signing key),
            // made for the same client id as the Play build's.
            var googleSignInClientId = appConfigs.GoogleSignInClientId ??
                throw new InvalidOperationException("app/appsettings.json names a portal but no GoogleSignInClientId.");

            // Google sign-in, Samsung IAP, and your portal behind both: the portal maps each store
            // product to the plan it redeems.
            var authenticationProvider = new PortalAuthenticationProvider(context.NoBackupStorage,
                appConfigs.PortalBaseUri, context.AppId, [new GoogleAuthenticationProvider(googleSignInClientId)],
                restoreCredentialProvider: new GoogleRestoreCredentialProvider());
            return new PortalAccountProvider(authenticationProvider, TryCreateBillingProvider(),
                portalBaseUrl: appConfigs.PortalBaseUri, packageName: context.AppId);
        }
        catch (Exception ex) {
            VhLogger.Instance.LogError(ex, "Could not create the account provider.");
            return null;
        }
    }

    private static IBillingProvider? TryCreateBillingProvider()
    {
        try {
            // Samsung's test mode in a Debug build: its purchases cost nothing, and Samsung allows it
            // only while the app is Registering or Updating in Seller Portal.
            return new GalaxyStoreBillingProvider(isTestMode: AppConstants.IsDebugMode);
        }
        catch (Exception ex) {
            VhLogger.Instance.LogError(ex, "Could not create the Galaxy Store billing provider.");
            return null;
        }
    }
}
