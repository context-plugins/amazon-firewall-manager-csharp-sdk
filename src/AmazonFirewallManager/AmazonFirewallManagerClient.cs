using System.Net.Http;
using AmazonFirewallManager.Api;
using AmazonFirewallManager.Core;
using AmazonFirewallManager.Core.Configuration;
using AmazonFirewallManager.Core.Logging;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager;

/// <summary>
/// Generated from AWS's published Smithy model for Firewall Management Service. 5 operation(s).
/// </summary>
public sealed class AmazonFirewallManagerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonFirewallManagerClient(HttpClient httpClient, AmazonFirewallManagerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonFirewallManagerClient/2018-01-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-01-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_FIREWALL_MANAGER_LOG"),
            "AmazonFirewallManagerClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AdminAccounts AdminAccounts => field ??= new AdminAccounts(_rawClient, _server, _auth);

    public AppsList AppsList => field ??= new AppsList(_rawClient, _server, _auth);

    public Compliance Compliance => field ??= new Compliance(_rawClient, _server, _auth);

    public MemberAccounts MemberAccounts => field ??= new MemberAccounts(_rawClient, _server, _auth);

    public NotificationChannel NotificationChannel => field ??= new NotificationChannel(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policies Policies => field ??= new Policies(_rawClient, _server, _auth);

    public ProtocolsList ProtocolsList => field ??= new ProtocolsList(_rawClient, _server, _auth);

    public Resources Resources => field ??= new Resources(_rawClient, _server, _auth);
}
