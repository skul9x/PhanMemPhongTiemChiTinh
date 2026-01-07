using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000BC RID: 188
	public class QueryHourRangeEventArgs : EventArgs
	{
		// Token: 0x06000E1E RID: 3614 RVA: 0x0006AC64 File Offset: 0x00068E64
		internal QueryHourRangeEventArgs(ScheduleHourRangeCollection hourRanges, DateTime date, ScheduleAppointmentOwner owner)
		{
			this.a = hourRanges;
			this.a = date;
			this.a = owner;
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x0006AC81 File Offset: 0x00068E81
		public DateTime Date
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x0006AC89 File Offset: 0x00068E89
		public ScheduleAppointmentOwner Owner
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x0006AC91 File Offset: 0x00068E91
		public ScheduleHourRangeCollection HourRanges
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x040006FB RID: 1787
		private DateTime a;

		// Token: 0x040006FC RID: 1788
		private ScheduleAppointmentOwner a;

		// Token: 0x040006FD RID: 1789
		private ScheduleHourRangeCollection a;
	}
}
