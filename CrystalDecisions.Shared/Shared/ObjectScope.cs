using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200011C RID: 284
	[CLSCompliant(true)]
	public enum ObjectScope
	{
		// Token: 0x04000D6C RID: 3436
		AllSections,
		// Token: 0x04000D6D RID: 3437
		ReportHeaderSections,
		// Token: 0x04000D6E RID: 3438
		PageHeaderSections,
		// Token: 0x04000D6F RID: 3439
		GroupHeaderSections,
		// Token: 0x04000D70 RID: 3440
		DetailSections,
		// Token: 0x04000D71 RID: 3441
		GroupFooterSections,
		// Token: 0x04000D72 RID: 3442
		PageFooterSections = 7,
		// Token: 0x04000D73 RID: 3443
		ReportFooterSections,
		// Token: 0x04000D74 RID: 3444
		AllSummaryObjects = 10,
		// Token: 0x04000D75 RID: 3445
		AllReportObjects = 20,
		// Token: 0x04000D76 RID: 3446
		AllReportObjectsInReportHeaderSections,
		// Token: 0x04000D77 RID: 3447
		AllReportObjectsInPageHeaderSections,
		// Token: 0x04000D78 RID: 3448
		AllReportObjectsInGroupHeaderSections,
		// Token: 0x04000D79 RID: 3449
		AllReportObjectsInDetailSections,
		// Token: 0x04000D7A RID: 3450
		AllReportObjectsInGroupFooterSections,
		// Token: 0x04000D7B RID: 3451
		AllReportObjectsInPageFooterSections = 27,
		// Token: 0x04000D7C RID: 3452
		AllReportObjectsInReportFooterSections
	}
}
