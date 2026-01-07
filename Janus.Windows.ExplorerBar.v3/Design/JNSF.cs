using System;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200004C RID: 76
	internal interface JNSF
	{
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000530 RID: 1328
		// (set) Token: 0x06000531 RID: 1329
		ExplorerBar ExplorerBar { get; set; }

		// Token: 0x06000532 RID: 1330
		bool CommitChanges();

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000533 RID: 1331
		// (remove) Token: 0x06000534 RID: 1332
		event EventHandler SelectTab;
	}
}
