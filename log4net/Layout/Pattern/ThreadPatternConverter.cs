using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000088 RID: 136
	internal sealed class ThreadPatternConverter : PatternLayoutConverter
	{
		// Token: 0x0600038C RID: 908 RVA: 0x0000B8E6 File Offset: 0x0000A8E6
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.ThreadName);
		}
	}
}
