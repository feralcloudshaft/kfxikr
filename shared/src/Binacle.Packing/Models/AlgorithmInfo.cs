// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Packing;

public readonly struct AlgorithmInfo
{
	public readonly Algorithm Algorithm;
	public readonly int Version;

	public AlgorithmInfo(Algorithm algorithm, int version)
	{
		this.Algorithm = algorithm;
		this.Version = version;
	}
}
