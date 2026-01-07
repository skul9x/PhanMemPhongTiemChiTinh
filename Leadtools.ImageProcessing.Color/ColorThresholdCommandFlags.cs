using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000236 RID: 566
	[Flags]
	public enum ColorThresholdCommandFlags
	{
		// Token: 0x04000572 RID: 1394
		SetToClamp = 512,
		// Token: 0x04000573 RID: 1395
		SetToMaximum = 256,
		// Token: 0x04000574 RID: 1396
		SetToMinimum = 0,
		// Token: 0x04000575 RID: 1397
		EffectAll = 16,
		// Token: 0x04000576 RID: 1398
		EffectChannel = 0,
		// Token: 0x04000577 RID: 1399
		BandReject = 1,
		// Token: 0x04000578 RID: 1400
		BandBass = 0
	}
}
