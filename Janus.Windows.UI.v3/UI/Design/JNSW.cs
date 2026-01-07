using System;
using System.ComponentModel;
using System.Drawing;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000C9 RID: 201
	internal interface JNSW
	{
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600174A RID: 5962
		// (set) Token: 0x0600174B RID: 5963
		object SelectedObject { get; set; }

		// Token: 0x0600174C RID: 5964
		bool CommitChanges();

		// Token: 0x0600174D RID: 5965
		bool Support(ToolbarOptions option);

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x0600174E RID: 5966
		// (set) Token: 0x0600174F RID: 5967
		Image ItemImage { get; set; }

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06001750 RID: 5968
		// (remove) Token: 0x06001751 RID: 5969
		event EventHandler DisableCancel;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06001752 RID: 5970
		// (remove) Token: 0x06001753 RID: 5971
		event EventHandler SelectedObjectChanged;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x06001754 RID: 5972
		// (remove) Token: 0x06001755 RID: 5973
		event EventHandler RefreshTree;

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06001756 RID: 5974
		// (remove) Token: 0x06001757 RID: 5975
		event EventHandler DataChanged;

		// Token: 0x06001758 RID: 5976
		void SetSite(ISite site);
	}
}
