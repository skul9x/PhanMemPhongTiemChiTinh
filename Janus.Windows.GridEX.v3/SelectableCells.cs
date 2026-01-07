using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200014D RID: 333
	[Flags]
	public enum SelectableCells
	{
		// Token: 0x04000A96 RID: 2710
		None = 0,
		// Token: 0x04000A97 RID: 2711
		RowCells = 1,
		// Token: 0x04000A98 RID: 2712
		NewRowCells = 2,
		// Token: 0x04000A99 RID: 2713
		FilterRowCells = 4,
		// Token: 0x04000A9A RID: 2714
		TotalRowCells = 8,
		// Token: 0x04000A9B RID: 2715
		GroupTotalRowCells = 16,
		// Token: 0x04000A9C RID: 2716
		All = 31
	}
}
