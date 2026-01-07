using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200004C RID: 76
	public class AppointmentChangeEventArgs : EventArgs
	{
		// Token: 0x0600093C RID: 2364 RVA: 0x000482A3 File Offset: 0x000464A3
		internal AppointmentChangeEventArgs(ScheduleAppointment app, AppointmentChange propertyChanged)
		{
			this.a = app;
			this.a = propertyChanged;
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x000482B9 File Offset: 0x000464B9
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x000482C1 File Offset: 0x000464C1
		public AppointmentChange PropertyChanged
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040003EF RID: 1007
		private ScheduleAppointment a;

		// Token: 0x040003F0 RID: 1008
		private AppointmentChange a;
	}
}
