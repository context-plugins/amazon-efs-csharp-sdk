using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class DeleteFileSystemError : ApiError
{
    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<FileSystemInUse> _fileSystemInUseValue;

    private readonly Optional<FileSystemNotFound> _fileSystemNotFoundValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private DeleteFileSystemError(Optional<BadRequest> badRequestValue,
        Optional<FileSystemInUse> fileSystemInUseValue,
        Optional<FileSystemNotFound> fileSystemNotFoundValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestValue = badRequestValue;
        _fileSystemInUseValue = fileSystemInUseValue;
        _fileSystemNotFoundValue = fileSystemNotFoundValue;
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static DeleteFileSystemError AsBadRequest(BadRequest value) =>
        new(Optional<BadRequest>.Some(value), default, default, default, default);

    private static DeleteFileSystemError AsFileSystemInUse(FileSystemInUse value) =>
        new(default, Optional<FileSystemInUse>.Some(value), default, default, default);

    private static DeleteFileSystemError AsFileSystemNotFound(FileSystemNotFound value) =>
        new(default, default, Optional<FileSystemNotFound>.Some(value), default, default);

    private static DeleteFileSystemError AsInternalServerError(InternalServerError value) =>
        new(default, default, default, Optional<InternalServerError>.Some(value), default);

    private static DeleteFileSystemError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetFileSystemInUse([NotNullWhen(true)] out FileSystemInUse? value) =>
        _fileSystemInUseValue.TryGetValue(out value);

    public bool TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value) =>
        _fileSystemNotFoundValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequest, TResult> onBadRequest,
        Func<FileSystemInUse, TResult> onFileSystemInUse,
        Func<FileSystemNotFound, TResult> onFileSystemNotFound,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetFileSystemInUse(out var fileSystemInUseValue) => onFileSystemInUse(fileSystemInUseValue),
            _ when TryGetFileSystemNotFound(out var fileSystemNotFoundValue) => onFileSystemNotFound(
                fileSystemNotFoundValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteFileSystemError)} holds no value.")
        };

    public void Match(Action<BadRequest> onBadRequest,
        Action<FileSystemInUse> onFileSystemInUse,
        Action<FileSystemNotFound> onFileSystemNotFound,
        Action<InternalServerError> onInternalServerError,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetFileSystemInUse(out var fileSystemInUseValue)) onFileSystemInUse(fileSystemInUseValue);
        else if (TryGetFileSystemNotFound(out var fileSystemNotFoundValue)) onFileSystemNotFound(
            fileSystemNotFoundValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteFileSystemError)} holds no value.");
    }

    private static Task<DeleteFileSystemError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            404 => response.Json<FileSystemNotFound>().As(AsFileSystemNotFound),
            409 => response.Json<FileSystemInUse>().As(AsFileSystemInUse),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteFileSystemError> Response { get; } = new(Create);
}
