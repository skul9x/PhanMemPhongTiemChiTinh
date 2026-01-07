using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x02000234 RID: 564
	[Serializable]
	public enum BarcodeOutputTextPosition
	{
		// Token: 0x040006D9 RID: 1753
		[Description("Top of barcode if supported")]
		Top = 2,
		// Token: 0x040006DA RID: 1754
		[Description("Default - Usually below barcode")]
		Default = 1,
		// Token: 0x040006DB RID: 1755
		[Description("Do not output text")]
		None = 0
	}
}
