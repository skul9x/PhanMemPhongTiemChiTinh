namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000023 RID: 35
	public partial class frm_baocao_xuatthuoc_khoanoitru : global::System.Windows.Forms.Form
	{
		// Token: 0x06000217 RID: 535 RVA: 0x000402B0 File Offset: 0x0003E4B0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x000402E8 File Offset: 0x0003E4E8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_xuatthuoc_khoanoitru));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem7 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem8 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem9 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem10 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem11 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem12 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem13 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem14 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem15 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem16 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem17 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem18 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdBaoCao = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboReportType = new global::Janus.Windows.EditControls.UIComboBox();
			this.chkTheoNhomThuoc = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboKhoalinh = new global::Janus.Windows.GridEX.EditControls.CheckedComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.GridEX.EditControls.CheckedComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.optNgay = new global::System.Windows.Forms.RadioButton();
			this.dtpNam = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.optNam = new global::System.Windows.Forms.RadioButton();
			this.cboQuy = new global::Janus.Windows.EditControls.UIComboBox();
			this.optQuy = new global::System.Windows.Forms.RadioButton();
			this.cboThang = new global::Janus.Windows.EditControls.UIComboBox();
			this.optThang = new global::System.Windows.Forms.RadioButton();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtLoaithuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(784, 41);
			this.panel1.TabIndex = 1;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BC_XUATKHOANOITRU";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(784, 41);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO XUẤT THUỐC CHO CÁC KHOA NỘI TRÚ";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(5, 534);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(51, 15);
			this.label1.TabIndex = 7;
			this.label1.Text = "Ngày in ";
			this.dtNgayIn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtNgayIn.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayIn.Location = new global::System.Drawing.Point(62, 531);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(134, 21);
			this.dtNgayIn.TabIndex = 10;
			this.dtNgayIn.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.cmdBaoCao.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdBaoCao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdBaoCao.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBaoCao.Image");
			this.cmdBaoCao.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdBaoCao.Location = new global::System.Drawing.Point(522, 525);
			this.cmdBaoCao.Name = "cmdBaoCao";
			this.cmdBaoCao.Size = new global::System.Drawing.Size(122, 30);
			this.cmdBaoCao.TabIndex = 8;
			this.cmdBaoCao.Text = "In Báo cáo";
			this.cmdBaoCao.Click += new global::System.EventHandler(this.cmdBaoCao_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdExit.Location = new global::System.Drawing.Point(650, 525);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(122, 30);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "Thoát ";
			this.uiGroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboReportType);
			this.uiGroupBox1.Controls.Add(this.chkTheoNhomThuoc);
			this.uiGroupBox1.Controls.Add(this.cboKhoalinh);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboKho);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.optNgay);
			this.uiGroupBox1.Controls.Add(this.dtpNam);
			this.uiGroupBox1.Controls.Add(this.optNam);
			this.uiGroupBox1.Controls.Add(this.cboQuy);
			this.uiGroupBox1.Controls.Add(this.optQuy);
			this.uiGroupBox1.Controls.Add(this.cboThang);
			this.uiGroupBox1.Controls.Add(this.optThang);
			this.uiGroupBox1.Controls.Add(this.panel2);
			this.uiGroupBox1.Controls.Add(this.txtthuoc);
			this.uiGroupBox1.Controls.Add(this.txtLoaithuoc);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 47);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(784, 467);
			this.uiGroupBox1.TabIndex = 13;
			this.uiGroupBox1.Text = "Điều kiện báo cáo";
			this.label5.Location = new global::System.Drawing.Point(3, 188);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(130, 20);
			this.label5.TabIndex = 54;
			this.label5.Text = "Kiểu báo cáo:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Báo cáo tổng hợp không tách khoa";
			uicomboBoxItem.Value = "0";
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Báo cáo tách khoa";
			uicomboBoxItem2.Value = "1";
			this.cboReportType.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2
			});
			this.cboReportType.Location = new global::System.Drawing.Point(138, 188);
			this.cboReportType.Name = "cboReportType";
			this.cboReportType.SelectedIndex = 1;
			this.cboReportType.Size = new global::System.Drawing.Size(581, 21);
			this.cboReportType.TabIndex = 53;
			this.cboReportType.Text = "Báo cáo tách khoa";
			this.chkTheoNhomThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTheoNhomThuoc.Location = new global::System.Drawing.Point(525, 159);
			this.chkTheoNhomThuoc.Name = "chkTheoNhomThuoc";
			this.chkTheoNhomThuoc.Size = new global::System.Drawing.Size(194, 23);
			this.chkTheoNhomThuoc.TabIndex = 52;
			this.chkTheoNhomThuoc.Text = "Báo cáo theo loại thuốc?";
			this.chkTheoNhomThuoc.Visible = false;
			gridEXLayout.LayoutString = componentResourceManager.GetString("cboKhoalinh_DesignTimeLayout.LayoutString");
			this.cboKhoalinh.DesignTimeLayout = gridEXLayout;
			this.cboKhoalinh.DropDownDisplayMember = "TEN_KHO";
			this.cboKhoalinh.DropDownValueMember = "ID_KHO";
			this.cboKhoalinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboKhoalinh.Location = new global::System.Drawing.Point(138, 54);
			this.cboKhoalinh.Name = "cboKhoalinh";
			this.cboKhoalinh.SaveSettings = false;
			this.cboKhoalinh.Size = new global::System.Drawing.Size(581, 21);
			this.cboKhoalinh.TabIndex = 0;
			this.cboKhoalinh.ValueItemDataMember = "(None)";
			this.cboKhoalinh.ValuesDataMember = null;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(5, 52);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(126, 23);
			this.label4.TabIndex = 51;
			this.label4.Text = "Khoa lĩnh";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("cboKho_DesignTimeLayout.LayoutString");
			this.cboKho.DesignTimeLayout = gridEXLayout2;
			this.cboKho.DropDownDisplayMember = "TEN_KHO";
			this.cboKho.DropDownValueMember = "ID_KHO";
			this.cboKho.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboKho.Location = new global::System.Drawing.Point(138, 29);
			this.cboKho.Name = "cboKho";
			this.cboKho.SaveSettings = false;
			this.cboKho.Size = new global::System.Drawing.Size(581, 21);
			this.cboKho.TabIndex = 0;
			this.cboKho.ValueItemDataMember = "(None)";
			this.cboKho.ValuesDataMember = null;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(294, 161);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(69, 23);
			this.label2.TabIndex = 49;
			this.label2.Text = "đến ngày";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.optNgay.AutoSize = true;
			this.optNgay.Location = new global::System.Drawing.Point(36, 163);
			this.optNgay.Name = "optNgay";
			this.optNgay.Size = new global::System.Drawing.Size(72, 19);
			this.optNgay.TabIndex = 48;
			this.optNgay.Text = "Từ ngày:";
			this.optNgay.UseVisualStyleBackColor = true;
			this.dtpNam.CustomFormat = "yyyy ";
			this.dtpNam.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNam.DropDownCalendar.Name = "";
			this.dtpNam.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNam.Location = new global::System.Drawing.Point(606, 132);
			this.dtpNam.Name = "dtpNam";
			this.dtpNam.ShowUpDown = true;
			this.dtpNam.Size = new global::System.Drawing.Size(113, 21);
			this.dtpNam.TabIndex = 47;
			this.dtpNam.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.dtpNam.ValueChanged += new global::System.EventHandler(this.dtpNam_ValueChanged);
			this.optNam.AutoSize = true;
			this.optNam.Location = new global::System.Drawing.Point(514, 135);
			this.optNam.Name = "optNam";
			this.optNam.Size = new global::System.Drawing.Size(86, 19);
			this.optNam.TabIndex = 46;
			this.optNam.Text = "Theo Năm:";
			this.optNam.UseVisualStyleBackColor = true;
			this.cboQuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Quý 1";
			uicomboBoxItem3.Value = 1;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Quý 2";
			uicomboBoxItem4.Value = 2;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Quý 3";
			uicomboBoxItem5.Value = 3;
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Quý 4";
			uicomboBoxItem6.Value = 4;
			this.cboQuy.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem3,
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6
			});
			this.cboQuy.Location = new global::System.Drawing.Point(369, 134);
			this.cboQuy.Name = "cboQuy";
			this.cboQuy.Size = new global::System.Drawing.Size(139, 21);
			this.cboQuy.TabIndex = 45;
			this.cboQuy.Text = "Chọn Quý";
			this.cboQuy.SelectedValueChanged += new global::System.EventHandler(this.cboQuy_SelectedValueChanged);
			this.optQuy.AutoSize = true;
			this.optQuy.Location = new global::System.Drawing.Point(283, 134);
			this.optQuy.Name = "optQuy";
			this.optQuy.Size = new global::System.Drawing.Size(80, 19);
			this.optQuy.TabIndex = 44;
			this.optQuy.Text = "Theo Quý:";
			this.optQuy.UseVisualStyleBackColor = true;
			this.cboThang.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "Tháng 1";
			uicomboBoxItem7.Value = "1";
			uicomboBoxItem8.FormatStyle.Alpha = 0;
			uicomboBoxItem8.IsSeparator = false;
			uicomboBoxItem8.Text = "Tháng 2";
			uicomboBoxItem8.Value = "2";
			uicomboBoxItem9.FormatStyle.Alpha = 0;
			uicomboBoxItem9.IsSeparator = false;
			uicomboBoxItem9.Text = "Tháng 3";
			uicomboBoxItem9.Value = "3";
			uicomboBoxItem10.FormatStyle.Alpha = 0;
			uicomboBoxItem10.IsSeparator = false;
			uicomboBoxItem10.Text = "Tháng 4";
			uicomboBoxItem10.Value = "4";
			uicomboBoxItem11.FormatStyle.Alpha = 0;
			uicomboBoxItem11.IsSeparator = false;
			uicomboBoxItem11.Text = "Tháng 5";
			uicomboBoxItem11.Value = "5";
			uicomboBoxItem12.FormatStyle.Alpha = 0;
			uicomboBoxItem12.IsSeparator = false;
			uicomboBoxItem12.Text = "Tháng 6";
			uicomboBoxItem12.Value = "6";
			uicomboBoxItem13.FormatStyle.Alpha = 0;
			uicomboBoxItem13.IsSeparator = false;
			uicomboBoxItem13.Text = "Tháng 7";
			uicomboBoxItem13.Value = "7";
			uicomboBoxItem14.FormatStyle.Alpha = 0;
			uicomboBoxItem14.IsSeparator = false;
			uicomboBoxItem14.Text = "Tháng 8";
			uicomboBoxItem14.Value = "8";
			uicomboBoxItem15.FormatStyle.Alpha = 0;
			uicomboBoxItem15.IsSeparator = false;
			uicomboBoxItem15.Text = "Tháng 9";
			uicomboBoxItem15.Value = "9";
			uicomboBoxItem16.FormatStyle.Alpha = 0;
			uicomboBoxItem16.IsSeparator = false;
			uicomboBoxItem16.Text = "Tháng 10";
			uicomboBoxItem16.Value = "10";
			uicomboBoxItem17.FormatStyle.Alpha = 0;
			uicomboBoxItem17.IsSeparator = false;
			uicomboBoxItem17.Text = "Tháng 11";
			uicomboBoxItem17.Value = "11";
			uicomboBoxItem18.FormatStyle.Alpha = 0;
			uicomboBoxItem18.IsSeparator = false;
			uicomboBoxItem18.Text = "Tháng 12";
			uicomboBoxItem18.Value = "12";
			this.cboThang.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem7,
				uicomboBoxItem8,
				uicomboBoxItem9,
				uicomboBoxItem10,
				uicomboBoxItem11,
				uicomboBoxItem12,
				uicomboBoxItem13,
				uicomboBoxItem14,
				uicomboBoxItem15,
				uicomboBoxItem16,
				uicomboBoxItem17,
				uicomboBoxItem18
			});
			this.cboThang.Location = new global::System.Drawing.Point(138, 134);
			this.cboThang.Name = "cboThang";
			this.cboThang.Size = new global::System.Drawing.Size(139, 21);
			this.cboThang.TabIndex = 43;
			this.cboThang.Text = "Chọn tháng";
			this.cboThang.SelectedValueChanged += new global::System.EventHandler(this.cboThang_SelectedValueChanged);
			this.optThang.AutoSize = true;
			this.optThang.Checked = true;
			this.optThang.Location = new global::System.Drawing.Point(36, 134);
			this.optThang.Name = "optThang";
			this.optThang.Size = new global::System.Drawing.Size(94, 19);
			this.optThang.TabIndex = 42;
			this.optThang.TabStop = true;
			this.optThang.Text = "Theo Tháng:";
			this.optThang.UseVisualStyleBackColor = true;
			this.panel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel2.Controls.Add(this.grdList);
			this.panel2.Location = new global::System.Drawing.Point(6, 217);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(772, 244);
			this.panel2.TabIndex = 37;
			this.grdList.AlternatingColors = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout3;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(772, 244);
			this.grdList.TabIndex = 12;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtthuoc._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtthuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.AllowedSelectPrice = false;
			this.txtthuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtthuoc.AutoCompleteList");
			this.txtthuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtthuoc.CaseSensitive = false;
			this.txtthuoc.CompareNoID = true;
			this.txtthuoc.DefaultCode = "-1";
			this.txtthuoc.DefaultID = "-1";
			this.txtthuoc.Drug_ID = null;
			this.txtthuoc.ExtraWidth = 0;
			this.txtthuoc.ExtraWidth_Pre = 0;
			this.txtthuoc.FillValueAfterSelect = false;
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(138, 108);
			this.txtthuoc.MaxHeight = -1;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.MyText = "";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(581, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 2;
			this.txtthuoc.TakeCode = false;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.txtLoaithuoc._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtLoaithuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaithuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaithuoc.AutoCompleteList");
			this.txtLoaithuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaithuoc.CaseSensitive = false;
			this.txtLoaithuoc.CompareNoID = true;
			this.txtLoaithuoc.DefaultCode = "-1";
			this.txtLoaithuoc.DefaultID = "-1";
			this.txtLoaithuoc.Drug_ID = null;
			this.txtLoaithuoc.ExtraWidth = 0;
			this.txtLoaithuoc.FillValueAfterSelect = false;
			this.txtLoaithuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc.Location = new global::System.Drawing.Point(138, 81);
			this.txtLoaithuoc.MaxHeight = -1;
			this.txtLoaithuoc.MinTypedCharacters = 2;
			this.txtLoaithuoc.MyCode = "-1";
			this.txtLoaithuoc.MyID = "-1";
			this.txtLoaithuoc.MyText = "";
			this.txtLoaithuoc.Name = "txtLoaithuoc";
			this.txtLoaithuoc.RaiseEvent = true;
			this.txtLoaithuoc.RaiseEventEnter = true;
			this.txtLoaithuoc.RaiseEventEnterWhenEmpty = true;
			this.txtLoaithuoc.SelectedIndex = -1;
			this.txtLoaithuoc.Size = new global::System.Drawing.Size(581, 21);
			this.txtLoaithuoc.splitChar = '@';
			this.txtLoaithuoc.splitCharIDAndCode = '#';
			this.txtLoaithuoc.TabIndex = 1;
			this.txtLoaithuoc.TakeCode = false;
			this.txtLoaithuoc.txtMyCode = null;
			this.txtLoaithuoc.txtMyCode_Edit = null;
			this.txtLoaithuoc.txtMyID = null;
			this.txtLoaithuoc.txtMyID_Edit = null;
			this.txtLoaithuoc.txtMyName = null;
			this.txtLoaithuoc.txtMyName_Edit = null;
			this.txtLoaithuoc.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(5, 108);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(126, 23);
			this.label6.TabIndex = 33;
			this.label6.Text = "Tên thuốc";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(5, 81);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(126, 23);
			this.label7.TabIndex = 32;
			this.label7.Text = "Loại thuốc";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(5, 27);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(126, 23);
			this.label3.TabIndex = 8;
			this.label3.Text = "Kho xuất";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy ";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(369, 161);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtToDate.TabIndex = 4;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy ";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(138, 161);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtFromDate.TabIndex = 3;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(394, 525);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(122, 30);
			this.cmdExportToExcel.TabIndex = 9;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.gridEXExporter1.GridEX = this.grdList;
			this.printDialog1.UseEXDialog = true;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.dtNgayIn);
			base.Controls.Add(this.cmdBaoCao);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocao_xuatthuoc_khoanoitru";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO XUẤT THUỐC CHO CÁC KHOA NỘI TRÚ";
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_xuatthuoc_khoanoitru_KeyDown_1);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000389 RID: 905
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400038A RID: 906
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400038B RID: 907
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400038C RID: 908
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x0400038D RID: 909
		private global::Janus.Windows.EditControls.UIButton cmdBaoCao;

		// Token: 0x0400038E RID: 910
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400038F RID: 911
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000390 RID: 912
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000391 RID: 913
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000392 RID: 914
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000393 RID: 915
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000394 RID: 916
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000395 RID: 917
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000396 RID: 918
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000397 RID: 919
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000398 RID: 920
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000399 RID: 921
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400039A RID: 922
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400039B RID: 923
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaithuoc;

		// Token: 0x0400039C RID: 924
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x0400039D RID: 925
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x0400039E RID: 926
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNam;

		// Token: 0x0400039F RID: 927
		private global::System.Windows.Forms.RadioButton optNam;

		// Token: 0x040003A0 RID: 928
		private global::Janus.Windows.EditControls.UIComboBox cboQuy;

		// Token: 0x040003A1 RID: 929
		private global::System.Windows.Forms.RadioButton optQuy;

		// Token: 0x040003A2 RID: 930
		private global::Janus.Windows.EditControls.UIComboBox cboThang;

		// Token: 0x040003A3 RID: 931
		private global::System.Windows.Forms.RadioButton optThang;

		// Token: 0x040003A4 RID: 932
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040003A5 RID: 933
		private global::System.Windows.Forms.RadioButton optNgay;

		// Token: 0x040003A6 RID: 934
		private global::Janus.Windows.GridEX.EditControls.CheckedComboBox cboKho;

		// Token: 0x040003A7 RID: 935
		private global::Janus.Windows.GridEX.EditControls.CheckedComboBox cboKhoalinh;

		// Token: 0x040003A8 RID: 936
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040003A9 RID: 937
		private global::Janus.Windows.EditControls.UICheckBox chkTheoNhomThuoc;

		// Token: 0x040003AA RID: 938
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040003AB RID: 939
		private global::Janus.Windows.EditControls.UIComboBox cboReportType;
	}
}
