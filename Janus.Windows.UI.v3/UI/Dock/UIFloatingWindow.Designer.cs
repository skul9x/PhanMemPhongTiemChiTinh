namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200006E RID: 110
	public partial class UIFloatingWindow : global::System.Windows.Forms.Form, global::System.Windows.Forms.IMessageFilter
	{
		// Token: 0x06001068 RID: 4200 RVA: 0x00062E34 File Offset: 0x00061034
		protected override void Dispose(bool disposing)
		{
			if (base.Owner != null)
			{
				try
				{
					base.Owner.Closed -= new global::System.EventHandler(this.c);
				}
				catch
				{
				}
			}
			if (this.a != null)
			{
				try
				{
					if (this.a.ContainerControl != null)
					{
						this.a.ContainerControl.Disposed -= new global::System.EventHandler(this.b);
					}
				}
				catch
				{
				}
				this.a = null;
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000610 RID: 1552
		private global::Janus.Windows.UI.Dock.UIPanelManager a;

		// Token: 0x04000611 RID: 1553
		private global::Janus.Windows.UI.Dock.UIPanelBase a;
	}
}
