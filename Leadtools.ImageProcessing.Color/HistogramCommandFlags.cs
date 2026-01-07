using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000247 RID: 583
	[Flags]
	public enum HistogramCommandFlags
	{
		// Token: 0x040005A9 RID: 1449
		Force256 = 256,
		// Token: 0x040005AA RID: 1450
		AllBits = 16,
		// Token: 0x040005AB RID: 1451
		LowHighBits = 0,
		// Token: 0x040005AC RID: 1452
		Master = 0,
		// Token: 0x040005AD RID: 1453
		Blue = 3,
		// Token: 0x040005AE RID: 1454
		Green = 2,
		// Token: 0x040005AF RID: 1455
		Red = 1
	}
}
