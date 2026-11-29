// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import { Scene } from "three";

export function removeItemFromScene(scene: Scene, index: number) {
	const item = scene.getObjectByName(`item_${index}`);
	if (item) {
		scene.remove(item);
	}
}
