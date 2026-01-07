using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000C0 RID: 192
	public class RemovingRecurrentAppointmentEventArgs : EventArgs
	{
		// Token: 0x06000E36 RID: 3638 RVA: 0x0006B0DD File Offset: 0x000692DD
		internal RemovingRecurrentAppointmentEventArgs(ScheduleAppointment app)
		{
			this.a = app;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x0006B0EC File Offset: 0x000692EC
		public ScheduleAppointment RecurrentAppointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0006B0F4 File Offset: 0x000692F4
		// (set) Token: 0x06000E39 RID: 3641 RVA: 0x0006B0FC File Offset: 0x000692FC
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

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x0006B105 File Offset: 0x00069305
		// (set) Token: 0x06000E3B RID: 3643 RVA: 0x0006B10D File Offset: 0x0006930D
		public bool DeleteTheSeries
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x04000703 RID: 1795
		private ScheduleAppointment a;

		// Token: 0x04000704 RID: 1796
		private bool a;

		// Token: 0x04000705 RID: 1797
		private bool b;
	}
}
