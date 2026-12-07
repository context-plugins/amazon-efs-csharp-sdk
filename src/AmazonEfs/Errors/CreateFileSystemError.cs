using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class CreateFileSystemError : ApiError
{
    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<FileSystemAlreadyExists> _fileSystemAlreadyExistsValue;

    private readonly Optional<FileSystemLimitExceeded> _fileSystemLimitExceededValue;

    private readonly Optional<InsufficientThroughputCapacity> _insufficientThroughputCapacityValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private CreateFileSystemError(Optional<BadRequest> badRequestValue,
        Optional<FileSystemAlreadyExists> fileSystemAlreadyExistsValue,
        Optional<FileSystemLimitExceeded> fileSystemLimitExceededValue,
        Optional<InsufficientThroughputCapacity> insufficientThroughputCapacityValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestValue = badRequestValue;
        _fileSystemAlreadyExistsValue = fileSystemAlreadyExistsValue;
        _fileSystemLimitExceededValue = fileSystemLimitExceededValue;
        _insufficientThroughputCapacityValue = insufficientThroughputCapacityValue;
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static CreateFileSystemError AsBadRequest(BadRequest value) =>
        new(Optional<BadRequest>.Some(value), default, default, default, default, default);

    private static CreateFileSystemError AsFileSystemAlreadyExists(FileSystemAlreadyExists value) =>
        new(default, Optional<FileSystemAlreadyExists>.Some(value), default, default, default, default);

    private static CreateFileSystemError AsFileSystemLimitExceeded(FileSystemLimitExceeded value) =>
        new(default, default, Optional<FileSystemLimitExceeded>.Some(value), default, default, default);

    private static CreateFileSystemError AsInsufficientThroughputCapacity(InsufficientThroughputCapacity value) =>
        new(default, default, default, Optional<InsufficientThroughputCapacity>.Some(value), default, default);

    private static CreateFileSystemError AsInternalServerError(InternalServerError value) =>
        new(default, default, default, default, Optional<InternalServerError>.Some(value), default);

    private static CreateFileSystemError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetFileSystemAlreadyExists([NotNullWhen(true)] out FileSystemAlreadyExists? value) =>
        _fileSystemAlreadyExistsValue.TryGetValue(out value);

    public bool TryGetFileSystemLimitExceeded([NotNullWhen(true)] out FileSystemLimitExceeded? value) =>
        _fileSystemLimitExceededValue.TryGetValue(out value);

    public bool TryGetInsufficientThroughputCapacity([NotNullWhen(true)] out InsufficientThroughputCapacity? value) =>
        _insufficientThroughputCapacityValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequest, TResult> onBadRequest,
        Func<FileSystemAlreadyExists, TResult> onFileSystemAlreadyExists,
        Func<FileSystemLimitExceeded, TResult> onFileSystemLimitExceeded,
        Func<InsufficientThroughputCapacity, TResult> onInsufficientThroughputCapacity,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetFileSystemAlreadyExists(out var fileSystemAlreadyExistsValue) => onFileSystemAlreadyExists(
                fileSystemAlreadyExistsValue),
            _ when TryGetFileSystemLimitExceeded(out var fileSystemLimitExceededValue) => onFileSystemLimitExceeded(
                fileSystemLimitExceededValue),
            _ when TryGetInsufficientThroughputCapacity(
                out var insufficientThroughputCapacityValue) => onInsufficientThroughputCapacity(
                insufficientThroughputCapacityValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateFileSystemError)} holds no value.")
        };

    public void Match(Action<BadRequest> onBadRequest,
        Action<FileSystemAlreadyExists> onFileSystemAlreadyExists,
        Action<FileSystemLimitExceeded> onFileSystemLimitExceeded,
        Action<InsufficientThroughputCapacity> onInsufficientThroughputCapacity,
        Action<InternalServerError> onInternalServerError,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetFileSystemAlreadyExists(out var fileSystemAlreadyExistsValue)) onFileSystemAlreadyExists(
            fileSystemAlreadyExistsValue);
        else if (TryGetFileSystemLimitExceeded(out var fileSystemLimitExceededValue)) onFileSystemLimitExceeded(
            fileSystemLimitExceededValue);
        else if (TryGetInsufficientThroughputCapacity(
            out var insufficientThroughputCapacityValue)) onInsufficientThroughputCapacity(
            insufficientThroughputCapacityValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateFileSystemError)} holds no value.");
    }

    private static Task<CreateFileSystemError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            403 => response.Json<FileSystemLimitExceeded>().As(AsFileSystemLimitExceeded),
            409 => response.Json<FileSystemAlreadyExists>().As(AsFileSystemAlreadyExists),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            503 => response.Json<InsufficientThroughputCapacity>().As(AsInsufficientThroughputCapacity),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateFileSystemError> Response { get; } = new(Create);
}
