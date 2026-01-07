using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200006E RID: 110
	internal interface JNSN
	{
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000951 RID: 2385
		TimeLine TimeLine { get; }

		// Token: 0x06000952 RID: 2386
		void InvalidateWorkingTime();

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000953 RID: 2387
		DayOfWeek FirstDayOfWeek { get; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000954 RID: 2388
		DayOfWeek WorkWeek { get; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000955 RID: 2389
		DateTime MinDate { get; }
	}
}
