using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000133 RID: 307
	[Flags]
	public enum ColumnOwnerDrawnMode
	{
		// Token: 0x04000A32 RID: 2610
		None = 0,
		// Token: 0x04000A33 RID: 2611
		Cells = 1,
		// Token: 0x04000A34 RID: 2612
		NewRowCells = 2,
		// Token: 0x04000A35 RID: 2613
		CardCell = 4,
		// Token: 0x04000A36 RID: 2614
		GroupTotalCell = 8,
		// Token: 0x04000A37 RID: 2615
		TotalRowCell = 16,
		// Token: 0x04000A38 RID: 2616
		CardHeader = 32,
		// Token: 0x04000A39 RID: 2617
		ColumnHeader = 64,
		// Token: 0x04000A3A RID: 2618
		FilterRowCell = 128,
		// Token: 0x04000A3B RID: 2619
		All = 255
	}
}
