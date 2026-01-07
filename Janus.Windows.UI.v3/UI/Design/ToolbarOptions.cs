using System;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000CA RID: 202
	[Flags]
	internal enum ToolbarOptions
	{
		// Token: 0x0400091B RID: 2331
		None = 0,
		// Token: 0x0400091C RID: 2332
		Add = 1,
		// Token: 0x0400091D RID: 2333
		Remove = 2,
		// Token: 0x0400091E RID: 2334
		Clear = 4,
		// Token: 0x0400091F RID: 2335
		MoveUp = 8,
		// Token: 0x04000920 RID: 2336
		MoveDown = 16,
		// Token: 0x04000921 RID: 2337
		All = 31
	}
}
