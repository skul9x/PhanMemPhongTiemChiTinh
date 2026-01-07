using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000016 RID: 22
	internal sealed class MessagePatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000099 RID: 153 RVA: 0x0000319F File Offset: 0x0000219F
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			loggingEvent.WriteRenderedMessage(writer);
		}
	}
}
