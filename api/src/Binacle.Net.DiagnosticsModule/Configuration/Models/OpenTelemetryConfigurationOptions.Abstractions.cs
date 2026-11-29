// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.DiagnosticsModule.Configuration.Models;

internal interface IOpenTelemetryAttributes
{
	Dictionary<string, object>? AdditionalAttributes { get; set; }
}
