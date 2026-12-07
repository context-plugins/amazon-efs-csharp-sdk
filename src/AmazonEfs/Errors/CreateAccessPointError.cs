using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class CreateAccessPointError : ApiError
{
    private readonly Optional<AccessPointAlreadyExists> _accessPointAlreadyExistsValue;

    private readonly Optional<AccessPointLimitExceeded> _accessPointLimitExceededValue;

    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<FileSystemNotFound> _fileSystemNotFoundValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private CreateAccessPointError(Optional<AccessPointAlreadyExists> accessPointAlreadyExistsValue,
        Optional<AccessPointLimitExceeded> accessPointLimitExceededValue,
        Optional<BadRequest> badRequestValue,
        Optional<FileSystemNotFound> fileSystemNotFoundValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessPointAlreadyExistsValue = accessPointAlreadyExistsValue;
        _accessPointLimitExceededValue = accessPointLimitExceededValue;
        _badRequestValue = badRequestValue;
        _fileSystemNotFoundValue = fileSystemNotFoundValue;
        _internalServerErrorValue = internalServerErrorValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static CreateAccessPointError AsAccessPointAlreadyExists(AccessPointAlreadyExists value) =>
        new(Optional<AccessPointAlreadyExists>.Some(value), default, default, default, default, default, default);

    private static CreateAccessPointError AsAccessPointLimitExceeded(AccessPointLimitExceeded value) =>
        new(default, Optional<AccessPointLimitExceeded>.Some(value), default, default, default, default, default);

    private static CreateAccessPointError AsBadRequest(BadRequest value) =>
        new(default, default, Optional<BadRequest>.Some(value), default, default, default, default);

    private static CreateAccessPointError AsFileSystemNotFound(FileSystemNotFound value) =>
        new(default, default, default, Optional<FileSystemNotFound>.Some(value), default, default, default);

    private static CreateAccessPointError AsInternalServerError(InternalServerError value) =>
        new(default, default, default, default, Optional<InternalServerError>.Some(value), default, default);

    private static CreateAccessPointError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static CreateAccessPointError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessPointAlreadyExists([NotNullWhen(true)] out AccessPointAlreadyExists? value) =>
        _accessPointAlreadyExistsValue.TryGetValue(out value);

    public bool TryGetAccessPointLimitExceeded([NotNullWhen(true)] out AccessPointLimitExceeded? value) =>
        _accessPointLimitExceededValue.TryGetValue(out value);

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value) =>
        _fileSystemNotFoundValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessPointAlreadyExists, TResult> onAccessPointAlreadyExists,
        Func<AccessPointLimitExceeded, TResult> onAccessPointLimitExceeded,
        Func<BadRequest, TResult> onBadRequest,
        Func<FileSystemNotFound, TResult> onFileSystemNotFound,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessPointAlreadyExists(out var accessPointAlreadyExistsValue) => onAccessPointAlreadyExists(
                accessPointAlreadyExistsValue),
            _ when TryGetAccessPointLimitExceeded(out var accessPointLimitExceededValue) => onAccessPointLimitExceeded(
                accessPointLimitExceededValue),
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetFileSystemNotFound(out var fileSystemNotFoundValue) => onFileSystemNotFound(
                fileSystemNotFoundValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateAccessPointError)} holds no value.")
        };

    public void Match(Action<AccessPointAlreadyExists> onAccessPointAlreadyExists,
        Action<AccessPointLimitExceeded> onAccessPointLimitExceeded,
        Action<BadRequest> onBadRequest,
        Action<FileSystemNotFound> onFileSystemNotFound,
        Action<InternalServerError> onInternalServerError,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessPointAlreadyExists(out var accessPointAlreadyExistsValue)) onAccessPointAlreadyExists(
            accessPointAlreadyExistsValue);
        else if (TryGetAccessPointLimitExceeded(out var accessPointLimitExceededValue)) onAccessPointLimitExceeded(
            accessPointLimitExceededValue);
        else if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetFileSystemNotFound(out var fileSystemNotFoundValue)) onFileSystemNotFound(
            fileSystemNotFoundValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateAccessPointError)} holds no value.");
    }

    private static Task<CreateAccessPointError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            403 => response.Json<AccessPointLimitExceeded>().As(AsAccessPointLimitExceeded),
            404 => response.Json<FileSystemNotFound>().As(AsFileSystemNotFound),
            409 => response.Json<AccessPointAlreadyExists>().As(AsAccessPointAlreadyExists),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateAccessPointError> Response { get; } = new(Create);
}
