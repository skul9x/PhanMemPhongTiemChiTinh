namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000025 RID: 37
	public partial class frm_baocao_phanungnang_sautiemchung : global::System.Windows.Forms.Form
	{
		// Token: 0x0600023E RID: 574 RVA: 0x00045570 File Offset: 0x00043770
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x000455A8 File Offset: 0x000437A8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_phanungnang_sautiemchung));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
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
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdBaoCao = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtGioitinh = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtTenBN = new global::System.Windows.Forms.TextBox();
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
			this.txtLoaithuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.chkTheoNhomThuoc = new global::Janus.Windows.EditControls.UICheckBox();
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
			this.baocaO_TIEUDE1.MA_BAOCAO = "VACXIN_BC_PHANUNGNANGSAUTIEMCHUNG";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(784, 41);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO CÁC TRƯỜNG HỢP TAI BIẾN NẶNG SAU TIÊM CHỦNG";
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
			this.uiGroupBox1.Controls.Add(this.txtGioitinh);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.txtTenBN);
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
			this.uiGroupBox1.Controls.Add(this.chkTheoNhomThuoc);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 47);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(784, 467);
			this.uiGroupBox1.TabIndex = 13;
			this.uiGroupBox1.Text = "Điều kiện báo cáo";
			this.txtGioitinh._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtGioitinh._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGioitinh.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtGioitinh.AutoCompleteList");
			this.txtGioitinh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGioitinh.CaseSensitive = false;
			this.txtGioitinh.CompareNoID = true;
			this.txtGioitinh.DefaultCode = "-1";
			this.txtGioitinh.DefaultID = "-1";
			this.txtGioitinh.Drug_ID = null;
			this.txtGioitinh.ExtraWidth = 0;
			this.txtGioitinh.FillValueAfterSelect = false;
			this.txtGioitinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGioitinh.LOAI_DANHMUC = "GIOI_TINH";
			this.txtGioitinh.Location = new global::System.Drawing.Point(585, 20);
			this.txtGioitinh.MaxHeight = -1;
			this.txtGioitinh.MinTypedCharacters = 2;
			this.txtGioitinh.MyCode = "-1";
			this.txtGioitinh.MyID = "-1";
			this.txtGioitinh.Name = "txtGioitinh";
			this.txtGioitinh.RaiseEvent = false;
			this.txtGioitinh.RaiseEventEnter = false;
			this.txtGioitinh.RaiseEventEnterWhenEmpty = false;
			this.txtGioitinh.SelectedIndex = -1;
			this.txtGioitinh.Size = new global::System.Drawing.Size(135, 21);
			this.txtGioitinh.splitChar = '@';
			this.txtGioitinh.splitCharIDAndCode = '#';
			this.txtGioitinh.TabIndex = 0;
			this.txtGioitinh.TakeCode = false;
			this.txtGioitinh.txtMyCode = null;
			this.txtGioitinh.txtMyCode_Edit = null;
			this.txtGioitinh.txtMyID = null;
			this.txtGioitinh.txtMyID_Edit = null;
			this.txtGioitinh.txtMyName = null;
			this.txtGioitinh.txtMyName_Edit = null;
			this.txtGioitinh.txtNext = null;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(515, 20);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(64, 23);
			this.label4.TabIndex = 52;
			this.label4.Text = "Giới tính:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(12, 20);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(126, 23);
			this.label3.TabIndex = 51;
			this.label3.Text = "Tên Bệnh nhân:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTenBN.BackColor = global::System.Drawing.Color.White;
			this.txtTenBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTenBN.Location = new global::System.Drawing.Point(139, 20);
			this.txtTenBN.MaxLength = 100;
			this.txtTenBN.Name = "txtTenBN";
			this.txtTenBN.Size = new global::System.Drawing.Size(370, 21);
			this.txtTenBN.TabIndex = 0;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(295, 126);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(69, 23);
			this.label2.TabIndex = 49;
			this.label2.Text = "đến ngày";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.optNgay.AutoSize = true;
			this.optNgay.Location = new global::System.Drawing.Point(37, 144);
			this.optNgay.Name = "optNgay";
			this.optNgay.Size = new global::System.Drawing.Size(72, 19);
			this.optNgay.TabIndex = 48;
			this.optNgay.Text = "Từ ngày:";
			this.optNgay.UseVisualStyleBackColor = true;
			this.dtpNam.CustomFormat = "yyyy ";
			this.dtpNam.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNam.DropDownCalendar.Name = "";
			this.dtpNam.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNam.Location = new global::System.Drawing.Point(607, 99);
			this.dtpNam.Name = "dtpNam";
			this.dtpNam.ShowUpDown = true;
			this.dtpNam.Size = new global::System.Drawing.Size(113, 21);
			this.dtpNam.TabIndex = 47;
			this.dtpNam.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.optNam.AutoSize = true;
			this.optNam.Location = new global::System.Drawing.Point(515, 102);
			this.optNam.Name = "optNam";
			this.optNam.Size = new global::System.Drawing.Size(86, 19);
			this.optNam.TabIndex = 46;
			this.optNam.Text = "Theo Năm:";
			this.optNam.UseVisualStyleBackColor = true;
			this.cboQuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Quý 1";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Quý 2";
			uicomboBoxItem2.Value = 2;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Quý 3";
			uicomboBoxItem3.Value = 3;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Quý 4";
			uicomboBoxItem4.Value = 4;
			this.cboQuy.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.cboQuy.Location = new global::System.Drawing.Point(370, 99);
			this.cboQuy.Name = "cboQuy";
			this.cboQuy.Size = new global::System.Drawing.Size(139, 21);
			this.cboQuy.TabIndex = 45;
			this.cboQuy.Text = "Chọn Quý";
			this.optQuy.AutoSize = true;
			this.optQuy.Location = new global::System.Drawing.Point(284, 99);
			this.optQuy.Name = "optQuy";
			this.optQuy.Size = new global::System.Drawing.Size(80, 19);
			this.optQuy.TabIndex = 44;
			this.optQuy.Text = "Theo Quý:";
			this.optQuy.UseVisualStyleBackColor = true;
			this.cboThang.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Tháng 1";
			uicomboBoxItem5.Value = "1";
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Tháng 2";
			uicomboBoxItem6.Value = "2";
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "Tháng 3";
			uicomboBoxItem7.Value = "3";
			uicomboBoxItem8.FormatStyle.Alpha = 0;
			uicomboBoxItem8.IsSeparator = false;
			uicomboBoxItem8.Text = "Tháng 4";
			uicomboBoxItem8.Value = "4";
			uicomboBoxItem9.FormatStyle.Alpha = 0;
			uicomboBoxItem9.IsSeparator = false;
			uicomboBoxItem9.Text = "Tháng 5";
			uicomboBoxItem9.Value = "5";
			uicomboBoxItem10.FormatStyle.Alpha = 0;
			uicomboBoxItem10.IsSeparator = false;
			uicomboBoxItem10.Text = "Tháng 6";
			uicomboBoxItem10.Value = "6";
			uicomboBoxItem11.FormatStyle.Alpha = 0;
			uicomboBoxItem11.IsSeparator = false;
			uicomboBoxItem11.Text = "Tháng 7";
			uicomboBoxItem11.Value = "7";
			uicomboBoxItem12.FormatStyle.Alpha = 0;
			uicomboBoxItem12.IsSeparator = false;
			uicomboBoxItem12.Text = "Tháng 8";
			uicomboBoxItem12.Value = "8";
			uicomboBoxItem13.FormatStyle.Alpha = 0;
			uicomboBoxItem13.IsSeparator = false;
			uicomboBoxItem13.Text = "Tháng 9";
			uicomboBoxItem13.Value = "9";
			uicomboBoxItem14.FormatStyle.Alpha = 0;
			uicomboBoxItem14.IsSeparator = false;
			uicomboBoxItem14.Text = "Tháng 10";
			uicomboBoxItem14.Value = "10";
			uicomboBoxItem15.FormatStyle.Alpha = 0;
			uicomboBoxItem15.IsSeparator = false;
			uicomboBoxItem15.Text = "Tháng 11";
			uicomboBoxItem15.Value = "11";
			uicomboBoxItem16.FormatStyle.Alpha = 0;
			uicomboBoxItem16.IsSeparator = false;
			uicomboBoxItem16.Text = "Tháng 12";
			uicomboBoxItem16.Value = "12";
			this.cboThang.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem5,
				uicomboBoxItem6,
				uicomboBoxItem7,
				uicomboBoxItem8,
				uicomboBoxItem9,
				uicomboBoxItem10,
				uicomboBoxItem11,
				uicomboBoxItem12,
				uicomboBoxItem13,
				uicomboBoxItem14,
				uicomboBoxItem15,
				uicomboBoxItem16
			});
			this.cboThang.Location = new global::System.Drawing.Point(139, 99);
			this.cboThang.Name = "cboThang";
			this.cboThang.Size = new global::System.Drawing.Size(139, 21);
			this.cboThang.TabIndex = 43;
			this.cboThang.Text = "Chọn tháng";
			this.optThang.AutoSize = true;
			this.optThang.Checked = true;
			this.optThang.Location = new global::System.Drawing.Point(37, 99);
			this.optThang.Name = "optThang";
			this.optThang.Size = new global::System.Drawing.Size(94, 19);
			this.optThang.TabIndex = 42;
			this.optThang.TabStop = true;
			this.optThang.Text = "Theo Tháng:";
			this.optThang.UseVisualStyleBackColor = true;
			this.panel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel2.Controls.Add(this.grdList);
			this.panel2.Location = new global::System.Drawing.Point(6, 181);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(772, 280);
			this.panel2.TabIndex = 37;
			this.grdList.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideColumnsWhenGrouped = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(772, 280);
			this.grdList.TabIndex = 12;
			this.grdList.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtthuoc._backcolor = global::System.Drawing.SystemColors.Control;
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
			this.txtthuoc.Location = new global::System.Drawing.Point(139, 73);
			this.txtthuoc.MaxHeight = -1;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(581, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 2;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.txtLoaithuoc._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLoaithuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc.AllowedSelectPrice = false;
			this.txtLoaithuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaithuoc.AutoCompleteList");
			this.txtLoaithuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaithuoc.CaseSensitive = false;
			this.txtLoaithuoc.CompareNoID = true;
			this.txtLoaithuoc.DefaultCode = "-1";
			this.txtLoaithuoc.DefaultID = "-1";
			this.txtLoaithuoc.Drug_ID = null;
			this.txtLoaithuoc.ExtraWidth = 0;
			this.txtLoaithuoc.ExtraWidth_Pre = 0;
			this.txtLoaithuoc.FillValueAfterSelect = false;
			this.txtLoaithuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaithuoc.GridView = false;
			this.txtLoaithuoc.Location = new global::System.Drawing.Point(139, 46);
			this.txtLoaithuoc.MaxHeight = -1;
			this.txtLoaithuoc.MinTypedCharacters = 2;
			this.txtLoaithuoc.MyCode = "-1";
			this.txtLoaithuoc.MyID = "-1";
			this.txtLoaithuoc.Name = "txtLoaithuoc";
			this.txtLoaithuoc.RaiseEvent = true;
			this.txtLoaithuoc.RaiseEventEnter = true;
			this.txtLoaithuoc.RaiseEventEnterWhenEmpty = true;
			this.txtLoaithuoc.SelectedIndex = -1;
			this.txtLoaithuoc.Size = new global::System.Drawing.Size(581, 21);
			this.txtLoaithuoc.splitChar = '@';
			this.txtLoaithuoc.splitCharIDAndCode = '#';
			this.txtLoaithuoc.TabIndex = 1;
			this.txtLoaithuoc.txtMyCode = null;
			this.txtLoaithuoc.txtMyCode_Edit = null;
			this.txtLoaithuoc.txtMyID = null;
			this.txtLoaithuoc.txtMyID_Edit = null;
			this.txtLoaithuoc.txtMyName = null;
			this.txtLoaithuoc.txtMyName_Edit = null;
			this.txtLoaithuoc.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(6, 73);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(126, 23);
			this.label6.TabIndex = 33;
			this.label6.Text = "Tên thuốc";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(6, 46);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(126, 23);
			this.label7.TabIndex = 32;
			this.label7.Text = "Loại thuốc";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkTheoNhomThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTheoNhomThuoc.Location = new global::System.Drawing.Point(139, 152);
			this.chkTheoNhomThuoc.Name = "chkTheoNhomThuoc";
			this.chkTheoNhomThuoc.Size = new global::System.Drawing.Size(237, 23);
			this.chkTheoNhomThuoc.TabIndex = 7;
			this.chkTheoNhomThuoc.Text = "Báo cáo nhóm theo loại  vắc xin?";
			this.dtToDate.CustomFormat = "dd/MM/yyyy ";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(370, 126);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtToDate.TabIndex = 4;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy ";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(139, 126);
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
			base.Name = "frm_baocao_phanungnang_sautiemchung";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BÁO CÁO CÁC TRƯỜNG HỢP TAI BIẾN NẶNG SAU TIÊM CHỦNG";
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_phanungnang_sautiemchung_KeyDown_1);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040003D6 RID: 982
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040003D7 RID: 983
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040003D8 RID: 984
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040003D9 RID: 985
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x040003DA RID: 986
		private global::Janus.Windows.EditControls.UIButton cmdBaoCao;

		// Token: 0x040003DB RID: 987
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040003DC RID: 988
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040003DD RID: 989
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040003DE RID: 990
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040003DF RID: 991
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040003E0 RID: 992
		private global::Janus.Windows.EditControls.UICheckBox chkTheoNhomThuoc;

		// Token: 0x040003E1 RID: 993
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040003E2 RID: 994
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040003E3 RID: 995
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040003E4 RID: 996
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040003E5 RID: 997
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040003E6 RID: 998
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040003E7 RID: 999
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040003E8 RID: 1000
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtLoaithuoc;

		// Token: 0x040003E9 RID: 1001
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x040003EA RID: 1002
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040003EB RID: 1003
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNam;

		// Token: 0x040003EC RID: 1004
		private global::System.Windows.Forms.RadioButton optNam;

		// Token: 0x040003ED RID: 1005
		private global::Janus.Windows.EditControls.UIComboBox cboQuy;

		// Token: 0x040003EE RID: 1006
		private global::System.Windows.Forms.RadioButton optQuy;

		// Token: 0x040003EF RID: 1007
		private global::Janus.Windows.EditControls.UIComboBox cboThang;

		// Token: 0x040003F0 RID: 1008
		private global::System.Windows.Forms.RadioButton optThang;

		// Token: 0x040003F1 RID: 1009
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040003F2 RID: 1010
		private global::System.Windows.Forms.RadioButton optNgay;

		// Token: 0x040003F3 RID: 1011
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040003F4 RID: 1012
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040003F5 RID: 1013
		internal global::System.Windows.Forms.TextBox txtTenBN;

		// Token: 0x040003F6 RID: 1014
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtGioitinh;
	}
}
