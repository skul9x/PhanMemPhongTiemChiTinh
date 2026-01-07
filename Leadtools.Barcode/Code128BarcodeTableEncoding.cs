using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x0200023D RID: 573
	[Serializable]
	public enum Code128BarcodeTableEncoding
	{
		// Token: 0x0400073E RID: 1854
		[Description("Use only Code 128 C table")]
		CTable = 3,
		// Token: 0x0400073F RID: 1855
		[Description("Use only Code 128 B table")]
		BTable = 2,
		// Token: 0x04000740 RID: 1856
		[Description("Use only Code 128 A table")]
		ATable = 1,
		// Token: 0x04000741 RID: 1857
		[Description("Auto (use one or multiple tables)")]
		Auto = 0
	}
}
