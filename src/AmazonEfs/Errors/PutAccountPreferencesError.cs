using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class PutAccountPreferencesError : ApiError
{
    private readonly Optional<BadRequest> _badRequestValue;

    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private PutAccountPreferencesError(Optional<BadRequest> badRequestValue,
        Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestValue = badRequestValue;
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static PutAccountPreferencesError AsBadRequest(BadRequest value) =>
        new(Optional<BadRequest>.Some(value), default, default);

    private static PutAccountPreferencesError AsInternalServerError(InternalServerError value) =>
        new(default, Optional<InternalServerError>.Some(value), default);

    private static PutAccountPreferencesError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequest([NotNullWhen(true)] out BadRequest? value) => _badRequestValue.TryGetValue(out value);

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequest, TResult> onBadRequest,
        Func<InternalServerError, TResult> onInternalServerError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequest(out var badRequestValue) => onBadRequest(badRequestValue),
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(PutAccountPreferencesError)} holds no value.")
        };

    public void Match(Action<BadRequest> onBadRequest,
        Action<InternalServerError> onInternalServerError,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequest(out var badRequestValue)) onBadRequest(badRequestValue);
        else if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(PutAccountPreferencesError)} holds no value.");
    }

    private static Task<PutAccountPreferencesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequest>().As(AsBadRequest),
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<PutAccountPreferencesError> Response { get; } = new(Create);
}
