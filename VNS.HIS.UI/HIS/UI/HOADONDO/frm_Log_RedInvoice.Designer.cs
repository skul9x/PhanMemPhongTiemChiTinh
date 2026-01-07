namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000BD RID: 189
	public partial class frm_Log_RedInvoice : global::System.Windows.Forms.Form
	{
		// Token: 0x06000FB9 RID: 4025 RVA: 0x001E9704 File Offset: 0x001E7904
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x001E973C File Offset: 0x001E793C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.HOADONDO.frm_Log_RedInvoice));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdPrintInvoice = new global::System.Windows.Forms.ToolStripButton();
			this.cmdPrint = new global::System.Windows.Forms.ToolStripButton();
			this.cmdThoat = new global::System.Windows.Forms.ToolStripButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabLog = new global::System.Windows.Forms.TabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkFromDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.cboTrang_Thai = new global::Janus.Windows.EditControls.UIComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cbo_LyDo = new global::Janus.Windows.EditControls.UIComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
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
			this.sysColor.SuspendLayout();
			this.panel1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabLog.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.gridEX1).BeginInit();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdPrintInvoice,
				this.cmdPrint,
				this.cmdThoat
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1007, 39);
			this.sysColor.TabIndex = 2;
			this.sysColor.Text = "toolStrip1";
			this.cmdPrintInvoice.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrintInvoice.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintInvoice.Image");
			this.cmdPrintInvoice.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdPrintInvoice.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdPrintInvoice.Name = "cmdPrintInvoice";
			this.cmdPrintInvoice.Size = new global::System.Drawing.Size(145, 36);
			this.cmdPrintInvoice.Text = "&In hóa đơn (Ctrl+P)";
			this.cmdPrintInvoice.Click += new global::System.EventHandler(this.cmdPrintInvoice_Click);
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
			this.panel1.Controls.Add(this.tabControl1);
			this.panel1.Controls.Add(this.uiGroupBox1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 39);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1007, 557);
			this.panel1.TabIndex = 3;
			this.tabControl1.Controls.Add(this.tabLog);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Location = new global::System.Drawing.Point(0, 83);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1007, 474);
			this.tabControl1.TabIndex = 6;
			this.tabLog.Controls.Add(this.panel2);
			this.tabLog.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabLog.Location = new global::System.Drawing.Point(4, 22);
			this.tabLog.Name = "tabLog";
			this.tabLog.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabLog.Size = new global::System.Drawing.Size(999, 448);
			this.tabLog.TabIndex = 0;
			this.tabLog.Text = "LOG HÓA ĐƠN";
			this.tabLog.UseVisualStyleBackColor = true;
			this.panel2.Controls.Add(this.grdList);
			this.panel2.Controls.Add(this.uiStatusBar2);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(3, 3);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(993, 442);
			this.panel2.TabIndex = 1;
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
			this.grdList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(993, 419);
			this.grdList.TabIndex = 30;
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(0, 419);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Esc:Thoát Form hiện tại";
			uistatusBarPanel.Width = 144;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(993, 23);
			this.uiStatusBar2.TabIndex = 28;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.uiGroupBox1.Controls.Add(this.chkFromDate);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.cboTrang_Thai);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cbo_LyDo);
			this.uiGroupBox1.Controls.Add(this.label3);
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
			this.cboTrang_Thai.Location = new global::System.Drawing.Point(676, 46);
			this.cboTrang_Thai.Name = "cboTrang_Thai";
			this.cboTrang_Thai.Size = new global::System.Drawing.Size(198, 20);
			this.cboTrang_Thai.TabIndex = 76;
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(597, 48);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(72, 16);
			this.label5.TabIndex = 77;
			this.label5.Text = "Trạng thái";
			this.cbo_LyDo.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cbo_LyDo.Location = new global::System.Drawing.Point(371, 46);
			this.cbo_LyDo.Name = "cbo_LyDo";
			this.cbo_LyDo.Size = new global::System.Drawing.Size(220, 20);
			this.cbo_LyDo.TabIndex = 74;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(322, 48);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(43, 16);
			this.label3.TabIndex = 75;
			this.label3.Text = "Lý do";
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
			gridEXLayout2.LayoutString = componentResourceManager.GetString("gridEX1_DesignTimeLayout.LayoutString");
			this.gridEX1.DesignTimeLayout = gridEXLayout2;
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
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+N: thêm mới";
			uistatusBarPanel2.Width = 107;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+E: sửa thông tin ";
			uistatusBarPanel3.Width = 127;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Ctrl+D: xóa thông tin ";
			uistatusBarPanel4.Width = 128;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Esc:Thoát Form hiện tại";
			uistatusBarPanel5.Width = 144;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(993, 23);
			this.uiStatusBar1.TabIndex = 28;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1007, 596);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.Name = "frm_Log_RedInvoice";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "THÔNG TIN HÓA ĐƠN";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_Log_RedInvoice_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_Log_RedInvoice_KeyDown);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.tabControl1.ResumeLayout(false);
			this.tabLog.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.gridEX1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001A91 RID: 6801
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001A92 RID: 6802
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04001A93 RID: 6803
		private global::System.Windows.Forms.ToolStripButton cmdPrint;

		// Token: 0x04001A94 RID: 6804
		private global::System.Windows.Forms.ToolStripButton cmdThoat;

		// Token: 0x04001A95 RID: 6805
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001A96 RID: 6806
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

		// Token: 0x04001A97 RID: 6807
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

		// Token: 0x04001A98 RID: 6808
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

		// Token: 0x04001A99 RID: 6809
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

		// Token: 0x04001A9A RID: 6810
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

		// Token: 0x04001A9B RID: 6811
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

		// Token: 0x04001A9C RID: 6812
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

		// Token: 0x04001A9D RID: 6813
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

		// Token: 0x04001A9E RID: 6814
		private global::System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;

		// Token: 0x04001A9F RID: 6815
		private global::System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;

		// Token: 0x04001AA0 RID: 6816
		private global::Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1;

		// Token: 0x04001AA1 RID: 6817
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001AA2 RID: 6818
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpFromDate;

		// Token: 0x04001AA3 RID: 6819
		private global::System.Windows.Forms.TextBox txtSerie_Cuoi;

		// Token: 0x04001AA4 RID: 6820
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001AA5 RID: 6821
		private global::System.Windows.Forms.TextBox txtSerie_Dau;

		// Token: 0x04001AA6 RID: 6822
		private global::System.Windows.Forms.Label lblintOrder;

		// Token: 0x04001AA7 RID: 6823
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpToDate;

		// Token: 0x04001AA8 RID: 6824
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001AA9 RID: 6825
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04001AAA RID: 6826
		private global::Janus.Windows.EditControls.UIComboBox cboTrang_Thai;

		// Token: 0x04001AAB RID: 6827
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001AAC RID: 6828
		private global::Janus.Windows.EditControls.UIComboBox cbo_LyDo;

		// Token: 0x04001AAD RID: 6829
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001AAE RID: 6830
		private global::Janus.Windows.EditControls.UIComboBox cboStaff;

		// Token: 0x04001AAF RID: 6831
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04001AB0 RID: 6832
		private global::System.Windows.Forms.ToolStripButton cmdPrintInvoice;

		// Token: 0x04001AB1 RID: 6833
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x04001AB2 RID: 6834
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x04001AB3 RID: 6835
		private global::Janus.Windows.GridEX.GridEX gridEX1;

		// Token: 0x04001AB4 RID: 6836
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001AB5 RID: 6837
		private global::Janus.Windows.EditControls.UICheckBox chkFromDate;

		// Token: 0x04001AB6 RID: 6838
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04001AB7 RID: 6839
		private global::System.Windows.Forms.TabPage tabLog;

		// Token: 0x04001AB8 RID: 6840
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001AB9 RID: 6841
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001ABA RID: 6842
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;
	}
}
