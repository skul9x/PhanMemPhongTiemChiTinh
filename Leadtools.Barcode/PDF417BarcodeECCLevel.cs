using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x0200023F RID: 575
	[Serializable]
	public enum PDF417BarcodeECCLevel
	{
		// Token: 0x04000749 RID: 1865
		[Description("4 words ECC")]
		Level1 = 1,
		// Token: 0x0400074A RID: 1866
		[Description("Use percentage")]
		UsePercentage = 9,
		// Token: 0x0400074B RID: 1867
		[Description("512 words ECC")]
		Level8 = 8,
		// Token: 0x0400074C RID: 1868
		[Description("256 words ECC")]
		Level7 = 7,
		// Token: 0x0400074D RID: 1869
		[Description("128 words ECC")]
		Level6 = 6,
		// Token: 0x0400074E RID: 1870
		[Description("54 words ECC")]
		Level5 = 5,
		// Token: 0x0400074F RID: 1871
		[Description("32 words ECC")]
		Level4 = 4,
		// Token: 0x04000750 RID: 1872
		[Description("16 words ECC")]
		Level3 = 3,
		// Token: 0x04000751 RID: 1873
		[Description("8 words ECC")]
		Level2 = 2,
		// Token: 0x04000752 RID: 1874
		[Description("2 words ECC")]
		Level0 = 0
	}
}
