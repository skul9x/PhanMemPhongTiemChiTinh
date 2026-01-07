using System;
using System.Drawing;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000012 RID: 18
	internal interface JNSD
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002DA RID: 730
		// (set) Token: 0x060002DB RID: 731
		object SelectedObject { get; set; }

		// Token: 0x060002DC RID: 732
		bool CommitChanges();

		// Token: 0x060002DD RID: 733
		bool Support(ToolbarOptions option);

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002DE RID: 734
		// (set) Token: 0x060002DF RID: 735
		Image ItemImage { get; set; }

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060002E0 RID: 736
		// (remove) Token: 0x060002E1 RID: 737
		event EventHandler SelectedObjectChanged;
	}
}
