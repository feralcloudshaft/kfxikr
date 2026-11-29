// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.CompactNotation;

// Which block a compact string is, as decided by CompactNotationParser.Detect.
public enum CompactNotationKind
{
	Dimensions,
	Coordinates,
	Quantity,
}
