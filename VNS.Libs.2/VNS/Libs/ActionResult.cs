using System;

namespace VNS.Libs
{
	// Token: 0x0200004F RID: 79
	public enum ActionResult
	{
		// Token: 0x0400026B RID: 619
		ActAsInput = 1,
		// Token: 0x0400026C RID: 620
		DataHasUsedinAnotherTable,
		// Token: 0x0400026D RID: 621
		Error,
		// Token: 0x0400026E RID: 622
		Exceed,
		// Token: 0x0400026F RID: 623
		Exception,
		// Token: 0x04000270 RID: 624
		ExistedRecord,
		// Token: 0x04000271 RID: 625
		Success,
		// Token: 0x04000272 RID: 626
		NotEnoughDrugInStock,
		// Token: 0x04000273 RID: 627
		UNKNOW,
		// Token: 0x04000274 RID: 628
		PresIsNotPayment,
		// Token: 0x04000275 RID: 629
		IsNotUserName,
		// Token: 0x04000276 RID: 630
		PresIsConfirmed,
		// Token: 0x04000277 RID: 631
		AssignIsConfirmed = 14,
		// Token: 0x04000278 RID: 632
		Cancel,
		// Token: 0x04000279 RID: 633
		DataChanged,
		// Token: 0x0400027A RID: 634
		DataUsed
	}
}
