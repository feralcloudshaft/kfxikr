// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Lib.Abstractions;

public interface IAlgorithmProcessorFactory
{
    IAlgorithmProcessor Create(int itemCount);
}
