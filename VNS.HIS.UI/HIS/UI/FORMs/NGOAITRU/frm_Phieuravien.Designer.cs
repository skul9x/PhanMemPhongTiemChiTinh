namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000D4 RID: 212
	public partial class frm_Phieuravien : global::System.Windows.Forms.Form
	{
		// Token: 0x06001356 RID: 4950 RVA: 0x00266548 File Offset: 0x00264748
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00266580 File Offset: 0x00264780
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_Phieuravien));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.pnlTop = new global::System.Windows.Forms.Panel();
			this.txtMaluotkham = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtidgiuong = new global::System.Windows.Forms.TextBox();
			this.txtidBuong = new global::System.Windows.Forms.TextBox();
			this.txtIdkhoanoitru = new global::System.Windows.Forms.TextBox();
			this.txtIdravien = new global::System.Windows.Forms.TextBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.cmdgetPatient = new global::Janus.Windows.EditControls.UIButton();
			this.txtGiuong = new global::System.Windows.Forms.TextBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtBuong = new global::System.Windows.Forms.TextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtmatheBhyt = new global::System.Windows.Forms.TextBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtgioitinh = new global::System.Windows.Forms.TextBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txttuoi = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtIdBn = new global::System.Windows.Forms.TextBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.lblDiachi = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtKhoanoitru = new global::System.Windows.Forms.TextBox();
			this.txtDiachi = new global::System.Windows.Forms.TextBox();
			this.txtTenBN = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.label20 = new global::System.Windows.Forms.Label();
			this.dtpNgayin = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdHuy = new global::Janus.Windows.EditControls.UIButton();
			this.cmdChuyen = new global::Janus.Windows.EditControls.UIButton();
			this.pnlFill = new global::System.Windows.Forms.Panel();
			this.txtSoRaVien = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.txtLoidanBS = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label31 = new global::System.Windows.Forms.Label();
			this.dtpNgaynhapvien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cboDoctorAssign = new global::System.Windows.Forms.ComboBox();
			this.label30 = new global::System.Windows.Forms.Label();
			this.txtphuongtienvc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtNguoivanchuyen = new global::System.Windows.Forms.TextBox();
			this.label28 = new global::System.Windows.Forms.Label();
			this.label29 = new global::System.Windows.Forms.Label();
			this.chkChuyenvien = new global::Janus.Windows.EditControls.UICheckBox();
			this.label26 = new global::System.Windows.Forms.Label();
			this.label25 = new global::System.Windows.Forms.Label();
			this.txtYkien = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.txtPhuongphapdieutri = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtBenhgiaiphau = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNoichuyenden = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdGetBV = new global::Janus.Windows.EditControls.UIButton();
			this.txtKieuchuyenvien = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtTinhtrangravien = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtKqdieutri = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtBenhnguyennhan = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtBenhbienchung = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label27 = new global::System.Windows.Forms.Label();
			this.chkDaCapGiayRaVien = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtTongSoNgayDtri = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.dtNGAY_CAP_GIAY_RVIEN = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label11 = new global::System.Windows.Forms.Label();
			this.chkPhuHopChanDoanCLS = new global::Janus.Windows.EditControls.UICheckBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.label24 = new global::System.Windows.Forms.Label();
			this.dtpNgayravien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtId = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.grd_ICD = new global::Janus.Windows.GridEX.GridEX();
			this.txtMaBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaBenhphu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdAddMaBenhPhu = new global::Janus.Windows.EditControls.UIButton();
			this.txtTenBenhPhu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTenBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.pnlTop.SuspendLayout();
			this.pnlBottom.SuspendLayout();
			this.pnlFill.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grd_ICD).BeginInit();
			base.SuspendLayout();
			this.pnlTop.Controls.Add(this.txtMaluotkham);
			this.pnlTop.Controls.Add(this.txtidgiuong);
			this.pnlTop.Controls.Add(this.txtidBuong);
			this.pnlTop.Controls.Add(this.txtIdkhoanoitru);
			this.pnlTop.Controls.Add(this.txtIdravien);
			this.pnlTop.Controls.Add(this.baocaO_TIEUDE1);
			this.pnlTop.Controls.Add(this.cmdgetPatient);
			this.pnlTop.Controls.Add(this.txtGiuong);
			this.pnlTop.Controls.Add(this.label9);
			this.pnlTop.Controls.Add(this.txtBuong);
			this.pnlTop.Controls.Add(this.label10);
			this.pnlTop.Controls.Add(this.txtmatheBhyt);
			this.pnlTop.Controls.Add(this.label8);
			this.pnlTop.Controls.Add(this.txtgioitinh);
			this.pnlTop.Controls.Add(this.label7);
			this.pnlTop.Controls.Add(this.txttuoi);
			this.pnlTop.Controls.Add(this.label6);
			this.pnlTop.Controls.Add(this.txtIdBn);
			this.pnlTop.Controls.Add(this.label5);
			this.pnlTop.Controls.Add(this.label4);
			this.pnlTop.Controls.Add(this.lblDiachi);
			this.pnlTop.Controls.Add(this.label2);
			this.pnlTop.Controls.Add(this.txtKhoanoitru);
			this.pnlTop.Controls.Add(this.txtDiachi);
			this.pnlTop.Controls.Add(this.txtTenBN);
			this.pnlTop.Controls.Add(this.label1);
			this.pnlTop.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlTop.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTop.Name = "pnlTop";
			this.pnlTop.Size = new global::System.Drawing.Size(884, 144);
			this.pnlTop.TabIndex = 0;
			this.txtMaluotkham.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtMaluotkham.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaluotkham.Location = new global::System.Drawing.Point(153, 37);
			this.txtMaluotkham.MaxLength = 50;
			this.txtMaluotkham.Name = "txtMaluotkham";
			this.txtMaluotkham.Size = new global::System.Drawing.Size(240, 24);
			this.txtMaluotkham.TabIndex = 633;
			this.txtMaluotkham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaluotkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtidgiuong.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtidgiuong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtidgiuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtidgiuong.Location = new global::System.Drawing.Point(745, 39);
			this.txtidgiuong.Name = "txtidgiuong";
			this.txtidgiuong.ReadOnly = true;
			this.txtidgiuong.Size = new global::System.Drawing.Size(39, 21);
			this.txtidgiuong.TabIndex = 28;
			this.txtidgiuong.TabStop = false;
			this.txtidgiuong.Visible = false;
			this.txtidBuong.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtidBuong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtidBuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtidBuong.Location = new global::System.Drawing.Point(710, 39);
			this.txtidBuong.Name = "txtidBuong";
			this.txtidBuong.ReadOnly = true;
			this.txtidBuong.Size = new global::System.Drawing.Size(39, 21);
			this.txtidBuong.TabIndex = 27;
			this.txtidBuong.TabStop = false;
			this.txtidBuong.Visible = false;
			this.txtIdkhoanoitru.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtIdkhoanoitru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtIdkhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtIdkhoanoitru.Location = new global::System.Drawing.Point(665, 41);
			this.txtIdkhoanoitru.Name = "txtIdkhoanoitru";
			this.txtIdkhoanoitru.ReadOnly = true;
			this.txtIdkhoanoitru.Size = new global::System.Drawing.Size(39, 21);
			this.txtIdkhoanoitru.TabIndex = 26;
			this.txtIdkhoanoitru.TabStop = false;
			this.txtIdkhoanoitru.Visible = false;
			this.txtIdravien.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtIdravien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtIdravien.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtIdravien.Location = new global::System.Drawing.Point(620, 40);
			this.txtIdravien.Name = "txtIdravien";
			this.txtIdravien.ReadOnly = true;
			this.txtIdravien.Size = new global::System.Drawing.Size(39, 21);
			this.txtIdravien.TabIndex = 25;
			this.txtIdravien.TabStop = false;
			this.txtIdravien.Visible = false;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "NOITRU_PHIEURAVIEN";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(884, 30);
			this.baocaO_TIEUDE1.TabIndex = 24;
			this.baocaO_TIEUDE1.TIEUDE = "PHIẾU RA VIỆN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 16f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdgetPatient.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdgetPatient.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdgetPatient.Image");
			this.cmdgetPatient.Location = new global::System.Drawing.Point(395, 37);
			this.cmdgetPatient.Name = "cmdgetPatient";
			this.cmdgetPatient.Size = new global::System.Drawing.Size(28, 24);
			this.cmdgetPatient.TabIndex = 23;
			this.cmdgetPatient.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.txtGiuong.BackColor = global::System.Drawing.Color.White;
			this.txtGiuong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtGiuong.Location = new global::System.Drawing.Point(677, 116);
			this.txtGiuong.Name = "txtGiuong";
			this.txtGiuong.ReadOnly = true;
			this.txtGiuong.Size = new global::System.Drawing.Size(178, 21);
			this.txtGiuong.TabIndex = 9;
			this.txtGiuong.TabStop = false;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(617, 116);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(54, 23);
			this.label9.TabIndex = 21;
			this.label9.Text = "Giường";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBuong.BackColor = global::System.Drawing.Color.White;
			this.txtBuong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtBuong.Location = new global::System.Drawing.Point(519, 116);
			this.txtBuong.Name = "txtBuong";
			this.txtBuong.ReadOnly = true;
			this.txtBuong.Size = new global::System.Drawing.Size(92, 21);
			this.txtBuong.TabIndex = 8;
			this.txtBuong.TabStop = false;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(463, 115);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(54, 23);
			this.label10.TabIndex = 19;
			this.label10.Text = "Buồng";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtmatheBhyt.BackColor = global::System.Drawing.Color.White;
			this.txtmatheBhyt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmatheBhyt.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtmatheBhyt.Location = new global::System.Drawing.Point(519, 91);
			this.txtmatheBhyt.Name = "txtmatheBhyt";
			this.txtmatheBhyt.ReadOnly = true;
			this.txtmatheBhyt.Size = new global::System.Drawing.Size(336, 21);
			this.txtmatheBhyt.TabIndex = 6;
			this.txtmatheBhyt.TabStop = false;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(430, 91);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(87, 23);
			this.label8.TabIndex = 17;
			this.label8.Text = "Mã thẻ BHYT";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtgioitinh.BackColor = global::System.Drawing.Color.White;
			this.txtgioitinh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtgioitinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtgioitinh.Location = new global::System.Drawing.Point(677, 64);
			this.txtgioitinh.Name = "txtgioitinh";
			this.txtgioitinh.ReadOnly = true;
			this.txtgioitinh.Size = new global::System.Drawing.Size(178, 21);
			this.txtgioitinh.TabIndex = 4;
			this.txtgioitinh.TabStop = false;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(617, 64);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(54, 23);
			this.label7.TabIndex = 15;
			this.label7.Text = "Giới tính";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txttuoi.BackColor = global::System.Drawing.Color.White;
			this.txttuoi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txttuoi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txttuoi.Location = new global::System.Drawing.Point(519, 64);
			this.txttuoi.Name = "txttuoi";
			this.txttuoi.ReadOnly = true;
			this.txttuoi.Size = new global::System.Drawing.Size(92, 21);
			this.txttuoi.TabIndex = 3;
			this.txttuoi.TabStop = false;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(463, 64);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(54, 23);
			this.label6.TabIndex = 13;
			this.label6.Text = "Tuổi";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtIdBn.BackColor = global::System.Drawing.Color.White;
			this.txtIdBn.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtIdBn.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtIdBn.Location = new global::System.Drawing.Point(519, 40);
			this.txtIdBn.Name = "txtIdBn";
			this.txtIdBn.ReadOnly = true;
			this.txtIdBn.Size = new global::System.Drawing.Size(92, 21);
			this.txtIdBn.TabIndex = 1;
			this.txtIdBn.TabStop = false;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(433, 40);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(84, 23);
			this.label5.TabIndex = 11;
			this.label5.Text = "Mã BN";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(12, 116);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(135, 23);
			this.label4.TabIndex = 10;
			this.label4.Text = "Khoa nội trú";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblDiachi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiachi.Location = new global::System.Drawing.Point(12, 89);
			this.lblDiachi.Name = "lblDiachi";
			this.lblDiachi.Size = new global::System.Drawing.Size(135, 23);
			this.lblDiachi.TabIndex = 9;
			this.lblDiachi.Text = "Địa chỉ";
			this.lblDiachi.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(12, 65);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(135, 23);
			this.label2.TabIndex = 8;
			this.label2.Text = "Tên bệnh nhân";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKhoanoitru.BackColor = global::System.Drawing.Color.White;
			this.txtKhoanoitru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(153, 118);
			this.txtKhoanoitru.Name = "txtKhoanoitru";
			this.txtKhoanoitru.ReadOnly = true;
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(270, 21);
			this.txtKhoanoitru.TabIndex = 7;
			this.txtKhoanoitru.TabStop = false;
			this.txtDiachi.BackColor = global::System.Drawing.Color.White;
			this.txtDiachi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtDiachi.Location = new global::System.Drawing.Point(153, 91);
			this.txtDiachi.Name = "txtDiachi";
			this.txtDiachi.ReadOnly = true;
			this.txtDiachi.Size = new global::System.Drawing.Size(270, 21);
			this.txtDiachi.TabIndex = 5;
			this.txtDiachi.TabStop = false;
			this.txtTenBN.BackColor = global::System.Drawing.Color.White;
			this.txtTenBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenBN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBN.Location = new global::System.Drawing.Point(153, 64);
			this.txtTenBN.Name = "txtTenBN";
			this.txtTenBN.ReadOnly = true;
			this.txtTenBN.Size = new global::System.Drawing.Size(270, 21);
			this.txtTenBN.TabIndex = 2;
			this.txtTenBN.TabStop = false;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(12, 39);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(135, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã lượt khám";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.pnlBottom.Controls.Add(this.cmdPrint);
			this.pnlBottom.Controls.Add(this.cmdExit);
			this.pnlBottom.Controls.Add(this.label20);
			this.pnlBottom.Controls.Add(this.dtpNgayin);
			this.pnlBottom.Controls.Add(this.cmdHuy);
			this.pnlBottom.Controls.Add(this.cmdChuyen);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 597);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(884, 44);
			this.pnlBottom.TabIndex = 1;
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(281, 6);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(120, 30);
			this.cmdPrint.TabIndex = 22;
			this.cmdPrint.Text = "In phiếu";
			this.cmdPrint.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(653, 6);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(118, 30);
			this.cmdExit.TabIndex = 24;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(12, 11);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(135, 23);
			this.label20.TabIndex = 21;
			this.label20.Text = "Ngày in";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayin.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayin.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayin.DropDownCalendar.Name = "";
			this.dtpNgayin.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayin.Location = new global::System.Drawing.Point(153, 12);
			this.dtpNgayin.Name = "dtpNgayin";
			this.dtpNgayin.ShowUpDown = true;
			this.dtpNgayin.Size = new global::System.Drawing.Size(113, 21);
			this.dtpNgayin.TabIndex = 26;
			this.dtpNgayin.TabStop = false;
			this.dtpNgayin.Value = new global::System.DateTime(2013, 1, 16, 0, 0, 0, 0);
			this.dtpNgayin.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.cmdHuy.Enabled = false;
			this.cmdHuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuy.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuy.Image");
			this.cmdHuy.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdHuy.Location = new global::System.Drawing.Point(405, 6);
			this.cmdHuy.Name = "cmdHuy";
			this.cmdHuy.Size = new global::System.Drawing.Size(120, 30);
			this.cmdHuy.TabIndex = 23;
			this.cmdHuy.Text = "Hủy ra viện";
			this.cmdHuy.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdChuyen.Enabled = false;
			this.cmdChuyen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyen.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyen.Image");
			this.cmdChuyen.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdChuyen.Location = new global::System.Drawing.Point(529, 6);
			this.cmdChuyen.Name = "cmdChuyen";
			this.cmdChuyen.Size = new global::System.Drawing.Size(120, 30);
			this.cmdChuyen.TabIndex = 21;
			this.cmdChuyen.Text = "Ra viện";
			this.cmdChuyen.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.pnlFill.Controls.Add(this.txtTenBenhChinh);
			this.pnlFill.Controls.Add(this.txtTenBenhPhu);
			this.pnlFill.Controls.Add(this.cmdAddMaBenhPhu);
			this.pnlFill.Controls.Add(this.txtMaBenhphu);
			this.pnlFill.Controls.Add(this.txtMaBenhChinh);
			this.pnlFill.Controls.Add(this.grd_ICD);
			this.pnlFill.Controls.Add(this.txtSoRaVien);
			this.pnlFill.Controls.Add(this.txtLoidanBS);
			this.pnlFill.Controls.Add(this.label31);
			this.pnlFill.Controls.Add(this.dtpNgaynhapvien);
			this.pnlFill.Controls.Add(this.cboDoctorAssign);
			this.pnlFill.Controls.Add(this.label30);
			this.pnlFill.Controls.Add(this.txtphuongtienvc);
			this.pnlFill.Controls.Add(this.txtNguoivanchuyen);
			this.pnlFill.Controls.Add(this.label28);
			this.pnlFill.Controls.Add(this.label29);
			this.pnlFill.Controls.Add(this.chkChuyenvien);
			this.pnlFill.Controls.Add(this.label26);
			this.pnlFill.Controls.Add(this.label25);
			this.pnlFill.Controls.Add(this.txtYkien);
			this.pnlFill.Controls.Add(this.label21);
			this.pnlFill.Controls.Add(this.txtPhuongphapdieutri);
			this.pnlFill.Controls.Add(this.txtBenhgiaiphau);
			this.pnlFill.Controls.Add(this.txtNoichuyenden);
			this.pnlFill.Controls.Add(this.cmdGetBV);
			this.pnlFill.Controls.Add(this.txtKieuchuyenvien);
			this.pnlFill.Controls.Add(this.txtTinhtrangravien);
			this.pnlFill.Controls.Add(this.txtKqdieutri);
			this.pnlFill.Controls.Add(this.txtBenhnguyennhan);
			this.pnlFill.Controls.Add(this.txtBenhbienchung);
			this.pnlFill.Controls.Add(this.txtId);
			this.pnlFill.Controls.Add(this.label3);
			this.pnlFill.Controls.Add(this.label27);
			this.pnlFill.Controls.Add(this.chkDaCapGiayRaVien);
			this.pnlFill.Controls.Add(this.txtTongSoNgayDtri);
			this.pnlFill.Controls.Add(this.dtNGAY_CAP_GIAY_RVIEN);
			this.pnlFill.Controls.Add(this.label11);
			this.pnlFill.Controls.Add(this.chkPhuHopChanDoanCLS);
			this.pnlFill.Controls.Add(this.label22);
			this.pnlFill.Controls.Add(this.label12);
			this.pnlFill.Controls.Add(this.label13);
			this.pnlFill.Controls.Add(this.label14);
			this.pnlFill.Controls.Add(this.label15);
			this.pnlFill.Controls.Add(this.label16);
			this.pnlFill.Controls.Add(this.label17);
			this.pnlFill.Controls.Add(this.label18);
			this.pnlFill.Controls.Add(this.label24);
			this.pnlFill.Controls.Add(this.dtpNgayravien);
			this.pnlFill.Controls.Add(this.lblMsg);
			this.pnlFill.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlFill.Location = new global::System.Drawing.Point(0, 144);
			this.pnlFill.Name = "pnlFill";
			this.pnlFill.Size = new global::System.Drawing.Size(884, 453);
			this.pnlFill.TabIndex = 2;
			this.txtSoRaVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoRaVien.Location = new global::System.Drawing.Point(519, 32);
			this.txtSoRaVien.MaxLength = 50;
			this.txtSoRaVien.Name = "txtSoRaVien";
			this.txtSoRaVien.Size = new global::System.Drawing.Size(92, 21);
			this.txtSoRaVien.TabIndex = 632;
			this.txtSoRaVien.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoRaVien.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtLoidanBS._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoidanBS._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoidanBS._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoidanBS.AddValues = true;
			this.txtLoidanBS.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoidanBS.AutoCompleteList");
			this.txtLoidanBS.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoidanBS.CaseSensitive = false;
			this.txtLoidanBS.CompareNoID = true;
			this.txtLoidanBS.DefaultCode = "-1";
			this.txtLoidanBS.DefaultID = "-1";
			this.txtLoidanBS.Drug_ID = null;
			this.txtLoidanBS.ExtraWidth = 0;
			this.txtLoidanBS.FillValueAfterSelect = false;
			this.txtLoidanBS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoidanBS.LOAI_DANHMUC = "LOIDANBACSY";
			this.txtLoidanBS.Location = new global::System.Drawing.Point(153, 333);
			this.txtLoidanBS.MaxHeight = 272;
			this.txtLoidanBS.MinTypedCharacters = 2;
			this.txtLoidanBS.MyCode = "-1";
			this.txtLoidanBS.MyID = "-1";
			this.txtLoidanBS.Name = "txtLoidanBS";
			this.txtLoidanBS.RaiseEvent = false;
			this.txtLoidanBS.RaiseEventEnter = false;
			this.txtLoidanBS.RaiseEventEnterWhenEmpty = false;
			this.txtLoidanBS.SelectedIndex = -1;
			this.txtLoidanBS.Size = new global::System.Drawing.Size(703, 21);
			this.txtLoidanBS.splitChar = '@';
			this.txtLoidanBS.splitCharIDAndCode = '#';
			this.txtLoidanBS.TabIndex = 631;
			this.txtLoidanBS.TakeCode = false;
			this.txtLoidanBS.txtMyCode = null;
			this.txtLoidanBS.txtMyCode_Edit = null;
			this.txtLoidanBS.txtMyID = null;
			this.txtLoidanBS.txtMyID_Edit = null;
			this.txtLoidanBS.txtMyName = null;
			this.txtLoidanBS.txtMyName_Edit = null;
			this.txtLoidanBS.txtNext = null;
			this.label31.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label31.ForeColor = global::System.Drawing.Color.Black;
			this.label31.Location = new global::System.Drawing.Point(45, 7);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(102, 20);
			this.label31.TabIndex = 630;
			this.label31.Text = "Ngày nhập viện";
			this.label31.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaynhapvien.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgaynhapvien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgaynhapvien.DropDownCalendar.Name = "";
			this.dtpNgaynhapvien.DropDownCalendar.Visible = false;
			this.dtpNgaynhapvien.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgaynhapvien.Enabled = false;
			this.dtpNgaynhapvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaynhapvien.IsNullDate = true;
			this.dtpNgaynhapvien.Location = new global::System.Drawing.Point(153, 6);
			this.dtpNgaynhapvien.Name = "dtpNgaynhapvien";
			this.dtpNgaynhapvien.ShowUpDown = true;
			this.dtpNgaynhapvien.Size = new global::System.Drawing.Size(179, 21);
			this.dtpNgaynhapvien.TabIndex = 629;
			this.dtpNgaynhapvien.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.cboDoctorAssign.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboDoctorAssign.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDoctorAssign.Enabled = false;
			this.cboDoctorAssign.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboDoctorAssign.FormattingEnabled = true;
			this.cboDoctorAssign.Location = new global::System.Drawing.Point(576, 280);
			this.cboDoctorAssign.Name = "cboDoctorAssign";
			this.cboDoctorAssign.Size = new global::System.Drawing.Size(280, 23);
			this.cboDoctorAssign.TabIndex = 0;
			this.cboDoctorAssign.TabStop = false;
			this.label30.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label30.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label30.Location = new global::System.Drawing.Point(432, 278);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(135, 23);
			this.label30.TabIndex = 628;
			this.label30.Text = "Bác sĩ chỉ định";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtphuongtienvc._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtphuongtienvc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtphuongtienvc._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtphuongtienvc.AddValues = true;
			this.txtphuongtienvc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtphuongtienvc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtphuongtienvc.AutoCompleteList");
			this.txtphuongtienvc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtphuongtienvc.CaseSensitive = false;
			this.txtphuongtienvc.CompareNoID = true;
			this.txtphuongtienvc.DefaultCode = "-1";
			this.txtphuongtienvc.DefaultID = "-1";
			this.txtphuongtienvc.Drug_ID = null;
			this.txtphuongtienvc.Enabled = false;
			this.txtphuongtienvc.ExtraWidth = 0;
			this.txtphuongtienvc.FillValueAfterSelect = false;
			this.txtphuongtienvc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtphuongtienvc.LOAI_DANHMUC = "PHUONGTIENVANCHUYEN";
			this.txtphuongtienvc.Location = new global::System.Drawing.Point(576, 256);
			this.txtphuongtienvc.MaxHeight = -1;
			this.txtphuongtienvc.MaxLength = 255;
			this.txtphuongtienvc.MinTypedCharacters = 2;
			this.txtphuongtienvc.MyCode = "-1";
			this.txtphuongtienvc.MyID = "-1";
			this.txtphuongtienvc.Name = "txtphuongtienvc";
			this.txtphuongtienvc.RaiseEvent = false;
			this.txtphuongtienvc.RaiseEventEnter = false;
			this.txtphuongtienvc.RaiseEventEnterWhenEmpty = false;
			this.txtphuongtienvc.SelectedIndex = -1;
			this.txtphuongtienvc.Size = new global::System.Drawing.Size(280, 21);
			this.txtphuongtienvc.splitChar = '@';
			this.txtphuongtienvc.splitCharIDAndCode = '#';
			this.txtphuongtienvc.TabIndex = 625;
			this.txtphuongtienvc.TakeCode = false;
			this.txtphuongtienvc.txtMyCode = null;
			this.txtphuongtienvc.txtMyCode_Edit = null;
			this.txtphuongtienvc.txtMyID = null;
			this.txtphuongtienvc.txtMyID_Edit = null;
			this.txtphuongtienvc.txtMyName = null;
			this.txtphuongtienvc.txtMyName_Edit = null;
			this.txtphuongtienvc.txtNext = null;
			this.txtNguoivanchuyen.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoivanchuyen.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoivanchuyen.Enabled = false;
			this.txtNguoivanchuyen.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtNguoivanchuyen.Location = new global::System.Drawing.Point(153, 281);
			this.txtNguoivanchuyen.MaxLength = 255;
			this.txtNguoivanchuyen.Name = "txtNguoivanchuyen";
			this.txtNguoivanchuyen.Size = new global::System.Drawing.Size(270, 21);
			this.txtNguoivanchuyen.TabIndex = 627;
			this.label28.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label28.ForeColor = global::System.Drawing.Color.Black;
			this.label28.Location = new global::System.Drawing.Point(32, 281);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(115, 23);
			this.label28.TabIndex = 626;
			this.label28.Text = "Người chuyển";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label29.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label29.ForeColor = global::System.Drawing.Color.Black;
			this.label29.Location = new global::System.Drawing.Point(432, 255);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(141, 23);
			this.label29.TabIndex = 624;
			this.label29.Text = "Phương tiện vận chuyển";
			this.label29.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkChuyenvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChuyenvien.Location = new global::System.Drawing.Point(57, 256);
			this.chkChuyenvien.Name = "chkChuyenvien";
			this.chkChuyenvien.Size = new global::System.Drawing.Size(90, 23);
			this.chkChuyenvien.TabIndex = 13;
			this.chkChuyenvien.Text = "Chuyển viện";
			this.label26.AutoSize = true;
			this.label26.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label26.ForeColor = global::System.Drawing.Color.Red;
			this.label26.Location = new global::System.Drawing.Point(452, 37);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(61, 15);
			this.label26.TabIndex = 623;
			this.label26.Text = "Số ra viện";
			this.label25.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label25.Location = new global::System.Drawing.Point(26, 357);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(121, 20);
			this.label25.TabIndex = 622;
			this.label25.Text = "Ý kiến/đề xuất";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtYkien.Location = new global::System.Drawing.Point(153, 358);
			this.txtYkien.Name = "txtYkien";
			this.txtYkien.Size = new global::System.Drawing.Size(703, 20);
			this.txtYkien.TabIndex = 17;
			this.txtYkien.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Black;
			this.label21.Location = new global::System.Drawing.Point(26, 334);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(121, 20);
			this.label21.TabIndex = 621;
			this.label21.Text = "Lời dặn bác sĩ";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhuongphapdieutri._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtPhuongphapdieutri._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuongphapdieutri._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtPhuongphapdieutri.AddValues = true;
			this.txtPhuongphapdieutri.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtPhuongphapdieutri.AutoCompleteList");
			this.txtPhuongphapdieutri.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhuongphapdieutri.CaseSensitive = false;
			this.txtPhuongphapdieutri.CompareNoID = true;
			this.txtPhuongphapdieutri.DefaultCode = "-1";
			this.txtPhuongphapdieutri.DefaultID = "-1";
			this.txtPhuongphapdieutri.Drug_ID = null;
			this.txtPhuongphapdieutri.ExtraWidth = 0;
			this.txtPhuongphapdieutri.FillValueAfterSelect = false;
			this.txtPhuongphapdieutri.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuongphapdieutri.LOAI_DANHMUC = "PHUONGPHAPDIEUTRI";
			this.txtPhuongphapdieutri.Location = new global::System.Drawing.Point(153, 232);
			this.txtPhuongphapdieutri.MaxHeight = -1;
			this.txtPhuongphapdieutri.MinTypedCharacters = 2;
			this.txtPhuongphapdieutri.MyCode = "-1";
			this.txtPhuongphapdieutri.MyID = "-1";
			this.txtPhuongphapdieutri.Name = "txtPhuongphapdieutri";
			this.txtPhuongphapdieutri.RaiseEvent = false;
			this.txtPhuongphapdieutri.RaiseEventEnter = false;
			this.txtPhuongphapdieutri.RaiseEventEnterWhenEmpty = false;
			this.txtPhuongphapdieutri.SelectedIndex = -1;
			this.txtPhuongphapdieutri.Size = new global::System.Drawing.Size(703, 21);
			this.txtPhuongphapdieutri.splitChar = '@';
			this.txtPhuongphapdieutri.splitCharIDAndCode = '#';
			this.txtPhuongphapdieutri.TabIndex = 12;
			this.txtPhuongphapdieutri.TakeCode = false;
			this.txtPhuongphapdieutri.txtMyCode = null;
			this.txtPhuongphapdieutri.txtMyCode_Edit = null;
			this.txtPhuongphapdieutri.txtMyID = null;
			this.txtPhuongphapdieutri.txtMyID_Edit = null;
			this.txtPhuongphapdieutri.txtMyName = null;
			this.txtPhuongphapdieutri.txtMyName_Edit = null;
			this.txtPhuongphapdieutri.txtNext = null;
			this.txtBenhgiaiphau._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBenhgiaiphau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhgiaiphau._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBenhgiaiphau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBenhgiaiphau.AutoCompleteList");
			this.txtBenhgiaiphau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBenhgiaiphau.CaseSensitive = false;
			this.txtBenhgiaiphau.CompareNoID = true;
			this.txtBenhgiaiphau.DefaultCode = "-1";
			this.txtBenhgiaiphau.DefaultID = "-1";
			this.txtBenhgiaiphau.Drug_ID = null;
			this.txtBenhgiaiphau.ExtraWidth = 0;
			this.txtBenhgiaiphau.FillValueAfterSelect = false;
			this.txtBenhgiaiphau.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhgiaiphau.Location = new global::System.Drawing.Point(153, 307);
			this.txtBenhgiaiphau.MaxHeight = 289;
			this.txtBenhgiaiphau.MinTypedCharacters = 2;
			this.txtBenhgiaiphau.MyCode = "-1";
			this.txtBenhgiaiphau.MyID = "-1";
			this.txtBenhgiaiphau.MyText = "";
			this.txtBenhgiaiphau.Name = "txtBenhgiaiphau";
			this.txtBenhgiaiphau.RaiseEvent = true;
			this.txtBenhgiaiphau.RaiseEventEnter = true;
			this.txtBenhgiaiphau.RaiseEventEnterWhenEmpty = true;
			this.txtBenhgiaiphau.SelectedIndex = -1;
			this.txtBenhgiaiphau.Size = new global::System.Drawing.Size(703, 21);
			this.txtBenhgiaiphau.splitChar = '@';
			this.txtBenhgiaiphau.splitCharIDAndCode = '#';
			this.txtBenhgiaiphau.TabIndex = 15;
			this.txtBenhgiaiphau.TakeCode = false;
			this.txtBenhgiaiphau.txtMyCode = null;
			this.txtBenhgiaiphau.txtMyCode_Edit = null;
			this.txtBenhgiaiphau.txtMyID = null;
			this.txtBenhgiaiphau.txtMyID_Edit = null;
			this.txtBenhgiaiphau.txtMyName = null;
			this.txtBenhgiaiphau.txtMyName_Edit = null;
			this.txtBenhgiaiphau.txtNext = null;
			this.txtNoichuyenden._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNoichuyenden._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoichuyenden._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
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
			this.txtNoichuyenden.Location = new global::System.Drawing.Point(153, 257);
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
			this.txtNoichuyenden.Size = new global::System.Drawing.Size(240, 21);
			this.txtNoichuyenden.splitChar = '@';
			this.txtNoichuyenden.splitCharIDAndCode = '#';
			this.txtNoichuyenden.TabIndex = 14;
			this.txtNoichuyenden.TakeCode = false;
			this.txtNoichuyenden.txtMyCode = null;
			this.txtNoichuyenden.txtMyCode_Edit = null;
			this.txtNoichuyenden.txtMyID = null;
			this.txtNoichuyenden.txtMyID_Edit = null;
			this.txtNoichuyenden.txtMyName = null;
			this.txtNoichuyenden.txtMyName_Edit = null;
			this.txtNoichuyenden.txtNext = null;
			this.cmdGetBV.Enabled = false;
			this.cmdGetBV.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGetBV.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGetBV.Image");
			this.cmdGetBV.Location = new global::System.Drawing.Point(398, 257);
			this.cmdGetBV.Name = "cmdGetBV";
			this.cmdGetBV.Size = new global::System.Drawing.Size(25, 21);
			this.cmdGetBV.TabIndex = 607;
			this.cmdGetBV.TabStop = false;
			this.cmdGetBV.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.txtKieuchuyenvien._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKieuchuyenvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuchuyenvien._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKieuchuyenvien.AddValues = true;
			this.txtKieuchuyenvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKieuchuyenvien.AutoCompleteList");
			this.txtKieuchuyenvien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKieuchuyenvien.CaseSensitive = false;
			this.txtKieuchuyenvien.CompareNoID = true;
			this.txtKieuchuyenvien.DefaultCode = "-1";
			this.txtKieuchuyenvien.DefaultID = "-1";
			this.txtKieuchuyenvien.Drug_ID = null;
			this.txtKieuchuyenvien.ExtraWidth = 0;
			this.txtKieuchuyenvien.FillValueAfterSelect = false;
			this.txtKieuchuyenvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuchuyenvien.LOAI_DANHMUC = "KIEUCHUYENVIEN";
			this.txtKieuchuyenvien.Location = new global::System.Drawing.Point(153, 182);
			this.txtKieuchuyenvien.MaxHeight = -1;
			this.txtKieuchuyenvien.MinTypedCharacters = 2;
			this.txtKieuchuyenvien.MyCode = "-1";
			this.txtKieuchuyenvien.MyID = "-1";
			this.txtKieuchuyenvien.Name = "txtKieuchuyenvien";
			this.txtKieuchuyenvien.RaiseEvent = false;
			this.txtKieuchuyenvien.RaiseEventEnter = false;
			this.txtKieuchuyenvien.RaiseEventEnterWhenEmpty = false;
			this.txtKieuchuyenvien.SelectedIndex = -1;
			this.txtKieuchuyenvien.Size = new global::System.Drawing.Size(458, 21);
			this.txtKieuchuyenvien.splitChar = '@';
			this.txtKieuchuyenvien.splitCharIDAndCode = '#';
			this.txtKieuchuyenvien.TabIndex = 11;
			this.txtKieuchuyenvien.TakeCode = false;
			this.txtKieuchuyenvien.txtMyCode = null;
			this.txtKieuchuyenvien.txtMyCode_Edit = null;
			this.txtKieuchuyenvien.txtMyID = null;
			this.txtKieuchuyenvien.txtMyID_Edit = null;
			this.txtKieuchuyenvien.txtMyName = null;
			this.txtKieuchuyenvien.txtMyName_Edit = null;
			this.txtKieuchuyenvien.txtNext = null;
			this.txtTinhtrangravien._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtTinhtrangravien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTinhtrangravien._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtTinhtrangravien.AddValues = true;
			this.txtTinhtrangravien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtTinhtrangravien.AutoCompleteList");
			this.txtTinhtrangravien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTinhtrangravien.CaseSensitive = false;
			this.txtTinhtrangravien.CompareNoID = true;
			this.txtTinhtrangravien.DefaultCode = "-1";
			this.txtTinhtrangravien.DefaultID = "-1";
			this.txtTinhtrangravien.Drug_ID = null;
			this.txtTinhtrangravien.ExtraWidth = 0;
			this.txtTinhtrangravien.FillValueAfterSelect = false;
			this.txtTinhtrangravien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTinhtrangravien.LOAI_DANHMUC = "TINHTRANGRAVIEN";
			this.txtTinhtrangravien.Location = new global::System.Drawing.Point(153, 207);
			this.txtTinhtrangravien.MaxHeight = 272;
			this.txtTinhtrangravien.MinTypedCharacters = 2;
			this.txtTinhtrangravien.MyCode = "-1";
			this.txtTinhtrangravien.MyID = "-1";
			this.txtTinhtrangravien.Name = "txtTinhtrangravien";
			this.txtTinhtrangravien.RaiseEvent = false;
			this.txtTinhtrangravien.RaiseEventEnter = false;
			this.txtTinhtrangravien.RaiseEventEnterWhenEmpty = false;
			this.txtTinhtrangravien.SelectedIndex = -1;
			this.txtTinhtrangravien.Size = new global::System.Drawing.Size(458, 21);
			this.txtTinhtrangravien.splitChar = '@';
			this.txtTinhtrangravien.splitCharIDAndCode = '#';
			this.txtTinhtrangravien.TabIndex = 10;
			this.txtTinhtrangravien.TakeCode = false;
			this.txtTinhtrangravien.txtMyCode = null;
			this.txtTinhtrangravien.txtMyCode_Edit = null;
			this.txtTinhtrangravien.txtMyID = null;
			this.txtTinhtrangravien.txtMyID_Edit = null;
			this.txtTinhtrangravien.txtMyName = null;
			this.txtTinhtrangravien.txtMyName_Edit = null;
			this.txtTinhtrangravien.txtNext = null;
			this.txtKqdieutri._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKqdieutri._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKqdieutri._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKqdieutri.AddValues = true;
			this.txtKqdieutri.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKqdieutri.AutoCompleteList");
			this.txtKqdieutri.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKqdieutri.CaseSensitive = false;
			this.txtKqdieutri.CompareNoID = true;
			this.txtKqdieutri.DefaultCode = "-1";
			this.txtKqdieutri.DefaultID = "-1";
			this.txtKqdieutri.Drug_ID = null;
			this.txtKqdieutri.ExtraWidth = 0;
			this.txtKqdieutri.FillValueAfterSelect = false;
			this.txtKqdieutri.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKqdieutri.LOAI_DANHMUC = "KETQUADIEUTRINOITRU";
			this.txtKqdieutri.Location = new global::System.Drawing.Point(153, 155);
			this.txtKqdieutri.MaxHeight = 272;
			this.txtKqdieutri.MinTypedCharacters = 2;
			this.txtKqdieutri.MyCode = "-1";
			this.txtKqdieutri.MyID = "-1";
			this.txtKqdieutri.Name = "txtKqdieutri";
			this.txtKqdieutri.RaiseEvent = false;
			this.txtKqdieutri.RaiseEventEnter = false;
			this.txtKqdieutri.RaiseEventEnterWhenEmpty = false;
			this.txtKqdieutri.SelectedIndex = -1;
			this.txtKqdieutri.Size = new global::System.Drawing.Size(458, 21);
			this.txtKqdieutri.splitChar = '@';
			this.txtKqdieutri.splitCharIDAndCode = '#';
			this.txtKqdieutri.TabIndex = 9;
			this.txtKqdieutri.TakeCode = false;
			this.txtKqdieutri.txtMyCode = null;
			this.txtKqdieutri.txtMyCode_Edit = null;
			this.txtKqdieutri.txtMyID = null;
			this.txtKqdieutri.txtMyID_Edit = null;
			this.txtKqdieutri.txtMyName = null;
			this.txtKqdieutri.txtMyName_Edit = null;
			this.txtKqdieutri.txtNext = null;
			this.txtBenhnguyennhan._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBenhnguyennhan._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhnguyennhan._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBenhnguyennhan.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBenhnguyennhan.AutoCompleteList");
			this.txtBenhnguyennhan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBenhnguyennhan.CaseSensitive = false;
			this.txtBenhnguyennhan.CompareNoID = true;
			this.txtBenhnguyennhan.DefaultCode = "-1";
			this.txtBenhnguyennhan.DefaultID = "-1";
			this.txtBenhnguyennhan.Drug_ID = null;
			this.txtBenhnguyennhan.ExtraWidth = 0;
			this.txtBenhnguyennhan.FillValueAfterSelect = false;
			this.txtBenhnguyennhan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhnguyennhan.Location = new global::System.Drawing.Point(153, 105);
			this.txtBenhnguyennhan.MaxHeight = 289;
			this.txtBenhnguyennhan.MinTypedCharacters = 2;
			this.txtBenhnguyennhan.MyCode = "-1";
			this.txtBenhnguyennhan.MyID = "-1";
			this.txtBenhnguyennhan.MyText = "";
			this.txtBenhnguyennhan.Name = "txtBenhnguyennhan";
			this.txtBenhnguyennhan.RaiseEvent = true;
			this.txtBenhnguyennhan.RaiseEventEnter = true;
			this.txtBenhnguyennhan.RaiseEventEnterWhenEmpty = true;
			this.txtBenhnguyennhan.SelectedIndex = -1;
			this.txtBenhnguyennhan.Size = new global::System.Drawing.Size(458, 21);
			this.txtBenhnguyennhan.splitChar = '@';
			this.txtBenhnguyennhan.splitCharIDAndCode = '#';
			this.txtBenhnguyennhan.TabIndex = 7;
			this.txtBenhnguyennhan.TakeCode = false;
			this.txtBenhnguyennhan.txtMyCode = null;
			this.txtBenhnguyennhan.txtMyCode_Edit = null;
			this.txtBenhnguyennhan.txtMyID = null;
			this.txtBenhnguyennhan.txtMyID_Edit = null;
			this.txtBenhnguyennhan.txtMyName = null;
			this.txtBenhnguyennhan.txtMyName_Edit = null;
			this.txtBenhnguyennhan.txtNext = null;
			this.txtBenhbienchung._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtBenhbienchung._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhbienchung._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtBenhbienchung.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtBenhbienchung.AutoCompleteList");
			this.txtBenhbienchung.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBenhbienchung.CaseSensitive = false;
			this.txtBenhbienchung.CompareNoID = true;
			this.txtBenhbienchung.DefaultCode = "-1";
			this.txtBenhbienchung.DefaultID = "-1";
			this.txtBenhbienchung.Drug_ID = null;
			this.txtBenhbienchung.ExtraWidth = 0;
			this.txtBenhbienchung.FillValueAfterSelect = false;
			this.txtBenhbienchung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBenhbienchung.Location = new global::System.Drawing.Point(153, 79);
			this.txtBenhbienchung.MaxHeight = 289;
			this.txtBenhbienchung.MinTypedCharacters = 2;
			this.txtBenhbienchung.MyCode = "-1";
			this.txtBenhbienchung.MyID = "-1";
			this.txtBenhbienchung.MyText = "";
			this.txtBenhbienchung.Name = "txtBenhbienchung";
			this.txtBenhbienchung.RaiseEvent = true;
			this.txtBenhbienchung.RaiseEventEnter = true;
			this.txtBenhbienchung.RaiseEventEnterWhenEmpty = true;
			this.txtBenhbienchung.SelectedIndex = -1;
			this.txtBenhbienchung.Size = new global::System.Drawing.Size(703, 21);
			this.txtBenhbienchung.splitChar = '@';
			this.txtBenhbienchung.splitCharIDAndCode = '#';
			this.txtBenhbienchung.TabIndex = 6;
			this.txtBenhbienchung.TakeCode = false;
			this.txtBenhbienchung.txtMyCode = null;
			this.txtBenhbienchung.txtMyCode_Edit = null;
			this.txtBenhbienchung.txtMyID = null;
			this.txtBenhbienchung.txtMyID_Edit = null;
			this.txtBenhbienchung.txtMyName = null;
			this.txtBenhbienchung.txtMyName_Edit = null;
			this.txtBenhbienchung.txtNext = null;
			this.label27.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label27.Location = new global::System.Drawing.Point(15, 234);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(132, 20);
			this.label27.TabIndex = 620;
			this.label27.Text = "Phương pháp điều trị";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkDaCapGiayRaVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkDaCapGiayRaVien.Location = new global::System.Drawing.Point(394, 384);
			this.chkDaCapGiayRaVien.Name = "chkDaCapGiayRaVien";
			this.chkDaCapGiayRaVien.Size = new global::System.Drawing.Size(148, 23);
			this.chkDaCapGiayRaVien.TabIndex = 19;
			this.chkDaCapGiayRaVien.TabStop = false;
			this.chkDaCapGiayRaVien.Text = "Ngày cấp giấy ra viện";
			this.chkDaCapGiayRaVien.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtTongSoNgayDtri.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongSoNgayDtri.Location = new global::System.Drawing.Point(745, 32);
			this.txtTongSoNgayDtri.MaxLength = 3;
			this.txtTongSoNgayDtri.Name = "txtTongSoNgayDtri";
			this.txtTongSoNgayDtri.Numeric = true;
			this.txtTongSoNgayDtri.Size = new global::System.Drawing.Size(111, 21);
			this.txtTongSoNgayDtri.TabIndex = 4;
			this.txtTongSoNgayDtri.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtTongSoNgayDtri.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.dtNGAY_CAP_GIAY_RVIEN.CustomFormat = "dd/MM/yyyy:HH:mm";
			this.dtNGAY_CAP_GIAY_RVIEN.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNGAY_CAP_GIAY_RVIEN.DropDownCalendar.Name = "";
			this.dtNGAY_CAP_GIAY_RVIEN.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNGAY_CAP_GIAY_RVIEN.Enabled = false;
			this.dtNGAY_CAP_GIAY_RVIEN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNGAY_CAP_GIAY_RVIEN.Location = new global::System.Drawing.Point(548, 386);
			this.dtNGAY_CAP_GIAY_RVIEN.Name = "dtNGAY_CAP_GIAY_RVIEN";
			this.dtNGAY_CAP_GIAY_RVIEN.ShowUpDown = true;
			this.dtNGAY_CAP_GIAY_RVIEN.Size = new global::System.Drawing.Size(148, 21);
			this.dtNGAY_CAP_GIAY_RVIEN.TabIndex = 20;
			this.dtNGAY_CAP_GIAY_RVIEN.TabStop = false;
			this.dtNGAY_CAP_GIAY_RVIEN.Value = new global::System.DateTime(2015, 5, 26, 0, 0, 0, 0);
			this.dtNGAY_CAP_GIAY_RVIEN.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(18, 183);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(129, 20);
			this.label11.TabIndex = 619;
			this.label11.Text = "Kiểu chuyển viện";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkPhuHopChanDoanCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkPhuHopChanDoanCLS.Location = new global::System.Drawing.Point(156, 384);
			this.chkPhuHopChanDoanCLS.Name = "chkPhuHopChanDoanCLS";
			this.chkPhuHopChanDoanCLS.Size = new global::System.Drawing.Size(188, 23);
			this.chkPhuHopChanDoanCLS.TabIndex = 18;
			this.chkPhuHopChanDoanCLS.Text = "Phù hợp chẩn đoán lâm sàng";
			this.chkPhuHopChanDoanCLS.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.Location = new global::System.Drawing.Point(12, 311);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(135, 20);
			this.label22.TabIndex = 618;
			this.label22.Text = "Chẩn đoán giải phẫu bệnh";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Black;
			this.label12.Location = new global::System.Drawing.Point(47, 210);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(101, 15);
			this.label12.TabIndex = 617;
			this.label12.Text = "Tình trạng ra viện";
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(18, 155);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(129, 20);
			this.label13.TabIndex = 616;
			this.label13.Text = "Kết quả điều trị";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new global::System.Drawing.Point(18, 129);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(129, 20);
			this.label14.TabIndex = 615;
			this.label14.Text = "Bệnh phụ";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(18, 106);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(129, 20);
			this.label15.TabIndex = 614;
			this.label15.Text = "Nguyên nhân";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label16.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.Location = new global::System.Drawing.Point(18, 79);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(129, 20);
			this.label16.TabIndex = 613;
			this.label16.Text = "Biến chứng";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(46, 56);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(101, 20);
			this.label17.TabIndex = 612;
			this.label17.Text = "Bệnh chính";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.AutoSize = true;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(618, 35);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(121, 15);
			this.label18.TabIndex = 611;
			this.label18.Text = "Tổng số ngày điều trị";
			this.label24.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label24.ForeColor = global::System.Drawing.Color.Red;
			this.label24.Location = new global::System.Drawing.Point(21, 32);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(126, 20);
			this.label24.TabIndex = 609;
			this.label24.Text = "Ngày ra viện";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayravien.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayravien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayravien.DropDownCalendar.Name = "";
			this.dtpNgayravien.DropDownCalendar.Visible = false;
			this.dtpNgayravien.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNgayravien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayravien.IsNullDate = true;
			this.dtpNgayravien.Location = new global::System.Drawing.Point(153, 32);
			this.dtpNgayravien.Name = "dtpNgayravien";
			this.dtpNgayravien.ShowUpDown = true;
			this.dtpNgayravien.Size = new global::System.Drawing.Size(179, 21);
			this.dtpNgayravien.TabIndex = 0;
			this.dtpNgayravien.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.lblMsg.ForeColor = global::System.Drawing.Color.Navy;
			this.lblMsg.Location = new global::System.Drawing.Point(0, 410);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(884, 43);
			this.lblMsg.TabIndex = 27;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtId.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtId.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtId.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtId.Location = new global::System.Drawing.Point(519, 6);
			this.txtId.Name = "txtId";
			this.txtId.ReadOnly = true;
			this.txtId.Size = new global::System.Drawing.Size(92, 21);
			this.txtId.TabIndex = 10;
			this.txtId.TabStop = false;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(378, 6);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(135, 23);
			this.label3.TabIndex = 2;
			this.label3.Text = "Id ra viện";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.grd_ICD.AllowDelete = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grd_ICD.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grd_ICD.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout.LayoutString = componentResourceManager.GetString("grd_ICD_DesignTimeLayout.LayoutString");
			this.grd_ICD.DesignTimeLayout = gridEXLayout;
			this.grd_ICD.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grd_ICD.GroupByBoxVisible = false;
			this.grd_ICD.Location = new global::System.Drawing.Point(621, 106);
			this.grd_ICD.Name = "grd_ICD";
			this.grd_ICD.Size = new global::System.Drawing.Size(235, 122);
			this.grd_ICD.TabIndex = 633;
			this.grd_ICD.TableViewHorizontalScrollIncrement = 21;
			this.grd_ICD.TabStop = false;
			this.grd_ICD.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtMaBenhChinh.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtMaBenhChinh.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBenhChinh.Location = new global::System.Drawing.Point(153, 56);
			this.txtMaBenhChinh.Name = "txtMaBenhChinh";
			this.txtMaBenhChinh.Size = new global::System.Drawing.Size(113, 21);
			this.txtMaBenhChinh.TabIndex = 634;
			this.txtMaBenhChinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaBenhChinh.TextChanged += new global::System.EventHandler(this.txtMaBenhChinh_TextChanged);
			this.txtMaBenhChinh.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaBenhChinh_KeyDown);
			this.txtMaBenhphu.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtMaBenhphu.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaBenhphu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtMaBenhphu.Location = new global::System.Drawing.Point(153, 129);
			this.txtMaBenhphu.Name = "txtMaBenhphu";
			this.txtMaBenhphu.Size = new global::System.Drawing.Size(113, 21);
			this.txtMaBenhphu.TabIndex = 635;
			this.txtMaBenhphu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtMaBenhphu.TextChanged += new global::System.EventHandler(this.txtMaBenhphu_TextChanged);
			this.txtMaBenhphu.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtMaBenhphu_KeyDown);
			this.cmdAddMaBenhPhu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAddMaBenhPhu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdAddMaBenhPhu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddMaBenhPhu.Image");
			this.cmdAddMaBenhPhu.Location = new global::System.Drawing.Point(587, 129);
			this.cmdAddMaBenhPhu.Name = "cmdAddMaBenhPhu";
			this.cmdAddMaBenhPhu.Size = new global::System.Drawing.Size(25, 21);
			this.cmdAddMaBenhPhu.TabIndex = 636;
			this.cmdAddMaBenhPhu.TabStop = false;
			this.cmdAddMaBenhPhu.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdAddMaBenhPhu.Click += new global::System.EventHandler(this.cmdAddMaBenhPhu_Click);
			this.txtTenBenhPhu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhPhu.Location = new global::System.Drawing.Point(268, 129);
			this.txtTenBenhPhu.Name = "txtTenBenhPhu";
			this.txtTenBenhPhu.Size = new global::System.Drawing.Size(317, 21);
			this.txtTenBenhPhu.TabIndex = 637;
			this.txtTenBenhPhu.TabStop = false;
			this.txtTenBenhPhu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTenBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhChinh.Location = new global::System.Drawing.Point(268, 56);
			this.txtTenBenhChinh.Name = "txtTenBenhChinh";
			this.txtTenBenhChinh.Size = new global::System.Drawing.Size(588, 21);
			this.txtTenBenhChinh.TabIndex = 638;
			this.txtTenBenhChinh.TabStop = false;
			this.txtTenBenhChinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(884, 641);
			base.Controls.Add(this.pnlFill);
			base.Controls.Add(this.pnlBottom);
			base.Controls.Add(this.pnlTop);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Phieuravien";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phiếu ra viện";
			this.pnlTop.ResumeLayout(false);
			this.pnlTop.PerformLayout();
			this.pnlBottom.ResumeLayout(false);
			this.pnlBottom.PerformLayout();
			this.pnlFill.ResumeLayout(false);
			this.pnlFill.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grd_ICD).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040020D9 RID: 8409
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040020DA RID: 8410
		private global::System.Windows.Forms.Panel pnlTop;

		// Token: 0x040020DB RID: 8411
		private global::System.Windows.Forms.TextBox txtGiuong;

		// Token: 0x040020DC RID: 8412
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040020DD RID: 8413
		private global::System.Windows.Forms.TextBox txtBuong;

		// Token: 0x040020DE RID: 8414
		private global::System.Windows.Forms.Label label10;

		// Token: 0x040020DF RID: 8415
		private global::System.Windows.Forms.TextBox txtmatheBhyt;

		// Token: 0x040020E0 RID: 8416
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040020E1 RID: 8417
		private global::System.Windows.Forms.TextBox txtgioitinh;

		// Token: 0x040020E2 RID: 8418
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040020E3 RID: 8419
		private global::System.Windows.Forms.TextBox txttuoi;

		// Token: 0x040020E4 RID: 8420
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040020E5 RID: 8421
		private global::System.Windows.Forms.TextBox txtIdBn;

		// Token: 0x040020E6 RID: 8422
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040020E7 RID: 8423
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040020E8 RID: 8424
		private global::System.Windows.Forms.Label lblDiachi;

		// Token: 0x040020E9 RID: 8425
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040020EA RID: 8426
		private global::System.Windows.Forms.TextBox txtKhoanoitru;

		// Token: 0x040020EB RID: 8427
		private global::System.Windows.Forms.TextBox txtDiachi;

		// Token: 0x040020EC RID: 8428
		private global::System.Windows.Forms.TextBox txtTenBN;

		// Token: 0x040020ED RID: 8429
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040020EE RID: 8430
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x040020EF RID: 8431
		private global::System.Windows.Forms.Panel pnlFill;

		// Token: 0x040020F0 RID: 8432
		private global::System.Windows.Forms.TextBox txtId;

		// Token: 0x040020F1 RID: 8433
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040020F2 RID: 8434
		private global::Janus.Windows.EditControls.UIButton cmdHuy;

		// Token: 0x040020F3 RID: 8435
		private global::Janus.Windows.EditControls.UIButton cmdChuyen;

		// Token: 0x040020F4 RID: 8436
		private global::System.Windows.Forms.Label label20;

		// Token: 0x040020F5 RID: 8437
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayin;

		// Token: 0x040020F6 RID: 8438
		private global::Janus.Windows.EditControls.UIButton cmdgetPatient;

		// Token: 0x040020F7 RID: 8439
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040020F8 RID: 8440
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040020F9 RID: 8441
		private global::System.Windows.Forms.TextBox txtIdravien;

		// Token: 0x040020FA RID: 8442
		private global::System.Windows.Forms.TextBox txtidgiuong;

		// Token: 0x040020FB RID: 8443
		private global::System.Windows.Forms.TextBox txtidBuong;

		// Token: 0x040020FC RID: 8444
		private global::System.Windows.Forms.TextBox txtIdkhoanoitru;

		// Token: 0x040020FD RID: 8445
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x040020FE RID: 8446
		private global::Janus.Windows.EditControls.UICheckBox chkChuyenvien;

		// Token: 0x040020FF RID: 8447
		private global::System.Windows.Forms.Label label26;

		// Token: 0x04002100 RID: 8448
		internal global::System.Windows.Forms.Label label25;

		// Token: 0x04002101 RID: 8449
		private global::Janus.Windows.GridEX.EditControls.EditBox txtYkien;

		// Token: 0x04002102 RID: 8450
		internal global::System.Windows.Forms.Label label21;

		// Token: 0x04002103 RID: 8451
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtPhuongphapdieutri;

		// Token: 0x04002104 RID: 8452
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBenhgiaiphau;

		// Token: 0x04002105 RID: 8453
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNoichuyenden;

		// Token: 0x04002106 RID: 8454
		private global::Janus.Windows.EditControls.UIButton cmdGetBV;

		// Token: 0x04002107 RID: 8455
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtKieuchuyenvien;

		// Token: 0x04002108 RID: 8456
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtTinhtrangravien;

		// Token: 0x04002109 RID: 8457
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtKqdieutri;

		// Token: 0x0400210A RID: 8458
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBenhnguyennhan;

		// Token: 0x0400210B RID: 8459
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtBenhbienchung;

		// Token: 0x0400210C RID: 8460
		internal global::System.Windows.Forms.Label label27;

		// Token: 0x0400210D RID: 8461
		private global::Janus.Windows.EditControls.UICheckBox chkDaCapGiayRaVien;

		// Token: 0x0400210E RID: 8462
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTongSoNgayDtri;

		// Token: 0x0400210F RID: 8463
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNGAY_CAP_GIAY_RVIEN;

		// Token: 0x04002110 RID: 8464
		internal global::System.Windows.Forms.Label label11;

		// Token: 0x04002111 RID: 8465
		private global::Janus.Windows.EditControls.UICheckBox chkPhuHopChanDoanCLS;

		// Token: 0x04002112 RID: 8466
		internal global::System.Windows.Forms.Label label22;

		// Token: 0x04002113 RID: 8467
		internal global::System.Windows.Forms.Label label12;

		// Token: 0x04002114 RID: 8468
		internal global::System.Windows.Forms.Label label13;

		// Token: 0x04002115 RID: 8469
		internal global::System.Windows.Forms.Label label14;

		// Token: 0x04002116 RID: 8470
		internal global::System.Windows.Forms.Label label15;

		// Token: 0x04002117 RID: 8471
		internal global::System.Windows.Forms.Label label16;

		// Token: 0x04002118 RID: 8472
		internal global::System.Windows.Forms.Label label17;

		// Token: 0x04002119 RID: 8473
		private global::System.Windows.Forms.Label label18;

		// Token: 0x0400211A RID: 8474
		private global::System.Windows.Forms.Label label24;

		// Token: 0x0400211B RID: 8475
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayravien;

		// Token: 0x0400211C RID: 8476
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtphuongtienvc;

		// Token: 0x0400211D RID: 8477
		private global::System.Windows.Forms.TextBox txtNguoivanchuyen;

		// Token: 0x0400211E RID: 8478
		private global::System.Windows.Forms.Label label28;

		// Token: 0x0400211F RID: 8479
		private global::System.Windows.Forms.Label label29;

		// Token: 0x04002120 RID: 8480
		private global::System.Windows.Forms.ComboBox cboDoctorAssign;

		// Token: 0x04002121 RID: 8481
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04002122 RID: 8482
		private global::System.Windows.Forms.Label label31;

		// Token: 0x04002123 RID: 8483
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgaynhapvien;

		// Token: 0x04002124 RID: 8484
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoidanBS;

		// Token: 0x04002125 RID: 8485
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04002126 RID: 8486
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtSoRaVien;

		// Token: 0x04002127 RID: 8487
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtMaluotkham;

		// Token: 0x04002128 RID: 8488
		private global::Janus.Windows.GridEX.GridEX grd_ICD;

		// Token: 0x04002129 RID: 8489
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhphu;

		// Token: 0x0400212A RID: 8490
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhChinh;

		// Token: 0x0400212B RID: 8491
		private global::Janus.Windows.EditControls.UIButton cmdAddMaBenhPhu;

		// Token: 0x0400212C RID: 8492
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhPhu;

		// Token: 0x0400212D RID: 8493
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhChinh;
	}
}
