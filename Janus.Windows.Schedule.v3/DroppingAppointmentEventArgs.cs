using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000C4 RID: 196
	public class DroppingAppointmentEventArgs : EventArgs
	{
		// Token: 0x06000E47 RID: 3655 RVA: 0x0006B18E File Offset: 0x0006938E
		internal DroppingAppointmentEventArgs(ScheduleAppointment app, DateTime newStart, DateTime newEnd, object newOwner)
		{
			this.a = app;
			this.b = newEnd;
			this.a = newStart;
			this.a = newOwner;
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0006B1C9 File Offset: 0x000693C9
		public DateTime ProposedStartTime
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0006B1D1 File Offset: 0x000693D1
		public DateTime ProposedEndTime
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x0006B1D9 File Offset: 0x000693D9
		public object ProposedOwner
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0006B1E1 File Offset: 0x000693E1
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x0006B1E9 File Offset: 0x000693E9
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x0006B1F1 File Offset: 0x000693F1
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

		// Token: 0x0400070C RID: 1804
		private DateTime a = DateTime.MinValue;

		// Token: 0x0400070D RID: 1805
		private DateTime b = DateTime.MinValue;

		// Token: 0x0400070E RID: 1806
		private object a;

		// Token: 0x0400070F RID: 1807
		private ScheduleAppointment a;

		// Token: 0x04000710 RID: 1808
		private bool a;
	}
}
