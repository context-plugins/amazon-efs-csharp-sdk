using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class CreateReplicationConfigurationError : ApiError
{
    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<FileSystemLimitExceeded> _fileSystemLimitExceededValue;

    private readonly Optional<FileSystemNotFound> _fileSystemNotFoundValue;

    private readonly Optional<InsufficientThroughputCapacity> _insufficientThroughputCapacityValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private CreateReplicationConfigurationError(Optional<BadRequest> badRequestValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<FileSystemLimitExceeded> fileSystemLimitExceededValue,
        Optional<FileSystemNotFound> fileSystemNotFoundValue,
        Optional<InsufficientThroughputCapacity> insufficientThroughputCapacityValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestValue = badRequestValue;
        _conflictExceptionValue = conflictExceptionValue;
        _fileSystemLimitExceededValue = fileSystemLimitExceededValue;
        _fileSystemNotFoundValue = fileSystemNotFoundValue;
        _insufficientThroughputCapacityValue = insufficientThroughputCapacityValue;
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static CreateReplicationConfigurationError AsBadRequest(BadRequest value) =>
        new(Optional<BadRequest>.Some(value), default, default, default, default, default, default);

    private static CreateReplicationConfigurationError AsConflictException(ConflictException value) =>
        new(default, Optional<ConflictException>.Some(value), default, default, default, default, default);

    private static CreateReplicationConfigurationError AsFileSystemLimitExceeded(FileSystemLimitExceeded value) =>
        new(default, default, Optional<FileSystemLimitExceeded>.Some(value), default, default, default, default);

    private static CreateReplicationConfigurationError AsFileSystemNotFound(FileSystemNotFound value) =>
        new(default, default, default, Optional<FileSystemNotFound>.Some(value), default, default, default);

    private static CreateReplicationConfigurationError AsInsufficientThroughputCapacity(InsufficientThroughputCapacity value) =>
        new(default, default, default, default, Optional<InsufficientThroughputCapacity>.Some(value), default, default);

    private static CreateReplicationConfigurationError AsInternalServerError(InternalServerError value) =>
        new(default, default, default, default, default, Optional<InternalServerError>.Some(value), default);

    private static CreateReplicationConfigurationError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetFileSystemLimitExceeded([NotNullWhen(true)] out FileSystemLimitExceeded? value) =>
        _fileSystemLimitExceededValue.TryGetValue(out value);

    public bool TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value) =>
        _fileSystemNotFoundValue.TryGetValue(out value);

    public bool TryGetInsufficientThroughputCapacity([NotNullWhen(true)] out InsufficientThroughputCapacity? value) =>
        _insufficientThroughputCapacityValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequest, TResult> onBadRequest,
        Func<ConflictException, TResult> onConflictException,
        Func<FileSystemLimitExceeded, TResult> onFileSystemLimitExceeded,
        Func<FileSystemNotFound, TResult> onFileSystemNotFound,
        Func<InsufficientThroughputCapacity, TResult> onInsufficientThroughputCapacity,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetFileSystemLimitExceeded(out var fileSystemLimitExceededValue) => onFileSystemLimitExceeded(
                fileSystemLimitExceededValue),
            _ when TryGetFileSystemNotFound(out var fileSystemNotFoundValue) => onFileSystemNotFound(
                fileSystemNotFoundValue),
            _ when TryGetInsufficientThroughputCapacity(
                out var insufficientThroughputCapacityValue) => onInsufficientThroughputCapacity(
                insufficientThroughputCapacityValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateReplicationConfigurationError)} holds no value.")
        };

    public void Match(Action<BadRequest> onBadRequest,
        Action<ConflictException> onConflictException,
        Action<FileSystemLimitExceeded> onFileSystemLimitExceeded,
        Action<FileSystemNotFound> onFileSystemNotFound,
        Action<InsufficientThroughputCapacity> onInsufficientThroughputCapacity,
        Action<InternalServerError> onInternalServerError,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetFileSystemLimitExceeded(out var fileSystemLimitExceededValue)) onFileSystemLimitExceeded(
            fileSystemLimitExceededValue);
        else if (TryGetFileSystemNotFound(out var fileSystemNotFoundValue)) onFileSystemNotFound(
            fileSystemNotFoundValue);
        else if (TryGetInsufficientThroughputCapacity(
            out var insufficientThroughputCapacityValue)) onInsufficientThroughputCapacity(
            insufficientThroughputCapacityValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateReplicationConfigurationError)} holds no value.");
    }

    private static Task<CreateReplicationConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            403 => response.Json<FileSystemLimitExceeded>().As(AsFileSystemLimitExceeded),
            404 => response.Json<FileSystemNotFound>().As(AsFileSystemNotFound),
            409 => response.Json<ConflictException>().As(AsConflictException),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            503 => response.Json<InsufficientThroughputCapacity>().As(AsInsufficientThroughputCapacity),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateReplicationConfigurationError> Response { get; } = new(Create);
}
