// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.Kernel.StartupTasks;

public interface IStartupTask
{
    Task ExecuteAsync(CancellationToken cancellationToken = default);
}
