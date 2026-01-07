using System;
using System.IO;
using System.Text;

namespace log4net.DateFormatter
{
	// Token: 0x02000034 RID: 52
	public class AbsoluteTimeDateFormatter : IDateFormatter
	{
		// Token: 0x06000169 RID: 361 RVA: 0x00004B14 File Offset: 0x00003B14
		protected virtual void FormatDateWithoutMillis(DateTime dateToFormat, StringBuilder buffer)
		{
			int hour = dateToFormat.Hour;
			if (hour < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(hour);
			buffer.Append(':');
			int minute = dateToFormat.Minute;
			if (minute < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(minute);
			buffer.Append(':');
			int second = dateToFormat.Second;
			if (second < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(second);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00004B90 File Offset: 0x00003B90
		public virtual void FormatDate(DateTime dateToFormat, TextWriter writer)
		{
			long num = dateToFormat.Ticks - dateToFormat.Ticks % 10000000L;
			if (AbsoluteTimeDateFormatter.s_lastTimeToTheSecond != num)
			{
				lock (AbsoluteTimeDateFormatter.s_lastTimeBuf)
				{
					if (AbsoluteTimeDateFormatter.s_lastTimeToTheSecond != num)
					{
						AbsoluteTimeDateFormatter.s_lastTimeBuf.Length = 0;
						this.FormatDateWithoutMillis(dateToFormat, AbsoluteTimeDateFormatter.s_lastTimeBuf);
						string text = AbsoluteTimeDateFormatter.s_lastTimeBuf.ToString();
						AbsoluteTimeDateFormatter.s_lastTimeString = text;
						AbsoluteTimeDateFormatter.s_lastTimeToTheSecond = num;
					}
				}
			}
			writer.Write(AbsoluteTimeDateFormatter.s_lastTimeString);
			writer.Write(',');
			int millisecond = dateToFormat.Millisecond;
			if (millisecond < 100)
			{
				writer.Write('0');
			}
			if (millisecond < 10)
			{
				writer.Write('0');
			}
			writer.Write(millisecond);
		}

		// Token: 0x04000065 RID: 101
		public const string AbsoluteTimeDateFormat = "ABSOLUTE";

		// Token: 0x04000066 RID: 102
		public const string DateAndTimeDateFormat = "DATE";

		// Token: 0x04000067 RID: 103
		public const string Iso8601TimeDateFormat = "ISO8601";

		// Token: 0x04000068 RID: 104
		private static long s_lastTimeToTheSecond = 0L;

		// Token: 0x04000069 RID: 105
		private static StringBuilder s_lastTimeBuf = new StringBuilder();

		// Token: 0x0400006A RID: 106
		private static string s_lastTimeString;
	}
}
