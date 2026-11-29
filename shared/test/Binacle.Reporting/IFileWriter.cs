// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Reporting;

// Writes one file. Markdown is the only writer today; the interface leaves room for others.
public interface IFileWriter
{
	Task WriteAsync(ResultFile file, ReportSection[] sections);
}
