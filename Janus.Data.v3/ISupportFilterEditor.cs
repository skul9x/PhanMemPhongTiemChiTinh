using System;

namespace Janus.Data
{
	// Token: 0x0200007A RID: 122
	public interface ISupportFilterEditor
	{
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000851 RID: 2129
		IJanusTable RootTable { get; }

		// Token: 0x06000852 RID: 2130
		IJanusCondition CreateCondition();

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000853 RID: 2131
		// (remove) Token: 0x06000854 RID: 2132
		event EventHandler RootTableChanged;
	}
}
