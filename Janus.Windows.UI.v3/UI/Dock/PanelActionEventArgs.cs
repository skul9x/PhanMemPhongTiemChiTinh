using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200006F RID: 111
	public class PanelActionEventArgs : EventArgs
	{
		// Token: 0x06001083 RID: 4227 RVA: 0x00063B71 File Offset: 0x00061D71
		internal PanelActionEventArgs(UIPanelBase panel)
		{
			this.a = panel;
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x00063B80 File Offset: 0x00061D80
		public UIPanelBase Panel
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000617 RID: 1559
		private readonly UIPanelBase a;
	}
}
