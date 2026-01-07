using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000C3 RID: 195
	public class AppointmentCopiedCancelEventArgs : AppointmentCopiedEventArgs
	{
		// Token: 0x06000E44 RID: 3652 RVA: 0x0006B173 File Offset: 0x00069373
		internal AppointmentCopiedCancelEventArgs(ScheduleAppointment sourceApp, ScheduleAppointment copyApp) : base(sourceApp, copyApp)
		{
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0006B17D File Offset: 0x0006937D
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x0006B185 File Offset: 0x00069385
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

		// Token: 0x0400070B RID: 1803
		private bool a;
	}
}
