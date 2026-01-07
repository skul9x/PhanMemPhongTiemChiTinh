using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000006 RID: 6
	public enum ActionResult
	{
		// Token: 0x0400000B RID: 11
		ActAsInput = 1,
		// Token: 0x0400000C RID: 12
		DataHasUsedinAnotherTable,
		// Token: 0x0400000D RID: 13
		Error,
		// Token: 0x0400000E RID: 14
		Exceed,
		// Token: 0x0400000F RID: 15
		Exception,
		// Token: 0x04000010 RID: 16
		ExistedRecord,
		// Token: 0x04000011 RID: 17
		Success,
		// Token: 0x04000012 RID: 18
		NotEnoughDrugInStock,
		// Token: 0x04000013 RID: 19
		UNKNOW
	}
}
