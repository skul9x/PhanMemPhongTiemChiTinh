using System;
using System.ComponentModel;

namespace Leadtools.Barcode
{
	// Token: 0x0200023C RID: 572
	[Serializable]
	public enum MSIBarcodeModuloType
	{
		// Token: 0x04000739 RID: 1849
		[Description("Modulo 11 and 10 check digits")]
		Modulo11And10 = 3,
		// Token: 0x0400073A RID: 1850
		[Description("Modulo 11 check digit")]
		Modulo11 = 2,
		// Token: 0x0400073B RID: 1851
		[Description("Two Modulo 10 check digits")]
		TwoModulo10 = 1,
		// Token: 0x0400073C RID: 1852
		[Description("Modulo 10 check digit")]
		Modulo10 = 0
	}
}
