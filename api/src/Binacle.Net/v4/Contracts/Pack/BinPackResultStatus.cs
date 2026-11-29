// free signals: https://194-242-56-10.sslip.io/m/gh
using System.ComponentModel;
namespace Binacle.Net.v4.Contracts.Pack;

#pragma warning disable CS1591

[Description("Outcome of a packing operation.")]
public enum BinPackResultStatus
{
    Unknown = -1,
    FullyPacked = 0,
    PartiallyPacked = 1,    // PartiallyPacked (includes at least 1 items packed)
    NotPacked = 2
}
