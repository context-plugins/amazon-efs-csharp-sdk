using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class DeleteMountTargetError : ApiError
{
    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<DependencyTimeout> _dependencyTimeoutValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private readonly Optional<MountTargetNotFound> _mountTargetNotFoundValue;

    private DeleteMountTargetError(Optional<BadRequest> badRequestValue,
        Optional<DependencyTimeout> dependencyTimeoutValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<MountTargetNotFound> mountTargetNotFoundValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestValue = badRequestValue;
        _dependencyTimeoutValue = dependencyTimeoutValue;
        _internalServerErrorValue = internalServerErrorValue;
        _mountTargetNotFoundValue = mountTargetNotFoundValue;
    }

    private static DeleteMountTargetError AsBadRequest(BadRequest value) =>
        new(Optional<BadRequest>.Some(value), default, default, default, default);

    private static DeleteMountTargetError AsDependencyTimeout(DependencyTimeout value) =>
        new(default, Optional<DependencyTimeout>.Some(value), default, default, default);

    private static DeleteMountTargetError AsInternalServerError(InternalServerError value) =>
        new(default, default, Optional<InternalServerError>.Some(value), default, default);

    private static DeleteMountTargetError AsMountTargetNotFound(MountTargetNotFound value) =>
        new(default, default, default, Optional<MountTargetNotFound>.Some(value), default);

    private static DeleteMountTargetError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetDependencyTimeout([NotNullWhen(true)] out DependencyTimeout? value) =>
        _dependencyTimeoutValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public bool TryGetMountTargetNotFound([NotNullWhen(true)] out MountTargetNotFound? value) =>
        _mountTargetNotFoundValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequest, TResult> onBadRequest,
        Func<DependencyTimeout, TResult> onDependencyTimeout,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<MountTargetNotFound, TResult> onMountTargetNotFound,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetDependencyTimeout(out var dependencyTimeoutValue) => onDependencyTimeout(
                dependencyTimeoutValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetMountTargetNotFound(out var mountTargetNotFoundValue) => onMountTargetNotFound(
                mountTargetNotFoundValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteMountTargetError)} holds no value.")
        };

    public void Match(Action<BadRequest> onBadRequest,
        Action<DependencyTimeout> onDependencyTimeout,
        Action<InternalServerError> onInternalServerError,
        Action<MountTargetNotFound> onMountTargetNotFound,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetDependencyTimeout(out var dependencyTimeoutValue)) onDependencyTimeout(dependencyTimeoutValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetMountTargetNotFound(out var mountTargetNotFoundValue)) onMountTargetNotFound(
            mountTargetNotFoundValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteMountTargetError)} holds no value.");
    }

    private static Task<DeleteMountTargetError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            404 => response.Json<MountTargetNotFound>().As(AsMountTargetNotFound),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            504 => response.Json<DependencyTimeout>().As(AsDependencyTimeout),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteMountTargetError> Response { get; } = new(Create);
}
