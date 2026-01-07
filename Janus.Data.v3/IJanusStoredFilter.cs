using System;

namespace Janus.Data
{
	// Token: 0x02000050 RID: 80
	public interface IJanusStoredFilter
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000663 RID: 1635
		// (set) Token: 0x06000664 RID: 1636
		string Key { get; set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000665 RID: 1637
		// (set) Token: 0x06000666 RID: 1638
		object Tag { get; set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000667 RID: 1639
		// (set) Token: 0x06000668 RID: 1640
		string Description { get; set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000669 RID: 1641
		// (set) Token: 0x0600066A RID: 1642
		IJanusCondition Condition { get; set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600066B RID: 1643
		IJanusTable Table { get; }
	}
}
