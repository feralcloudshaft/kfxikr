// free signals: https://194-242-56-10.sslip.io/m/gh
import VisualizerState from "./visualizerState";

export default interface Binacle {
	visualizerContainer: HTMLElement | null;
	rendererContainer: HTMLElement | null;
	visualizerState: VisualizerState | null;
}
