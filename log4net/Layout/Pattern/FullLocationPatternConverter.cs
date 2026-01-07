using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000092 RID: 146
	internal sealed class FullLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x0000C773 File Offset: 0x0000B773
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.FullInfo);
		}
	}
}
