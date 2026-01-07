using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000DF RID: 223
	internal class JNSAJ
	{
		// Token: 0x06000EDF RID: 3807 RVA: 0x0006DEB0 File Offset: 0x0006C0B0
		internal JNSAJ(RecurrencePatternBase pattern)
		{
			this.a = pattern;
			this.a = ScheduleDayOfWeek.Sunday;
			this.b = (ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday | ScheduleDayOfWeek.Saturday);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0006DED0 File Offset: 0x0006C0D0
		internal DateTime a(DateTime A_1)
		{
			DateTime dateTime = this.a();
			if (A_1 < this.a.PatternStartDate)
			{
				A_1 = this.a.PatternStartDate;
			}
			if (A_1 > this.a.PatternEndDate)
			{
				return this.a.PatternStartDate;
			}
			int num = (int)dateTime.Subtract(A_1).TotalDays;
			bool flag = true;
			int num2 = -1;
			switch (this.a.RecurrenceType)
			{
			case RecurrenceType.Daily:
				for (int i = 0; i <= num; i++)
				{
					DateTime dateTime2 = A_1.AddDays((double)i);
					if (this.c(dateTime2, dateTime))
					{
						return dateTime2;
					}
				}
				break;
			case RecurrenceType.Weekly:
				for (int j = 0; j <= num; j++)
				{
					DateTime dateTime2 = A_1.AddDays((double)j);
					if (this.d(dateTime2, dateTime))
					{
						return dateTime2;
					}
				}
				break;
			case RecurrenceType.Monthly:
				for (int k = 0; k <= num; k++)
				{
					DateTime dateTime2 = A_1.AddDays((double)k);
					if (this.a(dateTime2, dateTime))
					{
						return dateTime2;
					}
				}
				break;
			case RecurrenceType.MontNth:
				for (int l = 0; l <= num; l++)
				{
					DateTime dateTime2 = A_1.AddDays((double)l);
					if (dateTime2.Day == 1)
					{
						flag = true;
					}
					if (flag)
					{
						num2 = JNSW.a(dateTime2, this.a.DayOfWeek, this.a.OccurrenceInMonth, this.a).Day;
						flag = false;
					}
					if (this.a(dateTime2, dateTime, num2))
					{
						return dateTime2;
					}
				}
				break;
			case RecurrenceType.Yearly:
				for (int m = 0; m <= num; m++)
				{
					DateTime dateTime2 = A_1.AddDays((double)m);
					if (this.b(dateTime2, dateTime))
					{
						return dateTime2;
					}
				}
				break;
			case RecurrenceType.YearNth:
				for (int n = 0; n <= num; n++)
				{
					DateTime dateTime2 = A_1.AddDays((double)n);
					if (dateTime2.Day == 1)
					{
						flag = true;
					}
					if (dateTime2 >= this.a.PatternStartDate && dateTime2 <= dateTime)
					{
						if (flag && dateTime2.Month == this.a.MonthOfYear)
						{
							num2 = JNSW.a(dateTime2, this.a.DayOfWeek, this.a.OccurrenceInMonth, this.a).Day;
							flag = false;
						}
						if (dateTime2.Day == num2 && dateTime2.Month == this.a.MonthOfYear)
						{
							return dateTime2;
						}
					}
				}
				break;
			}
			return this.a.PatternStartDate;
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0006E158 File Offset: 0x0006C358
		internal DateTime b(DateTime A_1)
		{
			int num = (int)(A_1.DayOfWeek + 1);
			int num2 = (int)(JNSW.a(this.a) + 1);
			int num3;
			if (num > num2)
			{
				num3 = 7 - (num - num2);
			}
			else if (num == num2)
			{
				num3 = 7;
			}
			else
			{
				num3 = 7 - (7 - (num2 - num));
			}
			A_1 = A_1.AddDays((double)num3);
			if (this.a.Interval > 1)
			{
				A_1 = A_1.AddDays((double)(7 * (this.a.Interval - 1)));
			}
			return A_1;
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0006E1D0 File Offset: 0x0006C3D0
		internal DateTime a()
		{
			if (this.a.RecurrenceEndMode == RecurrenceEndMode.NoEndDate)
			{
				return DateTime.MaxValue;
			}
			if (this.a.RecurrenceEndMode == RecurrenceEndMode.EndDate)
			{
				return this.a.PatternEndDate.Add(this.a.EndTime);
			}
			DateTime dateTime = this.a.PatternStartDate.Add(this.a.StartTime);
			switch (this.a.RecurrenceType)
			{
			case RecurrenceType.Daily:
				if (this.a.DailyRecurrenceMode == DailyRecurrenceMode.UseInterval)
				{
					for (int i = 1; i < this.a.Occurrences; i++)
					{
						dateTime = dateTime.AddDays((double)this.a.Interval);
					}
				}
				else
				{
					bool flag = this.a.DailyRecurrenceMode == DailyRecurrenceMode.WeekDays;
					int j = 0;
					DateTime dateTime2 = dateTime;
					int num = 0;
					while (j < this.a.Occurrences)
					{
						dateTime2 = dateTime.AddDays((double)num);
						num++;
						ScheduleDayOfWeek scheduleDayOfWeek = JNSW.a(dateTime2.DayOfWeek);
						bool flag2 = (this.b & scheduleDayOfWeek) != (ScheduleDayOfWeek)0;
						if (flag)
						{
							if (flag2)
							{
								j++;
							}
						}
						else if (!flag2)
						{
							j++;
						}
					}
					dateTime = dateTime2;
				}
				return dateTime;
			case RecurrenceType.Weekly:
			{
				int k = 0;
				int num2 = (int)dateTime.DayOfWeek;
				int num3 = (int)JNSW.a(this.a);
				int num4 = 6;
				if (num2 < num3)
				{
					num4 = 7 - (7 - (num3 - num2));
				}
				else if (num2 > num3)
				{
					num4 = 7 - num2;
				}
				int num5 = num2;
				for (int l = 0; l <= num4; l++)
				{
					if ((this.a.DayOfWeek & JNSW.a((DayOfWeek)num5)) != (ScheduleDayOfWeek)0)
					{
						k++;
						if (k == this.a.Occurrences)
						{
							return dateTime.AddDays((double)l);
						}
					}
					num5++;
					if (num2 > 6)
					{
						num2 = 0;
					}
				}
				DateTime a_ = dateTime;
				while (k < this.a.Occurrences)
				{
					a_ = this.b(a_);
					for (int m = 0; m < 7; m++)
					{
						DateTime dateTime3 = a_.AddDays((double)m);
						if ((this.a.DayOfWeek & JNSW.a(dateTime3.DayOfWeek)) != (ScheduleDayOfWeek)0)
						{
							dateTime = dateTime3;
							k++;
							if (k == this.a.Occurrences)
							{
								return dateTime;
							}
						}
					}
				}
				return dateTime;
			}
			case RecurrenceType.Monthly:
			{
				int num6 = 0;
				if (this.a.PatternStartDate.Day <= this.a.DayOfMonth)
				{
					num6++;
				}
				for (int n = num6; n < this.a.Occurrences; n++)
				{
					dateTime = dateTime.AddMonths(this.a.Interval);
				}
				if (DateTime.DaysInMonth(dateTime.Year, dateTime.Month) < this.a.DayOfMonth)
				{
					return new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month));
				}
				return new DateTime(dateTime.Year, dateTime.Month, this.a.DayOfMonth);
			}
			case RecurrenceType.MontNth:
				if (JNSW.a(dateTime, this.a.DayOfWeek, this.a.OccurrenceInMonth, this.a).Day >= dateTime.Day)
				{
					dateTime = new DateTime(dateTime.Year, dateTime.Month, 1).AddMonths((this.a.Occurrences - 1) * this.a.Interval);
				}
				else
				{
					dateTime = new DateTime(dateTime.Year, dateTime.Month, 1).AddMonths(this.a.Occurrences * this.a.Interval);
				}
				return JNSW.a(dateTime, this.a.DayOfWeek, this.a.OccurrenceInMonth, this.a);
			case RecurrenceType.Yearly:
			{
				int num7 = 0;
				if (this.b(dateTime, dateTime))
				{
					num7 = 1;
				}
				for (int num8 = num7; num8 < this.a.Occurrences; num8++)
				{
					dateTime = dateTime.AddYears(this.a.Interval);
				}
				if (DateTime.DaysInMonth(dateTime.Year, this.a.MonthOfYear) < this.a.DayOfMonth)
				{
					return new DateTime(dateTime.Year, this.a.MonthOfYear, DateTime.DaysInMonth(dateTime.Year, dateTime.Month));
				}
				return new DateTime(dateTime.Year, this.a.MonthOfYear, this.a.DayOfMonth);
			}
			case RecurrenceType.YearNth:
				dateTime = new DateTime(dateTime.Year, dateTime.Month, 1).AddYears(this.a.Occurrences * this.a.Interval);
				return JNSW.a(dateTime, this.a.DayOfWeek, this.a.OccurrenceInMonth, this.a);
			default:
				return DateTime.MaxValue;
			}
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0006E6B0 File Offset: 0x0006C8B0
		internal bool a(DateTime A_1, DateTime A_2, int A_3)
		{
			if (A_1.Day == A_3)
			{
				DateTime t = this.a.PatternStartDate;
				int num = 0;
				for (;;)
				{
					t = this.a.PatternStartDate.AddMonths(num);
					if (t.Month == A_1.Month && t.Year == A_1.Year)
					{
						break;
					}
					num += this.a.Interval;
					if (!(t < A_1))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0006E724 File Offset: 0x0006C924
		internal bool a(DateTime A_1, DateTime A_2)
		{
			if (A_1 >= this.a.PatternStartDate && A_1 <= A_2 && (A_1.Day == this.a.DayOfMonth || (this.a.DayOfMonth > 28 && DateTime.DaysInMonth(A_1.Year, A_1.Month) == A_1.Day && DateTime.DaysInMonth(A_1.Year, A_1.Month) <= 31)))
			{
				DateTime t = this.a.PatternStartDate;
				int num = 0;
				for (;;)
				{
					t = this.a.PatternStartDate.AddMonths(num);
					if (t.Month == A_1.Month && t.Year == A_1.Year)
					{
						break;
					}
					num += this.a.Interval;
					if (!(t < A_1))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0006E80C File Offset: 0x0006CA0C
		internal bool b(DateTime A_1, DateTime A_2)
		{
			return A_1 >= this.a.PatternStartDate && A_1 <= A_2 && A_1.Day == this.a.DayOfMonth && this.a.MonthOfYear == A_1.Month;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0006E860 File Offset: 0x0006CA60
		internal bool c(DateTime A_1, DateTime A_2)
		{
			if (A_1 >= this.a.PatternStartDate && A_1 <= A_2)
			{
				if (this.a.DailyRecurrenceMode == DailyRecurrenceMode.UseInterval)
				{
					if ((int)A_1.Subtract(this.a.PatternStartDate).TotalDays % this.a.Interval == 0)
					{
						return true;
					}
				}
				else
				{
					ScheduleDayOfWeek scheduleDayOfWeek = JNSW.a(A_1.DayOfWeek);
					bool flag = (this.b & scheduleDayOfWeek) != (ScheduleDayOfWeek)0;
					if (this.a.DailyRecurrenceMode == DailyRecurrenceMode.WeekDays)
					{
						return flag;
					}
					return !flag;
				}
			}
			return false;
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0006E8F4 File Offset: 0x0006CAF4
		internal bool d(DateTime A_1, DateTime A_2)
		{
			if (A_1 >= this.a.PatternStartDate && A_1 <= A_2 && (JNSW.a(A_1.DayOfWeek) & this.a.DayOfWeek) != (ScheduleDayOfWeek)0)
			{
				if (this.a.Interval == 1)
				{
					return true;
				}
				int num = 0;
				DateTime dateTime = JNSW.a(this.a.PatternStartDate, this.a.DayOfWeek, A_1);
				for (;;)
				{
					DateTime dateTime2 = dateTime.AddDays((double)(num * 7));
					if (dateTime2 == A_1)
					{
						break;
					}
					if (this.a.Interval == 0)
					{
						return false;
					}
					num += this.a.Interval;
					if (!(dateTime2 < A_1))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x0400072A RID: 1834
		internal RecurrencePatternBase a;

		// Token: 0x0400072B RID: 1835
		internal ScheduleDayOfWeek a;

		// Token: 0x0400072C RID: 1836
		internal ScheduleDayOfWeek b;
	}
}
