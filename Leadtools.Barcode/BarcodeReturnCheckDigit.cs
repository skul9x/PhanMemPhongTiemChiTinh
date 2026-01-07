using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x02000237 RID: 567
	[Serializable]
	public enum BarcodeReturnCheckDigit
	{
		// Token: 0x04000702 RID: 1794
		[Description("Default")]
		Default,
		// Token: 0x04000703 RID: 1795
		[Description("No")]
		No = 2,
		// Token: 0x04000704 RID: 1796
		[Description("Yes")]
		Yes = 1
	}
}
