using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x0200023B RID: 571
	[Serializable]
	public enum Code11BarcodeCheckDigitType
	{
		// Token: 0x04000736 RID: 1846
		[Description("C and K check digits")]
		CAndKDigits = 1,
		// Token: 0x04000737 RID: 1847
		[Description("C check digit only")]
		CDigit = 0
	}
}
