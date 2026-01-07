using System;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000A1 RID: 161
	internal interface JNSQ
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060011CF RID: 4559
		// (set) Token: 0x060011D0 RID: 4560
		UICommandManager CommandManager { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060011D1 RID: 4561
		// (set) Token: 0x060011D2 RID: 4562
		UIPanelManager PanelManager { get; set; }

		// Token: 0x060011D3 RID: 4563
		bool CommitChanges();

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x060011D4 RID: 4564
		// (remove) Token: 0x060011D5 RID: 4565
		event EventHandler DisableCancel;

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x060011D6 RID: 4566
		// (remove) Token: 0x060011D7 RID: 4567
		event EventHandler DataChanged;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x060011D8 RID: 4568
		// (remove) Token: 0x060011D9 RID: 4569
		event EventHandler SelectTab;

		// Token: 0x060011DA RID: 4570
		void Unload();
	}
}
