using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000CB RID: 203
	public class AddAppointmentEventArgs : EventArgs
	{
		// Token: 0x06000E7D RID: 3709 RVA: 0x0006B7FA File Offset: 0x000699FA
		internal AddAppointmentEventArgs(ScheduleAppointment app, AddAction addAction)
		{
			this.a = app;
			this.a = addAction;
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x0006B810 File Offset: 0x00069A10
		public AddAction AddAction
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x0006B818 File Offset: 0x00069A18
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x0006B820 File Offset: 0x00069A20
		// (set) Token: 0x06000E81 RID: 3713 RVA: 0x0006B828 File Offset: 0x00069A28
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

		// Token: 0x0400071E RID: 1822
		private AddAction a;

		// Token: 0x0400071F RID: 1823
		private ScheduleAppointment a;

		// Token: 0x04000720 RID: 1824
		private bool a;
	}
}
