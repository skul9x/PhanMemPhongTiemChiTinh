using System;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000039 RID: 57
	[Flags]
	public enum OwnerDrawnArea
	{
		// Token: 0x0400025C RID: 604
		None = 0,
		// Token: 0x0400025D RID: 605
		Background = 1,
		// Token: 0x0400025E RID: 606
		GroupHeader = 2,
		// Token: 0x0400025F RID: 607
		GroupBackground = 4,
		// Token: 0x04000260 RID: 608
		Items = 8,
		// Token: 0x04000261 RID: 609
		All = 255
	}
}
