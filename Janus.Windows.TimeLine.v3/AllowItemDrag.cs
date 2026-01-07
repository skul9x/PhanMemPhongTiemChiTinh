using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000098 RID: 152
	[Flags]
	public enum AllowItemDrag
	{
		// Token: 0x0400052B RID: 1323
		None = 0,
		// Token: 0x0400052C RID: 1324
		Move = 1,
		// Token: 0x0400052D RID: 1325
		Resize = 2,
		// Token: 0x0400052E RID: 1326
		GroupChange = 4,
		// Token: 0x0400052F RID: 1327
		EstimatedDurationChange = 8,
		// Token: 0x04000530 RID: 1328
		All = 15
	}
}
