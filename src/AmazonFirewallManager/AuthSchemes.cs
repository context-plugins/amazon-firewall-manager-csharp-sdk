using AmazonFirewallManager.Core;
using AmazonFirewallManager.Core.Authentication;
using AmazonFirewallManager.Core.Authentication.ApiKey;

namespace AmazonFirewallManager;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonFirewallManagerClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_FIREWALL_MANAGER_SIGV4"));
    }
}
