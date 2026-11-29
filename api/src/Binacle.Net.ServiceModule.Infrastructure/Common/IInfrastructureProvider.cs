// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using Binacle.Net.Kernel.Configuration.Models;
using Microsoft.Extensions.Hosting;

namespace Binacle.Net.ServiceModule.Infrastructure.Common;

internal interface IInfrastructureProvider
{
	string ConnectionStringName { get; }
	void Register(IHostApplicationBuilder builder, ConnectionString connectionString);
}
