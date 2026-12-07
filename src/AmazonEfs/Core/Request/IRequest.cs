using System.Net.Http;

namespace AmazonEfs.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
