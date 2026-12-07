using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEfs.Core.ErrorResponse;
using AmazonEfs.Core.Models;
using AmazonEfs.Models;

namespace AmazonEfs.Errors;

public sealed class DescribeAccountPreferencesError : ApiError
{
    private readonly Optional<InternalServerError> _internalServerErrorValue;

    private DescribeAccountPreferencesError(Optional<InternalServerError> internalServerErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServerErrorValue = internalServerErrorValue;
    }

    private static DescribeAccountPreferencesError AsInternalServerError(InternalServerError value) =>
        new(Optional<InternalServerError>.Some(value), default);

    private static DescribeAccountPreferencesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value) =>
        _internalServerErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServerError, TResult> onInternalServerError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServerError(out var internalServerErrorValue) => onInternalServerError(
                internalServerErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeAccountPreferencesError)} holds no value.")
        };

    public void Match(Action<InternalServerError> onInternalServerError, Action<RawError> otherwise)
    {
        if (TryGetInternalServerError(out var internalServerErrorValue)) onInternalServerError(
            internalServerErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeAccountPreferencesError)} holds no value.");
    }

    private static Task<DescribeAccountPreferencesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<InternalServerError>().As(AsInternalServerError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeAccountPreferencesError> Response { get; } = new(Create);
}
