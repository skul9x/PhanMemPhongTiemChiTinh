using System;

namespace Microsoft.Office.Core
{
	// Token: 0x0200002F RID: 47
	public enum MsoBarProtection
	{
		// Token: 0x04000266 RID: 614
		msoBarNoProtection,
		// Token: 0x04000267 RID: 615
		msoBarNoCustomize,
		// Token: 0x04000268 RID: 616
		msoBarNoResize,
		// Token: 0x04000269 RID: 617
		msoBarNoMove = 4,
		// Token: 0x0400026A RID: 618
		msoBarNoChangeVisible = 8,
		// Token: 0x0400026B RID: 619
		msoBarNoChangeDock = 16,
		// Token: 0x0400026C RID: 620
		msoBarNoVerticalDock = 32,
		// Token: 0x0400026D RID: 621
		msoBarNoHorizontalDock = 64
	}
}
