using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000021 RID: 33
	[Flags]
	public enum OwnerDrawnArea
	{
		// Token: 0x040002A3 RID: 675
		None = 0,
		// Token: 0x040002A4 RID: 676
		AllDayArea = 1,
		// Token: 0x040002A5 RID: 677
		Appointments = 2,
		// Token: 0x040002A6 RID: 678
		ControlBackground = 4,
		// Token: 0x040002A7 RID: 679
		DateHeader = 8,
		// Token: 0x040002A8 RID: 680
		DayViewRow = 16,
		// Token: 0x040002A9 RID: 681
		MonthViewDay = 32,
		// Token: 0x040002AA RID: 682
		OwnerHeader = 64,
		// Token: 0x040002AB RID: 683
		OwnerListItem = 128,
		// Token: 0x040002AC RID: 684
		ScrollDayButton = 256,
		// Token: 0x040002AD RID: 685
		TimeNavigator = 512,
		// Token: 0x040002AE RID: 686
		WeekViewDay = 1024,
		// Token: 0x040002AF RID: 687
		WeekHeader = 2048,
		// Token: 0x040002B0 RID: 688
		All = 4095
	}
}
