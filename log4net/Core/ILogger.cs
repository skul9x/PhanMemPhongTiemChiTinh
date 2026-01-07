using System;
using log4net.Repository;

namespace log4net.Core
{
	// Token: 0x02000054 RID: 84
	public interface ILogger
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600020A RID: 522
		string Name { get; }

		// Token: 0x0600020B RID: 523
		void Log(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception);

		// Token: 0x0600020C RID: 524
		void Log(LoggingEvent logEvent);

		// Token: 0x0600020D RID: 525
		bool IsEnabledFor(Level level);

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600020E RID: 526
		ILoggerRepository Repository { get; }
	}
}
