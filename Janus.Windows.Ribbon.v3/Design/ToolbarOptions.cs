using System;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x0200007C RID: 124
	[Flags]
	internal enum ToolbarOptions
	{
		// Token: 0x04000617 RID: 1559
		None = 0,
		// Token: 0x04000618 RID: 1560
		Add = 1,
		// Token: 0x04000619 RID: 1561
		Remove = 2,
		// Token: 0x0400061A RID: 1562
		Clear = 4,
		// Token: 0x0400061B RID: 1563
		MoveUp = 8,
		// Token: 0x0400061C RID: 1564
		MoveDown = 16,
		// Token: 0x0400061D RID: 1565
		All = 31
	}
}
