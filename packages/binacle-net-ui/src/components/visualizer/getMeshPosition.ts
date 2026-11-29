// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import Coordinates from "../../shared/coordinates";

export function getMeshPosition(binOrigin: Coordinates, itemOrigin: Coordinates, packedItem: Coordinates) {
	return {
		x: binOrigin.x + itemOrigin.x + packedItem.x,
		y: binOrigin.y + itemOrigin.y + packedItem.z,
		z: binOrigin.z + itemOrigin.z + packedItem.y,
	};
}
