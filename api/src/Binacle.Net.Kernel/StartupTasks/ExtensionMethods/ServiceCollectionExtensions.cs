// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Binacle.Net.Kernel.StartupTasks;
using Microsoft.Extensions.DependencyInjection;

namespace Binacle.Net;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddStartupTask<TStartupTask>(this IServiceCollection services)
		where TStartupTask : class, IStartupTask
	{
		services.AddTransient<IStartupTask, TStartupTask>();
		return services;

	}
}
