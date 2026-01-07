using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000070 RID: 112
	public class AppointmentDragHelper
	{
		// Token: 0x06000A9F RID: 2719 RVA: 0x0005212F File Offset: 0x0005032F
		public AppointmentDragHelper(ScheduleAppointment app)
		{
			this.Appointment = app;
		}

		// Token: 0x04000510 RID: 1296
		public ScheduleAppointment Appointment;
	}
}
