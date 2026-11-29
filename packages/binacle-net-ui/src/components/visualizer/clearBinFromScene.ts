// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
import {Scene} from "three";

export function clearBinFromScene(scene: Scene) {
	const bin = scene.getObjectByName('bin');
	if (bin) {
		scene.remove(bin);
	}
}
