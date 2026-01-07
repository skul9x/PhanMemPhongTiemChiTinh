namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010A RID: 266
	public partial class frm_dmuc_diachinh : global::System.Windows.Forms.Form
	{
		// Token: 0x06001BF1 RID: 7153 RVA: 0x0036DF78 File Offset: 0x0036C178
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0036DFB0 File Offset: 0x0036C1B0
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_diachinh));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdNew = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdEdit = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdPrint = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboLoaiDiachinh = new global::System.Windows.Forms.ComboBox();
			this.cboSurvery = new global::System.Windows.Forms.ComboBox();
			this.gridEXPrintDocument1 = new global::Janus.Windows.GridEX.GridEXPrintDocument();
			this.grdSurveys = new global::Janus.Windows.GridEX.GridEX();
			this.printPreviewDialog1 = new global::System.Windows.Forms.PrintPreviewDialog();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.lbldiachinh = new global::System.Windows.Forms.Label();
			this.cmdRefresh = new global::System.Windows.Forms.ToolStripButton();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdSurveys).BeginInit();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.cmdPrint,
				this.cmdRefresh,
				this.toolStripButton1
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1008, 39);
			this.sysColor.TabIndex = 4;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(144, 36);
			this.cmdNew.Text = "&Thêm mới (Ctrl+N)";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdEdit.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(106, 36);
			this.cmdEdit.Text = "&Sửa(Ctrl+E)";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(102, 36);
			this.cmdDelete.Text = "&Xoá(Ctrl+D)";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdPrint.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(141, 36);
			this.cmdPrint.Text = "&In danh sách(F4)";
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.toolStripButton1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.toolStripButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(99, 36);
			this.toolStripButton1.Text = "Thoát(Esc)";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
			this.uiGroupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.uiGroupBox1.Controls.Add(this.lbldiachinh);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.cboLoaiDiachinh);
			this.uiGroupBox1.Controls.Add(this.cboSurvery);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 61);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin tìm kiếm";
			this.cboLoaiDiachinh.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLoaiDiachinh.FormattingEnabled = true;
			this.cboLoaiDiachinh.Items.AddRange(new object[]
			{
				"Tất cả",
				"Tỉnh/Thành phố",
				"Quận/Huyện",
				"Xã/Phường"
			});
			this.cboLoaiDiachinh.Location = new global::System.Drawing.Point(112, 29);
			this.cboLoaiDiachinh.Name = "cboLoaiDiachinh";
			this.cboLoaiDiachinh.Size = new global::System.Drawing.Size(142, 24);
			this.cboLoaiDiachinh.TabIndex = 13;
			this.cboLoaiDiachinh.SelectedIndexChanged += new global::System.EventHandler(this.cboLoaiDiachinh_SelectedIndexChanged);
			this.cboSurvery.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSurvery.Enabled = false;
			this.cboSurvery.FormattingEnabled = true;
			this.cboSurvery.Location = new global::System.Drawing.Point(410, 29);
			this.cboSurvery.Name = "cboSurvery";
			this.cboSurvery.Size = new global::System.Drawing.Size(364, 24);
			this.cboSurvery.TabIndex = 0;
			this.gridEXPrintDocument1.FitColumns = global::Janus.Windows.GridEX.FitColumnsMode.SizingColumns;
			this.gridEXPrintDocument1.GridEX = this.grdSurveys;
			this.grdSurveys.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdSurveys.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdSurveys_DesignTimeLayout.LayoutString");
			this.grdSurveys.DesignTimeLayout = gridEXLayout;
			this.grdSurveys.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdSurveys.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdSurveys.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdSurveys.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdSurveys.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdSurveys.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdSurveys.GroupByBoxVisible = false;
			this.grdSurveys.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdSurveys.Location = new global::System.Drawing.Point(3, 16);
			this.grdSurveys.Name = "grdSurveys";
			this.grdSurveys.RecordNavigator = true;
			this.grdSurveys.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdSurveys.Size = new global::System.Drawing.Size(1002, 588);
			this.grdSurveys.TabIndex = 13;
			this.grdSurveys.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.printPreviewDialog1.AutoScrollMargin = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new global::System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.gridEXPrintDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("printPreviewDialog1.Icon");
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(3, 604);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: thêm mới";
			uistatusBarPanel.Width = 117;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+E: sửa thông tin ";
			uistatusBarPanel2.Width = 142;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D: xóa thông tin ";
			uistatusBarPanel3.Width = 140;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Esc:Thoát Form hiện tại";
			uistatusBarPanel4.Width = 155;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1002, 23);
			this.uiStatusBar2.TabIndex = 12;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.groupBox1.Controls.Add(this.grdSurveys);
			this.groupBox1.Controls.Add(this.uiStatusBar2);
			this.groupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.groupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.groupBox1.Location = new global::System.Drawing.Point(0, 100);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(1008, 630);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin  địa chính";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 32);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(88, 16);
			this.label1.TabIndex = 14;
			this.label1.Text = "Loại địa chính";
			this.lbldiachinh.AutoSize = true;
			this.lbldiachinh.Location = new global::System.Drawing.Point(282, 32);
			this.lbldiachinh.Name = "lbldiachinh";
			this.lbldiachinh.Size = new global::System.Drawing.Size(117, 16);
			this.lbldiachinh.TabIndex = 15;
			this.lbldiachinh.Text = "Địa chính cấp trên:";
			this.cmdRefresh.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.cmdRefresh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdRefresh.Image");
			this.cmdRefresh.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdRefresh.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdRefresh.Name = "cmdRefresh";
			this.cmdRefresh.Size = new global::System.Drawing.Size(88, 36);
			this.cmdRefresh.Text = "Refresh";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.Name = "frm_dmuc_diachinh";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin địa chính";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmuc_diachinh_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_dmuc_diachinh_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdSurveys).EndInit();
			this.groupBox1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002DAC RID: 11692
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002DAD RID: 11693
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002DAE RID: 11694
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04002DAF RID: 11695
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04002DB0 RID: 11696
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04002DB1 RID: 11697
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04002DB2 RID: 11698
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04002DB3 RID: 11699
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04002DB4 RID: 11700
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04002DB5 RID: 11701
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002DB6 RID: 11702
		private global::System.Windows.Forms.ComboBox cboSurvery;

		// Token: 0x04002DB7 RID: 11703
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04002DB8 RID: 11704
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04002DB9 RID: 11705
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04002DBA RID: 11706
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x04002DBB RID: 11707
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04002DBC RID: 11708
		private global::Janus.Windows.GridEX.GridEX grdSurveys;

		// Token: 0x04002DBD RID: 11709
		private global::System.Windows.Forms.ComboBox cboLoaiDiachinh;

		// Token: 0x04002DBE RID: 11710
		private global::System.Windows.Forms.Label lbldiachinh;

		// Token: 0x04002DBF RID: 11711
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002DC0 RID: 11712
		private global::System.Windows.Forms.ToolStripButton cmdRefresh;
	}
}
