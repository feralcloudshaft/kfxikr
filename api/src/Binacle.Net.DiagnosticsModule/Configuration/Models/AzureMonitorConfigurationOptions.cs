// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.DiagnosticsModule.Configuration.Models;

internal class AzureMonitorConfigurationOptions
{
	public bool Enabled { get; set; }
	public string? ConnectionString { get; set; }
	public bool EnableLiveMetrics { get; set; }
	public float SamplingRatio { get; set; }
}
