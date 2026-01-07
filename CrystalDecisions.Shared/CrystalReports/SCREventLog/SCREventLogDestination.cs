using System;

namespace CrystalDecisions.CrystalReports.SCREventLog
{
	// Token: 0x0200014F RID: 335
	public enum SCREventLogDestination
	{
		// Token: 0x04000E77 RID: 3703
		SCR_ELD_NONE,
		// Token: 0x04000E78 RID: 3704
		SCR_ELD_EVENTLOG,
		// Token: 0x04000E79 RID: 3705
		SCR_ELD_FILE,
		// Token: 0x04000E7A RID: 3706
		SCR_ELD_REMOTE = 4,
		// Token: 0x04000E7B RID: 3707
		SCR_ELD_EXCEPT = 8,
		// Token: 0x04000E7C RID: 3708
		SCR_ELD_UI = 16
	}
}
