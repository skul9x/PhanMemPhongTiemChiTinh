namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000038 RID: 56
	public partial class frm_tonghopphatsinh_nhapxuat : global::System.Windows.Forms.Form
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x00078EDC File Offset: 0x000770DC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00078F14 File Offset: 0x00077114
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_tonghopphatsinh_nhapxuat));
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
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdBaoCao = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.lblKhoXuat = new global::System.Windows.Forms.Label();
			this.txtKhoXuat = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtKho = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboKieubangke = new global::System.Windows.Forms.ComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboKieutonghop = new global::System.Windows.Forms.ComboBox();
			this.optNgay = new global::System.Windows.Forms.RadioButton();
			this.dtpNam = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.optNam = new global::System.Windows.Forms.RadioButton();
			this.cboQuy = new global::Janus.Windows.EditControls.UIComboBox();
			this.optQuy = new global::System.Windows.Forms.RadioButton();
			this.cboThang = new global::Janus.Windows.EditControls.UIComboBox();
			this.optThang = new global::System.Windows.Forms.RadioButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblLoaikho = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.grdChitiet = new global::Janus.Windows.GridEX.GridEX();
			this.grdTonghop = new global::Janus.Windows.GridEX.GridEX();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.txtLoaithuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.lblKhonhap = new global::System.Windows.Forms.Label();
			this.cboKho = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdTonghop).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(913, 66);
			this.panel1.TabIndex = 1;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_TONGHOPPHATSINHNHAP";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(913, 66);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "TỔNG HỢP PHÁT SINH NHẬP";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(6, 636);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(51, 15);
			this.label1.TabIndex = 7;
			this.label1.Text = "Ngày in ";
			this.dtNgayIn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtNgayIn.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayIn.Location = new global::System.Drawing.Point(69, 634);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(134, 21);
			this.dtNgayIn.TabIndex = 13;
			this.cmdBaoCao.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdBaoCao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdBaoCao.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdBaoCao.Image");
			this.cmdBaoCao.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdBaoCao.Location = new global::System.Drawing.Point(647, 628);
			this.cmdBaoCao.Name = "cmdBaoCao";
			this.cmdBaoCao.Size = new global::System.Drawing.Size(124, 30);
			this.cmdBaoCao.TabIndex = 16;
			this.cmdBaoCao.Text = "In báo cáo";
			this.cmdBaoCao.Click += new global::System.EventHandler(this.cmdBaoCao_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(777, 628);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(124, 30);
			this.cmdExit.TabIndex = 18;
			this.cmdExit.Text = "Thoát ";
			this.uiGroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.lblKhoXuat);
			this.uiGroupBox1.Controls.Add(this.txtKhoXuat);
			this.uiGroupBox1.Controls.Add(this.txtKho);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboKieubangke);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboKieutonghop);
			this.uiGroupBox1.Controls.Add(this.optNgay);
			this.uiGroupBox1.Controls.Add(this.dtpNam);
			this.uiGroupBox1.Controls.Add(this.optNam);
			this.uiGroupBox1.Controls.Add(this.cboQuy);
			this.uiGroupBox1.Controls.Add(this.optQuy);
			this.uiGroupBox1.Controls.Add(this.cboThang);
			this.uiGroupBox1.Controls.Add(this.optThang);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.lblLoaikho);
			this.uiGroupBox1.Controls.Add(this.panel2);
			this.uiGroupBox1.Controls.Add(this.txtthuoc);
			this.uiGroupBox1.Controls.Add(this.txtLoaithuoc);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.lblKhonhap);
			this.uiGroupBox1.Controls.Add(this.cboKho);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 64);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(913, 555);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin báo cáo";
			this.lblKhoXuat.Location = new global::System.Drawing.Point(514, 27);
			this.lblKhoXuat.Name = "lblKhoXuat";
			this.lblKhoXuat.Size = new global::System.Drawing.Size(105, 20);
			this.lblKhoXuat.TabIndex = 47;
			this.lblKhoXuat.Text = "Chọn kho xuất:";
			this.lblKhoXuat.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKhoXuat._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKhoXuat._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoXuat._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoXuat.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoXuat.AutoCompleteList");
			this.txtKhoXuat.CaseSensitive = false;
			this.txtKhoXuat.CompareNoID = true;
			this.txtKhoXuat.DefaultCode = "-1";
			this.txtKhoXuat.DefaultID = "-1";
			this.txtKhoXuat.Drug_ID = null;
			this.txtKhoXuat.ExtraWidth = 0;
			this.txtKhoXuat.FillValueAfterSelect = false;
			this.txtKhoXuat.Location = new global::System.Drawing.Point(620, 27);
			this.txtKhoXuat.MaxHeight = 350;
			this.txtKhoXuat.MinTypedCharacters = 2;
			this.txtKhoXuat.MyCode = "-1";
			this.txtKhoXuat.MyID = "-1";
			this.txtKhoXuat.MyText = "";
			this.txtKhoXuat.Name = "txtKhoXuat";
			this.txtKhoXuat.RaiseEvent = false;
			this.txtKhoXuat.RaiseEventEnter = false;
			this.txtKhoXuat.RaiseEventEnterWhenEmpty = false;
			this.txtKhoXuat.SelectedIndex = -1;
			this.txtKhoXuat.Size = new global::System.Drawing.Size(289, 21);
			this.txtKhoXuat.splitChar = '@';
			this.txtKhoXuat.splitCharIDAndCode = '#';
			this.txtKhoXuat.TabIndex = 46;
			this.txtKhoXuat.TakeCode = false;
			this.txtKhoXuat.txtMyCode = null;
			this.txtKhoXuat.txtMyCode_Edit = null;
			this.txtKhoXuat.txtMyID = null;
			this.txtKhoXuat.txtMyID_Edit = null;
			this.txtKhoXuat.txtMyName = null;
			this.txtKhoXuat.txtMyName_Edit = null;
			this.txtKhoXuat.txtNext = null;
			this.txtKho._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKho._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKho._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKho.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKho.AutoCompleteList");
			this.txtKho.CaseSensitive = false;
			this.txtKho.CompareNoID = true;
			this.txtKho.DefaultCode = "-1";
			this.txtKho.DefaultID = "-1";
			this.txtKho.Drug_ID = null;
			this.txtKho.ExtraWidth = 0;
			this.txtKho.FillValueAfterSelect = false;
			this.txtKho.Location = new global::System.Drawing.Point(142, 27);
			this.txtKho.MaxHeight = 350;
			this.txtKho.MinTypedCharacters = 2;
			this.txtKho.MyCode = "-1";
			this.txtKho.MyID = "-1";
			this.txtKho.MyText = "";
			this.txtKho.Name = "txtKho";
			this.txtKho.RaiseEvent = false;
			this.txtKho.RaiseEventEnter = false;
			this.txtKho.RaiseEventEnterWhenEmpty = false;
			this.txtKho.SelectedIndex = -1;
			this.txtKho.Size = new global::System.Drawing.Size(369, 21);
			this.txtKho.splitChar = '@';
			this.txtKho.splitCharIDAndCode = '#';
			this.txtKho.TabIndex = 45;
			this.txtKho.TakeCode = false;
			this.txtKho.txtMyCode = null;
			this.txtKho.txtMyCode_Edit = null;
			this.txtKho.txtMyID = null;
			this.txtKho.txtMyID_Edit = null;
			this.txtKho.txtMyName = null;
			this.txtKho.txtMyName_Edit = null;
			this.txtKho.txtNext = null;
			this.txtKho.TextChanged += new global::System.EventHandler(this.txtKho_TextChanged);
			this.label5.Location = new global::System.Drawing.Point(523, 134);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(81, 20);
			this.label5.TabIndex = 44;
			this.label5.Text = "Loại báo cáo:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKieubangke.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboKieubangke.FormattingEnabled = true;
			this.cboKieubangke.Items.AddRange(new object[]
			{
				"Báo cáo chi tiết",
				"Báo cáo tổng hợp"
			});
			this.cboKieubangke.Location = new global::System.Drawing.Point(609, 131);
			this.cboKieubangke.Name = "cboKieubangke";
			this.cboKieubangke.Size = new global::System.Drawing.Size(164, 23);
			this.cboKieubangke.TabIndex = 12;
			this.label4.Location = new global::System.Drawing.Point(12, 134);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(124, 20);
			this.label4.TabIndex = 42;
			this.label4.Text = "Kiểu bảng kê:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKieutonghop.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboKieutonghop.FormattingEnabled = true;
			this.cboKieutonghop.Items.AddRange(new object[]
			{
				"Tổng hợp phát sinh nhập",
				"Tổng hợp phát sinh xuất"
			});
			this.cboKieutonghop.Location = new global::System.Drawing.Point(141, 131);
			this.cboKieutonghop.Name = "cboKieutonghop";
			this.cboKieutonghop.Size = new global::System.Drawing.Size(370, 23);
			this.cboKieutonghop.TabIndex = 11;
			this.cboKieutonghop.SelectedIndexChanged += new global::System.EventHandler(this.cboKieutonghop_SelectedIndexChanged_1);
			this.optNgay.AutoSize = true;
			this.optNgay.Location = new global::System.Drawing.Point(39, 106);
			this.optNgay.Name = "optNgay";
			this.optNgay.Size = new global::System.Drawing.Size(72, 19);
			this.optNgay.TabIndex = 8;
			this.optNgay.Text = "Từ ngày:";
			this.optNgay.UseVisualStyleBackColor = true;
			this.dtpNam.CustomFormat = "yyyy ";
			this.dtpNam.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNam.DropDownCalendar.Name = "";
			this.dtpNam.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNam.Location = new global::System.Drawing.Point(609, 80);
			this.dtpNam.Name = "dtpNam";
			this.dtpNam.ShowUpDown = true;
			this.dtpNam.Size = new global::System.Drawing.Size(113, 21);
			this.dtpNam.TabIndex = 7;
			this.dtpNam.Value = new global::System.DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.dtpNam.ValueChanged += new global::System.EventHandler(this.dtpNam_ValueChanged);
			this.optNam.AutoSize = true;
			this.optNam.Location = new global::System.Drawing.Point(517, 82);
			this.optNam.Name = "optNam";
			this.optNam.Size = new global::System.Drawing.Size(86, 19);
			this.optNam.TabIndex = 6;
			this.optNam.Text = "Theo Năm:";
			this.optNam.UseVisualStyleBackColor = true;
			this.optNam.CheckedChanged += new global::System.EventHandler(this.optNam_CheckedChanged);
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
			this.cboQuy.Location = new global::System.Drawing.Point(372, 80);
			this.cboQuy.Name = "cboQuy";
			this.cboQuy.Size = new global::System.Drawing.Size(139, 21);
			this.cboQuy.TabIndex = 5;
			this.cboQuy.Text = "Chọn Quý";
			this.cboQuy.SelectedIndexChanged += new global::System.EventHandler(this.cboQuy_SelectedIndexChanged);
			this.optQuy.AutoSize = true;
			this.optQuy.Location = new global::System.Drawing.Point(286, 82);
			this.optQuy.Name = "optQuy";
			this.optQuy.Size = new global::System.Drawing.Size(80, 19);
			this.optQuy.TabIndex = 4;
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
			this.cboThang.Location = new global::System.Drawing.Point(141, 80);
			this.cboThang.Name = "cboThang";
			this.cboThang.Size = new global::System.Drawing.Size(139, 21);
			this.cboThang.TabIndex = 3;
			this.cboThang.Text = "Chọn tháng";
			this.cboThang.SelectedIndexChanged += new global::System.EventHandler(this.cboThang_SelectedIndexChanged);
			this.optThang.AutoSize = true;
			this.optThang.Checked = true;
			this.optThang.Location = new global::System.Drawing.Point(39, 82);
			this.optThang.Name = "optThang";
			this.optThang.Size = new global::System.Drawing.Size(94, 19);
			this.optThang.TabIndex = 2;
			this.optThang.TabStop = true;
			this.optThang.Text = "Theo Tháng:";
			this.optThang.UseVisualStyleBackColor = true;
			this.label2.Location = new global::System.Drawing.Point(314, 106);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(52, 20);
			this.label2.TabIndex = 40;
			this.label2.Text = "đến";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblLoaikho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblLoaikho.ForeColor = global::System.Drawing.Color.Navy;
			this.lblLoaikho.Location = new global::System.Drawing.Point(770, 106);
			this.lblLoaikho.Name = "lblLoaikho";
			this.lblLoaikho.Size = new global::System.Drawing.Size(10, 20);
			this.lblLoaikho.TabIndex = 39;
			this.lblLoaikho.Text = "(Kho chẵn)";
			this.lblLoaikho.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblLoaikho.Visible = false;
			this.panel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.panel2.Controls.Add(this.grdChitiet);
			this.panel2.Controls.Add(this.grdTonghop);
			this.panel2.Location = new global::System.Drawing.Point(6, 160);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(903, 388);
			this.panel2.TabIndex = 37;
			this.grdChitiet.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdChitiet_DesignTimeLayout.LayoutString");
			this.grdChitiet.DesignTimeLayout = gridEXLayout;
			this.grdChitiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdChitiet.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdChitiet.GroupByBoxVisible = false;
			this.grdChitiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdChitiet.Location = new global::System.Drawing.Point(0, 0);
			this.grdChitiet.Name = "grdChitiet";
			this.grdChitiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.Size = new global::System.Drawing.Size(903, 388);
			this.grdChitiet.TabIndex = 12;
			this.grdChitiet.TabStop = false;
			this.grdChitiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdChitiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdTonghop.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdTonghop_DesignTimeLayout.LayoutString");
			this.grdTonghop.DesignTimeLayout = gridEXLayout2;
			this.grdTonghop.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdTonghop.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdTonghop.GroupByBoxVisible = false;
			this.grdTonghop.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdTonghop.Location = new global::System.Drawing.Point(0, 0);
			this.grdTonghop.Name = "grdTonghop";
			this.grdTonghop.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTonghop.Size = new global::System.Drawing.Size(903, 388);
			this.grdTonghop.TabIndex = 13;
			this.grdTonghop.TabStop = false;
			this.grdTonghop.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTonghop.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdTonghop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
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
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(141, 54);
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
			this.txtthuoc.Size = new global::System.Drawing.Size(370, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 1;
			this.txtthuoc.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtthuoc, "Chọn thuốc cần báo cáo");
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
			this.txtLoaithuoc.Location = new global::System.Drawing.Point(728, 103);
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
			this.txtLoaithuoc.Size = new global::System.Drawing.Size(10, 21);
			this.txtLoaithuoc.splitChar = '@';
			this.txtLoaithuoc.splitCharIDAndCode = '#';
			this.txtLoaithuoc.TabIndex = 1;
			this.txtLoaithuoc.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtLoaithuoc, "Chọn nhóm thuốc(Có thể nhấn phím space(cách) để hiển thị tất cả các nhóm)");
			this.txtLoaithuoc.txtMyCode = null;
			this.txtLoaithuoc.txtMyCode_Edit = null;
			this.txtLoaithuoc.txtMyID = null;
			this.txtLoaithuoc.txtMyID_Edit = null;
			this.txtLoaithuoc.txtMyName = null;
			this.txtLoaithuoc.txtMyName_Edit = null;
			this.txtLoaithuoc.txtNext = null;
			this.txtLoaithuoc.Visible = false;
			this.label6.Location = new global::System.Drawing.Point(5, 55);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(130, 20);
			this.label6.TabIndex = 33;
			this.label6.Text = "Tên thuốc:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Location = new global::System.Drawing.Point(680, 101);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(23, 20);
			this.label7.TabIndex = 32;
			this.label7.Text = "Nhóm thuốc";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Visible = false;
			this.lblKhonhap.Location = new global::System.Drawing.Point(6, 27);
			this.lblKhonhap.Name = "lblKhonhap";
			this.lblKhonhap.Size = new global::System.Drawing.Size(130, 20);
			this.lblKhonhap.TabIndex = 8;
			this.lblKhonhap.Text = "Chọn kho nhập:";
			this.lblKhonhap.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKho.Location = new global::System.Drawing.Point(754, 103);
			this.cboKho.Name = "cboKho";
			this.cboKho.Size = new global::System.Drawing.Size(10, 21);
			this.cboKho.TabIndex = 0;
			this.cboKho.Text = "Kho";
			this.toolTip1.SetToolTip(this.cboKho, "Chọn kho để báo cáo");
			this.cboKho.Visible = false;
			this.dtToDate.CustomFormat = "dd/MM/yyyy ";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(372, 105);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtToDate.TabIndex = 10;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy ";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(141, 104);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(139, 21);
			this.dtFromDate.TabIndex = 9;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(514, 628);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(124, 30);
			this.cmdExportToExcel.TabIndex = 17;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.printDialog1.UseEXDialog = true;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(913, 667);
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
			base.Name = "frm_tonghopphatsinh_nhapxuat";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "TỔNG HỢP PHÁT SINH NHẬP";
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_tonghopphatsinh_nhapxuat_KeyDown_1);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdChitiet).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdTonghop).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000699 RID: 1689
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400069A RID: 1690
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400069B RID: 1691
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400069C RID: 1692
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x0400069D RID: 1693
		private global::Janus.Windows.EditControls.UIButton cmdBaoCao;

		// Token: 0x0400069E RID: 1694
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400069F RID: 1695
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040006A0 RID: 1696
		private global::System.Windows.Forms.Label lblKhonhap;

		// Token: 0x040006A1 RID: 1697
		private global::Janus.Windows.EditControls.UIComboBox cboKho;

		// Token: 0x040006A2 RID: 1698
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040006A3 RID: 1699
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040006A4 RID: 1700
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040006A5 RID: 1701
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040006A6 RID: 1702
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x040006A7 RID: 1703
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040006A8 RID: 1704
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040006A9 RID: 1705
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040006AA RID: 1706
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040006AB RID: 1707
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x040006AC RID: 1708
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040006AD RID: 1709
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040006AE RID: 1710
		private global::System.Windows.Forms.Label lblLoaikho;

		// Token: 0x040006AF RID: 1711
		private global::Janus.Windows.GridEX.GridEX grdChitiet;

		// Token: 0x040006B0 RID: 1712
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040006B1 RID: 1713
		private global::System.Windows.Forms.RadioButton optNgay;

		// Token: 0x040006B2 RID: 1714
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNam;

		// Token: 0x040006B3 RID: 1715
		private global::System.Windows.Forms.RadioButton optNam;

		// Token: 0x040006B4 RID: 1716
		private global::Janus.Windows.EditControls.UIComboBox cboQuy;

		// Token: 0x040006B5 RID: 1717
		private global::System.Windows.Forms.RadioButton optQuy;

		// Token: 0x040006B6 RID: 1718
		private global::Janus.Windows.EditControls.UIComboBox cboThang;

		// Token: 0x040006B7 RID: 1719
		private global::System.Windows.Forms.RadioButton optThang;

		// Token: 0x040006B8 RID: 1720
		private global::System.Windows.Forms.ComboBox cboKieutonghop;

		// Token: 0x040006B9 RID: 1721
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040006BA RID: 1722
		private global::System.Windows.Forms.ComboBox cboKieubangke;

		// Token: 0x040006BB RID: 1723
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040006BC RID: 1724
		private global::Janus.Windows.GridEX.GridEX grdTonghop;

		// Token: 0x040006BD RID: 1725
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaithuoc;

		// Token: 0x040006BE RID: 1726
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKho;

		// Token: 0x040006BF RID: 1727
		private global::System.Windows.Forms.Label lblKhoXuat;

		// Token: 0x040006C0 RID: 1728
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoXuat;
	}
}
