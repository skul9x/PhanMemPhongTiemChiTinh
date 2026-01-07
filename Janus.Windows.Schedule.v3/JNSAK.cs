using System;
using System.Collections;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000040 RID: 64
	internal class JNSAK : JNSAJ
	{
		// Token: 0x060008B1 RID: 2225 RVA: 0x00046055 File Offset: 0x00044255
		internal JNSAK(WorkingHourRecurrencePattern pattern, ScheduleDayOfWeek firstDayOfWeek, ScheduleDayOfWeek workWeek) : base(pattern)
		{
			this.a = firstDayOfWeek;
			this.b = workWeek;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0004606C File Offset: 0x0004426C
		private new WorkingHourRecurrencePattern a()
		{
			return this.a as WorkingHourRecurrencePattern;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0004607C File Offset: 0x0004427C
		internal new ScheduleHourRange[] a(DateRange A_1)
		{
			DateTime dateTime = base.a();
			ArrayList arrayList = null;
			if (dateTime < A_1.Start || A_1.End <= this.a().PatternStartDate)
			{
				return new ScheduleHourRange[0];
			}
			double num = A_1.End.Subtract(A_1.Start).TotalDays;
			if (num > (double)((int)num))
			{
				num += 1.0;
			}
			int num2 = (int)num;
			if (num2 == 0 && A_1.End >= A_1.Start)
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
				ScheduleHourRange[] array = new ScheduleHourRange[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					ScheduleHourRange value = (ScheduleHourRange)arrayList[i];
					array.SetValue(value, i);
				}
				return array;
			}
			return new ScheduleHourRange[0];
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00046238 File Offset: 0x00044438
		internal new ArrayList a(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime a_ = A_1.AddDays((double)i);
				if (base.b(a_, A_2))
				{
					ScheduleHourRange value = this.a().HourRange.a(JNSW.a(a_.DayOfWeek), this.a().StartTime, this.a().EndTime);
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x000462A8 File Offset: 0x000444A8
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
						num = JNSW.a(dateTime, this.a().DayOfWeek, this.a().OccurrenceInMonth, this.a).Day;
						flag = false;
					}
					if (dateTime.Day == num && dateTime.Month == this.a().MonthOfYear)
					{
						ScheduleHourRange value = this.a().HourRange.a(JNSW.a(dateTime.DayOfWeek), this.a().StartTime, this.a().EndTime);
						arrayList.Add(value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x000463B0 File Offset: 0x000445B0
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
						a_ = JNSW.a(dateTime, this.a().DayOfWeek, this.a().OccurrenceInMonth, this.a).Day;
						flag = false;
					}
					if (base.a(dateTime, A_2, a_))
					{
						ScheduleHourRange value = this.a().HourRange.a(JNSW.a(dateTime.DayOfWeek), this.a().StartTime, this.a().EndTime);
						arrayList.Add(value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00046490 File Offset: 0x00044690
		internal ArrayList d(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime a_ = A_1.AddDays((double)i);
				if (base.a(a_, A_2))
				{
					ScheduleHourRange value = this.a().HourRange.a(JNSW.a(a_.DayOfWeek), this.a().StartTime, this.a().EndTime);
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00046500 File Offset: 0x00044700
		internal ArrayList e(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime a_ = A_1.AddDays((double)i);
				if (base.d(a_, A_2))
				{
					ScheduleHourRange value = this.a().HourRange.a(JNSW.a(a_.DayOfWeek), this.a().StartTime, this.a().EndTime);
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00046570 File Offset: 0x00044770
		internal ArrayList f(DateTime A_1, DateTime A_2, int A_3)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime a_ = A_1.AddDays((double)i);
				if (base.c(a_, A_2))
				{
					ScheduleHourRange value = this.a().HourRange.a(JNSW.a(a_.DayOfWeek), this.a().StartTime, this.a().EndTime);
					arrayList.Add(value);
				}
			}
			return arrayList;
		}
	}
}
