// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using System.Data;

namespace Binacle.Reporting;

// A result the writer can render: it turns into a DataTable, which ConsoleTables prints as markdown or a
// console table. Concrete shapes (a plain string table, or a domain-specific one) implement this.
public interface IResult
{
	DataTable ToDataTable();
}
