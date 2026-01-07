using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000FB RID: 251
	internal sealed class IdentityPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000724 RID: 1828 RVA: 0x000159E8 File Offset: 0x000149E8
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Identity);
		}
	}
}
