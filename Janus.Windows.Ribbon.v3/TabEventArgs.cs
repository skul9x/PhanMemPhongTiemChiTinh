using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000B0 RID: 176
	public class TabEventArgs : EventArgs
	{
		// Token: 0x06000E83 RID: 3715 RVA: 0x000624CF File Offset: 0x000606CF
		public TabEventArgs(RibbonTab tab)
		{
			this.b = tab;
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x000624DE File Offset: 0x000606DE
		internal TabEventArgs(RibbonTab prevTab, RibbonTab tab)
		{
			this.a = prevTab;
			this.b = tab;
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x000624F4 File Offset: 0x000606F4
		public RibbonTab PreviousTab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x000624FC File Offset: 0x000606FC
		public RibbonTab Tab
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x0400073C RID: 1852
		private RibbonTab a;

		// Token: 0x0400073D RID: 1853
		private RibbonTab b;
	}
}
