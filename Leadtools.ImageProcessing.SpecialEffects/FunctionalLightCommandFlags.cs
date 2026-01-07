using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200022D RID: 557
	[Flags]
	public enum FunctionalLightCommandFlags
	{
		// Token: 0x040005C4 RID: 1476
		Multiply = 128,
		// Token: 0x040005C5 RID: 1477
		Addition = 64,
		// Token: 0x040005C6 RID: 1478
		Circles = 32,
		// Token: 0x040005C7 RID: 1479
		Unidirection = 16,
		// Token: 0x040005C8 RID: 1480
		QuadraticOuter = 8,
		// Token: 0x040005C9 RID: 1481
		QuadraticInner = 4,
		// Token: 0x040005CA RID: 1482
		LinearOuter = 2,
		// Token: 0x040005CB RID: 1483
		LinearInner = 1,
		// Token: 0x040005CC RID: 1484
		Freehand = 16384,
		// Token: 0x040005CD RID: 1485
		Trigonometry = 8192,
		// Token: 0x040005CE RID: 1486
		LinearQuadratic = 4096,
		// Token: 0x040005CF RID: 1487
		None = 0
	}
}
