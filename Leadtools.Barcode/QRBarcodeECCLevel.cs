using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x02000241 RID: 577
	[Serializable]
	public enum QRBarcodeECCLevel
	{
		// Token: 0x0400078D RID: 1933
		[Description("Level H - Maximum reliability")]
		LevelH = 3,
		// Token: 0x0400078E RID: 1934
		[Description("Level Q - High reliability")]
		LevelQ = 2,
		// Token: 0x0400078F RID: 1935
		[Description("Level M - Standard reliability")]
		LevelM = 1,
		// Token: 0x04000790 RID: 1936
		[Description("Level L - Lowest reliability")]
		LevelL = 0
	}
}
