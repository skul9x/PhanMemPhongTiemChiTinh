using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000257 RID: 599
	[Flags]
	public enum RemapIntensityCommandFlags
	{
		// Token: 0x040005E1 RID: 1505
		Normal = 256,
		// Token: 0x040005E2 RID: 1506
		ChangeHighBit = 16,
		// Token: 0x040005E3 RID: 1507
		Master = 0,
		// Token: 0x040005E4 RID: 1508
		Blue = 3,
		// Token: 0x040005E5 RID: 1509
		Green = 2,
		// Token: 0x040005E6 RID: 1510
		Red = 1
	}
}
