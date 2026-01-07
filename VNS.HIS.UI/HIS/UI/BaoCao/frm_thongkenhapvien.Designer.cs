namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000020 RID: 32
	public partial class frm_thongkenhapvien : global::System.Windows.Forms.Form
	{
		// Token: 0x060001D3 RID: 467 RVA: 0x0003837C File Offset: 0x0003657C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000383B4 File Offset: 0x000365B4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_thongkenhapvien));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboKhoaNoiTru = new global::Janus.Windows.EditControls.UIComboBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.radSoluong = new global::System.Windows.Forms.RadioButton();
			this.radChitiet = new global::System.Windows.Forms.RadioButton();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.grdTonghop = new global::Janus.Windows.GridEX.GridEX();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.cbokhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdTonghop).BeginInit();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.printDialog1.UseEXDialog = true;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(389, 13);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExportToExcel.TabIndex = 10;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(88, 19);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 12;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(10, 23);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 88;
			this.label3.Text = "Ngày in";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(514, 13);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(119, 30);
			this.cmdPrint.TabIndex = 9;
			this.cmdPrint.Text = "In báo cáo";
			this.cmdPrint.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(639, 13);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.uiGroupBox2.Controls.Add(this.cboKhoaNoiTru);
			this.uiGroupBox2.Controls.Add(this.groupBox1);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label10);
			this.uiGroupBox2.Controls.Add(this.cbokhoa);
			this.uiGroupBox2.Controls.Add(this.label11);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(3, 56);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(824, 488);
			this.uiGroupBox2.TabIndex = 115;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.cboKhoaNoiTru.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Ngoại trú";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nội trú";
			uicomboBoxItem3.Value = 1;
			this.cboKhoaNoiTru.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboKhoaNoiTru.Location = new global::System.Drawing.Point(138, 75);
			this.cboKhoaNoiTru.Name = "cboKhoaNoiTru";
			this.cboKhoaNoiTru.Size = new global::System.Drawing.Size(279, 21);
			this.cboKhoaNoiTru.TabIndex = 273;
			this.cboKhoaNoiTru.Text = "Chọn khoa nội trú";
			this.groupBox1.Controls.Add(this.radSoluong);
			this.groupBox1.Controls.Add(this.radChitiet);
			this.groupBox1.Location = new global::System.Drawing.Point(451, 60);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(307, 54);
			this.groupBox1.TabIndex = 272;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Chọn điều kiện";
			this.radSoluong.AutoSize = true;
			this.radSoluong.Location = new global::System.Drawing.Point(188, 22);
			this.radSoluong.Name = "radSoluong";
			this.radSoluong.Size = new global::System.Drawing.Size(76, 19);
			this.radSoluong.TabIndex = 1;
			this.radSoluong.Text = "Số lượng";
			this.radSoluong.UseVisualStyleBackColor = true;
			this.radSoluong.CheckedChanged += new global::System.EventHandler(this.radChuyenDi_CheckedChanged);
			this.radChitiet.AutoSize = true;
			this.radChitiet.Checked = true;
			this.radChitiet.Location = new global::System.Drawing.Point(29, 22);
			this.radChitiet.Name = "radChitiet";
			this.radChitiet.Size = new global::System.Drawing.Size(67, 19);
			this.radChitiet.TabIndex = 0;
			this.radChitiet.TabStop = true;
			this.radChitiet.Text = "Chi Tiết";
			this.radChitiet.UseVisualStyleBackColor = true;
			this.radChitiet.CheckedChanged += new global::System.EventHandler(this.radChuyenDen_CheckedChanged);
			this.label4.Location = new global::System.Drawing.Point(11, 80);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(121, 16);
			this.label4.TabIndex = 270;
			this.label4.Text = "Khoa nhập viện";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(270, 108);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(28, 15);
			this.label2.TabIndex = 58;
			this.label2.Text = "đến";
			this.panel1.Controls.Add(this.grdChitiet);
			this.panel1.Controls.Add(this.grdTonghop);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(3, 150);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(818, 335);
			this.panel1.TabIndex = 56;
			this.grdChitiet.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdChitiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.ScrollBars = global::Janus.Windows.GridEX.ScrollBars.Horizontal;
			this.grdChitiet.Size = new global::System.Drawing.Size(818, 335);
			this.grdChitiet.TabIndex = 23;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdTonghop.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdTonghop_DesignTimeLayout.LayoutString");
			this.grdTonghop.DesignTimeLayout = gridEXLayout2;
			this.grdTonghop.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdTonghop.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdTonghop.GroupByBoxVisible = false;
			this.grdTonghop.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdTonghop.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdTonghop.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdTonghop.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdTonghop.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdTonghop.Location = new global::System.Drawing.Point(0, 0);
			this.grdTonghop.Name = "grdTonghop";
			this.grdTonghop.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTonghop.Size = new global::System.Drawing.Size(818, 335);
			this.grdTonghop.TabIndex = 22;
			this.grdTonghop.TabStop = false;
			this.grdTonghop.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTonghop.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdTonghop.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdTonghop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(138, 49);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(279, 21);
			this.cboDoituongKCB.TabIndex = 2;
			this.cboDoituongKCB.Text = "Chọn loại đối tượng KCB";
			this.label10.Location = new global::System.Drawing.Point(11, 54);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(121, 15);
			this.label10.TabIndex = 54;
			this.label10.Text = "Đối tượng KCB:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbokhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbokhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbokhoa.Location = new global::System.Drawing.Point(138, 22);
			this.cbokhoa.Name = "cbokhoa";
			this.cbokhoa.SelectInDataSource = true;
			this.cbokhoa.Size = new global::System.Drawing.Size(626, 21);
			this.cbokhoa.TabIndex = 0;
			this.cbokhoa.Text = "Chọn khoa KCB";
			this.label11.Location = new global::System.Drawing.Point(11, 25);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(121, 15);
			this.label11.TabIndex = 52;
			this.label11.Text = "Khoa KCB:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(304, 106);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtToDate.TabIndex = 7;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(138, 106);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(126, 21);
			this.dtFromDate.TabIndex = 6;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.ForeColor = global::System.Drawing.Color.Navy;
			this.chkByDate.Location = new global::System.Drawing.Point(67, 106);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(65, 23);
			this.chkByDate.TabIndex = 5;
			this.chkByDate.Text = "Từ ngày";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(838, 573);
			this.tabControl1.TabIndex = 116;
			this.tabPage1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.panel2);
			this.tabPage1.Controls.Add(this.uiGroupBox2);
			this.tabPage1.Controls.Add(this.baocaO_TIEUDE1);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(830, 547);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Thông kê nhập viện";
			this.panel2.Controls.Add(this.cmdExportToExcel);
			this.panel2.Controls.Add(this.dtNgayInPhieu);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.cmdExit);
			this.panel2.Controls.Add(this.cmdPrint);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel2.Location = new global::System.Drawing.Point(3, 492);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(824, 52);
			this.panel2.TabIndex = 115;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(3, 3);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BCDSACH_BNHANLINHTHUOC";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(824, 53);
			this.baocaO_TIEUDE1.TabIndex = 114;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO  CÁO THỐNG KÊ NHẬP VIỆN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(838, 573);
			base.Controls.Add(this.tabControl1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_thongkenhapvien";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo nhập viện";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdTonghop).EndInit();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400031A RID: 794
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400031B RID: 795
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x0400031C RID: 796
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x0400031D RID: 797
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x0400031E RID: 798
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x0400031F RID: 799
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000320 RID: 800
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000321 RID: 801
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04000322 RID: 802
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000323 RID: 803
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000324 RID: 804
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000325 RID: 805
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04000326 RID: 806
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04000327 RID: 807
		private global::Janus.Windows.EditControls.UIComboBox cbokhoa;

		// Token: 0x04000328 RID: 808
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000329 RID: 809
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x0400032A RID: 810
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x0400032B RID: 811
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400032C RID: 812
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400032D RID: 813
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400032E RID: 814
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400032F RID: 815
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x04000330 RID: 816
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04000331 RID: 817
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04000332 RID: 818
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000333 RID: 819
		private global::Janus.Windows.GridEX.GridEX grdTonghop;

		// Token: 0x04000334 RID: 820
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x04000335 RID: 821
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000336 RID: 822
		private global::System.Windows.Forms.RadioButton radSoluong;

		// Token: 0x04000337 RID: 823
		private global::System.Windows.Forms.RadioButton radChitiet;

		// Token: 0x04000338 RID: 824
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaNoiTru;
	}
}
