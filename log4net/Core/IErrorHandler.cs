using System;

namespace log4net.Core
{
	// Token: 0x020000DA RID: 218
	public interface IErrorHandler
	{
		// Token: 0x06000655 RID: 1621
		void Error(string message, Exception e, ErrorCode errorCode);

		// Token: 0x06000656 RID: 1622
		void Error(string message, Exception e);

		// Token: 0x06000657 RID: 1623
		void Error(string message);
	}
}
