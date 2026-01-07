using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000266 RID: 614
	[Flags]
	public enum WaveCommandFlags
	{
		// Token: 0x0400071C RID: 1820
		TriangleWave = 768,
		// Token: 0x0400071D RID: 1821
		SquareWave = 512,
		// Token: 0x0400071E RID: 1822
		CosWave = 256,
		// Token: 0x0400071F RID: 1823
		SinWave = 0,
		// Token: 0x04000720 RID: 1824
		NoChange = 2,
		// Token: 0x04000721 RID: 1825
		Repeat = 1,
		// Token: 0x04000722 RID: 1826
		Period = 0,
		// Token: 0x04000723 RID: 1827
		Frequency = 16,
		// Token: 0x04000724 RID: 1828
		Color = 0
	}
}
