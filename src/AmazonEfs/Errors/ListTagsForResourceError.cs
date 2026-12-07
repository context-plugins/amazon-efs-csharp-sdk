using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class ListTagsForResourceError : ApiError
{
    private readonly Optional<AccessPointNotFound> _accessPointNotFoundValue;

    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private ListTagsForResourceError(Optional<AccessPointNotFound> accessPointNotFoundValue,
        Optional<BadRequest> badRequestValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessPointNotFoundValue = accessPointNotFoundValue;
        _badRequestValue = badRequestValue;
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static ListTagsForResourceError AsAccessPointNotFound(AccessPointNotFound value) =>
        new(Optional<AccessPointNotFound>.Some(value), default, default, default);

    private static ListTagsForResourceError AsBadRequest(BadRequest value) =>
        new(default, Optional<BadRequest>.Some(value), default, default);

    private static ListTagsForResourceError AsInternalServerError(InternalServerError value) =>
        new(default, default, Optional<InternalServerError>.Some(value), default);

    private static ListTagsForResourceError AsFallback(RawError value) =>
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
            _ => throw new InvalidOperationException($"{nameof(ListTagsForResourceError)} holds no value.")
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
        else throw new InvalidOperationException($"{nameof(ListTagsForResourceError)} holds no value.");
    }

    private static Task<ListTagsForResourceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            404 => response.Json<AccessPointNotFound>().As(AsAccessPointNotFound),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListTagsForResourceError> Response { get; } = new(Create);
}
