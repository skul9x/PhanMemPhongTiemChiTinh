namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000D5 RID: 213
	public partial class frm_Taobenhnhancapcuu : global::VNS.Libs.BaseForm
	{
		// Token: 0x060013B8 RID: 5048 RVA: 0x002719EC File Offset: 0x0026FBEC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00271A24 File Offset: 0x0026FC24
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Taobenhnhancapcuu));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.label8 = new global::System.Windows.Forms.Label();
			this.lblNgheNghiep = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.chkChuyenVien = new global::Janus.Windows.EditControls.UICheckBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.cboPatientSex = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label46 = new global::System.Windows.Forms.Label();
			this.lblHoten = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtCreateDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdThemmoiDiachinh = new global::Janus.Windows.EditControls.UIButton();
			this.txtTrieuChungBD = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtDantoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkTudongthemmoi = new global::System.Windows.Forms.CheckBox();
			this.cmdLaysoBANoitru = new global::Janus.Windows.EditControls.UIButton();
			this.label6 = new global::System.Windows.Forms.Label();
			this.lblDiachiBN = new global::System.Windows.Forms.Label();
			this.cmdGetBV = new global::Janus.Windows.EditControls.UIButton();
			this.txtTEN_BN = new global::System.Windows.Forms.TextBox();
			this.txtCMT = new global::System.Windows.Forms.TextBox();
			this.txtNamSinh = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtMaBN = new global::System.Windows.Forms.TextBox();
			this.txtMaLankham = new global::System.Windows.Forms.TextBox();
			this.txtSolankham = new global::System.Windows.Forms.TextBox();
			this.pnlMain = new global::System.Windows.Forms.Panel();
			this.pnlRight = new global::System.Windows.Forms.Panel();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.tabControl1 = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.txtGhiChu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBedCode = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtRoom_code = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdGiuong = new global::Janus.Windows.GridEX.GridEX();
			this.grdBuong = new global::Janus.Windows.GridEX.GridEX();
			this.cboGia = new global::Janus.Windows.GridEX.EditControls.MultiColumnCombo();
			this.txtGia = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label23 = new global::System.Windows.Forms.Label();
			this.label29 = new global::System.Windows.Forms.Label();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtPhut = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label27 = new global::System.Windows.Forms.Label();
			this.txtGio = new global::Janus.Windows.GridEX.EditControls.NumericEditBox();
			this.label28 = new global::System.Windows.Forms.Label();
			this.dtNgayChuyen = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtKhoanoitru = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label26 = new global::System.Windows.Forms.Label();
			this.txtSoBenhAn = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.vbLine3 = new global::VNS.UCs.VBLine();
			this.txtSoDT = new global::System.Windows.Forms.TextBox();
			this.chkLaysokham = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtSoKcb = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtXaphuong = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtQuanhuyen = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtTinhTp = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkTpQH = new global::System.Windows.Forms.CheckBox();
			this.txtNgheNghiep = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtDiachi = new global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi();
			this.dtpBOD = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.tabPage3 = new global::System.Windows.Forms.TabPage();
			this.txtNoichuyenden = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.pnlTieuDe = new global::System.Windows.Forms.Panel();
			this.label18 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.lblDoituongKCB = new global::System.Windows.Forms.Label();
			this.dtpInputDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cmdThemMoiBN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.ucTamung1 = new global::VNS.HIS.UCs.Noitru.ucTamung();
			this.ucBHYT1 = new global::VNS.HIS.UI.Forms.Dungchung.UCs.ucBHYT();
			this.pnlMain.SuspendLayout();
			this.pnlRight.SuspendLayout();
			this.panel2.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdGiuong).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdBuong).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.cboGia).BeginInit();
			this.tabPage3.SuspendLayout();
			this.panel1.SuspendLayout();
			this.pnlTieuDe.SuspendLayout();
			this.pnlBottom.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Red;
			this.label8.Location = new global::System.Drawing.Point(490, 9);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(98, 21);
			this.label8.TabIndex = 448;
			this.label8.Text = "Năm sinh:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblNgheNghiep.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNgheNghiep.Location = new global::System.Drawing.Point(490, 39);
			this.lblNgheNghiep.Name = "lblNgheNghiep";
			this.lblNgheNghiep.Size = new global::System.Drawing.Size(98, 21);
			this.lblNgheNghiep.TabIndex = 443;
			this.lblNgheNghiep.Text = "Nghề nghiệp:";
			this.lblNgheNghiep.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label17.Location = new global::System.Drawing.Point(1, 88);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(108, 21);
			this.label17.TabIndex = 418;
			this.label17.Text = "Triệu chứng BĐ:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkChuyenVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChuyenVien.Location = new global::System.Drawing.Point(483, 230);
			this.chkChuyenVien.Name = "chkChuyenVien";
			this.chkChuyenVien.Size = new global::System.Drawing.Size(111, 23);
			this.chkChuyenVien.TabIndex = 12;
			this.chkChuyenVien.TabStop = false;
			this.chkChuyenVien.Text = "BV chuyển đến";
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new global::System.Drawing.Point(385, 69);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(87, 21);
			this.label14.TabIndex = 412;
			this.label14.Text = "Lần khám thứ:";
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(241, 41);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(82, 15);
			this.label12.TabIndex = 407;
			this.label12.Text = "Số CMT:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboPatientSex.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPatientSex.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Nam";
			uicomboBoxItem.Value = 0;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nữ";
			uicomboBoxItem2.Value = 1;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Khác";
			uicomboBoxItem3.Value = 2;
			this.cboPatientSex.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboPatientSex.Location = new global::System.Drawing.Point(111, 36);
			this.cboPatientSex.Name = "cboPatientSex";
			this.cboPatientSex.Size = new global::System.Drawing.Size(126, 21);
			this.cboPatientSex.TabIndex = 16;
			this.cboPatientSex.Text = "Giới tính";
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Red;
			this.label11.Location = new global::System.Drawing.Point(1, 35);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(108, 21);
			this.label11.TabIndex = 404;
			this.label11.Text = "Giới tính";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(490, 90);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(98, 21);
			this.label9.TabIndex = 401;
			this.label9.Text = "Số ĐT liên hệ:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuoi.Location = new global::System.Drawing.Point(746, 10);
			this.txtTuoi.MaxLength = 3;
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.Numeric = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(51, 21);
			this.txtTuoi.TabIndex = 15;
			this.txtTuoi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label46.AutoSize = true;
			this.label46.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label46.ForeColor = global::System.Drawing.Color.Red;
			this.label46.Location = new global::System.Drawing.Point(709, 13);
			this.label46.Name = "label46";
			this.label46.Size = new global::System.Drawing.Size(31, 15);
			this.label46.TabIndex = 4;
			this.label46.Text = "Tuổi";
			this.lblHoten.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblHoten.ForeColor = global::System.Drawing.Color.Red;
			this.lblHoten.Location = new global::System.Drawing.Point(1, 6);
			this.lblHoten.Name = "lblHoten";
			this.lblHoten.Size = new global::System.Drawing.Size(108, 21);
			this.lblHoten.TabIndex = 387;
			this.lblHoten.Text = "Tên BN :";
			this.lblHoten.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Red;
			this.label3.Location = new global::System.Drawing.Point(515, 68);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(85, 21);
			this.label3.TabIndex = 385;
			this.label3.Text = "Ngày khám:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy";
			this.dtCreateDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtCreateDate.Location = new global::System.Drawing.Point(600, 68);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new global::System.Drawing.Size(112, 21);
			this.dtCreateDate.TabIndex = 1;
			this.dtCreateDate.TabStop = false;
			this.dtCreateDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(214, 68);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(72, 21);
			this.label2.TabIndex = 2;
			this.label2.Text = "Mã khám :";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Red;
			this.label1.Location = new global::System.Drawing.Point(14, 69);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(107, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã Bệnh nhân :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdThemmoiDiachinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemmoiDiachinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemmoiDiachinh.Image");
			this.cmdThemmoiDiachinh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdThemmoiDiachinh.Location = new global::System.Drawing.Point(462, 61);
			this.cmdThemmoiDiachinh.Name = "cmdThemmoiDiachinh";
			this.cmdThemmoiDiachinh.Size = new global::System.Drawing.Size(25, 25);
			this.cmdThemmoiDiachinh.TabIndex = 610;
			this.cmdThemmoiDiachinh.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdThemmoiDiachinh, "Thêm mới địa chính");
			this.txtTrieuChungBD._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtTrieuChungBD._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrieuChungBD._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTrieuChungBD.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTrieuChungBD.AutoCompleteList");
			this.txtTrieuChungBD.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTrieuChungBD.CaseSensitive = false;
			this.txtTrieuChungBD.CompareNoID = true;
			this.txtTrieuChungBD.DefaultCode = "-1";
			this.txtTrieuChungBD.DefaultID = "-1";
			this.txtTrieuChungBD.Drug_ID = null;
			this.txtTrieuChungBD.ExtraWidth = 0;
			this.txtTrieuChungBD.FillValueAfterSelect = false;
			this.txtTrieuChungBD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTrieuChungBD.LOAI_DANHMUC = "TRIEU_CHUNG";
			this.txtTrieuChungBD.Location = new global::System.Drawing.Point(111, 88);
			this.txtTrieuChungBD.MaxHeight = -1;
			this.txtTrieuChungBD.MinTypedCharacters = 2;
			this.txtTrieuChungBD.MyCode = "-1";
			this.txtTrieuChungBD.MyID = "-1";
			this.txtTrieuChungBD.Name = "txtTrieuChungBD";
			this.txtTrieuChungBD.RaiseEvent = false;
			this.txtTrieuChungBD.RaiseEventEnter = false;
			this.txtTrieuChungBD.RaiseEventEnterWhenEmpty = false;
			this.txtTrieuChungBD.SelectedIndex = -1;
			this.txtTrieuChungBD.Size = new global::System.Drawing.Size(348, 21);
			this.txtTrieuChungBD.splitChar = '@';
			this.txtTrieuChungBD.splitCharIDAndCode = '#';
			this.txtTrieuChungBD.TabIndex = 21;
			this.txtTrieuChungBD.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtTrieuChungBD, "Nhấn vào đây để xem và bổ sung thêm danh mục triệu chứng ban đầu");
			this.txtTrieuChungBD.txtMyCode = null;
			this.txtTrieuChungBD.txtMyCode_Edit = null;
			this.txtTrieuChungBD.txtMyID = null;
			this.txtTrieuChungBD.txtMyID_Edit = null;
			this.txtTrieuChungBD.txtMyName = null;
			this.txtTrieuChungBD.txtMyName_Edit = null;
			this.txtTrieuChungBD.txtNext = null;
			this.txtDantoc._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDantoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDantoc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDantoc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDantoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDantoc.AutoCompleteList");
			this.txtDantoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDantoc.CaseSensitive = false;
			this.txtDantoc.CompareNoID = true;
			this.txtDantoc.DefaultCode = "-1";
			this.txtDantoc.DefaultID = "-1";
			this.txtDantoc.Drug_ID = null;
			this.txtDantoc.ExtraWidth = 0;
			this.txtDantoc.FillValueAfterSelect = false;
			this.txtDantoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDantoc.LOAI_DANHMUC = "DAN_TOC";
			this.txtDantoc.Location = new global::System.Drawing.Point(592, 63);
			this.txtDantoc.MaxHeight = -1;
			this.txtDantoc.MinTypedCharacters = 2;
			this.txtDantoc.MyCode = "-1";
			this.txtDantoc.MyID = "-1";
			this.txtDantoc.Name = "txtDantoc";
			this.txtDantoc.RaiseEvent = false;
			this.txtDantoc.RaiseEventEnter = false;
			this.txtDantoc.RaiseEventEnterWhenEmpty = false;
			this.txtDantoc.SelectedIndex = -1;
			this.txtDantoc.Size = new global::System.Drawing.Size(384, 21);
			this.txtDantoc.splitChar = '@';
			this.txtDantoc.splitCharIDAndCode = '#';
			this.txtDantoc.TabIndex = 20;
			this.txtDantoc.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtDantoc, "Nhấn vào đây để xem và bổ sung thêm danh mục dân tộc");
			this.txtDantoc.txtMyCode = null;
			this.txtDantoc.txtMyCode_Edit = null;
			this.txtDantoc.txtMyID = null;
			this.txtDantoc.txtMyID_Edit = null;
			this.txtDantoc.txtMyName = null;
			this.txtDantoc.txtMyName_Edit = null;
			this.txtDantoc.txtNext = null;
			this.chkTudongthemmoi.AutoSize = true;
			this.chkTudongthemmoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTudongthemmoi.Location = new global::System.Drawing.Point(12, 11);
			this.chkTudongthemmoi.Name = "chkTudongthemmoi";
			this.chkTudongthemmoi.Size = new global::System.Drawing.Size(240, 19);
			this.chkTudongthemmoi.TabIndex = 33;
			this.chkTudongthemmoi.TabStop = false;
			this.chkTudongthemmoi.Text = "Tự động thêm mới Bệnh nhân liên tục?";
			this.toolTip1.SetToolTip(this.chkTudongthemmoi, "Chọn mục này nếu bạn muốn hệ thống tự động chuyển sang chế độ thêm mới Bệnh nhân khác ngay sau khi bạn vừa lưu xong Bệnh nhân hiện tại");
			this.chkTudongthemmoi.UseVisualStyleBackColor = true;
			this.cmdLaysoBANoitru.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLaysoBANoitru.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLaysoBANoitru.Image");
			this.cmdLaysoBANoitru.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdLaysoBANoitru.Location = new global::System.Drawing.Point(734, 153);
			this.cmdLaysoBANoitru.Name = "cmdLaysoBANoitru";
			this.cmdLaysoBANoitru.Size = new global::System.Drawing.Size(93, 27);
			this.cmdLaysoBANoitru.TabIndex = 0;
			this.cmdLaysoBANoitru.TabStop = false;
			this.cmdLaysoBANoitru.Text = "Refresh";
			this.toolTip1.SetToolTip(this.cmdLaysoBANoitru, "Lấy lại số bệnh án nội trú");
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(490, 64);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(98, 21);
			this.label6.TabIndex = 581;
			this.label6.Text = "Dân tộc:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblDiachiBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiachiBN.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.lblDiachiBN.Location = new global::System.Drawing.Point(1, 62);
			this.lblDiachiBN.Name = "lblDiachiBN";
			this.lblDiachiBN.Size = new global::System.Drawing.Size(108, 21);
			this.lblDiachiBN.TabIndex = 583;
			this.lblDiachiBN.Text = "Địa chỉ:";
			this.lblDiachiBN.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdGetBV.Enabled = false;
			this.cmdGetBV.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGetBV.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGetBV.Image");
			this.cmdGetBV.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdGetBV.Location = new global::System.Drawing.Point(957, 226);
			this.cmdGetBV.Name = "cmdGetBV";
			this.cmdGetBV.Size = new global::System.Drawing.Size(25, 25);
			this.cmdGetBV.TabIndex = 540;
			this.cmdGetBV.TabStop = false;
			this.txtTEN_BN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTEN_BN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTEN_BN.Location = new global::System.Drawing.Point(111, 7);
			this.txtTEN_BN.Name = "txtTEN_BN";
			this.txtTEN_BN.Size = new global::System.Drawing.Size(348, 21);
			this.txtTEN_BN.TabIndex = 13;
			this.txtCMT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCMT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCMT.Location = new global::System.Drawing.Point(323, 37);
			this.txtCMT.MaxLength = 30;
			this.txtCMT.Name = "txtCMT";
			this.txtCMT.Size = new global::System.Drawing.Size(137, 21);
			this.txtCMT.TabIndex = 17;
			this.txtNamSinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNamSinh.Location = new global::System.Drawing.Point(592, 10);
			this.txtNamSinh.MaxLength = 4;
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.Numeric = true;
			this.txtNamSinh.Size = new global::System.Drawing.Size(111, 21);
			this.txtNamSinh.TabIndex = 14;
			this.txtNamSinh.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBN.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaBN.Location = new global::System.Drawing.Point(124, 69);
			this.txtMaBN.MaxLength = 10;
			this.txtMaBN.Name = "txtMaBN";
			this.txtMaBN.Size = new global::System.Drawing.Size(83, 21);
			this.txtMaBN.TabIndex = 0;
			this.txtMaBN.TabStop = false;
			this.txtMaBN.Text = "123456";
			this.txtMaBN.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtMaLankham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaLankham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLankham.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaLankham.Location = new global::System.Drawing.Point(289, 68);
			this.txtMaLankham.MaxLength = 8;
			this.txtMaLankham.Name = "txtMaLankham";
			this.txtMaLankham.Size = new global::System.Drawing.Size(90, 21);
			this.txtMaLankham.TabIndex = 0;
			this.txtMaLankham.TabStop = false;
			this.txtMaLankham.Text = "14000001";
			this.txtMaLankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSolankham.BackColor = global::System.Drawing.Color.White;
			this.txtSolankham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSolankham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSolankham.ForeColor = global::System.Drawing.Color.Black;
			this.txtSolankham.Location = new global::System.Drawing.Point(474, 68);
			this.txtSolankham.MaxLength = 8;
			this.txtSolankham.Name = "txtSolankham";
			this.txtSolankham.ReadOnly = true;
			this.txtSolankham.Size = new global::System.Drawing.Size(39, 21);
			this.txtSolankham.TabIndex = 0;
			this.txtSolankham.TabStop = false;
			this.txtSolankham.Text = "2";
			this.txtSolankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.pnlMain.Controls.Add(this.pnlRight);
			this.pnlMain.Controls.Add(this.pnlBottom);
			this.pnlMain.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlMain.Location = new global::System.Drawing.Point(0, 0);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new global::System.Drawing.Size(1008, 730);
			this.pnlMain.TabIndex = 595;
			this.pnlRight.Controls.Add(this.panel2);
			this.pnlRight.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlRight.Location = new global::System.Drawing.Point(0, 0);
			this.pnlRight.Name = "pnlRight";
			this.pnlRight.Size = new global::System.Drawing.Size(1008, 691);
			this.pnlRight.TabIndex = 597;
			this.panel2.Controls.Add(this.tabControl1);
			this.panel2.Controls.Add(this.txtNoichuyenden);
			this.panel2.Controls.Add(this.cmdGetBV);
			this.panel2.Controls.Add(this.cboDoituongKCB);
			this.panel2.Controls.Add(this.panel1);
			this.panel2.Controls.Add(this.vbLine2);
			this.panel2.Controls.Add(this.vbLine1);
			this.panel2.Controls.Add(this.label14);
			this.panel2.Controls.Add(this.txtSolankham);
			this.panel2.Controls.Add(this.lblDoituongKCB);
			this.panel2.Controls.Add(this.txtMaLankham);
			this.panel2.Controls.Add(this.txtMaBN);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.chkChuyenVien);
			this.panel2.Controls.Add(this.label1);
			this.panel2.Controls.Add(this.dtCreateDate);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Controls.Add(this.dtpInputDate);
			this.panel2.Controls.Add(this.ucBHYT1);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1008, 691);
			this.panel2.TabIndex = 600;
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage3);
			this.tabControl1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tabControl1.Location = new global::System.Drawing.Point(2, 258);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new global::System.Drawing.Size(1003, 427);
			this.tabControl1.TabIndex = 604;
			this.tabControl1.TabStop = false;
			this.tabPage1.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage1.Controls.Add(this.txtGhiChu);
			this.tabPage1.Controls.Add(this.cmdLaysoBANoitru);
			this.tabPage1.Controls.Add(this.txtBedCode);
			this.tabPage1.Controls.Add(this.txtRoom_code);
			this.tabPage1.Controls.Add(this.uiGroupBox1);
			this.tabPage1.Controls.Add(this.cboGia);
			this.tabPage1.Controls.Add(this.txtGia);
			this.tabPage1.Controls.Add(this.label23);
			this.tabPage1.Controls.Add(this.label29);
			this.tabPage1.Controls.Add(this.label30);
			this.tabPage1.Controls.Add(this.txtPhut);
			this.tabPage1.Controls.Add(this.label27);
			this.tabPage1.Controls.Add(this.txtGio);
			this.tabPage1.Controls.Add(this.label28);
			this.tabPage1.Controls.Add(this.dtNgayChuyen);
			this.tabPage1.Controls.Add(this.txtKhoanoitru);
			this.tabPage1.Controls.Add(this.label4);
			this.tabPage1.Controls.Add(this.label5);
			this.tabPage1.Controls.Add(this.label19);
			this.tabPage1.Controls.Add(this.label26);
			this.tabPage1.Controls.Add(this.txtSoBenhAn);
			this.tabPage1.Controls.Add(this.vbLine3);
			this.tabPage1.Controls.Add(this.txtSoDT);
			this.tabPage1.Controls.Add(this.chkLaysokham);
			this.tabPage1.Controls.Add(this.txtSoKcb);
			this.tabPage1.Controls.Add(this.cmdThemmoiDiachinh);
			this.tabPage1.Controls.Add(this.txtXaphuong);
			this.tabPage1.Controls.Add(this.label16);
			this.tabPage1.Controls.Add(this.txtQuanhuyen);
			this.tabPage1.Controls.Add(this.label15);
			this.tabPage1.Controls.Add(this.txtTinhTp);
			this.tabPage1.Controls.Add(this.chkTpQH);
			this.tabPage1.Controls.Add(this.lblHoten);
			this.tabPage1.Controls.Add(this.label12);
			this.tabPage1.Controls.Add(this.txtTrieuChungBD);
			this.tabPage1.Controls.Add(this.label17);
			this.tabPage1.Controls.Add(this.txtCMT);
			this.tabPage1.Controls.Add(this.txtDantoc);
			this.tabPage1.Controls.Add(this.lblDiachiBN);
			this.tabPage1.Controls.Add(this.txtNgheNghiep);
			this.tabPage1.Controls.Add(this.cboPatientSex);
			this.tabPage1.Controls.Add(this.txtTEN_BN);
			this.tabPage1.Controls.Add(this.label11);
			this.tabPage1.Controls.Add(this.label8);
			this.tabPage1.Controls.Add(this.txtTuoi);
			this.tabPage1.Controls.Add(this.label6);
			this.tabPage1.Controls.Add(this.label9);
			this.tabPage1.Controls.Add(this.lblNgheNghiep);
			this.tabPage1.Controls.Add(this.label46);
			this.tabPage1.Controls.Add(this.txtDiachi);
			this.tabPage1.Controls.Add(this.dtpBOD);
			this.tabPage1.Controls.Add(this.txtNamSinh);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(995, 399);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Thông tin hành chính của bệnh nhân(F1)";
			this.txtGhiChu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtGhiChu.Location = new global::System.Drawing.Point(590, 183);
			this.txtGhiChu.Name = "txtGhiChu";
			this.txtGhiChu.Size = new global::System.Drawing.Size(386, 21);
			this.txtGhiChu.TabIndex = 28;
			this.txtBedCode._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBedCode._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBedCode._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBedCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtBedCode.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBedCode.AutoCompleteList");
			this.txtBedCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBedCode.CaseSensitive = false;
			this.txtBedCode.CompareNoID = true;
			this.txtBedCode.DefaultCode = "-1";
			this.txtBedCode.DefaultID = "-1";
			this.txtBedCode.Drug_ID = null;
			this.txtBedCode.ExtraWidth = 0;
			this.txtBedCode.FillValueAfterSelect = false;
			this.txtBedCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBedCode.Location = new global::System.Drawing.Point(590, 207);
			this.txtBedCode.MaxHeight = 289;
			this.txtBedCode.MinTypedCharacters = 2;
			this.txtBedCode.MyCode = "-1";
			this.txtBedCode.MyID = "-1";
			this.txtBedCode.MyText = "";
			this.txtBedCode.Name = "txtBedCode";
			this.txtBedCode.RaiseEvent = true;
			this.txtBedCode.RaiseEventEnter = true;
			this.txtBedCode.RaiseEventEnterWhenEmpty = true;
			this.txtBedCode.SelectedIndex = -1;
			this.txtBedCode.Size = new global::System.Drawing.Size(386, 21);
			this.txtBedCode.splitChar = '@';
			this.txtBedCode.splitCharIDAndCode = '#';
			this.txtBedCode.TabIndex = 29;
			this.txtBedCode.TakeCode = false;
			this.txtBedCode.txtMyCode = null;
			this.txtBedCode.txtMyCode_Edit = null;
			this.txtBedCode.txtMyID = null;
			this.txtBedCode.txtMyID_Edit = null;
			this.txtBedCode.txtMyName = null;
			this.txtBedCode.txtMyName_Edit = null;
			this.txtBedCode.txtNext = null;
			this.txtRoom_code._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtRoom_code._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtRoom_code._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtRoom_code.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtRoom_code.AutoCompleteList");
			this.txtRoom_code.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtRoom_code.CaseSensitive = false;
			this.txtRoom_code.CompareNoID = true;
			this.txtRoom_code.DefaultCode = "-1";
			this.txtRoom_code.DefaultID = "-1";
			this.txtRoom_code.Drug_ID = null;
			this.txtRoom_code.ExtraWidth = 0;
			this.txtRoom_code.FillValueAfterSelect = false;
			this.txtRoom_code.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtRoom_code.Location = new global::System.Drawing.Point(107, 207);
			this.txtRoom_code.MaxHeight = 289;
			this.txtRoom_code.MinTypedCharacters = 2;
			this.txtRoom_code.MyCode = "-1";
			this.txtRoom_code.MyID = "-1";
			this.txtRoom_code.MyText = "";
			this.txtRoom_code.Name = "txtRoom_code";
			this.txtRoom_code.RaiseEvent = true;
			this.txtRoom_code.RaiseEventEnter = true;
			this.txtRoom_code.RaiseEventEnterWhenEmpty = true;
			this.txtRoom_code.SelectedIndex = -1;
			this.txtRoom_code.Size = new global::System.Drawing.Size(350, 21);
			this.txtRoom_code.splitChar = '@';
			this.txtRoom_code.splitCharIDAndCode = '#';
			this.txtRoom_code.TabIndex = 28;
			this.txtRoom_code.TakeCode = false;
			this.txtRoom_code.txtMyCode = null;
			this.txtRoom_code.txtMyCode_Edit = null;
			this.txtRoom_code.txtMyID = null;
			this.txtRoom_code.txtMyID_Edit = null;
			this.txtRoom_code.txtMyName = null;
			this.txtRoom_code.txtMyName_Edit = null;
			this.txtRoom_code.txtNext = null;
			this.uiGroupBox1.Controls.Add(this.grdGiuong);
			this.uiGroupBox1.Controls.Add(this.grdBuong);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(3, 255);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(989, 141);
			this.uiGroupBox1.TabIndex = 644;
			this.grdGiuong.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdGiuong.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdGiuong.AutomaticSort = false;
			this.grdGiuong.ColumnAutoResize = true;
			this.grdGiuong.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdGiuong_DesignTimeLayout.LayoutString");
			this.grdGiuong.DesignTimeLayout = gridEXLayout;
			this.grdGiuong.DynamicFiltering = true;
			this.grdGiuong.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdGiuong.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdGiuong.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdGiuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdGiuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdGiuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdGiuong.GroupByBoxVisible = false;
			this.grdGiuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdGiuong.Location = new global::System.Drawing.Point(581, 11);
			this.grdGiuong.Name = "grdGiuong";
			this.grdGiuong.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdGiuong.Size = new global::System.Drawing.Size(399, 124);
			this.grdGiuong.TabIndex = 30;
			this.grdGiuong.TabStop = false;
			this.grdGiuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdBuong.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdBuong.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.grdBuong.AutomaticSort = false;
			this.grdBuong.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdBuong_DesignTimeLayout.LayoutString");
			this.grdBuong.DesignTimeLayout = gridEXLayout2;
			this.grdBuong.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdBuong.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdBuong.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdBuong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdBuong.GroupByBoxVisible = false;
			this.grdBuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdBuong.Location = new global::System.Drawing.Point(3, 11);
			this.grdBuong.Name = "grdBuong";
			this.grdBuong.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdBuong.Size = new global::System.Drawing.Size(572, 124);
			this.grdBuong.TabIndex = 29;
			this.grdBuong.TabStop = false;
			this.grdBuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboGia.AllowDrop = true;
			this.cboGia.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout3.LayoutString = componentResourceManager.GetString("cboGia_DesignTimeLayout.LayoutString");
			this.cboGia.DesignTimeLayout = gridEXLayout3;
			this.cboGia.DisplayMember = "_name";
			this.cboGia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboGia.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.cboGia.Location = new global::System.Drawing.Point(194, 232);
			this.cboGia.Name = "cboGia";
			this.cboGia.SelectedIndex = -1;
			this.cboGia.SelectedItem = null;
			this.cboGia.Size = new global::System.Drawing.Size(782, 21);
			this.cboGia.TabIndex = 31;
			this.cboGia.TabStop = false;
			this.cboGia.Text = "CHỌN GIÁ BUỒNG GIƯỜNG";
			this.cboGia.ValueMember = "ID";
			this.cboGia.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtGia._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtGia._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGia._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtGia.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtGia.AutoCompleteList");
			this.txtGia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGia.CaseSensitive = false;
			this.txtGia.CompareNoID = true;
			this.txtGia.DefaultCode = "-1";
			this.txtGia.DefaultID = "-1";
			this.txtGia.Drug_ID = null;
			this.txtGia.ExtraWidth = 0;
			this.txtGia.FillValueAfterSelect = false;
			this.txtGia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGia.Location = new global::System.Drawing.Point(107, 232);
			this.txtGia.MaxHeight = 289;
			this.txtGia.MinTypedCharacters = 2;
			this.txtGia.MyCode = "-1";
			this.txtGia.MyID = "-1";
			this.txtGia.MyText = "";
			this.txtGia.Name = "txtGia";
			this.txtGia.RaiseEvent = true;
			this.txtGia.RaiseEventEnter = false;
			this.txtGia.RaiseEventEnterWhenEmpty = false;
			this.txtGia.SelectedIndex = -1;
			this.txtGia.Size = new global::System.Drawing.Size(81, 21);
			this.txtGia.splitChar = '@';
			this.txtGia.splitCharIDAndCode = '#';
			this.txtGia.TabIndex = 30;
			this.txtGia.TakeCode = true;
			this.txtGia.txtMyCode = null;
			this.txtGia.txtMyCode_Edit = null;
			this.txtGia.txtMyID = null;
			this.txtGia.txtMyID_Edit = null;
			this.txtGia.txtMyName = null;
			this.txtGia.txtMyName_Edit = null;
			this.txtGia.txtNext = null;
			this.label23.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label23.ForeColor = global::System.Drawing.Color.Black;
			this.label23.Location = new global::System.Drawing.Point(1, 232);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(100, 20);
			this.label23.TabIndex = 643;
			this.label23.Text = "Chọn giá:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label29.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.Location = new global::System.Drawing.Point(490, 209);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(98, 15);
			this.label29.TabIndex = 642;
			this.label29.Text = "Chọn giường";
			this.label29.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.Location = new global::System.Drawing.Point(1, 205);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(100, 20);
			this.label30.TabIndex = 641;
			this.label30.Text = "Chọn buồng";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhut.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtPhut.Location = new global::System.Drawing.Point(413, 158);
			this.txtPhut.MaxLength = 2;
			this.txtPhut.Name = "txtPhut";
			this.txtPhut.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtPhut.Size = new global::System.Drawing.Size(43, 21);
			this.txtPhut.TabIndex = 25;
			this.txtPhut.Text = "0";
			this.txtPhut.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox = this.txtPhut;
			int[] bits = new int[4];
			numericEditBox.Value = new decimal(bits);
			this.label27.AutoSize = true;
			this.label27.ForeColor = global::System.Drawing.Color.Red;
			this.label27.Location = new global::System.Drawing.Point(381, 162);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(32, 15);
			this.label27.TabIndex = 640;
			this.label27.Text = "Phút";
			this.txtGio.FormatMask = global::Janus.Windows.GridEX.NumericEditFormatMask.General;
			this.txtGio.Location = new global::System.Drawing.Point(329, 158);
			this.txtGio.MaxLength = 2;
			this.txtGio.Name = "txtGio";
			this.txtGio.NullBehavior = global::Janus.Windows.GridEX.NumericEditNullBehavior.AllowNull;
			this.txtGio.Size = new global::System.Drawing.Size(46, 21);
			this.txtGio.TabIndex = 24;
			this.txtGio.Text = "0";
			this.txtGio.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			global::Janus.Windows.GridEX.EditControls.NumericEditBox numericEditBox2 = this.txtGio;
			bits = new int[4];
			numericEditBox2.Value = new decimal(bits);
			this.label28.AutoSize = true;
			this.label28.ForeColor = global::System.Drawing.Color.Red;
			this.label28.Location = new global::System.Drawing.Point(302, 161);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(27, 15);
			this.label28.TabIndex = 639;
			this.label28.Text = "Giờ";
			this.dtNgayChuyen.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtNgayChuyen.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayChuyen.DropDownCalendar.Name = "";
			this.dtNgayChuyen.Location = new global::System.Drawing.Point(107, 158);
			this.dtNgayChuyen.Name = "dtNgayChuyen";
			this.dtNgayChuyen.ShowUpDown = true;
			this.dtNgayChuyen.Size = new global::System.Drawing.Size(185, 21);
			this.dtNgayChuyen.TabIndex = 23;
			this.dtNgayChuyen.Value = new global::System.DateTime(2014, 3, 7, 0, 0, 0, 0);
			this.txtKhoanoitru._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhoanoitru._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoanoitru.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoanoitru.AutoCompleteList");
			this.txtKhoanoitru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoanoitru.CaseSensitive = false;
			this.txtKhoanoitru.CompareNoID = true;
			this.txtKhoanoitru.DefaultCode = "-1";
			this.txtKhoanoitru.DefaultID = "-1";
			this.txtKhoanoitru.Drug_ID = null;
			this.txtKhoanoitru.ExtraWidth = 0;
			this.txtKhoanoitru.FillValueAfterSelect = false;
			this.txtKhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(107, 183);
			this.txtKhoanoitru.MaxHeight = 289;
			this.txtKhoanoitru.MinTypedCharacters = 2;
			this.txtKhoanoitru.MyCode = "-1";
			this.txtKhoanoitru.MyID = "-1";
			this.txtKhoanoitru.MyText = "";
			this.txtKhoanoitru.Name = "txtKhoanoitru";
			this.txtKhoanoitru.RaiseEvent = true;
			this.txtKhoanoitru.RaiseEventEnter = true;
			this.txtKhoanoitru.RaiseEventEnterWhenEmpty = true;
			this.txtKhoanoitru.SelectedIndex = -1;
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(350, 21);
			this.txtKhoanoitru.splitChar = '@';
			this.txtKhoanoitru.splitCharIDAndCode = '#';
			this.txtKhoanoitru.TabIndex = 27;
			this.txtKhoanoitru.TakeCode = false;
			this.txtKhoanoitru.txtMyCode = null;
			this.txtKhoanoitru.txtMyCode_Edit = null;
			this.txtKhoanoitru.txtMyID = null;
			this.txtKhoanoitru.txtMyID_Edit = null;
			this.txtKhoanoitru.txtMyName = null;
			this.txtKhoanoitru.txtMyName_Edit = null;
			this.txtKhoanoitru.txtNext = null;
			this.label4.Location = new global::System.Drawing.Point(490, 188);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(98, 15);
			this.label4.TabIndex = 636;
			this.label4.Text = "Ghi chú thêm";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(490, 162);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(98, 13);
			this.label5.TabIndex = 635;
			this.label5.Text = "Số bệnh án";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label19.ForeColor = global::System.Drawing.Color.Red;
			this.label19.Location = new global::System.Drawing.Point(1, 159);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(100, 20);
			this.label19.TabIndex = 634;
			this.label19.Text = "Ngày nhập viện";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label26.ForeColor = global::System.Drawing.Color.Red;
			this.label26.Location = new global::System.Drawing.Point(1, 187);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(100, 15);
			this.label26.TabIndex = 631;
			this.label26.Text = "Khoa nội trú";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoBenhAn.Location = new global::System.Drawing.Point(590, 158);
			this.txtSoBenhAn.Name = "txtSoBenhAn";
			this.txtSoBenhAn.Size = new global::System.Drawing.Size(138, 21);
			this.txtSoBenhAn.TabIndex = 26;
			this.txtSoBenhAn.TabStop = false;
			this.vbLine3._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine3.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Location = new global::System.Drawing.Point(4, 135);
			this.vbLine3.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new global::System.Drawing.Size(996, 22);
			this.vbLine3.TabIndex = 630;
			this.vbLine3.TabStop = false;
			this.vbLine3.YourText = "Thông tin nhập viện nội trú";
			this.txtSoDT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSoDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoDT.Location = new global::System.Drawing.Point(592, 88);
			this.txtSoDT.Name = "txtSoDT";
			this.txtSoDT.Size = new global::System.Drawing.Size(384, 21);
			this.txtSoDT.TabIndex = 22;
			this.chkLaysokham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkLaysokham.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.chkLaysokham.Location = new global::System.Drawing.Point(6, 109);
			this.chkLaysokham.Name = "chkLaysokham";
			this.chkLaysokham.Size = new global::System.Drawing.Size(103, 23);
			this.chkLaysokham.TabIndex = 22;
			this.chkLaysokham.Text = "Lấy sổ khám?";
			this.chkLaysokham.ToolTipText = "Dành cho bệnh nhân cấp cứu";
			this.txtSoKcb._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtSoKcb._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoKcb._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtSoKcb.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtSoKcb.AutoCompleteList");
			this.txtSoKcb.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoKcb.CaseSensitive = false;
			this.txtSoKcb.CompareNoID = true;
			this.txtSoKcb.DefaultCode = "-1";
			this.txtSoKcb.DefaultID = "-1";
			this.txtSoKcb.Drug_ID = null;
			this.txtSoKcb.Enabled = false;
			this.txtSoKcb.ExtraWidth = 0;
			this.txtSoKcb.FillValueAfterSelect = false;
			this.txtSoKcb.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoKcb.LOAI_DANHMUC = "SO_KCB";
			this.txtSoKcb.Location = new global::System.Drawing.Point(111, 111);
			this.txtSoKcb.MaxHeight = -1;
			this.txtSoKcb.MinTypedCharacters = 2;
			this.txtSoKcb.MyCode = "-1";
			this.txtSoKcb.MyID = "-1";
			this.txtSoKcb.Name = "txtSoKcb";
			this.txtSoKcb.RaiseEvent = false;
			this.txtSoKcb.RaiseEventEnter = false;
			this.txtSoKcb.RaiseEventEnterWhenEmpty = false;
			this.txtSoKcb.SelectedIndex = -1;
			this.txtSoKcb.Size = new global::System.Drawing.Size(348, 21);
			this.txtSoKcb.splitChar = '@';
			this.txtSoKcb.splitCharIDAndCode = '#';
			this.txtSoKcb.TabIndex = 22;
			this.txtSoKcb.TakeCode = false;
			this.txtSoKcb.txtMyCode = null;
			this.txtSoKcb.txtMyCode_Edit = null;
			this.txtSoKcb.txtMyID = null;
			this.txtSoKcb.txtMyID_Edit = null;
			this.txtSoKcb.txtMyName = null;
			this.txtSoKcb.txtMyName_Edit = null;
			this.txtSoKcb.txtNext = null;
			this.txtXaphuong._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtXaphuong._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtXaphuong._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtXaphuong.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtXaphuong.AutoCompleteList");
			this.txtXaphuong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtXaphuong.CaseSensitive = false;
			this.txtXaphuong.CompareNoID = true;
			this.txtXaphuong.DefaultCode = "-1";
			this.txtXaphuong.DefaultID = "-1";
			this.txtXaphuong.Drug_ID = null;
			this.txtXaphuong.ExtraWidth = 200;
			this.txtXaphuong.FillValueAfterSelect = false;
			this.txtXaphuong.Location = new global::System.Drawing.Point(870, 110);
			this.txtXaphuong.MaxHeight = 289;
			this.txtXaphuong.MinTypedCharacters = 2;
			this.txtXaphuong.MyCode = "-1";
			this.txtXaphuong.MyID = "-1";
			this.txtXaphuong.MyText = "";
			this.txtXaphuong.Name = "txtXaphuong";
			this.txtXaphuong.RaiseEvent = true;
			this.txtXaphuong.RaiseEventEnter = false;
			this.txtXaphuong.RaiseEventEnterWhenEmpty = false;
			this.txtXaphuong.SelectedIndex = -1;
			this.txtXaphuong.Size = new global::System.Drawing.Size(18, 21);
			this.txtXaphuong.splitChar = '@';
			this.txtXaphuong.splitCharIDAndCode = '#';
			this.txtXaphuong.TabIndex = 609;
			this.txtXaphuong.TabStop = false;
			this.txtXaphuong.TakeCode = false;
			this.txtXaphuong.txtMyCode = null;
			this.txtXaphuong.txtMyCode_Edit = null;
			this.txtXaphuong.txtMyID = null;
			this.txtXaphuong.txtMyID_Edit = null;
			this.txtXaphuong.txtMyName = null;
			this.txtXaphuong.txtMyName_Edit = null;
			this.txtXaphuong.txtNext = null;
			this.txtXaphuong.Visible = false;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label16.Location = new global::System.Drawing.Point(762, 111);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(96, 21);
			this.label16.TabIndex = 608;
			this.label16.Text = "Xã/phường:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Visible = false;
			this.txtQuanhuyen._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtQuanhuyen._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtQuanhuyen._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtQuanhuyen.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtQuanhuyen.AutoCompleteList");
			this.txtQuanhuyen.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtQuanhuyen.CaseSensitive = false;
			this.txtQuanhuyen.CompareNoID = true;
			this.txtQuanhuyen.DefaultCode = "-1";
			this.txtQuanhuyen.DefaultID = "-1";
			this.txtQuanhuyen.Drug_ID = null;
			this.txtQuanhuyen.ExtraWidth = 200;
			this.txtQuanhuyen.FillValueAfterSelect = false;
			this.txtQuanhuyen.Location = new global::System.Drawing.Point(742, 110);
			this.txtQuanhuyen.MaxHeight = 289;
			this.txtQuanhuyen.MinTypedCharacters = 2;
			this.txtQuanhuyen.MyCode = "-1";
			this.txtQuanhuyen.MyID = "-1";
			this.txtQuanhuyen.MyText = "";
			this.txtQuanhuyen.Name = "txtQuanhuyen";
			this.txtQuanhuyen.RaiseEvent = true;
			this.txtQuanhuyen.RaiseEventEnter = false;
			this.txtQuanhuyen.RaiseEventEnterWhenEmpty = false;
			this.txtQuanhuyen.SelectedIndex = -1;
			this.txtQuanhuyen.Size = new global::System.Drawing.Size(14, 21);
			this.txtQuanhuyen.splitChar = '@';
			this.txtQuanhuyen.splitCharIDAndCode = '#';
			this.txtQuanhuyen.TabIndex = 607;
			this.txtQuanhuyen.TabStop = false;
			this.txtQuanhuyen.TakeCode = false;
			this.txtQuanhuyen.txtMyCode = null;
			this.txtQuanhuyen.txtMyCode_Edit = null;
			this.txtQuanhuyen.txtMyID = null;
			this.txtQuanhuyen.txtMyID_Edit = null;
			this.txtQuanhuyen.txtMyName = null;
			this.txtQuanhuyen.txtMyName_Edit = null;
			this.txtQuanhuyen.txtNext = null;
			this.txtQuanhuyen.Visible = false;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label15.Location = new global::System.Drawing.Point(660, 110);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(82, 21);
			this.label15.TabIndex = 606;
			this.label15.Text = "Quận/huyện:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label15.Visible = false;
			this.txtTinhTp._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtTinhTp._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTinhTp._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTinhTp.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTinhTp.AutoCompleteList");
			this.txtTinhTp.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTinhTp.CaseSensitive = false;
			this.txtTinhTp.CompareNoID = true;
			this.txtTinhTp.DefaultCode = "-1";
			this.txtTinhTp.DefaultID = "-1";
			this.txtTinhTp.Drug_ID = null;
			this.txtTinhTp.ExtraWidth = 200;
			this.txtTinhTp.FillValueAfterSelect = false;
			this.txtTinhTp.Location = new global::System.Drawing.Point(636, 111);
			this.txtTinhTp.MaxHeight = 289;
			this.txtTinhTp.MinTypedCharacters = 2;
			this.txtTinhTp.MyCode = "-1";
			this.txtTinhTp.MyID = "-1";
			this.txtTinhTp.MyText = "";
			this.txtTinhTp.Name = "txtTinhTp";
			this.txtTinhTp.RaiseEvent = true;
			this.txtTinhTp.RaiseEventEnter = false;
			this.txtTinhTp.RaiseEventEnterWhenEmpty = false;
			this.txtTinhTp.SelectedIndex = -1;
			this.txtTinhTp.Size = new global::System.Drawing.Size(18, 21);
			this.txtTinhTp.splitChar = '@';
			this.txtTinhTp.splitCharIDAndCode = '#';
			this.txtTinhTp.TabIndex = 605;
			this.txtTinhTp.TabStop = false;
			this.txtTinhTp.TakeCode = false;
			this.txtTinhTp.txtMyCode = null;
			this.txtTinhTp.txtMyCode_Edit = null;
			this.txtTinhTp.txtMyID = null;
			this.txtTinhTp.txtMyID_Edit = null;
			this.txtTinhTp.txtMyName = null;
			this.txtTinhTp.txtMyName_Edit = null;
			this.txtTinhTp.txtNext = null;
			this.txtTinhTp.Visible = false;
			this.chkTpQH.AutoSize = true;
			this.chkTpQH.Location = new global::System.Drawing.Point(551, 112);
			this.chkTpQH.Name = "chkTpQH";
			this.chkTpQH.Size = new global::System.Drawing.Size(67, 19);
			this.chkTpQH.TabIndex = 604;
			this.chkTpQH.Text = "Tỉnh/Tp";
			this.chkTpQH.UseVisualStyleBackColor = true;
			this.chkTpQH.Visible = false;
			this.txtNgheNghiep._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNgheNghiep._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNgheNghiep._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNgheNghiep.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNgheNghiep.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNgheNghiep.AutoCompleteList");
			this.txtNgheNghiep.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNgheNghiep.CaseSensitive = false;
			this.txtNgheNghiep.CompareNoID = true;
			this.txtNgheNghiep.DefaultCode = "-1";
			this.txtNgheNghiep.DefaultID = "-1";
			this.txtNgheNghiep.Drug_ID = null;
			this.txtNgheNghiep.ExtraWidth = 0;
			this.txtNgheNghiep.FillValueAfterSelect = false;
			this.txtNgheNghiep.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNgheNghiep.LOAI_DANHMUC = "NGHE_NGHIEP";
			this.txtNgheNghiep.Location = new global::System.Drawing.Point(592, 37);
			this.txtNgheNghiep.MaxHeight = -1;
			this.txtNgheNghiep.MinTypedCharacters = 2;
			this.txtNgheNghiep.MyCode = "-1";
			this.txtNgheNghiep.MyID = "-1";
			this.txtNgheNghiep.Name = "txtNgheNghiep";
			this.txtNgheNghiep.RaiseEvent = false;
			this.txtNgheNghiep.RaiseEventEnter = false;
			this.txtNgheNghiep.RaiseEventEnterWhenEmpty = false;
			this.txtNgheNghiep.SelectedIndex = -1;
			this.txtNgheNghiep.Size = new global::System.Drawing.Size(384, 21);
			this.txtNgheNghiep.splitChar = '@';
			this.txtNgheNghiep.splitCharIDAndCode = '#';
			this.txtNgheNghiep.TabIndex = 18;
			this.txtNgheNghiep.TakeCode = false;
			this.txtNgheNghiep.txtMyCode = null;
			this.txtNgheNghiep.txtMyCode_Edit = null;
			this.txtNgheNghiep.txtMyID = null;
			this.txtNgheNghiep.txtMyID_Edit = null;
			this.txtNgheNghiep.txtMyName = null;
			this.txtNgheNghiep.txtMyName_Edit = null;
			this.txtNgheNghiep.txtNext = null;
			this.txtDiachi._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDiachi._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDiachi.AutoCompleteList");
			this.txtDiachi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.Drug_ID = null;
			this.txtDiachi.ExtraWidth = 0;
			this.txtDiachi.FillValueAfterSelect = false;
			this.txtDiachi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.Location = new global::System.Drawing.Point(111, 63);
			this.txtDiachi.MaxHeight = 289;
			this.txtDiachi.MinTypedCharacters = 2;
			this.txtDiachi.Name = "txtDiachi";
			this.txtDiachi.RaiseEvent = false;
			this.txtDiachi.SelectedIndex = -1;
			this.txtDiachi.Size = new global::System.Drawing.Size(348, 21);
			this.txtDiachi.splitChar = '\0';
			this.txtDiachi.splitCharIDAndCode = '\0';
			this.txtDiachi.TabIndex = 19;
			this.txtDiachi.txtMyCode = null;
			this.txtDiachi.txtMyCode_Edit = null;
			this.txtDiachi.txtMyID = null;
			this.txtDiachi.txtMyID_Edit = null;
			this.txtDiachi.txtMyName = null;
			this.txtDiachi.txtMyName_Edit = null;
			this.txtDiachi.txtNext = null;
			this.dtpBOD.CustomFormat = "dd/MM/yyyy";
			this.dtpBOD.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpBOD.DropDownCalendar.Name = "";
			this.dtpBOD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpBOD.Location = new global::System.Drawing.Point(592, 10);
			this.dtpBOD.MinDate = new global::System.DateTime(1950, 2, 1, 0, 0, 0, 0);
			this.dtpBOD.Name = "dtpBOD";
			this.dtpBOD.ShowUpDown = true;
			this.dtpBOD.Size = new global::System.Drawing.Size(112, 21);
			this.dtpBOD.TabIndex = 14;
			this.dtpBOD.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpBOD.Visible = false;
			this.tabPage3.BackColor = global::System.Drawing.SystemColors.Control;
			this.tabPage3.Controls.Add(this.ucTamung1);
			this.tabPage3.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new global::System.Drawing.Size(995, 399);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "Tạm ứng(F2)";
			this.txtNoichuyenden._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNoichuyenden._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoichuyenden._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNoichuyenden.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNoichuyenden.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNoichuyenden.AutoCompleteList");
			this.txtNoichuyenden.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoichuyenden.CaseSensitive = false;
			this.txtNoichuyenden.CompareNoID = true;
			this.txtNoichuyenden.DefaultCode = "-1";
			this.txtNoichuyenden.DefaultID = "-1";
			this.txtNoichuyenden.Drug_ID = null;
			this.txtNoichuyenden.Enabled = false;
			this.txtNoichuyenden.ExtraWidth = 0;
			this.txtNoichuyenden.FillValueAfterSelect = false;
			this.txtNoichuyenden.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoichuyenden.Location = new global::System.Drawing.Point(598, 229);
			this.txtNoichuyenden.MaxHeight = 289;
			this.txtNoichuyenden.MinTypedCharacters = 2;
			this.txtNoichuyenden.MyCode = "-1";
			this.txtNoichuyenden.MyID = "-1";
			this.txtNoichuyenden.MyText = "";
			this.txtNoichuyenden.Name = "txtNoichuyenden";
			this.txtNoichuyenden.RaiseEvent = true;
			this.txtNoichuyenden.RaiseEventEnter = true;
			this.txtNoichuyenden.RaiseEventEnterWhenEmpty = true;
			this.txtNoichuyenden.SelectedIndex = -1;
			this.txtNoichuyenden.Size = new global::System.Drawing.Size(357, 21);
			this.txtNoichuyenden.splitChar = '@';
			this.txtNoichuyenden.splitCharIDAndCode = '#';
			this.txtNoichuyenden.TabIndex = 12;
			this.txtNoichuyenden.TakeCode = false;
			this.txtNoichuyenden.txtMyCode = null;
			this.txtNoichuyenden.txtMyCode_Edit = null;
			this.txtNoichuyenden.txtMyID = null;
			this.txtNoichuyenden.txtMyID_Edit = null;
			this.txtNoichuyenden.txtMyName = null;
			this.txtNoichuyenden.txtMyName_Edit = null;
			this.txtNoichuyenden.txtNext = null;
			this.cboDoituongKCB.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Nữ";
			uicomboBoxItem4.Value = 1;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Nam";
			uicomboBoxItem5.Value = 0;
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Khác";
			uicomboBoxItem6.Value = 2;
			this.cboDoituongKCB.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6
			});
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(792, 68);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(200, 21);
			this.cboDoituongKCB.TabIndex = 1;
			this.cboDoituongKCB.TabStop = false;
			this.cboDoituongKCB.Text = "Đối tượng KCB";
			this.panel1.Controls.Add(this.pnlTieuDe);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 44);
			this.panel1.TabIndex = 599;
			this.pnlTieuDe.Controls.Add(this.label18);
			this.pnlTieuDe.Controls.Add(this.panel4);
			this.pnlTieuDe.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlTieuDe.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTieuDe.Name = "pnlTieuDe";
			this.pnlTieuDe.Size = new global::System.Drawing.Size(1008, 44);
			this.pnlTieuDe.TabIndex = 600;
			this.label18.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label18.Font = new global::System.Drawing.Font("Arial", 20.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label18.Location = new global::System.Drawing.Point(73, 0);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(935, 44);
			this.label18.TabIndex = 386;
			this.label18.Text = "ĐĂNG KÝ BỆNH NHÂN CẤP CỨU";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel4.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel4.BackgroundImage");
			this.panel4.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(73, 44);
			this.panel4.TabIndex = 0;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(3, 97);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(1011, 22);
			this.vbLine2.TabIndex = 597;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Thông tin dành cho đối tượng khám BHYT";
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(7, 44);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(1006, 22);
			this.vbLine1.TabIndex = 596;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Thông tin đăng ký KCB";
			this.lblDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDoituongKCB.ForeColor = global::System.Drawing.Color.Red;
			this.lblDoituongKCB.Location = new global::System.Drawing.Point(718, 68);
			this.lblDoituongKCB.Name = "lblDoituongKCB";
			this.lblDoituongKCB.Size = new global::System.Drawing.Size(72, 21);
			this.lblDoituongKCB.TabIndex = 402;
			this.lblDoituongKCB.Text = "Đối tượng:";
			this.lblDoituongKCB.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpInputDate.CustomFormat = "dd/MM/yyyy";
			this.dtpInputDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpInputDate.DropDownCalendar.Name = "";
			this.dtpInputDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpInputDate.Location = new global::System.Drawing.Point(600, 68);
			this.dtpInputDate.Name = "dtpInputDate";
			this.dtpInputDate.ShowUpDown = true;
			this.dtpInputDate.Size = new global::System.Drawing.Size(112, 21);
			this.dtpInputDate.TabIndex = 1;
			this.dtpInputDate.TabStop = false;
			this.dtpInputDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpInputDate.Visible = false;
			this.pnlBottom.Controls.Add(this.lblMsg);
			this.pnlBottom.Controls.Add(this.chkTudongthemmoi);
			this.pnlBottom.Controls.Add(this.cmdThemMoiBN);
			this.pnlBottom.Controls.Add(this.cmdSave);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 691);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(1008, 39);
			this.pnlBottom.TabIndex = 596;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(643, 0);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(365, 39);
			this.lblMsg.TabIndex = 639;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdThemMoiBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemMoiBN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemMoiBN.Image");
			this.cmdThemMoiBN.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdThemMoiBN.Location = new global::System.Drawing.Point(349, 3);
			this.cmdThemMoiBN.Name = "cmdThemMoiBN";
			this.cmdThemMoiBN.Size = new global::System.Drawing.Size(136, 34);
			this.cmdThemMoiBN.TabIndex = 32;
			this.cmdThemMoiBN.Text = "&Thêm mới";
			this.cmdThemMoiBN.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(488, 3);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(145, 34);
			this.cmdSave.TabIndex = 31;
			this.cmdSave.Text = "Ghi (Ctrl+S)";
			this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
			this.errorProvider1.ContainerControl = this;
			this.ucTamung1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.ucTamung1.Location = new global::System.Drawing.Point(3, 3);
			this.ucTamung1.Name = "ucTamung1";
			this.ucTamung1.Size = new global::System.Drawing.Size(989, 393);
			this.ucTamung1.TabIndex = 0;
			this.ucBHYT1.GetSoBHYT = "";
			this.ucBHYT1.IsBHYT = true;
			this.ucBHYT1.Location = new global::System.Drawing.Point(3, 122);
			this.ucBHYT1.Name = "ucBHYT1";
			this.ucBHYT1.Size = new global::System.Drawing.Size(1002, 161);
			this.ucBHYT1.TabIndex = 605;
			this.ucBHYT1.TabStop = false;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.pnlMain);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Taobenhnhancapcuu";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đăng ký Bệnh nhân cấp cứu";
			this.pnlMain.ResumeLayout(false);
			this.pnlRight.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdGiuong).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdBuong).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.cboGia).EndInit();
			this.tabPage3.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.pnlTieuDe.ResumeLayout(false);
			this.pnlBottom.ResumeLayout(false);
			this.pnlBottom.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002161 RID: 8545
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002162 RID: 8546
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002163 RID: 8547
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002164 RID: 8548
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002165 RID: 8549
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtCreateDate;

		// Token: 0x04002166 RID: 8550
		private global::System.Windows.Forms.Label lblHoten;

		// Token: 0x04002167 RID: 8551
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTuoi;

		// Token: 0x04002168 RID: 8552
		private global::System.Windows.Forms.Label label46;

		// Token: 0x04002169 RID: 8553
		private global::System.Windows.Forms.Label label9;

		// Token: 0x0400216A RID: 8554
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400216B RID: 8555
		private global::Janus.Windows.EditControls.UIComboBox cboPatientSex;

		// Token: 0x0400216C RID: 8556
		private global::System.Windows.Forms.Label label12;

		// Token: 0x0400216D RID: 8557
		private global::System.Windows.Forms.Label label14;

		// Token: 0x0400216E RID: 8558
		private global::System.Windows.Forms.Label label17;

		// Token: 0x0400216F RID: 8559
		private global::Janus.Windows.EditControls.UICheckBox chkChuyenVien;

		// Token: 0x04002170 RID: 8560
		private global::System.Windows.Forms.Label lblNgheNghiep;

		// Token: 0x04002171 RID: 8561
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002172 RID: 8562
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002173 RID: 8563
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Diachi txtDiachi;

		// Token: 0x04002174 RID: 8564
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002175 RID: 8565
		private global::System.Windows.Forms.Label lblDiachiBN;

		// Token: 0x04002176 RID: 8566
		private global::System.Windows.Forms.TextBox txtSolankham;

		// Token: 0x04002177 RID: 8567
		private global::System.Windows.Forms.TextBox txtTEN_BN;

		// Token: 0x04002178 RID: 8568
		private global::System.Windows.Forms.TextBox txtCMT;

		// Token: 0x04002179 RID: 8569
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNamSinh;

		// Token: 0x0400217A RID: 8570
		private global::System.Windows.Forms.Panel pnlMain;

		// Token: 0x0400217B RID: 8571
		private global::System.Windows.Forms.Panel pnlRight;

		// Token: 0x0400217C RID: 8572
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x0400217D RID: 8573
		public global::System.Windows.Forms.TextBox txtMaLankham;

		// Token: 0x0400217E RID: 8574
		public global::System.Windows.Forms.TextBox txtMaBN;

		// Token: 0x0400217F RID: 8575
		private global::System.Windows.Forms.Label lblDoituongKCB;

		// Token: 0x04002180 RID: 8576
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04002181 RID: 8577
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04002182 RID: 8578
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002183 RID: 8579
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002184 RID: 8580
		private global::System.Windows.Forms.Panel pnlTieuDe;

		// Token: 0x04002185 RID: 8581
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04002186 RID: 8582
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x04002187 RID: 8583
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpInputDate;

		// Token: 0x04002188 RID: 8584
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x04002189 RID: 8585
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtTrieuChungBD;

		// Token: 0x0400218A RID: 8586
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDantoc;

		// Token: 0x0400218B RID: 8587
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNgheNghiep;

		// Token: 0x0400218C RID: 8588
		private global::Janus.Windows.EditControls.UIButton cmdGetBV;

		// Token: 0x0400218D RID: 8589
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNoichuyenden;

		// Token: 0x0400218E RID: 8590
		private global::System.Windows.Forms.TabControl tabControl1;

		// Token: 0x0400218F RID: 8591
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x04002190 RID: 8592
		private global::System.Windows.Forms.CheckBox chkTpQH;

		// Token: 0x04002191 RID: 8593
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtXaphuong;

		// Token: 0x04002192 RID: 8594
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04002193 RID: 8595
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtQuanhuyen;

		// Token: 0x04002194 RID: 8596
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04002195 RID: 8597
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtTinhTp;

		// Token: 0x04002196 RID: 8598
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBOD;

		// Token: 0x04002197 RID: 8599
		private global::Janus.Windows.EditControls.UIButton cmdThemmoiDiachinh;

		// Token: 0x04002198 RID: 8600
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002199 RID: 8601
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtSoKcb;

		// Token: 0x0400219A RID: 8602
		private global::Janus.Windows.EditControls.UICheckBox chkLaysokham;

		// Token: 0x0400219B RID: 8603
		private global::System.Windows.Forms.TextBox txtSoDT;

		// Token: 0x0400219C RID: 8604
		private global::Janus.Windows.GridEX.EditControls.MultiColumnCombo cboGia;

		// Token: 0x0400219D RID: 8605
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtGia;

		// Token: 0x0400219E RID: 8606
		private global::System.Windows.Forms.Label label23;

		// Token: 0x0400219F RID: 8607
		private global::System.Windows.Forms.Label label29;

		// Token: 0x040021A0 RID: 8608
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtPhut;

		// Token: 0x040021A1 RID: 8609
		private global::System.Windows.Forms.Label label27;

		// Token: 0x040021A2 RID: 8610
		private global::Janus.Windows.GridEX.EditControls.NumericEditBox txtGio;

		// Token: 0x040021A3 RID: 8611
		private global::System.Windows.Forms.Label label28;

		// Token: 0x040021A4 RID: 8612
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayChuyen;

		// Token: 0x040021A5 RID: 8613
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoanoitru;

		// Token: 0x040021A6 RID: 8614
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040021A7 RID: 8615
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040021A8 RID: 8616
		private global::System.Windows.Forms.Label label19;

		// Token: 0x040021A9 RID: 8617
		private global::System.Windows.Forms.Label label26;

		// Token: 0x040021AA RID: 8618
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtSoBenhAn;

		// Token: 0x040021AB RID: 8619
		private global::VNS.UCs.VBLine vbLine3;

		// Token: 0x040021AC RID: 8620
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040021AD RID: 8621
		private global::Janus.Windows.GridEX.GridEX grdGiuong;

		// Token: 0x040021AE RID: 8622
		private global::Janus.Windows.GridEX.GridEX grdBuong;

		// Token: 0x040021AF RID: 8623
		private global::System.Windows.Forms.TabPage tabPage3;

		// Token: 0x040021B0 RID: 8624
		private global::VNS.HIS.UCs.Noitru.ucTamung ucTamung1;

		// Token: 0x040021B1 RID: 8625
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040021B2 RID: 8626
		private global::System.Windows.Forms.CheckBox chkTudongthemmoi;

		// Token: 0x040021B3 RID: 8627
		private global::Janus.Windows.EditControls.UIButton cmdThemMoiBN;

		// Token: 0x040021B4 RID: 8628
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040021B5 RID: 8629
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBedCode;

		// Token: 0x040021B6 RID: 8630
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtRoom_code;

		// Token: 0x040021B7 RID: 8631
		private global::System.Windows.Forms.Label label30;

		// Token: 0x040021B8 RID: 8632
		private global::Janus.Windows.EditControls.UIButton cmdLaysoBANoitru;

		// Token: 0x040021B9 RID: 8633
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtGhiChu;

		// Token: 0x040021BA RID: 8634
		private global::VNS.HIS.UI.Forms.Dungchung.UCs.ucBHYT ucBHYT1;
	}
}
