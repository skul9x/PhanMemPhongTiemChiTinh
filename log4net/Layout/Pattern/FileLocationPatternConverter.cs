using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000FC RID: 252
	internal sealed class FileLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000726 RID: 1830 RVA: 0x000159FE File Offset: 0x000149FE
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.FileName);
		}
	}
}
