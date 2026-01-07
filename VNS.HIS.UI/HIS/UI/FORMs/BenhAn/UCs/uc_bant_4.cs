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
	// Token: 0x02000062 RID: 98
	public class uc_bant_4 : UserControl
	{
		// Token: 0x0600069C RID: 1692 RVA: 0x000E957D File Offset: 0x000E777D
		public uc_bant_4()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000E9598 File Offset: 0x000E7798
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000E95D0 File Offset: 0x000E77D0
		private void InitializeComponent()
		{
			this.vbLine4 = new VBLine();
			this.label66 = new Label();
			this.uiGroupBox3 = new UIGroupBox();
			this.txtBMI = new EditBox();
			this.txtChieuCao = new EditBox();
			this.txtCanNang = new EditBox();
			this.txtNhipTho = new EditBox();
			this.label83 = new Label();
			this.txtHuyetApDen = new EditBox();
			this.txtHuyetApTu = new EditBox();
			this.txtNhietDo = new EditBox();
			this.label82 = new Label();
			this.label81 = new Label();
			this.label80 = new Label();
			this.label79 = new Label();
			this.label78 = new Label();
			this.label77 = new Label();
			this.label76 = new Label();
			this.txtMach = new EditBox();
			this.label75 = new Label();
			this.label74 = new Label();
			this.label73 = new Label();
			this.label72 = new Label();
			this.label71 = new Label();
			this.label70 = new Label();
			this.label69 = new Label();
			this.label65 = new Label();
			this.TXTKBDaXuLy = new EditBox();
			this.TXTKBChanDoanBD = new EditBox();
			this.label63 = new Label();
			this.label62 = new Label();
			this.label61 = new Label();
			this.label60 = new Label();
			this.txtkbKhac1 = new EditBox();
			this.label59 = new Label();
			this.txtkbRangHamMat = new EditBox();
			this.label58 = new Label();
			this.txtkbMatTrai = new EditBox();
			this.label57 = new Label();
			this.txtkbMatPhai = new EditBox();
			this.label56 = new Label();
			this.txtkbChanTraiKhac = new EditBox();
			this.label55 = new Label();
			this.txtkbChanPhaiKhac = new EditBox();
			this.label54 = new Label();
			this.chkkbChanTraiTang = new UICheckBox();
			this.chkkbChanPhaiTang = new UICheckBox();
			this.chkkbChanTraiBinhThuong = new UICheckBox();
			this.chkkbChanPhaiBinhThuong = new UICheckBox();
			this.chkkbChanTraiPXGXGiam = new UICheckBox();
			this.chkkbChanPhaiPXGXGiam = new UICheckBox();
			this.label53 = new Label();
			this.label52 = new Label();
			this.label51 = new Label();
			this.txtkbBung = new EditBox();
			this.label50 = new Label();
			this.txtkbHoHap = new EditBox();
			this.label49 = new Label();
			this.txtkbTiengTim = new EditBox();
			this.label48 = new Label();
			this.chkkbNhipTimKhong = new UICheckBox();
			this.chkkbNhipTimDeu = new UICheckBox();
			this.label47 = new Label();
			this.txtkbNhipTim = new EditBox();
			this.label46 = new Label();
			this.label45 = new Label();
			this.txtkbKhac = new EditBox();
			this.label44 = new Label();
			this.chkkbPhuKhong = new UICheckBox();
			this.chkkbPhuCo = new UICheckBox();
			this.label43 = new Label();
			this.chkkbXuatHuyetDuoiDaKhong = new UICheckBox();
			this.chkkbXuatHuetDuoiDaCo = new UICheckBox();
			this.label42 = new Label();
			this.chkkbMatNuocKhong = new UICheckBox();
			this.chkkbMatNuocCo = new UICheckBox();
			this.label41 = new Label();
			this.label40 = new Label();
			this.txtBenhPhu = new EditBox();
			this.txtBenhChinh = new EditBox();
			this.label92 = new Label();
			this.label91 = new Label();
			this.label90 = new Label();
			this.label86 = new Label();
			this.label85 = new Label();
			this.label84 = new Label();
			this.label89 = new Label();
			this.label88 = new Label();
			this.dtDieuTriNgoaiTruDen = new CalendarCombo();
			this.label68 = new Label();
			this.dtDieuTriNgoaiTruTu = new CalendarCombo();
			this.label67 = new Label();
			this.txtkbTomTatKQCLSC = new EditBox();
			this.txtkbChanDoanRaVien = new EditBox();
			this.txtkbMa = new EditBox();
			this.txtQuaTrinhBenhLy = new EditBox();
			this.txtTomTatCLS = new EditBox();
			this.txtPPDT = new EditBox();
			this.txtTrangThaiRaVien = new EditBox();
			this.txtHuongTiepTheo = new EditBox();
			((ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			base.SuspendLayout();
			this.vbLine4._FontColor = Color.FromArgb(64, 64, 64);
			this.vbLine4.BackColor = Color.Transparent;
			this.vbLine4.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.vbLine4.FontText = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.vbLine4.ForeColor = Color.FromArgb(64, 64, 64);
			this.vbLine4.Location = new Point(4, 4);
			this.vbLine4.Margin = new Padding(4);
			this.vbLine4.Name = "vbLine4";
			this.vbLine4.Size = new Size(971, 22);
			this.vbLine4.TabIndex = 644;
			this.vbLine4.YourText = "IV. KHÁM BỆNH";
			this.label66.AutoSize = true;
			this.label66.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label66.Location = new Point(594, 378);
			this.label66.Name = "label66";
			this.label66.Size = new Size(31, 16);
			this.label66.TabIndex = 642;
			this.label66.Text = "Mã:";
			this.uiGroupBox3.Controls.Add(this.txtBMI);
			this.uiGroupBox3.Controls.Add(this.txtChieuCao);
			this.uiGroupBox3.Controls.Add(this.txtCanNang);
			this.uiGroupBox3.Controls.Add(this.txtNhipTho);
			this.uiGroupBox3.Controls.Add(this.label83);
			this.uiGroupBox3.Controls.Add(this.txtHuyetApDen);
			this.uiGroupBox3.Controls.Add(this.txtHuyetApTu);
			this.uiGroupBox3.Controls.Add(this.txtNhietDo);
			this.uiGroupBox3.Controls.Add(this.label82);
			this.uiGroupBox3.Controls.Add(this.label81);
			this.uiGroupBox3.Controls.Add(this.label80);
			this.uiGroupBox3.Controls.Add(this.label79);
			this.uiGroupBox3.Controls.Add(this.label78);
			this.uiGroupBox3.Controls.Add(this.label77);
			this.uiGroupBox3.Controls.Add(this.label76);
			this.uiGroupBox3.Controls.Add(this.txtMach);
			this.uiGroupBox3.Controls.Add(this.label75);
			this.uiGroupBox3.Controls.Add(this.label74);
			this.uiGroupBox3.Controls.Add(this.label73);
			this.uiGroupBox3.Controls.Add(this.label72);
			this.uiGroupBox3.Controls.Add(this.label71);
			this.uiGroupBox3.Controls.Add(this.label70);
			this.uiGroupBox3.Controls.Add(this.label69);
			this.uiGroupBox3.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.uiGroupBox3.Location = new Point(738, 96);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new Size(237, 220);
			this.uiGroupBox3.TabIndex = 26;
			this.txtBMI.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtBMI.Location = new Point(75, 188);
			this.txtBMI.Name = "txtBMI";
			this.txtBMI.Size = new Size(97, 22);
			this.txtBMI.TabIndex = 33;
			this.txtBMI.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txtChieuCao.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtChieuCao.Location = new Point(75, 164);
			this.txtChieuCao.Name = "txtChieuCao";
			this.txtChieuCao.Size = new Size(97, 22);
			this.txtChieuCao.TabIndex = 32;
			this.txtChieuCao.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txtCanNang.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtCanNang.Location = new Point(75, 139);
			this.txtCanNang.Name = "txtCanNang";
			this.txtCanNang.Size = new Size(97, 22);
			this.txtCanNang.TabIndex = 31;
			this.txtCanNang.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNhipTho.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNhipTho.Location = new Point(75, 113);
			this.txtNhipTho.Name = "txtNhipTho";
			this.txtNhipTho.Size = new Size(97, 22);
			this.txtNhipTho.TabIndex = 30;
			this.txtNhipTho.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label83.AutoSize = true;
			this.label83.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label83.Location = new Point(120, 87);
			this.label83.Name = "label83";
			this.label83.Size = new Size(12, 16);
			this.label83.TabIndex = 578;
			this.label83.Text = "/";
			this.txtHuyetApDen.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtHuyetApDen.Location = new Point(137, 84);
			this.txtHuyetApDen.Name = "txtHuyetApDen";
			this.txtHuyetApDen.Size = new Size(35, 22);
			this.txtHuyetApDen.TabIndex = 29;
			this.txtHuyetApDen.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txtHuyetApTu.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtHuyetApTu.Location = new Point(75, 84);
			this.txtHuyetApTu.Name = "txtHuyetApTu";
			this.txtHuyetApTu.Size = new Size(41, 22);
			this.txtHuyetApTu.TabIndex = 28;
			this.txtHuyetApTu.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.txtNhietDo.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNhietDo.Location = new Point(75, 56);
			this.txtNhietDo.Name = "txtNhietDo";
			this.txtNhietDo.Size = new Size(97, 22);
			this.txtNhietDo.TabIndex = 27;
			this.txtNhietDo.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label82.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label82.Location = new Point(175, 192);
			this.label82.Name = "label82";
			this.label82.Size = new Size(52, 16);
			this.label82.TabIndex = 574;
			this.label82.Text = "vòng eo";
			this.label82.TextAlign = ContentAlignment.MiddleLeft;
			this.label81.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label81.Location = new Point(175, 165);
			this.label81.Name = "label81";
			this.label81.Size = new Size(52, 16);
			this.label81.TabIndex = 573;
			this.label81.Text = "cm";
			this.label81.TextAlign = ContentAlignment.MiddleLeft;
			this.label80.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label80.Location = new Point(175, 140);
			this.label80.Name = "label80";
			this.label80.Size = new Size(52, 16);
			this.label80.TabIndex = 572;
			this.label80.Text = "Kg";
			this.label80.TextAlign = ContentAlignment.MiddleLeft;
			this.label79.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label79.Location = new Point(175, 115);
			this.label79.Name = "label79";
			this.label79.Size = new Size(59, 16);
			this.label79.TabIndex = 571;
			this.label79.Text = "lần/phút";
			this.label79.TextAlign = ContentAlignment.MiddleLeft;
			this.label78.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label78.Location = new Point(175, 86);
			this.label78.Name = "label78";
			this.label78.Size = new Size(52, 16);
			this.label78.TabIndex = 570;
			this.label78.Text = "mmHg";
			this.label78.TextAlign = ContentAlignment.MiddleLeft;
			this.label77.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label77.Location = new Point(175, 57);
			this.label77.Name = "label77";
			this.label77.Size = new Size(52, 16);
			this.label77.TabIndex = 569;
			this.label77.Text = "Độ C";
			this.label77.TextAlign = ContentAlignment.MiddleLeft;
			this.label76.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label76.Location = new Point(175, 22);
			this.label76.Name = "label76";
			this.label76.Size = new Size(59, 16);
			this.label76.TabIndex = 568;
			this.label76.Text = "lần/phút";
			this.label76.TextAlign = ContentAlignment.MiddleLeft;
			this.txtMach.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtMach.Location = new Point(75, 21);
			this.txtMach.Name = "txtMach";
			this.txtMach.Size = new Size(97, 22);
			this.txtMach.TabIndex = 26;
			this.txtMach.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label75.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label75.Location = new Point(5, 192);
			this.label75.Name = "label75";
			this.label75.Size = new Size(67, 16);
			this.label75.TabIndex = 567;
			this.label75.Text = "BMI:";
			this.label75.TextAlign = ContentAlignment.MiddleRight;
			this.label74.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label74.Location = new Point(5, 165);
			this.label74.Name = "label74";
			this.label74.Size = new Size(67, 16);
			this.label74.TabIndex = 566;
			this.label74.Text = "Chiều cao:";
			this.label74.TextAlign = ContentAlignment.MiddleRight;
			this.label73.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label73.Location = new Point(5, 140);
			this.label73.Name = "label73";
			this.label73.Size = new Size(67, 16);
			this.label73.TabIndex = 565;
			this.label73.Text = "Cân nặng:";
			this.label73.TextAlign = ContentAlignment.MiddleRight;
			this.label72.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label72.Location = new Point(5, 114);
			this.label72.Name = "label72";
			this.label72.Size = new Size(67, 16);
			this.label72.TabIndex = 564;
			this.label72.Text = "Nhịp thở: ";
			this.label72.TextAlign = ContentAlignment.MiddleRight;
			this.label71.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label71.Location = new Point(5, 87);
			this.label71.Name = "label71";
			this.label71.Size = new Size(67, 16);
			this.label71.TabIndex = 563;
			this.label71.Text = "Huyết áp: ";
			this.label71.TextAlign = ContentAlignment.MiddleRight;
			this.label70.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label70.Location = new Point(5, 57);
			this.label70.Name = "label70";
			this.label70.Size = new Size(67, 16);
			this.label70.TabIndex = 562;
			this.label70.Text = "Nhiệt độ:";
			this.label70.TextAlign = ContentAlignment.MiddleRight;
			this.label69.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label69.Location = new Point(5, 24);
			this.label69.Name = "label69";
			this.label69.Size = new Size(67, 16);
			this.label69.TabIndex = 561;
			this.label69.Text = "Mạch:";
			this.label69.TextAlign = ContentAlignment.MiddleRight;
			this.label65.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label65.Location = new Point(14, 378);
			this.label65.Name = "label65";
			this.label65.Size = new Size(159, 16);
			this.label65.TabIndex = 641;
			this.label65.Text = "Chẩn đoán khi ra viện: ";
			this.label65.TextAlign = ContentAlignment.MiddleRight;
			this.TXTKBDaXuLy.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.TXTKBDaXuLy.Location = new Point(175, 348);
			this.TXTKBDaXuLy.Name = "TXTKBDaXuLy";
			this.TXTKBDaXuLy.Size = new Size(797, 22);
			this.TXTKBDaXuLy.TabIndex = 36;
			this.TXTKBChanDoanBD.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.TXTKBChanDoanBD.Location = new Point(175, 322);
			this.TXTKBChanDoanBD.Name = "TXTKBChanDoanBD";
			this.TXTKBChanDoanBD.Size = new Size(797, 22);
			this.TXTKBChanDoanBD.TabIndex = 35;
			this.label63.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.label63.Location = new Point(59, 351);
			this.label63.Name = "label63";
			this.label63.Size = new Size(117, 16);
			this.label63.TabIndex = 640;
			this.label63.Text = "(Thuốc, chăm sóc) :";
			this.label63.TextAlign = ContentAlignment.MiddleRight;
			this.label62.AutoSize = true;
			this.label62.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label62.Location = new Point(-1, 350);
			this.label62.Name = "label62";
			this.label62.Size = new Size(61, 16);
			this.label62.TabIndex = 639;
			this.label62.Text = "Đã xử lý";
			this.label61.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label61.Location = new Point(14, 326);
			this.label61.Name = "label61";
			this.label61.Size = new Size(159, 16);
			this.label61.TabIndex = 638;
			this.label61.Text = "Chẩn đoán ban đầu:";
			this.label61.TextAlign = ContentAlignment.MiddleRight;
			this.label60.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label60.Location = new Point(5, 284);
			this.label60.Name = "label60";
			this.label60.Size = new Size(164, 39);
			this.label60.TabIndex = 637;
			this.label60.Text = "Tóm tắt kết quả cận lâm sàng chính:";
			this.label60.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbKhac1.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbKhac1.Location = new Point(175, 259);
			this.txtkbKhac1.Name = "txtkbKhac1";
			this.txtkbKhac1.Size = new Size(557, 22);
			this.txtkbKhac1.TabIndex = 25;
			this.label59.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label59.Location = new Point(14, 263);
			this.label59.Name = "label59";
			this.label59.Size = new Size(159, 16);
			this.label59.TabIndex = 636;
			this.label59.Text = "Khác:";
			this.label59.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbRangHamMat.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbRangHamMat.Location = new Point(175, 232);
			this.txtkbRangHamMat.Name = "txtkbRangHamMat";
			this.txtkbRangHamMat.Size = new Size(557, 22);
			this.txtkbRangHamMat.TabIndex = 24;
			this.label58.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label58.Location = new Point(14, 235);
			this.label58.Name = "label58";
			this.label58.Size = new Size(159, 16);
			this.label58.TabIndex = 635;
			this.label58.Text = "Răng hàm mặt:";
			this.label58.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbMatTrai.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbMatTrai.Location = new Point(467, 205);
			this.txtkbMatTrai.Name = "txtkbMatTrai";
			this.txtkbMatTrai.Size = new Size(265, 22);
			this.txtkbMatTrai.TabIndex = 23;
			this.label57.AutoSize = true;
			this.label57.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label57.Location = new Point(408, 208);
			this.label57.Name = "label57";
			this.label57.Size = new Size(56, 16);
			this.label57.TabIndex = 634;
			this.label57.Text = "Mắt trái:";
			this.txtkbMatPhai.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbMatPhai.Location = new Point(175, 205);
			this.txtkbMatPhai.Name = "txtkbMatPhai";
			this.txtkbMatPhai.Size = new Size(228, 22);
			this.txtkbMatPhai.TabIndex = 22;
			this.label56.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label56.Location = new Point(14, 206);
			this.label56.Name = "label56";
			this.label56.Size = new Size(159, 16);
			this.label56.TabIndex = 633;
			this.label56.Text = "Mắt phải:";
			this.label56.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbChanTraiKhac.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbChanTraiKhac.Location = new Point(623, 180);
			this.txtkbChanTraiKhac.Name = "txtkbChanTraiKhac";
			this.txtkbChanTraiKhac.Size = new Size(109, 22);
			this.txtkbChanTraiKhac.TabIndex = 21;
			this.txtkbChanTraiKhac.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label55.AutoSize = true;
			this.label55.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.label55.Location = new Point(586, 182);
			this.label55.Name = "label55";
			this.label55.Size = new Size(37, 16);
			this.label55.TabIndex = 632;
			this.label55.Text = "khác";
			this.txtkbChanPhaiKhac.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbChanPhaiKhac.Location = new Point(623, 150);
			this.txtkbChanPhaiKhac.Name = "txtkbChanPhaiKhac";
			this.txtkbChanPhaiKhac.Size = new Size(109, 22);
			this.txtkbChanPhaiKhac.TabIndex = 17;
			this.txtkbChanPhaiKhac.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label54.AutoSize = true;
			this.label54.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.label54.Location = new Point(586, 152);
			this.label54.Name = "label54";
			this.label54.Size = new Size(37, 16);
			this.label54.TabIndex = 631;
			this.label54.Text = "khác";
			this.chkkbChanTraiTang.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbChanTraiTang.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.chkkbChanTraiTang.Location = new Point(499, 178);
			this.chkkbChanTraiTang.Name = "chkkbChanTraiTang";
			this.chkkbChanTraiTang.RightToLeft = RightToLeft.Yes;
			this.chkkbChanTraiTang.Size = new Size(55, 23);
			this.chkkbChanTraiTang.TabIndex = 20;
			this.chkkbChanTraiTang.Text = "Tăng";
			this.chkkbChanTraiTang.TextAlignment = Janus.Windows.EditControls.TextAlignment.Far;
			this.chkkbChanPhaiTang.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbChanPhaiTang.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.chkkbChanPhaiTang.Location = new Point(498, 150);
			this.chkkbChanPhaiTang.Name = "chkkbChanPhaiTang";
			this.chkkbChanPhaiTang.RightToLeft = RightToLeft.Yes;
			this.chkkbChanPhaiTang.Size = new Size(56, 23);
			this.chkkbChanPhaiTang.TabIndex = 16;
			this.chkkbChanPhaiTang.Text = "Tăng";
			this.chkkbChanPhaiTang.TextAlignment = Janus.Windows.EditControls.TextAlignment.Far;
			this.chkkbChanTraiBinhThuong.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbChanTraiBinhThuong.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.chkkbChanTraiBinhThuong.Location = new Point(385, 179);
			this.chkkbChanTraiBinhThuong.Name = "chkkbChanTraiBinhThuong";
			this.chkkbChanTraiBinhThuong.RightToLeft = RightToLeft.Yes;
			this.chkkbChanTraiBinhThuong.Size = new Size(93, 23);
			this.chkkbChanTraiBinhThuong.TabIndex = 19;
			this.chkkbChanTraiBinhThuong.Text = "Bình thường";
			this.chkkbChanTraiBinhThuong.TextAlignment = Janus.Windows.EditControls.TextAlignment.Far;
			this.chkkbChanPhaiBinhThuong.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbChanPhaiBinhThuong.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.chkkbChanPhaiBinhThuong.Location = new Point(385, 149);
			this.chkkbChanPhaiBinhThuong.Name = "chkkbChanPhaiBinhThuong";
			this.chkkbChanPhaiBinhThuong.RightToLeft = RightToLeft.Yes;
			this.chkkbChanPhaiBinhThuong.Size = new Size(93, 23);
			this.chkkbChanPhaiBinhThuong.TabIndex = 15;
			this.chkkbChanPhaiBinhThuong.Text = "Bình thường";
			this.chkkbChanPhaiBinhThuong.TextAlignment = Janus.Windows.EditControls.TextAlignment.Far;
			this.chkkbChanTraiPXGXGiam.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbChanTraiPXGXGiam.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.chkkbChanTraiPXGXGiam.Location = new Point(282, 178);
			this.chkkbChanTraiPXGXGiam.Name = "chkkbChanTraiPXGXGiam";
			this.chkkbChanTraiPXGXGiam.RightToLeft = RightToLeft.Yes;
			this.chkkbChanTraiPXGXGiam.Size = new Size(94, 23);
			this.chkkbChanTraiPXGXGiam.TabIndex = 18;
			this.chkkbChanTraiPXGXGiam.Text = "PXGX giảm";
			this.chkkbChanTraiPXGXGiam.TextAlignment = Janus.Windows.EditControls.TextAlignment.Far;
			this.chkkbChanPhaiPXGXGiam.BackColor = SystemColors.Control;
			this.chkkbChanPhaiPXGXGiam.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbChanPhaiPXGXGiam.Font = new Font("Arial", 9.75f, FontStyle.Italic, GraphicsUnit.Point, 0);
			this.chkkbChanPhaiPXGXGiam.Location = new Point(282, 149);
			this.chkkbChanPhaiPXGXGiam.Name = "chkkbChanPhaiPXGXGiam";
			this.chkkbChanPhaiPXGXGiam.RightToLeft = RightToLeft.Yes;
			this.chkkbChanPhaiPXGXGiam.Size = new Size(94, 23);
			this.chkkbChanPhaiPXGXGiam.TabIndex = 14;
			this.chkkbChanPhaiPXGXGiam.Text = "PXGX giảm";
			this.chkkbChanPhaiPXGXGiam.TextAlignment = Janus.Windows.EditControls.TextAlignment.Far;
			this.label53.AutoSize = true;
			this.label53.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label53.Location = new Point(189, 183);
			this.label53.Name = "label53";
			this.label53.Size = new Size(74, 16);
			this.label53.TabIndex = 630;
			this.label53.Text = "Chân trái: ";
			this.label52.AutoSize = true;
			this.label52.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label52.Location = new Point(188, 154);
			this.label52.Name = "label52";
			this.label52.Size = new Size(81, 16);
			this.label52.TabIndex = 629;
			this.label52.Text = "Chân phải: ";
			this.label51.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label51.Location = new Point(14, 154);
			this.label51.Name = "label51";
			this.label51.Size = new Size(159, 16);
			this.label51.TabIndex = 628;
			this.label51.Text = "Thần kinh:";
			this.label51.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbBung.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbBung.Location = new Point(175, 124);
			this.txtkbBung.Name = "txtkbBung";
			this.txtkbBung.Size = new Size(557, 22);
			this.txtkbBung.TabIndex = 13;
			this.label50.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label50.Location = new Point(14, 123);
			this.label50.Name = "label50";
			this.label50.Size = new Size(159, 16);
			this.label50.TabIndex = 627;
			this.label50.Text = "Bụng:";
			this.label50.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbHoHap.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbHoHap.Location = new Point(175, 96);
			this.txtkbHoHap.Name = "txtkbHoHap";
			this.txtkbHoHap.Size = new Size(557, 22);
			this.txtkbHoHap.TabIndex = 12;
			this.label49.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label49.Location = new Point(14, 99);
			this.label49.Name = "label49";
			this.label49.Size = new Size(159, 16);
			this.label49.TabIndex = 626;
			this.label49.Text = "Hô hấp:";
			this.label49.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbTiengTim.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbTiengTim.Location = new Point(623, 64);
			this.txtkbTiengTim.Name = "txtkbTiengTim";
			this.txtkbTiengTim.Size = new Size(349, 22);
			this.txtkbTiengTim.TabIndex = 11;
			this.label48.AutoSize = true;
			this.label48.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label48.Location = new Point(544, 66);
			this.label48.Name = "label48";
			this.label48.Size = new Size(65, 16);
			this.label48.TabIndex = 625;
			this.label48.Text = "Tiếng tim:";
			this.chkkbNhipTimKhong.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbNhipTimKhong.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkkbNhipTimKhong.Location = new Point(436, 65);
			this.chkkbNhipTimKhong.Name = "chkkbNhipTimKhong";
			this.chkkbNhipTimKhong.RightToLeft = RightToLeft.Yes;
			this.chkkbNhipTimKhong.Size = new Size(88, 23);
			this.chkkbNhipTimKhong.TabIndex = 10;
			this.chkkbNhipTimKhong.Text = "Không đều";
			this.chkkbNhipTimDeu.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbNhipTimDeu.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkkbNhipTimDeu.Location = new Point(379, 65);
			this.chkkbNhipTimDeu.Name = "chkkbNhipTimDeu";
			this.chkkbNhipTimDeu.RightToLeft = RightToLeft.Yes;
			this.chkkbNhipTimDeu.Size = new Size(45, 23);
			this.chkkbNhipTimDeu.TabIndex = 9;
			this.chkkbNhipTimDeu.Text = "Đều";
			this.label47.AutoSize = true;
			this.label47.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label47.Location = new Point(343, 66);
			this.label47.Name = "label47";
			this.label47.Size = new Size(18, 16);
			this.label47.TabIndex = 624;
			this.label47.Text = "l/f";
			this.txtkbNhipTim.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbNhipTim.Location = new Point(294, 64);
			this.txtkbNhipTim.Name = "txtkbNhipTim";
			this.txtkbNhipTim.Size = new Size(46, 22);
			this.txtkbNhipTim.TabIndex = 8;
			this.txtkbNhipTim.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			this.label46.AutoSize = true;
			this.label46.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label46.Location = new Point(166, 66);
			this.label46.Name = "label46";
			this.label46.Size = new Size(122, 16);
			this.label46.TabIndex = 623;
			this.label46.Text = "Tuần hoàn: nhịp tim";
			this.label45.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label45.Location = new Point(14, 66);
			this.label45.Name = "label45";
			this.label45.Size = new Size(159, 16);
			this.label45.TabIndex = 622;
			this.label45.Text = "- Các bộ phận: ";
			this.label45.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbKhac.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbKhac.Location = new Point(844, 31);
			this.txtkbKhac.Name = "txtkbKhac";
			this.txtkbKhac.Size = new Size(128, 22);
			this.txtkbKhac.TabIndex = 7;
			this.label44.AutoSize = true;
			this.label44.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label44.Location = new Point(793, 36);
			this.label44.Name = "label44";
			this.label44.Size = new Size(38, 16);
			this.label44.TabIndex = 618;
			this.label44.Text = "Khác";
			this.chkkbPhuKhong.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbPhuKhong.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkkbPhuKhong.Location = new Point(717, 33);
			this.chkkbPhuKhong.Name = "chkkbPhuKhong";
			this.chkkbPhuKhong.RightToLeft = RightToLeft.Yes;
			this.chkkbPhuKhong.Size = new Size(56, 23);
			this.chkkbPhuKhong.TabIndex = 6;
			this.chkkbPhuKhong.Text = "Không";
			this.chkkbPhuCo.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbPhuCo.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkkbPhuCo.Location = new Point(673, 33);
			this.chkkbPhuCo.Name = "chkkbPhuCo";
			this.chkkbPhuCo.RightToLeft = RightToLeft.Yes;
			this.chkkbPhuCo.Size = new Size(33, 23);
			this.chkkbPhuCo.TabIndex = 5;
			this.chkkbPhuCo.Text = "Có";
			this.label43.AutoSize = true;
			this.label43.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label43.Location = new Point(634, 36);
			this.label43.Name = "label43";
			this.label43.Size = new Size(35, 16);
			this.label43.TabIndex = 4;
			this.label43.Text = "Phù:";
			this.chkkbXuatHuyetDuoiDaKhong.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbXuatHuyetDuoiDaKhong.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkkbXuatHuyetDuoiDaKhong.Location = new Point(565, 33);
			this.chkkbXuatHuyetDuoiDaKhong.Name = "chkkbXuatHuyetDuoiDaKhong";
			this.chkkbXuatHuyetDuoiDaKhong.RightToLeft = RightToLeft.Yes;
			this.chkkbXuatHuyetDuoiDaKhong.Size = new Size(58, 23);
			this.chkkbXuatHuyetDuoiDaKhong.TabIndex = 3;
			this.chkkbXuatHuyetDuoiDaKhong.Text = "Không";
			this.chkkbXuatHuetDuoiDaCo.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbXuatHuetDuoiDaCo.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkkbXuatHuetDuoiDaCo.Location = new Point(525, 33);
			this.chkkbXuatHuetDuoiDaCo.Name = "chkkbXuatHuetDuoiDaCo";
			this.chkkbXuatHuetDuoiDaCo.RightToLeft = RightToLeft.Yes;
			this.chkkbXuatHuetDuoiDaCo.Size = new Size(33, 23);
			this.chkkbXuatHuetDuoiDaCo.TabIndex = 2;
			this.chkkbXuatHuetDuoiDaCo.Text = "Có";
			this.label42.AutoSize = true;
			this.label42.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label42.Location = new Point(401, 36);
			this.label42.Name = "label42";
			this.label42.Size = new Size(123, 16);
			this.label42.TabIndex = 1;
			this.label42.Text = "Xuất huyết dưới da:";
			this.chkkbMatNuocKhong.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbMatNuocKhong.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkkbMatNuocKhong.Location = new Point(339, 33);
			this.chkkbMatNuocKhong.Name = "chkkbMatNuocKhong";
			this.chkkbMatNuocKhong.RightToLeft = RightToLeft.Yes;
			this.chkkbMatNuocKhong.Size = new Size(54, 23);
			this.chkkbMatNuocKhong.TabIndex = 1;
			this.chkkbMatNuocKhong.Text = "Không";
			this.chkkbMatNuocCo.CheckAlign = ContentAlignment.MiddleRight;
			this.chkkbMatNuocCo.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkkbMatNuocCo.Location = new Point(296, 33);
			this.chkkbMatNuocCo.Name = "chkkbMatNuocCo";
			this.chkkbMatNuocCo.RightToLeft = RightToLeft.Yes;
			this.chkkbMatNuocCo.Size = new Size(33, 23);
			this.chkkbMatNuocCo.TabIndex = 0;
			this.chkkbMatNuocCo.Text = "Có";
			this.label41.AutoSize = true;
			this.label41.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label41.Location = new Point(166, 36);
			this.label41.Name = "label41";
			this.label41.Size = new Size(125, 16);
			this.label41.TabIndex = 0;
			this.label41.Text = "Dấu hiệu mất nước:";
			this.label40.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label40.Location = new Point(14, 36);
			this.label40.Name = "label40";
			this.label40.Size = new Size(159, 16);
			this.label40.TabIndex = 617;
			this.label40.Text = "- Toàn Thân: ";
			this.label40.TextAlign = ContentAlignment.MiddleRight;
			this.txtBenhPhu.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtBenhPhu.Location = new Point(175, 612);
			this.txtBenhPhu.Name = "txtBenhPhu";
			this.txtBenhPhu.Size = new Size(797, 22);
			this.txtBenhPhu.TabIndex = 44;
			this.txtBenhChinh.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtBenhChinh.Location = new Point(175, 582);
			this.txtBenhChinh.Name = "txtBenhChinh";
			this.txtBenhChinh.Size = new Size(797, 22);
			this.txtBenhChinh.TabIndex = 43;
			this.label92.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label92.Location = new Point(7, 433);
			this.label92.Name = "label92";
			this.label92.Size = new Size(162, 48);
			this.label92.TabIndex = 663;
			this.label92.Text = "1. Qúa trình bệnh lý và diễn biến lâm sàng: ";
			this.label92.TextAlign = ContentAlignment.MiddleRight;
			this.label91.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label91.Location = new Point(14, 740);
			this.label91.Name = "label91";
			this.label91.Size = new Size(162, 45);
			this.label91.TabIndex = 662;
			this.label91.Text = "6. Hướng điều trị và các chế độ tiếp theo: ";
			this.label91.TextAlign = ContentAlignment.MiddleRight;
			this.label90.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label90.Location = new Point(7, 689);
			this.label90.Name = "label90";
			this.label90.Size = new Size(162, 45);
			this.label90.TabIndex = 661;
			this.label90.Text = "5. Tình trạng người bệnh ra viện: ";
			this.label90.TextAlign = ContentAlignment.MiddleRight;
			this.label86.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label86.Location = new Point(7, 645);
			this.label86.Name = "label86";
			this.label86.Size = new Size(162, 36);
			this.label86.TabIndex = 660;
			this.label86.Text = "4. Phương pháp điều trị: ";
			this.label86.TextAlign = ContentAlignment.MiddleRight;
			this.label85.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label85.Location = new Point(17, 610);
			this.label85.Name = "label85";
			this.label85.Size = new Size(159, 16);
			this.label85.TabIndex = 659;
			this.label85.Text = "- Bệnh kèm theo(nếu có): ";
			this.label85.TextAlign = ContentAlignment.MiddleRight;
			this.label84.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label84.Location = new Point(17, 582);
			this.label84.Name = "label84";
			this.label84.Size = new Size(159, 16);
			this.label84.TabIndex = 658;
			this.label84.Text = "- Bệnh chính:";
			this.label84.TextAlign = ContentAlignment.MiddleRight;
			this.label89.AutoSize = true;
			this.label89.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label89.Location = new Point(25, 558);
			this.label89.Name = "label89";
			this.label89.Size = new Size(144, 16);
			this.label89.TabIndex = 656;
			this.label89.Text = "3. Chẩn đoán ra viện:";
			this.label89.TextAlign = ContentAlignment.MiddleRight;
			this.label88.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label88.Location = new Point(7, 483);
			this.label88.Name = "label88";
			this.label88.Size = new Size(162, 66);
			this.label88.TabIndex = 657;
			this.label88.Text = "2. Tóm tắt kết quả xét nghiệm cận lâm sàng có giá trị chẩn đoán:";
			this.label88.TextAlign = ContentAlignment.MiddleRight;
			this.dtDieuTriNgoaiTruDen.CustomFormat = "dd/MM/yyyy";
			this.dtDieuTriNgoaiTruDen.DateFormat = DateFormat.Custom;
			this.dtDieuTriNgoaiTruDen.DropDownCalendar.FirstMonth = new DateTime(2013, 12, 1, 0, 0, 0, 0);
			this.dtDieuTriNgoaiTruDen.DropDownCalendar.Name = "";
			this.dtDieuTriNgoaiTruDen.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtDieuTriNgoaiTruDen.Location = new Point(387, 405);
			this.dtDieuTriNgoaiTruDen.Name = "dtDieuTriNgoaiTruDen";
			this.dtDieuTriNgoaiTruDen.ShowUpDown = true;
			this.dtDieuTriNgoaiTruDen.Size = new Size(109, 22);
			this.dtDieuTriNgoaiTruDen.TabIndex = 40;
			this.dtDieuTriNgoaiTruDen.Value = new DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.label68.AutoSize = true;
			this.label68.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label68.Location = new Point(313, 409);
			this.label68.Name = "label68";
			this.label68.Size = new Size(63, 16);
			this.label68.TabIndex = 655;
			this.label68.Text = "Đến ngày";
			this.dtDieuTriNgoaiTruTu.CustomFormat = "dd/MM/yyyy";
			this.dtDieuTriNgoaiTruTu.DateFormat = DateFormat.Custom;
			this.dtDieuTriNgoaiTruTu.DropDownCalendar.FirstMonth = new DateTime(2013, 12, 1, 0, 0, 0, 0);
			this.dtDieuTriNgoaiTruTu.DropDownCalendar.Name = "";
			this.dtDieuTriNgoaiTruTu.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtDieuTriNgoaiTruTu.Location = new Point(175, 404);
			this.dtDieuTriNgoaiTruTu.Name = "dtDieuTriNgoaiTruTu";
			this.dtDieuTriNgoaiTruTu.ShowUpDown = true;
			this.dtDieuTriNgoaiTruTu.Size = new Size(109, 22);
			this.dtDieuTriNgoaiTruTu.TabIndex = 39;
			this.dtDieuTriNgoaiTruTu.Value = new DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.label67.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label67.Location = new Point(7, 407);
			this.label67.Name = "label67";
			this.label67.Size = new Size(162, 20);
			this.label67.TabIndex = 654;
			this.label67.Text = "- Điều trị ngoại trú từ ngày: ";
			this.label67.TextAlign = ContentAlignment.MiddleRight;
			this.txtkbTomTatKQCLSC.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbTomTatKQCLSC.Location = new Point(175, 287);
			this.txtkbTomTatKQCLSC.Name = "txtkbTomTatKQCLSC";
			this.txtkbTomTatKQCLSC.Size = new Size(557, 22);
			this.txtkbTomTatKQCLSC.TabIndex = 34;
			this.txtkbChanDoanRaVien.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbChanDoanRaVien.Location = new Point(175, 376);
			this.txtkbChanDoanRaVien.Name = "txtkbChanDoanRaVien";
			this.txtkbChanDoanRaVien.Size = new Size(410, 22);
			this.txtkbChanDoanRaVien.TabIndex = 37;
			this.txtkbMa.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtkbMa.Location = new Point(623, 376);
			this.txtkbMa.Name = "txtkbMa";
			this.txtkbMa.Size = new Size(349, 22);
			this.txtkbMa.TabIndex = 38;
			this.txtQuaTrinhBenhLy.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtQuaTrinhBenhLy.Location = new Point(175, 432);
			this.txtQuaTrinhBenhLy.Multiline = true;
			this.txtQuaTrinhBenhLy.Name = "txtQuaTrinhBenhLy";
			this.txtQuaTrinhBenhLy.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.txtQuaTrinhBenhLy.Size = new Size(797, 49);
			this.txtQuaTrinhBenhLy.TabIndex = 41;
			this.txtTomTatCLS.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTomTatCLS.Location = new Point(175, 495);
			this.txtTomTatCLS.Multiline = true;
			this.txtTomTatCLS.Name = "txtTomTatCLS";
			this.txtTomTatCLS.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.txtTomTatCLS.Size = new Size(797, 54);
			this.txtTomTatCLS.TabIndex = 42;
			this.txtPPDT.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtPPDT.Location = new Point(175, 640);
			this.txtPPDT.Multiline = true;
			this.txtPPDT.Name = "txtPPDT";
			this.txtPPDT.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.txtPPDT.Size = new Size(797, 45);
			this.txtPPDT.TabIndex = 45;
			this.txtTrangThaiRaVien.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTrangThaiRaVien.Location = new Point(175, 689);
			this.txtTrangThaiRaVien.Multiline = true;
			this.txtTrangThaiRaVien.Name = "txtTrangThaiRaVien";
			this.txtTrangThaiRaVien.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.txtTrangThaiRaVien.Size = new Size(797, 45);
			this.txtTrangThaiRaVien.TabIndex = 46;
			this.txtHuongTiepTheo.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtHuongTiepTheo.Location = new Point(175, 740);
			this.txtHuongTiepTheo.Multiline = true;
			this.txtHuongTiepTheo.Name = "txtHuongTiepTheo";
			this.txtHuongTiepTheo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.txtHuongTiepTheo.Size = new Size(797, 45);
			this.txtHuongTiepTheo.TabIndex = 47;
			base.AutoScaleMode = AutoScaleMode.None;
			this.AutoScroll = true;
			base.Controls.Add(this.txtHuongTiepTheo);
			base.Controls.Add(this.txtTrangThaiRaVien);
			base.Controls.Add(this.txtPPDT);
			base.Controls.Add(this.txtTomTatCLS);
			base.Controls.Add(this.txtQuaTrinhBenhLy);
			base.Controls.Add(this.txtkbMa);
			base.Controls.Add(this.txtkbChanDoanRaVien);
			base.Controls.Add(this.txtkbTomTatKQCLSC);
			base.Controls.Add(this.txtBenhPhu);
			base.Controls.Add(this.txtBenhChinh);
			base.Controls.Add(this.label92);
			base.Controls.Add(this.label91);
			base.Controls.Add(this.label90);
			base.Controls.Add(this.label86);
			base.Controls.Add(this.label85);
			base.Controls.Add(this.label84);
			base.Controls.Add(this.label89);
			base.Controls.Add(this.label88);
			base.Controls.Add(this.dtDieuTriNgoaiTruDen);
			base.Controls.Add(this.label68);
			base.Controls.Add(this.dtDieuTriNgoaiTruTu);
			base.Controls.Add(this.label67);
			base.Controls.Add(this.vbLine4);
			base.Controls.Add(this.label66);
			base.Controls.Add(this.uiGroupBox3);
			base.Controls.Add(this.label65);
			base.Controls.Add(this.TXTKBDaXuLy);
			base.Controls.Add(this.TXTKBChanDoanBD);
			base.Controls.Add(this.label63);
			base.Controls.Add(this.label62);
			base.Controls.Add(this.label61);
			base.Controls.Add(this.label60);
			base.Controls.Add(this.txtkbKhac1);
			base.Controls.Add(this.label59);
			base.Controls.Add(this.txtkbRangHamMat);
			base.Controls.Add(this.label58);
			base.Controls.Add(this.txtkbMatTrai);
			base.Controls.Add(this.label57);
			base.Controls.Add(this.txtkbMatPhai);
			base.Controls.Add(this.label56);
			base.Controls.Add(this.txtkbChanTraiKhac);
			base.Controls.Add(this.label55);
			base.Controls.Add(this.txtkbChanPhaiKhac);
			base.Controls.Add(this.label54);
			base.Controls.Add(this.chkkbChanTraiTang);
			base.Controls.Add(this.chkkbChanPhaiTang);
			base.Controls.Add(this.chkkbChanTraiBinhThuong);
			base.Controls.Add(this.chkkbChanPhaiBinhThuong);
			base.Controls.Add(this.chkkbChanTraiPXGXGiam);
			base.Controls.Add(this.chkkbChanPhaiPXGXGiam);
			base.Controls.Add(this.label53);
			base.Controls.Add(this.label52);
			base.Controls.Add(this.label51);
			base.Controls.Add(this.txtkbBung);
			base.Controls.Add(this.label50);
			base.Controls.Add(this.txtkbHoHap);
			base.Controls.Add(this.label49);
			base.Controls.Add(this.txtkbTiengTim);
			base.Controls.Add(this.label48);
			base.Controls.Add(this.chkkbNhipTimKhong);
			base.Controls.Add(this.chkkbNhipTimDeu);
			base.Controls.Add(this.label47);
			base.Controls.Add(this.txtkbNhipTim);
			base.Controls.Add(this.label46);
			base.Controls.Add(this.label45);
			base.Controls.Add(this.txtkbKhac);
			base.Controls.Add(this.label44);
			base.Controls.Add(this.chkkbPhuKhong);
			base.Controls.Add(this.chkkbPhuCo);
			base.Controls.Add(this.label43);
			base.Controls.Add(this.chkkbXuatHuyetDuoiDaKhong);
			base.Controls.Add(this.chkkbXuatHuetDuoiDaCo);
			base.Controls.Add(this.label42);
			base.Controls.Add(this.chkkbMatNuocKhong);
			base.Controls.Add(this.chkkbMatNuocCo);
			base.Controls.Add(this.label41);
			base.Controls.Add(this.label40);
			base.Name = "uc_bant_4";
			base.Size = new Size(990, 833);
			((ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			this.uiGroupBox3.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000C7C RID: 3196
		private IContainer components = null;

		// Token: 0x04000C7D RID: 3197
		private VBLine vbLine4;

		// Token: 0x04000C7E RID: 3198
		private Label label66;

		// Token: 0x04000C7F RID: 3199
		private UIGroupBox uiGroupBox3;

		// Token: 0x04000C80 RID: 3200
		public EditBox txtNhipTho;

		// Token: 0x04000C81 RID: 3201
		private Label label83;

		// Token: 0x04000C82 RID: 3202
		public EditBox txtHuyetApTu;

		// Token: 0x04000C83 RID: 3203
		public EditBox txtNhietDo;

		// Token: 0x04000C84 RID: 3204
		private Label label82;

		// Token: 0x04000C85 RID: 3205
		private Label label81;

		// Token: 0x04000C86 RID: 3206
		private Label label80;

		// Token: 0x04000C87 RID: 3207
		private Label label79;

		// Token: 0x04000C88 RID: 3208
		private Label label78;

		// Token: 0x04000C89 RID: 3209
		private Label label77;

		// Token: 0x04000C8A RID: 3210
		private Label label76;

		// Token: 0x04000C8B RID: 3211
		public EditBox txtMach;

		// Token: 0x04000C8C RID: 3212
		private Label label75;

		// Token: 0x04000C8D RID: 3213
		private Label label74;

		// Token: 0x04000C8E RID: 3214
		private Label label73;

		// Token: 0x04000C8F RID: 3215
		private Label label72;

		// Token: 0x04000C90 RID: 3216
		private Label label71;

		// Token: 0x04000C91 RID: 3217
		private Label label70;

		// Token: 0x04000C92 RID: 3218
		private Label label69;

		// Token: 0x04000C93 RID: 3219
		private Label label65;

		// Token: 0x04000C94 RID: 3220
		private Label label63;

		// Token: 0x04000C95 RID: 3221
		private Label label62;

		// Token: 0x04000C96 RID: 3222
		private Label label61;

		// Token: 0x04000C97 RID: 3223
		private Label label60;

		// Token: 0x04000C98 RID: 3224
		private Label label59;

		// Token: 0x04000C99 RID: 3225
		private Label label58;

		// Token: 0x04000C9A RID: 3226
		private Label label57;

		// Token: 0x04000C9B RID: 3227
		private Label label56;

		// Token: 0x04000C9C RID: 3228
		private Label label55;

		// Token: 0x04000C9D RID: 3229
		private Label label54;

		// Token: 0x04000C9E RID: 3230
		private Label label53;

		// Token: 0x04000C9F RID: 3231
		private Label label52;

		// Token: 0x04000CA0 RID: 3232
		private Label label51;

		// Token: 0x04000CA1 RID: 3233
		private Label label50;

		// Token: 0x04000CA2 RID: 3234
		private Label label49;

		// Token: 0x04000CA3 RID: 3235
		private Label label48;

		// Token: 0x04000CA4 RID: 3236
		private Label label47;

		// Token: 0x04000CA5 RID: 3237
		private Label label46;

		// Token: 0x04000CA6 RID: 3238
		private Label label45;

		// Token: 0x04000CA7 RID: 3239
		private Label label44;

		// Token: 0x04000CA8 RID: 3240
		private Label label43;

		// Token: 0x04000CA9 RID: 3241
		private Label label42;

		// Token: 0x04000CAA RID: 3242
		private Label label41;

		// Token: 0x04000CAB RID: 3243
		private Label label40;

		// Token: 0x04000CAC RID: 3244
		public EditBox txtBenhPhu;

		// Token: 0x04000CAD RID: 3245
		public EditBox txtBenhChinh;

		// Token: 0x04000CAE RID: 3246
		private Label label92;

		// Token: 0x04000CAF RID: 3247
		private Label label91;

		// Token: 0x04000CB0 RID: 3248
		private Label label90;

		// Token: 0x04000CB1 RID: 3249
		private Label label86;

		// Token: 0x04000CB2 RID: 3250
		private Label label85;

		// Token: 0x04000CB3 RID: 3251
		private Label label84;

		// Token: 0x04000CB4 RID: 3252
		private Label label89;

		// Token: 0x04000CB5 RID: 3253
		private Label label88;

		// Token: 0x04000CB6 RID: 3254
		private Label label68;

		// Token: 0x04000CB7 RID: 3255
		private Label label67;

		// Token: 0x04000CB8 RID: 3256
		public EditBox txtBMI;

		// Token: 0x04000CB9 RID: 3257
		public EditBox txtChieuCao;

		// Token: 0x04000CBA RID: 3258
		public EditBox txtCanNang;

		// Token: 0x04000CBB RID: 3259
		public EditBox txtHuyetApDen;

		// Token: 0x04000CBC RID: 3260
		public EditBox TXTKBDaXuLy;

		// Token: 0x04000CBD RID: 3261
		public EditBox TXTKBChanDoanBD;

		// Token: 0x04000CBE RID: 3262
		public EditBox txtkbKhac1;

		// Token: 0x04000CBF RID: 3263
		public EditBox txtkbRangHamMat;

		// Token: 0x04000CC0 RID: 3264
		public EditBox txtkbMatTrai;

		// Token: 0x04000CC1 RID: 3265
		public EditBox txtkbMatPhai;

		// Token: 0x04000CC2 RID: 3266
		public EditBox txtkbChanTraiKhac;

		// Token: 0x04000CC3 RID: 3267
		public EditBox txtkbChanPhaiKhac;

		// Token: 0x04000CC4 RID: 3268
		public UICheckBox chkkbChanTraiTang;

		// Token: 0x04000CC5 RID: 3269
		public UICheckBox chkkbChanPhaiTang;

		// Token: 0x04000CC6 RID: 3270
		public UICheckBox chkkbChanTraiBinhThuong;

		// Token: 0x04000CC7 RID: 3271
		public UICheckBox chkkbChanPhaiBinhThuong;

		// Token: 0x04000CC8 RID: 3272
		public UICheckBox chkkbChanTraiPXGXGiam;

		// Token: 0x04000CC9 RID: 3273
		public UICheckBox chkkbChanPhaiPXGXGiam;

		// Token: 0x04000CCA RID: 3274
		public EditBox txtkbBung;

		// Token: 0x04000CCB RID: 3275
		public EditBox txtkbHoHap;

		// Token: 0x04000CCC RID: 3276
		public EditBox txtkbTiengTim;

		// Token: 0x04000CCD RID: 3277
		public UICheckBox chkkbNhipTimKhong;

		// Token: 0x04000CCE RID: 3278
		public UICheckBox chkkbNhipTimDeu;

		// Token: 0x04000CCF RID: 3279
		public EditBox txtkbNhipTim;

		// Token: 0x04000CD0 RID: 3280
		public EditBox txtkbKhac;

		// Token: 0x04000CD1 RID: 3281
		public UICheckBox chkkbPhuKhong;

		// Token: 0x04000CD2 RID: 3282
		public UICheckBox chkkbPhuCo;

		// Token: 0x04000CD3 RID: 3283
		public UICheckBox chkkbXuatHuyetDuoiDaKhong;

		// Token: 0x04000CD4 RID: 3284
		public UICheckBox chkkbXuatHuetDuoiDaCo;

		// Token: 0x04000CD5 RID: 3285
		public UICheckBox chkkbMatNuocKhong;

		// Token: 0x04000CD6 RID: 3286
		public UICheckBox chkkbMatNuocCo;

		// Token: 0x04000CD7 RID: 3287
		public CalendarCombo dtDieuTriNgoaiTruDen;

		// Token: 0x04000CD8 RID: 3288
		public CalendarCombo dtDieuTriNgoaiTruTu;

		// Token: 0x04000CD9 RID: 3289
		public EditBox txtkbTomTatKQCLSC;

		// Token: 0x04000CDA RID: 3290
		public EditBox txtkbChanDoanRaVien;

		// Token: 0x04000CDB RID: 3291
		public EditBox txtkbMa;

		// Token: 0x04000CDC RID: 3292
		public EditBox txtQuaTrinhBenhLy;

		// Token: 0x04000CDD RID: 3293
		public EditBox txtTomTatCLS;

		// Token: 0x04000CDE RID: 3294
		public EditBox txtPPDT;

		// Token: 0x04000CDF RID: 3295
		public EditBox txtTrangThaiRaVien;

		// Token: 0x04000CE0 RID: 3296
		public EditBox txtHuongTiepTheo;
	}
}
