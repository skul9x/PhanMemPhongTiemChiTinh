using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.BENH_AN
{
	// Token: 0x0200005D RID: 93
	public partial class frm_BENHAN_NGOAITRU_TG : Form
	{
		// Token: 0x06000650 RID: 1616 RVA: 0x000D7F24 File Offset: 0x000D6124
		public frm_BENHAN_NGOAITRU_TG()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtMaBN.KeyDown += this.txtMaBN_KeyDown;
			this.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
			this.chkla.CheckedChanged += this.chkla_CheckedChanged;
			this.chklb.CheckedChanged += this.chklb_CheckedChanged;
			this.chkll.CheckedChanged += this.chkll_CheckedChanged;
			this.chklll.CheckedChanged += this.chklll_CheckedChanged;
			this.chkMatDoMem.CheckedChanged += this.chkMatDoMem_CheckedChanged;
			this.chkMatDoChac.CheckedChanged += this.chkMatDoChac_CheckedChanged;
			this.chkMatDoChac.CheckedChanged += this.chkMatDoChac_CheckedChanged;
			this.chkhbGaySutCan.CheckedChanged += this.chkhbGaySutCan_CheckedChanged;
			this.chkRoiLoanTieuHoa.CheckedChanged += this.chkRoiLoanTieuHoa_CheckedChanged;
			this.chkkbDaNongAmCo.CheckedChanged += this.chkkbDaNongAmCo_CheckedChanged;
			this.chkkbDaNongAmKhong.CheckedChanged += this.chkkbDaNongAmKhong_CheckedChanged;
			this.chkkbCungMacMatVangCo.CheckedChanged += this.chkkbCungMacMatVangCo_CheckedChanged;
			this.chkkbCungMacMatVangKhong.CheckedChanged += this.chkkbCungMacMatVangKhong_CheckedChanged;
			this.chkkbRunTayCo.CheckedChanged += this.chkkbRunTayCo_CheckedChanged;
			this.chkkbRunTayKhong.CheckedChanged += this.chkkbRunTayKhong_CheckedChanged;
			this.chkkbNhipTimDeu.CheckedChanged += this.chkkbNhipTimDeu_CheckedChanged;
			this.chkkbNhipTimKhong.CheckedChanged += this.chkkbNhipTimKhong_CheckedChanged;
			this.chkBenhLyDaDayCo.CheckedChanged += this.chkBenhLyDaDayCo_CheckedChanged;
			this.chkBenhLyDaDayKhong.CheckedChanged += this.chkBenhLyDaDayKhong_CheckedChanged;
			this.chkKinhNguyetDeu.CheckedChanged += this.chkKinhNguyetDeu_CheckedChanged;
			this.chkKinhNguyetKhong.CheckedChanged += this.chkKinhNguyetKhong_CheckedChanged;
			this.txtMaLanKham.KeyPress += this.txtMaLanKham_KeyPress;
			this.txtMaBN.KeyPress += this.txtMaBN_KeyPress;
			this.txtNgaySinh.KeyPress += this.txtNgaySinh_KeyPress;
			this.txtThangSinh.KeyPress += this.txtThangSinh_KeyPress;
			this.txtNamSinh.KeyPress += this.txtNamSinh_KeyPress;
			this.TG_txtNamChanDoanBasedow.KeyPress += this.TG_txtNamChanDoanBasedow_KeyPress;
			this.txtNgaySinh.Leave += this.txtNgaySinh_Leave;
			this.txtThangSinh.Leave += this.txtThangSinh_Leave;
			this.txtNamSinh.Leave += this.txtNamSinh_Leave;
			this.cmdInBenhAn.Click += this.cmdInBenhAn_Click_1;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.txtMaBenhAn.KeyPress += this.txtMaBenhAn_KeyPress;
			this.chkInNgay.CheckedChanged += this.chkInSauKhiLuu_CheckedChanged;
			this.txtMaBenhAn.KeyDown += this.txtMaBenhAn_KeyDown;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x000D8314 File Offset: 0x000D6514
		private void txtMaBN_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaBN.Text.Trim() != "")
			{
				this.FindPatientID(this.txtMaBN.Text.Trim());
				this.SuaBenhAn = false;
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x000D8374 File Offset: 0x000D6574
		private void LayThongTinBenhNhan(string id_benhnhan)
		{
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new Select(new string[]
			{
				"*"
			}).From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(id_benhnhan)).ExecuteSingle<KcbDanhsachBenhnhan>();
			try
			{
				this.txtDiaChi.Text = Utility.sDbnull(kcbDanhsachBenhnhan.DiaChi, "");
				this.txtHoTen.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan, "");
				this.txtNamSinh.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh, "");
				this.cboGioiTinh.SelectedValue = Utility.sDbnull(kcbDanhsachBenhnhan.GioiTinh, "");
				this.txtNgheNghiep.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NgheNghiep, "");
				this.txtDanToc.Text = Utility.sDbnull(kcbDanhsachBenhnhan.DanToc);
				this.dtThoiDiemDkKham.Value = kcbDanhsachBenhnhan.NgayTiepdon;
				QueryCommand queryCommand = KcbLuotkham.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = "Select max(ma_luotkham) as ma_luotkham from Kcb_Luotkham where id_benhnhan =" + id_benhnhan;
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.MaBenhNhanText = id_benhnhan;
					string str = dataTable.Rows[0]["ma_luotkham"].ToString();
					QueryCommand queryCommand2 = KcbLuotkham.CreateQuery().BuildCommand();
					queryCommand2.CommandType = CommandType.Text;
					queryCommand2.CommandSql = "Select *  from Kcb_Luotkham where ma_luotkham ='" + str + "'";
					DataTable dataTable2 = DataService.GetDataSet(queryCommand2).Tables[0];
					this.txtDoiTuong.Text = Utility.sDbnull(dataTable2.Rows[0]["ma_doituong_kcb"].ToString());
					this.dtInsToDate.Text = dataTable2.Rows[0]["ngayketthuc_bhyt"].ToString();
					this.txtSoBaoHiemYte.Text = Utility.sDbnull(dataTable2.Rows[0]["mathe_bhyt"].ToString());
				}
				else
				{
					MessageBox.Show("Không tồn tại mã bệnh nhân vừa nhập");
					this.txtMaBN.Focus();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tìm kiếm thông tin BN:\n" + ex.Message);
				this.txtMaBN.Focus();
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000D861C File Offset: 0x000D681C
		private void FindPatientID(string id_benhnhan)
		{
			this.LayThongTinBenhNhan(this.txtMaBN.Text);
			this.dtDieuTriNgoaiTruTu.Value = (this.dtDieuTriNgoaiTruDen.Value = DateTime.Now);
			try
			{
				SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.sDbnull(this.txtMaBN.Text));
				if (sqlQuery.GetRecordCount() > 0)
				{
					this.em_Action = action.Update;
					this.LayDuLieu();
					this.txtNgaySinh.Focus();
					this.MaBenhAnText = this.txtMaBenhAn.Text;
					this.cmdInBenhAn.Enabled = true;
				}
				else
				{
					this.em_Action = action.Insert;
					this.txtMaBenhAn.Clear();
					this.txtNgaySinh.Focus();
					this.cmdInBenhAn.Enabled = false;
					this.label94.Text = "- Bệnh nhân chưa có bệnh án: Ấn Lưu, hoặc nhập số bệnh án cũ và Lưu";
					this.label95.Text = "- Người Tạo:";
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x000D8758 File Offset: 0x000D6958
		private void frm_BENHAN_NGOAITRU_TG_Load(object sender, EventArgs e)
		{
			if (this.txtMaBN.Text.Trim() == "")
			{
				this.txtMaBN.SelectAll();
				this.txtMaBN.Focus();
			}
			else
			{
				this.MaBenhNhanText = this.txtMaBN.Text;
				this.LayThongTinBenhNhan(this.txtMaBN.Text);
				this.dtDieuTriNgoaiTruTu.Value = (this.dtDieuTriNgoaiTruDen.Value = DateTime.Now);
				if (this.em_Action == action.Insert)
				{
					this.cmdInBenhAn.Enabled = false;
					this.txtNgaySinh.Focus();
				}
				if (this.em_Action == action.Update)
				{
					this.LayDuLieu();
					this.cmdInBenhAn.Enabled = true;
					this.MaBenhAnText = this.txtMaBenhAn.Text;
					this.txtNgaySinh.Focus();
				}
				this.chkDongSauKhiLuu.Checked = true;
				this.AutoDongFrom();
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x000D8870 File Offset: 0x000D6A70
		private void SinhMaBenhAn()
		{
			if (this.em_Action == action.Insert)
			{
				this.txtMaBenhAn.Text = THU_VIEN_CHUNG.SinhMaBenhAn(this.loaibenhan);
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x000D88A8 File Offset: 0x000D6AA8
		private void LayDuLieu()
		{
			KcbBenhAn kcbBenhAn = new Select(new string[]
			{
				"*"
			}).From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text.Trim())).ExecuteSingle<KcbBenhAn>();
			if (kcbBenhAn != null)
			{
				this.txtID_BA.Text = Utility.sDbnull(kcbBenhAn.Id, "");
				this.txtMaBenhAn.Text = Utility.sDbnull(kcbBenhAn.SoBenhAn, -1);
				this.txtMaBN.Text = Utility.sDbnull(kcbBenhAn.IdBnhan, "");
				this.txtNgaySinh.Text = Utility.sDbnull(kcbBenhAn.NgaySinh, "");
				this.txtThangSinh.Text = Utility.sDbnull(kcbBenhAn.ThangSinh, "");
				this.txtDanToc.Text = Utility.sDbnull(kcbBenhAn.DanToc, "");
				this.txtNoiLamViec.Text = Utility.sDbnull(kcbBenhAn.NoiLamviec, "");
				this.txtThongTinLienHe.Text = Utility.sDbnull(kcbBenhAn.ThongtinLhe, "");
				this.txtDienThoai.Text = Utility.sDbnull(kcbBenhAn.DthoaiLhe, "");
				this.txtChanDoanBanDau.Text = Utility.sDbnull(kcbBenhAn.CdoanGioithieu, "");
				this.txtDoiTuong.Text = Utility.sDbnull(kcbBenhAn.DoiTuong);
				this.txtSoBaoHiemYte.Text = Utility.sDbnull(kcbBenhAn.SoBhyt);
				this.txtDiaChi.Text = Utility.sDbnull(kcbBenhAn.DiaChi);
				this.chkYTe.Checked = (Utility.Int16Dbnull(kcbBenhAn.YTe) == 1);
				this.chkTuDen.Checked = (Utility.Int16Dbnull(kcbBenhAn.YTe) == 2);
				this.dtThoiDiemDkKham.Value = Convert.ToDateTime(kcbBenhAn.NgayKham);
				this.label94.Text = "Bệnh nhân đã có bệnh án";
				this.label95.Text = Utility.sDbnull(kcbBenhAn.NguoiTao);
				this.TG_chkldvvMetMoi.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgLlvvMm) == 1);
				this.TG_chkldvvGay.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgLdvvGsc) == 1);
				this.TG_chkldvvRCT.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgLdvvRct) == 1);
				this.TG_chkldvvCoTo.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgLdvvCt) == 1);
				this.TG_ldvvMatLoi.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgLdvvMl) == 1);
				this.TG_chkldvvKhac.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgLdvvKhac) == 1);
				this.TG_txtNamChanDoanBasedow.Text = Utility.sDbnull(kcbBenhAn.TgHbQtblNam);
				this.txtNoiChanDoanBasedow.Text = Utility.sDbnull(kcbBenhAn.TgHbQtblNoiChanDoan);
				this.chkhbDeu.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbQtblDieutriDeu) == 1);
				this.chkhbKhongDeu.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbQtblDieutriDeu) == 2);
				this.txtThuocDieuTri1.Text = Utility.sDbnull(kcbBenhAn.TgHbQtblThuocDIEUTRI1);
				this.txtThuocDieuTri2.Text = Utility.sDbnull(kcbBenhAn.TgHbQtblThuocDIEUTRI2);
				this.txtThuocDieuTri3.Text = Utility.sDbnull(kcbBenhAn.TgHbQtblThuocDIEUTRI3);
				this.txtThuocDieuTri4.Text = Utility.sDbnull(kcbBenhAn.TgHbQtblThuocDIEUTRI4);
				this.chkhbMetMoi.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbHtMm) == 1);
				this.chkhbGaySutCan.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbHtGsc) == 1);
				this.chkhbRunchantay.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbHtRct) == 1);
				this.chkhbVungTGto.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbHtVtgt) == 1);
				this.chkhbMatLoi.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbHtMl) == 1);
				this.chkNguoiNongBung.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbHtNnb) == 1);
				this.chkRoiLoanTieuHoa.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbHtRlth) == 1);
				this.chktsbHenPheQuanCo.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbTsbHpq) == 1);
				this.chktsbHenPheQuanKhong.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbTsbHpq) == 2);
				this.txthbKgDau.Text = Utility.sDbnull(kcbBenhAn.TgHbHtKgdau);
				this.txthbKgSau.Text = Utility.sDbnull(kcbBenhAn.TgHbHtKgcuoi);
				this.txtTinhChatPhan.Text = Utility.sDbnull(kcbBenhAn.TgHbHtTcp);
				this.txtSoLanDiNgoai.Text = Utility.sDbnull(kcbBenhAn.TgHbHtSldn);
				this.txthbKhac.Text = Utility.sDbnull(kcbBenhAn.TgHbHtKhac);
				this.chkBenhLyDaDayCo.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbTsbBldd) == 1);
				this.chkBenhLyDaDayKhong.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbTsbBldd) == 2);
				this.chkKinhNguyetDeu.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbTsbKn) == 1);
				this.chkKinhNguyetKhong.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbTsbKn) == 2);
				this.chktsgdBasedow.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbTsbBasedow) == 1);
				this.chktsgdBuouCo.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgHbTsbBc) == 1);
				this.txttsbKhac.Text = Utility.sDbnull(kcbBenhAn.TgHbTsbKhac);
				this.txttsgdKhac.Text = Utility.sDbnull(kcbBenhAn.TgHbTsbKHAC1);
				this.chkkbDaNongAmCo.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbDna) == 1);
				this.chkkbDaNongAmKhong.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbDna) == 2);
				this.chkkbCungMacMatVangCo.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbCmmv) == 1);
				this.chkkbCungMacMatVangKhong.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbCmmv) == 2);
				this.chkkbRunTayCo.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbTr) == 1);
				this.chkkbRunTayKhong.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbTr) == 2);
				this.chkkbNhipTimDeu.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbNtDeu) == 1);
				this.chkkbNhipTimKhong.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbNtDeu) == 2);
				this.txtkbNhipTim.Text = Utility.sDbnull(kcbBenhAn.TgKbKbNt);
				this.txtkbTiengTim.Text = Utility.sDbnull(kcbBenhAn.TgKbKbTt);
				this.chkla.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbLa) == 1);
				this.chklb.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbLb) == 1);
				this.chkll.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbLl) == 1);
				this.chklll.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbLll) == 1);
				this.chkMatDoMem.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbMdm) == 1);
				this.chkMatDoChac.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbMdc) == 1);
				this.chkkbBuouLanToa.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbBlt) == 1);
				this.chkbhBuouNhanThuyP.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbBntp) == 1);
				this.chkhbBuouNhanThuyT.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbBntt) == 1);
				this.chkhbBuouNhan2thuy.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbBN2T) == 1);
				this.chkhbThuyP.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbTtttp) == 1);
				this.chkThuyT.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbTtttt) == 1);
				this.chkhbLTThuyP.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbTtltp) == 1);
				this.chkbhLTThuyT.Checked = (Utility.Int16Dbnull(kcbBenhAn.TgKbKbTtltt) == 1);
				this.txtkbMatPhai.Text = Utility.sDbnull(kcbBenhAn.TgKbKbMp);
				this.txtkbMatTrai.Text = Utility.sDbnull(kcbBenhAn.TgKbKbMt);
				this.txtkbHoHap.Text = Utility.sDbnull(kcbBenhAn.TgKbKbHh);
				this.txtkbBung.Text = Utility.sDbnull(kcbBenhAn.TgKbKbB);
				this.txtkbThanKinh.Text = Utility.sDbnull(kcbBenhAn.TgKbKbTk);
				this.txtMach.Text = Utility.sDbnull(kcbBenhAn.TgKbKbMach);
				this.txtNhietDo.Text = Utility.sDbnull(kcbBenhAn.TgKbKbNhietdo);
				this.txtHuyetApTu.Text = Utility.sDbnull(kcbBenhAn.TgKbKbHuyetap);
				this.txtNhipTho.Text = Utility.sDbnull(kcbBenhAn.TgKbKbNhiptho);
				this.txtCanNang.Text = Utility.sDbnull(kcbBenhAn.TgKbKbCannang);
				this.txtChieuCao.Text = Utility.sDbnull(kcbBenhAn.TgKbKbChieucao);
				this.txtBMI.Text = Utility.sDbnull(kcbBenhAn.TgKbKbBmi);
				this.txtkbTomTatKQCLSC.Text = Utility.sDbnull(kcbBenhAn.TgKbKbTtkqcks);
				this.TXTKBChanDoanBD.Text = Utility.sDbnull(kcbBenhAn.TgKbKbCdbd);
				this.TXTKBDaXuLy.Text = Utility.sDbnull(kcbBenhAn.TgKbKbDxl);
				this.txtkbChanDoanRaVien.Text = Utility.sDbnull(kcbBenhAn.TgKbKbCdrv);
				this.dtDieuTriNgoaiTruTu.Value = Convert.ToDateTime(kcbBenhAn.KcbDtriTungay);
				this.dtDieuTriNgoaiTruDen.Value = Convert.ToDateTime(kcbBenhAn.KcbDtriDenngay);
			}
			else
			{
				MessageBox.Show("Có lỗi trong quá trình lấy thông tin bệnh án!");
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000D9380 File Offset: 0x000D7580
		private void chkla_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkla.Checked)
			{
				this.chklb.Checked = false;
				this.chkll.Checked = false;
				this.chklll.Checked = false;
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000D93CC File Offset: 0x000D75CC
		private void chklb_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chklb.Checked)
			{
				this.chkla.Checked = false;
				this.chkll.Checked = false;
				this.chklll.Checked = false;
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000D9418 File Offset: 0x000D7618
		private void chkll_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkll.Checked)
			{
				this.chkla.Checked = false;
				this.chklb.Checked = false;
				this.chklll.Checked = false;
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000D9464 File Offset: 0x000D7664
		private void chklll_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chklll.Checked)
			{
				this.chkla.Checked = false;
				this.chklb.Checked = false;
				this.chkll.Checked = false;
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x000D94B0 File Offset: 0x000D76B0
		private void chkMatDoMem_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkMatDoMem.Checked)
			{
				this.chkMatDoChac.Checked = false;
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x000D94E0 File Offset: 0x000D76E0
		private void chkMatDoChac_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkMatDoChac.Checked)
			{
				this.chkMatDoMem.Checked = false;
			}
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x000D9510 File Offset: 0x000D7710
		private void chkhbGaySutCan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkhbGaySutCan.Checked)
			{
				this.txthbKgDau.Visible = true;
				this.txthbKgSau.Visible = true;
				this.txthbKgDau.Focus();
			}
			else
			{
				this.txthbKgDau.Visible = false;
				this.txthbKgSau.Visible = false;
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x000D9578 File Offset: 0x000D7778
		private void chkRoiLoanTieuHoa_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkRoiLoanTieuHoa.Checked)
			{
				this.txtTinhChatPhan.Visible = true;
				this.txtSoLanDiNgoai.Visible = true;
				this.txtTinhChatPhan.Focus();
			}
			else
			{
				this.txtTinhChatPhan.Visible = false;
				this.txtSoLanDiNgoai.Visible = false;
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000D95E0 File Offset: 0x000D77E0
		private void chkhbDeu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkhbDeu.Checked)
			{
				this.chkhbKhongDeu.Checked = false;
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x000D9610 File Offset: 0x000D7810
		private void chkhbKhongDeu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkhbKhongDeu.Checked)
			{
				this.chkhbDeu.Checked = false;
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x000D9640 File Offset: 0x000D7840
		private void chkkbDaNongAmCo_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkkbDaNongAmCo.Checked)
			{
				this.chkkbDaNongAmKhong.Checked = false;
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x000D9670 File Offset: 0x000D7870
		private void chkkbDaNongAmKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkkbDaNongAmKhong.Checked)
			{
				this.chkkbDaNongAmCo.Checked = false;
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x000D96A0 File Offset: 0x000D78A0
		private void chkkbCungMacMatVangCo_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkkbCungMacMatVangCo.Checked)
			{
				this.chkkbCungMacMatVangKhong.Checked = false;
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x000D96D0 File Offset: 0x000D78D0
		private void chkkbCungMacMatVangKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkkbCungMacMatVangKhong.Checked)
			{
				this.chkkbCungMacMatVangCo.Checked = false;
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x000D9700 File Offset: 0x000D7900
		private void chkkbRunTayCo_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkkbRunTayCo.Checked)
			{
				this.chkkbRunTayKhong.Checked = false;
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x000D9730 File Offset: 0x000D7930
		private void chkkbRunTayKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkkbRunTayKhong.Checked)
			{
				this.chkkbRunTayCo.Checked = false;
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x000D9760 File Offset: 0x000D7960
		private void chkkbNhipTimDeu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkkbNhipTimDeu.Checked)
			{
				this.chkkbNhipTimKhong.Checked = false;
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x000D9790 File Offset: 0x000D7990
		private void chkkbNhipTimKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkkbNhipTimKhong.Checked)
			{
				this.chkkbNhipTimDeu.Checked = false;
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000D97C0 File Offset: 0x000D79C0
		private void chkBenhLyDaDayCo_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkBenhLyDaDayCo.Checked)
			{
				this.chkBenhLyDaDayKhong.Checked = false;
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000D97F0 File Offset: 0x000D79F0
		private void chkBenhLyDaDayKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkBenhLyDaDayKhong.Checked)
			{
				this.chkBenhLyDaDayCo.Checked = false;
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x000D9820 File Offset: 0x000D7A20
		private void chkKinhNguyetDeu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkKinhNguyetDeu.Checked)
			{
				this.chkKinhNguyetKhong.Checked = false;
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x000D9850 File Offset: 0x000D7A50
		private void chkKinhNguyetKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkKinhNguyetKhong.Checked)
			{
				this.chkKinhNguyetDeu.Checked = false;
			}
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x000D9880 File Offset: 0x000D7A80
		private void txtMaLanKham_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x000D98B8 File Offset: 0x000D7AB8
		private void txtMaBN_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x000D98F0 File Offset: 0x000D7AF0
		private void txtNgaySinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x000D9928 File Offset: 0x000D7B28
		private void txtThangSinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x000D9960 File Offset: 0x000D7B60
		private void txtNamSinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000D9996 File Offset: 0x000D7B96
		private void TG_txtNamChanDoanBasedow_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x000D999C File Offset: 0x000D7B9C
		private void txtNgaySinh_Leave(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtNgaySinh.Text))
			{
				if (this.txtNgaySinh.Text.Length > 2)
				{
					Utility.ShowMsg("Ngày sinh phải nhỏ hơn 2 số", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtNgaySinh.Focus();
					this.txtNgaySinh.SelectAll();
				}
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000D9A08 File Offset: 0x000D7C08
		private void txtThangSinh_Leave(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtThangSinh.Text))
			{
				if (this.txtThangSinh.Text.Length > 2)
				{
					Utility.ShowMsg("Tháng phải nhỏ hơn 2 số", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtThangSinh.Focus();
					this.txtThangSinh.SelectAll();
				}
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x000D9A74 File Offset: 0x000D7C74
		private void txtNamSinh_Leave(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtNamSinh.Text))
			{
				if (this.txtNamSinh.Text.Length > 4 || this.txtNamSinh.Text.Length < 4)
				{
					Utility.ShowMsg("Năm sinh phải là 4 số", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtNamSinh.Focus();
					this.txtNamSinh.SelectAll();
				}
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x000D9AF8 File Offset: 0x000D7CF8
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				this.InsertPatient();
				break;
			case action.Update:
				this.UpdatePatient();
				break;
			case action.Delete:
				this.DeletePatient();
				break;
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x000D9B44 File Offset: 0x000D7D44
		private void DeletePatient()
		{
			if (Utility.AcceptQuestion("Bạn có chắc chắn xóa BỆNH ÁN", "Thông Báo", true))
			{
				try
				{
					new Delete().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.txtMaBenhAn.Text)).Execute();
					this.ClearControl();
					this.FindPatientID(this.MaBenhNhanText);
				}
				catch (Exception)
				{
					throw;
				}
			}
			else
			{
				this.FindPatientID(this.MaBenhNhanText);
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x000D9BE0 File Offset: 0x000D7DE0
		private void UpdatePatient()
		{
			SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.InPhieuLog).IsEqualTo(Utility.Int16Dbnull(1)).And(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.Int32Dbnull(this.MaBenhNhanText, -1));
			if (sqlQuery.GetRecordCount() > 0)
			{
				MessageBox.Show("Bệnh án đã được in, vui lòng mở khóa bệnh án để chỉnh sửa");
			}
			else
			{
				try
				{
					SqlQuery sqlQuery2 = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.txtMaBenhAn.Text)).And(KcbBenhAn.Columns.IdBnhan).IsNotEqualTo(Utility.sDbnull(this.txtMaBN.Text, -1));
					if (sqlQuery2.GetRecordCount() > 0)
					{
						MessageBox.Show("Mã bệnh đã được sử dụng, Kiểm tra lại?");
					}
					else
					{
						KcbBenhAn kcbBenhAn = this.CreateBenhAnNgoaiTru();
						kcbBenhAn.Save();
						MessageBox.Show("Sửa thành công");
						if (this.chkDongSauKhiLuu.Checked)
						{
							base.Close();
						}
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x000D9D40 File Offset: 0x000D7F40
		private void InsertPatient()
		{
			try
			{
				if (this.SuaBenhAn)
				{
					if (string.IsNullOrEmpty(this.txtMaBenhAn.Text))
					{
						this.SinhMaBenhAn();
					}
				}
				else
				{
					this.SinhMaBenhAn();
				}
				this.MaBenhAnText = this.txtMaBenhAn.Text;
				SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.txtMaBenhAn.Text));
				if (sqlQuery.GetRecordCount() > 0)
				{
					MessageBox.Show("Mã bệnh đã được sử dụng, Kiểm tra lại?");
				}
				else
				{
					KcbBenhAn kcbBenhAn = this.CreateBenhAnNgoaiTru();
					kcbBenhAn.IsNew = true;
					kcbBenhAn.Save();
					MessageBox.Show("Lưu Thành Công Thông Tin Bệnh Án");
					if (this.chkDongSauKhiLuu.Checked)
					{
						base.Close();
					}
					else
					{
						this.FindPatientID(this.txtMaBN.Text);
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x000D9E54 File Offset: 0x000D8054
		private KcbBenhAn CreateBenhAnNgoaiTru()
		{
			KcbBenhAn kcbBenhAn = new KcbBenhAn();
			KcbBenhAn result;
			try
			{
				if (this.em_Action == action.Update)
				{
					kcbBenhAn.IsLoaded = true;
					kcbBenhAn.MarkOld();
					kcbBenhAn.Id = (long)Utility.Int32Dbnull(this.txtID_BA.Text, -1);
					kcbBenhAn.NgaySua = new DateTime?(globalVariables.SysDate);
					kcbBenhAn.NguoiSua = globalVariables.UserName;
				}
				if (this.em_Action == action.Insert)
				{
					kcbBenhAn.NguoiTao = globalVariables.UserName;
					kcbBenhAn.NgayTao = new DateTime?(globalVariables.SysDate);
				}
				kcbBenhAn.SoBenhAn = Utility.sDbnull(this.txtMaBenhAn.Text, -1);
				kcbBenhAn.IdBnhan = (long)Utility.Int32Dbnull(this.txtMaBN.Text);
				kcbBenhAn.NgaySinh = Utility.sDbnull(this.txtNgaySinh.Text);
				kcbBenhAn.ThangSinh = Utility.sDbnull(this.txtThangSinh.Text);
				kcbBenhAn.DanToc = Utility.sDbnull(this.txtDanToc.Text);
				kcbBenhAn.NoiLamviec = Utility.sDbnull(this.txtNoiLamViec.Text);
				kcbBenhAn.ThongtinLhe = Utility.sDbnull(this.txtThongTinLienHe.Text);
				kcbBenhAn.DthoaiLhe = Utility.sDbnull(this.txtDienThoai.Text);
				kcbBenhAn.CdoanGioithieu = Utility.sDbnull(this.txtChanDoanBanDau.Text);
				kcbBenhAn.NgayKham = new DateTime?(Convert.ToDateTime(this.dtThoiDiemDkKham.Value));
				if (this.chkYTe.Checked)
				{
					kcbBenhAn.YTe = new short?(1);
				}
				else if (this.chkTuDen.Checked)
				{
					kcbBenhAn.YTe = new short?(2);
				}
				else
				{
					kcbBenhAn.YTe = new short?(3);
				}
				kcbBenhAn.TgLlvvMm = new short?(Utility.Int16Dbnull(this.TG_chkldvvMetMoi.Checked ? 1 : 0));
				kcbBenhAn.TgLdvvGsc = new short?(Utility.Int16Dbnull(this.TG_chkldvvGay.Checked ? 1 : 0));
				kcbBenhAn.TgLdvvRct = new short?(Utility.Int16Dbnull(this.TG_chkldvvRCT.Checked ? 1 : 0));
				kcbBenhAn.TgLdvvCt = new short?(Utility.Int16Dbnull(this.TG_chkldvvCoTo.Checked ? 1 : 0));
				kcbBenhAn.TgLdvvMl = new short?(Utility.Int16Dbnull(this.TG_ldvvMatLoi.Checked ? 1 : 0));
				kcbBenhAn.TgLdvvKhac = new short?(Utility.Int16Dbnull(this.TG_chkldvvKhac.Checked ? 1 : 0));
				kcbBenhAn.TgHbQtblNam = Utility.sDbnull(this.TG_txtNamChanDoanBasedow.Text);
				kcbBenhAn.TgHbQtblNoiChanDoan = Utility.sDbnull(this.txtNoiChanDoanBasedow.Text);
				if (this.chkhbDeu.Checked)
				{
					kcbBenhAn.TgHbQtblDieutriDeu = new short?(1);
				}
				else if (this.chkhbKhongDeu.Checked)
				{
					kcbBenhAn.TgHbQtblDieutriDeu = new short?(2);
				}
				else
				{
					kcbBenhAn.TgHbQtblDieutriDeu = new short?(3);
				}
				kcbBenhAn.TgHbQtblThuocDIEUTRI1 = Utility.sDbnull(this.txtThuocDieuTri1.Text);
				kcbBenhAn.TgHbQtblThuocDIEUTRI2 = Utility.sDbnull(this.txtThuocDieuTri2.Text);
				kcbBenhAn.TgHbQtblThuocDIEUTRI3 = Utility.sDbnull(this.txtThuocDieuTri3.Text);
				kcbBenhAn.TgHbQtblThuocDIEUTRI4 = Utility.sDbnull(this.txtThuocDieuTri4.Text);
				kcbBenhAn.TgHbQtblThuocDIEUTRI5 = Utility.sDbnull(this.txtThuocDieuTri5.Text);
				kcbBenhAn.TgHbHtMm = new short?(Utility.Int16Dbnull(this.chkhbMetMoi.Checked ? 1 : 0));
				kcbBenhAn.TgHbHtGsc = new short?(Utility.Int16Dbnull(this.chkhbGaySutCan.Checked ? 1 : 0));
				kcbBenhAn.TgHbHtKgdau = Utility.sDbnull(this.txthbKgDau.Text);
				kcbBenhAn.TgHbHtKgcuoi = Utility.sDbnull(this.txthbKgSau.Text);
				kcbBenhAn.TgHbHtRct = new short?(Utility.Int16Dbnull(this.chkhbRunchantay.Checked ? 1 : 0));
				kcbBenhAn.TgHbHtVtgt = new short?(Utility.Int16Dbnull(this.chkhbVungTGto.Checked ? 1 : 0));
				kcbBenhAn.TgHbHtMl = new short?(Utility.Int16Dbnull(this.chkhbMatLoi.Checked ? 1 : 0));
				kcbBenhAn.TgHbHtNnb = new short?(Utility.Int16Dbnull(this.chkNguoiNongBung.Checked ? 1 : 0));
				kcbBenhAn.TgHbHtRlth = new short?(Utility.Int16Dbnull(this.chkRoiLoanTieuHoa.Checked ? 1 : 0));
				kcbBenhAn.TgHbHtTcp = Utility.sDbnull(this.txtTinhChatPhan.Text);
				kcbBenhAn.TgHbHtSldn = Utility.sDbnull(this.txtSoLanDiNgoai.Text);
				kcbBenhAn.TgHbHtKhac = Utility.sDbnull(this.txthbKhac.Text);
				if (this.chktsbHenPheQuanCo.Checked)
				{
					kcbBenhAn.TgHbTsbHpq = new short?(1);
				}
				else if (this.chktsbHenPheQuanKhong.Checked)
				{
					kcbBenhAn.TgHbTsbHpq = new short?(2);
				}
				else
				{
					kcbBenhAn.TgHbTsbHpq = new short?(3);
				}
				if (this.chkBenhLyDaDayCo.Checked)
				{
					kcbBenhAn.TgHbTsbBldd = new short?(1);
				}
				else if (this.chkBenhLyDaDayKhong.Checked)
				{
					kcbBenhAn.TgHbTsbBldd = new short?(2);
				}
				else
				{
					kcbBenhAn.TgHbTsbBldd = new short?(3);
				}
				if (this.chkKinhNguyetDeu.Checked)
				{
					kcbBenhAn.TgHbTsbKn = new short?(1);
				}
				else if (this.chkKinhNguyetKhong.Checked)
				{
					kcbBenhAn.TgHbTsbKn = new short?(2);
				}
				else
				{
					kcbBenhAn.TgHbTsbKn = new short?(3);
				}
				kcbBenhAn.TgHbTsbKhac = Utility.sDbnull(this.txttsbKhac.Text);
				kcbBenhAn.TgHbTsbBasedow = new short?(Utility.Int16Dbnull(this.chktsgdBasedow.Checked ? 1 : 0));
				kcbBenhAn.TgHbTsbBc = new short?(Utility.Int16Dbnull(this.chktsgdBuouCo.Checked ? 1 : 0));
				kcbBenhAn.TgHbTsbKHAC1 = Utility.sDbnull(this.txttsgdKhac.Text);
				if (this.chkkbDaNongAmCo.Checked)
				{
					kcbBenhAn.TgKbKbDna = new short?(1);
				}
				else if (this.chkkbDaNongAmKhong.Checked)
				{
					kcbBenhAn.TgKbKbDna = new short?(2);
				}
				else
				{
					kcbBenhAn.TgKbKbDna = new short?(3);
				}
				if (this.chkkbCungMacMatVangCo.Checked)
				{
					kcbBenhAn.TgKbKbCmmv = new short?(1);
				}
				else if (this.chkkbCungMacMatVangKhong.Checked)
				{
					kcbBenhAn.TgKbKbCmmv = new short?(2);
				}
				else
				{
					kcbBenhAn.TgKbKbCmmv = new short?(3);
				}
				if (this.chkkbRunTayCo.Checked)
				{
					kcbBenhAn.TgKbKbTr = new short?(1);
				}
				else if (this.chkkbRunTayKhong.Checked)
				{
					kcbBenhAn.TgKbKbTr = new short?(2);
				}
				else
				{
					kcbBenhAn.TgKbKbTr = new short?(3);
				}
				kcbBenhAn.TgKbKbNt = Utility.sDbnull(this.txtkbNhipTim.Text);
				if (this.chkkbNhipTimDeu.Checked)
				{
					kcbBenhAn.TgKbKbNtDeu = new short?(1);
				}
				else if (this.chkkbNhipTimKhong.Checked)
				{
					kcbBenhAn.TgKbKbNtDeu = new short?(2);
				}
				else
				{
					kcbBenhAn.TgKbKbNtDeu = new short?(3);
				}
				kcbBenhAn.TgKbKbTt = Utility.sDbnull(this.txtkbTiengTim.Text);
				kcbBenhAn.TgKbKbLa = new short?(Utility.Int16Dbnull(this.chkla.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbLb = new short?(Utility.Int16Dbnull(this.chklb.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbLl = new short?(Utility.Int16Dbnull(this.chkll.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbLll = new short?(Utility.Int16Dbnull(this.chklll.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbMdm = new short?(Utility.Int16Dbnull(this.chkMatDoMem.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbMdc = new short?(Utility.Int16Dbnull(this.chkMatDoChac.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbBlt = new short?(Utility.Int16Dbnull(this.chkkbBuouLanToa.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbBntp = new short?(Utility.Int16Dbnull(this.chkbhBuouNhanThuyP.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbBntt = new short?(Utility.Int16Dbnull(this.chkhbBuouNhanThuyT.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbBN2T = new short?(Utility.Int16Dbnull(this.chkhbBuouNhan2thuy.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbTtttp = new short?(Utility.Int16Dbnull(this.chkhbThuyP.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbTtttt = new short?(Utility.Int16Dbnull(this.chkThuyT.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbTtltp = new short?(Utility.Int16Dbnull(this.chkhbLTThuyP.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbTtltt = new short?(Utility.Int16Dbnull(this.chkbhLTThuyT.Checked ? 1 : 0));
				kcbBenhAn.TgKbKbMp = Utility.sDbnull(this.txtkbMatPhai.Text);
				kcbBenhAn.TgKbKbMt = Utility.sDbnull(this.txtkbMatTrai.Text);
				kcbBenhAn.TgKbKbHh = Utility.sDbnull(this.txtkbHoHap.Text);
				kcbBenhAn.TgKbKbB = Utility.sDbnull(this.txtkbBung.Text);
				kcbBenhAn.TgKbKbTk = Utility.sDbnull(this.txtkbThanKinh.Text);
				kcbBenhAn.TgKbKbMach = Utility.sDbnull(this.txtMach.Text);
				kcbBenhAn.TgKbKbNhietdo = Utility.sDbnull(this.txtNhietDo.Text);
				kcbBenhAn.TgKbKbHuyetap = Utility.sDbnull(this.txtHuyetApTu.Text);
				kcbBenhAn.TgKbKbNhiptho = Utility.sDbnull(this.txtNhipTho.Text);
				kcbBenhAn.TgKbKbCannang = Utility.sDbnull(this.txtCanNang.Text);
				kcbBenhAn.TgKbKbChieucao = Utility.sDbnull(this.txtChieuCao.Text);
				kcbBenhAn.TgKbKbBmi = Utility.sDbnull(this.txtBMI.Text);
				kcbBenhAn.TrangThai = new short?(Utility.Int16Dbnull(0));
				kcbBenhAn.TgKbKbTtkqcks = Utility.sDbnull(this.txtkbTomTatKQCLSC.Text);
				kcbBenhAn.TgKbKbCdbd = Utility.sDbnull(this.TXTKBChanDoanBD.Text);
				kcbBenhAn.TgKbKbDxl = Utility.sDbnull(this.TXTKBDaXuLy.Text);
				kcbBenhAn.TgKbKbCdrv = Utility.sDbnull(this.txtkbChanDoanRaVien.Text);
				kcbBenhAn.KcbDtriTungay = new DateTime?(Convert.ToDateTime(this.dtDieuTriNgoaiTruTu.Value));
				kcbBenhAn.KcbDtriDenngay = new DateTime?(Convert.ToDateTime(this.dtDieuTriNgoaiTruDen.Value));
				kcbBenhAn.DoiTuong = Utility.sDbnull(this.txtDoiTuong.Text);
				kcbBenhAn.SoBhyt = Utility.sDbnull(this.txtSoBaoHiemYte.Text);
				kcbBenhAn.DiaChi = Utility.sDbnull(this.txtDiaChi.Text);
				kcbBenhAn.NamSinh = new short?(Utility.Int16Dbnull(this.txtNamSinh.Text));
				kcbBenhAn.InPhieuLog = new short?(Utility.Int16Dbnull(0));
				kcbBenhAn.LoaiBenhAn = new short?(Utility.Int16Dbnull(2));
				result = kcbBenhAn;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
				result = kcbBenhAn;
			}
			return result;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x000DAB4C File Offset: 0x000D8D4C
		private void cmdSave_Click_1(object sender, EventArgs e)
		{
			if (this.KiemTraDuLieu())
			{
				this.PerformAction();
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x000DAB70 File Offset: 0x000D8D70
		private bool KiemTraDuLieu()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtMaBN.Text))
			{
				Utility.ShowMsg("Chưa chọn bệnh nhân ", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtMaBN.Focus();
				result = false;
			}
			else if (this.txtMaBN.Text != this.MaBenhNhanText)
			{
				Utility.ShowMsg("Mã bệnh nhân đã bị thay đổi:Chọn lại Bệnh Nhân", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtMaBN.Focus();
				result = false;
			}
			else
			{
				if (this.SuaBenhAn)
				{
					if (this.txtMaBenhAn.Text != "")
					{
						if (globalVariables.SO_BENH_AN == -1)
						{
							return true;
						}
						if (Utility.Int32Dbnull(this.txtMaBenhAn.Text) > globalVariables.SO_BENH_AN)
						{
							Utility.ShowMsg("Số Bệnh án phải nhỏ hơn " + globalVariables.SO_BENH_AN.ToString(), "Thông báo", MessageBoxIcon.Exclamation);
							this.txtMaBenhAn.Focus();
							this.txtMaBenhAn.SelectAll();
							return false;
						}
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x000DACA8 File Offset: 0x000D8EA8
		private void cmdInBenhAn_Click_1(object sender, EventArgs e)
		{
			DataTable dataSource = SPs.KcbThamkhamLaythongtinBenhanNgoaitru(this.txtMaBN.Text).GetDataSet().Tables[0];
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("thamkham_BENH_AN_NGOAITRU_tuyengiap", ref text, ref text2);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("bệnh án", report, true, true);
				report.SetDataSource(dataSource);
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.ShowDialog();
				KcbBenhAn kcbBenhAn = new KcbBenhAn();
				kcbBenhAn.IsLoaded = true;
				kcbBenhAn.MarkOld();
				kcbBenhAn.Id = (long)Utility.Int32Dbnull(this.txtID_BA.Text, -1);
				kcbBenhAn.NgayIn = new DateTime?(globalVariables.SysDate);
				kcbBenhAn.NguoiIn = globalVariables.UserName;
				kcbBenhAn.Save();
			}
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x000DAD90 File Offset: 0x000D8F90
		private void txtMaBenhAn_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
			else
			{
				this.SuaBenhAn = true;
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x000DADD4 File Offset: 0x000D8FD4
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaLanKham.Text.Trim() != "")
			{
				KcbChandoanKetluan kcbChandoanKetluan = new Select(new string[]
				{
					"*"
				}).From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(Utility.Int32Dbnull(this.txtMaLanKham.Text.Trim())).ExecuteSingle<KcbChandoanKetluan>();
				if (kcbChandoanKetluan != null)
				{
					this.txtMaBN.Text = Utility.sDbnull(kcbChandoanKetluan.IdBenhnhan, "");
					this.MaBenhNhanText = this.txtMaBN.Text;
					this.FindPatientID(this.txtMaBN.Text.Trim());
					this.SuaBenhAn = false;
				}
				else
				{
					MessageBox.Show("Cần kết thúc Bệnh nhân trước khi tạo Bệnh án ");
					this.txtMaLanKham.Focus();
				}
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000DAEDC File Offset: 0x000D90DC
		private void AutoDongFrom()
		{
			try
			{
				this.Try2CreateFolder();
				this.AllowTextChanged = false;
				using (StreamReader streamReader = new StreamReader(this.strBenhAn))
				{
					this.chkDongSauKhiLuu.Checked = (streamReader.ReadLine().Trim() == "1");
					streamReader.BaseStream.Flush();
					streamReader.Close();
				}
			}
			catch
			{
			}
			finally
			{
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x000DAF8C File Offset: 0x000D918C
		private void Try2CreateFolder()
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(this.strBenhAn)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(this.strBenhAn));
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x000DAFDC File Offset: 0x000D91DC
		private void chkInSauKhiLuu_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.AllowTextChanged)
				{
					using (StreamWriter streamWriter = new StreamWriter(this.strBenhAn))
					{
						streamWriter.WriteLine(this.chkDongSauKhiLuu.Checked ? "1" : "0");
						streamWriter.Flush();
						streamWriter.Close();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x000DB084 File Offset: 0x000D9284
		private void txtMaBenhAn_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x000DB088 File Offset: 0x000D9288
		private void txtMaBenhAn_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaBenhAn.Text.Trim() != "")
			{
				KcbBenhAn kcbBenhAn = new Select(new string[]
				{
					"*"
				}).From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.Int32Dbnull(this.txtMaBenhAn.Text.Trim())).ExecuteSingle<KcbBenhAn>();
				if (kcbBenhAn != null)
				{
					this.txtMaBN.Text = Utility.sDbnull(kcbBenhAn.IdBnhan, "");
					this.MaBenhNhanText = this.txtMaBN.Text;
					this.FindPatientID(this.txtMaBN.Text.Trim());
					this.SuaBenhAn = false;
				}
				else
				{
					MessageBox.Show("Không Tồn Số Bệnh Án Vừa Nhập ");
					this.txtMaBenhAn.Focus();
				}
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x000DB18D File Offset: 0x000D938D
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.em_Action = action.Delete;
			this.PerformAction();
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x000DB1A0 File Offset: 0x000D93A0
		private void frm_BENHAN_NGOAITRU_TG_KeyDown_1(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInBenhAn.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F1)
			{
				this.txtMaBN.SelectAll();
				this.txtMaBN.Focus();
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x000DB254 File Offset: 0x000D9454
		private void ClearControl()
		{
			this.txtNgaySinh.Clear();
			this.txtThangSinh.Clear();
			this.txtDienThoai.Clear();
			this.txtDanToc.Clear();
			this.txtMaLanKham.Clear();
			this.txtThongTinLienHe.Clear();
			this.txtChanDoanBanDau.Clear();
			this.txtNoiLamViec.Clear();
			foreach (object obj in this.KHAMBENH.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					EditBox editBox = new EditBox();
					editBox = (EditBox)control;
					editBox.Clear();
				}
				if (control is CalendarCombo)
				{
					CalendarCombo calendarCombo = new CalendarCombo();
					calendarCombo = (CalendarCombo)control;
					calendarCombo.NullValue = true;
				}
				if (control is UICheckBox)
				{
					UICheckBox uicheckBox = new UICheckBox();
					uicheckBox = (UICheckBox)control;
					uicheckBox.Checked = false;
				}
				if (control is MaskedEditBox)
				{
					MaskedEditBox maskedEditBox = new MaskedEditBox();
					maskedEditBox = (MaskedEditBox)control;
					maskedEditBox.Clear();
				}
				if (control is RichTextBox)
				{
					RichTextBox richTextBox = new RichTextBox();
					richTextBox = (RichTextBox)control;
					richTextBox.Clear();
				}
			}
			foreach (object obj2 in this.LDVV.Controls)
			{
				Control control = (Control)obj2;
				if (control is EditBox)
				{
					EditBox editBox = new EditBox();
					editBox = (EditBox)control;
					editBox.Clear();
				}
				if (control is CalendarCombo)
				{
					CalendarCombo calendarCombo = new CalendarCombo();
					calendarCombo = (CalendarCombo)control;
					calendarCombo.NullValue = true;
				}
				if (control is UICheckBox)
				{
					UICheckBox uicheckBox = new UICheckBox();
					uicheckBox = (UICheckBox)control;
					uicheckBox.Checked = false;
				}
				if (control is MaskedEditBox)
				{
					MaskedEditBox maskedEditBox = new MaskedEditBox();
					maskedEditBox = (MaskedEditBox)control;
					maskedEditBox.Clear();
				}
				if (control is RichTextBox)
				{
					RichTextBox richTextBox = new RichTextBox();
					richTextBox = (RichTextBox)control;
					richTextBox.Clear();
				}
			}
			foreach (object obj3 in this.HOIBENH.Controls)
			{
				Control control = (Control)obj3;
				if (control is EditBox)
				{
					EditBox editBox = new EditBox();
					editBox = (EditBox)control;
					editBox.Clear();
				}
				if (control is CalendarCombo)
				{
					CalendarCombo calendarCombo = new CalendarCombo();
					calendarCombo = (CalendarCombo)control;
					calendarCombo.NullValue = true;
				}
				if (control is UICheckBox)
				{
					UICheckBox uicheckBox = new UICheckBox();
					uicheckBox = (UICheckBox)control;
					uicheckBox.Checked = false;
				}
				if (control is MaskedEditBox)
				{
					MaskedEditBox maskedEditBox = new MaskedEditBox();
					maskedEditBox = (MaskedEditBox)control;
					maskedEditBox.Clear();
				}
				if (control is RichTextBox)
				{
					RichTextBox richTextBox = new RichTextBox();
					richTextBox = (RichTextBox)control;
					richTextBox.Clear();
				}
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x000DB670 File Offset: 0x000D9870
		private void txtDienThoai_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000DB673 File Offset: 0x000D9873
		private void chkhbMetMoi_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x000DB676 File Offset: 0x000D9876
		private void cmdInBenhAn_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000B1F RID: 2847
		public action em_Action = action.Insert;

		// Token: 0x04000B20 RID: 2848
		private bool SuaBenhAn = false;

		// Token: 0x04000B21 RID: 2849
		private string MaBenhAnText = "";

		// Token: 0x04000B22 RID: 2850
		private string MaBenhNhanText = "";

		// Token: 0x04000B23 RID: 2851
		private string strBenhAn = Application.StartupPath + "\\CAUHINH\\BAn_NTru_DongSauLuu.txt";

		// Token: 0x04000B24 RID: 2852
		private bool AllowTextChanged = false;

		// Token: 0x04000B25 RID: 2853
		public string loaibenhan = "";
	}
}
