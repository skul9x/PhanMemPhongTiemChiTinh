using System;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200003E RID: 62
	public class WorkingHourRecurrencePattern : RecurrencePatternBase
	{
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x00045555 File Offset: 0x00043755
		public ScheduleHourRange HourRange
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0004555D File Offset: 0x0004375D
		internal override void InvalidateOwner()
		{
			if (!this.a && this.HourRange != null)
			{
				this.HourRange.a();
			}
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0004557C File Offset: 0x0004377C
		public ScheduleHourRange[] GetOccurrences(DateRange range)
		{
			ScheduleDayOfWeek firstDayOfWeek = ScheduleDayOfWeek.Sunday;
			ScheduleDayOfWeek workWeek = ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday;
			if (this.a != null && this.a.a() != null)
			{
				firstDayOfWeek = this.a.a().FirstDayOfWeek;
				workWeek = this.a.a().WorkWeek;
			}
			if (range.Start.TimeOfDay != TimeSpan.Zero)
			{
				range.Start = range.Start.Date;
			}
			if (range.End.TimeOfDay != TimeSpan.Zero)
			{
				range.End = range.End.Date.AddDays(1.0);
			}
			JNSAK jnsak = new JNSAK(this, firstDayOfWeek, workWeek);
			return jnsak.a(range);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0004564C File Offset: 0x0004384C
		public ScheduleHourRange[] GetOccurrence(DateTime date)
		{
			DateRange range = new DateRange(date.Date, date.Date.AddDays(1.0));
			return this.GetOccurrences(range);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00045688 File Offset: 0x00043888
		internal new string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, true);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x040003BE RID: 958
		internal new ScheduleHourRange a;
	}
}
