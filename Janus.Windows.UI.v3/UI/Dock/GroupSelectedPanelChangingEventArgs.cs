using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000082 RID: 130
	public class GroupSelectedPanelChangingEventArgs : EventArgs
	{
		// Token: 0x060010C7 RID: 4295 RVA: 0x00063CBF File Offset: 0x00061EBF
		internal GroupSelectedPanelChangingEventArgs(UIPanelGroup group, UIPanelBase selectedPanel)
		{
			this.a = selectedPanel;
			this.a = group;
			this.a = false;
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x00063CDC File Offset: 0x00061EDC
		// (set) Token: 0x060010C9 RID: 4297 RVA: 0x00063CE4 File Offset: 0x00061EE4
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

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x00063CED File Offset: 0x00061EED
		public UIPanelGroup PanelGroup
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x00063CF5 File Offset: 0x00061EF5
		public UIPanelBase SelectedPanel
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000628 RID: 1576
		private readonly UIPanelGroup a;

		// Token: 0x04000629 RID: 1577
		private readonly UIPanelBase a;

		// Token: 0x0400062A RID: 1578
		private bool a;
	}
}
