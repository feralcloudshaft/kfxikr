// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
export function stopLoading(container: HTMLElement) {
	const loader = container.querySelector("#loader");
	if (loader) {
		loader.remove();
	}
}
