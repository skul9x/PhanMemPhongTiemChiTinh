namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000D1 RID: 209
	public partial class frm_PhienHen_TraKetQua : global::System.Windows.Forms.Form
	{
		// Token: 0x060012EA RID: 4842 RVA: 0x0025AB88 File Offset: 0x00258D88
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0025ABC0 File Offset: 0x00258DC0
		private void InitializeComponent()
		{
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.label3 = new global::System.Windows.Forms.Label();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			base.SuspendLayout();
			this.label3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label3.Font = new global::System.Drawing.Font("Arial", 13f, global::System.Drawing.FontStyle.Bold);
			this.label3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label3.Location = new global::System.Drawing.Point(0, 0);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(830, 42);
			this.label3.TabIndex = 426;
			this.label3.Text = "THÔNG BÁO\r\nsadasdads";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 352);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "F4: In phiếu";
			uistatusBarPanel.Width = 79;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+S: Lưu lại";
			uistatusBarPanel2.Width = 93;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Esc: Thoát Form";
			uistatusBarPanel3.Width = 105;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel4.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			uistatusBarPanel4.Key = "MSG";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Thông báo:";
			uistatusBarPanel4.Width = 77;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(830, 23);
			this.uiStatusBar1.TabIndex = 427;
			this.uiStatusBar1.TabStop = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(830, 375);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.label3);
			base.KeyPreview = true;
			base.Name = "frm_PhienHen_TraKetQua";
			base.ShowIcon = false;
			this.Text = "PHIẾU HẸN TRẢ KẾT QUẢ";
			base.ResumeLayout(false);
		}

		// Token: 0x04002054 RID: 8276
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002055 RID: 8277
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002056 RID: 8278
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
	}
}
