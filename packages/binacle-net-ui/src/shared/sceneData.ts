// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
import Coordinates from "./coordinates";
import Dimensions from "./dimensions";

export default interface SceneData {
	bin: Dimensions | null,
	items: (Dimensions & Coordinates)[]
}

