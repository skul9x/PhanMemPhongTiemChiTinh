using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000064 RID: 100
	[Flags]
	public enum ThemedArea
	{
		// Token: 0x040004C2 RID: 1218
		None = 0,
		// Token: 0x040004C3 RID: 1219
		ScrollBars = 1,
		// Token: 0x040004C4 RID: 1220
		Headers = 2,
		// Token: 0x040004C5 RID: 1221
		TimeNavigator = 4,
		// Token: 0x040004C6 RID: 1222
		AllDayArea = 8,
		// Token: 0x040004C7 RID: 1223
		GridLine = 16,
		// Token: 0x040004C8 RID: 1224
		ControlBorder = 32,
		// Token: 0x040004C9 RID: 1225
		AppointmetsOutLine = 64,
		// Token: 0x040004CA RID: 1226
		All = 255
	}
}
