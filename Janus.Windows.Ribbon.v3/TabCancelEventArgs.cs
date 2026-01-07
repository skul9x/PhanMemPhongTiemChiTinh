using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000AF RID: 175
	public class TabCancelEventArgs : EventArgs
	{
		// Token: 0x06000E7E RID: 3710 RVA: 0x00062498 File Offset: 0x00060698
		internal TabCancelEventArgs(RibbonTab prevTab, RibbonTab tab)
		{
			this.a = prevTab;
			this.b = tab;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000624AE File Offset: 0x000606AE
		public RibbonTab PreviousTab
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x000624B6 File Offset: 0x000606B6
		public RibbonTab Tab
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x000624BE File Offset: 0x000606BE
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x000624C6 File Offset: 0x000606C6
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000739 RID: 1849
		private RibbonTab a;

		// Token: 0x0400073A RID: 1850
		private RibbonTab b;

		// Token: 0x0400073B RID: 1851
		private bool a;
	}
}
