using System;
using System.Text;

namespace log4net.DateFormatter
{
	// Token: 0x020000D9 RID: 217
	public class Iso8601DateFormatter : AbsoluteTimeDateFormatter
	{
		// Token: 0x06000654 RID: 1620 RVA: 0x00012EE0 File Offset: 0x00011EE0
		protected override void FormatDateWithoutMillis(DateTime dateToFormat, StringBuilder buffer)
		{
			buffer.Append(dateToFormat.Year);
			buffer.Append('-');
			int month = dateToFormat.Month;
			if (month < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(month);
			buffer.Append('-');
			int day = dateToFormat.Day;
			if (day < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(day);
			buffer.Append(' ');
			base.FormatDateWithoutMillis(dateToFormat, buffer);
		}
	}
}
