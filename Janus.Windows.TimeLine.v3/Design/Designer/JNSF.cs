using System;
using System.ComponentModel;
using System.Drawing;

namespace Janus.Windows.TimeLine.Design.Designer
{
	// Token: 0x0200004E RID: 78
	internal interface JNSF
	{
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000837 RID: 2103
		// (set) Token: 0x06000838 RID: 2104
		object SelectedObject { get; set; }

		// Token: 0x06000839 RID: 2105
		bool CommitChanges();

		// Token: 0x0600083A RID: 2106
		bool Support(ToolbarOptions option);

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600083B RID: 2107
		// (set) Token: 0x0600083C RID: 2108
		Image ItemImage { get; set; }

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x0600083D RID: 2109
		// (remove) Token: 0x0600083E RID: 2110
		event EventHandler SelectedObjectChanged;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x0600083F RID: 2111
		// (remove) Token: 0x06000840 RID: 2112
		event EventHandler RefreshTree;

		// Token: 0x06000841 RID: 2113
		void SetSite(ISite site);

		// Token: 0x06000842 RID: 2114
		void Unload();
	}
}
