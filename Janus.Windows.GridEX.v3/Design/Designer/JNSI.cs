using System;
using System.ComponentModel;
using System.Drawing;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x02000064 RID: 100
	internal interface JNSI
	{
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000FE1 RID: 4065
		// (set) Token: 0x06000FE2 RID: 4066
		object SelectedObject { get; set; }

		// Token: 0x06000FE3 RID: 4067
		bool CommitChanges();

		// Token: 0x06000FE4 RID: 4068
		bool Support(ToolbarOptions option);

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000FE5 RID: 4069
		// (set) Token: 0x06000FE6 RID: 4070
		Image ItemImage { get; set; }

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06000FE7 RID: 4071
		// (remove) Token: 0x06000FE8 RID: 4072
		event EventHandler SelectedObjectChanged;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x06000FE9 RID: 4073
		// (remove) Token: 0x06000FEA RID: 4074
		event EventHandler RefreshTree;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06000FEB RID: 4075
		// (remove) Token: 0x06000FEC RID: 4076
		event EventHandler DataChanged;

		// Token: 0x06000FED RID: 4077
		void SetSite(ISite site);
	}
}
