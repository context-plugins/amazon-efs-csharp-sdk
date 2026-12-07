using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Specify the type of IP address of the mount target you are creating. Options are IPv4, dual stack, or IPv6. If you don’t specify an IpAddressType, then IPv4 is used. IPV4_ONLY – Create mount target with IPv4 only subnet or dual-stack subnet. DUAL_STACK – Create mount target with dual-stack subnet. IPV6_ONLY – Create mount target with IPv6 only subnet. Creating IPv6 mount target only ENI in dual-stack subnet is not supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressType>))]
public sealed class IpAddressType : OpenStringEnum<IpAddressType>
{
    private IpAddressType(string value) : base(value)
    {
    }

    public static readonly IpAddressType Ipv4Only = new("IPV4_ONLY");

    public static readonly IpAddressType Ipv6Only = new("IPV6_ONLY");

    public static readonly IpAddressType DualStack = new("DUAL_STACK");

    public TResult Match<TResult>(Func<TResult> onIpv4Only,
        Func<TResult> onIpv6Only,
        Func<TResult> onDualStack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4Only => onIpv4Only(),
            _ when this == Ipv6Only => onIpv6Only(),
            _ when this == DualStack => onDualStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4Only, Action onIpv6Only, Action onDualStack, Action<string> otherwise)
    {
        if (this == Ipv4Only) onIpv4Only();
        else if (this == Ipv6Only) onIpv6Only();
        else if (this == DualStack) onDualStack();
        else otherwise(Value);
    }
}
