using System;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000E1 RID: 225
	[Flags]
	internal enum ToolbarOptions
	{
		// Token: 0x04000738 RID: 1848
		None = 0,
		// Token: 0x04000739 RID: 1849
		Add = 1,
		// Token: 0x0400073A RID: 1850
		Remove = 2,
		// Token: 0x0400073B RID: 1851
		Clear = 4,
		// Token: 0x0400073C RID: 1852
		MoveUp = 8,
		// Token: 0x0400073D RID: 1853
		MoveDown = 16,
		// Token: 0x0400073E RID: 1854
		RetrieveStructure = 32,
		// Token: 0x0400073F RID: 1855
		All = 63
	}
}
