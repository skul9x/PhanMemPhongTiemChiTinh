using System;

namespace Office
{
	// Token: 0x0200002F RID: 47
	public enum MsoBarProtection
	{
		// Token: 0x0400025F RID: 607
		msoBarNoProtection,
		// Token: 0x04000260 RID: 608
		msoBarNoCustomize,
		// Token: 0x04000261 RID: 609
		msoBarNoResize,
		// Token: 0x04000262 RID: 610
		msoBarNoMove = 4,
		// Token: 0x04000263 RID: 611
		msoBarNoChangeVisible = 8,
		// Token: 0x04000264 RID: 612
		msoBarNoChangeDock = 16,
		// Token: 0x04000265 RID: 613
		msoBarNoVerticalDock = 32,
		// Token: 0x04000266 RID: 614
		msoBarNoHorizontalDock = 64
	}
}
