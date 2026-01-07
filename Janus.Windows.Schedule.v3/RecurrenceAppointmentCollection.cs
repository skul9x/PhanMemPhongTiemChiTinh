using System;
using System.Collections;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200004F RID: 79
	public class RecurrenceAppointmentCollection : CollectionBase
	{
		// Token: 0x06000945 RID: 2373 RVA: 0x000483FB File Offset: 0x000465FB
		internal RecurrenceAppointmentCollection(Schedule schedule)
		{
			this.a = schedule;
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0004840A File Offset: 0x0004660A
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x00048412 File Offset: 0x00046612
		internal void a(ScheduleAppointment A_1)
		{
			if (A_1.RecurrencePattern == null)
			{
				base.List.Remove(A_1);
			}
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00048428 File Offset: 0x00046628
		internal void b(ScheduleAppointment A_1)
		{
			if (A_1.RecurrencePattern != null)
			{
				base.List.Add(A_1);
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00048440 File Offset: 0x00046640
		internal void a()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				ScheduleAppointment a_ = (ScheduleAppointment)base.List[i];
				this.a(a_);
				i--;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00048480 File Offset: 0x00046680
		public bool Contains(ScheduleAppointment appointment)
		{
			return base.List.Contains(appointment);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00048490 File Offset: 0x00046690
		internal ScheduleAppointment a(Guid A_1)
		{
			foreach (object obj in this)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (scheduleAppointment.RecurrencePattern.a().Equals(A_1))
				{
					return scheduleAppointment;
				}
			}
			return null;
		}

		// Token: 0x170001E3 RID: 483
		public ScheduleAppointment this[int index]
		{
			get
			{
				return (ScheduleAppointment)base.List[index];
			}
		}

		// Token: 0x040003F1 RID: 1009
		private Schedule a;
	}
}
