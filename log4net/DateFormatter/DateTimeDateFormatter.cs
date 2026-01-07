using System;
using System.Globalization;
using System.Text;

namespace log4net.DateFormatter
{
	// Token: 0x020000F0 RID: 240
	public class DateTimeDateFormatter : AbsoluteTimeDateFormatter
	{
		// Token: 0x060006E2 RID: 1762 RVA: 0x00014CCD File Offset: 0x00013CCD
		public DateTimeDateFormatter()
		{
			this.m_dateTimeFormatInfo = DateTimeFormatInfo.InvariantInfo;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00014CE0 File Offset: 0x00013CE0
		protected override void FormatDateWithoutMillis(DateTime dateToFormat, StringBuilder buffer)
		{
			int day = dateToFormat.Day;
			if (day < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(day);
			buffer.Append(' ');
			buffer.Append(this.m_dateTimeFormatInfo.GetAbbreviatedMonthName(dateToFormat.Month));
			buffer.Append(' ');
			buffer.Append(dateToFormat.Year);
			buffer.Append(' ');
			base.FormatDateWithoutMillis(dateToFormat, buffer);
		}

		// Token: 0x04000275 RID: 629
		private readonly DateTimeFormatInfo m_dateTimeFormatInfo;
	}
}
