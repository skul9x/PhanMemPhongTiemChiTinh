using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UI.Forms.BenhAn.UCs;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BENH_AN
{
	// Token: 0x0200005C RID: 92
	public partial class frm_BENHAN_NGOAITRU : Form
	{
		// Token: 0x06000619 RID: 1561 RVA: 0x000D342C File Offset: 0x000D162C
		public frm_BENHAN_NGOAITRU()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.uc_bant_11 = new uc_bant_1();
			this.uc_bant_21 = new uc_bant_2();
			this.uc_bant_31 = new uc_bant_3();
			this.uc_bant_41 = new uc_bant_4();
			this.tabPage1.Controls.Add(this.uc_bant_11);
			this.tabPage2.Controls.Add(this.uc_bant_21);
			this.tabPage3.Controls.Add(this.uc_bant_31);
			this.tabPage4.Controls.Add(this.uc_bant_41);
			this.uc_bant_11.txtMaBN.KeyDown += this.txtMaBN_KeyDown;
			this.uc_bant_11.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
			this.uc_bant_41.chkkbChanPhaiPXGXGiam.CheckedChanged += this.chkkbChanPhaiPXGXGiam_CheckedChanged;
			this.uc_bant_41.chkkbChanPhaiBinhThuong.CheckedChanged += this.chkkbChanPhaiBinhThuong_CheckedChanged;
			this.uc_bant_41.chkkbChanPhaiTang.CheckedChanged += this.chkkbChanPhaiTang_CheckedChanged;
			this.uc_bant_41.chkkbChanTraiPXGXGiam.CheckedChanged += this.chkkbChanTraiPXGXGiam_CheckedChanged;
			this.uc_bant_41.chkkbChanTraiBinhThuong.CheckedChanged += this.chkkbChanTraiBinhThuong_CheckedChanged;
			this.uc_bant_41.chkkbChanTraiTang.CheckedChanged += this.chkkbChanTraiTang_CheckedChanged;
			this.uc_bant_31.chkhbDeu.CheckedChanged += this.chkhbDeu_CheckedChanged;
			this.uc_bant_31.chkhbKhongDeu.CheckedChanged += this.chkhbKhongDeu_CheckedChanged;
			this.uc_bant_31.chkhbTiemInsulin.CheckedChanged += this.chkhbTiemInsulin_CheckedChanged;
			this.uc_bant_31.chkhbGaySutCan.CheckedChanged += this.chkhbGaySutCan_CheckedChanged;
			this.uc_bant_31.chkhbKhat.CheckedChanged += this.chkhbKhat_CheckedChanged;
			this.uc_bant_31.chkhbDai.CheckedChanged += this.chkhbDai_CheckedChanged;
			this.uc_bant_31.chktsbNhoiMauCoTim.CheckedChanged += this.chktsbNhoiMauCoTim_CheckedChanged;
			this.uc_bant_31.chktsbTBMN.CheckedChanged += this.chktsbTBMN_CheckedChanged;
			this.uc_bant_41.chkkbMatNuocCo.CheckedChanged += this.chkkbMatNuocCo_CheckedChanged;
			this.uc_bant_41.chkkbMatNuocKhong.CheckedChanged += this.chkkbMatNuocKhong_CheckedChanged;
			this.uc_bant_41.chkkbXuatHuetDuoiDaCo.CheckedChanged += this.chkkbXuatHuetDuoiDaCo_CheckedChanged;
			this.uc_bant_41.chkkbXuatHuyetDuoiDaKhong.CheckedChanged += this.chkkbXuatHuyetDuoiDaKhong_CheckedChanged;
			this.uc_bant_41.chkkbPhuCo.CheckedChanged += this.chkkbPhuCo_CheckedChanged;
			this.uc_bant_41.chkkbPhuKhong.CheckedChanged += this.chkkbPhuKhong_CheckedChanged;
			this.uc_bant_41.chkkbNhipTimDeu.CheckedChanged += this.chkkbNhipTimDeu_CheckedChanged;
			this.uc_bant_41.chkkbNhipTimKhong.CheckedChanged += this.chkkbNhipTimKhong_CheckedChanged;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.uc_bant_11.txtMaBenhAn.KeyDown += this.txtMaBenhAn_KeyDown;
			this.uc_bant_11.cmdSearch.Click += this.cmdSearch_Click;
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000D3838 File Offset: 0x000D1A38
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.txtMaBenhAn_KeyDown(this.uc_bant_11.txtMaBenhAn, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000D3854 File Offset: 0x000D1A54
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._BenhAnProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x000D3874 File Offset: 0x000D1A74
		private void txtMaBN_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
				if (this.uc_bant_11.txtMaBN.Text.Trim() != "")
				{
					string text = this.uc_bant_11.txtMaBN.Text.Trim();
					this.ClearControl();
					this.uc_bant_11.txtMaBN.Text = text;
					this.FindPatientID(this.uc_bant_11.txtMaBN.Text.Trim());
				}
				else
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập mã bệnh nhân trước khi nhấn Enter để tìm kiếm", true);
				}
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000D3954 File Offset: 0x000D1B54
		private void LayThongTinBenhNhan(string id_benhnhan)
		{
			try
			{
				DataTable dataTable = SPs.KcbLaythongtinBenhnhan(new long?((long)Utility.Int32Dbnull(id_benhnhan, 0))).GetDataSet().Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					this.uc_bant_11.txtDiaChi.Text = Utility.sDbnull(dataTable.Rows[0][VKcbLuotkham.Columns.DiaChi], "");
					this.uc_bant_11.txtHoTen.Text = Utility.sDbnull(dataTable.Rows[0][VKcbLuotkham.Columns.TenBenhnhan], "");
					this.uc_bant_11.txtNamSinh.Text = Utility.sDbnull(dataTable.Rows[0][VKcbLuotkham.Columns.NamSinh], "");
					this.uc_bant_11.cboGioiTinh.SelectedValue = Utility.sDbnull(dataTable.Rows[0][VKcbLuotkham.Columns.GioiTinh], "");
					this.uc_bant_11.txtNgheNghiep.Text = Utility.sDbnull(dataTable.Rows[0][VKcbLuotkham.Columns.NgheNghiep], "");
					this.uc_bant_11.dtThoiDiemDkKham.Text = Utility.sDbnull(dataTable.Rows[0][VKcbLuotkham.Columns.NgayTiepdon]);
					this.uc_bant_11.txtDanToc.Text = Utility.sDbnull(VKcbLuotkham.Columns.DanToc);
					this.strIdBenhnhan = id_benhnhan;
					this.uc_bant_11.txtDoiTuong.Text = Utility.sDbnull(dataTable.Rows[0][VKcbLuotkham.Columns.MaDoituongKcb].ToString());
					this.uc_bant_11.dtInsToDate.Text = dataTable.Rows[0][VKcbLuotkham.Columns.NgayketthucBhyt].ToString();
					this.uc_bant_11.txtSoBaoHiemYte.Text = Utility.sDbnull(dataTable.Rows[0][VKcbLuotkham.Columns.MatheBhyt].ToString());
				}
				else
				{
					MessageBox.Show("Không tồn tại mã bệnh nhân vừa nhập");
					this.uc_bant_11.txtMaBN.Focus();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tìm kiếm thông tin BN:\n" + ex.Message);
				this.uc_bant_11.txtMaBN.Focus();
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000D3BEC File Offset: 0x000D1DEC
		private void FindPatientID(string id_benhnhan)
		{
			this.LayThongTinBenhNhan(this.uc_bant_11.txtMaBN.Text);
			this.uc_bant_41.dtDieuTriNgoaiTruTu.Value = (this.uc_bant_41.dtDieuTriNgoaiTruDen.Value = DateTime.Now);
			try
			{
				KcbBenhAn kcbBenhAn = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.sDbnull(this.uc_bant_11.txtMaBN.Text)).ExecuteSingle<KcbBenhAn>();
				if (kcbBenhAn != null)
				{
					this.m_enAct = action.Update;
					this.LayDulieubenh_an(kcbBenhAn);
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bệnh nhân đã có Bệnh án-->Sửa", true);
					this.Text = string.Format("Bạn đang thực hiện sửa Bệnh án Đái tháo đường cho Bệnh nhân Id={0} -  Mã lượt khám={1} - Số BA={2} - Id BA={3}", new object[]
					{
						this.uc_bant_11.txtMaBN.Text,
						this.uc_bant_11.txtMaLanKham.Text,
						this.uc_bant_11.txtMaBenhAn.Text,
						this.uc_bant_11.txtID_BA.Text
					});
					this.uc_bant_11.txtNgaySinh.Focus();
					this.MaBenhAnText = this.uc_bant_11.txtMaBenhAn.Text;
					this.cmdInBenhAn.Enabled = true;
				}
				else
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bệnh nhân chưa đã có Bệnh án-->Thêm mới", true);
					this.Text = string.Format("Bạn đang thực hiện tạo Bệnh án Đái tháo đường cho Bệnh nhân Id={0} -  Mã lượt khám={1} ", this.uc_bant_11.txtMaBN.Text, this.uc_bant_11.txtMaLanKham.Text);
					this.m_enAct = action.Insert;
					this.uc_bant_11.txtMaBenhAn.Clear();
					this.uc_bant_11.txtNgaySinh.Focus();
					this.cmdInBenhAn.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x000D3E1C File Offset: 0x000D201C
		private void frm_BENHAN_NGOAITRU_Load(object sender, EventArgs e)
		{
			if (this.uc_bant_11.txtMaBN.Text.Trim() == "")
			{
				this.uc_bant_11.txtMaBN.SelectAll();
				this.uc_bant_11.txtMaBN.Focus();
			}
			else
			{
				this.SinhMaBenhAn();
				this.strIdBenhnhan = this.uc_bant_11.txtMaBN.Text;
				this.LayThongTinBenhNhan(this.uc_bant_11.txtMaBN.Text);
				this.uc_bant_41.dtDieuTriNgoaiTruTu.Value = (this.uc_bant_41.dtDieuTriNgoaiTruDen.Value = DateTime.Now);
				if (this.m_enAct == action.Insert)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bệnh nhân chưa đã có Bệnh án-->Thêm mới", true);
					this.Text = string.Format("Bạn đang thực hiện tạo Bệnh án Đái tháo đường cho Bệnh nhân Id={0} -  Mã lượt khám={1}", this.uc_bant_11.txtMaBN.Text, this.uc_bant_11.txtMaLanKham.Text);
					this.cmdInBenhAn.Enabled = false;
					this.uc_bant_11.txtMaBenhAn.Focus();
				}
				if (this.m_enAct == action.Update)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bệnh nhân đã có Bệnh án-->Sửa", true);
					this.Text = string.Format("Bạn đang thực hiện tạo Bệnh án Đái tháo đường cho Bệnh nhân Id={0} -  Mã lượt khám={1}", this.uc_bant_11.txtMaBN.Text, this.uc_bant_11.txtMaLanKham.Text);
					this.LayDulieubenh_an(null);
					this.cmdInBenhAn.Enabled = true;
					this.MaBenhAnText = this.uc_bant_11.txtMaBenhAn.Text;
					this.uc_bant_11.txtMaBenhAn.Focus();
				}
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x000D4000 File Offset: 0x000D2200
		private void SinhMaBenhAn()
		{
			if (this.m_enAct == action.Insert)
			{
				this.uc_bant_11.txtMaBenhAn.Text = THU_VIEN_CHUNG.SinhMaBenhAn(this.loaibenhan);
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x000D403C File Offset: 0x000D223C
		private void LayDulieubenh_an(KcbBenhAn objBenhAnNgoaiTru)
		{
			try
			{
				if (objBenhAnNgoaiTru == null)
				{
					objBenhAnNgoaiTru = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.Int32Dbnull(this.uc_bant_11.txtMaBN.Text.Trim())).ExecuteSingle<KcbBenhAn>();
				}
				if (objBenhAnNgoaiTru != null)
				{
					this.m_enAct = action.Update;
					this.uc_bant_11.txtID_BA.Text = Utility.sDbnull(objBenhAnNgoaiTru.Id, "");
					this.uc_bant_11.txtMaBenhAn.Text = Utility.sDbnull(objBenhAnNgoaiTru.SoBenhAn, -1);
					this.uc_bant_11.txtMaBN.Text = Utility.sDbnull(objBenhAnNgoaiTru.IdBnhan, "");
					this.uc_bant_11.txtNgaySinh.Text = Utility.sDbnull(objBenhAnNgoaiTru.NgaySinh, "");
					this.uc_bant_11.txtThangSinh.Text = Utility.sDbnull(objBenhAnNgoaiTru.ThangSinh, "");
					this.uc_bant_11.txtDanToc.Text = Utility.sDbnull(objBenhAnNgoaiTru.DanToc, "");
					this.uc_bant_11.txtNoiLamViec.Text = Utility.sDbnull(objBenhAnNgoaiTru.NoiLamviec, "");
					this.uc_bant_11.txtThongTinLienHe.Text = Utility.sDbnull(objBenhAnNgoaiTru.ThongtinLhe, "");
					this.uc_bant_11.txtDienThoai.Text = Utility.sDbnull(objBenhAnNgoaiTru.DthoaiLhe, "");
					this.uc_bant_11.txtChanDoanBanDau.Text = Utility.sDbnull(objBenhAnNgoaiTru.CdoanGioithieu, "");
					this.uc_bant_11.chkYTe.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.YTe) == 1);
					this.uc_bant_11.chkTuDen.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.YTe) == 2);
					this.uc_bant_11.dtThoiDiemDkKham.Value = Convert.ToDateTime(objBenhAnNgoaiTru.NgayKham);
					this.uc_bant_21.chkldvvMetMoi.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.LdoVaovienMm) == 1);
					this.uc_bant_21.chkldvvGay.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.LdoVaovienGsc) == 1);
					this.uc_bant_21.chkldvvKhat.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.LdoVaovienKndn) == 1);
					this.uc_bant_21.chkldvvGiamThiLuc.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.LdoVaovienGtl) == 1);
					this.uc_bant_21.chkldvvKhac.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.LdoVaovienKhac) == 1);
					this.uc_bant_31.txtNamChanDoanDTD.Text = Utility.sDbnull(objBenhAnNgoaiTru.HbNam, "");
					this.uc_bant_31.txtNoiChanDoanDTD.Text = Utility.sDbnull(objBenhAnNgoaiTru.HbNoiCdoan, "");
					this.uc_bant_31.chkhbDeu.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HbDieuTri) == 1);
					this.uc_bant_31.chkhbKhongDeu.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HbDieuTri) == 2);
					this.uc_bant_31.chkhbTiemInsulin.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HbTiemInsulin) == 1);
					this.uc_bant_31.txtLuongInsulin.Text = Utility.sDbnull(objBenhAnNgoaiTru.HbInsulin1, "");
					this.uc_bant_31.txthbCachDungInsulin.Text = Utility.sDbnull(objBenhAnNgoaiTru.HbInsulin2, "");
					this.uc_bant_31.txthbThuocHaDuongHuyet.Text = Utility.sDbnull(objBenhAnNgoaiTru.HbThuochaDuonghuyet, "");
					this.uc_bant_31.txthbThuocHaHA.Text = Utility.sDbnull(objBenhAnNgoaiTru.HbHa, "");
					this.uc_bant_31.txthbThuocRLLP.Text = Utility.sDbnull(objBenhAnNgoaiTru.HbRllp, "");
					this.uc_bant_31.txthbThuocChongDong.Text = Utility.sDbnull(objBenhAnNgoaiTru.HbThuocChongdong, "");
					this.uc_bant_31.chkhbMetMoi.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HtaiMm) == 1);
					this.uc_bant_31.chkhbGaySutCan.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HtaiGaysc) == 1);
					this.uc_bant_31.txthbKgDau.Text = Utility.sDbnull(objBenhAnNgoaiTru.HtaiKgDau, "");
					this.uc_bant_31.txthbKgSau.Text = Utility.sDbnull(objBenhAnNgoaiTru.HtaiKgSau, "");
					this.uc_bant_31.chkhbKhat.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HtaiKhatnhieu) == 1);
					this.uc_bant_31.txthbSoLanUongNuoc.Text = Utility.sDbnull(objBenhAnNgoaiTru.HtaiUong, "");
					this.uc_bant_31.chkhbDai.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HtaiDainhieu) == 1);
					this.uc_bant_31.txthbSoLanDai.Text = Utility.sDbnull(objBenhAnNgoaiTru.HtaiDai, "");
					this.uc_bant_31.chkhbGiamThiLuc.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HtaiGiamtl) == 1);
					this.uc_bant_31.chkhbKhac.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.HtaiKhac) == 1);
					this.uc_bant_31.chktsbChuaPhatHienBenh.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.TsbBtChuaphathien) == 1);
					this.uc_bant_31.chktsbNhoiMauCoTim.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.TsbBtNhoimaucotim) == 1);
					this.uc_bant_31.txttsbNamNhoiMauCoTim.Text = Utility.sDbnull(objBenhAnNgoaiTru.TsbBtNamNmct, "");
					this.uc_bant_31.chktsbTBMN.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.TsbBtTbmn) == 1);
					this.uc_bant_31.txttsbNamTBMN.Text = Utility.sDbnull(objBenhAnNgoaiTru.TsbBtNamTbmn, "");
					this.uc_bant_31.txttsbTangHuyetAp.Text = Utility.sDbnull(objBenhAnNgoaiTru.TsbHaNam, "");
					this.uc_bant_31.txttsbHAmax.Text = Utility.sDbnull(objBenhAnNgoaiTru.TsbHaMax, "");
					this.uc_bant_31.chktsbDeConLonHon4000.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.TsbBtCON4000) == 1);
					this.uc_bant_31.txttsbKhac.Text = Utility.sDbnull(objBenhAnNgoaiTru.TsbBtKhac, "");
					this.uc_bant_31.chktsbDTD.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.TsgdDtd) == 1);
					this.uc_bant_31.chktsbTangHuyetAp.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.TsgdTanghuyetap) == 1);
					this.uc_bant_31.chktsgdNhoiMauCoTim.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.TsgdNhoimaucotim) == 1);
					this.uc_bant_31.txttsgdKhac.Text = Utility.sDbnull(objBenhAnNgoaiTru.TsgdKhac, "");
					this.uc_bant_41.chkkbMatNuocCo.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbMatnuoc) == 1);
					this.uc_bant_41.chkkbMatNuocKhong.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbMatnuoc) == 2);
					this.uc_bant_41.chkkbXuatHuetDuoiDaCo.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbXuathuyet) == 1);
					this.uc_bant_41.chkkbXuatHuyetDuoiDaKhong.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbXuathuyet) == 2);
					this.uc_bant_41.chkkbPhuCo.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbPhu) == 1);
					this.uc_bant_41.chkkbPhuKhong.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbPhu) == 2);
					this.uc_bant_41.txtkbKhac.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbToanthanKhac);
					this.uc_bant_41.txtkbNhipTim.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbNhiptim);
					this.uc_bant_41.chkkbNhipTimDeu.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbTthaiNhiptim) == 1);
					this.uc_bant_41.chkkbNhipTimKhong.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbTthaiNhiptim) == 2);
					this.uc_bant_41.txtkbTiengTim.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbTiengtim);
					this.uc_bant_41.txtkbHoHap.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbHohap);
					this.uc_bant_41.txtkbBung.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbBung);
					this.uc_bant_41.chkkbChanPhaiPXGXGiam.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbChanphai) == 1);
					this.uc_bant_41.chkkbChanPhaiBinhThuong.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbChanphai) == 2);
					this.uc_bant_41.chkkbChanPhaiTang.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbChanphai) == 3);
					this.uc_bant_41.txtkbChanPhaiKhac.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbChanphaiKhac);
					this.uc_bant_41.chkkbChanTraiPXGXGiam.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbChantrai) == 1);
					this.uc_bant_41.chkkbChanTraiBinhThuong.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbChantrai) == 2);
					this.uc_bant_41.chkkbChanTraiTang.Checked = (Utility.Int16Dbnull(objBenhAnNgoaiTru.KcbChantrai) == 3);
					this.uc_bant_41.txtkbChanTraiKhac.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbChantraiKhac);
					this.uc_bant_41.txtkbMatPhai.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbMatphai);
					this.uc_bant_41.txtkbMatTrai.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbMattrai);
					this.uc_bant_41.txtkbRangHamMat.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbRanghammat);
					this.uc_bant_41.txtkbKhac1.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbTkinhKhac);
					this.uc_bant_41.txtMach.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbMach, "");
					this.uc_bant_41.txtNhietDo.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbNhietdo);
					this.uc_bant_41.txtHuyetApTu.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbHuyetap1);
					this.uc_bant_41.txtHuyetApDen.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbHuyetap2);
					this.uc_bant_41.txtNhipTho.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbNhiptho);
					this.uc_bant_41.txtCanNang.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbCannang);
					this.uc_bant_41.txtChieuCao.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbChieucao);
					this.uc_bant_41.txtBMI.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbBmi);
					this.uc_bant_41.txtkbTomTatKQCLSC.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbTomtatClsChinh);
					this.uc_bant_41.TXTKBChanDoanBD.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbCdoanBdau);
					this.uc_bant_41.TXTKBDaXuLy.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbDaXly);
					this.uc_bant_41.txtkbChanDoanRaVien.Text = Utility.sDbnull(objBenhAnNgoaiTru.KcbCdoanRavien);
					this.uc_bant_41.dtDieuTriNgoaiTruTu.Value = Convert.ToDateTime(objBenhAnNgoaiTru.KcbDtriTungay);
					this.uc_bant_41.dtDieuTriNgoaiTruDen.Value = Convert.ToDateTime(objBenhAnNgoaiTru.KcbDtriDenngay);
					this.uc_bant_41.txtQuaTrinhBenhLy.Text = Utility.sDbnull(objBenhAnNgoaiTru.TkbaQtrinhBenhlyDbienCls);
					this.uc_bant_41.txtTomTatCLS.Text = Utility.sDbnull(objBenhAnNgoaiTru.TkbaPphapDtri);
					this.uc_bant_41.txtBenhChinh.Text = Utility.sDbnull(objBenhAnNgoaiTru.TenBenhChinh);
					this.uc_bant_41.txtBenhPhu.Text = Utility.sDbnull(objBenhAnNgoaiTru.TenBenhPhu);
					this.uc_bant_41.txtPPDT.Text = Utility.sDbnull(objBenhAnNgoaiTru.TkbaPphapDtri);
					this.uc_bant_41.txtTrangThaiRaVien.Text = Utility.sDbnull(objBenhAnNgoaiTru.TkbaTtRavien);
					this.uc_bant_41.txtHuongTiepTheo.Text = Utility.sDbnull(objBenhAnNgoaiTru.TkbaHuongTtTieptheo);
					this.uc_bant_11.txtDoiTuong.Text = Utility.sDbnull(objBenhAnNgoaiTru.DoiTuong);
					this.uc_bant_11.txtSoBaoHiemYte.Text = Utility.sDbnull(objBenhAnNgoaiTru.SoBhyt);
					this.uc_bant_11.txtDiaChi.Text = Utility.sDbnull(objBenhAnNgoaiTru.DiaChi);
					if (Utility.sDbnull(objBenhAnNgoaiTru.NguoiTao, "") != "")
					{
					}
					this.Text = string.Format("Bạn đang thực hiện sửa Bệnh án Đái tháo đường cho Bệnh nhân Id={0} -  Mã lượt khám={1} - Số BA={2} - Id BA={3}", new object[]
					{
						this.uc_bant_11.txtMaBN.Text,
						this.uc_bant_11.txtMaLanKham.Text,
						this.uc_bant_11.txtMaBenhAn.Text,
						this.uc_bant_11.txtID_BA.Text
					});
				}
				else
				{
					this.m_enAct = action.Insert;
					this.Text = string.Format("Bạn đang thực hiện sửa Bệnh án Đái tháo đường cho Bệnh nhân Id={0} -  Mã lượt khám={1} - Số BA={2} - Id BA={3}", new object[]
					{
						this.uc_bant_11.txtMaBN.Text,
						this.uc_bant_11.txtMaLanKham.Text,
						this.uc_bant_11.txtMaBenhAn.Text,
						this.uc_bant_11.txtID_BA.Text
					});
					MessageBox.Show("Không lấy được thông tin bệnh án");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tìm kiếm thông tin BN:\n" + ex.Message);
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x000D4EC8 File Offset: 0x000D30C8
		private void chkkbChanPhaiPXGXGiam_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbChanPhaiPXGXGiam.Checked)
			{
				this.uc_bant_41.chkkbChanPhaiBinhThuong.Checked = false;
				this.uc_bant_41.chkkbChanPhaiTang.Checked = false;
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000D4F14 File Offset: 0x000D3114
		private void chkkbChanPhaiBinhThuong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbChanPhaiBinhThuong.Checked)
			{
				this.uc_bant_41.chkkbChanPhaiPXGXGiam.Checked = false;
				this.uc_bant_41.chkkbChanPhaiTang.Checked = false;
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x000D4F60 File Offset: 0x000D3160
		private void chkkbChanPhaiTang_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbChanPhaiTang.Checked)
			{
				this.uc_bant_41.chkkbChanPhaiPXGXGiam.Checked = false;
				this.uc_bant_41.chkkbChanPhaiBinhThuong.Checked = false;
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000D4FAC File Offset: 0x000D31AC
		private void chkkbChanTraiPXGXGiam_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbChanTraiPXGXGiam.Checked)
			{
				this.uc_bant_41.chkkbChanTraiBinhThuong.Checked = false;
				this.uc_bant_41.chkkbChanTraiTang.Checked = false;
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x000D4FF8 File Offset: 0x000D31F8
		private void chkkbChanTraiBinhThuong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbChanTraiBinhThuong.Checked)
			{
				this.uc_bant_41.chkkbChanTraiPXGXGiam.Checked = false;
				this.uc_bant_41.chkkbChanTraiTang.Checked = false;
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000D5044 File Offset: 0x000D3244
		private void chkkbChanTraiTang_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbChanTraiTang.Checked)
			{
				this.uc_bant_41.chkkbChanTraiPXGXGiam.Checked = false;
				this.uc_bant_41.chkkbChanTraiBinhThuong.Checked = false;
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x000D5090 File Offset: 0x000D3290
		private void chkhbDeu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_31.chkhbDeu.Checked)
			{
				this.uc_bant_31.chkhbKhongDeu.Checked = false;
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000D50C8 File Offset: 0x000D32C8
		private void chkhbKhongDeu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_31.chkhbKhongDeu.Checked)
			{
				this.uc_bant_31.chkhbDeu.Checked = false;
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000D5100 File Offset: 0x000D3300
		private void chkhbTiemInsulin_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_31.chkhbTiemInsulin.Checked)
			{
				this.uc_bant_31.txtLuongInsulin.Visible = true;
				this.uc_bant_31.txthbCachDungInsulin.Visible = true;
				this.uc_bant_31.txtLuongInsulin.Focus();
			}
			else
			{
				this.uc_bant_31.txtLuongInsulin.Visible = false;
				this.uc_bant_31.txthbCachDungInsulin.Visible = false;
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000D5184 File Offset: 0x000D3384
		private void chkhbGaySutCan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_31.chkhbGaySutCan.Checked)
			{
				this.uc_bant_31.txthbKgDau.Visible = true;
				this.uc_bant_31.txthbKgSau.Visible = true;
				this.uc_bant_31.txthbKgDau.Focus();
			}
			else
			{
				this.uc_bant_31.txthbKgDau.Visible = false;
				this.uc_bant_31.txthbKgSau.Visible = false;
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x000D5208 File Offset: 0x000D3408
		private void chkhbKhat_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_31.chkhbKhat.Checked)
			{
				this.uc_bant_31.txthbSoLanUongNuoc.Visible = true;
				this.uc_bant_31.txthbSoLanUongNuoc.Focus();
			}
			else
			{
				this.uc_bant_31.txthbSoLanUongNuoc.Visible = false;
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x000D5268 File Offset: 0x000D3468
		private void chkhbDai_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_31.chkhbDai.Checked)
			{
				this.uc_bant_31.txthbSoLanDai.Visible = true;
				this.uc_bant_31.txthbSoLanDai.Focus();
			}
			else
			{
				this.uc_bant_31.txthbSoLanDai.Visible = false;
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x000D52C8 File Offset: 0x000D34C8
		private void frm_BENHAN_NGOAITRU_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
				this.cmdInBenhAn.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F1)
			{
				this.tabControl1.SelectedTab = this.tabPage1;
				this.uc_bant_11.txtMaBN.SelectAll();
				this.uc_bant_11.txtMaBN.Focus();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.tabControl1.SelectedTab = this.tabPage2;
				this.uc_bant_21.chkldvvMetMoi.Focus();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.tabControl1.SelectedTab = this.tabPage3;
				this.uc_bant_31.txtNamChanDoanDTD.SelectAll();
				this.uc_bant_31.txtNamChanDoanDTD.Focus();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.tabControl1.SelectedTab = this.tabPage4;
				this.uc_bant_41.txtkbNhipTim.SelectAll();
				this.uc_bant_41.txtkbNhipTim.Focus();
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x000D5468 File Offset: 0x000D3668
		private void chktsbNhoiMauCoTim_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_31.chktsbNhoiMauCoTim.Checked)
			{
				this.uc_bant_31.txttsbNamNhoiMauCoTim.Visible = true;
				this.uc_bant_31.txttsbNamNhoiMauCoTim.Focus();
			}
			else
			{
				this.uc_bant_31.txttsbNamNhoiMauCoTim.Visible = false;
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000D54C8 File Offset: 0x000D36C8
		private void chktsbTBMN_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_31.chktsbTBMN.Checked)
			{
				this.uc_bant_31.txttsbNamTBMN.Visible = true;
				this.uc_bant_31.txttsbNamTBMN.Focus();
			}
			else
			{
				this.uc_bant_31.txttsbNamTBMN.Visible = false;
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x000D5528 File Offset: 0x000D3728
		private void chkkbMatNuocCo_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbMatNuocCo.Checked)
			{
				this.uc_bant_41.chkkbMatNuocKhong.Checked = false;
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000D5560 File Offset: 0x000D3760
		private void chkkbMatNuocKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbMatNuocKhong.Checked)
			{
				this.uc_bant_41.chkkbMatNuocCo.Checked = false;
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000D5598 File Offset: 0x000D3798
		private void chkkbXuatHuetDuoiDaCo_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbXuatHuetDuoiDaCo.Checked)
			{
				this.uc_bant_41.chkkbXuatHuyetDuoiDaKhong.Checked = false;
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000D55D0 File Offset: 0x000D37D0
		private void chkkbXuatHuyetDuoiDaKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbXuatHuyetDuoiDaKhong.Checked)
			{
				this.uc_bant_41.chkkbXuatHuetDuoiDaCo.Checked = false;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x000D5608 File Offset: 0x000D3808
		private void chkkbPhuCo_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbPhuCo.Checked)
			{
				this.uc_bant_41.chkkbPhuKhong.Checked = false;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000D5640 File Offset: 0x000D3840
		private void chkkbPhuKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbPhuKhong.Checked)
			{
				this.uc_bant_41.chkkbPhuCo.Checked = false;
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000D5678 File Offset: 0x000D3878
		private void chkkbNhipTimDeu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbNhipTimDeu.Checked)
			{
				this.uc_bant_41.chkkbNhipTimKhong.Checked = false;
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000D56B0 File Offset: 0x000D38B0
		private void chkkbNhipTimKhong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.uc_bant_41.chkkbNhipTimKhong.Checked)
			{
				this.uc_bant_41.chkkbNhipTimDeu.Checked = false;
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000D56E8 File Offset: 0x000D38E8
		private void PerformAction()
		{
			switch (this.m_enAct)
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

		// Token: 0x0600063A RID: 1594 RVA: 0x000D5734 File Offset: 0x000D3934
		private void DeletePatient()
		{
			if (Utility.AcceptQuestion("Bạn có chắc chắn xóa BỆNH ÁN", "Thông Báo", true))
			{
				try
				{
					new Delete().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.uc_bant_11.txtMaBenhAn.Text)).Execute();
					this.m_enAct = action.Insert;
					this.uc_bant_11.txtID_BA.Clear();
					this.uc_bant_11.txtMaBenhAn.Clear();
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn đã xóa bệnh án cho bệnh nhân thành công", false);
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000D57FC File Offset: 0x000D39FC
		private void UpdatePatient()
		{
			SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.InPhieuLog).IsEqualTo(Utility.Int16Dbnull(1)).And(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.Int32Dbnull(this.strIdBenhnhan, -1));
			if (sqlQuery.GetRecordCount() > 0)
			{
				MessageBox.Show("Bệnh nhân này đã được in bệnh án ngoại trú, vui lòng mở khóa bệnh án để chỉnh sửa");
			}
			else
			{
				try
				{
					SqlQuery sqlQuery2 = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.uc_bant_11.txtMaBenhAn.Text)).And(KcbBenhAn.Columns.IdBnhan).IsNotEqualTo(Utility.sDbnull(this.uc_bant_11.txtMaBN.Text, -1));
					if (sqlQuery2.GetRecordCount() > 0)
					{
						MessageBox.Show(string.Format("Mã bệnh án {0} đã được sử dụng cho bệnh nhân khác. Mời bạn kiểm tra lại", this.uc_bant_11.txtMaBenhAn.Text));
					}
					else
					{
						KcbBenhAn kcbBenhAn = this.CreateBenhAnNgoaiTru();
						kcbBenhAn.Save();
						MessageBox.Show("Sửa bệnh án thành công");
						if (PropertyLib._BenhAnProperties.Tudongthoatformngaysaukhiluu)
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

		// Token: 0x0600063C RID: 1596 RVA: 0x000D5974 File Offset: 0x000D3B74
		private void InsertPatient()
		{
			try
			{
				if (string.IsNullOrEmpty(this.uc_bant_11.txtMaBenhAn.Text))
				{
					this.SinhMaBenhAn();
				}
				this.MaBenhAnText = this.uc_bant_11.txtMaBenhAn.Text;
				SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.uc_bant_11.txtMaBenhAn.Text));
				if (sqlQuery.GetRecordCount() > 0)
				{
					MessageBox.Show("Mã bệnh án đã được sử dụng, Kiểm tra lại?");
				}
				else
				{
					KcbBenhAn kcbBenhAn = this.CreateBenhAnNgoaiTru();
					kcbBenhAn.IsNew = true;
					kcbBenhAn.Save();
					MessageBox.Show("Lưu bệnh án thành công");
					if (PropertyLib._BenhAnProperties.Tudongthoatformngaysaukhiluu)
					{
						base.Close();
					}
					else
					{
						this.FindPatientID(this.uc_bant_11.txtMaBN.Text);
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x000D5A80 File Offset: 0x000D3C80
		private KcbBenhAn CreateBenhAnNgoaiTru()
		{
			KcbBenhAn kcbBenhAn = new KcbBenhAn();
			KcbBenhAn result;
			try
			{
				if (this.m_enAct == action.Update)
				{
					kcbBenhAn = ReadOnlyRecord<KcbBenhAn>.FetchByID(this.uc_bant_11.txtID_BA.Text);
					kcbBenhAn.IsNew = false;
					kcbBenhAn.MarkOld();
					kcbBenhAn.NgaySua = new DateTime?(globalVariables.SysDate);
					kcbBenhAn.NguoiSua = globalVariables.UserName;
				}
				if (this.m_enAct == action.Insert)
				{
					kcbBenhAn.NguoiTao = globalVariables.UserName;
					kcbBenhAn.NgayTao = new DateTime?(globalVariables.SysDate);
				}
				kcbBenhAn.SoBenhAn = Utility.sDbnull(this.uc_bant_11.txtMaBenhAn.Text, -1);
				kcbBenhAn.LoaiBa = Utility.sDbnull(this.loaibenhan);
				kcbBenhAn.MaLuotkham = Utility.sDbnull(this.uc_bant_11.txtMaLanKham.Text);
				kcbBenhAn.IdBnhan = (long)Utility.Int32Dbnull(this.uc_bant_11.txtMaBN.Text);
				kcbBenhAn.NgaySinh = Utility.sDbnull(this.uc_bant_11.txtNgaySinh.Text);
				kcbBenhAn.ThangSinh = Utility.sDbnull(this.uc_bant_11.txtThangSinh.Text);
				kcbBenhAn.DanToc = Utility.sDbnull(this.uc_bant_11.txtDanToc.Text);
				kcbBenhAn.NoiLamviec = Utility.sDbnull(this.uc_bant_11.txtNoiLamViec.Text);
				kcbBenhAn.ThongtinLhe = Utility.sDbnull(this.uc_bant_11.txtThongTinLienHe.Text);
				kcbBenhAn.DthoaiLhe = Utility.sDbnull(this.uc_bant_11.txtDienThoai.Text);
				kcbBenhAn.CdoanGioithieu = Utility.sDbnull(this.uc_bant_11.txtChanDoanBanDau.Text);
				kcbBenhAn.NgayKham = new DateTime?(Convert.ToDateTime(this.uc_bant_11.dtThoiDiemDkKham.Value));
				if (this.uc_bant_11.chkYTe.Checked)
				{
					kcbBenhAn.YTe = new short?(1);
				}
				else if (this.uc_bant_11.chkTuDen.Checked)
				{
					kcbBenhAn.YTe = new short?(2);
				}
				else
				{
					kcbBenhAn.YTe = new short?(3);
				}
				kcbBenhAn.LdoVaovienMm = new short?(Utility.Int16Dbnull(this.uc_bant_21.chkldvvMetMoi.Checked ? 1 : 0));
				kcbBenhAn.LdoVaovienGsc = new short?(Utility.Int16Dbnull(this.uc_bant_21.chkldvvGay.Checked ? 1 : 0));
				kcbBenhAn.LdoVaovienKndn = new short?(Utility.Int16Dbnull(this.uc_bant_21.chkldvvKhat.Checked ? 1 : 0));
				kcbBenhAn.LdoVaovienGtl = new short?(Utility.Int16Dbnull(this.uc_bant_21.chkldvvGiamThiLuc.Checked ? 1 : 0));
				kcbBenhAn.LdoVaovienKhac = new short?(Utility.Int16Dbnull(this.uc_bant_21.chkldvvKhac.Checked ? 1 : 0));
				kcbBenhAn.HbNam = Utility.sDbnull(this.uc_bant_31.txtNamChanDoanDTD.Text);
				kcbBenhAn.HbNoiCdoan = Utility.sDbnull(this.uc_bant_31.txtNoiChanDoanDTD.Text);
				if (this.uc_bant_31.chkhbDeu.Checked)
				{
					kcbBenhAn.HbDieuTri = new short?(1);
				}
				else if (this.uc_bant_31.chkhbKhongDeu.Checked)
				{
					kcbBenhAn.HbDieuTri = new short?(2);
				}
				else
				{
					kcbBenhAn.HbDieuTri = new short?(3);
				}
				kcbBenhAn.HbTiemInsulin = new short?(Utility.Int16Dbnull(this.uc_bant_31.chkhbTiemInsulin.Checked ? 1 : 0));
				kcbBenhAn.HbInsulin1 = Utility.sDbnull(this.uc_bant_31.txtLuongInsulin.Text);
				kcbBenhAn.HbInsulin2 = Utility.sDbnull(this.uc_bant_31.txthbCachDungInsulin.Text);
				kcbBenhAn.HbThuochaDuonghuyet = Utility.sDbnull(this.uc_bant_31.txthbThuocHaDuongHuyet.Text);
				kcbBenhAn.HbHa = Utility.sDbnull(this.uc_bant_31.txthbThuocHaHA.Text);
				kcbBenhAn.HbRllp = Utility.sDbnull(this.uc_bant_31.txthbThuocRLLP.Text);
				kcbBenhAn.HbThuocChongdong = Utility.sDbnull(this.uc_bant_31.txthbThuocChongDong.Text);
				kcbBenhAn.HtaiMm = new short?(Utility.Int16Dbnull(this.uc_bant_31.chkhbMetMoi.Checked ? 1 : 0));
				kcbBenhAn.HtaiGaysc = new short?(Utility.Int16Dbnull(this.uc_bant_31.chkhbGaySutCan.Checked ? 1 : 0));
				kcbBenhAn.HtaiKgDau = Utility.sDbnull(this.uc_bant_31.txthbKgDau.Text);
				kcbBenhAn.HtaiKgSau = Utility.sDbnull(this.uc_bant_31.txthbKgSau.Text);
				kcbBenhAn.HtaiKhatnhieu = new short?(Utility.Int16Dbnull(this.uc_bant_31.chkhbKhat.Checked ? 1 : 0));
				kcbBenhAn.HtaiUong = Utility.sDbnull(this.uc_bant_31.txthbSoLanUongNuoc.Text);
				kcbBenhAn.HtaiDainhieu = new short?(Utility.Int16Dbnull(this.uc_bant_31.chkhbDai.Checked ? 1 : 0));
				kcbBenhAn.HtaiDai = Utility.sDbnull(this.uc_bant_31.txthbSoLanDai.Text);
				kcbBenhAn.HtaiGiamtl = new short?(Utility.Int16Dbnull(this.uc_bant_31.chkhbGiamThiLuc.Checked ? 1 : 0));
				kcbBenhAn.HtaiKhac = Utility.sDbnull(this.uc_bant_31.chkhbKhac.Checked ? 1 : 0);
				kcbBenhAn.TsbBtChuaphathien = new short?(Utility.Int16Dbnull(this.uc_bant_31.chktsbChuaPhatHienBenh.Checked ? 1 : 0));
				kcbBenhAn.TsbBtNhoimaucotim = new short?(Utility.Int16Dbnull(this.uc_bant_31.chktsbNhoiMauCoTim.Checked ? 1 : 0));
				kcbBenhAn.TsbBtNamNmct = Utility.sDbnull(this.uc_bant_31.txttsbNamNhoiMauCoTim.Text);
				kcbBenhAn.TsbBtTbmn = new short?(Utility.Int16Dbnull(this.uc_bant_31.chktsbTBMN.Checked ? 1 : 0));
				kcbBenhAn.TsbBtNamTbmn = Utility.sDbnull(this.uc_bant_31.txttsbNamTBMN.Text);
				kcbBenhAn.TsbHaNam = Utility.sDbnull(this.uc_bant_31.txttsbTangHuyetAp.Text);
				kcbBenhAn.TsbHaMax = Utility.sDbnull(this.uc_bant_31.txttsbHAmax.Text);
				kcbBenhAn.TsbBtCON4000 = new short?(Utility.Int16Dbnull(this.uc_bant_31.chktsbDeConLonHon4000.Checked ? 1 : 0));
				kcbBenhAn.TsbBtKhac = Utility.sDbnull(this.uc_bant_31.txttsbKhac.Text);
				kcbBenhAn.TsgdDtd = new short?(Utility.Int16Dbnull(this.uc_bant_31.chktsbDTD.Checked ? 1 : 0));
				kcbBenhAn.TsgdTanghuyetap = new short?(Utility.Int16Dbnull(this.uc_bant_31.chktsbTangHuyetAp.Checked ? 1 : 0));
				kcbBenhAn.TsgdNhoimaucotim = new short?(Utility.Int16Dbnull(this.uc_bant_31.chktsgdNhoiMauCoTim.Checked ? 1 : 0));
				kcbBenhAn.TsgdKhac = Utility.sDbnull(this.uc_bant_31.txttsgdKhac.Text);
				if (this.uc_bant_41.chkkbMatNuocCo.Checked)
				{
					kcbBenhAn.KcbMatnuoc = new short?(1);
				}
				else if (this.uc_bant_41.chkkbMatNuocKhong.Checked)
				{
					kcbBenhAn.KcbMatnuoc = new short?(2);
				}
				else
				{
					kcbBenhAn.KcbMatnuoc = new short?(3);
				}
				if (this.uc_bant_41.chkkbXuatHuetDuoiDaCo.Checked)
				{
					kcbBenhAn.KcbXuathuyet = new short?(1);
				}
				else if (this.uc_bant_41.chkkbXuatHuyetDuoiDaKhong.Checked)
				{
					kcbBenhAn.KcbXuathuyet = new short?(2);
				}
				else
				{
					kcbBenhAn.KcbXuathuyet = new short?(3);
				}
				if (this.uc_bant_41.chkkbPhuCo.Checked)
				{
					kcbBenhAn.KcbPhu = new short?(1);
				}
				else if (this.uc_bant_41.chkkbPhuKhong.Checked)
				{
					kcbBenhAn.KcbPhu = new short?(2);
				}
				else
				{
					kcbBenhAn.KcbPhu = new short?(3);
				}
				kcbBenhAn.KcbToanthanKhac = Utility.sDbnull(this.uc_bant_41.txtkbKhac.Text);
				kcbBenhAn.KcbNhiptim = Utility.sDbnull(this.uc_bant_41.txtkbNhipTim.Text);
				if (this.uc_bant_41.chkkbNhipTimDeu.Checked)
				{
					kcbBenhAn.KcbTthaiNhiptim = new short?(1);
				}
				else if (this.uc_bant_41.chkkbNhipTimKhong.Checked)
				{
					kcbBenhAn.KcbTthaiNhiptim = new short?(2);
				}
				else
				{
					kcbBenhAn.KcbTthaiNhiptim = new short?(3);
				}
				kcbBenhAn.KcbTiengtim = Utility.sDbnull(this.uc_bant_41.txtkbTiengTim.Text);
				kcbBenhAn.KcbHohap = Utility.sDbnull(this.uc_bant_41.txtkbHoHap.Text);
				kcbBenhAn.KcbBung = Utility.sDbnull(this.uc_bant_41.txtkbBung.Text);
				if (this.uc_bant_41.chkkbChanPhaiPXGXGiam.Checked)
				{
					kcbBenhAn.KcbChanphai = new short?(1);
				}
				else if (this.uc_bant_41.chkkbChanPhaiBinhThuong.Checked)
				{
					kcbBenhAn.KcbChanphai = new short?(2);
				}
				else if (this.uc_bant_41.chkkbChanPhaiTang.Checked)
				{
					kcbBenhAn.KcbChanphai = new short?(3);
				}
				else
				{
					kcbBenhAn.KcbChanphai = new short?(0);
				}
				kcbBenhAn.KcbChanphaiKhac = Utility.sDbnull(this.uc_bant_41.txtkbChanPhaiKhac.Text);
				if (this.uc_bant_41.chkkbChanTraiPXGXGiam.Checked)
				{
					kcbBenhAn.KcbChantrai = new short?(1);
				}
				else if (this.uc_bant_41.chkkbChanTraiBinhThuong.Checked)
				{
					kcbBenhAn.KcbChantrai = new short?(2);
				}
				else if (this.uc_bant_41.chkkbChanTraiTang.Checked)
				{
					kcbBenhAn.KcbChantrai = new short?(3);
				}
				else
				{
					kcbBenhAn.KcbChantrai = new short?(0);
				}
				kcbBenhAn.KcbChantraiKhac = Utility.sDbnull(this.uc_bant_41.txtkbChanTraiKhac.Text);
				kcbBenhAn.KcbMatphai = Utility.sDbnull(this.uc_bant_41.txtkbMatPhai.Text);
				kcbBenhAn.KcbMattrai = Utility.sDbnull(this.uc_bant_41.txtkbMatTrai.Text);
				kcbBenhAn.KcbRanghammat = Utility.sDbnull(this.uc_bant_41.txtkbRangHamMat.Text);
				kcbBenhAn.KcbTkinhKhac = Utility.sDbnull(this.uc_bant_41.txtkbKhac1.Text);
				kcbBenhAn.KcbMach = Utility.sDbnull(this.uc_bant_41.txtMach.Text);
				kcbBenhAn.KcbNhietdo = Utility.sDbnull(this.uc_bant_41.txtNhietDo.Text);
				kcbBenhAn.KcbHuyetap1 = Utility.sDbnull(this.uc_bant_41.txtHuyetApTu.Text);
				kcbBenhAn.KcbHuyetap2 = Utility.sDbnull(this.uc_bant_41.txtHuyetApDen.Text);
				kcbBenhAn.KcbNhiptho = Utility.sDbnull(this.uc_bant_41.txtNhipTho.Text);
				kcbBenhAn.KcbCannang = Utility.sDbnull(this.uc_bant_41.txtCanNang.Text);
				kcbBenhAn.KcbChieucao = Utility.sDbnull(this.uc_bant_41.txtChieuCao.Text);
				kcbBenhAn.KcbBmi = Utility.sDbnull(this.uc_bant_41.txtBMI.Text);
				kcbBenhAn.TrangThai = new short?(0);
				kcbBenhAn.KcbTomtatClsChinh = Utility.sDbnull(this.uc_bant_41.txtkbTomTatKQCLSC.Text);
				kcbBenhAn.KcbCdoanBdau = Utility.sDbnull(this.uc_bant_41.TXTKBChanDoanBD.Text);
				kcbBenhAn.KcbDaXly = Utility.sDbnull(this.uc_bant_41.TXTKBDaXuLy.Text);
				kcbBenhAn.KcbCdoanRavien = Utility.sDbnull(this.uc_bant_41.txtkbChanDoanRaVien.Text);
				kcbBenhAn.KcbDtriTungay = new DateTime?(Convert.ToDateTime(this.uc_bant_41.dtDieuTriNgoaiTruTu.Value));
				kcbBenhAn.KcbDtriDenngay = new DateTime?(Convert.ToDateTime(this.uc_bant_41.dtDieuTriNgoaiTruDen.Value));
				kcbBenhAn.TkbaQtrinhBenhlyDbienCls = Utility.sDbnull(this.uc_bant_41.txtQuaTrinhBenhLy.Text);
				kcbBenhAn.TkbaPphapDtri = Utility.sDbnull(this.uc_bant_41.txtTomTatCLS.Text);
				kcbBenhAn.TenBenhChinh = Utility.sDbnull(this.uc_bant_41.txtBenhChinh.Text);
				kcbBenhAn.TenBenhPhu = Utility.sDbnull(this.uc_bant_41.txtBenhPhu.Text);
				kcbBenhAn.TkbaPphapDtri = Utility.sDbnull(this.uc_bant_41.txtPPDT.Text);
				kcbBenhAn.TkbaTtRavien = Utility.sDbnull(this.uc_bant_41.txtTrangThaiRaVien.Text);
				kcbBenhAn.TkbaHuongTtTieptheo = Utility.sDbnull(this.uc_bant_41.txtHuongTiepTheo.Text);
				kcbBenhAn.DoiTuong = Utility.sDbnull(this.uc_bant_11.txtDoiTuong.Text);
				kcbBenhAn.SoBhyt = Utility.sDbnull(this.uc_bant_11.txtSoBaoHiemYte.Text);
				kcbBenhAn.DiaChi = Utility.sDbnull(this.uc_bant_11.txtDiaChi.Text);
				kcbBenhAn.NamSinh = new short?(Utility.Int16Dbnull(this.uc_bant_11.txtNamSinh.Text));
				kcbBenhAn.InPhieuLog = new short?(Utility.Int16Dbnull(0));
				kcbBenhAn.LoaiBenhAn = new short?(Utility.Int16Dbnull(1));
				result = kcbBenhAn;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tạo dữ liệu bệnh án ngoại trú", ex);
				result = null;
			}
			return result;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000D695C File Offset: 0x000D4B5C
		private void cmdSave_Click_1(object sender, EventArgs e)
		{
			if (this.KiemTraDuLieu())
			{
				this.PerformAction();
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x000D6980 File Offset: 0x000D4B80
		private bool KiemTraDuLieu()
		{
			Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			bool result;
			if (string.IsNullOrEmpty(this.uc_bant_11.txtMaBN.Text))
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Thông tin mã bệnh nhân không được để trống", true);
				this.uc_bant_11.txtMaBN.Focus();
				result = false;
			}
			else if (this.uc_bant_11.txtMaBN.Text != this.strIdBenhnhan)
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Mã bệnh nhân đã bị thay đổi-->Mời bạn nhập lại mã bệnh nhân và nhấn phím Enter để nạp lại thông tin", true);
				this.uc_bant_11.txtMaBN.Focus();
				result = false;
			}
			else
			{
				if (this.m_enAct == action.Update)
				{
					if (this.uc_bant_11.txtMaBenhAn.Text == "")
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn đang ở chế độ sửa thông tin nên Mã bệnh án không được phép để trống", true);
						this.uc_bant_11.txtMaBenhAn.Focus();
						return false;
					}
				}
				if (Utility.Int32Dbnull(this.uc_bant_11.txtMaBenhAn.Text) <= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_SO_BENH_AN", false), -1))
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Số Bệnh án phải lớn hơn số khởi tạo: " + THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_SO_BENH_AN", false), true);
					this.uc_bant_11.txtMaBenhAn.Focus();
					this.uc_bant_11.txtMaBenhAn.SelectAll();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x000D6B5C File Offset: 0x000D4D5C
		private void cmdInBenhAn_Click_1(object sender, EventArgs e)
		{
			DataTable dataTable = SPs.KcbThamkhamLaythongtinBenhanNgoaitru(this.uc_bant_11.txtMaBN.Text).GetDataSet().Tables[0];
			THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_BENH_AN_NGOAITRU");
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport("thamkham_BENH_AN_NGOAITRU", ref pVal, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("bệnh án", report, true, true);
				report.SetDataSource(dataTable);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = "thamkham_BENH_AN_NGOAITRU";
				Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(report, "sTitleReport", pVal);
				Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.ShowDialog();
				KcbBenhAn kcbBenhAn = new KcbBenhAn();
				kcbBenhAn.IsLoaded = true;
				kcbBenhAn.MarkOld();
				kcbBenhAn.Id = (long)Utility.Int32Dbnull(this.uc_bant_11.txtID_BA.Text, -1);
				kcbBenhAn.NgayIn = new DateTime?(globalVariables.SysDate);
				kcbBenhAn.NguoiIn = globalVariables.UserName;
				kcbBenhAn.Save();
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000D6CD8 File Offset: 0x000D4ED8
		private void txtMaBenhAn_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x000D6D10 File Offset: 0x000D4F10
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
				if (this.uc_bant_11.txtMaLanKham.Text.Trim() != "")
				{
					string text = this.uc_bant_11.txtMaLanKham.Text.Trim();
					this.ClearControl();
					this.uc_bant_11.txtMaLanKham.Text = text;
					KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.Int32Dbnull(this.uc_bant_11.txtMaLanKham.Text.Trim())).ExecuteSingle<KcbLuotkham>();
					if (kcbLuotkham != null)
					{
						this.uc_bant_11.txtMaBN.Text = Utility.sDbnull(kcbLuotkham.IdBenhnhan, "");
						this.strIdBenhnhan = this.uc_bant_11.txtMaBN.Text;
						this.FindPatientID(this.uc_bant_11.txtMaBN.Text.Trim());
					}
					else
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Mã lần khám không tồn tại-->Mời bạn kiểm tra lại", true);
						this.uc_bant_11.txtMaLanKham.Focus();
					}
				}
				else
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập mã lượt khám trước khi nhấn Enter để tìm kiếm", true);
				}
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000D6EAF File Offset: 0x000D50AF
		private void txtMaLanKham_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x000D6EB4 File Offset: 0x000D50B4
		private void txtMaBN_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x000D6EEC File Offset: 0x000D50EC
		private void txtNgaySinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000D6F24 File Offset: 0x000D5124
		private void txtThangSinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000D6F5C File Offset: 0x000D515C
		private void txtNamSinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000D6F94 File Offset: 0x000D5194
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

		// Token: 0x06000649 RID: 1609 RVA: 0x000D6FE4 File Offset: 0x000D51E4
		private void txtMaBenhAn_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x000D6FE8 File Offset: 0x000D51E8
		private void txtMaBenhAn_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
				if (this.uc_bant_11.txtMaBenhAn.Text.Trim() != "")
				{
					string text = this.uc_bant_11.txtMaBenhAn.Text.Trim();
					this.ClearControl();
					this.uc_bant_11.txtMaBenhAn.Text = text;
					KcbBenhAn kcbBenhAn = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.Int32Dbnull(this.uc_bant_11.txtMaBenhAn.Text.Trim())).ExecuteSingle<KcbBenhAn>();
					if (kcbBenhAn != null)
					{
						this.uc_bant_11.txtMaBN.Text = Utility.sDbnull(kcbBenhAn.IdBnhan, "");
						this.strIdBenhnhan = this.uc_bant_11.txtMaBN.Text;
						this.FindPatientID(this.uc_bant_11.txtMaBN.Text.Trim());
					}
					else
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Không tìm được Bệnh án theo số bạn nhập ", true);
						this.uc_bant_11.txtMaBenhAn.Focus();
					}
				}
				else
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập số bệnh án nếu muốn tìm kiếm", true);
				}
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000D7185 File Offset: 0x000D5385
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Delete;
			this.PerformAction();
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x000D7198 File Offset: 0x000D5398
		private void ClearControlOfUc(Control parent)
		{
			try
			{
				foreach (object obj in parent.Controls)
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
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000D7314 File Offset: 0x000D5514
		private void ClearControl()
		{
			this.uc_bant_11.txtNgaySinh.Clear();
			this.uc_bant_11.txtThangSinh.Clear();
			this.uc_bant_11.txtDienThoai.Clear();
			this.uc_bant_11.txtDanToc.Clear();
			this.uc_bant_11.txtThongTinLienHe.Clear();
			this.uc_bant_11.txtChanDoanBanDau.Clear();
			this.uc_bant_11.txtNoiLamViec.Clear();
			this.ClearControlOfUc(this.uc_bant_11);
			this.ClearControlOfUc(this.uc_bant_21);
			this.ClearControlOfUc(this.uc_bant_31);
			this.ClearControlOfUc(this.uc_bant_41);
		}

		// Token: 0x04000B07 RID: 2823
		private readonly string strBenhAn = Application.StartupPath + "\\CAUHINH\\BAn_NTru_DongSauLuu.txt";

		// Token: 0x04000B08 RID: 2824
		private bool AllowTextChanged = false;

		// Token: 0x04000B09 RID: 2825
		private string MaBenhAnText = "";

		// Token: 0x04000B0A RID: 2826
		public string loaibenhan = "";

		// Token: 0x04000B0B RID: 2827
		public action m_enAct = action.Insert;

		// Token: 0x04000B0C RID: 2828
		private string strIdBenhnhan = "";

		// Token: 0x04000B0D RID: 2829
		private string strMaluotkham = "";

		// Token: 0x04000B0E RID: 2830
		public uc_bant_1 uc_bant_11;

		// Token: 0x04000B0F RID: 2831
		public uc_bant_2 uc_bant_21;

		// Token: 0x04000B10 RID: 2832
		public uc_bant_3 uc_bant_31;

		// Token: 0x04000B11 RID: 2833
		public uc_bant_4 uc_bant_41;
	}
}
