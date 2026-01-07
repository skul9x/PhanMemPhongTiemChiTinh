using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000F4 RID: 244
	[CLSCompliant(true)]
	public enum AreaSectionKind
	{
		// Token: 0x04000C27 RID: 3111
		Invalid,
		// Token: 0x04000C28 RID: 3112
		ReportHeader,
		// Token: 0x04000C29 RID: 3113
		PageHeader,
		// Token: 0x04000C2A RID: 3114
		GroupHeader,
		// Token: 0x04000C2B RID: 3115
		Detail,
		// Token: 0x04000C2C RID: 3116
		GroupFooter,
		// Token: 0x04000C2D RID: 3117
		PageFooter = 7,
		// Token: 0x04000C2E RID: 3118
		ReportFooter,
		// Token: 0x04000C2F RID: 3119
		WholeReport = 255
	}
}
