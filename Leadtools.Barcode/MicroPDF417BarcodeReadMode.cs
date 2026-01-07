using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x02000239 RID: 569
	[Serializable]
	public enum MicroPDF417BarcodeReadMode
	{
		// Token: 0x0400070A RID: 1802
		[Description("Extended channel mode with transmit ]L3 symbology")]
		ModeMicroPDF417Extended = 6,
		// Token: 0x0400070B RID: 1803
		[Description("Basic channel mode with transmit ]L3 symbology")]
		ModeMicroPDF417Basic = 5,
		// Token: 0x0400070C RID: 1804
		[Description("Basic channel mode with transmit ]L0 symbology")]
		Mode3Extended = 4,
		// Token: 0x0400070D RID: 1805
		[Description("Basic channel mode with transmit ]L0 symbology")]
		Mode3Basic = 3,
		// Token: 0x0400070E RID: 1806
		[Description("Basic channel mode with transmit ]L2 symbology")]
		Mode2 = 2,
		// Token: 0x0400070F RID: 1807
		[Description("Basic channel mode with transmit ]L1 symbology")]
		Mode1 = 1,
		// Token: 0x04000710 RID: 1808
		[Description("Basic channel mode with no transmission of symbology")]
		Mode0 = 0
	}
}
