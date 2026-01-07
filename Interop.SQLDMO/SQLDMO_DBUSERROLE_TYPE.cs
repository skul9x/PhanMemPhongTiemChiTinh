using System;

namespace SQLDMO
{
	// Token: 0x02000029 RID: 41
	public enum SQLDMO_DBUSERROLE_TYPE
	{
		// Token: 0x040001E0 RID: 480
		SQLDMORole_db_None,
		// Token: 0x040001E1 RID: 481
		SQLDMORole_dbcreator,
		// Token: 0x040001E2 RID: 482
		SQLDMORole_diskadmin,
		// Token: 0x040001E3 RID: 483
		SQLDMORole_processadmin = 4,
		// Token: 0x040001E4 RID: 484
		SQLDMORole_securityadmin = 8,
		// Token: 0x040001E5 RID: 485
		SQLDMORole_serveradmin = 16,
		// Token: 0x040001E6 RID: 486
		SQLDMORole_setupadmin = 32,
		// Token: 0x040001E7 RID: 487
		SQLDMORole_sysadmin = 64,
		// Token: 0x040001E8 RID: 488
		SQLDMORole_db_accessadmin = 128,
		// Token: 0x040001E9 RID: 489
		SQLDMORole_db_datareader = 256,
		// Token: 0x040001EA RID: 490
		SQLDMORole_db_ddladmin = 512,
		// Token: 0x040001EB RID: 491
		SQLDMORole_db_denydatareader = 1024,
		// Token: 0x040001EC RID: 492
		SQLDMORole_db_denydatawriter = 2048,
		// Token: 0x040001ED RID: 493
		SQLDMORole_db_backupoperator = 4096,
		// Token: 0x040001EE RID: 494
		SQLDMORole_db_owner = 8192,
		// Token: 0x040001EF RID: 495
		SQLDMORole_db_securityadmin = 16384,
		// Token: 0x040001F0 RID: 496
		SQLDMORole_db_datawriter = 32768,
		// Token: 0x040001F1 RID: 497
		SQLDMORole_bulkadmin = 65536,
		// Token: 0x040001F2 RID: 498
		SQLDMORole_Unknown = -1
	}
}
