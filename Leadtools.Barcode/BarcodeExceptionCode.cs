using System;

namespace Leadtools.Barcode
{
	// Token: 0x02000251 RID: 593
	[Serializable]
	public enum BarcodeExceptionCode
	{
		// Token: 0x040007EB RID: 2027
		InvalidXModule = -1481,
		// Token: 0x040007EC RID: 2028
		DllNotFound = -1382,
		// Token: 0x040007ED RID: 2029
		MicroQrWriteLocked = -1375,
		// Token: 0x040007EE RID: 2030
		MicroQrReadLocked,
		// Token: 0x040007EF RID: 2031
		MaxiWriteLocked,
		// Token: 0x040007F0 RID: 2032
		MaxiReadLocked,
		// Token: 0x040007F1 RID: 2033
		AztecWriteLocked,
		// Token: 0x040007F2 RID: 2034
		AztecReadLocked,
		// Token: 0x040007F3 RID: 2035
		QrWriteLocked = -1381,
		// Token: 0x040007F4 RID: 2036
		QrReadLocked,
		// Token: 0x040007F5 RID: 2037
		DatamatrixWriteLocked = -433,
		// Token: 0x040007F6 RID: 2038
		DatamatrixReadLocked,
		// Token: 0x040007F7 RID: 2039
		PdfWriteLocked = -430,
		// Token: 0x040007F8 RID: 2040
		PdfReadLocked,
		// Token: 0x040007F9 RID: 2041
		Barcode2dWriteLocked,
		// Token: 0x040007FA RID: 2042
		Barcode2dReadLocked,
		// Token: 0x040007FB RID: 2043
		Barcode1dLocked,
		// Token: 0x040007FC RID: 2044
		InvalidBounds,
		// Token: 0x040007FD RID: 2045
		InvalidStringLength,
		// Token: 0x040007FE RID: 2046
		InvalidGroup = -420,
		// Token: 0x040007FF RID: 2047
		InvalidMaximumCount,
		// Token: 0x04000800 RID: 2048
		InvalidUnits,
		// Token: 0x04000801 RID: 2049
		InvalidBarcodeString = -416,
		// Token: 0x04000802 RID: 2050
		ToSmall,
		// Token: 0x04000803 RID: 2051
		InvalidHeight,
		// Token: 0x04000804 RID: 2052
		InvalidWidth,
		// Token: 0x04000805 RID: 2053
		InvalidTextOut,
		// Token: 0x04000806 RID: 2054
		InvalidType
	}
}
