using System;

namespace VNS.Libs
{
	// Token: 0x02000050 RID: 80
	public enum action
	{
		// Token: 0x0400027C RID: 636
		Insert,
		// Token: 0x0400027D RID: 637
		Update,
		// Token: 0x0400027E RID: 638
		Delete,
		// Token: 0x0400027F RID: 639
		Select,
		// Token: 0x04000280 RID: 640
		FirstOrFinished,
		// Token: 0x04000281 RID: 641
		Normal,
		// Token: 0x04000282 RID: 642
		Error = -1,
		// Token: 0x04000283 RID: 643
		doNothing = 6,
		// Token: 0x04000284 RID: 644
		ConfirmData,
		// Token: 0x04000285 RID: 645
		Add
	}
}
