using System;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x0200001E RID: 30
	public interface IBulkAppender : IAppender
	{
		// Token: 0x060000B9 RID: 185
		void DoAppend(LoggingEvent[] loggingEvents);
	}
}
