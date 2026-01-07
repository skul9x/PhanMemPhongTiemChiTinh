using System;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200006A RID: 106
	public class WorkingHourRecurrencePattern : RecurrencePatternBase
	{
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x000349CB File Offset: 0x00032BCB
		public TimeLineHourRange HourRange
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x000349D3 File Offset: 0x00032BD3
		internal override void InvalidateOwner()
		{
			if (!this.a && this.HourRange != null)
			{
				this.HourRange.a();
			}
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x000349F0 File Offset: 0x00032BF0
		public TimeLineHourRange[] GetOccurrences(DateRange range)
		{
			DayOfWeek firstDayOfWeek = DayOfWeek.Sunday;
			DayOfWeek workWeek = DayOfWeek.Monday | DayOfWeek.Tuesday;
			if (this.a != null && this.a.a != null)
			{
				firstDayOfWeek = this.a.a.FirstDayOfWeek;
				workWeek = this.a.a.WorkWeek;
			}
			if (range.Start.TimeOfDay != TimeSpan.Zero)
			{
				range.Start = range.Start.Date;
			}
			if (range.End.TimeOfDay != TimeSpan.Zero)
			{
				range.End = range.End.Date.AddDays(1.0);
			}
			JNSAO jnsao = new JNSAO(this, firstDayOfWeek, workWeek);
			return jnsao.a(range);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00034AC0 File Offset: 0x00032CC0
		public TimeLineHourRange[] GetOccurrence(DateTime date)
		{
			DateRange range = new DateRange(date.Date, date.Date.AddDays(1.0));
			return this.GetOccurrences(range);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00034AFC File Offset: 0x00032CFC
		internal new string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, true);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x040003DD RID: 989
		internal new TimeLineHourRange a;
	}
}
