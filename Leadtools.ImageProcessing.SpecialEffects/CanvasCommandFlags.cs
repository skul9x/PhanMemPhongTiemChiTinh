using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000211 RID: 529
	[Flags]
	public enum CanvasCommandFlags
	{
		// Token: 0x0400052C RID: 1324
		ResizeBicubic = 4,
		// Token: 0x0400052D RID: 1325
		ResizeResample = 2,
		// Token: 0x0400052E RID: 1326
		ResizeNormal = 0,
		// Token: 0x0400052F RID: 1327
		TileShift = 16,
		// Token: 0x04000530 RID: 1328
		TileFit = 0
	}
}
