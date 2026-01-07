using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x02000244 RID: 580
	[Serializable]
	public enum MicroQRBarcodeSymbolModel
	{
		// Token: 0x040007BD RID: 1981
		[Description("M4 Q")]
		MicroQRM4Q = 8,
		// Token: 0x040007BE RID: 1982
		[Description("M4 M")]
		MicroQRM4M = 7,
		// Token: 0x040007BF RID: 1983
		[Description("M4 L")]
		MicroQRM4L = 6,
		// Token: 0x040007C0 RID: 1984
		[Description("M3 M")]
		MicroQRM3M = 5,
		// Token: 0x040007C1 RID: 1985
		[Description("M3 L")]
		MicroQRM3L = 4,
		// Token: 0x040007C2 RID: 1986
		[Description("M2 M")]
		MicroQRM2M = 3,
		// Token: 0x040007C3 RID: 1987
		[Description("M2 L")]
		MicroQRM2L = 2,
		// Token: 0x040007C4 RID: 1988
		[Description("M1")]
		MicroQRM1 = 1,
		// Token: 0x040007C5 RID: 1989
		[Description("AutoSize")]
		AutoSize = 0
	}
}
