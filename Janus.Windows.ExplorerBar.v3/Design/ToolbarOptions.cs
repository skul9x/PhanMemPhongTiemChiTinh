using System;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x02000060 RID: 96
	[Flags]
	internal enum ToolbarOptions
	{
		// Token: 0x040002E7 RID: 743
		None = 0,
		// Token: 0x040002E8 RID: 744
		Add = 1,
		// Token: 0x040002E9 RID: 745
		Remove = 2,
		// Token: 0x040002EA RID: 746
		Clear = 4,
		// Token: 0x040002EB RID: 747
		MoveUp = 8,
		// Token: 0x040002EC RID: 748
		MoveDown = 16,
		// Token: 0x040002ED RID: 749
		All = 63
	}
}
