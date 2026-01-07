using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000068 RID: 104
	public class PanelActionCancelEventArgs : EventArgs
	{
		// Token: 0x0600102C RID: 4140 RVA: 0x00062920 File Offset: 0x00060B20
		internal PanelActionCancelEventArgs(UIPanelBase panel, bool cancel)
		{
			this.a = panel;
			this.a = cancel;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x00062936 File Offset: 0x00060B36
		public UIPanelBase Panel
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x0006293E File Offset: 0x00060B3E
		// (set) Token: 0x0600102F RID: 4143 RVA: 0x00062946 File Offset: 0x00060B46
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

		// Token: 0x040005F4 RID: 1524
		private readonly UIPanelBase a;

		// Token: 0x040005F5 RID: 1525
		private bool a;
	}
}
