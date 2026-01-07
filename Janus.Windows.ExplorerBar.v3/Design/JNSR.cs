using System;
using System.Drawing;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200005F RID: 95
	internal interface JNSR
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000594 RID: 1428
		// (set) Token: 0x06000595 RID: 1429
		object SelectedObject { get; set; }

		// Token: 0x06000596 RID: 1430
		bool CommitChanges();

		// Token: 0x06000597 RID: 1431
		bool Support(ToolbarOptions option);

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000598 RID: 1432
		// (set) Token: 0x06000599 RID: 1433
		Image ItemImage { get; set; }

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600059A RID: 1434
		// (remove) Token: 0x0600059B RID: 1435
		event EventHandler SelectedObjectChanged;
	}
}
