using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000D6 RID: 214
	internal sealed class UserNamePatternConverter : PatternLayoutConverter
	{
		// Token: 0x0600064D RID: 1613 RVA: 0x00012EA7 File Offset: 0x00011EA7
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.UserName);
		}
	}
}
