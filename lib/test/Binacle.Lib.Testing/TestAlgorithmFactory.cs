// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh

namespace Binacle.Lib.Testing;

public delegate TAlgorithm TestAlgorithmFactory<out TAlgorithm>(ScenarioBin bin, List<ScenarioItem> items);
