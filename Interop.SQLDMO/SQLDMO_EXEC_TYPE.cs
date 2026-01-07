using System;

namespace SQLDMO
{
	// Token: 0x0200001C RID: 28
	public enum SQLDMO_EXEC_TYPE
	{
		// Token: 0x04000171 RID: 369
		SQLDMOExec_Default,
		// Token: 0x04000172 RID: 370
		SQLDMOExec_NoCommandTerm,
		// Token: 0x04000173 RID: 371
		SQLDMOExec_ContinueOnError,
		// Token: 0x04000174 RID: 372
		SQLDMOExec_NoExec = 4,
		// Token: 0x04000175 RID: 373
		SQLDMOExec_ParseOnly = 8,
		// Token: 0x04000176 RID: 374
		SQLDMOExec_QI_ON = 16
	}
}
