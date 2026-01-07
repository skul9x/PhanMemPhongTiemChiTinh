using System;

namespace Excel.Log
{
	// Token: 0x02000044 RID: 68
	public interface ILog
	{
		// Token: 0x060001D7 RID: 471
		void InitializeFor(string loggerName);

		// Token: 0x060001D8 RID: 472
		void Debug(string message, params object[] formatting);

		// Token: 0x060001D9 RID: 473
		void Info(string message, params object[] formatting);

		// Token: 0x060001DA RID: 474
		void Warn(string message, params object[] formatting);

		// Token: 0x060001DB RID: 475
		void Error(string message, params object[] formatting);

		// Token: 0x060001DC RID: 476
		void Fatal(string message, params object[] formatting);
	}
}
