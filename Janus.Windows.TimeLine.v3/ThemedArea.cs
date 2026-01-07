using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000027 RID: 39
	[Flags]
	public enum ThemedArea
	{
		// Token: 0x0400024C RID: 588
		None = 0,
		// Token: 0x0400024D RID: 589
		ScrollBars = 1,
		// Token: 0x0400024E RID: 590
		GroupRows = 2,
		// Token: 0x0400024F RID: 591
		Border = 4,
		// Token: 0x04000250 RID: 592
		LowerTierScale = 8,
		// Token: 0x04000251 RID: 593
		UpperTierScale = 16,
		// Token: 0x04000252 RID: 594
		DropDownCalendar = 32,
		// Token: 0x04000253 RID: 595
		RowHeader = 64,
		// Token: 0x04000254 RID: 596
		GridLines = 128,
		// Token: 0x04000255 RID: 597
		All = 255
	}
}
