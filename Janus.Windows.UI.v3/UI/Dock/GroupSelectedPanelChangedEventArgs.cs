using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000084 RID: 132
	public class GroupSelectedPanelChangedEventArgs : EventArgs
	{
		// Token: 0x060010D0 RID: 4304 RVA: 0x00063CFD File Offset: 0x00061EFD
		internal GroupSelectedPanelChangedEventArgs(UIPanelGroup group, UIPanelBase selectedPanel)
		{
			this.a = selectedPanel;
			this.a = group;
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x00063D13 File Offset: 0x00061F13
		public UIPanelGroup PanelGroup
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x00063D1B File Offset: 0x00061F1B
		public UIPanelBase SelectedPanel
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0400062B RID: 1579
		private readonly UIPanelGroup a;

		// Token: 0x0400062C RID: 1580
		private readonly UIPanelBase a;
	}
}
