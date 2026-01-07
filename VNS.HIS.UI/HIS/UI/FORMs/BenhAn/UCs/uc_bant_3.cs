using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.BenhAn.UCs
{
	// Token: 0x02000061 RID: 97
	public class uc_bant_3 : UserControl
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x000E6CAF File Offset: 0x000E4EAF
		public uc_bant_3()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000E6CC8 File Offset: 0x000E4EC8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x000E6D00 File Offset: 0x000E4F00
		private void InitializeComponent()
		{
			this.txttsgdKhac = new EditBox();
			this.vbLine3 = new VBLine();
			this.label64 = new Label();
			this.chktsgdNhoiMauCoTim = new UICheckBox();
			this.chktsbTangHuyetAp = new UICheckBox();
			this.chktsbDTD = new UICheckBox();
			this.label39 = new Label();
			this.label38 = new Label();
			this.txttsbKhac = new EditBox();
			this.label37 = new Label();
			this.chktsbDeConLonHon4000 = new UICheckBox();
			this.txttsbHAmax = new EditBox();
			this.label36 = new Label();
			this.txttsbTangHuyetAp = new EditBox();
			this.label35 = new Label();
			this.txttsbNamTBMN = new EditBox();
			this.label34 = new Label();
			this.chktsbTBMN = new UICheckBox();
			this.txttsbNamNhoiMauCoTim = new EditBox();
			this.label33 = new Label();
			this.chktsbNhoiMauCoTim = new UICheckBox();
			this.chktsbChuaPhatHienBenh = new UICheckBox();
			this.label32 = new Label();
			this.label31 = new Label();
			this.chkhbKhac = new UICheckBox();
			this.chkhbGiamThiLuc = new UICheckBox();
			this.label29 = new Label();
			this.txthbSoLanDai = new EditBox();
			this.label30 = new Label();
			this.chkhbDai = new UICheckBox();
			this.label28 = new Label();
			this.txthbSoLanUongNuoc = new EditBox();
			this.txthbKgSau = new EditBox();
			this.label26 = new Label();
			this.txthbKgDau = new EditBox();
			this.chkhbKhat = new UICheckBox();
			this.chkhbGaySutCan = new UICheckBox();
			this.chkhbMetMoi = new UICheckBox();
			this.label25 = new Label();
			this.txthbThuocChongDong = new EditBox();
			this.label24 = new Label();
			this.txthbThuocRLLP = new EditBox();
			this.label23 = new Label();
			this.txthbThuocHaHA = new EditBox();
			this.label22 = new Label();
			this.txthbThuocHaDuongHuyet = new EditBox();
			this.label21 = new Label();
			this.txthbCachDungInsulin = new EditBox();
			this.label20 = new Label();
			this.txtLuongInsulin = new EditBox();
			this.chkhbTiemInsulin = new UICheckBox();
			this.label19 = new Label();
			this.chkhbKhongDeu = new UICheckBox();
			this.chkhbDeu = new UICheckBox();
			this.label18 = new Label();
			this.txtNoiChanDoanDTD = new EditBox();
			this.label17 = new Label();
			this.txtNamChanDoanDTD = new EditBox();
			this.label15 = new Label();
			this.label14 = new Label();
			base.SuspendLayout();
			this.txttsgdKhac.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txttsgdKhac.Location = new Point(872, 256);
			this.txttsgdKhac.Name = "txttsgdKhac";
			this.txttsgdKhac.Size = new Size(103, 22);
			this.txttsgdKhac.TabIndex = 32;
			this.txttsgdKhac.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.vbLine3._FontColor = Color.FromArgb(64, 64, 64);
			this.vbLine3.BackColor = Color.Transparent;
			this.vbLine3.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.vbLine3.FontText = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.vbLine3.ForeColor = Color.FromArgb(64, 64, 64);
			this.vbLine3.Location = new Point(4, 4);
			this.vbLine3.Margin = new Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new Size(971, 22);
			this.vbLine3.TabIndex = 645;
			this.vbLine3.TabStop = false;
			this.vbLine3.YourText = "III. HỎI BỆNH";
			this.label64.AutoSize = true;
			this.label64.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label64.Location = new Point(828, 258);
			this.label64.Name = "label64";
			this.label64.Size = new Size(38, 16);
			this.label64.TabIndex = 644;
			this.label64.Text = "Khác";
			this.chktsgdNhoiMauCoTim.CheckAlign = ContentAlignment.MiddleRight;
			this.chktsgdNhoiMauCoTim.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktsgdNhoiMauCoTim.Location = new Point(691, 255);
			this.chktsgdNhoiMauCoTim.Name = "chktsgdNhoiMauCoTim";
			this.chktsgdNhoiMauCoTim.RightToLeft = RightToLeft.Yes;
			this.chktsgdNhoiMauCoTim.Size = new Size(116, 23);
			this.chktsgdNhoiMauCoTim.TabIndex = 31;
			this.chktsgdNhoiMauCoTim.Text = "Nhồi máu cơ tim";
			this.chktsgdNhoiMauCoTim.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.chktsbTangHuyetAp.CheckAlign = ContentAlignment.MiddleRight;
			this.chktsbTangHuyetAp.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktsbTangHuyetAp.Location = new Point(572, 254);
			this.chktsbTangHuyetAp.Name = "chktsbTangHuyetAp";
			this.chktsbTangHuyetAp.RightToLeft = RightToLeft.Yes;
			this.chktsbTangHuyetAp.Size = new Size(116, 23);
			this.chktsbTangHuyetAp.TabIndex = 30;
			this.chktsbTangHuyetAp.Text = "Tăng huyết áp";
			this.chktsbTangHuyetAp.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.chktsbDTD.CheckAlign = ContentAlignment.MiddleRight;
			this.chktsbDTD.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktsbDTD.Location = new Point(415, 258);
			this.chktsbDTD.Name = "chktsbDTD";
			this.chktsbDTD.RightToLeft = RightToLeft.Yes;
			this.chktsbDTD.Size = new Size(53, 23);
			this.chktsbDTD.TabIndex = 29;
			this.chktsbDTD.Text = "ĐTĐ   ";
			this.chktsbDTD.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.label39.AutoSize = true;
			this.label39.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label39.Location = new Point(178, 263);
			this.label39.Name = "label39";
			this.label39.Size = new Size(178, 16);
			this.label39.TabIndex = 624;
			this.label39.Text = "Bố, mẹ, anh, chị, em ruột bị: ";
			this.label38.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label38.Location = new Point(14, 255);
			this.label38.Name = "label38";
			this.label38.Size = new Size(159, 29);
			this.label38.TabIndex = 643;
			this.label38.Text = "- Tiền Sử gia đình:";
			this.label38.TextAlign = ContentAlignment.MiddleRight;
			this.txttsbKhac.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txttsbKhac.Location = new Point(572, 229);
			this.txttsbKhac.Name = "txttsbKhac";
			this.txttsbKhac.Size = new Size(403, 22);
			this.txttsbKhac.TabIndex = 28;
			this.txttsbKhac.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label37.AutoSize = true;
			this.label37.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label37.Location = new Point(532, 232);
			this.label37.Name = "label37";
			this.label37.Size = new Size(38, 16);
			this.label37.TabIndex = 642;
			this.label37.Text = "Khác";
			this.chktsbDeConLonHon4000.CheckAlign = ContentAlignment.MiddleRight;
			this.chktsbDeConLonHon4000.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktsbDeConLonHon4000.Location = new Point(415, 229);
			this.chktsbDeConLonHon4000.Name = "chktsbDeConLonHon4000";
			this.chktsbDeConLonHon4000.RightToLeft = RightToLeft.Yes;
			this.chktsbDeConLonHon4000.Size = new Size(107, 23);
			this.chktsbDeConLonHon4000.TabIndex = 618;
			this.chktsbDeConLonHon4000.Text = "Đẻ con >4.000g";
			this.txttsbHAmax.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txttsbHAmax.Location = new Point(313, 229);
			this.txttsbHAmax.Name = "txttsbHAmax";
			this.txttsbHAmax.Size = new Size(69, 22);
			this.txttsbHAmax.TabIndex = 27;
			this.txttsbHAmax.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label36.AutoSize = true;
			this.label36.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label36.Location = new Point(247, 231);
			this.label36.Name = "label36";
			this.label36.Size = new Size(58, 16);
			this.label36.TabIndex = 641;
			this.label36.Text = "HA max:";
			this.txttsbTangHuyetAp.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txttsbTangHuyetAp.Location = new Point(181, 229);
			this.txttsbTangHuyetAp.Name = "txttsbTangHuyetAp";
			this.txttsbTangHuyetAp.Size = new Size(60, 22);
			this.txttsbTangHuyetAp.TabIndex = 26;
			this.txttsbTangHuyetAp.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label35.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label35.Location = new Point(13, 224);
			this.label35.Name = "label35";
			this.label35.Size = new Size(159, 29);
			this.label35.TabIndex = 640;
			this.label35.Text = "Chẩn đoán cao HA năm: ";
			this.label35.TextAlign = ContentAlignment.MiddleRight;
			this.txttsbNamTBMN.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txttsbNamTBMN.Location = new Point(872, 199);
			this.txttsbNamTBMN.Name = "txttsbNamTBMN";
			this.txttsbNamTBMN.Size = new Size(103, 22);
			this.txttsbNamTBMN.TabIndex = 25;
			this.txttsbNamTBMN.Visible = false;
			this.label34.AutoSize = true;
			this.label34.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label34.Location = new Point(831, 201);
			this.label34.Name = "label34";
			this.label34.Size = new Size(35, 16);
			this.label34.TabIndex = 639;
			this.label34.Text = "Năm";
			this.chktsbTBMN.CheckAlign = ContentAlignment.MiddleRight;
			this.chktsbTBMN.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktsbTBMN.Location = new Point(708, 201);
			this.chktsbTBMN.Name = "chktsbTBMN";
			this.chktsbTBMN.RightToLeft = RightToLeft.Yes;
			this.chktsbTBMN.Size = new Size(89, 23);
			this.chktsbTBMN.TabIndex = 24;
			this.chktsbTBMN.Text = "TBMN";
			this.chktsbTBMN.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.txttsbNamNhoiMauCoTim.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txttsbNamNhoiMauCoTim.Location = new Point(572, 201);
			this.txttsbNamNhoiMauCoTim.Name = "txttsbNamNhoiMauCoTim";
			this.txttsbNamNhoiMauCoTim.Size = new Size(103, 22);
			this.txttsbNamNhoiMauCoTim.TabIndex = 23;
			this.txttsbNamNhoiMauCoTim.Visible = false;
			this.label33.AutoSize = true;
			this.label33.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label33.Location = new Point(532, 204);
			this.label33.Name = "label33";
			this.label33.Size = new Size(35, 16);
			this.label33.TabIndex = 638;
			this.label33.Text = "Năm";
			this.chktsbNhoiMauCoTim.CheckAlign = ContentAlignment.MiddleRight;
			this.chktsbNhoiMauCoTim.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktsbNhoiMauCoTim.Location = new Point(415, 201);
			this.chktsbNhoiMauCoTim.Name = "chktsbNhoiMauCoTim";
			this.chktsbNhoiMauCoTim.RightToLeft = RightToLeft.Yes;
			this.chktsbNhoiMauCoTim.Size = new Size(114, 23);
			this.chktsbNhoiMauCoTim.TabIndex = 22;
			this.chktsbNhoiMauCoTim.Text = "Nhồi máu cơ tim";
			this.chktsbNhoiMauCoTim.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.chktsbChuaPhatHienBenh.CheckAlign = ContentAlignment.MiddleRight;
			this.chktsbChuaPhatHienBenh.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktsbChuaPhatHienBenh.Location = new Point(181, 201);
			this.chktsbChuaPhatHienBenh.Name = "chktsbChuaPhatHienBenh";
			this.chktsbChuaPhatHienBenh.RightToLeft = RightToLeft.Yes;
			this.chktsbChuaPhatHienBenh.Size = new Size(201, 23);
			this.chktsbChuaPhatHienBenh.TabIndex = 21;
			this.chktsbChuaPhatHienBenh.Text = "Chưa phát hiện bệnh gì khác";
			this.chktsbChuaPhatHienBenh.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.label32.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label32.Location = new Point(14, 196);
			this.label32.Name = "label32";
			this.label32.Size = new Size(159, 29);
			this.label32.TabIndex = 637;
			this.label32.Text = "- Bản Thân: ";
			this.label32.TextAlign = ContentAlignment.MiddleRight;
			this.label31.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label31.Location = new Point(14, 175);
			this.label31.Name = "label31";
			this.label31.Size = new Size(159, 23);
			this.label31.TabIndex = 636;
			this.label31.Text = "2. Tiền sử bệnh:";
			this.label31.TextAlign = ContentAlignment.MiddleRight;
			this.chkhbKhac.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbKhac.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbKhac.Location = new Point(922, 145);
			this.chkhbKhac.Name = "chkhbKhac";
			this.chkhbKhac.RightToLeft = RightToLeft.Yes;
			this.chkhbKhac.Size = new Size(53, 23);
			this.chkhbKhac.TabIndex = 20;
			this.chkhbKhac.Text = "Khác";
			this.chkhbKhac.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.chkhbGiamThiLuc.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbGiamThiLuc.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbGiamThiLuc.Location = new Point(820, 145);
			this.chkhbGiamThiLuc.Name = "chkhbGiamThiLuc";
			this.chkhbGiamThiLuc.RightToLeft = RightToLeft.Yes;
			this.chkhbGiamThiLuc.Size = new Size(96, 23);
			this.chkhbGiamThiLuc.TabIndex = 19;
			this.chkhbGiamThiLuc.Text = "Giảm thị lực";
			this.chkhbGiamThiLuc.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.label29.AutoSize = true;
			this.label29.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label29.Location = new Point(771, 149);
			this.label29.Name = "label29";
			this.label29.Size = new Size(47, 16);
			this.label29.TabIndex = 635;
			this.label29.Text = "1/ngày";
			this.txthbSoLanDai.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbSoLanDai.Location = new Point(738, 146);
			this.txthbSoLanDai.Name = "txthbSoLanDai";
			this.txthbSoLanDai.Size = new Size(33, 22);
			this.txthbSoLanDai.TabIndex = 18;
			this.txthbSoLanDai.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txthbSoLanDai.Visible = false;
			this.label30.AutoSize = true;
			this.label30.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label30.Location = new Point(735, 148);
			this.label30.Name = "label30";
			this.label30.Size = new Size(0, 16);
			this.label30.TabIndex = 634;
			this.chkhbDai.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbDai.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbDai.Location = new Point(662, 145);
			this.chkhbDai.Name = "chkhbDai";
			this.chkhbDai.RightToLeft = RightToLeft.Yes;
			this.chkhbDai.Size = new Size(73, 23);
			this.chkhbDai.TabIndex = 17;
			this.chkhbDai.Text = "Đái Nhiều";
			this.chkhbDai.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.label28.AutoSize = true;
			this.label28.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label28.Location = new Point(609, 149);
			this.label28.Name = "label28";
			this.label28.Size = new Size(47, 16);
			this.label28.TabIndex = 633;
			this.label28.Text = "1/ngày";
			this.txthbSoLanUongNuoc.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbSoLanUongNuoc.Location = new Point(572, 145);
			this.txthbSoLanUongNuoc.Name = "txthbSoLanUongNuoc";
			this.txthbSoLanUongNuoc.Size = new Size(36, 22);
			this.txthbSoLanUongNuoc.TabIndex = 16;
			this.txthbSoLanUongNuoc.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txthbSoLanUongNuoc.Visible = false;
			this.txthbKgSau.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbKgSau.Location = new Point(412, 145);
			this.txthbKgSau.Name = "txthbKgSau";
			this.txthbKgSau.Size = new Size(30, 22);
			this.txthbKgSau.TabIndex = 14;
			this.txthbKgSau.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txthbKgSau.Visible = false;
			this.label26.AutoSize = true;
			this.label26.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label26.Location = new Point(384, 148);
			this.label26.Name = "label26";
			this.label26.Size = new Size(28, 16);
			this.label26.TabIndex = 632;
			this.label26.Text = "Kg/";
			this.txthbKgDau.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbKgDau.Location = new Point(349, 144);
			this.txthbKgDau.Name = "txthbKgDau";
			this.txthbKgDau.Size = new Size(33, 22);
			this.txthbKgDau.TabIndex = 13;
			this.txthbKgDau.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txthbKgDau.Visible = false;
			this.chkhbKhat.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbKhat.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbKhat.Location = new Point(453, 145);
			this.chkhbKhat.Name = "chkhbKhat";
			this.chkhbKhat.RightToLeft = RightToLeft.Yes;
			this.chkhbKhat.Size = new Size(115, 23);
			this.chkhbKhat.TabIndex = 15;
			this.chkhbKhat.Text = "Khát nhiều Uống";
			this.chkhbKhat.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.chkhbGaySutCan.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbGaySutCan.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbGaySutCan.Location = new Point(260, 145);
			this.chkhbGaySutCan.Name = "chkhbGaySutCan";
			this.chkhbGaySutCan.RightToLeft = RightToLeft.Yes;
			this.chkhbGaySutCan.Size = new Size(86, 23);
			this.chkhbGaySutCan.TabIndex = 12;
			this.chkhbGaySutCan.Text = "Gày sút cân";
			this.chkhbGaySutCan.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.chkhbMetMoi.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbMetMoi.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbMetMoi.Location = new Point(182, 145);
			this.chkhbMetMoi.Name = "chkhbMetMoi";
			this.chkhbMetMoi.RightToLeft = RightToLeft.Yes;
			this.chkhbMetMoi.Size = new Size(72, 23);
			this.chkhbMetMoi.TabIndex = 11;
			this.chkhbMetMoi.Text = "Mệt Mỏi";
			this.chkhbMetMoi.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.label25.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label25.Location = new Point(13, 141);
			this.label25.Name = "label25";
			this.label25.Size = new Size(159, 29);
			this.label25.TabIndex = 631;
			this.label25.Text = "Hiện Tại: ";
			this.label25.TextAlign = ContentAlignment.MiddleRight;
			this.txthbThuocChongDong.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbThuocChongDong.Location = new Point(872, 114);
			this.txthbThuocChongDong.Name = "txthbThuocChongDong";
			this.txthbThuocChongDong.Size = new Size(103, 22);
			this.txthbThuocChongDong.TabIndex = 10;
			this.label24.AutoSize = true;
			this.label24.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label24.Location = new Point(748, 118);
			this.label24.Name = "label24";
			this.label24.Size = new Size(118, 16);
			this.label24.TabIndex = 600;
			this.label24.Text = "Thuốc chống đông:";
			this.txthbThuocRLLP.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbThuocRLLP.Location = new Point(572, 114);
			this.txthbThuocRLLP.Name = "txthbThuocRLLP";
			this.txthbThuocRLLP.Size = new Size(103, 22);
			this.txthbThuocRLLP.TabIndex = 9;
			this.label23.AutoSize = true;
			this.label23.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label23.Location = new Point(411, 117);
			this.label23.Name = "label23";
			this.label23.Size = new Size(155, 16);
			this.label23.TabIndex = 598;
			this.label23.Text = "Thuốc điều trị RLLP máu:";
			this.txthbThuocHaHA.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbThuocHaHA.Location = new Point(182, 114);
			this.txthbThuocHaHA.Name = "txthbThuocHaHA";
			this.txthbThuocHaHA.Size = new Size(200, 22);
			this.txthbThuocHaHA.TabIndex = 8;
			this.label22.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label22.Location = new Point(14, 114);
			this.label22.Name = "label22";
			this.label22.Size = new Size(159, 23);
			this.label22.TabIndex = 630;
			this.label22.Text = "Thuốc hạ HA:";
			this.label22.TextAlign = ContentAlignment.MiddleRight;
			this.txthbThuocHaDuongHuyet.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbThuocHaDuongHuyet.Location = new Point(182, 88);
			this.txthbThuocHaDuongHuyet.Name = "txthbThuocHaDuongHuyet";
			this.txthbThuocHaDuongHuyet.Size = new Size(793, 22);
			this.txthbThuocHaDuongHuyet.TabIndex = 7;
			this.label21.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label21.Location = new Point(14, 89);
			this.label21.Name = "label21";
			this.label21.Size = new Size(159, 23);
			this.label21.TabIndex = 629;
			this.label21.Text = "Thuốc uống hạ đường huyết:";
			this.label21.TextAlign = ContentAlignment.MiddleRight;
			this.txthbCachDungInsulin.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txthbCachDungInsulin.Location = new Point(872, 62);
			this.txthbCachDungInsulin.Name = "txthbCachDungInsulin";
			this.txthbCachDungInsulin.Size = new Size(103, 22);
			this.txthbCachDungInsulin.TabIndex = 6;
			this.txthbCachDungInsulin.Visible = false;
			this.label20.AutoSize = true;
			this.label20.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label20.Location = new Point(814, 65);
			this.label20.Name = "label20";
			this.label20.Size = new Size(52, 16);
			this.label20.TabIndex = 628;
			this.label20.Text = "UI/ngày";
			this.txtLuongInsulin.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtLuongInsulin.Location = new Point(670, 63);
			this.txtLuongInsulin.Name = "txtLuongInsulin";
			this.txtLuongInsulin.Size = new Size(101, 22);
			this.txtLuongInsulin.TabIndex = 5;
			this.txtLuongInsulin.Visible = false;
			this.chkhbTiemInsulin.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbTiemInsulin.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbTiemInsulin.Location = new Point(572, 62);
			this.chkhbTiemInsulin.Name = "chkhbTiemInsulin";
			this.chkhbTiemInsulin.RightToLeft = RightToLeft.Yes;
			this.chkhbTiemInsulin.Size = new Size(92, 23);
			this.chkhbTiemInsulin.TabIndex = 4;
			this.chkhbTiemInsulin.Text = "Tiêm Insulin";
			this.label19.AutoSize = true;
			this.label19.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label19.Location = new Point(390, 67);
			this.label19.Name = "label19";
			this.label19.Size = new Size(168, 16);
			this.label19.TabIndex = 627;
			this.label19.Text = "Các Thuốc đang điều trị: ";
			this.chkhbKhongDeu.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbKhongDeu.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbKhongDeu.Location = new Point(272, 64);
			this.chkhbKhongDeu.Name = "chkhbKhongDeu";
			this.chkhbKhongDeu.RightToLeft = RightToLeft.Yes;
			this.chkhbKhongDeu.Size = new Size(88, 23);
			this.chkhbKhongDeu.TabIndex = 3;
			this.chkhbKhongDeu.Text = "Không đều";
			this.chkhbDeu.CheckAlign = ContentAlignment.MiddleRight;
			this.chkhbDeu.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkhbDeu.Location = new Point(181, 64);
			this.chkhbDeu.Name = "chkhbDeu";
			this.chkhbDeu.RightToLeft = RightToLeft.Yes;
			this.chkhbDeu.Size = new Size(73, 23);
			this.chkhbDeu.TabIndex = 2;
			this.chkhbDeu.Text = "Đều";
			this.chkhbDeu.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
			this.label18.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label18.Location = new Point(14, 62);
			this.label18.Name = "label18";
			this.label18.Size = new Size(159, 23);
			this.label18.TabIndex = 626;
			this.label18.Text = "Điều trị:";
			this.label18.TextAlign = ContentAlignment.MiddleRight;
			this.txtNoiChanDoanDTD.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNoiChanDoanDTD.Location = new Point(572, 37);
			this.txtNoiChanDoanDTD.Name = "txtNoiChanDoanDTD";
			this.txtNoiChanDoanDTD.Size = new Size(403, 22);
			this.txtNoiChanDoanDTD.TabIndex = 1;
			this.label17.AutoSize = true;
			this.label17.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label17.Location = new Point(446, 40);
			this.label17.Name = "label17";
			this.label17.Size = new Size(97, 16);
			this.label17.TabIndex = 625;
			this.label17.Text = "Nơi chẩn đoán:";
			this.txtNamChanDoanDTD.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNamChanDoanDTD.ImageVerticalAlignment = Janus.Windows.GridEX.ImageVerticalAlignment.Near;
			this.txtNamChanDoanDTD.Location = new Point(379, 37);
			this.txtNamChanDoanDTD.Name = "txtNamChanDoanDTD";
			this.txtNamChanDoanDTD.Size = new Size(63, 22);
			this.txtNamChanDoanDTD.TabIndex = 0;
			this.label15.AutoSize = true;
			this.label15.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label15.Location = new Point(180, 40);
			this.label15.Name = "label15";
			this.label15.Size = new Size(181, 16);
			this.label15.TabIndex = 588;
			this.label15.Text = "Chẩn đoán bệnh ĐTĐ từ năm:";
			this.label14.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label14.Location = new Point(14, 35);
			this.label14.Name = "label14";
			this.label14.Size = new Size(159, 23);
			this.label14.TabIndex = 623;
			this.label14.Text = "1. Quá trình bệnh lý: ";
			this.label14.TextAlign = ContentAlignment.MiddleRight;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.txttsgdKhac);
			base.Controls.Add(this.vbLine3);
			base.Controls.Add(this.label64);
			base.Controls.Add(this.chktsgdNhoiMauCoTim);
			base.Controls.Add(this.chktsbTangHuyetAp);
			base.Controls.Add(this.chktsbDTD);
			base.Controls.Add(this.label39);
			base.Controls.Add(this.label38);
			base.Controls.Add(this.txttsbKhac);
			base.Controls.Add(this.label37);
			base.Controls.Add(this.chktsbDeConLonHon4000);
			base.Controls.Add(this.txttsbHAmax);
			base.Controls.Add(this.label36);
			base.Controls.Add(this.txttsbTangHuyetAp);
			base.Controls.Add(this.label35);
			base.Controls.Add(this.txttsbNamTBMN);
			base.Controls.Add(this.label34);
			base.Controls.Add(this.chktsbTBMN);
			base.Controls.Add(this.txttsbNamNhoiMauCoTim);
			base.Controls.Add(this.label33);
			base.Controls.Add(this.chktsbNhoiMauCoTim);
			base.Controls.Add(this.chktsbChuaPhatHienBenh);
			base.Controls.Add(this.label32);
			base.Controls.Add(this.label31);
			base.Controls.Add(this.chkhbKhac);
			base.Controls.Add(this.chkhbGiamThiLuc);
			base.Controls.Add(this.label29);
			base.Controls.Add(this.txthbSoLanDai);
			base.Controls.Add(this.label30);
			base.Controls.Add(this.chkhbDai);
			base.Controls.Add(this.label28);
			base.Controls.Add(this.txthbSoLanUongNuoc);
			base.Controls.Add(this.txthbKgSau);
			base.Controls.Add(this.label26);
			base.Controls.Add(this.txthbKgDau);
			base.Controls.Add(this.chkhbKhat);
			base.Controls.Add(this.chkhbGaySutCan);
			base.Controls.Add(this.chkhbMetMoi);
			base.Controls.Add(this.label25);
			base.Controls.Add(this.txthbThuocChongDong);
			base.Controls.Add(this.label24);
			base.Controls.Add(this.txthbThuocRLLP);
			base.Controls.Add(this.label23);
			base.Controls.Add(this.txthbThuocHaHA);
			base.Controls.Add(this.label22);
			base.Controls.Add(this.txthbThuocHaDuongHuyet);
			base.Controls.Add(this.label21);
			base.Controls.Add(this.txthbCachDungInsulin);
			base.Controls.Add(this.label20);
			base.Controls.Add(this.txtLuongInsulin);
			base.Controls.Add(this.chkhbTiemInsulin);
			base.Controls.Add(this.label19);
			base.Controls.Add(this.chkhbKhongDeu);
			base.Controls.Add(this.chkhbDeu);
			base.Controls.Add(this.label18);
			base.Controls.Add(this.txtNoiChanDoanDTD);
			base.Controls.Add(this.label17);
			base.Controls.Add(this.txtNamChanDoanDTD);
			base.Controls.Add(this.label15);
			base.Controls.Add(this.label14);
			base.Name = "uc_bant_3";
			base.Size = new Size(990, 297);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000C3F RID: 3135
		private IContainer components = null;

		// Token: 0x04000C40 RID: 3136
		public EditBox txttsgdKhac;

		// Token: 0x04000C41 RID: 3137
		private VBLine vbLine3;

		// Token: 0x04000C42 RID: 3138
		private Label label64;

		// Token: 0x04000C43 RID: 3139
		public UICheckBox chktsgdNhoiMauCoTim;

		// Token: 0x04000C44 RID: 3140
		public UICheckBox chktsbTangHuyetAp;

		// Token: 0x04000C45 RID: 3141
		public UICheckBox chktsbDTD;

		// Token: 0x04000C46 RID: 3142
		private Label label39;

		// Token: 0x04000C47 RID: 3143
		private Label label38;

		// Token: 0x04000C48 RID: 3144
		public EditBox txttsbKhac;

		// Token: 0x04000C49 RID: 3145
		private Label label37;

		// Token: 0x04000C4A RID: 3146
		public UICheckBox chktsbDeConLonHon4000;

		// Token: 0x04000C4B RID: 3147
		public EditBox txttsbHAmax;

		// Token: 0x04000C4C RID: 3148
		private Label label36;

		// Token: 0x04000C4D RID: 3149
		public EditBox txttsbTangHuyetAp;

		// Token: 0x04000C4E RID: 3150
		private Label label35;

		// Token: 0x04000C4F RID: 3151
		public EditBox txttsbNamTBMN;

		// Token: 0x04000C50 RID: 3152
		private Label label34;

		// Token: 0x04000C51 RID: 3153
		public UICheckBox chktsbTBMN;

		// Token: 0x04000C52 RID: 3154
		public EditBox txttsbNamNhoiMauCoTim;

		// Token: 0x04000C53 RID: 3155
		private Label label33;

		// Token: 0x04000C54 RID: 3156
		public UICheckBox chktsbNhoiMauCoTim;

		// Token: 0x04000C55 RID: 3157
		public UICheckBox chktsbChuaPhatHienBenh;

		// Token: 0x04000C56 RID: 3158
		private Label label32;

		// Token: 0x04000C57 RID: 3159
		private Label label31;

		// Token: 0x04000C58 RID: 3160
		public UICheckBox chkhbKhac;

		// Token: 0x04000C59 RID: 3161
		public UICheckBox chkhbGiamThiLuc;

		// Token: 0x04000C5A RID: 3162
		private Label label29;

		// Token: 0x04000C5B RID: 3163
		public EditBox txthbSoLanDai;

		// Token: 0x04000C5C RID: 3164
		private Label label30;

		// Token: 0x04000C5D RID: 3165
		public UICheckBox chkhbDai;

		// Token: 0x04000C5E RID: 3166
		private Label label28;

		// Token: 0x04000C5F RID: 3167
		public EditBox txthbSoLanUongNuoc;

		// Token: 0x04000C60 RID: 3168
		public EditBox txthbKgSau;

		// Token: 0x04000C61 RID: 3169
		private Label label26;

		// Token: 0x04000C62 RID: 3170
		public EditBox txthbKgDau;

		// Token: 0x04000C63 RID: 3171
		public UICheckBox chkhbKhat;

		// Token: 0x04000C64 RID: 3172
		public UICheckBox chkhbGaySutCan;

		// Token: 0x04000C65 RID: 3173
		public UICheckBox chkhbMetMoi;

		// Token: 0x04000C66 RID: 3174
		private Label label25;

		// Token: 0x04000C67 RID: 3175
		public EditBox txthbThuocChongDong;

		// Token: 0x04000C68 RID: 3176
		private Label label24;

		// Token: 0x04000C69 RID: 3177
		public EditBox txthbThuocRLLP;

		// Token: 0x04000C6A RID: 3178
		private Label label23;

		// Token: 0x04000C6B RID: 3179
		public EditBox txthbThuocHaHA;

		// Token: 0x04000C6C RID: 3180
		private Label label22;

		// Token: 0x04000C6D RID: 3181
		public EditBox txthbThuocHaDuongHuyet;

		// Token: 0x04000C6E RID: 3182
		private Label label21;

		// Token: 0x04000C6F RID: 3183
		public EditBox txthbCachDungInsulin;

		// Token: 0x04000C70 RID: 3184
		private Label label20;

		// Token: 0x04000C71 RID: 3185
		public EditBox txtLuongInsulin;

		// Token: 0x04000C72 RID: 3186
		public UICheckBox chkhbTiemInsulin;

		// Token: 0x04000C73 RID: 3187
		private Label label19;

		// Token: 0x04000C74 RID: 3188
		public UICheckBox chkhbKhongDeu;

		// Token: 0x04000C75 RID: 3189
		public UICheckBox chkhbDeu;

		// Token: 0x04000C76 RID: 3190
		private Label label18;

		// Token: 0x04000C77 RID: 3191
		public EditBox txtNoiChanDoanDTD;

		// Token: 0x04000C78 RID: 3192
		private Label label17;

		// Token: 0x04000C79 RID: 3193
		public EditBox txtNamChanDoanDTD;

		// Token: 0x04000C7A RID: 3194
		private Label label15;

		// Token: 0x04000C7B RID: 3195
		private Label label14;
	}
}
