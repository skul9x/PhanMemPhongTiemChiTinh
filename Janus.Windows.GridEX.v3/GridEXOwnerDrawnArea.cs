using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000124 RID: 292
	[Flags]
	public enum GridEXOwnerDrawnArea
	{
		// Token: 0x040009C1 RID: 2497
		None = 0,
		// Token: 0x040009C2 RID: 2498
		GroupByBoxBackground = 1,
		// Token: 0x040009C3 RID: 2499
		GroupByBoxInfoText = 2,
		// Token: 0x040009C4 RID: 2500
		GroupByBoxTableInfo = 4,
		// Token: 0x040009C5 RID: 2501
		RowHeaders = 8,
		// Token: 0x040009C6 RID: 2502
		TableHeaders = 16,
		// Token: 0x040009C7 RID: 2503
		NewAndTotalRowSeparators = 32,
		// Token: 0x040009C8 RID: 2504
		PreviewRows = 64,
		// Token: 0x040009C9 RID: 2505
		Background = 128,
		// Token: 0x040009CA RID: 2506
		GroupRow = 256,
		// Token: 0x040009CB RID: 2507
		CardCaption = 512
	}
}
