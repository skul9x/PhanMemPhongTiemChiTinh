using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x0200023E RID: 574
	[Serializable]
	public enum PDF417BarcodeReadMode
	{
		// Token: 0x04000743 RID: 1859
		[Description("Extended channel mode with transmit ]L0 symbology")]
		Mode3Extended = 4,
		// Token: 0x04000744 RID: 1860
		[Description("Basic channel mode with transmit ]L0 symbology")]
		Mode3Basic = 3,
		// Token: 0x04000745 RID: 1861
		[Description("Basic channel mode with transmit ]L2 symbology")]
		Mode2 = 2,
		// Token: 0x04000746 RID: 1862
		[Description("Basic channel mode with transmit ]L1 symbology")]
		Mode1 = 1,
		// Token: 0x04000747 RID: 1863
		[Description("Basic channel mode with no transmission of symbology")]
		Mode0 = 0
	}
}
