using System;

namespace Janus.Data
{
	// Token: 0x02000042 RID: 66
	public interface IJanusGroupTotal
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000609 RID: 1545
		// (set) Token: 0x0600060A RID: 1546
		IJanusField Field { get; set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600060B RID: 1547
		IJanusTable Table { get; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600060C RID: 1548
		// (set) Token: 0x0600060D RID: 1549
		IJanusCondition Condition { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600060E RID: 1550
		// (set) Token: 0x0600060F RID: 1551
		AggregateFunction AggregateFunction { get; set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000610 RID: 1552
		// (set) Token: 0x06000611 RID: 1553
		string Key { get; set; }
	}
}
