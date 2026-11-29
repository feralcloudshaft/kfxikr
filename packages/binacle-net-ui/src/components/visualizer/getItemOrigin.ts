// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import Dimensions from "../../shared/dimensions";

export function getItemOrigin(packedItem: Dimensions) {
	return {
		x: packedItem.length / 2,
		y: packedItem.height / 2,
		z: packedItem.width / 2
	};
}
