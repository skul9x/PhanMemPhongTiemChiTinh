using System;

namespace CmLibs
{
	// Token: 0x02000005 RID: 5
	public enum ActionResult
	{
		// Token: 0x04000009 RID: 9
		ActAsInput = 1,
		// Token: 0x0400000A RID: 10
		DataHasUsedinAnotherTable,
		// Token: 0x0400000B RID: 11
		Error,
		// Token: 0x0400000C RID: 12
		Exceed,
		// Token: 0x0400000D RID: 13
		Exception,
		// Token: 0x0400000E RID: 14
		ExistedRecord,
		// Token: 0x0400000F RID: 15
		Success,
		// Token: 0x04000010 RID: 16
		NotEnoughDrugInStock,
		// Token: 0x04000011 RID: 17
		UNKNOW,
		// Token: 0x04000012 RID: 18
		PresIsNotPayment,
		// Token: 0x04000013 RID: 19
		IsNotUserName,
		// Token: 0x04000014 RID: 20
		PresIsConfirmed,
		// Token: 0x04000015 RID: 21
		AssginIsConfirmed = 14
	}
}
