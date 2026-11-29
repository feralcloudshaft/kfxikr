// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
// SHAPE 1 consumer.  ports C#: DecodeInvalidTests
// The test file is pure assertions. The parsing lives in providers/decodeInvalid.ts.

import ViPaqSerializer from "../src/ViPaqSerializer";
import {decodeInvalidCases} from "./providers/DecodeInvalid";

describe("decode rejects invalid blobs", () => {
	test.each(decodeInvalidCases)("$name", async ({blob}) => {
		await expect(ViPaqSerializer.deserialize(new Uint8Array(blob))).rejects.toThrow();
	});
});
