using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000215 RID: 533
	[Flags]
	public enum ColoredBallsCommandFlags
	{
		// Token: 0x04000549 RID: 1353
		BallsColorOpacity = 8192,
		// Token: 0x0400054A RID: 1354
		BallsColorMask = 4096,
		// Token: 0x0400054B RID: 1355
		BackGroundColor = 512,
		// Token: 0x0400054C RID: 1356
		BackGroundImage = 256,
		// Token: 0x0400054D RID: 1357
		Ball = 32,
		// Token: 0x0400054E RID: 1358
		Sticker = 16,
		// Token: 0x0400054F RID: 1359
		ShadingElliptical = 5,
		// Token: 0x04000550 RID: 1360
		ShadingCircular = 4,
		// Token: 0x04000551 RID: 1361
		ShadingTopBottom = 3,
		// Token: 0x04000552 RID: 1362
		ShadingLeftRight = 2,
		// Token: 0x04000553 RID: 1363
		ShadingSingle = 1,
		// Token: 0x04000554 RID: 1364
		None = 0
	}
}
