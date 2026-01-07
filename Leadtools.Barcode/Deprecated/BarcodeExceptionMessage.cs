using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001F8 RID: 504
	internal struct BarcodeExceptionMessage
	{
		// Token: 0x06000335 RID: 821 RVA: 0x000065B0 File Offset: 0x000059B0
		public BarcodeExceptionMessage(BarcodeExceptionCode code, string message)
		{
			this.Code = code;
			this.Message = message;
		}

		// Token: 0x040005D7 RID: 1495
		public BarcodeExceptionCode Code;

		// Token: 0x040005D8 RID: 1496
		public string Message;
	}
}
