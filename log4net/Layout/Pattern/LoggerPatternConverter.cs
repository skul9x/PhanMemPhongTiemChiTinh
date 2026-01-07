using System;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000D7 RID: 215
	internal sealed class LoggerPatternConverter : NamedPatternConverter
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x00012EBD File Offset: 0x00011EBD
		protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
		{
			return loggingEvent.LoggerName;
		}
	}
}
