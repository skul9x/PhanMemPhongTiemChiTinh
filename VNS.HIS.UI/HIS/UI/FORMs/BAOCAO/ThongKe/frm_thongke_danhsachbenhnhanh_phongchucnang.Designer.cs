namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x0200005A RID: 90
	public partial class frm_thongke_danhsachbenhnhanh_phongchucnang : global::System.Windows.Forms.Form
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x000C7BDC File Offset: 0x000C5DDC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x000C7C14 File Offset: 0x000C5E14
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Baocao.ThongKe.frm_thongke_danhsachbenhnhanh_phongchucnang));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdInPhieu = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.radDathuchien = new global::System.Windows.Forms.RadioButton();
			this.radChuathuchien = new global::System.Windows.Forms.RadioButton();
			this.radTatca = new global::System.Windows.Forms.RadioButton();
			this.grdResult = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.cboKhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.uiGroupBox5 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.raddmucsau = new global::System.Windows.Forms.RadioButton();
			this.raddmuctruoc = new global::System.Windows.Forms.RadioButton();
			this.raddmucall = new global::System.Windows.Forms.RadioButton();
			this.txtdichvu = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox5).BeginInit();
			this.uiGroupBox5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(339, 23);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExportToExcel.TabIndex = 123;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(77, 27);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(141, 21);
			this.dtNgayInPhieu.TabIndex = 125;
			this.dtNgayInPhieu.TabStop = false;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtNgayInPhieu.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(22, 30);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(51, 15);
			this.label3.TabIndex = 126;
			this.label3.Text = "Ngày in:";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(617, 23);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 124;
			this.cmdExit.Text = "Thoát (Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.uiGroupBox2.Controls.Add(this.cmdExportToExcel);
			this.uiGroupBox2.Controls.Add(this.dtNgayInPhieu);
			this.uiGroupBox2.Controls.Add(this.label3);
			this.uiGroupBox2.Controls.Add(this.cmdInPhieu);
			this.uiGroupBox2.Controls.Add(this.cmdExit);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 286);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1002, 65);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Chức năng";
			this.cmdInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieu.Image");
			this.cmdInPhieu.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieu.Location = new global::System.Drawing.Point(478, 23);
			this.cmdInPhieu.Name = "cmdInPhieu";
			this.cmdInPhieu.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInPhieu.TabIndex = 122;
			this.cmdInPhieu.Text = "In báo cáo";
			this.cmdInPhieu.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdInPhieu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInPhieu.Click += new global::System.EventHandler(this.cmdInPhieu_Click);
			this.uiGroupBox4.Controls.Add(this.radDathuchien);
			this.uiGroupBox4.Controls.Add(this.radChuathuchien);
			this.uiGroupBox4.Controls.Add(this.radTatca);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(585, 44);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(355, 34);
			this.uiGroupBox4.TabIndex = 52;
			this.uiGroupBox4.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.radDathuchien.AutoSize = true;
			this.radDathuchien.Location = new global::System.Drawing.Point(248, 12);
			this.radDathuchien.Name = "radDathuchien";
			this.radDathuchien.Size = new global::System.Drawing.Size(86, 17);
			this.radDathuchien.TabIndex = 2;
			this.radDathuchien.Text = "Đã thực hiện";
			this.radDathuchien.UseVisualStyleBackColor = true;
			this.radChuathuchien.AutoSize = true;
			this.radChuathuchien.Location = new global::System.Drawing.Point(124, 12);
			this.radChuathuchien.Name = "radChuathuchien";
			this.radChuathuchien.Size = new global::System.Drawing.Size(97, 17);
			this.radChuathuchien.TabIndex = 1;
			this.radChuathuchien.Text = "Chưa thực hiện";
			this.radChuathuchien.UseVisualStyleBackColor = true;
			this.radTatca.AutoSize = true;
			this.radTatca.Checked = true;
			this.radTatca.Location = new global::System.Drawing.Point(31, 12);
			this.radTatca.Name = "radTatca";
			this.radTatca.Size = new global::System.Drawing.Size(56, 17);
			this.radTatca.TabIndex = 0;
			this.radTatca.TabStop = true;
			this.radTatca.Text = "Tất cả";
			this.radTatca.UseVisualStyleBackColor = true;
			this.radTatca.CheckedChanged += new global::System.EventHandler(this.radTatca_CheckedChanged);
			this.grdResult.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdResult.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdResult_DesignTimeLayout.LayoutString");
			this.grdResult.DesignTimeLayout = gridEXLayout;
			this.grdResult.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdResult.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdResult.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdResult.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdResult.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdResult.GroupByBoxVisible = false;
			this.grdResult.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdResult.Location = new global::System.Drawing.Point(3, 16);
			this.grdResult.Name = "grdResult";
			this.grdResult.RecordNavigator = true;
			this.grdResult.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdResult.Size = new global::System.Drawing.Size(996, 267);
			this.grdResult.TabIndex = 22;
			this.grdResult.TabStop = false;
			this.grdResult.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdResult.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiGroupBox3.Controls.Add(this.grdResult);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(1002, 286);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "Kết quả tìm kiếm";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "baocao_thongketheomabenh_icd10_chitiet";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1002, 47);
			this.baocaO_TIEUDE1.TabIndex = 123;
			this.baocaO_TIEUDE1.TIEUDE = "DANH SÁCH BỆNH NHÂN THỰC HIỆN SIÊU ÂM";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.Visible = false;
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(364, 49);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(200, 23);
			this.dtToDate.TabIndex = 51;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.Visible = false;
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(156, 49);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(200, 23);
			this.dtFromDate.TabIndex = 50;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(81, 49);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(69, 23);
			this.chkByDate.TabIndex = 49;
			this.chkByDate.Text = "Từ ngày";
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(668, 20);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(273, 23);
			this.cboDoituongKCB.TabIndex = 46;
			this.cboDoituongKCB.Text = "Đối tượng";
			this.cboDoituongKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboKhoa.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKhoa.Location = new global::System.Drawing.Point(156, 20);
			this.cboKhoa.Name = "cboKhoa";
			this.cboKhoa.SelectInDataSource = true;
			this.cboKhoa.Size = new global::System.Drawing.Size(408, 23);
			this.cboKhoa.TabIndex = 45;
			this.cboKhoa.Text = "Khoa thực hiện";
			this.cboKhoa.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label4.Location = new global::System.Drawing.Point(46, 23);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 15);
			this.label4.TabIndex = 48;
			this.label4.Text = "Khoa KCB";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Location = new global::System.Drawing.Point(558, 23);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(104, 15);
			this.label1.TabIndex = 47;
			this.label1.Text = "Đối tượng KCB:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.uiGroupBox1.Controls.Add(this.uiGroupBox5);
			this.uiGroupBox1.Controls.Add(this.txtdichvu);
			this.uiGroupBox1.Controls.Add(this.uiGroupBox4);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox1.Controls.Add(this.cboKhoa);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 47);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1002, 136);
			this.uiGroupBox1.TabIndex = 124;
			this.uiGroupBox1.Text = "Điều kiện tìm kiếm";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.uiGroupBox5.Controls.Add(this.raddmucsau);
			this.uiGroupBox5.Controls.Add(this.raddmuctruoc);
			this.uiGroupBox5.Controls.Add(this.raddmucall);
			this.uiGroupBox5.Location = new global::System.Drawing.Point(584, 78);
			this.uiGroupBox5.Name = "uiGroupBox5";
			this.uiGroupBox5.Size = new global::System.Drawing.Size(355, 34);
			this.uiGroupBox5.TabIndex = 53;
			this.uiGroupBox5.Visible = false;
			this.uiGroupBox5.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.raddmucsau.AutoSize = true;
			this.raddmucsau.Location = new global::System.Drawing.Point(248, 12);
			this.raddmucsau.Name = "raddmucsau";
			this.raddmucsau.Size = new global::System.Drawing.Size(105, 17);
			this.raddmucsau.TabIndex = 2;
			this.raddmucsau.Text = "Sau 01/03/2016";
			this.raddmucsau.UseVisualStyleBackColor = true;
			this.raddmucsau.CheckedChanged += new global::System.EventHandler(this.raddmucsau_CheckedChanged);
			this.raddmuctruoc.AutoSize = true;
			this.raddmuctruoc.Location = new global::System.Drawing.Point(124, 12);
			this.raddmuctruoc.Name = "raddmuctruoc";
			this.raddmuctruoc.Size = new global::System.Drawing.Size(114, 17);
			this.raddmuctruoc.TabIndex = 1;
			this.raddmuctruoc.Text = "Trước 01/03/2016";
			this.raddmuctruoc.UseVisualStyleBackColor = true;
			this.raddmuctruoc.CheckedChanged += new global::System.EventHandler(this.raddmuctruoc_CheckedChanged);
			this.raddmucall.AutoSize = true;
			this.raddmucall.Checked = true;
			this.raddmucall.Location = new global::System.Drawing.Point(31, 12);
			this.raddmucall.Name = "raddmucall";
			this.raddmucall.Size = new global::System.Drawing.Size(56, 17);
			this.raddmucall.TabIndex = 0;
			this.raddmucall.TabStop = true;
			this.raddmucall.Text = "Tất cả";
			this.raddmucall.UseVisualStyleBackColor = true;
			this.raddmucall.CheckedChanged += new global::System.EventHandler(this.raddmucall_CheckedChanged);
			this.txtdichvu._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtdichvu._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtdichvu._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtdichvu.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtdichvu.AutoCompleteList");
			this.txtdichvu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtdichvu.CaseSensitive = false;
			this.txtdichvu.CompareNoID = true;
			this.txtdichvu.DefaultCode = "-1";
			this.txtdichvu.DefaultID = "-1";
			this.txtdichvu.Drug_ID = null;
			this.txtdichvu.ExtraWidth = 0;
			this.txtdichvu.FillValueAfterSelect = false;
			this.txtdichvu.Location = new global::System.Drawing.Point(156, 86);
			this.txtdichvu.MaxHeight = 150;
			this.txtdichvu.MinTypedCharacters = 2;
			this.txtdichvu.MyCode = "-1";
			this.txtdichvu.MyID = "-1";
			this.txtdichvu.MyText = "";
			this.txtdichvu.Name = "txtdichvu";
			this.txtdichvu.RaiseEvent = false;
			this.txtdichvu.RaiseEventEnter = false;
			this.txtdichvu.RaiseEventEnterWhenEmpty = false;
			this.txtdichvu.SelectedIndex = -1;
			this.txtdichvu.Size = new global::System.Drawing.Size(408, 20);
			this.txtdichvu.splitChar = '@';
			this.txtdichvu.splitCharIDAndCode = '#';
			this.txtdichvu.TabIndex = 0;
			this.txtdichvu.TakeCode = false;
			this.txtdichvu.txtMyCode = null;
			this.txtdichvu.txtMyCode_Edit = null;
			this.txtdichvu.txtMyID = null;
			this.txtdichvu.txtMyID_Edit = null;
			this.txtdichvu.txtMyName = null;
			this.txtdichvu.txtMyName_Edit = null;
			this.txtdichvu.txtNext = null;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Size = new global::System.Drawing.Size(1002, 538);
			this.splitContainer1.SplitterDistance = 183;
			this.splitContainer1.TabIndex = 0;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1002, 538);
			this.panel1.TabIndex = 3;
			this.printDialog1.UseEXDialog = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1002, 538);
			base.Controls.Add(this.panel1);
			base.Name = "frm_thongke_danhsachbenhnhanh_phongchucnang";
			this.Text = "DANH SÁCH BỆNH NHÂN THỰC HIỆN SIÊU ÂM";
			base.Load += new global::System.EventHandler(this.frm_thongke_danhsachbenhnhanh_sieuam_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			this.uiGroupBox4.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox5).EndInit();
			this.uiGroupBox5.ResumeLayout(false);
			this.uiGroupBox5.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000A69 RID: 2665
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000A6A RID: 2666
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000A6B RID: 2667
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000A6C RID: 2668
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000A6D RID: 2669
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000A6E RID: 2670
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000A6F RID: 2671
		private global::Janus.Windows.EditControls.UIButton cmdInPhieu;

		// Token: 0x04000A70 RID: 2672
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04000A71 RID: 2673
		private global::System.Windows.Forms.RadioButton radDathuchien;

		// Token: 0x04000A72 RID: 2674
		private global::System.Windows.Forms.RadioButton radChuathuchien;

		// Token: 0x04000A73 RID: 2675
		private global::System.Windows.Forms.RadioButton radTatca;

		// Token: 0x04000A74 RID: 2676
		private global::Janus.Windows.GridEX.GridEX grdResult;

		// Token: 0x04000A75 RID: 2677
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000A76 RID: 2678
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000A77 RID: 2679
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000A78 RID: 2680
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000A79 RID: 2681
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04000A7A RID: 2682
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04000A7B RID: 2683
		private global::Janus.Windows.EditControls.UIComboBox cboKhoa;

		// Token: 0x04000A7C RID: 2684
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000A7D RID: 2685
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000A7E RID: 2686
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000A7F RID: 2687
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04000A80 RID: 2688
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000A81 RID: 2689
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000A82 RID: 2690
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000A83 RID: 2691
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000A84 RID: 2692
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtdichvu;

		// Token: 0x04000A85 RID: 2693
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox5;

		// Token: 0x04000A86 RID: 2694
		private global::System.Windows.Forms.RadioButton raddmucsau;

		// Token: 0x04000A87 RID: 2695
		private global::System.Windows.Forms.RadioButton raddmuctruoc;

		// Token: 0x04000A88 RID: 2696
		private global::System.Windows.Forms.RadioButton raddmucall;
	}
}
