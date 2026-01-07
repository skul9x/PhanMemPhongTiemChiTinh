using System;
using System.Collections;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000002 RID: 2
	public class ScheduleSelectedAppointments : ICollection, IEnumerable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		internal ScheduleSelectedAppointments(Schedule schedule)
		{
			this.a = new ArrayList();
			this.a = schedule;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020EA File Offset: 0x000002EA
		public bool Contains(ScheduleAppointment appointment)
		{
			return this.a.Contains(appointment);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F8 File Offset: 0x000002F8
		public void Clear()
		{
			if (this.a.Count > 0)
			{
				foreach (object obj in this.a)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
					scheduleAppointment.d = false;
				}
				this.a.Clear();
				this.b();
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002170 File Offset: 0x00000370
		internal void a()
		{
			if (this.a.Count > 0)
			{
				foreach (object obj in this.a)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
					scheduleAppointment.d = false;
				}
				this.a.Clear();
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021E4 File Offset: 0x000003E4
		private void b()
		{
			this.a.a(null, null, EditType.None);
			this.a.aP();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021FF File Offset: 0x000003FF
		public void Remove(ScheduleAppointment appointment)
		{
			if (this.a.Contains(appointment))
			{
				appointment.d = false;
				this.a.Remove(appointment);
				this.b();
			}
		}

		// Token: 0x17000001 RID: 1
		public ScheduleAppointment this[int index]
		{
			get
			{
				return (ScheduleAppointment)this.a[index];
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000223C File Offset: 0x0000043C
		public void Add(ScheduleAppointment appointment)
		{
			if (!this.a.Contains(appointment) && (this.a.Appointments.Contains(appointment) || appointment.IsRecurring))
			{
				appointment.d = true;
				this.a.Add(appointment);
				this.b();
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000228C File Offset: 0x0000048C
		public void Replace(int oldIndex, ScheduleAppointment newApp)
		{
			this.a[oldIndex] = newApp;
			newApp.d = true;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000022A2 File Offset: 0x000004A2
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000022AF File Offset: 0x000004AF
		public object SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022BC File Offset: 0x000004BC
		public void CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022CB File Offset: 0x000004CB
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000022D8 File Offset: 0x000004D8
		public bool IsReadOnly
		{
			get
			{
				return this.a.IsReadOnly;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000022E5 File Offset: 0x000004E5
		public bool IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x04000001 RID: 1
		private ArrayList a;

		// Token: 0x04000002 RID: 2
		internal Schedule a;
	}
}
