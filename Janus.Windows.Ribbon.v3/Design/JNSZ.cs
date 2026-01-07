using System;
using System.ComponentModel;
using System.Drawing;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x0200007B RID: 123
	internal interface JNSZ
	{
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000B51 RID: 2897
		// (set) Token: 0x06000B52 RID: 2898
		object SelectedObject { get; set; }

		// Token: 0x06000B53 RID: 2899
		bool CommitChanges();

		// Token: 0x06000B54 RID: 2900
		bool Support(ToolbarOptions option);

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000B55 RID: 2901
		// (set) Token: 0x06000B56 RID: 2902
		Image ItemImage { get; set; }

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06000B57 RID: 2903
		// (remove) Token: 0x06000B58 RID: 2904
		event EventHandler DisableCancel;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06000B59 RID: 2905
		// (remove) Token: 0x06000B5A RID: 2906
		event EventHandler SelectedObjectChanged;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06000B5B RID: 2907
		// (remove) Token: 0x06000B5C RID: 2908
		event EventHandler RefreshTree;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06000B5D RID: 2909
		// (remove) Token: 0x06000B5E RID: 2910
		event EventHandler DataChanged;

		// Token: 0x06000B5F RID: 2911
		void SetSite(ISite site);
	}
}
