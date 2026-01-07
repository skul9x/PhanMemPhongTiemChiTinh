using System;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000002 RID: 2
	internal interface JNSA
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1
		// (set) Token: 0x06000002 RID: 2
		ButtonBar ButtonBar { get; set; }

		// Token: 0x06000003 RID: 3
		bool CommitChanges();

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000004 RID: 4
		// (remove) Token: 0x06000005 RID: 5
		event EventHandler SelectTab;
	}
}
