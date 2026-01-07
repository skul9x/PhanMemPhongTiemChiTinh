namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000110 RID: 272
	public partial class frm_dmuc_noiKCBBD : global::System.Windows.Forms.Form
	{
		// Token: 0x06001C6F RID: 7279 RVA: 0x0037B508 File Offset: 0x00379708
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x0037B540 File Offset: 0x00379740
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_noiKCBBD));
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
			this.toolStripButton2 = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.linkLabel1 = new global::System.Windows.Forms.LinkLabel();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtClinicName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtClinicCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboDieaseType = new global::System.Windows.Forms.ComboBox();
			this.printPreviewDialog1 = new global::System.Windows.Forms.PrintPreviewDialog();
			this.gridEXPrintDocument1 = new global::Janus.Windows.GridEX.GridEXPrintDocument();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdInsClinic = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdInsClinic).BeginInit();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.sysColor.Font = new global::System.Drawing.Font("Segoe UI", 8f);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.toolStripButton2,
				this.toolStripButton1
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(990, 39);
			this.sysColor.TabIndex = 4;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(127, 36);
			this.cmdNew.Text = "&Thêm mới (Ctrl+N)";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdEdit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(96, 36);
			this.cmdEdit.Text = "&Sửa(Ctrl+E)";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(89, 36);
			this.cmdDelete.Text = "&Xoá(Ctrl+D)";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.toolStripButton2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStripButton2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton2.Image");
			this.toolStripButton2.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton2.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton2.Name = "toolStripButton2";
			this.toolStripButton2.Size = new global::System.Drawing.Size(123, 36);
			this.toolStripButton2.Text = "&In danh sách(F4)";
			this.toolStripButton2.Click += new global::System.EventHandler(this.toolStripButton2_Click);
			this.toolStripButton1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStripButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(95, 36);
			this.toolStripButton1.Text = "Thoát(Esc)";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
			this.uiGroupBox1.BackColor = global::System.Drawing.Color.Silver;
			this.uiGroupBox1.Controls.Add(this.linkLabel1);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtClinicName);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtClinicCode);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboDieaseType);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(990, 74);
			this.uiGroupBox1.TabIndex = 5;
			this.uiGroupBox1.Text = "&Thông tin tìm kiếm";
			this.linkLabel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.linkLabel1.AutoSize = true;
			this.linkLabel1.Location = new global::System.Drawing.Point(732, 51);
			this.linkLabel1.Name = "linkLabel1";
			this.linkLabel1.Size = new global::System.Drawing.Size(45, 13);
			this.linkLabel1.TabIndex = 11;
			this.linkLabel1.TabStop = true;
			this.linkLabel1.Text = "&Chọn lại";
			this.linkLabel1.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(846, 13);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(132, 58);
			this.cmdSearch.TabIndex = 3;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(334, 50);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(65, 13);
			this.label2.TabIndex = 9;
			this.label2.Text = "&Tên KCBBĐ";
			this.txtClinicName.Location = new global::System.Drawing.Point(423, 44);
			this.txtClinicName.Name = "txtClinicName";
			this.txtClinicName.Size = new global::System.Drawing.Size(216, 20);
			this.txtClinicName.TabIndex = 2;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(22, 50);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(61, 13);
			this.label1.TabIndex = 7;
			this.label1.Text = "&Mã KCBBĐ";
			this.txtClinicCode.Location = new global::System.Drawing.Point(105, 44);
			this.txtClinicCode.Name = "txtClinicCode";
			this.txtClinicCode.Size = new global::System.Drawing.Size(216, 20);
			this.txtClinicCode.TabIndex = 1;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(22, 17);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(59, 13);
			this.label3.TabIndex = 5;
			this.label3.Text = "&Thành phố";
			this.cboDieaseType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDieaseType.FormattingEnabled = true;
			this.cboDieaseType.Location = new global::System.Drawing.Point(105, 19);
			this.cboDieaseType.Name = "cboDieaseType";
			this.cboDieaseType.Size = new global::System.Drawing.Size(534, 21);
			this.cboDieaseType.TabIndex = 0;
			this.printPreviewDialog1.AutoScrollMargin = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new global::System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.gridEXPrintDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("printPreviewDialog1.Icon");
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			this.gridEXPrintDocument1.FitColumns = global::Janus.Windows.GridEX.FitColumnsMode.SizingColumns;
			this.uiGroupBox2.Controls.Add(this.grdInsClinic);
			this.uiGroupBox2.Controls.Add(this.uiStatusBar2);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 113);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(990, 479);
			this.uiGroupBox2.TabIndex = 7;
			this.uiGroupBox2.Text = "&Thông tin hiển thị";
			this.grdInsClinic.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin nơi khám chữa bệnh ban đầu</FilterRowInfoText></LocalizableData>";
			this.grdInsClinic.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdInsClinic_DesignTimeLayout.LayoutString");
			this.grdInsClinic.DesignTimeLayout = gridEXLayout;
			this.grdInsClinic.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdInsClinic.DynamicFiltering = true;
			this.grdInsClinic.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdInsClinic.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdInsClinic.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.grdInsClinic.FilterRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdInsClinic.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdInsClinic.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdInsClinic.GroupByBoxVisible = false;
			this.grdInsClinic.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdInsClinic.Location = new global::System.Drawing.Point(3, 18);
			this.grdInsClinic.Name = "grdInsClinic";
			this.grdInsClinic.RecordNavigator = true;
			this.grdInsClinic.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdInsClinic.Size = new global::System.Drawing.Size(984, 435);
			this.grdInsClinic.TabIndex = 0;
			this.grdInsClinic.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(3, 453);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: thêm mới";
			uistatusBarPanel.Width = 107;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+E: sửa thông tin ";
			uistatusBarPanel2.Width = 127;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D: xóa thông tin ";
			uistatusBarPanel3.Width = 128;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Esc:Thoát Form hiện tại";
			uistatusBarPanel4.Width = 144;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(984, 23);
			this.uiStatusBar2.TabIndex = 9;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(990, 592);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.Name = "frm_dmuc_noiKCBBD";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin nơi khám chữa bệnh ban đầu";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmuc_noiKCBBD_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_dmuc_noiKCBBD_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdInsClinic).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002E7D RID: 11901
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002E7E RID: 11902
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002E7F RID: 11903
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04002E80 RID: 11904
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04002E81 RID: 11905
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04002E82 RID: 11906
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04002E83 RID: 11907
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04002E84 RID: 11908
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04002E85 RID: 11909
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04002E86 RID: 11910
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002E87 RID: 11911
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04002E88 RID: 11912
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002E89 RID: 11913
		private global::Janus.Windows.GridEX.EditControls.EditBox txtClinicName;

		// Token: 0x04002E8A RID: 11914
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002E8B RID: 11915
		private global::Janus.Windows.GridEX.EditControls.EditBox txtClinicCode;

		// Token: 0x04002E8C RID: 11916
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002E8D RID: 11917
		private global::System.Windows.Forms.ComboBox cboDieaseType;

		// Token: 0x04002E8E RID: 11918
		private global::System.Windows.Forms.LinkLabel linkLabel1;

		// Token: 0x04002E8F RID: 11919
		private global::System.Windows.Forms.ToolStripButton toolStripButton2;

		// Token: 0x04002E90 RID: 11920
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04002E91 RID: 11921
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04002E92 RID: 11922
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04002E93 RID: 11923
		private global::Janus.Windows.GridEX.GridEX grdInsClinic;

		// Token: 0x04002E94 RID: 11924
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;
	}
}
