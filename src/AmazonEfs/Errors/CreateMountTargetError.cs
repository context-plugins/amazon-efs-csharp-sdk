using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class CreateMountTargetError : ApiError
{
    private readonly Optional<AvailabilityZonesMismatch> _availabilityZonesMismatchValue;

    private readonly Optional<FileSystemNotFound> _fileSystemNotFoundValue;

    private readonly Optional<IncorrectFileSystemLifeCycleState> _incorrectFileSystemLifeCycleStateValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private CreateMountTargetError(Optional<AvailabilityZonesMismatch> availabilityZonesMismatchValue,
        Optional<FileSystemNotFound> fileSystemNotFoundValue,
        Optional<IncorrectFileSystemLifeCycleState> incorrectFileSystemLifeCycleStateValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _availabilityZonesMismatchValue = availabilityZonesMismatchValue;
        _fileSystemNotFoundValue = fileSystemNotFoundValue;
        _incorrectFileSystemLifeCycleStateValue = incorrectFileSystemLifeCycleStateValue;
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static CreateMountTargetError AsAvailabilityZonesMismatch(AvailabilityZonesMismatch value) =>
        new(Optional<AvailabilityZonesMismatch>.Some(value), default, default, default, default);

    private static CreateMountTargetError AsFileSystemNotFound(FileSystemNotFound value) =>
        new(default, Optional<FileSystemNotFound>.Some(value), default, default, default);

    private static CreateMountTargetError AsIncorrectFileSystemLifeCycleState(IncorrectFileSystemLifeCycleState value) =>
        new(default, default, Optional<IncorrectFileSystemLifeCycleState>.Some(value), default, default);

    private static CreateMountTargetError AsInternalServerError(InternalServerError value) =>
        new(default, default, default, Optional<InternalServerError>.Some(value), default);

    private static CreateMountTargetError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAvailabilityZonesMismatch([NotNullWhen(true)] out AvailabilityZonesMismatch? value) =>
        _availabilityZonesMismatchValue.TryGetValue(out value);

    public bool TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value) =>
        _fileSystemNotFoundValue.TryGetValue(out value);

    public bool TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value) =>
        _incorrectFileSystemLifeCycleStateValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AvailabilityZonesMismatch, TResult> onAvailabilityZonesMismatch,
        Func<FileSystemNotFound, TResult> onFileSystemNotFound,
        Func<IncorrectFileSystemLifeCycleState, TResult> onIncorrectFileSystemLifeCycleState,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAvailabilityZonesMismatch(
                out var availabilityZonesMismatchValue) => onAvailabilityZonesMismatch(availabilityZonesMismatchValue),
            _ when TryGetFileSystemNotFound(out var fileSystemNotFoundValue) => onFileSystemNotFound(
                fileSystemNotFoundValue),
            _ when TryGetIncorrectFileSystemLifeCycleState(
                out var incorrectFileSystemLifeCycleStateValue) => onIncorrectFileSystemLifeCycleState(
                incorrectFileSystemLifeCycleStateValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateMountTargetError)} holds no value.")
        };

    public void Match(Action<AvailabilityZonesMismatch> onAvailabilityZonesMismatch,
        Action<FileSystemNotFound> onFileSystemNotFound,
        Action<IncorrectFileSystemLifeCycleState> onIncorrectFileSystemLifeCycleState,
        Action<InternalServerError> onInternalServerError,
        Action<RawError> otherwise)
    {
        if (TryGetAvailabilityZonesMismatch(out var availabilityZonesMismatchValue)) onAvailabilityZonesMismatch(
            availabilityZonesMismatchValue);
        else if (TryGetFileSystemNotFound(out var fileSystemNotFoundValue)) onFileSystemNotFound(
            fileSystemNotFoundValue);
        else if (TryGetIncorrectFileSystemLifeCycleState(
            out var incorrectFileSystemLifeCycleStateValue)) onIncorrectFileSystemLifeCycleState(
            incorrectFileSystemLifeCycleStateValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateMountTargetError)} holds no value.");
    }

    private static Task<CreateMountTargetError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<AvailabilityZonesMismatch>().As(AsAvailabilityZonesMismatch),
            404 => response.Json<FileSystemNotFound>().As(AsFileSystemNotFound),
            409 => response.Json<IncorrectFileSystemLifeCycleState>().As(AsIncorrectFileSystemLifeCycleState),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateMountTargetError> Response { get; } = new(Create);
}
