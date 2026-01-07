using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000050 RID: 80
	public class RecurrencePattern : RecurrencePatternBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x0600094D RID: 2381 RVA: 0x00048514 File Offset: 0x00046714
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.a(info);
			this.a = (Guid)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓍ"), typeof(Guid), Guid.Empty);
			this.a = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛᒭᓒᓜᓖᓒᓜᓜᒽᓒᓖᓎ"), typeof(DateTime), DateTime.MinValue);
			this.a = info[global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗᓜ")];
			if (!this.b)
			{
				this.a();
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x000485AA File Offset: 0x000467AA
		internal new void a()
		{
			if (this.a != null)
			{
				if (this.a == null)
				{
					this.a = new RecurrenceExceptionCollection(this);
				}
				this.a.DeserializeObject(this.a);
				this.a = null;
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x000485E0 File Offset: 0x000467E0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			base.a(info);
			if (this.a != DateTime.MinValue)
			{
				info.AddValue(global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛᒭᓒᓜᓖᓒᓜᓜᒽᓒᓖᓎ"), this.a);
			}
			if (!this.a.Equals(Guid.Empty))
			{
				info.AddValue(global::a.a("ᒲᓍ"), this.a);
			}
			if (this.a && this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗᓜ"), this.a);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x0004867A File Offset: 0x0004687A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00048680 File Offset: 0x00046880
		public RecurrencePattern()
		{
			this.a = new RecurrenceExceptionCollection(this);
			this.a = Guid.NewGuid();
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000486D2 File Offset: 0x000468D2
		internal RecurrencePattern(Guid id)
		{
			this.a = id;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0004870C File Offset: 0x0004690C
		internal new RecurrencePattern a(ScheduleAppointment A_1)
		{
			RecurrencePattern recurrencePattern = new RecurrencePattern();
			this.a = true;
			recurrencePattern.a = A_1;
			recurrencePattern.DailyRecurrenceMode = base.DailyRecurrenceMode;
			recurrencePattern.DayOfMonth = base.DayOfMonth;
			recurrencePattern.DayOfWeek = base.DayOfWeek;
			recurrencePattern.Duration = base.Duration;
			recurrencePattern.EndTime = base.EndTime;
			recurrencePattern.Interval = base.Interval;
			recurrencePattern.MonthOfYear = base.MonthOfYear;
			recurrencePattern.OccurrenceInMonth = base.OccurrenceInMonth;
			recurrencePattern.Occurrences = base.Occurrences;
			recurrencePattern.PatternEndDate = base.PatternEndDate;
			recurrencePattern.PatternStartDate = base.PatternStartDate;
			recurrencePattern.RecurrenceEndMode = base.RecurrenceEndMode;
			recurrencePattern.RecurrenceType = base.RecurrenceType;
			recurrencePattern.a = this.a;
			recurrencePattern.StartTime = base.StartTime;
			if (this.a.Count > 0)
			{
				foreach (object obj in this.a)
				{
					RecurrenceException ex = (RecurrenceException)obj;
					RecurrenceException ex2 = new RecurrenceException(A_1, recurrencePattern, ex.OriginalDate);
					ex2.Deleted = ex.Deleted;
					recurrencePattern.a.a(ex2);
				}
			}
			this.a = false;
			return recurrencePattern;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00048868 File Offset: 0x00046A68
		internal new Guid a()
		{
			return this.a;
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00048870 File Offset: 0x00046A70
		public Schedule Schedule
		{
			get
			{
				if (this.MasterAppointment != null)
				{
					return this.MasterAppointment.Schedule;
				}
				return null;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00048887 File Offset: 0x00046A87
		public RecurrenceExceptionCollection Exceptions
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0004888F File Offset: 0x00046A8F
		public ScheduleAppointment MasterAppointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00048898 File Offset: 0x00046A98
		public DateTime GetFirstOccurrenceDate()
		{
			JNSAO jnsao = new JNSAO(this);
			return jnsao.a(base.PatternStartDate);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000488B8 File Offset: 0x00046AB8
		public ScheduleAppointment[] GetOccurrence(DateTime date)
		{
			DateRange range = new DateRange(date.Date, date.Date.AddDays(1.0));
			return this.GetOccurrences(range);
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x000488F4 File Offset: 0x00046AF4
		public ScheduleAppointment[] GetOccurrences(DateRange range)
		{
			JNSAO jnsao = new JNSAO(this);
			ScheduleAppointment[] array = jnsao.a(range);
			if (array.Length > 0 && (range.Start.TimeOfDay != TimeSpan.Zero || range.End.TimeOfDay != TimeSpan.Zero))
			{
				ArrayList arrayList = new ArrayList();
				foreach (ScheduleAppointment scheduleAppointment in array)
				{
					if (scheduleAppointment.StartTime < range.Start)
					{
						if (scheduleAppointment.EndTime >= range.Start)
						{
							arrayList.Add(scheduleAppointment);
						}
					}
					else if (scheduleAppointment.StartTime < range.End)
					{
						arrayList.Add(scheduleAppointment);
					}
				}
				array = new ScheduleAppointment[arrayList.Count];
				for (int j = 0; j < arrayList.Count; j++)
				{
					ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)arrayList[j];
					array[j] = scheduleAppointment2;
				}
			}
			return array;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x000489FC File Offset: 0x00046BFC
		public ScheduleAppointment FindNextOccurrence(DateTime date)
		{
			JNSAO jnsao = new JNSAO(this);
			return jnsao.a(date);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00048A1C File Offset: 0x00046C1C
		public ScheduleAppointment FindPreviousOccurrence(DateTime date)
		{
			JNSAO jnsao = new JNSAO(this);
			return jnsao.b(date);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00048A3C File Offset: 0x00046C3C
		internal override void InvalidateOwner()
		{
			if (!this.a)
			{
				this.Exceptions.Clear();
				if (this.Schedule != null && this.MasterAppointment != null)
				{
					JNSAO jnsao = new JNSAO(this);
					DateTime d = jnsao.a(this.MasterAppointment.StartTime.Date);
					if (this.MasterAppointment.StartTime.Date != d)
					{
						this.MasterAppointment.Move(d.Add(base.StartTime), d.Add(base.EndTime));
					}
					this.MasterAppointment.a(AppointmentChange.RecurrencePattern);
					this.Schedule.a(this.MasterAppointment, true);
				}
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00048AF1 File Offset: 0x00046CF1
		internal new DateTime a()
		{
			if (this.b != DateTime.MinValue)
			{
				return this.b;
			}
			return this.a;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00048B12 File Offset: 0x00046D12
		internal new void a(DateTime A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.Schedule != null)
				{
					this.Schedule.g(this.MasterAppointment);
				}
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00048B44 File Offset: 0x00046D44
		internal new string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, true);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x040003F2 RID: 1010
		internal new bool a = true;

		// Token: 0x040003F3 RID: 1011
		internal bool b;

		// Token: 0x040003F4 RID: 1012
		private new PropertyValue a;

		// Token: 0x040003F5 RID: 1013
		private new Guid a = Guid.Empty;

		// Token: 0x040003F6 RID: 1014
		private new RecurrenceExceptionCollection a;

		// Token: 0x040003F7 RID: 1015
		internal new ScheduleAppointment a;

		// Token: 0x040003F8 RID: 1016
		private new DateTime a = DateTime.MinValue;

		// Token: 0x040003F9 RID: 1017
		internal DateTime b = DateTime.MinValue;
	}
}
