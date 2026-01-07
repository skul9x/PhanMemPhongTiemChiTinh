using System;

namespace SubSonic
{
	/// <summary>
	/// SQL Comparison Operators
	/// </summary>
	// Token: 0x02000080 RID: 128
	[Serializable]
	public enum Comparison
	{
		// Token: 0x04000325 RID: 805
		Equals,
		// Token: 0x04000326 RID: 806
		NotEquals,
		// Token: 0x04000327 RID: 807
		Like,
		// Token: 0x04000328 RID: 808
		NotLike,
		// Token: 0x04000329 RID: 809
		GreaterThan,
		// Token: 0x0400032A RID: 810
		GreaterOrEquals,
		// Token: 0x0400032B RID: 811
		LessThan,
		// Token: 0x0400032C RID: 812
		LessOrEquals,
		// Token: 0x0400032D RID: 813
		Blank,
		// Token: 0x0400032E RID: 814
		Is,
		// Token: 0x0400032F RID: 815
		IsNot,
		// Token: 0x04000330 RID: 816
		In,
		// Token: 0x04000331 RID: 817
		NotIn,
		// Token: 0x04000332 RID: 818
		OpenParentheses,
		// Token: 0x04000333 RID: 819
		CloseParentheses,
		// Token: 0x04000334 RID: 820
		BetweenAnd
	}
}
