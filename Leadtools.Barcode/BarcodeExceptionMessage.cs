using System;

namespace Leadtools.Barcode
{
	// Token: 0x0200024D RID: 589
	internal struct BarcodeExceptionMessage
	{
		// Token: 0x060005FE RID: 1534 RVA: 0x0000BEBC File Offset: 0x0000B2BC
		public BarcodeExceptionMessage(BarcodeExceptionCode code, string message)
		{
			this.Code = code;
			this.Message = message;
		}

		// Token: 0x040007E5 RID: 2021
		public BarcodeExceptionCode Code;

		// Token: 0x040007E6 RID: 2022
		public string Message;
	}
}
