using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000AD RID: 173
	internal sealed class LevelPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x0000F48D File Offset: 0x0000E48D
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Level.DisplayName);
		}
	}
}
