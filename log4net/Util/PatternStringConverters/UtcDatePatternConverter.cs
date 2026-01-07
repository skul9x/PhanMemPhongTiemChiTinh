using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x02000071 RID: 113
	internal class UtcDatePatternConverter : DatePatternConverter
	{
		// Token: 0x06000313 RID: 787 RVA: 0x00009084 File Offset: 0x00008084
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				this.m_dateFormatter.FormatDate(DateTime.UtcNow, writer);
			}
			catch (Exception exception)
			{
				LogLog.Error("UtcDatePatternConverter: Error occurred while converting date.", exception);
			}
		}
	}
}
