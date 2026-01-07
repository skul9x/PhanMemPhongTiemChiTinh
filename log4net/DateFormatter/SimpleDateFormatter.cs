using System;
using System.Globalization;
using System.IO;

namespace log4net.DateFormatter
{
	// Token: 0x02000106 RID: 262
	public class SimpleDateFormatter : IDateFormatter
	{
		// Token: 0x0600074A RID: 1866 RVA: 0x00015B33 File Offset: 0x00014B33
		public SimpleDateFormatter(string format)
		{
			this.m_formatString = format;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00015B42 File Offset: 0x00014B42
		public virtual void FormatDate(DateTime dateToFormat, TextWriter writer)
		{
			writer.Write(dateToFormat.ToString(this.m_formatString, DateTimeFormatInfo.InvariantInfo));
		}

		// Token: 0x04000291 RID: 657
		private readonly string m_formatString;
	}
}
