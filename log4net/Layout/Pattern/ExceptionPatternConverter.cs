using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000059 RID: 89
	internal sealed class ExceptionPatternConverter : PatternLayoutConverter
	{
		// Token: 0x06000235 RID: 565 RVA: 0x0000689B File Offset: 0x0000589B
		public ExceptionPatternConverter()
		{
			this.IgnoresException = false;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000068AC File Offset: 0x000058AC
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			string exceptionString = loggingEvent.GetExceptionString();
			if (exceptionString != null && exceptionString.Length > 0)
			{
				writer.WriteLine(exceptionString);
			}
		}
	}
}
