using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000110 RID: 272
	[CLSCompliant(true)]
	public enum LinkJoinType
	{
		// Token: 0x04000CF8 RID: 3320
		Equal = 4,
		// Token: 0x04000CF9 RID: 3321
		LeftOuter,
		// Token: 0x04000CFA RID: 3322
		RightOuter,
		// Token: 0x04000CFB RID: 3323
		GreaterThan = 8,
		// Token: 0x04000CFC RID: 3324
		LessThan,
		// Token: 0x04000CFD RID: 3325
		GreaterOrEqual,
		// Token: 0x04000CFE RID: 3326
		LessOrEqual,
		// Token: 0x04000CFF RID: 3327
		NotEqual
	}
}
