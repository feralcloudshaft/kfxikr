// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using Binacle.Net.ExtensionMethods;
using Binacle.Net.v4.Contracts.Pack;

namespace Binacle.Net.v4.ExtensionMethods;

internal static class PackingMapperExtensions
{
	public static BinPackResultStatus MapToBinPackResultStatus(this OperationResultStatus operationResultStatus)
	{
		return operationResultStatus switch
		{
			OperationResultStatus.FullyPacked => BinPackResultStatus.FullyPacked,
			OperationResultStatus.PartiallyPacked => BinPackResultStatus.PartiallyPacked,
			OperationResultStatus.Unknown => BinPackResultStatus.Unknown,
			OperationResultStatus.NotPacked => BinPackResultStatus.NotPacked,
			_ => throw new NotSupportedException(
				$"No Bin Pack Result Status Implementation exists for operation result status {operationResultStatus.ToFastString()}"),
		};
	}
}
