namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000105 RID: 261
	public partial class frm_dmuc_nhanvien : global::System.Windows.Forms.Form
	{
		// Token: 0x06001B82 RID: 7042 RVA: 0x00362B44 File Offset: 0x00360D44
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00362B7C File Offset: 0x00360D7C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmuc_nhanvien));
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
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboParent = new global::System.Windows.Forms.ComboBox();
			this.cboDepartment = new global::System.Windows.Forms.ComboBox();
			this.chknoUID = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboStaffType = new global::System.Windows.Forms.ComboBox();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdGanSysTrinhKy = new global::System.Windows.Forms.ToolStripMenuItem();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdStaffList = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdStaffList).BeginInit();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.toolStripButton1
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(979, 39);
			this.sysColor.TabIndex = 4;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(144, 36);
			this.cmdNew.Text = "Thêm mới (Ctrl+N)";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdEdit.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(107, 36);
			this.cmdEdit.Text = "Sửa(Ctrl+E)";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdDelete.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(107, 36);
			this.cmdDelete.Text = "Xoá(Ctrl+D)";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.toolStripButton1.Font = new global::System.Drawing.Font("Tahoma", 9f);
			this.toolStripButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(104, 36);
			this.toolStripButton1.Text = "Thoát(Esc)";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
			this.uiGroupBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboParent);
			this.uiGroupBox1.Controls.Add(this.cboDepartment);
			this.uiGroupBox1.Controls.Add(this.chknoUID);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboStaffType);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(979, 75);
			this.uiGroupBox1.TabIndex = 5;
			this.uiGroupBox1.Text = "Thông tin tìm kiếm";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(376, 44);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(46, 15);
			this.label4.TabIndex = 18;
			this.label4.Text = "Phòng:";
			this.cboParent.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboParent.FormattingEnabled = true;
			this.cboParent.Location = new global::System.Drawing.Point(108, 41);
			this.cboParent.Name = "cboParent";
			this.cboParent.Size = new global::System.Drawing.Size(262, 23);
			this.cboParent.TabIndex = 17;
			this.cboParent.SelectedIndexChanged += new global::System.EventHandler(this.cboParent_SelectedIndexChanged);
			this.cboDepartment.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDepartment.FormattingEnabled = true;
			this.cboDepartment.Location = new global::System.Drawing.Point(422, 41);
			this.cboDepartment.Name = "cboDepartment";
			this.cboDepartment.Size = new global::System.Drawing.Size(190, 23);
			this.cboDepartment.TabIndex = 11;
			this.chknoUID.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("chknoUID.Image");
			this.chknoUID.Location = new global::System.Drawing.Point(422, 15);
			this.chknoUID.Name = "chknoUID";
			this.chknoUID.Size = new global::System.Drawing.Size(195, 23);
			this.chknoUID.TabIndex = 13;
			this.chknoUID.Text = "Chưa gán tên đăng nhập";
			this.chknoUID.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdSearch.ActiveFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(672, 25);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(168, 38);
			this.cmdSearch.TabIndex = 10;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.cmdSearch.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 49);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(39, 15);
			this.label1.TabIndex = 7;
			this.label1.Text = "Khoa:";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(7, 20);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(91, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "Kiểu nhân viên:";
			this.cboStaffType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboStaffType.FormattingEnabled = true;
			this.cboStaffType.Location = new global::System.Drawing.Point(108, 16);
			this.cboStaffType.Name = "cboStaffType";
			this.cboStaffType.Size = new global::System.Drawing.Size(262, 23);
			this.cboStaffType.TabIndex = 4;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdGanSysTrinhKy
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(139, 26);
			this.contextMenuStrip1.Opening += new global::System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
			this.cmdGanSysTrinhKy.Name = "cmdGanSysTrinhKy";
			this.cmdGanSysTrinhKy.Size = new global::System.Drawing.Size(138, 22);
			this.cmdGanSysTrinhKy.Text = "Gán trình ký";
			this.cmdGanSysTrinhKy.Click += new global::System.EventHandler(this.cmdGanSysTrinhKy_Click);
			this.uiGroupBox2.Controls.Add(this.grdStaffList);
			this.uiGroupBox2.Controls.Add(this.uiStatusBar2);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 114);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(979, 486);
			this.uiGroupBox2.TabIndex = 8;
			this.uiGroupBox2.Text = "Thông tin nhân viên";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdStaffList.BuiltInTextsData = componentResourceManager.GetString("grdStaffList.BuiltInTextsData");
			this.grdStaffList.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdStaffList_DesignTimeLayout.LayoutString");
			this.grdStaffList.DesignTimeLayout = gridEXLayout;
			this.grdStaffList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdStaffList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdStaffList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdStaffList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdStaffList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdStaffList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.grdStaffList.GroupByBoxVisible = false;
			this.grdStaffList.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Red;
			this.grdStaffList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdStaffList.Location = new global::System.Drawing.Point(3, 17);
			this.grdStaffList.Name = "grdStaffList";
			this.grdStaffList.RecordNavigator = true;
			this.grdStaffList.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowPosition;
			this.grdStaffList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdStaffList.Size = new global::System.Drawing.Size(973, 443);
			this.grdStaffList.TabIndex = 14;
			this.grdStaffList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdStaffList.DoubleClick += new global::System.EventHandler(this.grdStaffList_DoubleClick);
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(3, 460);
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
			this.uiStatusBar2.Size = new global::System.Drawing.Size(973, 23);
			this.uiStatusBar2.TabIndex = 13;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(979, 600);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.sysColor);
			this.Font = new global::System.Drawing.Font("Tahoma", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_dmuc_nhanvien";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách nhân viên";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmuc_nhanvien_Load);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdStaffList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002CF2 RID: 11506
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002CF3 RID: 11507
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002CF4 RID: 11508
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04002CF5 RID: 11509
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04002CF6 RID: 11510
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04002CF7 RID: 11511
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04002CF8 RID: 11512
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04002CF9 RID: 11513
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04002CFA RID: 11514
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04002CFB RID: 11515
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002CFC RID: 11516
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04002CFD RID: 11517
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002CFE RID: 11518
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002CFF RID: 11519
		private global::System.Windows.Forms.ComboBox cboStaffType;

		// Token: 0x04002D00 RID: 11520
		private global::System.Windows.Forms.ComboBox cboDepartment;

		// Token: 0x04002D01 RID: 11521
		private global::Janus.Windows.EditControls.UICheckBox chknoUID;

		// Token: 0x04002D02 RID: 11522
		private global::System.Windows.Forms.ComboBox cboParent;

		// Token: 0x04002D03 RID: 11523
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04002D04 RID: 11524
		private global::System.Windows.Forms.ToolStripMenuItem cmdGanSysTrinhKy;

		// Token: 0x04002D05 RID: 11525
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04002D06 RID: 11526
		private global::Janus.Windows.GridEX.GridEX grdStaffList;

		// Token: 0x04002D07 RID: 11527
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x04002D08 RID: 11528
		private global::System.Windows.Forms.Label label4;
	}
}
