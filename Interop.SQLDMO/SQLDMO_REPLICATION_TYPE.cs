using System;

namespace SQLDMO
{
	// Token: 0x02000045 RID: 69
	public enum SQLDMO_REPLICATION_TYPE
	{
		// Token: 0x040002AC RID: 684
		SQLDMORepType_Unknown = 256,
		// Token: 0x040002AD RID: 685
		SQLDMORepType_Transactional = 1,
		// Token: 0x040002AE RID: 686
		SQLDMORepType_Merge,
		// Token: 0x040002AF RID: 687
		SQLDMORepType_TransactionalMerge,
		// Token: 0x040002B0 RID: 688
		SQLDMORepType_Default = 1
	}
}
