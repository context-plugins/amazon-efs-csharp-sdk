using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class UpdateFileSystemProtectionError : ApiError
{
    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<FileSystemNotFound> _fileSystemNotFoundValue;

    private readonly Optional<IncorrectFileSystemLifeCycleState> _incorrectFileSystemLifeCycleStateValue;

    private readonly Optional<InsufficientThroughputCapacity> _insufficientThroughputCapacityValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private readonly Optional<TooManyRequests> _tooManyRequestsValue;

    private UpdateFileSystemProtectionError(Optional<BadRequest> badRequestValue,
        Optional<FileSystemNotFound> fileSystemNotFoundValue,
        Optional<IncorrectFileSystemLifeCycleState> incorrectFileSystemLifeCycleStateValue,
        Optional<InsufficientThroughputCapacity> insufficientThroughputCapacityValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<TooManyRequests> tooManyRequestsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestValue = badRequestValue;
        _fileSystemNotFoundValue = fileSystemNotFoundValue;
        _incorrectFileSystemLifeCycleStateValue = incorrectFileSystemLifeCycleStateValue;
        _insufficientThroughputCapacityValue = insufficientThroughputCapacityValue;
        _internalServerErrorValue = internalServerErrorValue;
        _tooManyRequestsValue = tooManyRequestsValue;
    }

    private static UpdateFileSystemProtectionError AsBadRequest(BadRequest value) =>
        new(Optional<BadRequest>.Some(value), default, default, default, default, default, default);

    private static UpdateFileSystemProtectionError AsFileSystemNotFound(FileSystemNotFound value) =>
        new(default, Optional<FileSystemNotFound>.Some(value), default, default, default, default, default);

    private static UpdateFileSystemProtectionError AsIncorrectFileSystemLifeCycleState(IncorrectFileSystemLifeCycleState value) =>
        new(
            default,
            default,
            Optional<IncorrectFileSystemLifeCycleState>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateFileSystemProtectionError AsInsufficientThroughputCapacity(InsufficientThroughputCapacity value) =>
        new(default, default, default, Optional<InsufficientThroughputCapacity>.Some(value), default, default, default);

    private static UpdateFileSystemProtectionError AsInternalServerError(InternalServerError value) =>
        new(default, default, default, default, Optional<InternalServerError>.Some(value), default, default);

    private static UpdateFileSystemProtectionError AsTooManyRequests(TooManyRequests value) =>
        new(default, default, default, default, default, Optional<TooManyRequests>.Some(value), default);

    private static UpdateFileSystemProtectionError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value) =>
        _fileSystemNotFoundValue.TryGetValue(out value);

    public bool TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value) =>
        _incorrectFileSystemLifeCycleStateValue.TryGetValue(out value);

    public bool TryGetInsufficientThroughputCapacity([NotNullWhen(true)] out InsufficientThroughputCapacity? value) =>
        _insufficientThroughputCapacityValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public bool TryGetTooManyRequests([NotNullWhen(true)] out TooManyRequests? value) =>
        _tooManyRequestsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequest, TResult> onBadRequest,
        Func<FileSystemNotFound, TResult> onFileSystemNotFound,
        Func<IncorrectFileSystemLifeCycleState, TResult> onIncorrectFileSystemLifeCycleState,
        Func<InsufficientThroughputCapacity, TResult> onInsufficientThroughputCapacity,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<TooManyRequests, TResult> onTooManyRequests,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetFileSystemNotFound(out var fileSystemNotFoundValue) => onFileSystemNotFound(
                fileSystemNotFoundValue),
            _ when TryGetIncorrectFileSystemLifeCycleState(
                out var incorrectFileSystemLifeCycleStateValue) => onIncorrectFileSystemLifeCycleState(
                incorrectFileSystemLifeCycleStateValue),
            _ when TryGetInsufficientThroughputCapacity(
                out var insufficientThroughputCapacityValue) => onInsufficientThroughputCapacity(
                insufficientThroughputCapacityValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetTooManyRequests(out var tooManyRequestsValue) => onTooManyRequests(tooManyRequestsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateFileSystemProtectionError)} holds no value.")
        };

    public void Match(Action<BadRequest> onBadRequest,
        Action<FileSystemNotFound> onFileSystemNotFound,
        Action<IncorrectFileSystemLifeCycleState> onIncorrectFileSystemLifeCycleState,
        Action<InsufficientThroughputCapacity> onInsufficientThroughputCapacity,
        Action<InternalServerError> onInternalServerError,
        Action<TooManyRequests> onTooManyRequests,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetFileSystemNotFound(out var fileSystemNotFoundValue)) onFileSystemNotFound(
            fileSystemNotFoundValue);
        else if (TryGetIncorrectFileSystemLifeCycleState(
            out var incorrectFileSystemLifeCycleStateValue)) onIncorrectFileSystemLifeCycleState(
            incorrectFileSystemLifeCycleStateValue);
        else if (TryGetInsufficientThroughputCapacity(
            out var insufficientThroughputCapacityValue)) onInsufficientThroughputCapacity(
            insufficientThroughputCapacityValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetTooManyRequests(out var tooManyRequestsValue)) onTooManyRequests(tooManyRequestsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateFileSystemProtectionError)} holds no value.");
    }

    private static Task<UpdateFileSystemProtectionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            404 => response.Json<FileSystemNotFound>().As(AsFileSystemNotFound),
            409 => response.Json<IncorrectFileSystemLifeCycleState>().As(AsIncorrectFileSystemLifeCycleState),
            429 => response.Json<TooManyRequests>().As(AsTooManyRequests),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            503 => response.Json<InsufficientThroughputCapacity>().As(AsInsufficientThroughputCapacity),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateFileSystemProtectionError> Response { get; } = new(Create);
}
