using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200001A RID: 26
	[Flags]
	public enum OwnerDrawnArea
	{
		// Token: 0x040001EE RID: 494
		None = 0,
		// Token: 0x040001EF RID: 495
		ControlBackground = 1,
		// Token: 0x040001F0 RID: 496
		GroupRow = 2,
		// Token: 0x040001F1 RID: 497
		RowHeader = 4,
		// Token: 0x040001F2 RID: 498
		Items = 8,
		// Token: 0x040001F3 RID: 499
		TopTierInterval = 16,
		// Token: 0x040001F4 RID: 500
		MiddleTierInterval = 32,
		// Token: 0x040001F5 RID: 501
		BottomTierInterval = 64,
		// Token: 0x040001F6 RID: 502
		All = 127
	}
}
