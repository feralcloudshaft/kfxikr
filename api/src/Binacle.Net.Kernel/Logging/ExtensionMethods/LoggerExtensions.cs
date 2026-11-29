// free signals: https://194-242-56-10.sslip.io/m/gh
using Microsoft.Extensions.Logging;

namespace Binacle.Net;

public static class LoggerExtensions
{
	public static IDisposable? EnrichState(this ILogger logger, string name, Dictionary<string, object> state)
	{
		var namedState = new Dictionary<string, object> { { name, state } };
		return logger.BeginScope(namedState);
	}

	public static IDisposable? EnrichState(this ILogger logger, string name, IEnumerable<string> state)
	{
		var namedState = new Dictionary<string, object> { { name, state } };
		return logger.BeginScope(namedState);
	}
}
