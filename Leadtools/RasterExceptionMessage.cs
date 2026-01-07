using System;

namespace Leadtools
{
	// Token: 0x0200028F RID: 655
	internal struct RasterExceptionMessage
	{
		// Token: 0x06000926 RID: 2342 RVA: 0x000100C4 File Offset: 0x0000F4C4
		public RasterExceptionMessage(RasterExceptionCode code, string message)
		{
			this.Code = code;
			this.Message = message;
		}

		// Token: 0x04000A73 RID: 2675
		public RasterExceptionCode Code;

		// Token: 0x04000A74 RID: 2676
		public string Message;
	}
}
