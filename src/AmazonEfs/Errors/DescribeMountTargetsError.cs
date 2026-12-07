using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class DescribeMountTargetsError : ApiError
{
    private readonly Optional<AccessPointNotFound> _accessPointNotFoundValue;

    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private DescribeMountTargetsError(Optional<AccessPointNotFound> accessPointNotFoundValue,
        Optional<BadRequest> badRequestValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessPointNotFoundValue = accessPointNotFoundValue;
        _badRequestValue = badRequestValue;
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static DescribeMountTargetsError AsAccessPointNotFound(AccessPointNotFound value) =>
        new(Optional<AccessPointNotFound>.Some(value), default, default, default);

    private static DescribeMountTargetsError AsBadRequest(BadRequest value) =>
        new(default, Optional<BadRequest>.Some(value), default, default);

    private static DescribeMountTargetsError AsInternalServerError(InternalServerError value) =>
        new(default, default, Optional<InternalServerError>.Some(value), default);

    private static DescribeMountTargetsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessPointNotFound([NotNullWhen(true)] out AccessPointNotFound? value) =>
        _accessPointNotFoundValue.TryGetValue(out value);

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessPointNotFound, TResult> onAccessPointNotFound,
        Func<BadRequest, TResult> onBadRequest,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessPointNotFound(out var accessPointNotFoundValue) => onAccessPointNotFound(
                accessPointNotFoundValue),
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeMountTargetsError)} holds no value.")
        };

    public void Match(Action<AccessPointNotFound> onAccessPointNotFound,
        Action<BadRequest> onBadRequest,
        Action<InternalServerError> onInternalServerError,
        Action<RawError> otherwise)
    {
        if (TryGetAccessPointNotFound(out var accessPointNotFoundValue)) onAccessPointNotFound(
            accessPointNotFoundValue);
        else if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeMountTargetsError)} holds no value.");
    }

    private static Task<DescribeMountTargetsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            404 => response.Json<AccessPointNotFound>().As(AsAccessPointNotFound),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeMountTargetsError> Response { get; } = new(Create);
}
