using System;

namespace CrystalDecisions.CrystalReports.SCREventLog
{
	// Token: 0x0200014E RID: 334
	public enum SCRJobStatus
	{
		// Token: 0x04000E6F RID: 3695
		SCR_JS_JOBNA = -1,
		// Token: 0x04000E70 RID: 3696
		SCR_JS_JOBNOTSTARTED = 1,
		// Token: 0x04000E71 RID: 3697
		SCR_JS_JOBINPROGRESS,
		// Token: 0x04000E72 RID: 3698
		SCR_JS_JOBCOMPLETED,
		// Token: 0x04000E73 RID: 3699
		SCR_JS_JOBFAILED,
		// Token: 0x04000E74 RID: 3700
		SCR_JS_JOBCANCELLED,
		// Token: 0x04000E75 RID: 3701
		SCR_JS_JOBHALTED
	}
}
