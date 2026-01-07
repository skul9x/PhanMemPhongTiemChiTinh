using System;
using System.Collections;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000DD RID: 221
	internal class JNSAO : JNSAJ
	{
		// Token: 0x06000ED0 RID: 3792 RVA: 0x0006C90C File Offset: 0x0006AB0C
		internal JNSAO(RecurrencePattern pattern) : base(pattern)
		{
			if (pattern.Schedule != null)
			{
				this.a = pattern.Schedule.FirstDayOfWeek;
				this.b = pattern.Schedule.WorkWeek;
			}
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0006C93F File Offset: 0x0006AB3F
		private new RecurrencePattern a()
		{
			return this.a as RecurrencePattern;
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0006C94C File Offset: 0x0006AB4C
		internal new ScheduleAppointment a()
		{
			DateTime.Now.Subtract(this.a().MasterAppointment.Reminder.ReminderInterval);
			DateTime dateTime = this.a().PatternStartDate;
			if (this.a().a() > dateTime)
			{
				dateTime = this.a().a();
			}
			DateTime dateTime2 = dateTime;
			switch (this.a().RecurrenceType)
			{
			case RecurrenceType.Daily:
			case RecurrenceType.Weekly:
				dateTime2 = dateTime2.AddDays((double)(7 * this.a().Interval + 1));
				break;
			case RecurrenceType.Monthly:
				dateTime2 = dateTime2.AddMonths(this.a().Interval + 1);
				break;
			case RecurrenceType.MontNth:
			case RecurrenceType.Yearly:
			case RecurrenceType.YearNth:
				dateTime2 = dateTime2.AddYears(this.a().Interval + 1);
				break;
			}
			ScheduleAppointment[] array = this.a(new DateRange(dateTime.Date, dateTime2.Date.AddDays(1.0)), true);
			DateTime t = DateTime.MaxValue;
			ScheduleAppointment result = null;
			if (array != null)
			{
				foreach (ScheduleAppointment scheduleAppointment in array)
				{
					if ((scheduleAppointment.RecurrenceState != RecurrenceState.Exception || scheduleAppointment.a() == null || !scheduleAppointment.a().Deleted) && scheduleAppointment.Reminder != null && scheduleAppointment.Reminder.Enabled && scheduleAppointment.Reminder.b())
					{
						DateTime reminderDateTime = scheduleAppointment.Reminder.GetReminderDateTime();
						if (reminderDateTime < t && reminderDateTime > dateTime)
						{
							t = reminderDateTime;
							result = scheduleAppointment;
							break;
						}
					}
				}
			}
			foreach (object obj in this.a().Exceptions)
			{
				RecurrenceException ex = (RecurrenceException)obj;
				if (!ex.Deleted)
				{
					ScheduleAppointment appointment = ex.Appointment;
					if (appointment.Reminder != null && appointment.Reminder.Enabled && appointment.Reminder.b())
					{
						DateTime reminderDateTime2 = appointment.Reminder.GetReminderDateTime();
						if (reminderDateTime2 < t && reminderDateTime2 > dateTime)
						{
							t = reminderDateTime2;
							result = appointment;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0006CBA4 File Offset: 0x0006ADA4
		internal new ScheduleAppointment a(DateTime A_1)
		{
			DateTime dateTime = base.a();
			if (A_1 < this.a.PatternStartDate)
			{
				A_1 = this.a.PatternStartDate;
			}
			if (A_1 > dateTime)
			{
				return null;
			}
			int num = (int)dateTime.Subtract(A_1).TotalDays;
			bool flag = true;
			int num2 = -1;
			ScheduleAppointment scheduleAppointment = null;
			switch (this.a.RecurrenceType)
			{
			case RecurrenceType.Daily:
				for (int i = 0; i <= num; i++)
				{
					DateTime dateTime2 = A_1.AddDays((double)i);
					if (base.c(dateTime2, dateTime) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_ = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment2 = this.a().MasterAppointment.a(a_, a_.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment2;
						break;
					}
				}
				break;
			case RecurrenceType.Weekly:
				for (int j = 0; j <= num; j++)
				{
					DateTime dateTime2 = A_1.AddDays((double)j);
					if (base.d(dateTime2, dateTime) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_2 = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment3 = this.a().MasterAppointment.a(a_2, a_2.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment3;
						break;
					}
				}
				break;
			case RecurrenceType.Monthly:
				for (int k = 0; k <= num; k++)
				{
					DateTime dateTime2 = A_1.AddDays((double)k);
					if (base.a(dateTime2, dateTime) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_3 = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment4 = this.a().MasterAppointment.a(a_3, a_3.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment4;
						break;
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
					if (base.a(dateTime2, dateTime, num2) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_4 = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment5 = this.a().MasterAppointment.a(a_4, a_4.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment5;
						break;
					}
				}
				break;
			case RecurrenceType.Yearly:
				for (int m = 0; m <= num; m++)
				{
					DateTime dateTime2 = A_1.AddDays((double)m);
					if (base.b(dateTime2, dateTime) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_5 = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment6 = this.a().MasterAppointment.a(a_5, a_5.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment6;
						break;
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
						if (dateTime2.Day == num2 && dateTime2.Month == this.a.MonthOfYear && this.a().Exceptions[dateTime2] == null)
						{
							DateTime a_6 = dateTime2.Add(this.a().StartTime);
							ScheduleAppointment scheduleAppointment7 = this.a().MasterAppointment.a(a_6, a_6.Add(this.a().Duration));
							scheduleAppointment = scheduleAppointment7;
							break;
						}
					}
				}
				break;
			}
			DateTime dateTime3 = A_1;
			if (scheduleAppointment != null)
			{
				dateTime3 = scheduleAppointment.StartTime.Date;
				if (dateTime3 == A_1)
				{
					return scheduleAppointment;
				}
			}
			foreach (object obj in this.a().Exceptions)
			{
				RecurrenceException ex = (RecurrenceException)obj;
				if (!ex.Deleted)
				{
					ScheduleAppointment appointment = ex.Appointment;
					if (appointment.StartTime.Date < dateTime3 && appointment.StartTime.Date >= A_1)
					{
						scheduleAppointment = appointment;
						dateTime3 = appointment.StartTime.Date;
						if (dateTime3 == A_1)
						{
							return scheduleAppointment;
						}
					}
				}
			}
			return scheduleAppointment;
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0006D110 File Offset: 0x0006B310
		internal new ScheduleAppointment b(DateTime A_1)
		{
			DateTime dateTime = A_1;
			A_1 = this.a.PatternStartDate;
			if (A_1 > dateTime)
			{
				return null;
			}
			int num = (int)dateTime.Subtract(A_1).TotalDays;
			bool flag = true;
			int num2 = -1;
			ScheduleAppointment scheduleAppointment = null;
			switch (this.a.RecurrenceType)
			{
			case RecurrenceType.Daily:
				for (int i = num; i >= 0; i--)
				{
					DateTime dateTime2 = A_1.AddDays((double)i);
					if (base.c(dateTime2, dateTime) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_ = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment2 = this.a().MasterAppointment.a(a_, a_.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment2;
						break;
					}
				}
				break;
			case RecurrenceType.Weekly:
				for (int j = num; j >= 0; j--)
				{
					DateTime dateTime2 = A_1.AddDays((double)j);
					if (base.d(dateTime2, dateTime) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_2 = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment3 = this.a().MasterAppointment.a(a_2, a_2.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment3;
						break;
					}
				}
				break;
			case RecurrenceType.Monthly:
				for (int k = num; k >= 0; k--)
				{
					DateTime dateTime2 = A_1.AddDays((double)k);
					if (base.a(dateTime2, dateTime) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_3 = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment4 = this.a().MasterAppointment.a(a_3, a_3.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment4;
						break;
					}
				}
				break;
			case RecurrenceType.MontNth:
				for (int l = num; l >= 0; l--)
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
					if (base.a(dateTime2, dateTime, num2) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_4 = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment5 = this.a().MasterAppointment.a(a_4, a_4.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment5;
						break;
					}
				}
				break;
			case RecurrenceType.Yearly:
				for (int m = num; m >= 0; m--)
				{
					DateTime dateTime2 = A_1.AddDays((double)m);
					if (base.b(dateTime2, dateTime) && this.a().Exceptions[dateTime2] == null)
					{
						DateTime a_5 = dateTime2.Add(this.a().StartTime);
						ScheduleAppointment scheduleAppointment6 = this.a().MasterAppointment.a(a_5, a_5.Add(this.a().Duration));
						scheduleAppointment = scheduleAppointment6;
						break;
					}
				}
				break;
			case RecurrenceType.YearNth:
				for (int n = num; n >= 0; n--)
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
						if (dateTime2.Day == num2 && dateTime2.Month == this.a.MonthOfYear && this.a().Exceptions[dateTime2] == null)
						{
							DateTime a_6 = dateTime2.Add(this.a().StartTime);
							ScheduleAppointment scheduleAppointment7 = this.a().MasterAppointment.a(a_6, a_6.Add(this.a().Duration));
							scheduleAppointment = scheduleAppointment7;
							break;
						}
					}
				}
				break;
			}
			DateTime dateTime3 = A_1;
			if (scheduleAppointment != null)
			{
				dateTime3 = scheduleAppointment.StartTime.Date;
				if (dateTime3 == A_1)
				{
					return scheduleAppointment;
				}
			}
			foreach (object obj in this.a().Exceptions)
			{
				RecurrenceException ex = (RecurrenceException)obj;
				if (!ex.Deleted)
				{
					ScheduleAppointment appointment = ex.Appointment;
					if (appointment.StartTime.Date > dateTime3 && appointment.StartTime.Date <= A_1)
					{
						scheduleAppointment = appointment;
						dateTime3 = appointment.StartTime.Date;
						if (dateTime3 == A_1)
						{
							return scheduleAppointment;
						}
					}
				}
			}
			return scheduleAppointment;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0006D664 File Offset: 0x0006B864
		internal new ScheduleAppointment[] a(DateRange A_1)
		{
			ScheduleAppointment[] array = this.a(A_1, true);
			if (array == null)
			{
				return new ScheduleAppointment[0];
			}
			return array;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0006D688 File Offset: 0x0006B888
		internal new ScheduleAppointment[] a(DateRange A_1, bool A_2)
		{
			DateTime dateTime = base.a();
			RecurrenceExceptionCollection recurrenceExceptionCollection = null;
			ArrayList arrayList = null;
			if (A_2)
			{
				recurrenceExceptionCollection = this.a().Exceptions.a(A_1);
			}
			if (dateTime < A_1.Start || A_1.End <= this.a().PatternStartDate)
			{
				if (recurrenceExceptionCollection == null || recurrenceExceptionCollection.Count <= 0)
				{
					return null;
				}
				arrayList = new ArrayList();
			}
			else
			{
				if (A_1.Start.Add(this.a().StartTime).Date != A_1.Start.Add(this.a().EndTime).Date)
				{
					A_1.Start = A_1.Start.Subtract(this.a().Duration).Date;
					if (A_1.Start < this.a().PatternStartDate)
					{
						A_1.Start = this.a().PatternStartDate;
					}
					if (A_1.End <= DateTime.MaxValue.Subtract(this.a.Duration).AddDays(-1.0))
					{
						A_1.End = A_1.End.Date.Add(this.a.Duration).Date.AddDays(1.0);
					}
					if (A_1.End > dateTime)
					{
						A_1.End = dateTime;
						if (A_1.Start.TimeOfDay == TimeSpan.Zero)
						{
							A_1.End = A_1.End.AddDays(1.0);
						}
					}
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
					arrayList = this.f(A_1.Start.Date, dateTime, num2, A_2);
					break;
				case RecurrenceType.Weekly:
					arrayList = this.e(A_1.Start.Date, dateTime, num2, A_2);
					break;
				case RecurrenceType.Monthly:
					arrayList = this.d(A_1.Start.Date, dateTime, num2, A_2);
					break;
				case RecurrenceType.MontNth:
					arrayList = this.c(A_1.Start.Date, dateTime, num2, A_2);
					break;
				case RecurrenceType.Yearly:
					arrayList = this.a(A_1.Start.Date, dateTime, num2, A_2);
					break;
				case RecurrenceType.YearNth:
					arrayList = this.b(A_1.Start.Date, dateTime, num2, A_2);
					break;
				}
			}
			if (recurrenceExceptionCollection != null && recurrenceExceptionCollection.Count > 0)
			{
				foreach (object obj in recurrenceExceptionCollection)
				{
					RecurrenceException ex = (RecurrenceException)obj;
					if (!ex.Deleted)
					{
						arrayList.Add(ex.Appointment);
					}
				}
			}
			if (arrayList.Count > 0)
			{
				ScheduleAppointment[] array = new ScheduleAppointment[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)arrayList[i];
					scheduleAppointment.a(this.a().MasterAppointment);
					array.SetValue(scheduleAppointment, i);
				}
				return array;
			}
			return null;
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0006DA70 File Offset: 0x0006BC70
		internal new ArrayList a(DateTime A_1, DateTime A_2, int A_3, bool A_4)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime dateTime = A_1.AddDays((double)i);
				if (base.b(dateTime, A_2) && this.a().Exceptions[dateTime] == null)
				{
					ScheduleAppointment value = this.a().MasterAppointment.a(dateTime.Add(this.a().StartTime), dateTime.Add(this.a().EndTime));
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0006DAF8 File Offset: 0x0006BCF8
		internal new ArrayList b(DateTime A_1, DateTime A_2, int A_3, bool A_4)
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
					if (dateTime.Day == num && dateTime.Month == this.a().MonthOfYear && this.a().Exceptions[dateTime] == null)
					{
						ScheduleAppointment value = this.a().MasterAppointment.a(dateTime.Add(this.a().StartTime), dateTime.Add(this.a().EndTime));
						arrayList.Add(value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0006DC18 File Offset: 0x0006BE18
		internal ArrayList c(DateTime A_1, DateTime A_2, int A_3, bool A_4)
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
					if (base.a(dateTime, A_2, a_) && this.a().Exceptions[dateTime] == null)
					{
						ScheduleAppointment value = this.a().MasterAppointment.a(dateTime.Add(this.a().StartTime), dateTime.Add(this.a().EndTime));
						arrayList.Add(value);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0006DD14 File Offset: 0x0006BF14
		internal ArrayList d(DateTime A_1, DateTime A_2, int A_3, bool A_4)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime dateTime = A_1.AddDays((double)i);
				if (base.a(dateTime, A_2) && this.a().Exceptions[dateTime] == null)
				{
					ScheduleAppointment value = this.a().MasterAppointment.a(dateTime.Add(this.a().StartTime), dateTime.Add(this.a().EndTime));
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0006DD9C File Offset: 0x0006BF9C
		internal ArrayList e(DateTime A_1, DateTime A_2, int A_3, bool A_4)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime dateTime = A_1.AddDays((double)i);
				if (base.d(dateTime, A_2) && this.a().Exceptions[dateTime] == null)
				{
					DateTime a_ = dateTime.Add(this.a().StartTime);
					ScheduleAppointment value = this.a().MasterAppointment.a(a_, a_.Add(this.a().Duration));
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0006DE28 File Offset: 0x0006C028
		internal ArrayList f(DateTime A_1, DateTime A_2, int A_3, bool A_4)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < A_3; i++)
			{
				DateTime dateTime = A_1.AddDays((double)i);
				if (base.c(dateTime, A_2) && this.a().Exceptions[dateTime] == null)
				{
					ScheduleAppointment value = this.a().MasterAppointment.a(dateTime.Add(this.a().StartTime), dateTime.Add(this.a().EndTime));
					arrayList.Add(value);
				}
			}
			return arrayList;
		}
	}
}
