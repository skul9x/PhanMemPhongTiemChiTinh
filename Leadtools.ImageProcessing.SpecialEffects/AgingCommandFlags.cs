using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200020A RID: 522
	[Flags]
	public enum AgingCommandFlags
	{
		// Token: 0x040004ED RID: 1261
		PitsColor = 64,
		// Token: 0x040004EE RID: 1262
		PitsInverse = 0,
		// Token: 0x040004EF RID: 1263
		DustColor = 32,
		// Token: 0x040004F0 RID: 1264
		DustInverse = 0,
		// Token: 0x040004F1 RID: 1265
		ScratchColor = 16,
		// Token: 0x040004F2 RID: 1266
		ScratchInverse = 0,
		// Token: 0x040004F3 RID: 1267
		AddPits = 8,
		// Token: 0x040004F4 RID: 1268
		AddDust = 4,
		// Token: 0x040004F5 RID: 1269
		AddHorizontalScratch = 2,
		// Token: 0x040004F6 RID: 1270
		AddVerticalScratch = 1,
		// Token: 0x040004F7 RID: 1271
		AddNothing = 0
	}
}
