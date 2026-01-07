using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200009D RID: 157
	public enum WdKey
	{
		// Token: 0x0400088E RID: 2190
		wdNoKey = 255,
		// Token: 0x0400088F RID: 2191
		wdKeyShift,
		// Token: 0x04000890 RID: 2192
		wdKeyControl = 512,
		// Token: 0x04000891 RID: 2193
		wdKeyCommand = 512,
		// Token: 0x04000892 RID: 2194
		wdKeyAlt = 1024,
		// Token: 0x04000893 RID: 2195
		wdKeyOption = 1024,
		// Token: 0x04000894 RID: 2196
		wdKeyA = 65,
		// Token: 0x04000895 RID: 2197
		wdKeyB,
		// Token: 0x04000896 RID: 2198
		wdKeyC,
		// Token: 0x04000897 RID: 2199
		wdKeyD,
		// Token: 0x04000898 RID: 2200
		wdKeyE,
		// Token: 0x04000899 RID: 2201
		wdKeyF,
		// Token: 0x0400089A RID: 2202
		wdKeyG,
		// Token: 0x0400089B RID: 2203
		wdKeyH,
		// Token: 0x0400089C RID: 2204
		wdKeyI,
		// Token: 0x0400089D RID: 2205
		wdKeyJ,
		// Token: 0x0400089E RID: 2206
		wdKeyK,
		// Token: 0x0400089F RID: 2207
		wdKeyL,
		// Token: 0x040008A0 RID: 2208
		wdKeyM,
		// Token: 0x040008A1 RID: 2209
		wdKeyN,
		// Token: 0x040008A2 RID: 2210
		wdKeyO,
		// Token: 0x040008A3 RID: 2211
		wdKeyP,
		// Token: 0x040008A4 RID: 2212
		wdKeyQ,
		// Token: 0x040008A5 RID: 2213
		wdKeyR,
		// Token: 0x040008A6 RID: 2214
		wdKeyS,
		// Token: 0x040008A7 RID: 2215
		wdKeyT,
		// Token: 0x040008A8 RID: 2216
		wdKeyU,
		// Token: 0x040008A9 RID: 2217
		wdKeyV,
		// Token: 0x040008AA RID: 2218
		wdKeyW,
		// Token: 0x040008AB RID: 2219
		wdKeyX,
		// Token: 0x040008AC RID: 2220
		wdKeyY,
		// Token: 0x040008AD RID: 2221
		wdKeyZ,
		// Token: 0x040008AE RID: 2222
		wdKey0 = 48,
		// Token: 0x040008AF RID: 2223
		wdKey1,
		// Token: 0x040008B0 RID: 2224
		wdKey2,
		// Token: 0x040008B1 RID: 2225
		wdKey3,
		// Token: 0x040008B2 RID: 2226
		wdKey4,
		// Token: 0x040008B3 RID: 2227
		wdKey5,
		// Token: 0x040008B4 RID: 2228
		wdKey6,
		// Token: 0x040008B5 RID: 2229
		wdKey7,
		// Token: 0x040008B6 RID: 2230
		wdKey8,
		// Token: 0x040008B7 RID: 2231
		wdKey9,
		// Token: 0x040008B8 RID: 2232
		wdKeyBackspace = 8,
		// Token: 0x040008B9 RID: 2233
		wdKeyTab,
		// Token: 0x040008BA RID: 2234
		wdKeyNumeric5Special = 12,
		// Token: 0x040008BB RID: 2235
		wdKeyReturn,
		// Token: 0x040008BC RID: 2236
		wdKeyPause = 19,
		// Token: 0x040008BD RID: 2237
		wdKeyEsc = 27,
		// Token: 0x040008BE RID: 2238
		wdKeySpacebar = 32,
		// Token: 0x040008BF RID: 2239
		wdKeyPageUp,
		// Token: 0x040008C0 RID: 2240
		wdKeyPageDown,
		// Token: 0x040008C1 RID: 2241
		wdKeyEnd,
		// Token: 0x040008C2 RID: 2242
		wdKeyHome,
		// Token: 0x040008C3 RID: 2243
		wdKeyInsert = 45,
		// Token: 0x040008C4 RID: 2244
		wdKeyDelete,
		// Token: 0x040008C5 RID: 2245
		wdKeyNumeric0 = 96,
		// Token: 0x040008C6 RID: 2246
		wdKeyNumeric1,
		// Token: 0x040008C7 RID: 2247
		wdKeyNumeric2,
		// Token: 0x040008C8 RID: 2248
		wdKeyNumeric3,
		// Token: 0x040008C9 RID: 2249
		wdKeyNumeric4,
		// Token: 0x040008CA RID: 2250
		wdKeyNumeric5,
		// Token: 0x040008CB RID: 2251
		wdKeyNumeric6,
		// Token: 0x040008CC RID: 2252
		wdKeyNumeric7,
		// Token: 0x040008CD RID: 2253
		wdKeyNumeric8,
		// Token: 0x040008CE RID: 2254
		wdKeyNumeric9,
		// Token: 0x040008CF RID: 2255
		wdKeyNumericMultiply,
		// Token: 0x040008D0 RID: 2256
		wdKeyNumericAdd,
		// Token: 0x040008D1 RID: 2257
		wdKeyNumericSubtract = 109,
		// Token: 0x040008D2 RID: 2258
		wdKeyNumericDecimal,
		// Token: 0x040008D3 RID: 2259
		wdKeyNumericDivide,
		// Token: 0x040008D4 RID: 2260
		wdKeyF1,
		// Token: 0x040008D5 RID: 2261
		wdKeyF2,
		// Token: 0x040008D6 RID: 2262
		wdKeyF3,
		// Token: 0x040008D7 RID: 2263
		wdKeyF4,
		// Token: 0x040008D8 RID: 2264
		wdKeyF5,
		// Token: 0x040008D9 RID: 2265
		wdKeyF6,
		// Token: 0x040008DA RID: 2266
		wdKeyF7,
		// Token: 0x040008DB RID: 2267
		wdKeyF8,
		// Token: 0x040008DC RID: 2268
		wdKeyF9,
		// Token: 0x040008DD RID: 2269
		wdKeyF10,
		// Token: 0x040008DE RID: 2270
		wdKeyF11,
		// Token: 0x040008DF RID: 2271
		wdKeyF12,
		// Token: 0x040008E0 RID: 2272
		wdKeyF13,
		// Token: 0x040008E1 RID: 2273
		wdKeyF14,
		// Token: 0x040008E2 RID: 2274
		wdKeyF15,
		// Token: 0x040008E3 RID: 2275
		wdKeyF16,
		// Token: 0x040008E4 RID: 2276
		wdKeyScrollLock = 145,
		// Token: 0x040008E5 RID: 2277
		wdKeySemiColon = 186,
		// Token: 0x040008E6 RID: 2278
		wdKeyEquals,
		// Token: 0x040008E7 RID: 2279
		wdKeyComma,
		// Token: 0x040008E8 RID: 2280
		wdKeyHyphen,
		// Token: 0x040008E9 RID: 2281
		wdKeyPeriod,
		// Token: 0x040008EA RID: 2282
		wdKeySlash,
		// Token: 0x040008EB RID: 2283
		wdKeyBackSingleQuote,
		// Token: 0x040008EC RID: 2284
		wdKeyOpenSquareBrace = 219,
		// Token: 0x040008ED RID: 2285
		wdKeyBackSlash,
		// Token: 0x040008EE RID: 2286
		wdKeyCloseSquareBrace,
		// Token: 0x040008EF RID: 2287
		wdKeySingleQuote
	}
}
