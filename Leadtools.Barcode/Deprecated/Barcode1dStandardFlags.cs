using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001E9 RID: 489
	[Flags]
	public enum Barcode1dStandardFlags : long
	{
		// Token: 0x040004CA RID: 1226
		Barcode1dTextAtTop = 2048L,
		// Token: 0x040004CB RID: 1227
		Barcode1dTextAtBottom = 0L,
		// Token: 0x040004CC RID: 1228
		Barcode1dCode128EncodeC = 1536L,
		// Token: 0x040004CD RID: 1229
		Barcode1dCode128EncodeB = 1024L,
		// Token: 0x040004CE RID: 1230
		Barcode1dCode128EncodeA = 512L,
		// Token: 0x040004CF RID: 1231
		Barcode1dCode128EncodeAuto = 0L,
		// Token: 0x040004D0 RID: 1232
		Barcode1dNormal = 256L,
		// Token: 0x040004D1 RID: 1233
		Barcode1dFast = 0L,
		// Token: 0x040004D2 RID: 1234
		Barcode1dCode11K = 16L,
		// Token: 0x040004D3 RID: 1235
		Barcode1dCode11C = 0L,
		// Token: 0x040004D4 RID: 1236
		Barcode1dMsiModulo11Modulo10 = 3L,
		// Token: 0x040004D5 RID: 1237
		Barcode1dMsiModulo11 = 2L,
		// Token: 0x040004D6 RID: 1238
		Barcode1dMsi2Modulo10 = 1L,
		// Token: 0x040004D7 RID: 1239
		Barcode1dMsiModulo10 = 0L
	}
}
