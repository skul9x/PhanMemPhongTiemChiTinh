namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000BC RID: 188
	public partial class frm_List_RedInvoice : global::System.Windows.Forms.Form
	{
		// Token: 0x06000FAE RID: 4014 RVA: 0x001E7C9C File Offset: 0x001E5E9C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x001E7CD4 File Offset: 0x001E5ED4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.HOADONDO.frm_List_RedInvoice));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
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
			this.cmdThoat = new global::System.Windows.Forms.ToolStripButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grpKhoaPhong = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdCapPhat = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.tsmKichHoat = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmHetHieuLuc = new global::System.Windows.Forms.ToolStripMenuItem();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdAllocate = new global::Janus.Windows.EditControls.UIButton();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.printPreviewDialog1 = new global::System.Windows.Forms.PrintPreviewDialog();
			this.gridEXPrintDocument1 = new global::Janus.Windows.GridEX.GridEXPrintDocument();
			this.dataGridViewTextBoxColumn1 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn2 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn3 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn4 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn5 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn6 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn7 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn8 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dataGridViewTextBoxColumn9 = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.sysColor.SuspendLayout();
			this.panel1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpKhoaPhong).BeginInit();
			this.grpKhoaPhong.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdCapPhat).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.SystemColors.Control;
			this.sysColor.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.cmdPrint,
				this.cmdThoat
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1059, 39);
			this.sysColor.TabIndex = 2;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(136, 36);
			this.cmdNew.Text = "&Thêm mới (Ctrl+N)";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 39);
			this.cmdEdit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(98, 36);
			this.cmdEdit.Text = "&Sửa(Ctrl+E)";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 39);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(99, 36);
			this.cmdDelete.Text = "&Xoá(Ctrl+D)";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 39);
			this.cmdPrint.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdPrint.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(135, 36);
			this.cmdPrint.Text = "&In danh sách(F4)";
			this.cmdThoat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThoat.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(94, 36);
			this.cmdThoat.Text = "Thoát(Esc)";
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.panel1.Controls.Add(this.tabControl1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 39);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1059, 557);
			this.panel1.TabIndex = 3;
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1059, 557);
			this.tabControl1.TabIndex = 4;
			this.tabPage1.Controls.Add(this.panel2);
			this.tabPage1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(1051, 528);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Quản lý thông tin hóa đơn đỏ";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.panel2.Controls.Add(this.grpKhoaPhong);
			this.panel2.Controls.Add(this.uiGroupBox1);
			this.panel2.Controls.Add(this.uiStatusBar2);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(3, 3);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1045, 522);
			this.panel2.TabIndex = 1;
			this.grpKhoaPhong.Controls.Add(this.grdList);
			this.grpKhoaPhong.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpKhoaPhong.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grpKhoaPhong.Location = new global::System.Drawing.Point(0, 0);
			this.grpKhoaPhong.Name = "grpKhoaPhong";
			this.grpKhoaPhong.Size = new global::System.Drawing.Size(518, 499);
			this.grpKhoaPhong.TabIndex = 31;
			this.grpKhoaPhong.Text = "&Hóa đơn";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.AlternatingColors = true;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 18);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(512, 478);
			this.grdList.TabIndex = 30;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.SelectionChanged += new global::System.EventHandler(this.grdList_SelectionChanged);
			this.uiGroupBox1.Controls.Add(this.grdCapPhat);
			this.uiGroupBox1.Controls.Add(this.uiGroupBox2);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(518, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(527, 499);
			this.uiGroupBox1.TabIndex = 30;
			this.uiGroupBox1.Text = "&Cấp phát";
			this.grdCapPhat.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdCapPhat.AlternatingColors = true;
			this.grdCapPhat.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin</FilterRowInfoText></LocalizableData>";
			this.grdCapPhat.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdCapPhat_DesignTimeLayout.LayoutString");
			this.grdCapPhat.DesignTimeLayout = gridEXLayout2;
			this.grdCapPhat.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdCapPhat.DynamicFiltering = true;
			this.grdCapPhat.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdCapPhat.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdCapPhat.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdCapPhat.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdCapPhat.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdCapPhat.GroupByBoxVisible = false;
			this.grdCapPhat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdCapPhat.Location = new global::System.Drawing.Point(3, 18);
			this.grdCapPhat.Name = "grdCapPhat";
			this.grdCapPhat.RecordNavigator = true;
			this.grdCapPhat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdCapPhat.Size = new global::System.Drawing.Size(521, 419);
			this.grdCapPhat.TabIndex = 32;
			this.grdCapPhat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdCapPhat.ColumnButtonClick += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grdCapPhat_ColumnButtonClick);
			this.grdCapPhat.DoubleClick += new global::System.EventHandler(this.grdCapPhat_DoubleClick);
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.tsmKichHoat,
				this.tsmHetHieuLuc
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(139, 48);
			this.contextMenuStrip1.Opening += new global::System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
			this.tsmKichHoat.Name = "tsmKichHoat";
			this.tsmKichHoat.Size = new global::System.Drawing.Size(138, 22);
			this.tsmKichHoat.Text = "Kích hoạt";
			this.tsmKichHoat.Click += new global::System.EventHandler(this.tsmKichHoat_Click);
			this.tsmHetHieuLuc.Name = "tsmHetHieuLuc";
			this.tsmHetHieuLuc.Size = new global::System.Drawing.Size(138, 22);
			this.tsmHetHieuLuc.Text = "Hết hiệu lực";
			this.tsmHetHieuLuc.Click += new global::System.EventHandler(this.tsmHetHieuLuc_Click);
			this.uiGroupBox2.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.uiGroupBox2.Controls.Add(this.cmdAllocate);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(3, 437);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(521, 59);
			this.uiGroupBox2.TabIndex = 31;
			this.uiGroupBox2.Text = "Chức năng";
			this.cmdAllocate.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAllocate.Location = new global::System.Drawing.Point(6, 19);
			this.cmdAllocate.Name = "cmdAllocate";
			this.cmdAllocate.Size = new global::System.Drawing.Size(133, 37);
			this.cmdAllocate.TabIndex = 0;
			this.cmdAllocate.Text = "&Cấp phát";
			this.cmdAllocate.Click += new global::System.EventHandler(this.cmdAllocate_Click);
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 499);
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
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1045, 23);
			this.uiStatusBar2.TabIndex = 28;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.printPreviewDialog1.AutoScrollMargin = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new global::System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new global::System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.gridEXPrintDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("printPreviewDialog1.Icon");
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			this.gridEXPrintDocument1.FitColumns = global::Janus.Windows.GridEX.FitColumnsMode.SizingColumns;
			this.dataGridViewTextBoxColumn1.DataPropertyName = "Department_ID";
			this.dataGridViewTextBoxColumn1.HeaderText = "ID";
			this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
			this.dataGridViewTextBoxColumn1.Width = 40;
			this.dataGridViewTextBoxColumn2.DataPropertyName = "Department_Name";
			this.dataGridViewTextBoxColumn2.HeaderText = "Tên khoa(phòng)";
			this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
			this.dataGridViewTextBoxColumn2.Width = 200;
			this.dataGridViewTextBoxColumn3.DataPropertyName = "Parent_Name";
			this.dataGridViewTextBoxColumn3.HeaderText = "Tên khoa(cấp trên)";
			this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
			this.dataGridViewTextBoxColumn3.Width = 200;
			this.dataGridViewTextBoxColumn4.DataPropertyName = "intOrder";
			this.dataGridViewTextBoxColumn4.HeaderText = "Thứ tự";
			this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
			this.dataGridViewTextBoxColumn4.Visible = false;
			this.dataGridViewTextBoxColumn4.Width = 80;
			this.dataGridViewTextBoxColumn5.HeaderText = "Miêu tả";
			this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
			this.dataGridViewTextBoxColumn5.Width = 200;
			this.dataGridViewTextBoxColumn6.DataPropertyName = "Parent_ID";
			this.dataGridViewTextBoxColumn6.HeaderText = "colParent_ID";
			this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
			this.dataGridViewTextBoxColumn6.Visible = false;
			this.dataGridViewTextBoxColumn7.DataPropertyName = "Dept_Type";
			this.dataGridViewTextBoxColumn7.HeaderText = "colDept_Type";
			this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
			this.dataGridViewTextBoxColumn7.Visible = false;
			this.dataGridViewTextBoxColumn8.DataPropertyName = "Speciality";
			this.dataGridViewTextBoxColumn8.HeaderText = "colSpeciality";
			this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
			this.dataGridViewTextBoxColumn8.Visible = false;
			this.dataGridViewTextBoxColumn9.DataPropertyName = "Dept_Fee";
			this.dataGridViewTextBoxColumn9.HeaderText = "colDept_Fee";
			this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
			this.dataGridViewTextBoxColumn9.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1059, 596);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.Name = "frm_List_RedInvoice";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý hóa đơn đỏ";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_List_RedInvoice_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_List_RedInvoice_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpKhoaPhong).EndInit();
			this.grpKhoaPhong.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdCapPhat).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001A6D RID: 6765
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001A6E RID: 6766
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04001A6F RID: 6767
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04001A70 RID: 6768
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04001A71 RID: 6769
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04001A72 RID: 6770
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04001A73 RID: 6771
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04001A74 RID: 6772
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04001A75 RID: 6773
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04001A76 RID: 6774
		private global::System.Windows.Forms.ToolStripButton cmdThoat;

		// Token: 0x04001A77 RID: 6775
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001A78 RID: 6776
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

		// Token: 0x04001A79 RID: 6777
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

		// Token: 0x04001A7A RID: 6778
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

		// Token: 0x04001A7B RID: 6779
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04001A7C RID: 6780
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x04001A7D RID: 6781
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x04001A7E RID: 6782
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04001A7F RID: 6783
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

		// Token: 0x04001A80 RID: 6784
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;

		// Token: 0x04001A81 RID: 6785
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04001A82 RID: 6786
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04001A83 RID: 6787
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04001A84 RID: 6788
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04001A85 RID: 6789
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001A86 RID: 6790
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;

		// Token: 0x04001A87 RID: 6791
		private global::Janus.Windows.EditControls.UIGroupBox grpKhoaPhong;

		// Token: 0x04001A88 RID: 6792
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001A89 RID: 6793
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001A8A RID: 6794
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001A8B RID: 6795
		private global::Janus.Windows.GridEX.GridEX grdCapPhat;

		// Token: 0x04001A8C RID: 6796
		private global::Janus.Windows.EditControls.UIButton cmdAllocate;

		// Token: 0x04001A8D RID: 6797
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001A8E RID: 6798
		private global::System.Windows.Forms.ToolStripMenuItem tsmKichHoat;

		// Token: 0x04001A8F RID: 6799
		private global::System.Windows.Forms.ToolStripMenuItem tsmHetHieuLuc;
	}
}
