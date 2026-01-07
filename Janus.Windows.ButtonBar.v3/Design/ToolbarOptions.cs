using System;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000013 RID: 19
	[Flags]
	internal enum ToolbarOptions
	{
		// Token: 0x0400011E RID: 286
		None = 0,
		// Token: 0x0400011F RID: 287
		Add = 1,
		// Token: 0x04000120 RID: 288
		Remove = 2,
		// Token: 0x04000121 RID: 289
		Clear = 4,
		// Token: 0x04000122 RID: 290
		MoveUp = 8,
		// Token: 0x04000123 RID: 291
		MoveDown = 16,
		// Token: 0x04000124 RID: 292
		All = 63
	}
}
