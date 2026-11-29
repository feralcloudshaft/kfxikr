// free signals: https://194-242-56-10.sslip.io/m/gh
import Box from "./box";

export default class Item extends Box {
	public quantity: number;
	constructor(length: number, width: number, height: number, quantity: number) {
		super(length, width, height);
		this.quantity = quantity;
	}

	get id() {
		return `${super.id}-${this.quantity}`;
	}

	getDimensions() {
		const dimensions = super.getDimensions();
		dimensions.push({name: 'Quantity', value: Number(this.quantity)});
		return dimensions;
	}

}

