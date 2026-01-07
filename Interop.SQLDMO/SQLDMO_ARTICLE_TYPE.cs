using System;

namespace SQLDMO
{
	// Token: 0x0200003F RID: 63
	public enum SQLDMO_ARTICLE_TYPE
	{
		// Token: 0x0400026E RID: 622
		SQLDMORep_Min,
		// Token: 0x0400026F RID: 623
		SQLDMORep_LogBased,
		// Token: 0x04000270 RID: 624
		SQLDMORep_ManualFilterProc,
		// Token: 0x04000271 RID: 625
		SQLDMORep_LogBasedManualFilterProc,
		// Token: 0x04000272 RID: 626
		SQLDMORep_ManualSyncView,
		// Token: 0x04000273 RID: 627
		SQLDMORep_LogBasedManualSyncView,
		// Token: 0x04000274 RID: 628
		SQLDMORep_LogBasedVerticalPartition,
		// Token: 0x04000275 RID: 629
		SQLDMORep_LogBasedManualBoth,
		// Token: 0x04000276 RID: 630
		SQLDMORep_ProcExecution,
		// Token: 0x04000277 RID: 631
		SQLDMORep_SerializableProcExecution = 24,
		// Token: 0x04000278 RID: 632
		SQLDMORep_TableBased = 10,
		// Token: 0x04000279 RID: 633
		SQLDMORep_ProcSchemaOnly = 32,
		// Token: 0x0400027A RID: 634
		SQLDMORep_ViewSchemaOnly = 64,
		// Token: 0x0400027B RID: 635
		SQLDMORep_FuncSchemaOnly = 128,
		// Token: 0x0400027C RID: 636
		SQLDMORep_IndexedView = 256,
		// Token: 0x0400027D RID: 637
		SQLDMORep_IndexedViewLogBased,
		// Token: 0x0400027E RID: 638
		SQLDMORep_IndexedViewLogBasedManualFilterProc = 259,
		// Token: 0x0400027F RID: 639
		SQLDMORep_IndexedViewLogBasedManualSyncView = 261,
		// Token: 0x04000280 RID: 640
		SQLDMORep_IndexedViewLogBasedManualBoth = 263,
		// Token: 0x04000281 RID: 641
		SQLDMORep_IndexedViewSchemaOnly = 320,
		// Token: 0x04000282 RID: 642
		SQLDMORep_Max = 320
	}
}
