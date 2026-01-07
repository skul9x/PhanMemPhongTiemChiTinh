namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000112 RID: 274
	public partial class frm_dmuc_benh : global::System.Windows.Forms.Form
	{
		// Token: 0x06001C98 RID: 7320 RVA: 0x0037E66C File Offset: 0x0037C86C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x0037E6A4 File Offset: 0x0037C8A4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_benh));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdNew = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdEdit = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSaveAll = new global::System.Windows.Forms.ToolStripButton();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdPrint = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtDieaseName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtDieaseCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboDieaseType = new global::System.Windows.Forms.ComboBox();
			this.printPreviewDialog1 = new global::System.Windows.Forms.PrintPreviewDialog();
			this.gridEXPrintDocument1 = new global::Janus.Windows.GridEX.GridEXPrintDocument();
			this.grdDiease = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDiease).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.sysColor.Font = new global::System.Drawing.Font("Tahoma", 8f);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdSaveAll,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.cmdPrint,
				this.toolStripButton1
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(852, 39);
			this.sysColor.TabIndex = 3;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(119, 36);
			this.cmdNew.Text = "&Thêm mới (Ctrl+N)";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdEdit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(96, 36);
			this.cmdEdit.Text = "&Sửa(Ctrl+E)";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdSaveAll.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveAll.Image");
			this.cmdSaveAll.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSaveAll.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSaveAll.Name = "cmdSaveAll";
			this.cmdSaveAll.Size = new global::System.Drawing.Size(89, 36);
			this.cmdSaveAll.Text = "&Cập nhập";
			this.cmdSaveAll.Visible = false;
			this.cmdSaveAll.Click += new global::System.EventHandler(this.cmdSaveAll_Click);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(89, 36);
			this.cmdDelete.Text = "&Xoá(Ctrl+D)";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.cmdPrint.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdPrint.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(105, 36);
			this.cmdPrint.Text = "In danh sách";
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.toolStripButton1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStripButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(95, 36);
			this.toolStripButton1.Text = "Thoát(Esc)";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
			this.uiGroupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtDieaseName);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtDieaseCode);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboDieaseType);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(852, 75);
			this.uiGroupBox1.TabIndex = 4;
			this.uiGroupBox1.Text = "&Thông tin tìm kiếm";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(666, 22);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(168, 43);
			this.cmdSearch.TabIndex = 10;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(328, 49);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(53, 13);
			this.label2.TabIndex = 9;
			this.label2.Text = "&Tên bệnh";
			this.txtDieaseName.Location = new global::System.Drawing.Point(397, 43);
			this.txtDieaseName.Name = "txtDieaseName";
			this.txtDieaseName.Size = new global::System.Drawing.Size(216, 20);
			this.txtDieaseName.TabIndex = 8;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(16, 49);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(49, 13);
			this.label1.TabIndex = 7;
			this.label1.Text = "&Mã bệnh";
			this.txtDieaseCode.Location = new global::System.Drawing.Point(91, 43);
			this.txtDieaseCode.Name = "txtDieaseCode";
			this.txtDieaseCode.Size = new global::System.Drawing.Size(216, 20);
			this.txtDieaseCode.TabIndex = 6;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(16, 25);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(55, 13);
			this.label3.TabIndex = 5;
			this.label3.Text = "&Kiểu bệnh";
			this.cboDieaseType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDieaseType.FormattingEnabled = true;
			this.cboDieaseType.Location = new global::System.Drawing.Point(91, 19);
			this.cboDieaseType.Name = "cboDieaseType";
			this.cboDieaseType.Size = new global::System.Drawing.Size(522, 21);
			this.cboDieaseType.TabIndex = 4;
			this.printPreviewDialog1.AutoScrollMargin = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new global::System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.gridEXPrintDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("printPreviewDialog1.Icon");
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			this.gridEXPrintDocument1.FitColumns = global::Janus.Windows.GridEX.FitColumnsMode.SizingColumns;
			this.gridEXPrintDocument1.GridEX = this.grdDiease;
			this.grdDiease.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdDiease_DesignTimeLayout.LayoutString");
			this.grdDiease.DesignTimeLayout = gridEXLayout;
			this.grdDiease.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDiease.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDiease.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdDiease.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdDiease.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDiease.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grdDiease.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdDiease.GroupByBoxVisible = false;
			this.grdDiease.GroupMode = global::Janus.Windows.GridEX.GroupMode.Collapsed;
			this.grdDiease.GroupRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(128, 255, 255);
			this.grdDiease.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdDiease.Location = new global::System.Drawing.Point(3, 18);
			this.grdDiease.Name = "grdDiease";
			this.grdDiease.RecordNavigator = true;
			this.grdDiease.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDiease.Size = new global::System.Drawing.Size(846, 379);
			this.grdDiease.TabIndex = 12;
			this.grdDiease.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdDiease.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdDiease.CellUpdated += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdDiease_CellUpdated);
			this.grdDiease.UpdatingCell += new global::Janus.Windows.GridEX.UpdatingCellEventHandler(this.grdDiease_UpdatingCell);
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 514);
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
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F4: in danh sách";
			uistatusBarPanel4.Width = 110;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Esc:Thoát Form hiện tại";
			uistatusBarPanel5.Width = 144;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(852, 23);
			this.uiStatusBar2.TabIndex = 10;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.uiGroupBox2.Controls.Add(this.grdDiease);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 114);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(852, 400);
			this.uiGroupBox2.TabIndex = 11;
			this.uiGroupBox2.Text = "&Thông tin hiển thị";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(852, 537);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiStatusBar2);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.Name = "frm_dmuc_benh";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách bệnh ICD-10";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmuc_benh_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_dmuc_benh_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDiease).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002EAD RID: 11949
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002EAE RID: 11950
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002EAF RID: 11951
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04002EB0 RID: 11952
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04002EB1 RID: 11953
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04002EB2 RID: 11954
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04002EB3 RID: 11955
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04002EB4 RID: 11956
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04002EB5 RID: 11957
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04002EB6 RID: 11958
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002EB7 RID: 11959
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002EB8 RID: 11960
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDieaseName;

		// Token: 0x04002EB9 RID: 11961
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002EBA RID: 11962
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDieaseCode;

		// Token: 0x04002EBB RID: 11963
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002EBC RID: 11964
		private global::System.Windows.Forms.ComboBox cboDieaseType;

		// Token: 0x04002EBD RID: 11965
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04002EBE RID: 11966
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04002EBF RID: 11967
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04002EC0 RID: 11968
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04002EC1 RID: 11969
		private global::System.Windows.Forms.ToolStripButton cmdSaveAll;

		// Token: 0x04002EC2 RID: 11970
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x04002EC3 RID: 11971
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04002EC4 RID: 11972
		private global::Janus.Windows.GridEX.GridEX grdDiease;
	}
}
