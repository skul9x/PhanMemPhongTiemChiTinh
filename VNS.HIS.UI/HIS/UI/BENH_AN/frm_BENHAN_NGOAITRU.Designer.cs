namespace VNS.HIS.UI.BENH_AN
{
	// Token: 0x0200005C RID: 92
	public partial class frm_BENHAN_NGOAITRU : global::System.Windows.Forms.Form
	{
		// Token: 0x0600064E RID: 1614 RVA: 0x000D73D0 File Offset: 0x000D55D0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000D7408 File Offset: 0x000D5608
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BENH_AN.frm_BENHAN_NGOAITRU));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBenhAn = new global::System.Windows.Forms.Button();
			this.cmdDelete = new global::System.Windows.Forms.Button();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.tabPage3 = new global::System.Windows.Forms.TabPage();
			this.tabPage4 = new global::System.Windows.Forms.TabPage();
			this.pnlBottom.SuspendLayout();
			this.tabControl1.SuspendLayout();
			base.SuspendLayout();
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Location = new global::System.Drawing.Point(514, 10);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(140, 38);
			this.cmdSave.TabIndex = 112;
			this.cmdSave.Text = "Lưu (Ctrl+S)";
			this.toolTip1.SetToolTip(this.cmdSave, "Nhấn vào đây để lưu Bệnh án");
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click_1);
			this.cmdInBenhAn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBenhAn.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBenhAn.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBenhAn.Image");
			this.cmdInBenhAn.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdInBenhAn.Location = new global::System.Drawing.Point(661, 10);
			this.cmdInBenhAn.Name = "cmdInBenhAn";
			this.cmdInBenhAn.Size = new global::System.Drawing.Size(140, 38);
			this.cmdInBenhAn.TabIndex = 113;
			this.cmdInBenhAn.Text = "In Bệnh Án(F4)";
			this.cmdInBenhAn.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.cmdInBenhAn, "Nhấn vào đây để in bệnh án");
			this.cmdInBenhAn.UseVisualStyleBackColor = true;
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdDelete.Location = new global::System.Drawing.Point(807, 10);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(140, 38);
			this.cmdDelete.TabIndex = 114;
			this.cmdDelete.Text = "Xóa Bệnh Án";
			this.cmdDelete.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.SetToolTip(this.cmdDelete, "Nhấn vào đây để xóa bệnh án");
			this.cmdDelete.UseVisualStyleBackColor = true;
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 707);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+S: Lưu lại";
			uistatusBarPanel.Width = 93;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Esc: Thoát Form";
			uistatusBarPanel2.Width = 105;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel3.FormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			uistatusBarPanel3.Key = "MSG";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Thông báo:";
			uistatusBarPanel3.Width = 77;
			uistatusBarPanel4.Alignment = global::System.Windows.Forms.HorizontalAlignment.Right;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel4.FormatStyle.ForeColor = global::System.Drawing.Color.Red;
			uistatusBarPanel4.Key = "DacoBA";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Msg";
			uistatusBarPanel4.Width = 39;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1008, 23);
			this.uiStatusBar1.TabIndex = 593;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.pnlBottom.Controls.Add(this.cmdConfig);
			this.pnlBottom.Controls.Add(this.cmdSave);
			this.pnlBottom.Controls.Add(this.cmdInBenhAn);
			this.pnlBottom.Controls.Add(this.cmdDelete);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 654);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(1008, 53);
			this.pnlBottom.TabIndex = 594;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(962, 9);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(43, 37);
			this.cmdConfig.TabIndex = 115;
			this.cmdConfig.TabStop = false;
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Controls.Add(this.tabPage3);
			this.tabControl1.Controls.Add(this.tabPage4);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1008, 654);
			this.tabControl1.TabIndex = 595;
			this.tabControl1.TabStop = false;
			this.tabPage1.AutoScroll = true;
			this.tabPage1.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(1000, 625);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "I. THÔNG TIN BỆNH NHÂN";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.tabPage2.AutoScroll = true;
			this.tabPage2.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(1000, 625);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "II. LÝ DO VÀO VIỆN";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.tabPage3.AutoScroll = true;
			this.tabPage3.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new global::System.Drawing.Size(1000, 625);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "III. HỎI BỆNH";
			this.tabPage3.UseVisualStyleBackColor = true;
			this.tabPage4.AutoScroll = true;
			this.tabPage4.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage4.Name = "tabPage4";
			this.tabPage4.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage4.Size = new global::System.Drawing.Size(1000, 625);
			this.tabPage4.TabIndex = 3;
			this.tabPage4.Text = "IV. KHÁM BỆNH";
			this.tabPage4.UseVisualStyleBackColor = true;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.tabControl1);
			base.Controls.Add(this.pnlBottom);
			base.Controls.Add(this.uiStatusBar1);
			base.KeyPreview = true;
			base.MinimizeBox = false;
			base.Name = "frm_BENHAN_NGOAITRU";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BỆNH ÁN ĐÁI THÁO ĐƯỜNG";
			base.Load += new global::System.EventHandler(this.frm_BENHAN_NGOAITRU_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_BENHAN_NGOAITRU_KeyDown);
			this.pnlBottom.ResumeLayout(false);
			this.tabControl1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000B12 RID: 2834
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000B13 RID: 2835
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000B14 RID: 2836
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04000B15 RID: 2837
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x04000B16 RID: 2838
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x04000B17 RID: 2839
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000B18 RID: 2840
		private global::System.Windows.Forms.Button cmdInBenhAn;

		// Token: 0x04000B19 RID: 2841
		private global::System.Windows.Forms.Button cmdDelete;

		// Token: 0x04000B1A RID: 2842
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04000B1B RID: 2843
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04000B1C RID: 2844
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x04000B1D RID: 2845
		private global::System.Windows.Forms.TabPage tabPage3;

		// Token: 0x04000B1E RID: 2846
		private global::System.Windows.Forms.TabPage tabPage4;
	}
}
