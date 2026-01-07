using System;
using log4net.Appender;

namespace log4net.Core
{
	// Token: 0x02000050 RID: 80
	public interface IAppenderAttachable
	{
		// Token: 0x060001F7 RID: 503
		void AddAppender(IAppender appender);

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001F8 RID: 504
		AppenderCollection Appenders { get; }

		// Token: 0x060001F9 RID: 505
		IAppender GetAppender(string name);

		// Token: 0x060001FA RID: 506
		void RemoveAllAppenders();

		// Token: 0x060001FB RID: 507
		IAppender RemoveAppender(IAppender appender);

		// Token: 0x060001FC RID: 508
		IAppender RemoveAppender(string name);
	}
}
