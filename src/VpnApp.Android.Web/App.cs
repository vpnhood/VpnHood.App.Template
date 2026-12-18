using Android.Runtime;
using Microsoft.Extensions.Logging;
using VpnHood.AppLogic.Abstractions.Accounts;
using VpnHood.AppLogic.App;
using VpnHood.AppLogic.App.Android.Constants;
using VpnHood.AppLogic.App.Services.Updaters;
using VpnHood.AppLogic.Portal;
using VpnHood.AppLogic.Stores.AndroidWeb;
using VpnHood.AppHosting.Avalonia.Android;
using VpnHood.AppUi.Avalonia.Classic;
using VpnHood.Net.Toolkit.Logging;

namespace VpnApp.Android.Web;

[Application(
    Label = AppConstants.AppName,
    Icon = AndroidAppConstants.Icon,
    Banner = AndroidAppConstants.Banner,
    NetworkSecurityConfig = AndroidAppConstants.NetworkSecurityConfig,
    SupportsRtl = AndroidAppConstants.SupportsRtl,
    Debuggable = AppConstants.IsDebugMode,
    AllowBackup = AndroidAppConstants.AllowBackup)]
// The website's APK: the app starts from the params below, then the UI, which MainActivity shows.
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

    // The app's options, and this build's lines on top.
    private static AppOptions CreateAppOptions(AppOptionsContext context)
    {
        var appConfigs = VpnAppConfigs.Load();
        var options = VpnAppOptions.Create(context, appConfigs);
        // No store rules this build: a buyer may type a premium code in, or buy in your own shop.
        options.Premium = VpnAppOptions.CreatePremium(allowImportAccessCode: true, isPurchaseUrlSupported: true);
        options.AccountProvider = CreateAccountProvider(appConfigs, context);
        options.UpdaterOptions = CreateUpdaterOptions(appConfigs);
        return options;
    }

    // Your website's updates: the feed under UpdateInfoBaseUrl for this phone's processor, whose
    // newer version the notice downloads and installs. Without UpdateInfoBaseUrl the app hears of no
    // update.
    private static AppUpdaterOptions CreateUpdaterOptions(VpnAppConfigs appConfigs)
    {
        var updateInfoUrl = appConfigs.GetUpdateInfoUrl(AppConstants.PackageTitle,
            AndroidWebAppUpdaterProvider.FeedDistribution);
        return new AppUpdaterOptions {
            UpdateInfoUrl = updateInfoUrl,
            // not over a store's install, whose notice keeps the feed's link; no key to check, as Android
            // itself refuses a package signed with another key than the installed app's
            UpdaterProvider = updateInfoUrl is null ? null : AndroidWebAppUpdaterProvider.Create()
        };
    }

    private static IAccountProvider? CreateAccountProvider(VpnAppConfigs appConfigs, AppOptionsContext context)
    {
        try {
            // no portal: the app has no account at all rather than half of one
            if (appConfigs.PortalBaseUri == null)
                return null;

            // The portal's own sign-in, not Google's: an Android OAuth client is bound to a package name
            // and a signing key, and this build shares neither with the Play build. Checkout is in the
            // browser.
            var authenticationProvider = new PortalAuthenticationProvider(context.NoBackupStorage,
                appConfigs.PortalBaseUri, context.AppId, []);
            var billingProvider = new PortalWebBillingProvider(appConfigs.PortalBaseUri, context.AppId,
                authenticationProvider: authenticationProvider);
            return new PortalAccountProvider(authenticationProvider, billingProvider: billingProvider,
                portalBaseUrl: appConfigs.PortalBaseUri, packageName: context.AppId);
        }
        catch (Exception ex) {
            VhLogger.Instance.LogError(ex, "Could not create the account provider.");
            return null;
        }
    }
}
