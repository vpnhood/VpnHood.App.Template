using VpnHood.AppLogic.App.Utils;

namespace VpnApp;

// What app/appsettings.json can say: the settings every VpnHood app has (AppConfigs) and this app's
// own below. None has a value in code: a key the file leaves out is null, and what needs it is off,
// or fails where it is used.
public class VpnAppConfigs : AppConfigs
{
    // Your portal: sign-in, plans and purchases. Left out, the app has no account at all.
    public Uri? PortalBaseUri { get; set; }

    // Google sign-in on the Play build: the OAuth client id Google issued for your package and your
    // signing key. Left out, that build offers the portal's own sign-in alone.
    public string? GoogleSignInClientId { get; set; }

    // The settings as this project embeds them, for every build.
    public static VpnAppConfigs Load() => AppConfigsLoader.Load<VpnAppConfigs>();
}
