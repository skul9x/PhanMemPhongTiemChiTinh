using System;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.DateFormatter;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x02000070 RID: 112
	internal class DatePatternConverter : PatternConverter, IOptionHandler
	{
		// Token: 0x06000310 RID: 784 RVA: 0x00008F80 File Offset: 0x00007F80
		public void ActivateOptions()
		{
			string text = this.Option;
			if (text == null)
			{
				text = "ISO8601";
			}
			if (string.Compare(text, "ISO8601", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new Iso8601DateFormatter();
				return;
			}
			if (string.Compare(text, "ABSOLUTE", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new AbsoluteTimeDateFormatter();
				return;
			}
			if (string.Compare(text, "DATE", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new DateTimeDateFormatter();
				return;
			}
			try
			{
				this.m_dateFormatter = new SimpleDateFormatter(text);
			}
			catch (Exception exception)
			{
				LogLog.Error("DatePatternConverter: Could not instantiate SimpleDateFormatter with [" + text + "]", exception);
				this.m_dateFormatter = new Iso8601DateFormatter();
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000903C File Offset: 0x0000803C
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				this.m_dateFormatter.FormatDate(DateTime.Now, writer);
			}
			catch (Exception exception)
			{
				LogLog.Error("DatePatternConverter: Error occurred while converting date.", exception);
			}
		}

		// Token: 0x040000ED RID: 237
		protected IDateFormatter m_dateFormatter;
	}
}
