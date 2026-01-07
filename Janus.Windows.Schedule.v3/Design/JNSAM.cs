using System;
using System.ComponentModel;
using System.Drawing;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x0200008B RID: 139
	internal interface JNSAM
	{
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000CB1 RID: 3249
		// (set) Token: 0x06000CB2 RID: 3250
		object SelectedObject { get; set; }

		// Token: 0x06000CB3 RID: 3251
		bool CommitChanges();

		// Token: 0x06000CB4 RID: 3252
		bool Support(ToolbarOptions option);

		// Token: 0x06000CB5 RID: 3253
		void SetSite(ISite site);

		// Token: 0x06000CB6 RID: 3254
		void Unload();

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000CB7 RID: 3255
		// (set) Token: 0x06000CB8 RID: 3256
		Image ItemImage { get; set; }

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06000CB9 RID: 3257
		// (remove) Token: 0x06000CBA RID: 3258
		event EventHandler SelectedObjectChanged;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06000CBB RID: 3259
		// (remove) Token: 0x06000CBC RID: 3260
		event EventHandler RefreshTree;
	}
}
