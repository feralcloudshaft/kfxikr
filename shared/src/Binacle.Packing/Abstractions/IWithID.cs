// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Packing;

public interface IWithID : IWithReadOnlyID
{
	new string ID { get; set; }
}
