using AmazonEfs.Core;
using AmazonEfs.Core.Authentication;
using AmazonEfs.Core.Authentication.ApiKey;

namespace AmazonEfs;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEfsClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_EFS_SIGV4"));
    }
}
