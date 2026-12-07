using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class PutLifecycleConfigurationError : ApiError
{
    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<FileSystemNotFound> _fileSystemNotFoundValue;

    private readonly Optional<IncorrectFileSystemLifeCycleState> _incorrectFileSystemLifeCycleStateValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private PutLifecycleConfigurationError(Optional<BadRequest> badRequestValue,
        Optional<FileSystemNotFound> fileSystemNotFoundValue,
        Optional<IncorrectFileSystemLifeCycleState> incorrectFileSystemLifeCycleStateValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestValue = badRequestValue;
        _fileSystemNotFoundValue = fileSystemNotFoundValue;
        _incorrectFileSystemLifeCycleStateValue = incorrectFileSystemLifeCycleStateValue;
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static PutLifecycleConfigurationError AsBadRequest(BadRequest value) =>
        new(Optional<BadRequest>.Some(value), default, default, default, default);

    private static PutLifecycleConfigurationError AsFileSystemNotFound(FileSystemNotFound value) =>
        new(default, Optional<FileSystemNotFound>.Some(value), default, default, default);

    private static PutLifecycleConfigurationError AsIncorrectFileSystemLifeCycleState(IncorrectFileSystemLifeCycleState value) =>
        new(default, default, Optional<IncorrectFileSystemLifeCycleState>.Some(value), default, default);

    private static PutLifecycleConfigurationError AsInternalServerError(InternalServerError value) =>
        new(default, default, default, Optional<InternalServerError>.Some(value), default);

    private static PutLifecycleConfigurationError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value) =>
        _fileSystemNotFoundValue.TryGetValue(out value);

    public bool TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value) =>
        _incorrectFileSystemLifeCycleStateValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequest, TResult> onBadRequest,
        Func<FileSystemNotFound, TResult> onFileSystemNotFound,
        Func<IncorrectFileSystemLifeCycleState, TResult> onIncorrectFileSystemLifeCycleState,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetFileSystemNotFound(out var fileSystemNotFoundValue) => onFileSystemNotFound(
                fileSystemNotFoundValue),
            _ when TryGetIncorrectFileSystemLifeCycleState(
                out var incorrectFileSystemLifeCycleStateValue) => onIncorrectFileSystemLifeCycleState(
                incorrectFileSystemLifeCycleStateValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PutLifecycleConfigurationError)} holds no value.")
        };

    public void Match(Action<BadRequest> onBadRequest,
        Action<FileSystemNotFound> onFileSystemNotFound,
        Action<IncorrectFileSystemLifeCycleState> onIncorrectFileSystemLifeCycleState,
        Action<InternalServerError> onInternalServerError,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetFileSystemNotFound(out var fileSystemNotFoundValue)) onFileSystemNotFound(
            fileSystemNotFoundValue);
        else if (TryGetIncorrectFileSystemLifeCycleState(
            out var incorrectFileSystemLifeCycleStateValue)) onIncorrectFileSystemLifeCycleState(
            incorrectFileSystemLifeCycleStateValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PutLifecycleConfigurationError)} holds no value.");
    }

    private static Task<PutLifecycleConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            404 => response.Json<FileSystemNotFound>().As(AsFileSystemNotFound),
            409 => response.Json<IncorrectFileSystemLifeCycleState>().As(AsIncorrectFileSystemLifeCycleState),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PutLifecycleConfigurationError> Response { get; } = new(Create);
}
