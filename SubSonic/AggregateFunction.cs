using System;

namespace SubSonic
{
	/// <summary>
	/// Enum for General SQL Functions
	/// </summary>
	// Token: 0x0200007F RID: 127
	[Serializable]
	public enum AggregateFunction
	{
		// Token: 0x0400031C RID: 796
		Count,
		// Token: 0x0400031D RID: 797
		Sum,
		// Token: 0x0400031E RID: 798
		Avg,
		// Token: 0x0400031F RID: 799
		Min,
		// Token: 0x04000320 RID: 800
		Max,
		// Token: 0x04000321 RID: 801
		StDev,
		// Token: 0x04000322 RID: 802
		Var,
		// Token: 0x04000323 RID: 803
		GroupBy
	}
}
