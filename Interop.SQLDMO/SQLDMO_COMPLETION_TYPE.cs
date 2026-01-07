using System;

namespace SQLDMO
{
	// Token: 0x0200005E RID: 94
	public enum SQLDMO_COMPLETION_TYPE
	{
		// Token: 0x04000354 RID: 852
		SQLDMOComp_Unknown = 4096,
		// Token: 0x04000355 RID: 853
		SQLDMOComp_None = 0,
		// Token: 0x04000356 RID: 854
		SQLDMOComp_Success,
		// Token: 0x04000357 RID: 855
		SQLDMOComp_Failure,
		// Token: 0x04000358 RID: 856
		SQLDMOComp_Always,
		// Token: 0x04000359 RID: 857
		SQLDMOComp_All = 6
	}
}
