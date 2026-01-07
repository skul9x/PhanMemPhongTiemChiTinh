using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000D8 RID: 216
	[CLSCompliant(true)]
	public interface IParameterRangeValue : IParameterValue
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000278 RID: 632
		// (set) Token: 0x06000279 RID: 633
		object LowerBound { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600027A RID: 634
		// (set) Token: 0x0600027B RID: 635
		object UpperBound { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600027C RID: 636
		// (set) Token: 0x0600027D RID: 637
		RangeBoundType UpperBoundType { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600027E RID: 638
		// (set) Token: 0x0600027F RID: 639
		RangeBoundType LowerBoundType { get; set; }
	}
}
