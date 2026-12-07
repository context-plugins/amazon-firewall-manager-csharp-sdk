using System.Net.Http;

namespace AmazonFirewallManager.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
