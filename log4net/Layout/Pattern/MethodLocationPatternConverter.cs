using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000EE RID: 238
	internal sealed class MethodLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060006DF RID: 1759 RVA: 0x00014C9F File Offset: 0x00013C9F
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.MethodName);
		}
	}
}
