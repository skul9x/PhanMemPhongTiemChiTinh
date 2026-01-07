using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000014 RID: 20
	public class WorkingHoursSchema : IJanusXmlLayoutsSupport
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00032ED6 File Offset: 0x000310D6
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00032ED9 File Offset: 0x000310D9
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00032EDC File Offset: 0x000310DC
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00032EE0 File Offset: 0x000310E0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			PropertyValue propertyValue = info[global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᓜᒻᓊᓗᓐᓎ")];
			this.a = new ScheduleHourRangeCollection(this.a);
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			PropertyValue propertyValue2 = info[global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗᓜ")];
			this.a = new WorkingHourExceptionCollection(this.a);
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a);
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00032F50 File Offset: 0x00031150
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᓜᒻᓊᓗᓐᓎ"), this.a);
			}
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗᓜ"), this.a);
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00032FA5 File Offset: 0x000311A5
		internal WorkingHoursSchema(JNSL owner)
		{
			this.a = owner;
			this.a = new ScheduleHourRangeCollection(this.a);
			this.a = new WorkingHourExceptionCollection(this.a);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00032FD6 File Offset: 0x000311D6
		internal WorkingHoursSchema(JNSL owner, ScheduleHourRangeCollection hourRangeCollection)
		{
			this.a = owner;
			this.a = hourRangeCollection;
			this.a = new WorkingHourExceptionCollection(this.a);
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00032FFD File Offset: 0x000311FD
		public Schedule Schedule
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Schedule;
				}
				return null;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00033014 File Offset: 0x00031214
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
		[Description("Represents the collection of ScheduleHourRange objects used to format the background of the Schedule control.")]
		public ScheduleHourRangeCollection WorkingHoursRange
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0003301C File Offset: 0x0003121C
		[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
		[Description("Represents the collection of ScheduleExceptionDay objects that will follow a different working time.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public WorkingHourExceptionCollection Exceptions
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00033024 File Offset: 0x00031224
		internal void a(DateRange A_1, ScheduleHourRangeCollection A_2)
		{
			foreach (object obj in this.a)
			{
				WorkingHourException ex = (WorkingHourException)obj;
				if (ex.DateRange.Start < A_1.End && ex.DateRange.End > A_1.Start && JNSW.a(A_1, ex.HourRange.DayOfWeek, ex.HourRange))
				{
					A_2.Add(ex.HourRange);
				}
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000330D8 File Offset: 0x000312D8
		internal ScheduleHourRange a(DateRange A_1)
		{
			foreach (object obj in this.a)
			{
				WorkingHourException ex = (WorkingHourException)obj;
				if (ex.DateRange.Start < A_1.End && ex.DateRange.End > A_1.Start && JNSW.a(A_1, ex.HourRange.DayOfWeek, ex.HourRange))
				{
					return ex.HourRange;
				}
			}
			foreach (object obj2 in this.WorkingHoursRange)
			{
				ScheduleHourRange scheduleHourRange = (ScheduleHourRange)obj2;
				if (scheduleHourRange.RecurrencePattern != null)
				{
					ScheduleHourRange[] occurrences = scheduleHourRange.RecurrencePattern.GetOccurrences(A_1);
					if (occurrences.Length > 0)
					{
						return occurrences[0];
					}
				}
				else if (JNSW.a(A_1, scheduleHourRange.DayOfWeek, scheduleHourRange))
				{
					return scheduleHourRange;
				}
			}
			return null;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00033210 File Offset: 0x00031410
		internal ScheduleHourRangeCollection a(DateRange A_1)
		{
			ScheduleHourRangeCollection scheduleHourRangeCollection = new ScheduleHourRangeCollection(null);
			this.a(A_1, scheduleHourRangeCollection);
			foreach (object obj in this.WorkingHoursRange)
			{
				ScheduleHourRange scheduleHourRange = (ScheduleHourRange)obj;
				if (scheduleHourRange.RecurrencePattern != null)
				{
					scheduleHourRangeCollection.AddRange(scheduleHourRange.RecurrencePattern.GetOccurrences(A_1));
				}
				else if (JNSW.a(A_1, scheduleHourRange.DayOfWeek, scheduleHourRange))
				{
					scheduleHourRangeCollection.Add(scheduleHourRange);
				}
			}
			return scheduleHourRangeCollection;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000332A4 File Offset: 0x000314A4
		internal ScheduleHourRangeCollection a(DateRange A_1, WorkingHoursSchema A_2)
		{
			ScheduleHourRangeCollection scheduleHourRangeCollection = new ScheduleHourRangeCollection(null);
			A_2.a(A_1, scheduleHourRangeCollection);
			this.a(A_1, scheduleHourRangeCollection);
			foreach (object obj in A_2.WorkingHoursRange)
			{
				ScheduleHourRange scheduleHourRange = (ScheduleHourRange)obj;
				if (scheduleHourRange.RecurrencePattern != null)
				{
					scheduleHourRangeCollection.AddRange(scheduleHourRange.RecurrencePattern.GetOccurrences(A_1));
				}
				else if (JNSW.a(A_1, scheduleHourRange.DayOfWeek, scheduleHourRange))
				{
					scheduleHourRangeCollection.Add(scheduleHourRange);
				}
			}
			foreach (object obj2 in this.WorkingHoursRange)
			{
				ScheduleHourRange scheduleHourRange2 = (ScheduleHourRange)obj2;
				if (scheduleHourRange2.RecurrencePattern != null)
				{
					scheduleHourRangeCollection.AddRange(scheduleHourRange2.RecurrencePattern.GetOccurrences(A_1));
				}
				else if (JNSW.a(A_1, scheduleHourRange2.DayOfWeek, scheduleHourRange2))
				{
					scheduleHourRangeCollection.Add(scheduleHourRange2);
				}
			}
			return scheduleHourRangeCollection;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000333C0 File Offset: 0x000315C0
		internal void a()
		{
			this.a.Clear();
			this.a.Clear();
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000333D8 File Offset: 0x000315D8
		internal bool a()
		{
			return this.a.Count > 0 || this.a.Count > 0;
		}

		// Token: 0x04000200 RID: 512
		private JNSL a;

		// Token: 0x04000201 RID: 513
		private ScheduleHourRangeCollection a;

		// Token: 0x04000202 RID: 514
		private WorkingHourExceptionCollection a;
	}
}
