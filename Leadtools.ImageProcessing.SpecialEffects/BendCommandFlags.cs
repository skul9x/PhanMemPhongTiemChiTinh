using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200020C RID: 524
	[Flags]
	public enum BendCommandFlags
	{
		// Token: 0x040004FD RID: 1277
		Normal = 0,
		// Token: 0x040004FE RID: 1278
		WithoutRotate = 16,
		// Token: 0x040004FF RID: 1279
		NoChange = 2,
		// Token: 0x04000500 RID: 1280
		Repeat = 1,
		// Token: 0x04000501 RID: 1281
		Vertical = 512,
		// Token: 0x04000502 RID: 1282
		Horizontal = 256,
		// Token: 0x04000503 RID: 1283
		Rotate = 0,
		// Token: 0x04000504 RID: 1284
		Color = 0
	}
}
