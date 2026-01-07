using System;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000045 RID: 69
	internal interface JNSN
	{
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600083D RID: 2109
		// (set) Token: 0x0600083E RID: 2110
		RibbonStatusBar StatusBar { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600083F RID: 2111
		// (set) Token: 0x06000840 RID: 2112
		Ribbon Ribbon { get; set; }

		// Token: 0x06000841 RID: 2113
		bool CommitChanges();

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06000842 RID: 2114
		// (remove) Token: 0x06000843 RID: 2115
		event EventHandler DisableCancel;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06000844 RID: 2116
		// (remove) Token: 0x06000845 RID: 2117
		event EventHandler DataChanged;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06000846 RID: 2118
		// (remove) Token: 0x06000847 RID: 2119
		event EventHandler SelectTab;

		// Token: 0x06000848 RID: 2120
		void Unload();
	}
}
