using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000C5 RID: 197
	public class AppointmentChangeCancelEventArgs : EventArgs
	{
		// Token: 0x06000E4E RID: 3662 RVA: 0x0006B1FA File Offset: 0x000693FA
		internal AppointmentChangeCancelEventArgs(ScheduleAppointment app, AppointmentChange propertyChanged, object newValue)
		{
			this.a = app;
			this.a = propertyChanged;
			this.a = newValue;
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0006B217 File Offset: 0x00069417
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x0006B21F File Offset: 0x0006941F
		public object ProposedValue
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

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0006B228 File Offset: 0x00069428
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x0006B230 File Offset: 0x00069430
		public AppointmentChange PropertyChanged
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0006B238 File Offset: 0x00069438
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x0006B240 File Offset: 0x00069440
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

		// Token: 0x04000711 RID: 1809
		private object a;

		// Token: 0x04000712 RID: 1810
		private ScheduleAppointment a;

		// Token: 0x04000713 RID: 1811
		private AppointmentChange a;

		// Token: 0x04000714 RID: 1812
		private bool a;
	}
}
