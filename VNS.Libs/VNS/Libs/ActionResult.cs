using System;

namespace VNS.Libs
{
	// Token: 0x0200001F RID: 31
	public enum ActionResult
	{
		// Token: 0x04000077 RID: 119
		ActAsInput = 1,
		// Token: 0x04000078 RID: 120
		DataHasUsedinAnotherTable,
		// Token: 0x04000079 RID: 121
		Error,
		// Token: 0x0400007A RID: 122
		Exceed,
		// Token: 0x0400007B RID: 123
		Exception,
		// Token: 0x0400007C RID: 124
		ExistedRecord,
		// Token: 0x0400007D RID: 125
		Success,
		// Token: 0x0400007E RID: 126
		NotEnoughDrugInStock,
		// Token: 0x0400007F RID: 127
		UNKNOW,
		// Token: 0x04000080 RID: 128
		PresIsNotPayment,
		// Token: 0x04000081 RID: 129
		IsNotUserName,
		// Token: 0x04000082 RID: 130
		PresIsConfirmed,
		// Token: 0x04000083 RID: 131
		AssginIsConfirmed = 14,
		// Token: 0x04000084 RID: 132
		Cancel
	}
}
