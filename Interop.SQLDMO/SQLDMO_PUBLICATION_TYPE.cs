using System;

namespace SQLDMO
{
	// Token: 0x0200003E RID: 62
	public enum SQLDMO_PUBLICATION_TYPE
	{
		// Token: 0x04000267 RID: 615
		SQLDMOPublication_Unknown = 1000,
		// Token: 0x04000268 RID: 616
		SQLDMOPublication_Min = 0,
		// Token: 0x04000269 RID: 617
		SQLDMOPublication_Transactional = 0,
		// Token: 0x0400026A RID: 618
		SQLDMOPublication_Snapshot,
		// Token: 0x0400026B RID: 619
		SQLDMOPublication_Merge,
		// Token: 0x0400026C RID: 620
		SQLDMOPublication_Max = 2
	}
}
