using System;
using System.Drawing;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000069 RID: 105
	public class PanelDropInfo
	{
		// Token: 0x06001030 RID: 4144 RVA: 0x0006294F File Offset: 0x00060B4F
		internal PanelDropInfo()
		{
			this.b = Rectangle.Empty;
			this.a = PanelDockState.Docked;
			this.b = true;
		}

		// Token: 0x040005F6 RID: 1526
		internal PanelDockState a;

		// Token: 0x040005F7 RID: 1527
		internal UIPanelBase a;

		// Token: 0x040005F8 RID: 1528
		internal Rectangle a;

		// Token: 0x040005F9 RID: 1529
		internal PanelDockStyle a;

		// Token: 0x040005FA RID: 1530
		internal PanelGroupStyle a;

		// Token: 0x040005FB RID: 1531
		internal int a;

		// Token: 0x040005FC RID: 1532
		internal bool a;

		// Token: 0x040005FD RID: 1533
		internal Rectangle b;

		// Token: 0x040005FE RID: 1534
		internal bool b;
	}
}
