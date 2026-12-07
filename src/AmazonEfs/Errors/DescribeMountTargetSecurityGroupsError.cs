using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class DescribeMountTargetSecurityGroupsError : ApiError
{
    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<IncorrectMountTargetState> _incorrectMountTargetStateValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private readonly Optional<MountTargetNotFound> _mountTargetNotFoundValue;

    private DescribeMountTargetSecurityGroupsError(Optional<BadRequest> badRequestValue,
        Optional<IncorrectMountTargetState> incorrectMountTargetStateValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<MountTargetNotFound> mountTargetNotFoundValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestValue = badRequestValue;
        _incorrectMountTargetStateValue = incorrectMountTargetStateValue;
        _internalServerErrorValue = internalServerErrorValue;
        _mountTargetNotFoundValue = mountTargetNotFoundValue;
    }

    private static DescribeMountTargetSecurityGroupsError AsBadRequest(BadRequest value) =>
        new(Optional<BadRequest>.Some(value), default, default, default, default);

    private static DescribeMountTargetSecurityGroupsError AsIncorrectMountTargetState(IncorrectMountTargetState value) =>
        new(default, Optional<IncorrectMountTargetState>.Some(value), default, default, default);

    private static DescribeMountTargetSecurityGroupsError AsInternalServerError(InternalServerError value) =>
        new(default, default, Optional<InternalServerError>.Some(value), default, default);

    private static DescribeMountTargetSecurityGroupsError AsMountTargetNotFound(MountTargetNotFound value) =>
        new(default, default, default, Optional<MountTargetNotFound>.Some(value), default);

    private static DescribeMountTargetSecurityGroupsError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetIncorrectMountTargetState([NotNullWhen(true)] out IncorrectMountTargetState? value) =>
        _incorrectMountTargetStateValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public bool TryGetMountTargetNotFound([NotNullWhen(true)] out MountTargetNotFound? value) =>
        _mountTargetNotFoundValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequest, TResult> onBadRequest,
        Func<IncorrectMountTargetState, TResult> onIncorrectMountTargetState,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<MountTargetNotFound, TResult> onMountTargetNotFound,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetIncorrectMountTargetState(
                out var incorrectMountTargetStateValue) => onIncorrectMountTargetState(incorrectMountTargetStateValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetMountTargetNotFound(out var mountTargetNotFoundValue) => onMountTargetNotFound(
                mountTargetNotFoundValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DescribeMountTargetSecurityGroupsError)} holds no value.")
        };

    public void Match(Action<BadRequest> onBadRequest,
        Action<IncorrectMountTargetState> onIncorrectMountTargetState,
        Action<InternalServerError> onInternalServerError,
        Action<MountTargetNotFound> onMountTargetNotFound,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetIncorrectMountTargetState(out var incorrectMountTargetStateValue)) onIncorrectMountTargetState(
            incorrectMountTargetStateValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetMountTargetNotFound(out var mountTargetNotFoundValue)) onMountTargetNotFound(
            mountTargetNotFoundValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeMountTargetSecurityGroupsError)} holds no value.");
    }

    private static Task<DescribeMountTargetSecurityGroupsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            404 => response.Json<MountTargetNotFound>().As(AsMountTargetNotFound),
            409 => response.Json<IncorrectMountTargetState>().As(AsIncorrectMountTargetState),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeMountTargetSecurityGroupsError> Response { get; } = new(Create);
}
