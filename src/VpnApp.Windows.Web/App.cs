using Microsoft.Extensions.Logging;
using VpnHood.AppLogic.Abstractions.Accounts;
using VpnHood.AppLogic.App;
using VpnHood.AppLogic.App.Services.Updaters;
using VpnHood.AppLogic.Portal;
using VpnHood.AppHosting.Avalonia.Desktop;
using VpnHood.AppHosting.Desktop;
using VpnHood.AppHosting.Desktop.WindowsTun;
using VpnHood.AppUi.Avalonia.Classic;
using VpnHood.Net.Toolkit.Logging;

namespace VpnApp.Windows.Web;

// The Windows build: the app to run when this process is the service, and the UI to show when it
// is the window. Which of the two a run is, the commands and the service itself are the host's.
internal static class App
{
    [STAThread]
    private static int Main(string[] args)
    {
        return WindowsDesktopHost.Run(args, new DesktopInitParams {
            AppId = AppConstants.AppId,
            AppName = AppConstants.AppName,
            AppVersion = Version.Parse(AppConstants.AppVersion),
            AppOptionsFactory = CreateAppOptions,
            IsAddAccessKeySupported = VpnAppOptions.IsAddAccessKeySupported,
            Ui = new AvaloniaDesktopUi<ClassicAvaloniaApp>()
        });
    }

    // The app's options, and this build's lines on top.
    private static AppOptions CreateAppOptions(AppOptionsContext context)
    {
        var appConfigs = VpnAppConfigs.Load();
        var options = VpnAppOptions.Create(context, appConfigs);
        // No store rules this build: a buyer may type a premium code in, or buy in your own shop.
        options.Premium = VpnAppOptions.CreatePremium(allowImportAccessCode: true, isPurchaseUrlSupported: true);
        options.AccountProvider = CreateAccountProvider(appConfigs, context);
        // An install made by your installer finds its update feed and its updater: the notice's Update downloads the
        // new version and Install hands it to the updater. A build run from its folder, as this template's, has none.
        if (WindowsAppUpdaterProvider.TryCreate(context) is { } updater)
            options.UpdaterOptions = new AppUpdaterOptions {
                UpdateInfoUrl = updater.UpdateInfoUrl,
                UpdaterProvider = updater
            };
        return options;
    }

    private static IAccountProvider? CreateAccountProvider(VpnAppConfigs appConfigs, AppOptionsContext context)
    {
        try {
            // no portal: the app has no account at all rather than half of one
            if (appConfigs.PortalBaseUri == null)
                return null;

            // the portal's own sign-in, and checkout in the browser of the person at the window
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
