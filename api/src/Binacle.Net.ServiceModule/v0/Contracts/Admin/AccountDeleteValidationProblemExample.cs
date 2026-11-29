// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using Binacle.Net.ServiceModule.v0.Contracts.Common;
using Binacle.Net.ServiceModule.v0.Resources;

namespace Binacle.Net.ServiceModule.v0.Contracts.Admin;

internal class AccountDeleteValidationProblemExample : ValidationProblemResponseExample
{
	public override Dictionary<string, string[]> GetErrors()
	{
		return new Dictionary<string, string[]>()
		{
			{ "Id", [ErrorMessage.IdMustBeGuid] }
		};
	}
}
