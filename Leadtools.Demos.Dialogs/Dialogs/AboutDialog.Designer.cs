namespace Leadtools.Demos.Dialogs
{
	// Token: 0x02000005 RID: 5
	public partial class AboutDialog : global::System.Windows.Forms.Form
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002110 File Offset: 0x00001110
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002130 File Offset: 0x00001130
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::Leadtools.Demos.Dialogs.AboutDialog));
			this._btnOk = new global::System.Windows.Forms.Button();
			this._tb1 = new global::System.Windows.Forms.TextBox();
			this._pb1 = new global::System.Windows.Forms.PictureBox();
			this._lblWebSite = new global::System.Windows.Forms.LinkLabel();
			((global::System.ComponentModel.ISupportInitialize)this._pb1).BeginInit();
			base.SuspendLayout();
			this._btnOk.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			componentResourceManager.ApplyResources(this._btnOk, "_btnOk");
			this._btnOk.Name = "_btnOk";
			this._tb1.AcceptsReturn = true;
			this._tb1.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			componentResourceManager.ApplyResources(this._tb1, "_tb1");
			this._tb1.Name = "_tb1";
			this._tb1.ReadOnly = true;
			this._tb1.TabStop = false;
			componentResourceManager.ApplyResources(this._pb1, "_pb1");
			this._pb1.Name = "_pb1";
			this._pb1.TabStop = false;
			componentResourceManager.ApplyResources(this._lblWebSite, "_lblWebSite");
			this._lblWebSite.Name = "_lblWebSite";
			this._lblWebSite.TabStop = true;
			this._lblWebSite.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ll_LinkClicked);
			base.AcceptButton = this._btnOk;
			componentResourceManager.ApplyResources(this, "$this");
			base.CancelButton = this._btnOk;
			base.Controls.Add(this._lblWebSite);
			base.Controls.Add(this._tb1);
			base.Controls.Add(this._pb1);
			base.Controls.Add(this._btnOk);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "AboutDialog";
			base.ShowInTaskbar = false;
			base.Load += new global::System.EventHandler(this.AboutDialog_Load);
			((global::System.ComponentModel.ISupportInitialize)this._pb1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400000A RID: 10
		private global::System.Windows.Forms.Button _btnOk;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.TextBox _tb1;

		// Token: 0x0400000C RID: 12
		private global::System.Windows.Forms.PictureBox _pb1;

		// Token: 0x0400000D RID: 13
		private global::System.Windows.Forms.LinkLabel _lblWebSite;

		// Token: 0x0400000E RID: 14
		private global::System.ComponentModel.Container components;
	}
}
