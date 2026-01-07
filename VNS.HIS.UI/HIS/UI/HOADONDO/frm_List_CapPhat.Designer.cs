namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000BB RID: 187
	public partial class frm_List_CapPhat : global::System.Windows.Forms.Form
	{
		// Token: 0x06000F98 RID: 3992 RVA: 0x001E5524 File Offset: 0x001E3724
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x001E555C File Offset: 0x001E375C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.HOADONDO.frm_List_CapPhat));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdPrint = new global::System.Windows.Forms.ToolStripButton();
			this.cmdThoat = new global::System.Windows.Forms.ToolStripButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdCapPhat = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdLog = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkFromDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.cboTrang_Thai = new global::Janus.Windows.EditControls.UIComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboStaff = new global::Janus.Windows.EditControls.UIComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.dtpToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.dtpFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtSerie_Cuoi = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtSerie_Dau = new global::System.Windows.Forms.TextBox();
			this.lblintOrder = new global::System.Windows.Forms.Label();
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
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.gridEX1 = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.tsmTachHDon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmChuyenHDon = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmSua = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmXoa = new global::System.Windows.Forms.ToolStripMenuItem();
			this.sysColor.SuspendLayout();
			this.panel1.SuspendLayout();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdCapPhat).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdLog).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.gridEX1).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdPrint,
				this.cmdThoat
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1007, 39);
			this.sysColor.TabIndex = 2;
			this.sysColor.Text = "toolStrip1";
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
			this.cmdThoat.Size = new global::System.Drawing.Size(102, 36);
			this.cmdThoat.Text = "Thoát(Esc)";
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Controls.Add(this.uiGroupBox1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 39);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1007, 557);
			this.panel1.TabIndex = 3;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 83);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer1.Size = new global::System.Drawing.Size(1007, 474);
			this.splitContainer1.SplitterDistance = 589;
			this.splitContainer1.TabIndex = 37;
			this.uiGroupBox2.Controls.Add(this.grdCapPhat);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(589, 474);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Danh sách cấp phát";
			this.grdCapPhat.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdCapPhat.AlternatingColors = true;
			this.grdCapPhat.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdCapPhat_DesignTimeLayout.LayoutString");
			this.grdCapPhat.DesignTimeLayout = gridEXLayout;
			this.grdCapPhat.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdCapPhat.DynamicFiltering = true;
			this.grdCapPhat.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdCapPhat.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdCapPhat.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdCapPhat.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdCapPhat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdCapPhat.GroupByBoxVisible = false;
			this.grdCapPhat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdCapPhat.Location = new global::System.Drawing.Point(3, 16);
			this.grdCapPhat.Name = "grdCapPhat";
			this.grdCapPhat.RecordNavigator = true;
			this.grdCapPhat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdCapPhat.Size = new global::System.Drawing.Size(583, 455);
			this.grdCapPhat.TabIndex = 36;
			this.grdCapPhat.SelectionChanged += new global::System.EventHandler(this.grdCapPhat_SelectionChanged);
			this.uiGroupBox3.Controls.Add(this.grdLog);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(414, 474);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "Hóa đơn sử dụng";
			this.grdLog.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdLog.AlternatingColors = true;
			this.grdLog.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin</FilterRowInfoText></LocalizableData>";
			this.grdLog.ContextMenuStrip = this.contextMenuStrip1;
			this.grdLog.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdLog_DesignTimeLayout.LayoutString");
			this.grdLog.DesignTimeLayout = gridEXLayout2;
			this.grdLog.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdLog.DynamicFiltering = true;
			this.grdLog.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdLog.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdLog.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdLog.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdLog.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdLog.GroupByBoxVisible = false;
			this.grdLog.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdLog.Location = new global::System.Drawing.Point(3, 16);
			this.grdLog.Name = "grdLog";
			this.grdLog.RecordNavigator = true;
			this.grdLog.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdLog.Size = new global::System.Drawing.Size(408, 455);
			this.grdLog.TabIndex = 35;
			this.uiGroupBox1.Controls.Add(this.chkFromDate);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.cboTrang_Thai);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboStaff);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.dtpToDate);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.dtpFromDate);
			this.uiGroupBox1.Controls.Add(this.txtSerie_Cuoi);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtSerie_Dau);
			this.uiGroupBox1.Controls.Add(this.lblintOrder);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1007, 83);
			this.uiGroupBox1.TabIndex = 5;
			this.uiGroupBox1.Text = "&Thông tin tìm kiếm";
			this.chkFromDate.Font = new global::System.Drawing.Font("Arial", 10f);
			this.chkFromDate.Location = new global::System.Drawing.Point(464, 18);
			this.chkFromDate.Name = "chkFromDate";
			this.chkFromDate.Size = new global::System.Drawing.Size(75, 23);
			this.chkFromDate.TabIndex = 79;
			this.chkFromDate.Text = "Từ ngày";
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Location = new global::System.Drawing.Point(886, 19);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(115, 49);
			this.cmdSearch.TabIndex = 78;
			this.cmdSearch.Text = "Tìm kiếm";
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.cboTrang_Thai.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboTrang_Thai.Location = new global::System.Drawing.Point(401, 46);
			this.cboTrang_Thai.Name = "cboTrang_Thai";
			this.cboTrang_Thai.Size = new global::System.Drawing.Size(198, 20);
			this.cboTrang_Thai.TabIndex = 76;
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(322, 48);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(72, 16);
			this.label5.TabIndex = 77;
			this.label5.Text = "Trạng thái";
			this.cboStaff.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboStaff.Location = new global::System.Drawing.Point(96, 46);
			this.cboStaff.Name = "cboStaff";
			this.cboStaff.Size = new global::System.Drawing.Size(220, 20);
			this.cboStaff.TabIndex = 72;
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(21, 48);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(71, 16);
			this.label6.TabIndex = 73;
			this.label6.Text = "Nhân viên";
			this.dtpToDate.DropDownCalendar.Name = "";
			this.dtpToDate.Location = new global::System.Drawing.Point(750, 19);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.Size = new global::System.Drawing.Size(124, 20);
			this.dtpToDate.TabIndex = 70;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(675, 21);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(69, 16);
			this.label2.TabIndex = 71;
			this.label2.Text = "Đến ngày";
			this.dtpFromDate.DropDownCalendar.Name = "";
			this.dtpFromDate.Location = new global::System.Drawing.Point(545, 19);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.Size = new global::System.Drawing.Size(124, 20);
			this.dtpFromDate.TabIndex = 66;
			this.txtSerie_Cuoi.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtSerie_Cuoi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie_Cuoi.Location = new global::System.Drawing.Point(318, 19);
			this.txtSerie_Cuoi.Name = "txtSerie_Cuoi";
			this.txtSerie_Cuoi.Size = new global::System.Drawing.Size(139, 21);
			this.txtSerie_Cuoi.TabIndex = 65;
			this.txtSerie_Cuoi.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(21, 21);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(69, 16);
			this.label4.TabIndex = 69;
			this.label4.Text = "Serie đầu";
			this.txtSerie_Dau.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtSerie_Dau.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie_Dau.Location = new global::System.Drawing.Point(96, 19);
			this.txtSerie_Dau.Name = "txtSerie_Dau";
			this.txtSerie_Dau.Size = new global::System.Drawing.Size(139, 21);
			this.txtSerie_Dau.TabIndex = 64;
			this.txtSerie_Dau.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lblintOrder.AutoSize = true;
			this.lblintOrder.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblintOrder.Location = new global::System.Drawing.Point(241, 21);
			this.lblintOrder.Name = "lblintOrder";
			this.lblintOrder.Size = new global::System.Drawing.Size(71, 16);
			this.lblintOrder.TabIndex = 67;
			this.lblintOrder.Text = "Serie cuối";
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
			this.tabPage2.Controls.Add(this.panel3);
			this.tabPage2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(999, 448);
			this.tabPage2.TabIndex = 0;
			this.tabPage2.Text = "LOG HÓA ĐƠN";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.panel3.Controls.Add(this.gridEX1);
			this.panel3.Controls.Add(this.uiStatusBar1);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new global::System.Drawing.Point(3, 3);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(993, 442);
			this.panel3.TabIndex = 1;
			this.gridEX1.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.gridEX1.AlternatingColors = true;
			this.gridEX1.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin</FilterRowInfoText></LocalizableData>";
			gridEXLayout3.LayoutString = componentResourceManager.GetString("gridEX1_DesignTimeLayout.LayoutString");
			this.gridEX1.DesignTimeLayout = gridEXLayout3;
			this.gridEX1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gridEX1.DynamicFiltering = true;
			this.gridEX1.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.gridEX1.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.gridEX1.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.gridEX1.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.gridEX1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.gridEX1.GroupByBoxVisible = false;
			this.gridEX1.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.gridEX1.Location = new global::System.Drawing.Point(0, 0);
			this.gridEX1.Name = "gridEX1";
			this.gridEX1.RecordNavigator = true;
			this.gridEX1.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.gridEX1.Size = new global::System.Drawing.Size(993, 419);
			this.gridEX1.TabIndex = 30;
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 419);
			this.uiStatusBar1.Name = "uiStatusBar1";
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
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(993, 23);
			this.uiStatusBar1.TabIndex = 28;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.tsmSua,
				this.tsmXoa,
				this.tsmTachHDon,
				this.tsmChuyenHDon
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(165, 114);
			this.tsmTachHDon.Name = "tsmTachHDon";
			this.tsmTachHDon.Size = new global::System.Drawing.Size(164, 22);
			this.tsmTachHDon.Text = "Tách Hóa đơn";
			this.tsmTachHDon.Click += new global::System.EventHandler(this.tsmTachHDon_Click);
			this.tsmChuyenHDon.Name = "tsmChuyenHDon";
			this.tsmChuyenHDon.Size = new global::System.Drawing.Size(164, 22);
			this.tsmChuyenHDon.Text = "Chuyển Hóa đơn";
			this.tsmSua.Name = "tsmSua";
			this.tsmSua.Size = new global::System.Drawing.Size(164, 22);
			this.tsmSua.Text = "Sửa";
			this.tsmXoa.Name = "tsmXoa";
			this.tsmXoa.Size = new global::System.Drawing.Size(164, 22);
			this.tsmXoa.Text = "Xóa";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1007, 596);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.Name = "frm_List_CapPhat";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "THÔNG TIN CẤP PHÁT";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_Log_RedInvoice_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_Log_RedInvoice_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdCapPhat).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdLog).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.gridEX1).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001A3E RID: 6718
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001A3F RID: 6719
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04001A40 RID: 6720
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04001A41 RID: 6721
		private global::System.Windows.Forms.ToolStripButton cmdThoat;

		// Token: 0x04001A42 RID: 6722
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001A43 RID: 6723
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

		// Token: 0x04001A44 RID: 6724
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

		// Token: 0x04001A45 RID: 6725
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

		// Token: 0x04001A46 RID: 6726
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04001A47 RID: 6727
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x04001A48 RID: 6728
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x04001A49 RID: 6729
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04001A4A RID: 6730
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

		// Token: 0x04001A4B RID: 6731
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;

		// Token: 0x04001A4C RID: 6732
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04001A4D RID: 6733
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04001A4E RID: 6734
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001A4F RID: 6735
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpFromDate;

		// Token: 0x04001A50 RID: 6736
		private global::System.Windows.Forms.TextBox txtSerie_Cuoi;

		// Token: 0x04001A51 RID: 6737
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001A52 RID: 6738
		private global::System.Windows.Forms.TextBox txtSerie_Dau;

		// Token: 0x04001A53 RID: 6739
		private global::System.Windows.Forms.Label lblintOrder;

		// Token: 0x04001A54 RID: 6740
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpToDate;

		// Token: 0x04001A55 RID: 6741
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001A56 RID: 6742
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001A57 RID: 6743
		private global::Janus.Windows.EditControls.UIComboBox cboTrang_Thai;

		// Token: 0x04001A58 RID: 6744
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001A59 RID: 6745
		private global::Janus.Windows.EditControls.UIComboBox cboStaff;

		// Token: 0x04001A5A RID: 6746
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04001A5B RID: 6747
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x04001A5C RID: 6748
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04001A5D RID: 6749
		private global::Janus.Windows.GridEX.GridEX gridEX1;

		// Token: 0x04001A5E RID: 6750
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001A5F RID: 6751
		private global::Janus.Windows.EditControls.UICheckBox chkFromDate;

		// Token: 0x04001A60 RID: 6752
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001A61 RID: 6753
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001A62 RID: 6754
		private global::Janus.Windows.GridEX.GridEX grdCapPhat;

		// Token: 0x04001A63 RID: 6755
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04001A64 RID: 6756
		private global::Janus.Windows.GridEX.GridEX grdLog;

		// Token: 0x04001A65 RID: 6757
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001A66 RID: 6758
		private global::System.Windows.Forms.ToolStripMenuItem tsmTachHDon;

		// Token: 0x04001A67 RID: 6759
		private global::System.Windows.Forms.ToolStripMenuItem tsmChuyenHDon;

		// Token: 0x04001A68 RID: 6760
		private global::System.Windows.Forms.ToolStripMenuItem tsmSua;

		// Token: 0x04001A69 RID: 6761
		private global::System.Windows.Forms.ToolStripMenuItem tsmXoa;
	}
}
