using System;
using System.Collections;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000085 RID: 133
	internal class JNSAO : JNSAF
	{
		// Token: 0x060009D1 RID: 2513 RVA: 0x00037E69 File Offset: 0x00036069
		internal JNSAO(WorkingHourRecurrencePattern pattern, DayOfWeek firstDayOfWeek, DayOfWeek workWeek) : base(pattern)
		{
			this.a = firstDayOfWeek;
			this.b = workWeek;
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00037E80 File Offset: 0x00036080
		private new WorkingHourRecurrencePattern a()
		{
			return this.a as WorkingHourRecurrencePattern;
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00037E90 File Offset: 0x00036090
		internal new TimeLineHourRange[] a(DateRange A_1)
		{
			DateTime dateTime = base.a();
			ArrayList arrayList = null;
			if (dateTime < A_1.Start || A_1.End <= this.a().PatternStartDate)
			{
				return new TimeLineHourRange[0];
			}
			double num = A_1.End.Subtract(A_1.Start).TotalDays;
			if (num > (double)((int)num))
			{
				num += 1.0;
			}
			int num2 = (int)num;
			if (num2 == 0 && A_1.End > A_1.Start)
			{
				num2++;
			}
			switch (this.a().RecurrenceType)
			{
			case RecurrenceType.Daily:
				arrayList = this.f(A_1.Start.Date, dateTime, num2);
				break;
			case RecurrenceType.Weekly:
				arrayList = this.e(A_1.Start.Date, dateTime, num2);
				break;
			case RecurrenceType.Monthly:
				arrayList = this.d(A_1.Start.Date, dateTime, num2);
				break;
			case RecurrenceType.MontNth:
				arrayList = this.c(A_1.Start.Date, dateTime, num2);
				break;
			case RecurrenceType.Yearly:
				arrayList = this.a(A_1.Start.Date, dateTime, num2);
				break;
			case RecurrenceType.YearNth:
				arrayList = this.b(A_1.Start.Date, dateTime, num2);
				break;
			}
			if (arrayList.Count > 0)
			{
				TimeLineHourRange[] array = new TimeLineHourRange[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					TimeLineHourRange value = (TimeLineHourRange)arrayList[i];
					array.SetValue(value, i);
				}
				return array;
			}
			return new TimeLineHourRange[0];
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0003804C File Offset: 0x0003624C
		internal new ArrayList a(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime a_ = A_1.AddDays((double)i);
				if (base.b(a_, A_2))
				{
					TimeLineHourRange value = this.a().HourRange.a(JNSAP.a(a_.DayOfWeek), this.a().StartTime, this.a().EndTime);
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x000380BC File Offset: 0x000362BC
		internal new ArrayList b(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			bool flag = true;
			int num = -1;
			for (int i = 0; i < A_3; i++)
			{
				DateTime dateTime = A_1.AddDays((double)i);
				if (dateTime.Day == 1)
				{
					flag = true;
				}
				if (dateTime >= this.a().PatternStartDate && dateTime <= A_2)
				{
					if (flag && dateTime.Month == this.a().MonthOfYear)
					{
						num = JNSAP.a(dateTime, this.a().DayOfWeek, this.a().OccurrenceInMonth).Day;
						flag = false;
					}
					if (dateTime.Day == num && dateTime.Month == this.a().MonthOfYear)
					{
						TimeLineHourRange value = this.a().HourRange.a(JNSAP.a(dateTime.DayOfWeek), this.a().StartTime, this.a().EndTime);
						arrayList.Add(value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x000381C0 File Offset: 0x000363C0
		internal ArrayList c(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			bool flag = true;
			int a_ = -1;
			for (int i = 0; i < A_3; i++)
			{
				DateTime dateTime = A_1.AddDays((double)i);
				if (dateTime.Day == 1)
				{
					flag = true;
				}
				if (dateTime >= this.a().PatternStartDate && dateTime <= A_2)
				{
					if (flag)
					{
						a_ = JNSAP.a(dateTime, this.a().DayOfWeek, this.a().OccurrenceInMonth).Day;
						flag = false;
					}
					if (base.a(dateTime, A_2, a_))
					{
						TimeLineHourRange value = this.a().HourRange.a(JNSAP.a(dateTime.DayOfWeek), this.a().StartTime, this.a().EndTime);
						arrayList.Add(value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00038294 File Offset: 0x00036494
		internal ArrayList d(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime a_ = A_1.AddDays((double)i);
				if (base.a(a_, A_2))
				{
					TimeLineHourRange value = this.a().HourRange.a(JNSAP.a(a_.DayOfWeek), this.a().StartTime, this.a().EndTime);
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00038304 File Offset: 0x00036504
		internal ArrayList e(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime a_ = A_1.AddDays((double)i);
				if (base.d(a_, A_2))
				{
					TimeLineHourRange value = this.a().HourRange.a(JNSAP.a(a_.DayOfWeek), this.a().StartTime, this.a().EndTime);
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00038374 File Offset: 0x00036574
		internal ArrayList f(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime a_ = A_1.AddDays((double)i);
				if (base.c(a_, A_2))
				{
					TimeLineHourRange value = this.a().HourRange.a(JNSAP.a(a_.DayOfWeek), this.a().StartTime, this.a().EndTime);
					arrayList.Add(value);
				}
			}
			return arrayList;
		}
	}
}
