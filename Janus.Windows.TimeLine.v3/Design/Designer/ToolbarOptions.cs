using System;

namespace Janus.Windows.TimeLine.Design.Designer
{
	// Token: 0x0200004F RID: 79
	[Flags]
	internal enum ToolbarOptions
	{
		// Token: 0x04000367 RID: 871
		None = 0,
		// Token: 0x04000368 RID: 872
		Add = 1,
		// Token: 0x04000369 RID: 873
		Remove = 2,
		// Token: 0x0400036A RID: 874
		Clear = 4,
		// Token: 0x0400036B RID: 875
		MoveUp = 8,
		// Token: 0x0400036C RID: 876
		MoveDown = 16,
		// Token: 0x0400036D RID: 877
		RetrieveStructure = 32,
		// Token: 0x0400036E RID: 878
		All = 63
	}
}
