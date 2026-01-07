using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200007F RID: 127
	internal sealed class NdcPatternConverter : PatternLayoutConverter
	{
		// Token: 0x0600036A RID: 874 RVA: 0x0000B14E File Offset: 0x0000A14E
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.LookupProperty("NDC"));
		}
	}
}
