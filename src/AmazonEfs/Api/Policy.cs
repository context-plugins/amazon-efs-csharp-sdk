using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonEfs.Core;
using AmazonEfs.Core.Exceptions;
using AmazonEfs.Core.Models;
using AmazonEfs.Core.Request;
using AmazonEfs.Core.Response;
using AmazonEfs.Errors;
using AmazonEfs.Models;
using AmazonEfs.Requests.Policy;

namespace AmazonEfs.Api;

public sealed class Policy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Policy(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete File System Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFileSystemPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the FileSystemPolicy for the specified file system. The default FileSystemPolicy goes into effect once the existing policy is deleted. For more information about the default file system policy, see Using Resource-based Policies with EFS. This operation requires permissions for the elasticfilesystem:DeleteFileSystemPolicy action.
    /// </remarks>
    public Task<string> DeleteFileSystemPolicy(DeleteFileSystemPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2015-02-01/file-systems/{FileSystemId}/policy"),
            [new TemplateParam("FileSystemId", request.FileSystemId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteFileSystemPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete File System Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteFileSystemPolicyError"/> instance.</returns>
    /// <remarks>
    /// Deletes the FileSystemPolicy for the specified file system. The default FileSystemPolicy goes into effect once the existing policy is deleted. For more information about the default file system policy, see Using Resource-based Policies with EFS. This operation requires permissions for the elasticfilesystem:DeleteFileSystemPolicy action.
    /// </remarks>
    public Task<ApiResult<string, DeleteFileSystemPolicyError>> DeleteFileSystemPolicyAsResult(DeleteFileSystemPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2015-02-01/file-systems/{FileSystemId}/policy"),
            [new TemplateParam("FileSystemId", request.FileSystemId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteFileSystemPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe File System Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FileSystemPolicyDescription"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeFileSystemPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the FileSystemPolicy for the specified EFS file system. This operation requires permissions for the elasticfilesystem:DescribeFileSystemPolicy action.
    /// </remarks>
    public Task<FileSystemPolicyDescription> DescribeFileSystemPolicy(DescribeFileSystemPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2015-02-01/file-systems/{FileSystemId}/policy"),
            [new TemplateParam("FileSystemId", request.FileSystemId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FileSystemPolicyDescription>(),
            DescribeFileSystemPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe File System Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FileSystemPolicyDescription"/> of <see cref="DescribeFileSystemPolicyError"/> instance.</returns>
    /// <remarks>
    /// Returns the FileSystemPolicy for the specified EFS file system. This operation requires permissions for the elasticfilesystem:DescribeFileSystemPolicy action.
    /// </remarks>
    public Task<ApiResult<FileSystemPolicyDescription, DescribeFileSystemPolicyError>> DescribeFileSystemPolicyAsResult(DescribeFileSystemPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2015-02-01/file-systems/{FileSystemId}/policy"),
            [new TemplateParam("FileSystemId", request.FileSystemId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FileSystemPolicyDescription>(),
            DescribeFileSystemPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put File System Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FileSystemPolicyDescription"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutFileSystemPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Applies an Amazon EFS FileSystemPolicy to an Amazon EFS file system. A file system policy is an IAM resource-based policy and can contain multiple policy statements. A file system always has exactly one file system policy, which can be the default policy or an explicit policy set or updated using this API operation. EFS file system policies have a 20,000 character limit. When an explicit policy is set, it overrides the default policy. For more information about the default file system policy, see Default EFS file system policy. EFS file system policies have a 20,000 character limit. This operation requires permissions for the elasticfilesystem:PutFileSystemPolicy action.
    /// </remarks>
    public Task<FileSystemPolicyDescription> PutFileSystemPolicy(PutFileSystemPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2015-02-01/file-systems/{FileSystemId}/policy"),
            [new TemplateParam("FileSystemId", request.FileSystemId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FileSystemPolicyDescription>(),
            PutFileSystemPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put File System Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FileSystemPolicyDescription"/> of <see cref="PutFileSystemPolicyError"/> instance.</returns>
    /// <remarks>
    /// Applies an Amazon EFS FileSystemPolicy to an Amazon EFS file system. A file system policy is an IAM resource-based policy and can contain multiple policy statements. A file system always has exactly one file system policy, which can be the default policy or an explicit policy set or updated using this API operation. EFS file system policies have a 20,000 character limit. When an explicit policy is set, it overrides the default policy. For more information about the default file system policy, see Default EFS file system policy. EFS file system policies have a 20,000 character limit. This operation requires permissions for the elasticfilesystem:PutFileSystemPolicy action.
    /// </remarks>
    public Task<ApiResult<FileSystemPolicyDescription, PutFileSystemPolicyError>> PutFileSystemPolicyAsResult(PutFileSystemPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2015-02-01/file-systems/{FileSystemId}/policy"),
            [new TemplateParam("FileSystemId", request.FileSystemId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FileSystemPolicyDescription>(),
            PutFileSystemPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
