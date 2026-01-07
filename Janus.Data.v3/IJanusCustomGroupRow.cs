using System;

namespace Janus.Data
{
	// Token: 0x0200004A RID: 74
	public interface IJanusCustomGroupRow
	{
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000636 RID: 1590
		// (set) Token: 0x06000637 RID: 1591
		string GroupCaption { get; set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000638 RID: 1592
		// (set) Token: 0x06000639 RID: 1593
		IJanusCondition Condition { get; set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600063A RID: 1594
		// (set) Token: 0x0600063B RID: 1595
		bool ShowWhenEmpty { get; set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600063C RID: 1596
		// (set) Token: 0x0600063D RID: 1597
		bool ShowRemainingRows { get; set; }
	}
}
