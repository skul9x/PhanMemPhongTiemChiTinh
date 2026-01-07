namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000AD RID: 173
	internal partial class JNSAV : global::System.Windows.Forms.Form
	{
		// Token: 0x06001355 RID: 4949 RVA: 0x0007638C File Offset: 0x0007458C
		protected override void Dispose(bool disposing)
		{
			if (this.a)
			{
				return;
			}
			if (this.a != null)
			{
				this.a.Activated -= new global::System.EventHandler(this.b);
				this.a.Deactivate -= new global::System.EventHandler(this.c);
			}
			if (this.b() != null && this.b().ContainerControl != null)
			{
				this.b().ContainerControl.VisibleChanged -= new global::System.EventHandler(this.a);
			}
			this.a = true;
			if (this.a != null)
			{
				try
				{
					if (base.Controls.Contains(this.a))
					{
						base.Controls.Remove(this.a);
					}
					this.a.CommandManager.D().b(this);
				}
				catch
				{
				}
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000751 RID: 1873
		private global::System.ComponentModel.Container a;

		// Token: 0x04000756 RID: 1878
		internal bool a;

		// Token: 0x04000757 RID: 1879
		private global::Janus.Windows.UI.CommandBars.UICommandBar a;

		// Token: 0x04000759 RID: 1881
		private global::System.Windows.Forms.Form a;
	}
}
