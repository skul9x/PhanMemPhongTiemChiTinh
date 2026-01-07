using System;

namespace SQLDMO
{
	// Token: 0x02000019 RID: 25
	public enum SQLDMO_TABLEATT_TYPE
	{
		// Token: 0x04000157 RID: 343
		SQLDMOTabAtt_Identity = 1,
		// Token: 0x04000158 RID: 344
		SQLDMOTabAtt_SystemObject,
		// Token: 0x04000159 RID: 345
		SQLDMOTabAtt_ForeignKey = 4,
		// Token: 0x0400015A RID: 346
		SQLDMOTabAtt_Referenced = 8,
		// Token: 0x0400015B RID: 347
		SQLDMOTabAtt_Published = 32,
		// Token: 0x0400015C RID: 348
		SQLDMOTabAtt_Replicated = 64,
		// Token: 0x0400015D RID: 349
		SQLDMOTabAtt_Check = 128,
		// Token: 0x0400015E RID: 350
		SQLDMOTabAtt_Replica = 256,
		// Token: 0x0400015F RID: 351
		SQLDMOTabAtt_PrimaryKey = 512,
		// Token: 0x04000160 RID: 352
		SQLDMOTabAtt_Unique = 1024,
		// Token: 0x04000161 RID: 353
		SQLDMOTabAtt_Default = 2048,
		// Token: 0x04000162 RID: 354
		SQLDMOTabAtt_ReplCheck = 4096,
		// Token: 0x04000163 RID: 355
		SQLDMOTabAtt_HasConstraint = 7300
	}
}
