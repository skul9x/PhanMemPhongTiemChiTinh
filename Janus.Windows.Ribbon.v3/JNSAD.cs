using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000040 RID: 64
	internal interface JNSAD
	{
		// Token: 0x0600081F RID: 2079
		void TabAdded(RibbonTab tab);

		// Token: 0x06000820 RID: 2080
		void TabRemoved(RibbonTab tab);

		// Token: 0x06000821 RID: 2081
		void TabDisposed(RibbonTab tab);

		// Token: 0x06000822 RID: 2082
		void RemoveCore(RibbonTab tab);

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000823 RID: 2083
		bool IsEnabled { get; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000824 RID: 2084
		Ribbon Ribbon { get; }
	}
}
