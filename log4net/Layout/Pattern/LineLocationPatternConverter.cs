using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000032 RID: 50
	internal sealed class LineLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000166 RID: 358 RVA: 0x00004AF6 File Offset: 0x00003AF6
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.LineNumber);
		}
	}
}
