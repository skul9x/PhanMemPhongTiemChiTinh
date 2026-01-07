using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001FB RID: 507
	public enum BarcodeExceptionCode
	{
		// Token: 0x040005DD RID: 1501
		Location = -425,
		// Token: 0x040005DE RID: 1502
		TextOutW = -412,
		// Token: 0x040005DF RID: 1503
		Group = -420,
		// Token: 0x040005E0 RID: 1504
		Height = -414,
		// Token: 0x040005E1 RID: 1505
		Width,
		// Token: 0x040005E2 RID: 1506
		StringLength = -424,
		// Token: 0x040005E3 RID: 1507
		XModule = -1481,
		// Token: 0x040005E4 RID: 1508
		DllNotFound = -1382,
		// Token: 0x040005E5 RID: 1509
		MicroQrWriteLocked = -1375,
		// Token: 0x040005E6 RID: 1510
		MicroQrReadLocked,
		// Token: 0x040005E7 RID: 1511
		MaxiWriteLocked,
		// Token: 0x040005E8 RID: 1512
		MaxiReadLocked,
		// Token: 0x040005E9 RID: 1513
		AztecWriteLocked,
		// Token: 0x040005EA RID: 1514
		AztecReadLocked,
		// Token: 0x040005EB RID: 1515
		QrWriteLocked = -1381,
		// Token: 0x040005EC RID: 1516
		QrReadLocked,
		// Token: 0x040005ED RID: 1517
		DatamatrixWriteLocked = -433,
		// Token: 0x040005EE RID: 1518
		DatamatrixReadLocked,
		// Token: 0x040005EF RID: 1519
		FoundCorrupt,
		// Token: 0x040005F0 RID: 1520
		PdfWriteLocked,
		// Token: 0x040005F1 RID: 1521
		PdfReadLocked,
		// Token: 0x040005F2 RID: 1522
		Barcode2dWriteLocked,
		// Token: 0x040005F3 RID: 1523
		Barcode2dReadLocked,
		// Token: 0x040005F4 RID: 1524
		Barcode1dLocked,
		// Token: 0x040005F5 RID: 1525
		LastDuplicated = -423,
		// Token: 0x040005F6 RID: 1526
		NotFoundDuplicated,
		// Token: 0x040005F7 RID: 1527
		NoData,
		// Token: 0x040005F8 RID: 1528
		MultipleMaxCount = -419,
		// Token: 0x040005F9 RID: 1529
		Units,
		// Token: 0x040005FA RID: 1530
		NotFound,
		// Token: 0x040005FB RID: 1531
		InvalidBarcodeString,
		// Token: 0x040005FC RID: 1532
		ToSmall,
		// Token: 0x040005FD RID: 1533
		InvalidType = -411,
		// Token: 0x040005FE RID: 1534
		DigitCheck
	}
}
