using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.BenhAn.UCs
{
	// Token: 0x0200005F RID: 95
	public class uc_bant_1 : UserControl
	{
		// Token: 0x06000693 RID: 1683 RVA: 0x000E4453 File Offset: 0x000E2653
		public uc_bant_1()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000E446C File Offset: 0x000E266C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x000E44A4 File Offset: 0x000E26A4
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(uc_bant_1));
			UIComboBoxItem uicomboBoxItem = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem2 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem3 = new UIComboBoxItem();
			this.cmdSearch = new UIButton();
			this.txtID_BA = new EditBox();
			this.txtSoKham = new EditBox();
			this.label87 = new Label();
			this.dtInsToDate = new EditBox();
			this.dtThoiDiemDkKham = new CalendarCombo();
			this.txtSoBaoHiemYte = new EditBox();
			this.txtDienThoai = new EditBox();
			this.label13 = new Label();
			this.chkTuDen = new UICheckBox();
			this.chkYTe = new UICheckBox();
			this.label12 = new Label();
			this.label11 = new Label();
			this.txtMaBenhAn = new EditBox();
			this.label10 = new Label();
			this.txtMaLanKham = new EditBox();
			this.label9 = new Label();
			this.txtMaBN = new EditBox();
			this.label8 = new Label();
			this.txtChanDoanBanDau = new EditBox();
			this.label7 = new Label();
			this.label6 = new Label();
			this.txtThongTinLienHe = new EditBox();
			this.label5 = new Label();
			this.label16 = new Label();
			this.label4 = new Label();
			this.txtDoiTuong = new EditBox();
			this.label3 = new Label();
			this.txtNoiLamViec = new EditBox();
			this.label2 = new Label();
			this.txtDiaChi = new EditBox();
			this.label1 = new Label();
			this.chkNgoaiKieu = new UICheckBox();
			this.txtDanToc = new EditBox();
			this.lblDanToc = new Label();
			this.lblNgheNghiep = new Label();
			this.cboGioiTinh = new UIComboBox();
			this.txtNgheNghiep = new EditBox();
			this.lblGioiTinh = new Label();
			this.txtNamSinh = new EditBox();
			this.txtThangSinh = new EditBox();
			this.txtNgaySinh = new EditBox();
			this.lblNgaySinh = new Label();
			this.lblTenBn = new Label();
			this.txtHoTen = new EditBox();
			this.vbLine1 = new VBLine();
			this.label14 = new Label();
			base.SuspendLayout();
			this.cmdSearch.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.Location = new Point(907, 23);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new Size(68, 39);
			this.cmdSearch.TabIndex = 3;
			this.cmdSearch.TabStop = false;
			this.cmdSearch.Text = "Tìm";
			this.txtID_BA.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtID_BA.Location = new Point(934, 146);
			this.txtID_BA.Name = "txtID_BA";
			this.txtID_BA.ReadOnly = true;
			this.txtID_BA.Size = new Size(51, 22);
			this.txtID_BA.TabIndex = 635;
			this.txtID_BA.TabStop = false;
			this.txtID_BA.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txtID_BA.Visible = false;
			this.txtSoKham.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtSoKham.Location = new Point(678, 145);
			this.txtSoKham.Name = "txtSoKham";
			this.txtSoKham.ReadOnly = true;
			this.txtSoKham.Size = new Size(135, 22);
			this.txtSoKham.TabIndex = 607;
			this.txtSoKham.TabStop = false;
			this.txtSoKham.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSoKham.Visible = false;
			this.label87.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label87.Location = new Point(576, 145);
			this.label87.Name = "label87";
			this.label87.Size = new Size(99, 22);
			this.label87.TabIndex = 634;
			this.label87.Text = "Số Khám";
			this.label87.TextAlign = ContentAlignment.MiddleRight;
			this.label87.Visible = false;
			this.dtInsToDate.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtInsToDate.Location = new Point(417, 147);
			this.dtInsToDate.Name = "dtInsToDate";
			this.dtInsToDate.ReadOnly = true;
			this.dtInsToDate.Size = new Size(153, 22);
			this.dtInsToDate.TabIndex = 605;
			this.dtInsToDate.TabStop = false;
			this.dtThoiDiemDkKham.CustomFormat = "dd/MM/yyyy";
			this.dtThoiDiemDkKham.DateFormat = DateFormat.Custom;
			this.dtThoiDiemDkKham.DropDownCalendar.FirstMonth = new DateTime(2013, 12, 1, 0, 0, 0, 0);
			this.dtThoiDiemDkKham.DropDownCalendar.Name = "";
			this.dtThoiDiemDkKham.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtThoiDiemDkKham.Location = new Point(191, 202);
			this.dtThoiDiemDkKham.Name = "dtThoiDiemDkKham";
			this.dtThoiDiemDkKham.ReadOnly = true;
			this.dtThoiDiemDkKham.ShowUpDown = true;
			this.dtThoiDiemDkKham.Size = new Size(192, 22);
			this.dtThoiDiemDkKham.TabIndex = 610;
			this.dtThoiDiemDkKham.TabStop = false;
			this.dtThoiDiemDkKham.Value = new DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.txtSoBaoHiemYte.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtSoBaoHiemYte.Location = new Point(191, 174);
			this.txtSoBaoHiemYte.Name = "txtSoBaoHiemYte";
			this.txtSoBaoHiemYte.ReadOnly = true;
			this.txtSoBaoHiemYte.Size = new Size(192, 22);
			this.txtSoBaoHiemYte.TabIndex = 609;
			this.txtSoBaoHiemYte.TabStop = false;
			this.txtDienThoai.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtDienThoai.Location = new Point(678, 228);
			this.txtDienThoai.Name = "txtDienThoai";
			this.txtDienThoai.ReadOnly = true;
			this.txtDienThoai.Size = new Size(307, 22);
			this.txtDienThoai.TabIndex = 613;
			this.txtDienThoai.TabStop = false;
			this.txtDienThoai.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label13.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label13.Location = new Point(573, 229);
			this.label13.Name = "label13";
			this.label13.Size = new Size(99, 22);
			this.label13.TabIndex = 633;
			this.label13.Text = "Số điện thoại";
			this.label13.TextAlign = ContentAlignment.MiddleRight;
			this.chkTuDen.CheckAlign = ContentAlignment.MiddleRight;
			this.chkTuDen.Enabled = false;
			this.chkTuDen.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.chkTuDen.ImageAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.AfterText;
			this.chkTuDen.Location = new Point(795, 256);
			this.chkTuDen.Name = "chkTuDen";
			this.chkTuDen.RightToLeft = RightToLeft.Yes;
			this.chkTuDen.Size = new Size(67, 23);
			this.chkTuDen.TabIndex = 617;
			this.chkTuDen.TabStop = false;
			this.chkTuDen.Text = "Tự đến";
			this.chkYTe.CheckAlign = ContentAlignment.MiddleRight;
			this.chkYTe.Enabled = false;
			this.chkYTe.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.chkYTe.Location = new Point(678, 255);
			this.chkYTe.Name = "chkYTe";
			this.chkYTe.RightToLeft = RightToLeft.Yes;
			this.chkYTe.Size = new Size(47, 23);
			this.chkYTe.TabIndex = 616;
			this.chkYTe.TabStop = false;
			this.chkYTe.Text = "Y tế";
			this.label12.AutoSize = true;
			this.label12.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label12.Location = new Point(806, 68);
			this.label12.Name = "label12";
			this.label12.Size = new Size(37, 16);
			this.label12.TabIndex = 632;
			this.label12.Text = "Năm";
			this.label11.AutoSize = true;
			this.label11.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label11.Location = new Point(719, 69);
			this.label11.Name = "label11";
			this.label11.Size = new Size(48, 16);
			this.label11.TabIndex = 631;
			this.label11.Text = "Tháng";
			this.txtMaBenhAn.BackColor = Color.SteelBlue;
			this.txtMaBenhAn.ButtonFont = new Font("Arial", 27.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtMaBenhAn.Font = new Font("Arial", 20.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtMaBenhAn.ForeColor = Color.White;
			this.txtMaBenhAn.Location = new Point(678, 23);
			this.txtMaBenhAn.Name = "txtMaBenhAn";
			this.txtMaBenhAn.Size = new Size(227, 39);
			this.txtMaBenhAn.TabIndex = 2;
			this.txtMaBenhAn.TabStop = false;
			this.txtMaBenhAn.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label10.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label10.Location = new Point(576, 32);
			this.label10.Name = "label10";
			this.label10.Size = new Size(99, 22);
			this.label10.TabIndex = 630;
			this.label10.Text = "Mã Bệnh Án";
			this.label10.TextAlign = ContentAlignment.MiddleRight;
			this.txtMaLanKham.BackColor = SystemColors.Control;
			this.txtMaLanKham.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtMaLanKham.Location = new Point(422, 38);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.Size = new Size(148, 22);
			this.txtMaLanKham.TabIndex = 1;
			this.txtMaLanKham.TabStop = false;
			this.txtMaLanKham.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label9.AutoSize = true;
			this.label9.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label9.Location = new Point(296, 41);
			this.label9.Name = "label9";
			this.label9.Size = new Size(96, 16);
			this.label9.TabIndex = 592;
			this.label9.Text = "Mã Lần Khám";
			this.txtMaBN.BackColor = SystemColors.Control;
			this.txtMaBN.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtMaBN.Location = new Point(192, 38);
			this.txtMaBN.Name = "txtMaBN";
			this.txtMaBN.Size = new Size(88, 22);
			this.txtMaBN.TabIndex = 0;
			this.txtMaBN.TabStop = false;
			this.txtMaBN.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label8.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label8.Location = new Point(5, 35);
			this.label8.Name = "label8";
			this.label8.Size = new Size(181, 23);
			this.label8.TabIndex = 629;
			this.label8.Text = "Mã Bệnh Nhân";
			this.label8.TextAlign = ContentAlignment.MiddleRight;
			this.txtChanDoanBanDau.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtChanDoanBanDau.Location = new Point(192, 257);
			this.txtChanDoanBanDau.Name = "txtChanDoanBanDau";
			this.txtChanDoanBanDau.ReadOnly = true;
			this.txtChanDoanBanDau.Size = new Size(378, 22);
			this.txtChanDoanBanDau.TabIndex = 615;
			this.txtChanDoanBanDau.TabStop = false;
			this.label7.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label7.Location = new Point(5, 255);
			this.label7.Name = "label7";
			this.label7.Size = new Size(181, 23);
			this.label7.TabIndex = 585;
			this.label7.Text = "Chẩn đoán nơi giới thiệu";
			this.label7.TextAlign = ContentAlignment.MiddleRight;
			this.label6.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label6.Location = new Point(5, 202);
			this.label6.Name = "label6";
			this.label6.Size = new Size(181, 23);
			this.label6.TabIndex = 628;
			this.label6.Text = "Đến Khám bệnh lúc";
			this.label6.TextAlign = ContentAlignment.MiddleRight;
			this.txtThongTinLienHe.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtThongTinLienHe.Location = new Point(192, 230);
			this.txtThongTinLienHe.Name = "txtThongTinLienHe";
			this.txtThongTinLienHe.ReadOnly = true;
			this.txtThongTinLienHe.Size = new Size(378, 22);
			this.txtThongTinLienHe.TabIndex = 611;
			this.txtThongTinLienHe.TabStop = false;
			this.label5.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label5.Location = new Point(5, 229);
			this.label5.Name = "label5";
			this.label5.Size = new Size(181, 23);
			this.label5.TabIndex = 627;
			this.label5.Text = "Họ Tên, địa chỉ người nhà";
			this.label5.TextAlign = ContentAlignment.MiddleRight;
			this.label16.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label16.Location = new Point(5, 177);
			this.label16.Name = "label16";
			this.label16.Size = new Size(181, 23);
			this.label16.TabIndex = 626;
			this.label16.Text = "Số BHYT";
			this.label16.TextAlign = ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label4.Location = new Point(273, 151);
			this.label4.Name = "label4";
			this.label4.Size = new Size(154, 16);
			this.label4.TabIndex = 614;
			this.label4.Text = "BHYT giá trị đến ngày :";
			this.txtDoiTuong.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtDoiTuong.Location = new Point(192, 148);
			this.txtDoiTuong.Name = "txtDoiTuong";
			this.txtDoiTuong.ReadOnly = true;
			this.txtDoiTuong.Size = new Size(75, 22);
			this.txtDoiTuong.TabIndex = 604;
			this.txtDoiTuong.TabStop = false;
			this.label3.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label3.Location = new Point(5, 146);
			this.label3.Name = "label3";
			this.label3.Size = new Size(181, 23);
			this.label3.TabIndex = 612;
			this.label3.Text = "Đối Tượng";
			this.label3.TextAlign = ContentAlignment.MiddleRight;
			this.txtNoiLamViec.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNoiLamViec.Location = new Point(678, 118);
			this.txtNoiLamViec.Name = "txtNoiLamViec";
			this.txtNoiLamViec.ReadOnly = true;
			this.txtNoiLamViec.Size = new Size(307, 22);
			this.txtNoiLamViec.TabIndex = 603;
			this.txtNoiLamViec.TabStop = false;
			this.label2.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label2.Location = new Point(576, 121);
			this.label2.Name = "label2";
			this.label2.Size = new Size(99, 22);
			this.label2.TabIndex = 608;
			this.label2.Text = "Nơi Làm Việc";
			this.label2.TextAlign = ContentAlignment.MiddleRight;
			this.txtDiaChi.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtDiaChi.Location = new Point(192, 122);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.ReadOnly = true;
			this.txtDiaChi.Size = new Size(378, 22);
			this.txtDiaChi.TabIndex = 602;
			this.txtDiaChi.TabStop = false;
			this.label1.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label1.Location = new Point(5, 120);
			this.label1.Name = "label1";
			this.label1.Size = new Size(181, 23);
			this.label1.TabIndex = 606;
			this.label1.Text = "Địa Chỉ";
			this.label1.TextAlign = ContentAlignment.MiddleRight;
			this.chkNgoaiKieu.CheckAlign = ContentAlignment.MiddleRight;
			this.chkNgoaiKieu.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.chkNgoaiKieu.Location = new Point(817, 93);
			this.chkNgoaiKieu.Name = "chkNgoaiKieu";
			this.chkNgoaiKieu.RightToLeft = RightToLeft.Yes;
			this.chkNgoaiKieu.Size = new Size(92, 23);
			this.chkNgoaiKieu.TabIndex = 600;
			this.chkNgoaiKieu.TabStop = false;
			this.chkNgoaiKieu.Text = "Ngoại kiều";
			this.chkNgoaiKieu.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.txtDanToc.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtDanToc.Location = new Point(678, 94);
			this.txtDanToc.Name = "txtDanToc";
			this.txtDanToc.ReadOnly = true;
			this.txtDanToc.Size = new Size(135, 22);
			this.txtDanToc.TabIndex = 598;
			this.txtDanToc.TabStop = false;
			this.lblDanToc.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblDanToc.Location = new Point(576, 95);
			this.lblDanToc.Name = "lblDanToc";
			this.lblDanToc.Size = new Size(99, 22);
			this.lblDanToc.TabIndex = 601;
			this.lblDanToc.Text = "Dân Tộc";
			this.lblDanToc.TextAlign = ContentAlignment.MiddleRight;
			this.lblNgheNghiep.AutoSize = true;
			this.lblNgheNghiep.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblNgheNghiep.Location = new Point(271, 98);
			this.lblNgheNghiep.Name = "lblNgheNghiep";
			this.lblNgheNghiep.Size = new Size(90, 16);
			this.lblNgheNghiep.TabIndex = 599;
			this.lblNgheNghiep.Text = "Nghề Nghiệp";
			this.cboGioiTinh.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboGioiTinh.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Nữ";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nam";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Khác";
			uicomboBoxItem3.Value = 2;
			this.cboGioiTinh.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboGioiTinh.Location = new Point(192, 94);
			this.cboGioiTinh.Name = "cboGioiTinh";
			this.cboGioiTinh.Size = new Size(75, 22);
			this.cboGioiTinh.TabIndex = 596;
			this.cboGioiTinh.TabStop = false;
			this.cboGioiTinh.Text = "Giới tính";
			this.txtNgheNghiep.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNgheNghiep.Location = new Point(362, 94);
			this.txtNgheNghiep.Name = "txtNgheNghiep";
			this.txtNgheNghiep.ReadOnly = true;
			this.txtNgheNghiep.Size = new Size(208, 22);
			this.txtNgheNghiep.TabIndex = 597;
			this.txtNgheNghiep.TabStop = false;
			this.lblGioiTinh.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblGioiTinh.Location = new Point(5, 93);
			this.lblGioiTinh.Name = "lblGioiTinh";
			this.lblGioiTinh.Size = new Size(181, 23);
			this.lblGioiTinh.TabIndex = 594;
			this.lblGioiTinh.Text = "Giới Tính ";
			this.lblGioiTinh.TextAlign = ContentAlignment.MiddleRight;
			this.txtNamSinh.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNamSinh.Location = new Point(849, 66);
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.ReadOnly = true;
			this.txtNamSinh.Size = new Size(54, 22);
			this.txtNamSinh.TabIndex = 595;
			this.txtNamSinh.TabStop = false;
			this.txtNamSinh.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.txtThangSinh.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtThangSinh.Location = new Point(772, 66);
			this.txtThangSinh.Name = "txtThangSinh";
			this.txtThangSinh.ReadOnly = true;
			this.txtThangSinh.Size = new Size(30, 22);
			this.txtThangSinh.TabIndex = 593;
			this.txtThangSinh.TabStop = false;
			this.txtThangSinh.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
			this.txtNgaySinh.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNgaySinh.Location = new Point(678, 66);
			this.txtNgaySinh.Name = "txtNgaySinh";
			this.txtNgaySinh.ReadOnly = true;
			this.txtNgaySinh.Size = new Size(37, 22);
			this.txtNgaySinh.TabIndex = 591;
			this.txtNgaySinh.TabStop = false;
			this.txtNgaySinh.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
			this.lblNgaySinh.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblNgaySinh.Location = new Point(576, 67);
			this.lblNgaySinh.Name = "lblNgaySinh";
			this.lblNgaySinh.Size = new Size(99, 22);
			this.lblNgaySinh.TabIndex = 588;
			this.lblNgaySinh.Text = "Ngày Sinh";
			this.lblNgaySinh.TextAlign = ContentAlignment.MiddleRight;
			this.lblTenBn.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblTenBn.Location = new Point(5, 65);
			this.lblTenBn.Name = "lblTenBn";
			this.lblTenBn.Size = new Size(181, 23);
			this.lblTenBn.TabIndex = 587;
			this.lblTenBn.Text = "Họ Tên";
			this.lblTenBn.TextAlign = ContentAlignment.MiddleRight;
			this.txtHoTen.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtHoTen.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtHoTen.Location = new Point(192, 66);
			this.txtHoTen.Name = "txtHoTen";
			this.txtHoTen.ReadOnly = true;
			this.txtHoTen.Size = new Size(378, 22);
			this.txtHoTen.TabIndex = 590;
			this.txtHoTen.TabStop = false;
			this.vbLine1._FontColor = Color.FromArgb(64, 64, 64);
			this.vbLine1.BackColor = Color.Transparent;
			this.vbLine1.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new Point(14, 4);
			this.vbLine1.Margin = new Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new Size(971, 22);
			this.vbLine1.TabIndex = 637;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "I. THÔNG TIN BỆNH NHÂN";
			this.label14.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label14.Location = new Point(829, 147);
			this.label14.Name = "label14";
			this.label14.Size = new Size(99, 22);
			this.label14.TabIndex = 638;
			this.label14.Text = "ID BA:";
			this.label14.TextAlign = ContentAlignment.MiddleRight;
			this.label14.Visible = false;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.label14);
			base.Controls.Add(this.cmdSearch);
			base.Controls.Add(this.txtID_BA);
			base.Controls.Add(this.txtSoKham);
			base.Controls.Add(this.label87);
			base.Controls.Add(this.dtInsToDate);
			base.Controls.Add(this.dtThoiDiemDkKham);
			base.Controls.Add(this.txtSoBaoHiemYte);
			base.Controls.Add(this.txtDienThoai);
			base.Controls.Add(this.label13);
			base.Controls.Add(this.chkTuDen);
			base.Controls.Add(this.chkYTe);
			base.Controls.Add(this.label12);
			base.Controls.Add(this.label11);
			base.Controls.Add(this.txtMaBenhAn);
			base.Controls.Add(this.label10);
			base.Controls.Add(this.txtMaLanKham);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.txtMaBN);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.txtChanDoanBanDau);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.txtThongTinLienHe);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label16);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.txtDoiTuong);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.txtNoiLamViec);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.txtDiaChi);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.chkNgoaiKieu);
			base.Controls.Add(this.txtDanToc);
			base.Controls.Add(this.lblDanToc);
			base.Controls.Add(this.lblNgheNghiep);
			base.Controls.Add(this.cboGioiTinh);
			base.Controls.Add(this.txtNgheNghiep);
			base.Controls.Add(this.lblGioiTinh);
			base.Controls.Add(this.txtNamSinh);
			base.Controls.Add(this.txtThangSinh);
			base.Controls.Add(this.txtNgaySinh);
			base.Controls.Add(this.lblNgaySinh);
			base.Controls.Add(this.lblTenBn);
			base.Controls.Add(this.txtHoTen);
			base.Controls.Add(this.vbLine1);
			base.Name = "uc_bant_1";
			base.Size = new Size(990, 291);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000C08 RID: 3080
		private IContainer components = null;

		// Token: 0x04000C09 RID: 3081
		public EditBox txtID_BA;

		// Token: 0x04000C0A RID: 3082
		public EditBox txtSoKham;

		// Token: 0x04000C0B RID: 3083
		private Label label87;

		// Token: 0x04000C0C RID: 3084
		public EditBox dtInsToDate;

		// Token: 0x04000C0D RID: 3085
		public CalendarCombo dtThoiDiemDkKham;

		// Token: 0x04000C0E RID: 3086
		public EditBox txtSoBaoHiemYte;

		// Token: 0x04000C0F RID: 3087
		private Label label13;

		// Token: 0x04000C10 RID: 3088
		private Label label12;

		// Token: 0x04000C11 RID: 3089
		private Label label11;

		// Token: 0x04000C12 RID: 3090
		private Label label10;

		// Token: 0x04000C13 RID: 3091
		public EditBox txtMaLanKham;

		// Token: 0x04000C14 RID: 3092
		private Label label9;

		// Token: 0x04000C15 RID: 3093
		public EditBox txtMaBN;

		// Token: 0x04000C16 RID: 3094
		private Label label8;

		// Token: 0x04000C17 RID: 3095
		public EditBox txtChanDoanBanDau;

		// Token: 0x04000C18 RID: 3096
		private Label label7;

		// Token: 0x04000C19 RID: 3097
		private Label label6;

		// Token: 0x04000C1A RID: 3098
		private Label label5;

		// Token: 0x04000C1B RID: 3099
		private Label label16;

		// Token: 0x04000C1C RID: 3100
		private Label label4;

		// Token: 0x04000C1D RID: 3101
		public EditBox txtDoiTuong;

		// Token: 0x04000C1E RID: 3102
		private Label label3;

		// Token: 0x04000C1F RID: 3103
		private Label label2;

		// Token: 0x04000C20 RID: 3104
		public EditBox txtDiaChi;

		// Token: 0x04000C21 RID: 3105
		private Label label1;

		// Token: 0x04000C22 RID: 3106
		private Label lblDanToc;

		// Token: 0x04000C23 RID: 3107
		private Label lblNgheNghiep;

		// Token: 0x04000C24 RID: 3108
		public UIComboBox cboGioiTinh;

		// Token: 0x04000C25 RID: 3109
		public EditBox txtNgheNghiep;

		// Token: 0x04000C26 RID: 3110
		private Label lblGioiTinh;

		// Token: 0x04000C27 RID: 3111
		public EditBox txtNamSinh;

		// Token: 0x04000C28 RID: 3112
		private Label lblNgaySinh;

		// Token: 0x04000C29 RID: 3113
		private Label lblTenBn;

		// Token: 0x04000C2A RID: 3114
		public EditBox txtHoTen;

		// Token: 0x04000C2B RID: 3115
		private VBLine vbLine1;

		// Token: 0x04000C2C RID: 3116
		public UIButton cmdSearch;

		// Token: 0x04000C2D RID: 3117
		public EditBox txtDienThoai;

		// Token: 0x04000C2E RID: 3118
		public UICheckBox chkTuDen;

		// Token: 0x04000C2F RID: 3119
		public UICheckBox chkYTe;

		// Token: 0x04000C30 RID: 3120
		public EditBox txtMaBenhAn;

		// Token: 0x04000C31 RID: 3121
		public EditBox txtThongTinLienHe;

		// Token: 0x04000C32 RID: 3122
		public EditBox txtNoiLamViec;

		// Token: 0x04000C33 RID: 3123
		public UICheckBox chkNgoaiKieu;

		// Token: 0x04000C34 RID: 3124
		public EditBox txtDanToc;

		// Token: 0x04000C35 RID: 3125
		public EditBox txtThangSinh;

		// Token: 0x04000C36 RID: 3126
		public EditBox txtNgaySinh;

		// Token: 0x04000C37 RID: 3127
		private Label label14;
	}
}
