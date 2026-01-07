using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000C2 RID: 194
	public class AppointmentDragEventArgs : EventArgs
	{
		// Token: 0x06000E3F RID: 3647 RVA: 0x0006B13C File Offset: 0x0006933C
		internal AppointmentDragEventArgs(ScheduleAppointment app, AppointmentDragType dragType)
		{
			this.a = app;
			this.a = dragType;
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0006B152 File Offset: 0x00069352
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0006B15A File Offset: 0x0006935A
		public AppointmentDragType DragType
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0006B162 File Offset: 0x00069362
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x0006B16A File Offset: 0x0006936A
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

		// Token: 0x04000708 RID: 1800
		private ScheduleAppointment a;

		// Token: 0x04000709 RID: 1801
		private AppointmentDragType a;

		// Token: 0x0400070A RID: 1802
		private bool a;
	}
}
