using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DeletionMode>))]
public sealed class DeletionMode : OpenStringEnum<DeletionMode>
{
    private DeletionMode(string value) : base(value)
    {
    }

    public static readonly DeletionMode AllConfigurations = new("ALL_CONFIGURATIONS");

    public static readonly DeletionMode LocalConfigurationOnly = new("LOCAL_CONFIGURATION_ONLY");

    public TResult Match<TResult>(Func<TResult> onAllConfigurations,
        Func<TResult> onLocalConfigurationOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllConfigurations => onAllConfigurations(),
            _ when this == LocalConfigurationOnly => onLocalConfigurationOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllConfigurations, Action onLocalConfigurationOnly, Action<string> otherwise)
    {
        if (this == AllConfigurations) onAllConfigurations();
        else if (this == LocalConfigurationOnly) onLocalConfigurationOnly();
        else otherwise(Value);
    }
}
