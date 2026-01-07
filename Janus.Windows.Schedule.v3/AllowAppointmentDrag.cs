using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200009C RID: 156
	[Flags]
	public enum AllowAppointmentDrag
	{
		// Token: 0x04000681 RID: 1665
		None = 0,
		// Token: 0x04000682 RID: 1666
		Move = 1,
		// Token: 0x04000683 RID: 1667
		Resize = 2,
		// Token: 0x04000684 RID: 1668
		OwnerChange = 4,
		// Token: 0x04000685 RID: 1669
		Copy = 8,
		// Token: 0x04000686 RID: 1670
		All = 15
	}
}
