using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000244 RID: 580
	[Flags]
	public enum PixelateCommandFlags
	{
		// Token: 0x04000642 RID: 1602
		HeightPeriod = 2048,
		// Token: 0x04000643 RID: 1603
		HeightFrequency = 1024,
		// Token: 0x04000644 RID: 1604
		WidthPeriod = 512,
		// Token: 0x04000645 RID: 1605
		WidthFrequency = 256,
		// Token: 0x04000646 RID: 1606
		Radial = 32,
		// Token: 0x04000647 RID: 1607
		Rectangle = 16,
		// Token: 0x04000648 RID: 1608
		Average = 2,
		// Token: 0x04000649 RID: 1609
		Minimum = 1,
		// Token: 0x0400064A RID: 1610
		Maximum = 0
	}
}
