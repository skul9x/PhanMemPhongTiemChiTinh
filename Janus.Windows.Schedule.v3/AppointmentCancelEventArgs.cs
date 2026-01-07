using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000C6 RID: 198
	public class AppointmentCancelEventArgs : EventArgs
	{
		// Token: 0x06000E55 RID: 3669 RVA: 0x0006B249 File Offset: 0x00069449
		internal AppointmentCancelEventArgs(ScheduleAppointment app)
		{
			this.a = app;
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0006B258 File Offset: 0x00069458
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x0006B260 File Offset: 0x00069460
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x0006B268 File Offset: 0x00069468
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000715 RID: 1813
		internal ScheduleAppointment a;

		// Token: 0x04000716 RID: 1814
		private bool a;
	}
}
