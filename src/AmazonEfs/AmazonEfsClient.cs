using System.Net.Http;
using AmazonEfs.Api;
using AmazonEfs.Core;
using AmazonEfs.Core.Configuration;
using AmazonEfs.Core.Logging;
using AmazonEfs.Core.Models;

namespace AmazonEfs;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Elastic File System. 3 operation(s).
/// </summary>
public sealed class AmazonEfsClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEfsClient(HttpClient httpClient, AmazonEfsClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEfsClient/2015-02-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-02-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_EFS_LOG"),
            "AmazonEfsClient",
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

    public AccessPoints AccessPoints => field ??= new AccessPoints(_rawClient, _server, _auth);

    public Filesystems Filesystems => field ??= new Filesystems(_rawClient, _server, _auth);

    public MountTargets MountTargets => field ??= new MountTargets(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policy Policy => field ??= new Policy(_rawClient, _server, _auth);

    public ResourceTags ResourceTags => field ??= new ResourceTags(_rawClient, _server, _auth);
}
