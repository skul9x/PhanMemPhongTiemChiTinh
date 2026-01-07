using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000041 RID: 65
	internal interface JNSL
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060008BA RID: 2234
		Schedule Schedule { get; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060008BB RID: 2235
		DateTime MinDate { get; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060008BC RID: 2236
		ScheduleDayOfWeek FirstDayOfWeek { get; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060008BD RID: 2237
		ScheduleDayOfWeek WorkWeek { get; }

		// Token: 0x060008BE RID: 2238
		void InvalidateHour();
	}
}
