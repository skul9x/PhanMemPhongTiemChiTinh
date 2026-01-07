using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200011F RID: 287
	[CLSCompliant(true)]
	public enum FieldDefinitionType
	{
		// Token: 0x04000D95 RID: 3477
		UnknownFieldDefType,
		// Token: 0x04000D96 RID: 3478
		DatabaseField,
		// Token: 0x04000D97 RID: 3479
		OlapDimensionField,
		// Token: 0x04000D98 RID: 3480
		OlapDataField,
		// Token: 0x04000D99 RID: 3481
		OlapCrossTabField,
		// Token: 0x04000D9A RID: 3482
		FormulaField,
		// Token: 0x04000D9B RID: 3483
		SummaryField,
		// Token: 0x04000D9C RID: 3484
		SpecialVarField,
		// Token: 0x04000D9D RID: 3485
		GroupNameField,
		// Token: 0x04000D9E RID: 3486
		PromptingVarField
	}
}
