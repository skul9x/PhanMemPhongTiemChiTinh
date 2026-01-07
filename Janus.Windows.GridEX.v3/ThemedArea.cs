using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000042 RID: 66
	[Flags]
	public enum ThemedArea
	{
		// Token: 0x04000462 RID: 1122
		None = 0,
		// Token: 0x04000463 RID: 1123
		ScrollBars = 1,
		// Token: 0x04000464 RID: 1124
		EditControls = 2,
		// Token: 0x04000465 RID: 1125
		Headers = 4,
		// Token: 0x04000466 RID: 1126
		GroupByBox = 8,
		// Token: 0x04000467 RID: 1127
		TreeGliphs = 16,
		// Token: 0x04000468 RID: 1128
		GroupRows = 32,
		// Token: 0x04000469 RID: 1129
		ControlBorder = 64,
		// Token: 0x0400046A RID: 1130
		Cards = 128,
		// Token: 0x0400046B RID: 1131
		Gridlines = 256,
		// Token: 0x0400046C RID: 1132
		CheckBoxes = 512,
		// Token: 0x0400046D RID: 1133
		All = 1023
	}
}
