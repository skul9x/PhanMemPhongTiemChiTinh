using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200004A RID: 74
	public class AppointmentEventArgs : EventArgs
	{
		// Token: 0x0600093A RID: 2362 RVA: 0x0004828C File Offset: 0x0004648C
		public AppointmentEventArgs(ScheduleAppointment app)
		{
			this.a = app;
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0004829B File Offset: 0x0004649B
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040003E9 RID: 1001
		private ScheduleAppointment a;
	}
}
