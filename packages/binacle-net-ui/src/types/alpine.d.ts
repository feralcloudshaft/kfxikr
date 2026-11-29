// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
import { Logger } from '../components/logger/logger';
import type { Alpine as AlpineType } from 'alpinejs';

declare module 'alpinejs' {
	interface Magics<T> {
		$logger: Logger;
	}

	interface XAttributes {
		_x_fieldPrefix?: string;
	}

}

export { AlpineType };
