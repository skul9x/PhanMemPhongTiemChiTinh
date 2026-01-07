using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001EF RID: 495
	[Flags]
	public enum BarcodeDirectionFlags
	{
		// Token: 0x040005A5 RID: 1445
		Diagonal = 128,
		// Token: 0x040005A6 RID: 1446
		Skew = 16,
		// Token: 0x040005A7 RID: 1447
		BottomToTop = 8,
		// Token: 0x040005A8 RID: 1448
		TopToBottom = 4,
		// Token: 0x040005A9 RID: 1449
		RightToLeft = 2,
		// Token: 0x040005AA RID: 1450
		LeftToRight = 1,
		// Token: 0x040005AB RID: 1451
		None = 0,
		// Token: 0x040005AC RID: 1452
		Vertical = 64,
		// Token: 0x040005AD RID: 1453
		Horizontal = 32
	}
}
