// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Reporting;

// Reads the bag and returns the sections of one file. Reporters that share a File land in it one after the other.
public interface IReporter
{
	ResultFile File { get; }
	ReportSection[] Report();
}
