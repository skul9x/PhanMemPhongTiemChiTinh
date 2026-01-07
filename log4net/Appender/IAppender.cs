using System;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x0200001D RID: 29
	public interface IAppender
	{
		// Token: 0x060000B5 RID: 181
		void Close();

		// Token: 0x060000B6 RID: 182
		void DoAppend(LoggingEvent loggingEvent);

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B7 RID: 183
		// (set) Token: 0x060000B8 RID: 184
		string Name { get; set; }
	}
}
