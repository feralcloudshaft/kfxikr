// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import Dimensions from "../../shared/dimensions";

export function getBinOrigin(bin: Dimensions) {
	return {
		x: -1 * bin.length / 2,
		y: -1 * bin.height / 2,
		z: -1 * bin.width / 2
	};
}

