using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000C5 RID: 197
	internal sealed class RelativeTimePatternConverter : PatternLayoutConverter
	{
		// Token: 0x060005BF RID: 1471 RVA: 0x00011624 File Offset: 0x00010624
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(RelativeTimePatternConverter.TimeDifferenceInMillis(LoggingEvent.StartTime, loggingEvent.TimeStamp).ToString(NumberFormatInfo.InvariantInfo));
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00011654 File Offset: 0x00010654
		private static long TimeDifferenceInMillis(DateTime start, DateTime end)
		{
			return (long)(end.ToUniversalTime() - start.ToUniversalTime()).TotalMilliseconds;
		}
	}
}
