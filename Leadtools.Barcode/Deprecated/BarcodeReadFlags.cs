using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001ED RID: 493
	[Flags]
	public enum BarcodeReadFlags
	{
		// Token: 0x0400057B RID: 1403
		ImageTypePicture = 134217728,
		// Token: 0x0400057C RID: 1404
		PdfFastRead = 33554432,
		// Token: 0x0400057D RID: 1405
		PdfReadMacroOption79Az = 8388608,
		// Token: 0x0400057E RID: 1406
		PdfReadMacroOption6 = 4194304,
		// Token: 0x0400057F RID: 1407
		PdfReadMacroOption5 = 2097152,
		// Token: 0x04000580 RID: 1408
		PdfReadMacroOption4 = 1048576,
		// Token: 0x04000581 RID: 1409
		PdfReadMacroOption3 = 524288,
		// Token: 0x04000582 RID: 1410
		PdfReadMacroOption2 = 262144,
		// Token: 0x04000583 RID: 1411
		PdfReadMacroOption1 = 131072,
		// Token: 0x04000584 RID: 1412
		PdfReadMacroOption0 = 65536,
		// Token: 0x04000585 RID: 1413
		MicroPdfReadModeExtended = 49152,
		// Token: 0x04000586 RID: 1414
		MicroPdfReadModeBasic = 36864,
		// Token: 0x04000587 RID: 1415
		PdfReadMode3Extended = 32768,
		// Token: 0x04000588 RID: 1416
		PdfReadMode3Basic = 20480,
		// Token: 0x04000589 RID: 1417
		PdfReadMode2 = 16384,
		// Token: 0x0400058A RID: 1418
		PdfReadMode1 = 4096,
		// Token: 0x0400058B RID: 1419
		PdfReadMode0 = 0,
		// Token: 0x0400058C RID: 1420
		PdfReadReturnPartial = 16777216,
		// Token: 0x0400058D RID: 1421
		DotmatrixFastFindDisable = 4096,
		// Token: 0x0400058E RID: 1422
		DotmatrixForceInvert = 2048,
		// Token: 0x0400058F RID: 1423
		ReturnFourPoints = 8192,
		// Token: 0x04000590 RID: 1424
		ReturnCorrupt = 128,
		// Token: 0x04000591 RID: 1425
		ReturnCheck = 4096,
		// Token: 0x04000592 RID: 1426
		UseColors = 512,
		// Token: 0x04000593 RID: 1427
		BlockSearch = 2,
		// Token: 0x04000594 RID: 1428
		Markers = 1,
		// Token: 0x04000595 RID: 1429
		None = 0
	}
}
