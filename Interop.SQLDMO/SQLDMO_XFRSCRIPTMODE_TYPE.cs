using System;

namespace SQLDMO
{
	// Token: 0x02000014 RID: 20
	public enum SQLDMO_XFRSCRIPTMODE_TYPE
	{
		// Token: 0x04000127 RID: 295
		SQLDMOXfrFile_Default = 1,
		// Token: 0x04000128 RID: 296
		SQLDMOXfrFile_SummaryFiles = 1,
		// Token: 0x04000129 RID: 297
		SQLDMOXfrFile_SingleFile,
		// Token: 0x0400012A RID: 298
		SQLDMOXfrFile_SingleFilePerObject = 4,
		// Token: 0x0400012B RID: 299
		SQLDMOXfrFile_SingleSummaryFile = 8
	}
}
