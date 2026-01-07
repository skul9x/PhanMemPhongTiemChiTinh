namespace Microsoft.VisualBasic.MyServices.Internal
{
	// Token: 0x020000DE RID: 222
	internal partial class ProgressDialog : global::System.Windows.Forms.Form
	{
		// Token: 0x0600088F RID: 2191 RVA: 0x0003E558 File Offset: 0x0003D558
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0003E620 File Offset: 0x0003D620
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::Microsoft.VisualBasic.MyServices.Internal.ProgressDialog));
			this.LabelInfo = new global::System.Windows.Forms.Label();
			this.ProgressBarWork = new global::System.Windows.Forms.ProgressBar();
			this.ButtonCloseDialog = new global::System.Windows.Forms.Button();
			this.SuspendLayout();
			componentResourceManager.ApplyResources(this.LabelInfo, "LabelInfo", global::System.Globalization.CultureInfo.CurrentUICulture);
			global::System.Windows.Forms.Control labelInfo = this.LabelInfo;
			global::System.Drawing.Size maximumSize = new global::System.Drawing.Size(300, 0);
			labelInfo.MaximumSize = maximumSize;
			this.LabelInfo.Name = "LabelInfo";
			componentResourceManager.ApplyResources(this.ProgressBarWork, "ProgressBarWork", global::System.Globalization.CultureInfo.CurrentUICulture);
			this.ProgressBarWork.Name = "ProgressBarWork";
			componentResourceManager.ApplyResources(this.ButtonCloseDialog, "ButtonCloseDialog", global::System.Globalization.CultureInfo.CurrentUICulture);
			this.ButtonCloseDialog.Name = "ButtonCloseDialog";
			componentResourceManager.ApplyResources(this, "$this", global::System.Globalization.CultureInfo.CurrentUICulture);
			this.Controls.Add(this.ButtonCloseDialog);
			this.Controls.Add(this.ProgressBarWork);
			this.Controls.Add(this.LabelInfo);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "ProgressDialog";
			this.ShowInTaskbar = false;
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x0400068A RID: 1674
		private global::System.ComponentModel.IContainer components;
	}
}
