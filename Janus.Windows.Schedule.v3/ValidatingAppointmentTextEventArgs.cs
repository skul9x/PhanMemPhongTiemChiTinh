using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000BB RID: 187
	public class ValidatingAppointmentTextEventArgs : EventArgs
	{
		// Token: 0x06000E19 RID: 3609 RVA: 0x0006AC1D File Offset: 0x00068E1D
		internal ValidatingAppointmentTextEventArgs(ScheduleAppointment app, string newValue)
		{
			this.a = app;
			this.a = newValue;
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0006AC43 File Offset: 0x00068E43
		public string ProposedValue
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x0006AC4B File Offset: 0x00068E4B
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x0006AC53 File Offset: 0x00068E53
		// (set) Token: 0x06000E1D RID: 3613 RVA: 0x0006AC5B File Offset: 0x00068E5B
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

		// Token: 0x040006F8 RID: 1784
		private string a = global::a.a("");

		// Token: 0x040006F9 RID: 1785
		private ScheduleAppointment a;

		// Token: 0x040006FA RID: 1786
		private bool a;
	}
}
