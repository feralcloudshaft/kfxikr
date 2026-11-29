// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.Kernel.Configuration.Models;

public interface IConfigurationOptions
{
	static abstract string SectionName { get; }
	static abstract string FilePath { get; }
	static abstract bool Optional { get; }
	static abstract bool ReloadOnChange { get; }
	static abstract string? GetEnvironmentFilePath(string environment);
}
