using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VMS.HIS.BA.Forms
{
	// Token: 0x02000003 RID: 3
	public partial class FrmHoSoCayThuocTranhThai : Form
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002110 File Offset: 0x00000310
		public FrmHoSoCayThuocTranhThai()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtpngaythuchien.Value = (this.dtpngaykham.Value = globalVariables.SysDate);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000217C File Offset: 0x0000037C
		private void LayThongTinBenhNhan()
		{
			this.txtidbenhnhan.Visible = globalVariables.IsAdmin;
			DataTable dataTable = SPs.KcbLaythongtinBenhnhan(new long?(this.Idbenhnhan)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.txtsohoso.Text = dataTable.Rows[0]["ma_luotkham"].ToString();
				this.txtidbenhnhan.Text = dataTable.Rows[0]["id_benhnhan"].ToString();
				this.txthovaten.Text = dataTable.Rows[0]["ten_benhnhan"].ToString();
				this.txtdiachi.Text = dataTable.Rows[0]["dia_chi"].ToString();
				this.txtnamsinh.Text = dataTable.Rows[0]["nam_sinh"].ToString();
				this.txtdienthoai.Text = dataTable.Rows[0]["dienthoai_lienhe"].ToString();
				this.txtgioitinh.Text = dataTable.Rows[0]["gioi_tinh"].ToString();
				this.txtsobenhan.Text = dataTable.Rows[0]["so_benh_an"].ToString();
				this.dtpngaykham.Value = Convert.ToDateTime(dataTable.Rows[0]["ngay_tiepdon"].ToString());
				this.txtchong_diachi.Text = dataTable.Rows[0]["dia_chi"].ToString();
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002364 File Offset: 0x00000564
		private void FrmHoSoCayThuocTranhThai_Load(object sender, EventArgs e)
		{
			this.LayThongTinBenhNhan();
			string loaibenhan = this.Loaibenhan;
			if (loaibenhan != null)
			{
				if (!(loaibenhan == "CTT"))
				{
					if (!(loaibenhan == "THV"))
					{
						if (!(loaibenhan == "DDC"))
						{
							if (loaibenhan == "TQC")
							{
								this.tabHosothuoctranhthai.TabVisible = false;
								this.tabDatdungcu.TabVisible = false;
								this.tabthaoquetranhthai.TabVisible = true;
								this.tabthaovong.TabVisible = false;
								this.Text = "BỆNH ÁN THÁO QUE CẤY";
							}
						}
						else
						{
							this.tabHosothuoctranhthai.TabVisible = false;
							this.tabDatdungcu.TabVisible = true;
							this.tabthaoquetranhthai.TabVisible = false;
							this.tabthaovong.TabVisible = false;
							this.Text = "BỆNH ÁN ĐẶT DỤNG CỤ";
						}
					}
					else
					{
						this.tabHosothuoctranhthai.TabVisible = false;
						this.tabDatdungcu.TabVisible = false;
						this.tabthaoquetranhthai.TabVisible = false;
						this.tabthaovong.TabVisible = true;
						this.Text = "BỆNH ÁN THÁO VÒNG";
					}
				}
				else
				{
					this.tabHosothuoctranhthai.TabVisible = true;
					this.tabDatdungcu.TabVisible = false;
					this.tabthaoquetranhthai.TabVisible = false;
					this.tabthaovong.TabVisible = false;
					this.Text = "BỆNH ÁN CẤY THUỐC";
				}
			}
			if (this.EmAction == action.Insert)
			{
				this.SinhMaBenhAn();
				this.cmdPrint.Enabled = false;
				this.txtsobenhan.Enabled = true;
			}
			if (this.EmAction == action.Update)
			{
				this.txtsobenhan.Enabled = false;
				this.LayDuLieuBenhAn();
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000252C File Offset: 0x0000072C
		private void LayDuLieuBenhAn()
		{
			string loaibenhan = this.Loaibenhan;
			if (loaibenhan != null)
			{
				if (loaibenhan == "CTT")
				{
					this.LoadThongTinBenhAn_CTT();
					return;
				}
				if (loaibenhan == "THV")
				{
					this.LoadThongTinBenhAn_THV();
					return;
				}
				if (loaibenhan == "DDC")
				{
					this.LoadThongTinBenhAn_DDC();
					return;
				}
				if (loaibenhan == "TQC")
				{
					this.LoadThongTinBenhAn_TQC();
					return;
				}
			}
			this.LoadThongTinBenhAn_CTT();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000025A8 File Offset: 0x000007A8
		private void LoadThongTinBenhAn_TQC()
		{
			KcbBaThaoquecay kcbBaThaoquecay = new Select(new string[]
			{
				"*"
			}).From(KcbBaThaoquecay.Schema).Where(KcbBaThaoquecay.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtidbenhnhan.Text.Trim())).ExecuteSingle<KcbBaThaoquecay>();
			if (kcbBaThaoquecay != null)
			{
				this.txtidbenhan.Text = Utility.sDbnull(kcbBaThaoquecay.Id, -1);
				this.txtidbenhnhan.Text = Utility.sDbnull(kcbBaThaoquecay.IdBenhnhan, -1);
				this.txtsobenhan.Text = Utility.sDbnull(kcbBaThaoquecay.MaLuotkham, -1);
				this.txtsobenhan.Text = Utility.sDbnull(kcbBaThaoquecay.SoBenhAn, -1);
				this.txtvanhoa.Text = Utility.sDbnull(kcbBaThaoquecay.VanHoa, -1);
				this.txtnghenghiep.Text = Utility.sDbnull(kcbBaThaoquecay.NgheNghiep, -1);
				this.txtdienthoai.Text = Utility.sDbnull(kcbBaThaoquecay.DienThoai, -1);
				this.txtchong_hoten.Text = Utility.sDbnull(kcbBaThaoquecay.ChongHovaten, -1);
				this.txtchong_diachi.Text = Utility.sDbnull(kcbBaThaoquecay.ChongDiachi, -1);
				this.txtchong_vanhoa.Text = Utility.sDbnull(kcbBaThaoquecay.ChongVanhoa, -1);
				this.txtchong_nghenghiep.Text = Utility.sDbnull(kcbBaThaoquecay.ChongNghenghiep, -1);
				this.txttq_solanmangthai.Text = Utility.sDbnull(kcbBaThaoquecay.SkSolanmangthai, "");
				this.txttq_solansaythai.Text = Utility.sDbnull(kcbBaThaoquecay.SkSolansaythai, "");
				this.txttq_naohut.Text = Utility.sDbnull(kcbBaThaoquecay.SkSolannaohut, "");
				this.txttq_solande.Text = Utility.sDbnull(kcbBaThaoquecay.SkSolande, "");
				this.txttq_socongai.Text = Utility.sDbnull(kcbBaThaoquecay.SkSocongai, "");
				this.txttq_socontrai.Text = Utility.sDbnull(kcbBaThaoquecay.SkSocontrai, "");
				this.txttq_lancothaigannhat.Text = Utility.sDbnull(kcbBaThaoquecay.SkLancothaigannhat, "");
				this.txttq_ngaydaukykinh.Text = Utility.sDbnull(kcbBaThaoquecay.PkNgaykkc, "");
				this.txttq_tinhtrangkinhnguyet.Text = Utility.sDbnull(kcbBaThaoquecay.PkTinhtrangkinh, "");
				this.txttq_benhphukhac.Text = Utility.sDbnull(kcbBaThaoquecay.PkBenhphukhoakhac, "");
				this.txttq_bpttdadung.Text = Utility.sDbnull(kcbBaThaoquecay.KhBpttdadung, "");
				this.txttq_bpttdangdung.Text = Utility.sDbnull(kcbBaThaoquecay.KhBpttdangdung, "");
				this.txttq_cannang.Text = Utility.sDbnull(kcbBaThaoquecay.KttCannang, "");
				this.txttq_mach.Text = Utility.sDbnull(kcbBaThaoquecay.KttMach, "");
				this.txttq_huyetap.Text = Utility.sDbnull(kcbBaThaoquecay.KttHuyetap, "");
				this.txttq_tim.Text = Utility.sDbnull(kcbBaThaoquecay.KttTim, "");
				this.txttq_phoi.Text = Utility.sDbnull(kcbBaThaoquecay.KttPhoi, "");
				this.txttq_tieuhoa.Text = Utility.sDbnull(kcbBaThaoquecay.KttTieuhoa, "");
				this.txttq_phukhoadamac.Text = Utility.sDbnull(kcbBaThaoquecay.BtBenhphukhoa, "");
				this.txttq_thuocdtri.Text = Utility.sDbnull(kcbBaThaoquecay.BtThuocdadtribenh, "");
				this.txttq_diungthuoc.Text = Utility.sDbnull(kcbBaThaoquecay.BtDiungthuoc, "");
				this.txttq_thuocdadtri.Text = Utility.sDbnull(kcbBaThaoquecay.BtThuocdadtridiung, "");
				this.txttq_benhnoikhoa.Text = Utility.sDbnull(kcbBaThaoquecay.BtBenhnoikhoa, "");
				this.txttq_sieuam.Text = Utility.sDbnull(kcbBaThaoquecay.XnSieuam, "");
				this.txttq_huyethoc.Text = Utility.sDbnull(kcbBaThaoquecay.XnHuyethoc, "");
				this.txttq_sinhhoa.Text = Utility.sDbnull(kcbBaThaoquecay.XnSinhhoa, "");
				this.txttq_nuoctieu.Text = Utility.sDbnull(kcbBaThaoquecay.XnNuoctieu, "");
				this.txttq_quecayhethan.Text = Utility.sDbnull(kcbBaThaoquecay.LdQuehethan, "");
				this.txttq_tacdungphu.Text = Utility.sDbnull(kcbBaThaoquecay.LdTacdungphu, "");
				this.txttq_lydokhac.Text = Utility.sDbnull(kcbBaThaoquecay.LdKhac, "");
				this.dtptq_ngaycay.Value = Convert.ToDateTime(kcbBaThaoquecay.QtcNgaycay);
				this.txttq_nguoicay.Text = Utility.sDbnull(kcbBaThaoquecay.QtcNguoicay, "");
				this.txttq_vitricay.Text = Utility.sDbnull(kcbBaThaoquecay.QtcVitricay, "");
				this.txttq_qtrinhthao.Text = Utility.sDbnull(kcbBaThaoquecay.Quatrinhthao, "");
				this.txttq_xutri.Text = Utility.sDbnull(kcbBaThaoquecay.Xutri, "");
				this.txttq_tinhtrangsauthao.Text = Utility.sDbnull(kcbBaThaoquecay.TinhtrangSauthao, "");
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002B4C File Offset: 0x00000D4C
		private void LoadThongTinBenhAn_DDC()
		{
			KcbBaDatdungcu kcbBaDatdungcu = new Select(new string[]
			{
				"*"
			}).From(KcbBaDatdungcu.Schema).Where(KcbBaDatdungcu.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtidbenhnhan.Text.Trim())).ExecuteSingle<KcbBaDatdungcu>();
			if (kcbBaDatdungcu != null)
			{
				this.txtidbenhan.Text = Utility.sDbnull(kcbBaDatdungcu.Id, -1);
				this.txtidbenhnhan.Text = Utility.sDbnull(kcbBaDatdungcu.IdBenhnhan, -1);
				this.txtsobenhan.Text = Utility.sDbnull(kcbBaDatdungcu.MaLuotkham, -1);
				this.txtsobenhan.Text = Utility.sDbnull(kcbBaDatdungcu.SoBenhAn, -1);
				this.txtvanhoa.Text = Utility.sDbnull(kcbBaDatdungcu.VanHoa, -1);
				this.txtnghenghiep.Text = Utility.sDbnull(kcbBaDatdungcu.NgheNghiep, -1);
				this.txtdienthoai.Text = Utility.sDbnull(kcbBaDatdungcu.DienThoai, -1);
				this.txtchong_hoten.Text = Utility.sDbnull(kcbBaDatdungcu.ChongHovaten, -1);
				this.txtchong_diachi.Text = Utility.sDbnull(kcbBaDatdungcu.ChongDiachi, -1);
				this.txtchong_vanhoa.Text = Utility.sDbnull(kcbBaDatdungcu.ChongVanhoa, -1);
				this.txtchong_nghenghiep.Text = Utility.sDbnull(kcbBaDatdungcu.ChongNghenghiep, -1);
				this.txtctc_chukykinh.Text = Utility.sDbnull(kcbBaDatdungcu.PkChukykinh, "");
				this.txtctc_chukykhongdeu.Text = Utility.sDbnull(kcbBaDatdungcu.PkChukykhongdeu, "");
				this.txtctc_luonghuyet.Text = Utility.sDbnull(kcbBaDatdungcu.PkLuonghuyet, "");
				this.txtctc_benhphukhoa.Text = Utility.sDbnull(kcbBaDatdungcu.PkBenhphukhoa, "");
				this.txtctc_dtrodau.Text = Utility.sDbnull(kcbBaDatdungcu.PkDtriodau, "");
				this.txtctc_bienphapkehoach.Text = Utility.sDbnull(kcbBaDatdungcu.PkBpttdadung, "");
				this.txtctc_solancothai.Text = Utility.sDbnull(kcbBaDatdungcu.SkTongsocothai, "");
				this.txtctc_de.Text = Utility.sDbnull(kcbBaDatdungcu.SkDe, "");
				this.txtctc_say.Text = Utility.sDbnull(kcbBaDatdungcu.SkSay, "");
				this.txtctc_nao.Text = Utility.sDbnull(kcbBaDatdungcu.SkNao, "");
				this.txtctc_hut.Text = Utility.sDbnull(kcbBaDatdungcu.SkHut, "");
				this.txtctc_socontrai.Text = Utility.sDbnull(kcbBaDatdungcu.SkSocontrai, "");
				this.txtctc_soluongcongai.Text = Utility.sDbnull(kcbBaDatdungcu.SkSocongai, "");
				this.txtctc_conbetuoi.Text = Utility.sDbnull(kcbBaDatdungcu.SkTuoiconbenhat, "");
				this.txtctc_kykinhlancuoi.Text = Utility.sDbnull(kcbBaDatdungcu.SkKykinhcuoi, "");
				this.txtctc_cannang.Text = Utility.sDbnull(kcbBaDatdungcu.TtCannang, "");
				this.txtctc_mach.Text = Utility.sDbnull(kcbBaDatdungcu.TtMach, "");
				this.txtctc_huyetap.Text = Utility.sDbnull(kcbBaDatdungcu.TtHuyetap, "");
				this.txtctc_noikhoa.Text = Utility.sDbnull(kcbBaDatdungcu.NkNoikhoa, "");
				this.txtctc_amho.Text = Utility.sDbnull(kcbBaDatdungcu.KsAmho, "");
				this.txtctc_amdao.Text = Utility.sDbnull(kcbBaDatdungcu.KsAmdao, "");
				this.txtctc_cotucung.Text = Utility.sDbnull(kcbBaDatdungcu.KsCotucung, "");
				this.txtctc_tucung.Text = Utility.sDbnull(kcbBaDatdungcu.KsTucung, "");
				this.txtctc_phanphu.Text = Utility.sDbnull(kcbBaDatdungcu.KsPhanphu, "");
				this.txtctc_dienbienthuthuat.Text = Utility.sDbnull(kcbBaDatdungcu.TtDienbien, "");
				this.txtctc_loaivongdat.Text = Utility.sDbnull(kcbBaDatdungcu.TtLoaivong, "");
				this.txtctc_nuocsanxuat.Text = Utility.sDbnull(kcbBaDatdungcu.TtNuocsx, "");
				this.txtctc_thuocsaudatvong.Text = Utility.sDbnull(kcbBaDatdungcu.TtThuocsaudatvong, "");
				this.txtctc_nhanxettoantrang.Text = Utility.sDbnull(kcbBaDatdungcu.TtNhanxettoantrang, "");
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000302C File Offset: 0x0000122C
		private void LoadThongTinBenhAn_THV()
		{
			KcbBaThaovong kcbBaThaovong = new Select(new string[]
			{
				"*"
			}).From(KcbBaThaovong.Schema).Where(KcbBaThaovong.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtidbenhnhan.Text.Trim())).ExecuteSingle<KcbBaThaovong>();
			if (kcbBaThaovong != null)
			{
				this.txtidbenhan.Text = Utility.sDbnull(kcbBaThaovong.Id, -1);
				this.txtidbenhnhan.Text = Utility.sDbnull(kcbBaThaovong.IdBenhnhan, -1);
				this.txtsobenhan.Text = Utility.sDbnull(kcbBaThaovong.MaLuotkham, -1);
				this.txtsobenhan.Text = Utility.sDbnull(kcbBaThaovong.SoBenhAn, -1);
				this.txtvanhoa.Text = Utility.sDbnull(kcbBaThaovong.VanHoa, -1);
				this.txtnghenghiep.Text = Utility.sDbnull(kcbBaThaovong.NgheNghiep, -1);
				this.txtdienthoai.Text = Utility.sDbnull(kcbBaThaovong.DienThoai, -1);
				this.txtchong_hoten.Text = Utility.sDbnull(kcbBaThaovong.ChongHovaten, -1);
				this.txtchong_diachi.Text = Utility.sDbnull(kcbBaThaovong.ChongDiachi, -1);
				this.txtchong_vanhoa.Text = Utility.sDbnull(kcbBaThaovong.ChongVanhoa, -1);
				this.txtchong_nghenghiep.Text = Utility.sDbnull(kcbBaThaovong.ChongNghenghiep, -1);
				this.dtpct_ngayvao.Value = Convert.ToDateTime(kcbBaThaovong.NgayVao);
				this.dtpct_ngayra.Value = Convert.ToDateTime(kcbBaThaovong.NgayRa);
				this.txtct_chandoanra._Text = Utility.sDbnull(kcbBaThaovong.ChandoanRa, -1);
				this.txtct_chandoanvao._Text = Utility.sDbnull(kcbBaThaovong.ChandoanVao, -1);
				this.txtct_tiensuphukhoa._Text = Utility.sDbnull(kcbBaThaovong.TsPhukhoa, -1);
				this.txtct_solande._Text = Utility.sDbnull(kcbBaThaovong.TsSolande, -1);
				this.txtct_soconsong._Text = Utility.sDbnull(kcbBaThaovong.TsSoconsong, -1);
				this.txtct_tuoiconbenhat._Text = Utility.sDbnull(kcbBaThaovong.TsTuoiconbenhat, -1);
				this.txtct_tiensulandetruoc._Text = Utility.sDbnull(kcbBaThaovong.TsLandetruoc, -1);
				this.txtct_solanxaynaohut._Text = Utility.sDbnull(kcbBaThaovong.TsSolansaythai, -1);
				this.txtct_delancuoicung._Text = Utility.sDbnull(kcbBaThaovong.TsNgaynaohuthoacde, -1);
				this.txtct_tiensunoikhoa._Text = Utility.sDbnull(kcbBaThaovong.TsNoikhoa, -1);
				this.txtct_toanthan._Text = Utility.sDbnull(kcbBaThaovong.TkToanthan, -1);
				this.txtct_cannang._Text = Utility.sDbnull(kcbBaThaovong.TkCangnang, -1);
				this.txtct_mach._Text = Utility.sDbnull(kcbBaThaovong.TkMach, -1);
				this.txtct_huyetap._Text = Utility.sDbnull(kcbBaThaovong.TkHuyetap, -1);
				this.txtct_tim._Text = Utility.sDbnull(kcbBaThaovong.TkTim, -1);
				this.txtct_phoi._Text = Utility.sDbnull(kcbBaThaovong.TkPhoi, -1);
				this.txtct_khamsanphukhoa._Text = Utility.sDbnull(kcbBaThaovong.TkKhamphusan, -1);
				this.txtct_thuoctruocthuthuat._Text = Utility.sDbnull(kcbBaThaovong.TtThuoctruocpt, -1);
				this.txtct_dienbientrongthuthuat._Text = Utility.sDbnull(kcbBaThaovong.TtDienbien, -1);
				this.txtct_thuoccapsauthuthuat._Text = Utility.sDbnull(kcbBaThaovong.TtThuoccapsautt, -1);
				this.txtct_nhanxettoantrang._Text = Utility.sDbnull(kcbBaThaovong.TtNhanxettoantrang, -1);
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003478 File Offset: 0x00001678
		private void LoadThongTinBenhAn_CTT()
		{
			KcbBaCaytranhthai kcbBaCaytranhthai = new Select(new string[]
			{
				"*"
			}).From(KcbBaCaytranhthai.Schema).Where(KcbBaCaytranhthai.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtidbenhnhan.Text.Trim())).ExecuteSingle<KcbBaCaytranhthai>();
			if (kcbBaCaytranhthai != null)
			{
				this.txtidbenhan.Text = Utility.sDbnull(kcbBaCaytranhthai.Id, -1);
				this.txtidbenhnhan.Text = Utility.sDbnull(kcbBaCaytranhthai.IdBenhnhan, -1);
				this.txtsobenhan.Text = Utility.sDbnull(kcbBaCaytranhthai.MaLuotkham, -1);
				this.txtsobenhan.Text = Utility.sDbnull(kcbBaCaytranhthai.SoBenhAn, -1);
				this.txtvanhoa.Text = Utility.sDbnull(kcbBaCaytranhthai.VanHoa, -1);
				this.txtnghenghiep.Text = Utility.sDbnull(kcbBaCaytranhthai.NgheNghiep, -1);
				this.txtdienthoai.Text = Utility.sDbnull(kcbBaCaytranhthai.DienThoai, -1);
				this.txtchong_hoten.Text = Utility.sDbnull(kcbBaCaytranhthai.ChongHovaten, -1);
				this.txtchong_diachi.Text = Utility.sDbnull(kcbBaCaytranhthai.ChongDiachi, -1);
				this.txtchong_vanhoa.Text = Utility.sDbnull(kcbBaCaytranhthai.ChongVanhoa, -1);
				this.txtchong_nghenghiep.Text = Utility.sDbnull(kcbBaCaytranhthai.ChongNghenghiep, -1);
				this.txtctt_solanmangthai.Text = Utility.sDbnull(kcbBaCaytranhthai.SkSolanmangthai, -1);
				this.txtctt_solansaythai.Text = Utility.sDbnull(kcbBaCaytranhthai.SkSolansaythai, -1);
				this.txtctt_solannaohut.Text = Utility.sDbnull(kcbBaCaytranhthai.SkSolannaohut, -1);
				this.txtctt_solande.Text = Utility.sDbnull(kcbBaCaytranhthai.SkSolande, -1);
				this.txtctt_socongai.Text = Utility.sDbnull(kcbBaCaytranhthai.SkSocongai, -1);
				this.txtctt_socontrai.Text = Utility.sDbnull(kcbBaCaytranhthai.SkSocontrai, -1);
				this.txtctt_lancothaigannhat.Text = Utility.sDbnull(kcbBaCaytranhthai.SkLancothaigannhat, -1);
				this.txtctt_ngaydaukkc.Text = Utility.sDbnull(kcbBaCaytranhthai.PkNgaykkc, -1);
				this.txtctt_tinhtrangkinhnguyet.Text = Utility.sDbnull(kcbBaCaytranhthai.PkTinhtrangkinh, -1);
				this.txtctt_cacbenhphukhac.Text = Utility.sDbnull(kcbBaCaytranhthai.PkBenhphukhoakhac, -1);
				this.txtctt_bpttdadung.Text = Utility.sDbnull(kcbBaCaytranhthai.BpDadung, -1);
				this.txtctt_bpttdangdung.Text = Utility.sDbnull(kcbBaCaytranhthai.BpDangdung, -1);
				this.txtctt_cannang.Text = Utility.sDbnull(kcbBaCaytranhthai.KttCannang, -1);
				this.txtctt_mach.Text = Utility.sDbnull(kcbBaCaytranhthai.KttMach, -1);
				this.txtctt_huyetap.Text = Utility.sDbnull(kcbBaCaytranhthai.KttHuyetap, -1);
				this.txtctt_tim.Text = Utility.sDbnull(kcbBaCaytranhthai.KttTim, -1);
				this.txtctt_phoi.Text = Utility.sDbnull(kcbBaCaytranhthai.KttPhoi, -1);
				this.txtctt_tieuhoa.Text = Utility.sDbnull(kcbBaCaytranhthai.KttTieuhoa, -1);
				this.txtctt_cacbenhpkdamac.Text = Utility.sDbnull(kcbBaCaytranhthai.BtBenhphukhoa, -1);
				this.txtctt_thuocdtri.Text = Utility.sDbnull(kcbBaCaytranhthai.BtThuocdadtribenh, -1);
				this.txtctt_diungthuoc.Text = Utility.sDbnull(kcbBaCaytranhthai.BtDiungthuoc, -1);
				this.txtctt_thuocdadtri2.Text = Utility.sDbnull(kcbBaCaytranhthai.BtThuocdadtridiung, -1);
				this.txtctt_macnoikhoa.Text = Utility.sDbnull(kcbBaCaytranhthai.BtBenhnoikhoa, -1);
				this.txtctt_hcg.Text = Utility.sDbnull(kcbBaCaytranhthai.XnHcg, -1);
				this.txtctt_sieuam.Text = Utility.sDbnull(kcbBaCaytranhthai.XnSieuam, -1);
				this.chkctt_amhobinhthuong.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcAmhobt).ToUpper() == "X");
				this.chkctt_amhoviem.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcAmhoviem).ToUpper() == "X");
				this.chkctt_amhovettrang.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcAmhovettrang).ToUpper() == "X");
				this.chkctt_amhosui.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcAmhosui).ToUpper() == "X");
				this.chkctt_amdaobinhthuong.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcAmdaobt).ToUpper() == "X");
				this.chkctt_amdaoviem.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcAmdaoviem).ToUpper() == "X");
				this.chkctt_amdaosui.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcAmdaosui).ToUpper() == "X");
				this.chkctt_cotucungbinhthuong.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcCotucungbt).ToUpper() == "X");
				this.chkctt_cotucunglotuyen.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcCotucunglotuyen).ToUpper() == "X");
				this.chkctt_cotucungviem.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcCotucungviem).ToUpper() == "X");
				this.chkctt_cotucungloet.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcCotucungloet).ToUpper() == "X");
				this.chkctt_cotucungtrot.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcCotucungtrot).ToUpper() == "X");
				this.chkctt_tucungbinhthuong.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcTucungbt).ToUpper() == "X");
				this.chkctt_tucungto.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcTucungto).ToUpper() == "X");
				this.chkctt_phanphuphaibinhthuong.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcPpphaibt).ToUpper() == "X");
				this.chkctt_phanphuphaine.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcPpphaine).ToUpper() == "X");
				this.chkctt_phanphuphaidau.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcPpphaidau).ToUpper() == "X");
				this.chkctt_phanphuphaito.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcPpphaito).ToUpper() == "X");
				this.chkctt_phanphutraibinhthuong.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcPptraibt).ToUpper() == "X");
				this.chkctt_phanphutraine.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcPptraine).ToUpper() == "X");
				this.chkctt_phanphutraidau.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcPptraidau).ToUpper() == "X");
				this.chkctt_phanphutraito.Checked = (Utility.sDbnull(kcbBaCaytranhthai.TcPptraito).ToUpper() == "X");
				this.txtctt_saukinh._Text = Utility.sDbnull(kcbBaCaytranhthai.SlSaukinh, -1);
				this.txtctt_sausaythaitunhien._Text = Utility.sDbnull(kcbBaCaytranhthai.SlSauxaythaitunhien, -1);
				this.txtctt_sauphathai._Text = Utility.sDbnull(kcbBaCaytranhthai.SlSauphathai, -1);
				this.txtctt_saude._Text = Utility.sDbnull(kcbBaCaytranhthai.SlSaude, -1);
				this.txtctt_ketluan._Text = Utility.sDbnull(kcbBaCaytranhthai.Ketluan, -1);
				this.chkctt_dangchoconbuco.Checked = (Utility.sDbnull(kcbBaCaytranhthai.SlDangchoconbu).ToUpper() == "X");
				this.chkctt_dangchoconbukhong.Checked = (Utility.sDbnull(kcbBaCaytranhthai.SlDangchoconbu).ToUpper() == "");
				this.txtctt_quatrinhcay._Text = Utility.sDbnull(kcbBaCaytranhthai.QuatrinhCay, -1);
				this.txtctt_xutri._Text = Utility.sDbnull(kcbBaCaytranhthai.Xutri, -1);
				this.txtctt_tinhtrangcay._Text = Utility.sDbnull(kcbBaCaytranhthai.Tinhtrangsaucay, -1);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003D78 File Offset: 0x00001F78
		private void SinhMaBenhAn()
		{
			QueryCommand queryCommand = KcbLuotkham.CreateQuery().BuildCommand();
			queryCommand.CommandType = CommandType.Text;
			queryCommand.CommandSql = "Select *  from Kcb_Luotkham where ma_luotkham ='" + this.txtsohoso.Text.Trim() + "'";
			DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
			if (Utility.sDbnull(dataTable.Rows[0]["so_benh_an"].ToString().Trim(), "-1") == "-1" || Utility.sDbnull(dataTable.Rows[0]["so_benh_an"].ToString().Trim(), "-1") == "")
			{
				this.txtsobenhan.Text = THU_VIEN_CHUNG.SinhMaBenhAnSanKhoa(this.Loaibenhan);
			}
			else
			{
				this.txtsobenhan.Text = Utility.sDbnull(dataTable.Rows[0]["so_benh_an"].ToString());
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003E90 File Offset: 0x00002090
		private void FrmHoSoCayThuocTranhThai_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003EBC File Offset: 0x000020BC
		private KcbBaThaovong CreateBaThaovong()
		{
			KcbBaThaovong kcbBaThaovong = new KcbBaThaovong();
			if (this.EmAction == action.Insert)
			{
				kcbBaThaovong.IsNew = true;
				kcbBaThaovong.NguoiTao = globalVariables.UserName;
				kcbBaThaovong.NgayTao = new DateTime?(globalVariables.SysDate);
				kcbBaThaovong.IpMactao = globalVariables.gv_strMacAddress;
			}
			else
			{
				kcbBaThaovong.IsLoaded = true;
				kcbBaThaovong.MarkOld();
				kcbBaThaovong.Id = (long)Utility.Int32Dbnull(this.txtidbenhan.Text, -1);
				kcbBaThaovong.NgaySua = new DateTime?(globalVariables.SysDate);
				kcbBaThaovong.NguoiSua = globalVariables.UserName;
				kcbBaThaovong.IpMacsua = globalVariables.gv_strMacAddress;
			}
			kcbBaThaovong.IdBenhnhan = Utility.Int64Dbnull(this.txtidbenhnhan.Text);
			kcbBaThaovong.MaLuotkham = Utility.sDbnull(this.txtsohoso.Text);
			kcbBaThaovong.TenBenhnhan = Utility.sDbnull(this.txthovaten.Text);
			kcbBaThaovong.SoBenhAn = Utility.sDbnull(this.txtsobenhan.Text);
			kcbBaThaovong.LoaiBenhAn = this.Loaibenhan;
			kcbBaThaovong.IdBacsykham = new int?((int)globalVariables.gv_intIDNhanvien);
			kcbBaThaovong.NgayThuchien = new DateTime?(Convert.ToDateTime(this.dtpngaythuchien.Value));
			kcbBaThaovong.NgayKham = new DateTime?(Convert.ToDateTime(this.dtpngaykham.Value));
			kcbBaThaovong.VanHoa = Utility.sDbnull(this.txtvanhoa.Text);
			kcbBaThaovong.NgheNghiep = Utility.sDbnull(this.txtnghenghiep.Text);
			kcbBaThaovong.DienThoai = Utility.sDbnull(this.txtdienthoai.Text);
			kcbBaThaovong.DiaChi = Utility.sDbnull(this.txtdiachi.Text);
			kcbBaThaovong.ChongHovaten = Utility.sDbnull(this.txtchong_hoten.Text);
			kcbBaThaovong.ChongDiachi = Utility.sDbnull(this.txtchong_diachi.Text);
			kcbBaThaovong.ChongVanhoa = Utility.sDbnull(this.txtchong_vanhoa.Text);
			kcbBaThaovong.ChongNghenghiep = Utility.sDbnull(this.txtchong_nghenghiep.Text);
			kcbBaThaovong.NgayVao = new DateTime?(this.dtpct_ngayvao.Value);
			kcbBaThaovong.NgayRa = new DateTime?(this.dtpct_ngayra.Value);
			kcbBaThaovong.ChandoanVao = Utility.sDbnull(this.txtct_chandoanvao.Text);
			kcbBaThaovong.ChandoanRa = Utility.sDbnull(this.txtct_chandoanvao.Text);
			kcbBaThaovong.TsPhukhoa = Utility.sDbnull(this.txtct_tiensuphukhoa.Text);
			kcbBaThaovong.TsSankhoa = Utility.sDbnull(this.txtct_solande.Text);
			kcbBaThaovong.TsSolande = Utility.sDbnull(this.txtct_solande.Text);
			kcbBaThaovong.TsSoconsong = Utility.sDbnull(this.txtct_soconsong.Text);
			kcbBaThaovong.TsTuoiconbenhat = Utility.sDbnull(this.txtct_tuoiconbenhat.Text);
			kcbBaThaovong.TsLandetruoc = Utility.sDbnull(this.txtct_tiensulandetruoc.Text);
			kcbBaThaovong.TsSolansaythai = Utility.sDbnull(this.txtct_solanxaynaohut.Text);
			kcbBaThaovong.TsNgaynaohuthoacde = Utility.sDbnull(this.txtct_delancuoicung.Text);
			kcbBaThaovong.TsNoikhoa = Utility.sDbnull(this.txtct_tiensunoikhoa.Text);
			kcbBaThaovong.TkToanthan = Utility.sDbnull(this.txtct_toanthan.Text);
			kcbBaThaovong.TkCangnang = Utility.sDbnull(this.txtct_cannang.Text);
			kcbBaThaovong.TkMach = Utility.sDbnull(this.txtct_mach.Text);
			kcbBaThaovong.TkNhietdo = Utility.sDbnull(null);
			kcbBaThaovong.TkHuyetap = Utility.sDbnull(this.txtct_huyetap.Text);
			kcbBaThaovong.TkTim = Utility.sDbnull(this.txtct_tim.Text);
			kcbBaThaovong.TkPhoi = Utility.sDbnull(this.txtct_phoi.Text);
			kcbBaThaovong.TkKhamphusan = Utility.sDbnull(this.txtct_khamsanphukhoa.Text);
			kcbBaThaovong.TtThuoctruocpt = Utility.sDbnull(this.txtct_thuoctruocthuthuat.Text);
			kcbBaThaovong.TtDienbien = Utility.sDbnull(this.txtct_dienbientrongthuthuat.Text);
			kcbBaThaovong.TtThuoccapsautt = Utility.sDbnull(this.txtct_thuoccapsauthuthuat.Text);
			kcbBaThaovong.TtNhanxettoantrang = Utility.sDbnull(this.txtct_nhanxettoantrang.Text);
			kcbBaThaovong.NguoiIn = globalVariables.UserName;
			kcbBaThaovong.NgayIn = new DateTime?(globalVariables.SysDate);
			return kcbBaThaovong;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00004330 File Offset: 0x00002530
		private KcbBaThaoquecay CreateBaThaoquecay()
		{
			KcbBaThaoquecay kcbBaThaoquecay = new KcbBaThaoquecay();
			if (this.EmAction == action.Insert)
			{
				kcbBaThaoquecay.IsNew = true;
				kcbBaThaoquecay.NguoiTao = globalVariables.UserName;
				kcbBaThaoquecay.NgayTao = new DateTime?(globalVariables.SysDate);
				kcbBaThaoquecay.IpMactao = globalVariables.gv_strMacAddress;
			}
			else
			{
				kcbBaThaoquecay.IsLoaded = true;
				kcbBaThaoquecay.MarkOld();
				kcbBaThaoquecay.Id = (long)Utility.Int32Dbnull(this.txtidbenhan.Text, -1);
				kcbBaThaoquecay.NgaySua = new DateTime?(globalVariables.SysDate);
				kcbBaThaoquecay.NguoiSua = globalVariables.UserName;
				kcbBaThaoquecay.IpMacsua = globalVariables.gv_strMacAddress;
			}
			kcbBaThaoquecay.IdBenhnhan = new long?(Utility.Int64Dbnull(this.txtidbenhnhan.Text));
			kcbBaThaoquecay.MaLuotkham = Utility.sDbnull(this.txtsohoso.Text);
			kcbBaThaoquecay.TenBenhnhan = Utility.sDbnull(this.txthovaten.Text);
			kcbBaThaoquecay.SoBenhAn = Utility.sDbnull(this.txtsobenhan.Text);
			kcbBaThaoquecay.LoaiBenhAn = this.Loaibenhan;
			kcbBaThaoquecay.IdBacsykham = new int?((int)globalVariables.gv_intIDNhanvien);
			kcbBaThaoquecay.NgayThuchien = new DateTime?(Convert.ToDateTime(this.dtpngaythuchien.Value));
			kcbBaThaoquecay.NgayKham = new DateTime?(Convert.ToDateTime(this.dtpngaykham.Value));
			kcbBaThaoquecay.VanHoa = Utility.sDbnull(this.txtvanhoa.Text);
			kcbBaThaoquecay.NgheNghiep = Utility.sDbnull(this.txtnghenghiep.Text);
			kcbBaThaoquecay.DienThoai = Utility.sDbnull(this.txtdienthoai.Text);
			kcbBaThaoquecay.DiaChi = Utility.sDbnull(this.txtchong_diachi.Text);
			kcbBaThaoquecay.ChongHovaten = Utility.sDbnull(this.txtchong_hoten.Text);
			kcbBaThaoquecay.ChongDiachi = Utility.sDbnull(this.txtchong_diachi.Text);
			kcbBaThaoquecay.ChongVanhoa = Utility.sDbnull(this.txtchong_vanhoa.Text);
			kcbBaThaoquecay.ChongNghenghiep = Utility.sDbnull(this.txtchong_nghenghiep.Text);
			kcbBaThaoquecay.SkSolanmangthai = Utility.sDbnull(this.txttq_solanmangthai.Text);
			kcbBaThaoquecay.SkSolansaythai = Utility.sDbnull(this.txttq_solansaythai.Text);
			kcbBaThaoquecay.SkSolannaohut = Utility.sDbnull(this.txttq_naohut.Text);
			kcbBaThaoquecay.SkSolande = Utility.sDbnull(this.txttq_solande.Text);
			kcbBaThaoquecay.SkSocontrai = Utility.sDbnull(this.txttq_socontrai.Text);
			kcbBaThaoquecay.SkSocongai = Utility.sDbnull(this.txttq_socongai.Text);
			kcbBaThaoquecay.SkLancothaigannhat = Utility.sDbnull(this.txttq_lancothaigannhat.Text);
			kcbBaThaoquecay.PkNgaykkc = Utility.sDbnull(this.txttq_ngaydaukykinh.Text);
			kcbBaThaoquecay.PkTinhtrangkinh = Utility.sDbnull(this.txttq_tinhtrangkinhnguyet.Text);
			kcbBaThaoquecay.PkBenhphukhoakhac = Utility.sDbnull(this.txttq_benhphukhac.Text);
			kcbBaThaoquecay.KhBpttdadung = Utility.sDbnull(this.txttq_bpttdadung.Text);
			kcbBaThaoquecay.KhBpttdangdung = Utility.sDbnull(this.txttq_bpttdangdung.Text);
			kcbBaThaoquecay.BtBenhphukhoa = Utility.sDbnull(this.txttq_phukhoadamac.Text);
			kcbBaThaoquecay.BtThuocdadtribenh = Utility.sDbnull(this.txttq_thuocdtri.Text);
			kcbBaThaoquecay.BtDiungthuoc = Utility.sDbnull(this.txttq_diungthuoc.Text);
			kcbBaThaoquecay.BtThuocdadtridiung = Utility.sDbnull(this.txttq_thuocdadtri.Text);
			kcbBaThaoquecay.BtBenhnoikhoa = Utility.sDbnull(this.txttq_benhnoikhoa.Text);
			kcbBaThaoquecay.KttCannang = Utility.sDbnull(this.txtctt_cannang.Text);
			kcbBaThaoquecay.KttHuyetap = Utility.sDbnull(this.txtctt_huyetap.Text);
			kcbBaThaoquecay.KttMach = Utility.sDbnull(this.txtctt_mach.Text);
			kcbBaThaoquecay.KttTim = Utility.sDbnull(this.txtctt_tim.Text);
			kcbBaThaoquecay.KttPhoi = Utility.sDbnull(this.txtctt_phoi.Text);
			kcbBaThaoquecay.KttTieuhoa = Utility.sDbnull(this.txtctt_tieuhoa.Text);
			kcbBaThaoquecay.XnSieuam = Utility.sDbnull(this.txttq_sieuam.Text);
			kcbBaThaoquecay.XnHuyethoc = Utility.sDbnull(this.txttq_huyethoc.Text);
			kcbBaThaoquecay.XnSinhhoa = Utility.sDbnull(this.txttq_sinhhoa.Text);
			kcbBaThaoquecay.XnNuoctieu = Utility.sDbnull(this.txttq_nuoctieu.Text);
			kcbBaThaoquecay.LdQuehethan = Utility.sDbnull(this.txttq_quecayhethan.Text);
			kcbBaThaoquecay.LdTacdungphu = Utility.sDbnull(this.txttq_tacdungphu.Text);
			kcbBaThaoquecay.LdKhac = Utility.sDbnull(this.txttq_lydokhac.Text);
			kcbBaThaoquecay.QtcNgaycay = new DateTime?(this.dtptq_ngaycay.Value);
			kcbBaThaoquecay.QtcNguoicay = Utility.sDbnull(this.txttq_nguoicay.Text);
			kcbBaThaoquecay.QtcVitricay = Utility.sDbnull(this.txttq_vitricay.Text);
			kcbBaThaoquecay.Quatrinhthao = Utility.sDbnull(this.txttq_qtrinhthao.Text);
			kcbBaThaoquecay.Xutri = Utility.sDbnull(this.txttq_xutri.Text);
			kcbBaThaoquecay.TinhtrangSauthao = Utility.sDbnull(this.txttq_tinhtrangsauthao.Text);
			kcbBaThaoquecay.NguoiIn = globalVariables.UserName;
			kcbBaThaoquecay.NgayIn = new DateTime?(globalVariables.SysDate);
			return kcbBaThaoquecay;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000048B0 File Offset: 0x00002AB0
		private KcbBaDatdungcu CreateKcbBaDatdungcu()
		{
			KcbBaDatdungcu kcbBaDatdungcu = new KcbBaDatdungcu();
			if (this.EmAction == action.Insert)
			{
				kcbBaDatdungcu.IsNew = true;
				kcbBaDatdungcu.NguoiTao = globalVariables.UserName;
				kcbBaDatdungcu.NgayTao = new DateTime?(globalVariables.SysDate);
				kcbBaDatdungcu.IpMactao = globalVariables.gv_strMacAddress;
			}
			else
			{
				kcbBaDatdungcu.IsLoaded = true;
				kcbBaDatdungcu.MarkOld();
				kcbBaDatdungcu.Id = (long)Utility.Int32Dbnull(this.txtidbenhan.Text, -1);
				kcbBaDatdungcu.NgaySua = new DateTime?(globalVariables.SysDate);
				kcbBaDatdungcu.NguoiSua = globalVariables.UserName;
				kcbBaDatdungcu.IpMacsua = globalVariables.gv_strMacAddress;
			}
			kcbBaDatdungcu.IdBenhnhan = Utility.Int64Dbnull(this.txtidbenhnhan.Text);
			kcbBaDatdungcu.MaLuotkham = Utility.sDbnull(this.txtsohoso.Text);
			kcbBaDatdungcu.TenBenhnhan = Utility.sDbnull(this.txthovaten.Text);
			kcbBaDatdungcu.SoBenhAn = Utility.sDbnull(this.txtsobenhan.Text);
			kcbBaDatdungcu.LoaiBenhAn = this.Loaibenhan;
			kcbBaDatdungcu.IdBacsykham = new long?((long)globalVariables.gv_intIDNhanvien);
			kcbBaDatdungcu.NgayThuchien = new DateTime?(Convert.ToDateTime(this.dtpngaythuchien.Value));
			kcbBaDatdungcu.NgayKham = new DateTime?(Convert.ToDateTime(this.dtpngaykham.Value));
			kcbBaDatdungcu.VanHoa = Utility.sDbnull(this.txtvanhoa.Text);
			kcbBaDatdungcu.NgheNghiep = Utility.sDbnull(this.txtnghenghiep.Text);
			kcbBaDatdungcu.DienThoai = Utility.sDbnull(this.txtdienthoai.Text);
			kcbBaDatdungcu.DiaChi = Utility.sDbnull(this.txtchong_diachi.Text);
			kcbBaDatdungcu.ChongHovaten = Utility.sDbnull(this.txtchong_hoten.Text);
			kcbBaDatdungcu.ChongDiachi = Utility.sDbnull(this.txtchong_diachi.Text);
			kcbBaDatdungcu.ChongVanhoa = Utility.sDbnull(this.txtchong_vanhoa.Text);
			kcbBaDatdungcu.ChongNghenghiep = Utility.sDbnull(this.txtchong_nghenghiep.Text);
			kcbBaDatdungcu.PkChukykinh = Utility.sDbnull(this.txtctc_chukykinh.Text);
			kcbBaDatdungcu.PkChukykhongdeu = Utility.sDbnull(this.txtctc_chukykhongdeu.Text);
			kcbBaDatdungcu.PkLuonghuyet = Utility.sDbnull(this.txtctc_luonghuyet.Text);
			kcbBaDatdungcu.PkBenhphukhoa = Utility.sDbnull(this.txtctc_benhphukhoa.Text);
			kcbBaDatdungcu.PkDtriodau = Utility.sDbnull(this.txtctc_dtrodau.Text);
			kcbBaDatdungcu.PkBpttdadung = Utility.sDbnull(this.txtctc_bienphapkehoach.Text);
			kcbBaDatdungcu.SkTongsocothai = Utility.sDbnull(this.txtctc_solancothai.Text);
			kcbBaDatdungcu.SkDe = Utility.sDbnull(this.txtctc_de.Text);
			kcbBaDatdungcu.SkSay = Utility.sDbnull(this.txtctc_say.Text);
			kcbBaDatdungcu.SkNao = Utility.sDbnull(this.txtctc_nao.Text);
			kcbBaDatdungcu.SkHut = Utility.sDbnull(this.txtctc_hut.Text);
			kcbBaDatdungcu.SkSocontrai = Utility.sDbnull(this.txtctc_socontrai.Text);
			kcbBaDatdungcu.SkSocongai = Utility.sDbnull(this.txtctc_soluongcongai.Text);
			kcbBaDatdungcu.SkTuoiconbenhat = Utility.sDbnull(this.txtctc_conbetuoi.Text);
			kcbBaDatdungcu.SkKykinhcuoi = Utility.sDbnull(this.txtctc_kykinhlancuoi.Text);
			kcbBaDatdungcu.TtToanthan = Utility.sDbnull(null);
			kcbBaDatdungcu.TtMach = Utility.sDbnull(this.txtctc_cannang.Text);
			kcbBaDatdungcu.TtCannang = Utility.sDbnull(this.txtctc_mach.Text);
			kcbBaDatdungcu.TtHuyetap = Utility.sDbnull(this.txtctc_huyetap.Text);
			kcbBaDatdungcu.TtNhietdo = Utility.sDbnull(null);
			kcbBaDatdungcu.NkNoikhoa = Utility.sDbnull(this.txtctc_noikhoa.Text);
			kcbBaDatdungcu.KsAmho = Utility.sDbnull(this.txtctc_amho.Text);
			kcbBaDatdungcu.KsAmdao = Utility.sDbnull(this.txtctc_amdao.Text);
			kcbBaDatdungcu.KsCotucung = Utility.sDbnull(this.txtctc_cotucung.Text);
			kcbBaDatdungcu.KsPhanphu = Utility.sDbnull(this.txtctc_phanphu.Text);
			kcbBaDatdungcu.KsTucung = Utility.sDbnull(this.txtctc_tucung.Text);
			kcbBaDatdungcu.TtDienbien = Utility.sDbnull(this.txtctc_dienbienthuthuat.Text);
			kcbBaDatdungcu.TtLoaivong = Utility.sDbnull(this.txtctc_loaivongdat.Text);
			kcbBaDatdungcu.TtNuocsx = Utility.sDbnull(this.txtctc_nuocsanxuat.Text);
			kcbBaDatdungcu.TtThuocsaudatvong = Utility.sDbnull(this.txtctc_thuocsaudatvong.Text);
			kcbBaDatdungcu.TtNhanxettoantrang = Utility.sDbnull(this.txtctc_nhanxettoantrang.Text);
			kcbBaDatdungcu.KlLan1 = Utility.sDbnull(null);
			kcbBaDatdungcu.KlLan2 = Utility.sDbnull(null);
			kcbBaDatdungcu.KlLan3 = Utility.sDbnull(null);
			kcbBaDatdungcu.KlLan4 = Utility.sDbnull(null);
			kcbBaDatdungcu.KlNhanxetchung = Utility.sDbnull(null);
			return kcbBaDatdungcu;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00004DC8 File Offset: 0x00002FC8
		private KcbBaCaytranhthai CreateKcbBaCayTranhThai()
		{
			KcbBaCaytranhthai kcbBaCaytranhthai = new KcbBaCaytranhthai();
			if (this.EmAction == action.Insert)
			{
				kcbBaCaytranhthai.IsNew = true;
				kcbBaCaytranhthai.NguoiTao = globalVariables.UserName;
				kcbBaCaytranhthai.NgayTao = new DateTime?(globalVariables.SysDate);
				kcbBaCaytranhthai.IpMactao = globalVariables.gv_strMacAddress;
			}
			else
			{
				kcbBaCaytranhthai.IsLoaded = true;
				kcbBaCaytranhthai.MarkOld();
				kcbBaCaytranhthai.Id = (long)Utility.Int32Dbnull(this.txtidbenhan.Text, -1);
				kcbBaCaytranhthai.NgaySua = new DateTime?(globalVariables.SysDate);
				kcbBaCaytranhthai.NguoiSua = globalVariables.UserName;
				kcbBaCaytranhthai.IpMacsua = globalVariables.gv_strMacAddress;
			}
			kcbBaCaytranhthai.IdBenhnhan = Utility.Int64Dbnull(this.txtidbenhnhan.Text);
			kcbBaCaytranhthai.MaLuotkham = Utility.sDbnull(this.txtsohoso.Text);
			kcbBaCaytranhthai.TenBenhnhan = Utility.sDbnull(this.txthovaten.Text);
			kcbBaCaytranhthai.SoBenhAn = Utility.sDbnull(this.txtsobenhan.Text);
			kcbBaCaytranhthai.LoaiBenhAn = this.Loaibenhan;
			kcbBaCaytranhthai.IdBacsykham = new int?((int)globalVariables.gv_intIDNhanvien);
			kcbBaCaytranhthai.NgayThuchien = new DateTime?(Convert.ToDateTime(this.dtpngaythuchien.Value));
			kcbBaCaytranhthai.NgayKham = new DateTime?(Convert.ToDateTime(this.dtpngaykham.Value));
			kcbBaCaytranhthai.VanHoa = Utility.sDbnull(this.txtvanhoa.Text);
			kcbBaCaytranhthai.NgheNghiep = Utility.sDbnull(this.txtnghenghiep.Text);
			kcbBaCaytranhthai.DienThoai = Utility.sDbnull(this.txtdienthoai.Text);
			kcbBaCaytranhthai.DiaChi = Utility.sDbnull(this.txtchong_diachi.Text);
			kcbBaCaytranhthai.ChongHovaten = Utility.sDbnull(this.txtchong_hoten.Text);
			kcbBaCaytranhthai.ChongDiachi = Utility.sDbnull(this.txtchong_diachi.Text);
			kcbBaCaytranhthai.ChongVanhoa = Utility.sDbnull(this.txtchong_vanhoa.Text);
			kcbBaCaytranhthai.ChongNghenghiep = Utility.sDbnull(this.txtchong_nghenghiep.Text);
			kcbBaCaytranhthai.SkLancothaigannhat = Utility.sDbnull(this.txtctt_solanmangthai.Text);
			kcbBaCaytranhthai.SkSocongai = Utility.sDbnull(this.txtctt_socongai.Text);
			kcbBaCaytranhthai.SkSocontrai = Utility.sDbnull(this.txtctt_socontrai.Text);
			kcbBaCaytranhthai.SkSolande = Utility.sDbnull(this.txtctt_solande.Text);
			kcbBaCaytranhthai.SkSolanmangthai = Utility.sDbnull(this.txtctt_solanmangthai.Text);
			kcbBaCaytranhthai.SkSolannaohut = Utility.sDbnull(this.txtctt_solannaohut.Text);
			kcbBaCaytranhthai.SkSolansaythai = Utility.sDbnull(this.txtctt_solansaythai.Text);
			kcbBaCaytranhthai.PkBenhphukhoakhac = Utility.sDbnull(this.txtctt_cacbenhphukhac.Text);
			kcbBaCaytranhthai.PkNgaykkc = Utility.sDbnull(this.txtctt_ngaydaukkc.Text);
			kcbBaCaytranhthai.PkTinhtrangkinh = Utility.sDbnull(this.txtctt_tinhtrangkinhnguyet.Text);
			kcbBaCaytranhthai.BpDadung = Utility.sDbnull(this.txtctt_bpttdadung.Text);
			kcbBaCaytranhthai.BpDangdung = Utility.sDbnull(this.txtctt_bpttdangdung.Text);
			kcbBaCaytranhthai.BtBenhnoikhoa = Utility.sDbnull(this.txtctt_macnoikhoa.Text);
			kcbBaCaytranhthai.BtBenhphukhoa = Utility.sDbnull(this.txtctt_cacbenhpkdamac.Text);
			kcbBaCaytranhthai.BtDiungthuoc = Utility.sDbnull(this.txtctt_diungthuoc.Text);
			kcbBaCaytranhthai.BtThuocdadtribenh = Utility.sDbnull(this.txtctt_thuocdtri.Text);
			kcbBaCaytranhthai.BtThuocdadtridiung = Utility.sDbnull(this.txtctt_thuocdadtri2.Text);
			kcbBaCaytranhthai.KttCannang = Utility.sDbnull(this.txtctt_cannang.Text);
			kcbBaCaytranhthai.KttHuyetap = Utility.sDbnull(this.txtctt_huyetap.Text);
			kcbBaCaytranhthai.KttPhoi = Utility.sDbnull(this.txtctt_phoi.Text);
			kcbBaCaytranhthai.KttTieuhoa = Utility.sDbnull(this.txtctt_tieuhoa.Text);
			kcbBaCaytranhthai.KttTim = Utility.sDbnull(this.txtctt_tim.Text);
			kcbBaCaytranhthai.XnHcg = Utility.sDbnull(this.txtctt_hcg.Text);
			kcbBaCaytranhthai.XnSieuam = Utility.sDbnull(this.txtctt_sieuam.Text);
			kcbBaCaytranhthai.TcAmdaobt = Utility.sDbnull(this.chkctt_amdaobinhthuong.Checked ? "x" : "");
			kcbBaCaytranhthai.TcAmdaosui = Utility.sDbnull(this.chkctt_amdaosui.Checked ? "x" : "");
			kcbBaCaytranhthai.TcAmdaoviem = Utility.sDbnull(this.chkctt_amdaoviem.Checked ? "x" : "");
			kcbBaCaytranhthai.TcAmhobt = Utility.sDbnull(this.chkctt_amhobinhthuong.Checked ? "x" : "");
			kcbBaCaytranhthai.TcAmhosui = Utility.sDbnull(this.chkctt_amhosui.Checked ? "x" : "");
			kcbBaCaytranhthai.TcAmhovettrang = Utility.sDbnull(this.chkctt_amhovettrang.Checked ? "x" : "");
			kcbBaCaytranhthai.TcAmhoviem = Utility.sDbnull(this.chkctt_amhoviem.Checked ? "x" : "");
			kcbBaCaytranhthai.TcCotucungbt = Utility.sDbnull(this.chkctt_cotucungbinhthuong.Checked ? "x" : "");
			kcbBaCaytranhthai.TcCotucungloet = Utility.sDbnull(this.chkctt_cotucungloet.Checked ? "x" : "");
			kcbBaCaytranhthai.TcCotucunglotuyen = Utility.sDbnull(this.chkctt_cotucunglotuyen.Checked ? "x" : "");
			kcbBaCaytranhthai.TcCotucungtrot = Utility.sDbnull(this.chkctt_cotucungtrot.Checked ? "x" : "");
			kcbBaCaytranhthai.TcPpphaibt = Utility.sDbnull(this.chkctt_phanphuphaibinhthuong.Checked ? "x" : "");
			kcbBaCaytranhthai.TcPpphaidau = Utility.sDbnull(this.chkctt_phanphuphaidau.Checked ? "x" : "");
			kcbBaCaytranhthai.TcPpphaine = Utility.sDbnull(this.chkctt_phanphuphaine.Checked ? "x" : "");
			kcbBaCaytranhthai.TcPpphaito = Utility.sDbnull(this.chkctt_phanphuphaito.Checked ? "x" : "");
			kcbBaCaytranhthai.TcPptraibt = Utility.sDbnull(this.chkctt_phanphutraibinhthuong.Checked ? "x" : "");
			kcbBaCaytranhthai.TcPptraidau = Utility.sDbnull(this.chkctt_phanphutraidau.Checked ? "x" : "");
			kcbBaCaytranhthai.TcPptraine = Utility.sDbnull(this.chkctt_phanphutraine.Checked ? "x" : "");
			kcbBaCaytranhthai.TcPptraito = Utility.sDbnull(this.chkctt_phanphutraito.Checked ? "x" : "");
			kcbBaCaytranhthai.TcTucungbt = Utility.sDbnull(this.chkctt_tucungbinhthuong.Checked ? "x" : "");
			kcbBaCaytranhthai.TcTucungto = Utility.sDbnull(this.chkctt_tucungto.Checked ? "x" : "");
			kcbBaCaytranhthai.SlDangchoconbu = Utility.sDbnull(this.chkctt_dangchoconbuco.Checked ? "x" : "");
			kcbBaCaytranhthai.SlSaude = Utility.sDbnull(this.txtctt_saude.Text);
			kcbBaCaytranhthai.SlSaukinh = Utility.sDbnull(this.txtctt_saukinh.Text);
			kcbBaCaytranhthai.SlSauphathai = Utility.sDbnull(this.txtctt_sauphathai.Text);
			kcbBaCaytranhthai.SlSauxaythaitunhien = Utility.sDbnull(this.txtctt_sausaythaitunhien.Text);
			kcbBaCaytranhthai.SkLancothaigannhat = Utility.sDbnull(this.txtctt_lancothaigannhat.Text);
			kcbBaCaytranhthai.Ketluan = Utility.sDbnull(this.txtctt_ketluan.Text);
			kcbBaCaytranhthai.Xutri = Utility.sDbnull(this.txtctt_xutri.Text);
			kcbBaCaytranhthai.QuatrinhCay = Utility.sDbnull(this.txtctt_quatrinhcay.Text);
			kcbBaCaytranhthai.Tinhtrangsaucay = Utility.sDbnull(this.txtctt_tinhtrangcay.Text);
			kcbBaCaytranhthai.IdDienbiencay = new int?(Utility.Int32Dbnull(this.Idbenhnhan));
			return kcbBaCaytranhthai;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00005640 File Offset: 0x00003840
		private void InsertBenhAn()
		{
			try
			{
				string loaibenhan = this.Loaibenhan;
				if (loaibenhan != null)
				{
					if (!(loaibenhan == "CTT"))
					{
						if (!(loaibenhan == "TQC"))
						{
							if (!(loaibenhan == "DDC"))
							{
								if (loaibenhan == "THV")
								{
									SqlQuery sqlQuery = new Select().From(KcbBaThaovong.Schema).Where(KcbBaThaovong.Columns.SoBenhAn).IsEqualTo(this.txtsobenhan.Text);
									if (sqlQuery.GetRecordCount() > 0)
									{
										KcbBaThaovong kcbBaThaovong = sqlQuery.ExecuteSingle<KcbBaThaovong>();
										Utility.ShowMsg(string.Format("Số bệnh án này đã được sử dụng cho bệnh nhân {0}", kcbBaThaovong.MaLuotkham));
									}
									else
									{
										KcbBaThaovong kcbBaThaovong2 = this.CreateBaThaovong();
										kcbBaThaovong2.Save();
										this.txtidbenhan.Text = kcbBaThaovong2.Id.ToString(CultureInfo.InvariantCulture);
										new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", this.Loaibenhan, this.txtsobenhan.Text)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
										this.txtsobenhan.Enabled = false;
										MessageBox.Show("Lưu Thành Công Thông Tin Bệnh Án");
									}
								}
							}
							else
							{
								SqlQuery sqlQuery = new Select().From(KcbBaDatdungcu.Schema).Where(KcbBaDatdungcu.Columns.SoBenhAn).IsEqualTo(this.txtsobenhan.Text);
								if (sqlQuery.GetRecordCount() > 0)
								{
									KcbBaDatdungcu kcbBaDatdungcu = sqlQuery.ExecuteSingle<KcbBaDatdungcu>();
									Utility.ShowMsg(string.Format("Số bệnh án này đã được sử dụng cho bệnh nhân {0}", kcbBaDatdungcu.MaLuotkham));
								}
								else
								{
									KcbBaDatdungcu kcbBaDatdungcu2 = this.CreateKcbBaDatdungcu();
									kcbBaDatdungcu2.Save();
									this.txtidbenhan.Text = kcbBaDatdungcu2.Id.ToString(CultureInfo.InvariantCulture);
									new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", this.Loaibenhan, this.txtsobenhan.Text)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
									this.txtsobenhan.Enabled = false;
									MessageBox.Show("Lưu Thành Công Thông Tin Bệnh Án");
								}
							}
						}
						else
						{
							SqlQuery sqlQuery = new Select().From(KcbBaThaoquecay.Schema).Where(KcbBaThaoquecay.Columns.SoBenhAn).IsEqualTo(this.txtsobenhan.Text);
							if (sqlQuery.GetRecordCount() > 0)
							{
								KcbBaThaoquecay kcbBaThaoquecay = sqlQuery.ExecuteSingle<KcbBaThaoquecay>();
								Utility.ShowMsg(string.Format("Số bệnh án này đã được sử dụng cho bệnh nhân {0}", kcbBaThaoquecay.MaLuotkham));
							}
							else
							{
								KcbBaThaoquecay kcbBaThaoquecay2 = this.CreateBaThaoquecay();
								kcbBaThaoquecay2.Save();
								this.txtidbenhan.Text = kcbBaThaoquecay2.Id.ToString(CultureInfo.InvariantCulture);
								new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", this.Loaibenhan, this.txtsobenhan.Text)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
								this.txtsobenhan.Enabled = false;
								MessageBox.Show("Lưu Thành Công Thông Tin Bệnh Án");
							}
						}
					}
					else
					{
						SqlQuery sqlQuery = new Select().From(KcbBaCaytranhthai.Schema).Where(KcbBaCaytranhthai.Columns.SoBenhAn).IsEqualTo(this.txtsobenhan.Text);
						if (sqlQuery.GetRecordCount() > 0)
						{
							KcbBaCaytranhthai kcbBaCaytranhthai = sqlQuery.ExecuteSingle<KcbBaCaytranhthai>();
							Utility.ShowMsg(string.Format("Số bệnh án này đã được sử dụng cho bệnh nhân {0}", kcbBaCaytranhthai.MaLuotkham));
						}
						else
						{
							KcbBaCaytranhthai kcbBaCaytranhthai2 = this.CreateKcbBaCayTranhThai();
							kcbBaCaytranhthai2.Save();
							this.txtidbenhan.Text = kcbBaCaytranhthai2.Id.ToString(CultureInfo.InvariantCulture);
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", this.Loaibenhan, this.txtsobenhan.Text)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
							this.txtsobenhan.Enabled = false;
							MessageBox.Show("Lưu Thành Công Thông Tin Bệnh Án");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00005B94 File Offset: 0x00003D94
		private void DeleteBenhAn()
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa bệnh án này không? ", "Thông báo", true))
				{
					string loaibenhan = this.Loaibenhan;
					if (loaibenhan != null)
					{
						if (!(loaibenhan == "CTT"))
						{
							if (!(loaibenhan == "TQC"))
							{
								if (!(loaibenhan == "DDC"))
								{
									if (loaibenhan == "THV")
									{
										if (Utility.Int64Dbnull(this.txtidbenhan.Text.Trim()) > 0L)
										{
											new Delete().From(KcbBaThaovong.Schema).Where(KcbBaThaovong.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text.Trim())).Execute();
										}
									}
								}
								else if (Utility.Int64Dbnull(this.txtidbenhan.Text.Trim()) > 0L)
								{
									new Delete().From(KcbBaDatdungcu.Schema).Where(KcbBaDatdungcu.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text.Trim())).Execute();
								}
							}
							else if (Utility.Int64Dbnull(this.txtidbenhan.Text.Trim()) > 0L)
							{
								new Delete().From(KcbBaThaoquecay.Schema).Where(KcbBaThaoquecay.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text.Trim())).Execute();
							}
						}
						else if (Utility.Int64Dbnull(this.txtidbenhan.Text.Trim()) > 0L)
						{
							new Delete().From(KcbBaCaytranhthai.Schema).Where(KcbBaCaytranhthai.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text.Trim())).Execute();
						}
					}
					new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(Utility.sDbnull("")).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00005E44 File Offset: 0x00004044
		private bool KiemTraDuLieu()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtidbenhnhan.Text))
			{
				Utility.ShowMsg("Chưa tồn tại bệnh nhân", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtidbenhnhan.Focus();
				result = false;
			}
			else
			{
				KcbDanhsachBenhnhan kcbDanhsachBenhnhan = SPs.KcbLaythongtinBenhnhan(new long?(Utility.Int64Dbnull(this.txtidbenhnhan.Text))).ExecuteTypedList<KcbDanhsachBenhnhan>().FirstOrDefault<KcbDanhsachBenhnhan>();
				if (kcbDanhsachBenhnhan == null)
				{
					Utility.ShowMsg("Không tồn tại mã bệnh nhân này", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00005ED8 File Offset: 0x000040D8
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.KiemTraDuLieu())
				{
					if (!string.IsNullOrEmpty(this.txtdienthoai.Text))
					{
						new Update(KcbDanhsachBenhnhan.Schema).Set(KcbDanhsachBenhnhan.Columns.DienThoai).EqualTo(this.txtdienthoai.Text).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(this.txtidbenhnhan.Text).Execute();
					}
					switch (this.EmAction)
					{
					case action.Insert:
						this.InsertBenhAn();
						break;
					case action.Update:
						this.UpdateBenhAn();
						break;
					case action.Delete:
						this.DeleteBenhAn();
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
			finally
			{
				this.cmdPrint.Enabled = true;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00005FDC File Offset: 0x000041DC
		private void UpdateBenhAn()
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn sửa thông tin bệnh án này không? ", "Thông báo", true))
				{
					string loaibenhan = this.Loaibenhan;
					if (loaibenhan != null)
					{
						if (!(loaibenhan == "CTT"))
						{
							if (!(loaibenhan == "TQC"))
							{
								if (!(loaibenhan == "DDC"))
								{
									if (loaibenhan == "THV")
									{
										SqlQuery sqlQuery = new Select().From(KcbBaThaovong.Schema).Where(KcbBaThaovong.Columns.SoBenhAn).IsEqualTo(this.txtsobenhan.Text).And(KcbBaThaovong.Columns.IdBenhnhan).IsNotEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text));
										if (sqlQuery.GetRecordCount() > 0)
										{
											KcbBaThaovong kcbBaThaovong = sqlQuery.ExecuteSingle<KcbBaThaovong>();
											Utility.ShowMsg(string.Format("Số bệnh án này đã được sử dụng cho bệnh nhân {0}", kcbBaThaovong.MaLuotkham));
										}
										else
										{
											KcbBaThaovong kcbBaThaovong2 = this.CreateBaThaovong();
											kcbBaThaovong2.Save();
											this.txtidbenhan.Text = kcbBaThaovong2.Id.ToString(CultureInfo.InvariantCulture);
											new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", this.Loaibenhan, this.txtsobenhan.Text)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
										}
									}
								}
								else
								{
									SqlQuery sqlQuery = new Select().From(KcbBaDatdungcu.Schema).Where(KcbBaDatdungcu.Columns.SoBenhAn).IsEqualTo(this.txtsobenhan.Text).And(KcbBaDatdungcu.Columns.IdBenhnhan).IsNotEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text));
									if (sqlQuery.GetRecordCount() > 0)
									{
										KcbBaDatdungcu kcbBaDatdungcu = sqlQuery.ExecuteSingle<KcbBaDatdungcu>();
										Utility.ShowMsg(string.Format("Số bệnh án này đã được sử dụng cho bệnh nhân {0}", kcbBaDatdungcu.MaLuotkham));
									}
									else
									{
										KcbBaDatdungcu kcbBaDatdungcu2 = this.CreateKcbBaDatdungcu();
										kcbBaDatdungcu2.Save();
										this.txtidbenhan.Text = kcbBaDatdungcu2.Id.ToString(CultureInfo.InvariantCulture);
										new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", this.Loaibenhan, this.txtsobenhan.Text)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
									}
								}
							}
							else
							{
								SqlQuery sqlQuery = new Select().From(KcbBaThaoquecay.Schema).Where(KcbBaThaoquecay.Columns.SoBenhAn).IsEqualTo(this.txtsobenhan.Text).And(KcbBaThaoquecay.Columns.IdBenhnhan).IsNotEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text));
								if (sqlQuery.GetRecordCount() > 0)
								{
									KcbBaThaoquecay kcbBaThaoquecay = sqlQuery.ExecuteSingle<KcbBaThaoquecay>();
									Utility.ShowMsg(string.Format("Số bệnh án này đã được sử dụng cho bệnh nhân {0}", kcbBaThaoquecay.MaLuotkham));
								}
								else
								{
									KcbBaThaoquecay kcbBaThaoquecay2 = this.CreateBaThaoquecay();
									kcbBaThaoquecay2.Save();
									this.txtidbenhan.Text = kcbBaThaoquecay2.Id.ToString(CultureInfo.InvariantCulture);
									new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", this.Loaibenhan, this.txtsobenhan.Text)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
								}
							}
						}
						else
						{
							SqlQuery sqlQuery = new Select().From(KcbBaCaytranhthai.Schema).Where(KcbBaCaytranhthai.Columns.SoBenhAn).IsEqualTo(this.txtsobenhan.Text).And(KcbBaCaytranhthai.Columns.IdBenhnhan).IsNotEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text));
							if (sqlQuery.GetRecordCount() > 0)
							{
								KcbBaCaytranhthai kcbBaCaytranhthai = sqlQuery.ExecuteSingle<KcbBaCaytranhthai>();
								Utility.ShowMsg(string.Format("Số bệnh án này đã được sử dụng cho bệnh nhân {0}", kcbBaCaytranhthai.MaLuotkham));
							}
							else
							{
								KcbBaCaytranhthai kcbBaCaytranhthai2 = this.CreateKcbBaCayTranhThai();
								kcbBaCaytranhthai2.Save();
								this.txtidbenhan.Text = kcbBaCaytranhthai2.Id.ToString(CultureInfo.InvariantCulture);
								new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", this.Loaibenhan, this.txtsobenhan.Text)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtsohoso.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhnhan.Text)).Execute();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000657C File Offset: 0x0000477C
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			long value = Utility.Int64Dbnull(this.txtidbenhan.Text, -1);
			long value2 = Utility.Int64Dbnull(this.txtidbenhnhan.Text, -1);
			string maluotkham = Utility.sDbnull(this.txtsohoso.Text, "");
			DataTable dataTable = new DataTable();
			string loaibenhan = this.Loaibenhan;
			string text;
			if (loaibenhan != null)
			{
				if (loaibenhan == "CTT")
				{
					text = "thamkham_benh_an_caytranhthai";
					dataTable = SPs.KcbThamkhamLaythongtinBenhanCaytranhthai(new long?(value), new long?(value2), maluotkham).GetDataSet().Tables[0];
					goto IL_17C;
				}
				if (loaibenhan == "THV")
				{
					text = "thamkham_benh_an_thaovong";
					dataTable = SPs.KcbThamkhamLaythongtinBenhanThaovong(new long?(value), new long?(value2), maluotkham).GetDataSet().Tables[0];
					goto IL_17C;
				}
				if (loaibenhan == "TQC")
				{
					text = "thamkham_benh_an_thaoquecay";
					dataTable = SPs.KcbThamkhamLaythongtinBenhanThaoquecay(new long?(value), new long?(value2), maluotkham).GetDataSet().Tables[0];
					goto IL_17C;
				}
				if (loaibenhan == "DDC")
				{
					text = "thamkham_benh_an_datdungcu";
					dataTable = SPs.KcbThamkhamLaythongtinBenhanDatdungcu(new long?(value), new long?(value2), maluotkham).GetDataSet().Tables[0];
					goto IL_17C;
				}
			}
			text = "thamkham_benh_an_caytranhthai";
			dataTable = SPs.KcbThamkhamLaythongtinBenhanCaytranhthai(new long?(value), new long?(value2), maluotkham).GetDataSet().Tables[0];
			IL_17C:
			THU_VIEN_CHUNG.CreateXML(dataTable, string.Format("{0}.XML", text));
			string text2 = "";
			string path = "";
			ReportDocument report = Utility.GetReport(text, ref text2, ref path);
			if (report != null)
			{
				try
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview("BỆNH ÁN: " + text2, report, true, true);
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = text;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "sTitleReport", text2);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtpngaythuchien.Value));
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, Convert.ToDateTime(dataTable.Rows[0]["ngay_thuchien"].ToString())));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
					this.UpdateInThongTinBenhAn();
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
				finally
				{
					Utility.FreeMemory(report);
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000068C0 File Offset: 0x00004AC0
		private void UpdateInThongTinBenhAn()
		{
			string loaibenhan = this.Loaibenhan;
			if (loaibenhan != null)
			{
				if (loaibenhan == "CTT")
				{
					new Update(KcbBaCaytranhthai.Schema).Set(KcbBaCaytranhthai.Columns.SolanIn).EqualTo(1).Set(KcbBaCaytranhthai.Columns.NguoiIn).EqualTo(globalVariables.UserName).Set(KcbBaCaytranhthai.Columns.NgayIn).EqualTo(globalVariables.SysDate).Where(KcbBaCaytranhthai.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text, -1)).Execute();
					return;
				}
				if (loaibenhan == "THV")
				{
					new Update(KcbBaThaovong.Schema).Set(KcbBaThaovong.Columns.SolanIn).EqualTo(Utility.Int32Dbnull(KcbBaThaovong.Columns.SolanIn) + 1).Set(KcbBaThaovong.Columns.NguoiIn).EqualTo(globalVariables.UserName).Set(KcbBaThaovong.Columns.NgayIn).EqualTo(globalVariables.SysDate).Where(KcbBaThaovong.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text, -1)).Execute();
					return;
				}
				if (loaibenhan == "TQC")
				{
					new Update(KcbBaThaoquecay.Schema).Set(KcbBaThaoquecay.Columns.SolanIn).EqualTo(1).Set(KcbBaThaoquecay.Columns.NguoiIn).EqualTo(globalVariables.UserName).Set(KcbBaThaoquecay.Columns.NgayIn).EqualTo(globalVariables.SysDate).Where(KcbBaThaoquecay.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text, -1)).Execute();
					return;
				}
				if (loaibenhan == "DDC")
				{
					new Update(KcbBaDatdungcu.Schema).Set(KcbBaDatdungcu.Columns.SolanIn).EqualTo(1).Set(KcbBaDatdungcu.Columns.NguoiIn).EqualTo(globalVariables.UserName).Set(KcbBaDatdungcu.Columns.NgayIn).EqualTo(globalVariables.SysDate).Where(KcbBaDatdungcu.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text, -1)).Execute();
					return;
				}
			}
			new Update(KcbBaCaytranhthai.Schema).Set(KcbBaCaytranhthai.Columns.SolanIn).EqualTo(1).Set(KcbBaCaytranhthai.Columns.NguoiIn).EqualTo(globalVariables.UserName).Set(KcbBaCaytranhthai.Columns.NgayIn).EqualTo(globalVariables.SysDate).Where(KcbBaCaytranhthai.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtidbenhan.Text, -1)).Execute();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00006BA7 File Offset: 0x00004DA7
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00006BB1 File Offset: 0x00004DB1
		private void cmdNew_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00006BB4 File Offset: 0x00004DB4
		private void cmdxoabenhan_Click(object sender, EventArgs e)
		{
			try
			{
				this.DeleteBenhAn();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000002 RID: 2
		public action EmAction = action.Insert;

		// Token: 0x04000003 RID: 3
		public string Loaibenhan = "";

		// Token: 0x04000004 RID: 4
		private bool _suaBenhAn;

		// Token: 0x04000005 RID: 5
		public long Idbenhnhan = 1896L;
	}
}
