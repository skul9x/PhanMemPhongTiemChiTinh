using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000FD RID: 253
	internal sealed class AppDomainPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000728 RID: 1832 RVA: 0x00015A19 File Offset: 0x00014A19
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Domain);
		}
	}
}
