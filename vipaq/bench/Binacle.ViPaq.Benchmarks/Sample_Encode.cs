// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.ViPaq.Benchmarks;

[MemoryDiagnoser]
public class Sample_Encode : EncodeBase
{
	[ParamsSource(typeof(TimingSet), nameof(TimingSet.Names))]
	public override string ScenarioName { get; set; } = "";
}
