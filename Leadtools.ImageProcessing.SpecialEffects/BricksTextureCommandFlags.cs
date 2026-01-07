using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200020E RID: 526
	[Flags]
	public enum BricksTextureCommandFlags
	{
		// Token: 0x04000514 RID: 1300
		ColoredMortar = 16,
		// Token: 0x04000515 RID: 1301
		TransparentMortar = 0,
		// Token: 0x04000516 RID: 1302
		SmoothedInEdges = 2,
		// Token: 0x04000517 RID: 1303
		SmoothedOutEdges = 1,
		// Token: 0x04000518 RID: 1304
		SolidEdges = 0,
		// Token: 0x04000519 RID: 1305
		None = 0
	}
}
