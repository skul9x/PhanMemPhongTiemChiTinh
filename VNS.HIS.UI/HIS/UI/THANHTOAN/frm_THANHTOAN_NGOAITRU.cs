using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using NLog;
using SubSonic;
using VMS.HIS.BHYT;
using VMS.HIS.BHYT.Class;
using VMS.HIS.HLC.ASTM;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UCs.Noitru;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.Dungchung;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.HOADONDO;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x0200012A RID: 298
	public partial class frm_THANHTOAN_NGOAITRU : Form
	{
		// Token: 0x06001F8D RID: 8077 RVA: 0x003DB52C File Offset: 0x003D972C
		public frm_THANHTOAN_NGOAITRU(string Args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Args = Args;
			List<string> list = Args.Split(new char[]
			{
				';'
			}).ToList<string>();
			foreach (string text in list)
			{
				this.kieukham = this.kieukham + "," + text.Split(new char[]
				{
					'-'
				})[1];
			}
			this.cmdChuyenCLS.Visible = (this.cmdDungChuyenCLS.Visible = (this.cmdDanhsachinphoi.Visible = (this.cmdHoanung.Visible = (this.cmdChiphithem.Visible = (this.cmdHuyInPhoiBHYT.Visible = (this.cmdChuyenDT.Visible = !this.Args.Contains("KN")))))));
			base.KeyPreview = true;
			this.dtFromDate.Value = (this.dtPaymentDate.Value = (this.dtInput_Date.Value = (this.dtToDate.Value = globalVariables.SysDate)));
			Utility.grdExVisiableColName(this.grdPayment, "cmdHUY_PHIEUTHU", globalVariables.IsAdmin);
			Utility.grdExVisiableColName(this.grdPhieuChi, "cmdHuyPhieuChi", globalVariables.IsAdmin);
			if (this.grdPayment.RootTable.Columns.Contains(KcbThanhtoan.Columns.NgayThanhtoan))
			{
				this.grdPayment.RootTable.Columns[KcbThanhtoan.Columns.NgayThanhtoan].Selectable = (Utility.Coquyen("quyen_suangay_thanhtoan") || globalVariables.IsAdmin);
			}
			if (this.grdPhieuChi.RootTable.Columns.Contains(KcbThanhtoan.Columns.NgayThanhtoan))
			{
				this.grdPhieuChi.RootTable.Columns[KcbThanhtoan.Columns.NgayThanhtoan].Selectable = (Utility.Coquyen("quyen_suangay_thanhtoan") || globalVariables.IsAdmin);
			}
			this.cmdCreatePres.Visible = (Utility.Coquyen("thanhtoan_coquyen_thamkham") || globalVariables.IsAdmin);
			this.cmdCauHinh.Visible = (Utility.Coquyen("thanhtoan_coquyen_cauhinh") || globalVariables.IsAdmin);
			this.LoadLaserPrinters();
			this.CauHinh();
			this.log = LogManager.GetLogger(base.Name);
			this.getColorMessage = this.lblMessage.BackColor;
			this.InitEvents();
			PropertyLib._xmlproperties = PropertyLib.GetXMLProperties();
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x003DB938 File Offset: 0x003D9B38
		private void InitEvents()
		{
			base.Load += this.frm_THANHTOAN_NGOAITRU_Load;
			base.FormClosing += this.frm_THANHTOAN_NGOAITRU_FormClosing;
			base.KeyDown += this.frm_THANHTOAN_NGOAITRU_KeyDown;
			this.txtMaLanKham.TextChanged += this.txtMaLanKham_TextChanged;
			this.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
			this.txtMaLanKham.LostFocus += this.txtMaLanKham_LostFocus;
			this.txtTenBenhNhan.KeyDown += this.txtTenBenhNhan_KeyDown;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.cmdCapnhatngayinphoiBHYT.Click += this.cmdCapnhatngayinphoiBHYT_Click;
			this.grdHoaDonCapPhat.SelectionChanged += this.grdHoaDonCapPhat_SelectionChanged;
			this.cmdThanhToan.Click += this.cmdThanhToan_Click;
			this.cmdInphoiBHYT.Click += this.cmdInphoiBHYT_Click;
			this.cmdHuyThanhToan.Click += this.cmdHuyThanhToan_Click;
			this.cmdsave.Click += this.cmdsave_Click;
			this.cmdxoa.Click += this.cmdxoa_Click;
			this.txtSerie.Leave += this.txtSerie_Leave;
			this.txtSerie.KeyDown += this.txtSerie_KeyDown;
			this.grdPayment.CellUpdated += this.grdPayment_CellUpdated;
			this.grdPayment.ColumnButtonClick += this.grdPayment_ColumnButtonClick;
			this.grdPayment.SelectionChanged += this.grdPayment_SelectionChanged;
			this.grdPhieuChi.CellUpdated += this.grdPhieuChi_CellUpdated;
			this.grdPhieuChi.ColumnButtonClick += this.grdPhieuChi_ColumnButtonClick;
			this.cmdChuyenDT.Click += this.cmdChuyenDT_Click;
			this.cmdInhoadon.Click += this.cmdInhoadon_Click;
			this.chkCreateDate.CheckedChanged += this.chkCreateDate_CheckedChanged;
			this.cmdHuyInPhoiBHYT.Click += this.cmdHuyInPhoiBHYT_Click;
			this.mnuSuaSoBienLai.Click += this.mnuSuaSoBienLai_Click;
			this.mnuInLaiBienLai.Click += this.mnuInLaiBienLai_Click;
			this.mnuHuyHoaDon.Click += this.mnuHuyHoaDon_Click;
			this.mnuLayhoadondo.Click += this.mnuLayhoadondo_Click;
			this.grdDSKCB.RowCheckStateChanged += this.grdDSKCB_RowCheckStateChanged;
			this.grdDSKCB.ColumnHeaderClick += this.grdDSKCB_ColumnHeaderClick;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.grdList.ColumnButtonClick += this.grdList_ColumnButtonClick;
			this.grdList.FormattingRow += this.grdList_FormattingRow;
			this.grdList.KeyDown += this.grdList_KeyDown;
			this.grdThongTinChuaThanhToan.UpdatingCell += this.grdThongTinChuaThanhToan_UpdatingCell;
			this.grdThongTinChuaThanhToan.CellValueChanged += this.grdThongTinChuaThanhToan_CellValueChanged;
			this.grdThongTinChuaThanhToan.CellUpdated += this.grdThongTinChuaThanhToan_CellUpdated;
			this.grdThongTinChuaThanhToan.ColumnHeaderClick += this.grdThongTinChuaThanhToan_ColumnHeaderClick;
			this.grdThongTinChuaThanhToan.RowCheckStateChanged += this.grdThongTinChuaThanhToan_RowCheckStateChanged;
			this.grdThongTinChuaThanhToan.GroupsChanged += this.grdThongTinChuaThanhToan_GroupsChanged;
			this.grdThongTinChuaThanhToan.EditingCell += this.grdThongTinChuaThanhToan_EditingCell;
			this.grdThongTinDaThanhToan.CellValueChanged += this.grdThongTinDaThanhToan_CellValueChanged;
			this.grdThongTinDaThanhToan.CellUpdated += this.grdThongTinDaThanhToan_CellUpdated;
			this.grdThongTinDaThanhToan.ColumnHeaderClick += this.grdThongTinDaThanhToan_ColumnHeaderClick;
			this.cmdLayThongTinDaThanhToan.Click += this.cmdLayThongTinDaThanhToan_Click;
			this.cmdTraLaiTien.Click += this.cmdTraLaiTien_Click;
			this.cmdInPhieuChi.Click += this.cmdInPhieuChi_Click;
			this.cmdLuuLai.Click += this.cmdLuuLai_Click;
			this.cmdCapnhatngayBHYT.Click += this.cmdCapnhatngayBHYT_Click;
			this.cmdLaylaiThongTin.Click += this.cmdLaylaiThongTin_Click;
			this.cmdPrintProperties.Click += this.cmdPrintProperties_Click;
			this.txtYear_Of_Birth.TextChanged += this.txtYear_Of_Birth_TextChanged;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkCreateDate.Checked);
			this.chkHoixacnhanhuythanhtoan.CheckedChanged += this.chkHoixacnhanhuythanhtoan_CheckedChanged;
			this.chkHoixacnhanthanhtoan.CheckedChanged += this.chkHoixacnhanthanhtoan_CheckedChanged;
			this.chkPreviewHoadon.CheckedChanged += this.chkPreviewHoadon_CheckedChanged;
			this.chkPreviewInBienlai.CheckedChanged += this.chkPreviewInBienlai_CheckedChanged;
			this.chkPreviewInphoiBHYT.CheckedChanged += this.chkPreviewInphoiBHYT_CheckedChanged;
			this.chkTudonginhoadonsauthanhtoan.CheckedChanged += this.chkTudonginhoadonsauthanhtoan_CheckedChanged;
			this.chkViewtruockhihuythanhtoan.CheckedChanged += this.chkViewtruockhihuythanhtoan_CheckedChanged;
			this.cbomayinhoadon.SelectedIndexChanged += this.cbomayinhoadon_SelectedIndexChanged;
			this.cbomayinphoiBHYT.SelectedIndexChanged += this.cbomayinphoiBHYT_SelectedIndexChanged;
			this.chkHienthiDichvusaukhinhannutthanhtoan.CheckedChanged += this.chkHienthichuathanhtoan_CheckedChanged;
			this.cmdSaveforNext.Click += this.cmdSaveforNext_Click;
			this.cmdInBienlai.Click += this.cmdInBienlai_Click;
			this.cmdInBienlaiTonghop.Click += this.cmdInBienlaiTonghop_Click;
			this.cmdInphieuDCT.Click += this.cmdInphieuDCT_Click;
			this.tabThongTinCanThanhToan.SelectedTabChanged += this.tabThongTinCanThanhToan_SelectedTabChanged;
			this.mnuHuyChietkhau.Click += this.mnuHuyChietkhau_Click;
			this.cmdKhaibaoHoadondo.Click += this.cmdKhaibaoHoadondo_Click;
			this.cmdSaveICD.Click += this.cmdSaveICD_Click;
			this.cmdCalculator.Click += this.cmdCalculator_Click;
			this.mnuCapnhatPTTT.Click += this.mnuCapnhatPTTT_Click;
			this.txtPttt._OnShowData += this.txtPttt__OnShowData;
			this.cmdChiphithem.Click += this.cmdChiphithem_Click;
			this.mnuPhanbotientheoPTTT.Click += this.mnuPhanbotientheoPTTT_Click;
			this.cmdHoanung.Click += this.cmdHoanung_Click;
			this.mnuTutuc.Click += this.mnuTutuc_Click;
			this.grdThongTinChuaThanhToan.SelectionChanged += this.grdThongTinChuaThanhToan_SelectionChanged;
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x003DC0F5 File Offset: 0x003DA2F5
		private void grdThongTinChuaThanhToan_SelectionChanged(object sender, EventArgs e)
		{
			this.ChangeMenu(this.grdThongTinChuaThanhToan.CurrentRow);
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x003DC10C File Offset: 0x003DA30C
		private bool UpdateTutuc(long id, int idLoaithanhtoan, byte tuTuc, ref decimal BNCT, ref decimal BHCT)
		{
			bool flag = false;
			bool result;
			try
			{
				switch (idLoaithanhtoan)
				{
				case 0:
				case 1:
				{
					KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(id);
					if (kcbDangkyKcb != null)
					{
						flag = TinhCLS.CapnhatTrangthaiTutuc(kcbDangkyKcb, this.objLuotkham, false, tuTuc, Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0));
					}
					break;
				}
				case 2:
				case 8:
				case 9:
				case 11:
				{
					KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(id);
					if (kcbChidinhclsChitiet != null)
					{
						flag = TinhCLS.CapnhatTrangthaiTutuc(kcbChidinhclsChitiet, this.objLuotkham, false, tuTuc, Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0));
					}
					break;
				}
				case 3:
				case 5:
				{
					KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(id);
					if (kcbDonthuocChitiet != null)
					{
						flag = TinhCLS.CapnhatTrangthaiTutuc(kcbDonthuocChitiet, this.objLuotkham, false, tuTuc, Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0));
					}
					break;
				}
				case 4:
				{
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(id);
					if (noitruPhanbuonggiuong != null)
					{
						flag = TinhCLS.CapnhatTrangthaiTutuc(noitruPhanbuonggiuong, this.objLuotkham, false, tuTuc, Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0));
					}
					break;
				}
				case 10:
				{
					KcbDangkySokham kcbDangkySokham = ReadOnlyRecord<KcbDangkySokham>.FetchByID(id);
					if (kcbDangkySokham != null)
					{
						flag = TinhCLS.CapnhatTrangthaiTutuc(kcbDangkySokham, this.objLuotkham, false, tuTuc, Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0));
					}
					break;
				}
				}
				result = flag;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = false;
			}
			return result;
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x003DC2DC File Offset: 0x003DA4DC
		private void UpdateAllValues()
		{
			decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
			foreach (object obj in this.m_dtChiPhiThanhtoan.DefaultView)
			{
				DataRowView dataRowView = (DataRowView)obj;
				if (Utility.Int32Dbnull(dataRowView["tinh_chiphi"], 0) == 1 && Utility.Int32Dbnull(dataRowView["trangthai_huy"], 0) == 0)
				{
					if (Utility.Int32Dbnull(dataRowView[KcbChidinhclsChitiet.Columns.TuTuc], 0) == 0)
					{
						decimal num;
						if (this.objLuotkham.DungTuyen == 1)
						{
							num = Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.DonGia], 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (this.objLuotkham.TrangthaiNoitru <= 0)
						{
							num = Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.DonGia], 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
						}
						else
						{
							num = Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.DonGia], 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
						}
						decimal num2 = Utility.DecimaltoDbnull(this.gridExRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m - num;
						dataRowView[KcbChidinhclsChitiet.Columns.BhytChitra] = num;
						dataRowView[KcbChidinhclsChitiet.Columns.BnhanChitra] = num2;
						dataRowView["TT_TUTUC"] = 0;
						dataRowView["TT_BN_KHONG_TUTUC"] = Utility.Int32Dbnull(dataRowView[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * Utility.Int32Dbnull(dataRowView[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					}
					else
					{
						dataRowView[KcbChidinhclsChitiet.Columns.BhytChitra] = 0;
						dataRowView[KcbChidinhclsChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(this.gridExRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m;
						dataRowView["TT_TUTUC"] = Utility.Int32Dbnull(dataRowView[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * Utility.Int32Dbnull(dataRowView[KcbChidinhclsChitiet.Columns.SoLuong], 0);
						dataRowView["TT_BN_KHONG_TUTUC"] = 0;
					}
					dataRowView["TT_BHYT"] = Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.BhytChitra], 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRowView["TT_BN"] = (Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.PhuThu], 0)) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRowView["TT"] = (Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.DonGia], 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m + Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.PhuThu], 0)) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRowView["TT_PHUTHU"] = Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.PhuThu], 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRowView["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.DonGia], 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRowView["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * Utility.DecimaltoDbnull(dataRowView[KcbChidinhclsChitiet.Columns.SoLuong], 0);
				}
			}
			this.SetSumTotalProperties();
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x003DC930 File Offset: 0x003DAB30
		private void mnuTutuc_Click(object sender, EventArgs e)
		{
			try
			{
				decimal num = 0m;
				decimal num2 = 0m;
				bool flag = false;
				foreach (object obj in ((IEnumerable)this.grdThongTinChuaThanhToan.SelectedItems))
				{
					GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)obj;
					GridEXRow row = gridEXSelectedItem.GetRow();
					if (row.RowType == RowType.Record)
					{
						long id = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(row, "id_phieu_chitiet"), -1);
						byte idLoaithanhtoan = Utility.ByteDbnull(Utility.GetValueFromGridColumn(row, "id_loaithanhtoan"), -1);
						int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(row, KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (this.mnuTutuc.Tag.ToString() == "0")
						{
							if (num3 > 0)
							{
								flag = true;
								Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái tự túc. Đề nghị bạn kiểm tra lại");
								break;
							}
							if (this.UpdateTutuc(id, (int)idLoaithanhtoan, 1, ref num, ref num2))
							{
							}
						}
						else
						{
							if (num3 > 0)
							{
								flag = true;
								break;
							}
							if (this.UpdateTutuc(id, (int)idLoaithanhtoan, 0, ref num, ref num2))
							{
							}
						}
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Một số dịch vụ bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái tự túc. Đề nghị bạn kiểm tra lại\n Nhấn OK để kết thúc việc cập nhật");
				}
				this.GetData();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x003DCB18 File Offset: 0x003DAD18
		private void ChangeMenu(GridEXRow row)
		{
			this.mnuTutuc.Text = ((Utility.GetValueFromGridColumn(row, KcbThanhtoanChitiet.Columns.TuTuc) == "1") ? "Giá đối tượng" : "Tự túc");
			this.mnuTutuc.Tag = Utility.GetValueFromGridColumn(row, KcbThanhtoanChitiet.Columns.TuTuc);
			this.mnuTronggoi.Text = ((Utility.GetValueFromGridColumn(row, KcbThanhtoanChitiet.Columns.TrongGoi) == "1") ? "Ngoài gói" : "Trong gói");
			this.mnuTronggoi.Tag = Utility.GetValueFromGridColumn(row, KcbThanhtoanChitiet.Columns.TrongGoi);
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x003DCBB4 File Offset: 0x003DADB4
		private void cmdHoanung_Click(object sender, EventArgs e)
		{
			this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
			if (this.cmdHoanung.Tag.ToString() == "0")
			{
				if (this.objLuotkham.TrangthaiNoitru > 0)
				{
					Utility.ShowMsg("Bệnh nhân đã vào viện nội trú nên bạn không được phép hoàn ứng các tạm ứng ngoại trú");
				}
				else
				{
					SPs.NoitruHoanung(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan), new DateTime?(this.dtPaymentDate.Value), new int?((int)globalVariables.gv_intIDNhanvien), globalVariables.UserName, new int?(Utility.Int32Dbnull(this.objLuotkham.IdKhoanoitru, -1)), new long?(Utility.Int64Dbnull(this.objLuotkham.IdRavien, -1)), new int?(Utility.Int32Dbnull(this.objLuotkham.IdBuong, -1)), new int?(Utility.Int32Dbnull(this.objLuotkham.IdGiuong, -1)), new byte?(0)).Execute();
					this.cmdHoanung.Tag = "1";
					this.cmdHoanung.Text = "Hủy hoàn ứng";
				}
			}
			else if (this.objLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã thanh toán nội trú nên bạn không được phép hủy hoàn ứng");
			}
			else
			{
				SPs.NoitruHuyhoanung(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan), new byte?(0)).Execute();
				this.cmdHoanung.Tag = "0";
				this.cmdHoanung.Text = "Hoàn ứng";
			}
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x003DCD9C File Offset: 0x003DAF9C
		private void mnuPhanbotientheoPTTT_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdPayment))
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.IdThanhtoan].Value, -1);
				frm_PhanbotientheoPTTT frm_PhanbotientheoPTTT = new frm_PhanbotientheoPTTT(this.v_Payment_ID);
				frm_PhanbotientheoPTTT.ShowDialog();
			}
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x003DCE00 File Offset: 0x003DB000
		private void cmdChiphithem_Click(object sender, EventArgs e)
		{
			DataRow[] array = this.m_dtChiPhiThanhtoan.Select(KcbThanhtoanChitiet.Columns.IdLoaithanhtoan + "=9");
			if (array.Length <= 0)
			{
				this.ThemChiphithem();
			}
			else
			{
				this.CapnhatChiphithem(Utility.Int64Dbnull(array[0]["id_phieu"], 0));
			}
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x003DCE5C File Offset: 0x003DB05C
		private void ThemChiphithem()
		{
			try
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 2);
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.Exam_ID = -1;
				frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
				frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
				frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.GetData();
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi:" + ex.Message);
			}
			finally
			{
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.SelectAll();
			}
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x003DCF48 File Offset: 0x003DB148
		private void CapnhatChiphithem(long idChidinh)
		{
			try
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("CHIPHITHEM", 2);
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.Exam_ID = -1;
				frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
				frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
				frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = idChidinh.ToString();
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.GetData();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.SelectAll();
			}
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x003DD01C File Offset: 0x003DB21C
		private void txtPttt__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtPttt.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtPttt.myCode;
				this.txtPttt.Init();
				this.txtPttt.SetCode(myCode);
				this.txtPttt.Focus();
			}
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x003DD080 File Offset: 0x003DB280
		private void mnuCapnhatPTTT_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdPayment))
			{
				this.CapnhatPTTT();
			}
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x003DD0A8 File Offset: 0x003DB2A8
		private void CapnhatPTTT()
		{
			try
			{
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x003DD0D8 File Offset: 0x003DB2D8
		private void cmdCalculator_Click(object sender, EventArgs e)
		{
			Utility.OpenProcess("Calc");
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x003DD134 File Offset: 0x003DB334
		private void cmdSaveICD_Click(object sender, EventArgs e)
		{
			if (this.isValidICD())
			{
				this.objLuotkham.TrangthaiNgoaitru = new byte?(1);
				this.objLuotkham.Locked = 1;
				ActionResult actionResult = this._THANHTOAN.UpdateIcd10(this.objLuotkham, Utility.DoTrim(this.txtICD.MyCode), Utility.DoTrim(this.txtICD.MyText));
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						IEnumerable<GridEXRow> source = from nguoibenh in this.grdList.GetDataRows()
						where nguoibenh.RowType == RowType.Record && Utility.Int32Dbnull(nguoibenh.Cells[KcbLuotkham.Columns.MaLuotkham].Value) == Utility.Int32Dbnull(this.txtPatient_Code.Text)
						select nguoibenh;
						if (source.Any<GridEXRow>())
						{
							GridEXRow gridEXRow = source.FirstOrDefault<GridEXRow>();
							if (gridEXRow != null)
							{
								gridEXRow.BeginEdit();
								gridEXRow.Cells[KcbLuotkham.Columns.Locked].Value = 1;
								gridEXRow.Cells[KcbLuotkham.Columns.MabenhChinh].Value = this.txtICD.MyCode;
								gridEXRow.Cells[KcbLuotkham.Columns.NguoiKetthuc].Value = globalVariables.UserName;
								gridEXRow.Cells[KcbLuotkham.Columns.NgayKetthuc].Value = globalVariables.SysDate;
								gridEXRow.EndEdit();
							}
							this.grdList.UpdateData();
							Utility.GotoNewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, Utility.sDbnull(this.txtPatient_Code.Text));
						}
					}
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình lưu mã bệnh");
				}
				this.objLuotkham.MabenhChinh = Utility.DoTrim(this.txtICD.MyCode);
			}
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x003DD2E8 File Offset: 0x003DB4E8
		private bool isValidICD()
		{
			if (Utility.DoTrim(this.txtICD.MyCode) == "-1")
			{
				Utility.ShowMsg("Bạn cần nhập mã bệnh chính theo chuẩn ICD 10 trước khi lưu");
				this.txtICD.Focus();
			}
			if (globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + "='" + Utility.DoTrim(this.txtICD.MyCode) + "'").Length <= 0)
			{
				Utility.ShowMsg("Mã bệnh chính bạn nhập không tồn tại trong hệ thống của chúng tôi\n Bạn có thể kiểm tra danh mục ICD 10 và thêm mã này vào.\nMời bạn nhấn OK để chọn mã bệnh từ danh mục");
			}
			return true;
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x003DD37C File Offset: 0x003DB57C
		private void cmdKhaibaoHoadondo_Click(object sender, EventArgs e)
		{
			frm_List_RedInvoice frm_List_RedInvoice = new frm_List_RedInvoice();
			frm_List_RedInvoice.ShowDialog();
			this.LoadInvoiceInfo();
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x003DD3A0 File Offset: 0x003DB5A0
		private void cmdPrintProperties_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._MayInProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x003DD3C8 File Offset: 0x003DB5C8
		private void chkPreviewInBienlai_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInBienlai = this.chkPreviewInBienlai.Checked;
			}
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x003DD3F8 File Offset: 0x003DB5F8
		private void grdThongTinChuaThanhToan_EditingCell(object sender, EditingCellEventArgs e)
		{
			if (this.grdThongTinChuaThanhToan.CurrentColumn != null)
			{
				this.grdThongTinChuaThanhToan.CurrentColumn.InputMask = "";
			}
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x003DD430 File Offset: 0x003DB630
		private void mnuLayhoadondo_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.mnuLayhoadondo.Tag.ToString() == "1")
				{
					long num = -1L;
					long idHdonLog_huy = -1L;
					if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn cập nhật lấy hóa đơn đỏ với số serie {0} cho thanh toán đang chọn hay không?", Utility.DoTrim(this.txtSerie.Text)), "Cảnh báo", true))
					{
						if (this.checkSerie(ref idHdonLog_huy))
						{
							if (this._THANHTOAN.LayHoadondo((long)Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1), Utility.DoTrim(this.txtMauHD.Text), Utility.DoTrim(this.txtKiHieu.Text), Utility.DoTrim(this.txtMaQuyen.Text), Utility.DoTrim(this.txtSerie.Text), Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat), -1), idHdonLog_huy, ref num) == ActionResult.Success)
							{
								this.grdPayment.CurrentRow.BeginEdit();
								this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.MauHoadon].Value = Utility.DoTrim(this.txtMauHD.Text);
								this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.KiHieu].Value = Utility.DoTrim(this.txtKiHieu.Text);
								this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.MaQuyen].Value = Utility.DoTrim(this.txtMaQuyen.Text);
								this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.Serie].Value = Utility.DoTrim(this.txtSerie.Text);
								this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value = num;
								this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdCapphat].Value = Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat), -1);
								this.grdPayment.CurrentRow.EndEdit();
								this.grdHoaDonCapPhat.CurrentRow.BeginEdit();
								this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieHientai].Value = Utility.sDbnull(this.txtSerie.Text);
								this.grdHoaDonCapPhat.CurrentRow.EndEdit();
								this.txtSerie.Text = Utility.sDbnull(Utility.Int32Dbnull(this.txtSerie.Text) + 1);
								this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.txtSerieDau.Text).Length, '0');
								Utility.ShowMsg("Đã thực hiện cập nhật lấy hóa đơn đỏ cho thanh toán đang chọn thành công");
							}
							else
							{
								Utility.ShowMsg("Lỗi khi cập nhật lấy hóa đơn đỏ cho thanh toán đang chọn. Liên hệ nhà cung cấp phần mềm để được trợ giúp");
							}
						}
					}
				}
				else if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn hủy lấy hóa đơn đỏ cho thanh toán đang chọn hay không?", Utility.DoTrim(this.txtSerie.Text)), "Cảnh báo", true))
				{
					if (this._THANHTOAN.BoHoadondo((long)Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdHdonLog), -1)) == ActionResult.Success)
					{
						this.grdPayment.CurrentRow.BeginEdit();
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.MauHoadon].Value = "";
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.KiHieu].Value = "";
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.MaQuyen].Value = "";
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.Serie].Value = "";
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value = -1;
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdCapphat].Value = -1;
						this.grdPayment.CurrentRow.EndEdit();
						Utility.ShowMsg("Đã thực hiện hủy hóa đơn đỏ cho thanh toán đang chọn thành công");
					}
					else
					{
						Utility.ShowMsg("Lỗi khi hủy hóa đơn đỏ cho thanh toán đang chọn. Liên hệ nhà cung cấp phần mềm để được trợ giúp");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyContextMenu();
			}
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x003DD928 File Offset: 0x003DBB28
		private bool checkSerie(ref long IdHdonLog)
		{
			bool result;
			try
			{
				if (string.IsNullOrEmpty(this.txtMauHD.Text))
				{
					Utility.ShowMsg("Mẫu số biên lai không được để trống");
					this.txtMauHD.Focus();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMaQuyen.Text))
				{
					Utility.ShowMsg("Mã quyển không được để trống");
					this.txtMaQuyen.Focus();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtKiHieu.Text))
				{
					Utility.ShowMsg("Ký hiệu biên lai không được để trống");
					this.txtKiHieu.Focus();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtSerie.Text))
				{
					Utility.ShowMsg("Số biên lai không được để trống");
					this.txtSerie.Focus();
					result = false;
				}
				else
				{
					QueryCommand queryCommand = HoadonLog.CreateQuery().BuildCommand();
					queryCommand.CommandType = CommandType.Text;
					queryCommand.CommandSql = string.Concat(new string[]
					{
						"SELECT * FROM hoadon_capphat lhm WHERE lhm.mau_hoadon = '",
						Utility.DoTrim(this.txtMauHD.Text),
						"' AND lhm.MA_QUYEN = '",
						Utility.DoTrim(this.txtMaQuyen.Text),
						"' AND lhm.KI_HIEU ='",
						Utility.DoTrim(this.txtKiHieu.Text),
						"' AND (CONVERT(INT,lhm.SERIE_DAU) <= CONVERT(INT,'",
						Utility.DoTrim(this.txtSerie.Text),
						"') AND CONVERT(INT, lhm.SERIE_CUOI) >= CONVERT(INT,'",
						Utility.DoTrim(this.txtSerie.Text),
						"'))"
					});
					DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tồn tại số serie trong dải serie của lần cấp phát đang chọn. Mời bạn kiểm tra lại");
						result = false;
					}
					else
					{
						HoadonLog hoadonLog = new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.MauHoadon).IsEqualTo(Utility.DoTrim(this.txtMauHD.Text)).And(HoadonLog.Columns.KiHieu).IsEqualTo(Utility.DoTrim(this.txtKiHieu.Text)).And(HoadonLog.Columns.MaQuyen).IsEqualTo(Utility.DoTrim(this.txtMaQuyen.Text)).And(HoadonLog.Columns.Serie).IsEqualTo(Utility.DoTrim(this.txtSerie.Text)).ExecuteSingle<HoadonLog>();
						if (hoadonLog != null)
						{
							if (Utility.Int32Dbnull(hoadonLog.TrangThai) > 0)
							{
								if (Utility.AcceptQuestion(string.Format("Số seri {0} đã được hủy. Bạn có chắc chắn muốn sử dụng lại serie này cho thanh toán đang chọn ?", this.txtSerie.Text), "Xác nhận", true))
								{
									IdHdonLog = hoadonLog.IdHdonLog;
								}
							}
							else
							{
								this.LoadInvoiceInfo();
							}
						}
						result = true;
					}
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x003DDC38 File Offset: 0x003DBE38
		private void grdThongTinChuaThanhToan_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			if (e.Row != null)
			{
				e.Row.BeginEdit();
				e.Row.Cells["colChon"].Value = Utility.ByteDbnull((e.CheckState == RowCheckState.Checked) ? 1 : 0);
				e.Row.EndEdit();
			}
			this.SetSumTotalProperties();
			this.ModifyCommand();
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x003DDCB4 File Offset: 0x003DBEB4
		private void mnuHuyChietkhau_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetDataRows())
				{
					if (Utility.Int64Dbnull(gridEXRow.Cells["trangthai_thanhtoan"].Value, 1) == 0L)
					{
						gridEXRow.BeginEdit();
						gridEXRow.Cells["tile_chietkhau"].Value = 0;
						gridEXRow.Cells["tien_chietkhau"].Value = 0;
						gridEXRow.EndEdit();
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.SetSumTotalProperties();
			}
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x003DDD90 File Offset: 0x003DBF90
		private void mnuUpdatePrice_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham != null)
			{
				this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteSingle<KcbLuotkham>();
				if (THU_VIEN_CHUNG.UpdatePtramBhyt(this.objLuotkham, -1) == ActionResult.Success)
				{
					this.GetData();
				}
			}
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x003DDE20 File Offset: 0x003DC020
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.isValidGrid(this.grdList) && e.KeyCode == Keys.Return)
			{
				this.GetData();
			}
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x003DDE59 File Offset: 0x003DC059
		private void tabThongTinCanThanhToan_SelectedTabChanged(object sender, TabEventArgs e)
		{
			this.tabThongTinThanhToan.Height = ((this.tabThongTinCanThanhToan.SelectedTab == this.TabpageCauhinh) ? 0 : 168);
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x003DDE84 File Offset: 0x003DC084
		private void cmdInphieuDCT_Click(object sender, EventArgs e)
		{
			this.InPhieuDCT();
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x003DDE90 File Offset: 0x003DC090
		private void cmdInBienlaiTonghop_Click(object sender, EventArgs e)
		{
			int payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(true, payment_ID, this.objLuotkham);
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x003DDED0 File Offset: 0x003DC0D0
		private void cmdInBienlai_Click(object sender, EventArgs e)
		{
			int payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, payment_ID, this.objLuotkham);
			this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x003DDF24 File Offset: 0x003DC124
		private void chkHienthichuathanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded && this.m_dtChiPhiThanhtoan != null && this.m_dtChiPhiThanhtoan.Columns.Count > 0 && this.m_dtChiPhiThanhtoan.Rows.Count > 0)
			{
				this.m_dtChiPhiThanhtoan.DefaultView.RowFilter = "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : "");
			}
			PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan = this.chkHienthiDichvusaukhinhannutthanhtoan.Checked;
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x003DDFBD File Offset: 0x003DC1BD
		private void cmdSaveforNext_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x003DDFD8 File Offset: 0x003DC1D8
		private void cbomayinphoiBHYT_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInBienlai = this.cbomayinphoiBHYT.Text;
			}
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x003DE008 File Offset: 0x003DC208
		private void cbomayinhoadon_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInHoadon = this.cbomayinhoadon.Text;
			}
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x003DE038 File Offset: 0x003DC238
		private void chkViewtruockhihuythanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan = this.chkViewtruockhihuythanhtoan.Checked;
			}
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x003DE068 File Offset: 0x003DC268
		private void chkTudonginhoadonsauthanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan = this.chkTudonginhoadonsauthanhtoan.Checked;
			}
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x003DE098 File Offset: 0x003DC298
		private void chkPreviewInphoiBHYT_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInPhoiBHYT = this.chkPreviewInphoiBHYT.Checked;
			}
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x003DE0C8 File Offset: 0x003DC2C8
		private void chkPreviewHoadon_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInHoadon = this.chkPreviewHoadon.Checked;
			}
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x003DE0F8 File Offset: 0x003DC2F8
		private void chkHoixacnhanthanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan = this.chkHoixacnhanthanhtoan.Checked;
			}
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x003DE128 File Offset: 0x003DC328
		private void chkHoixacnhanhuythanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan = this.chkHoixacnhanhuythanhtoan.Checked;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06001FB7 RID: 8119 RVA: 0x003DE158 File Offset: 0x003DC358
		// (set) Token: 0x06001FB8 RID: 8120 RVA: 0x003DE170 File Offset: 0x003DC370
		private int SplitterDistance
		{
			get
			{
				return this.Distance;
			}
			set
			{
				this.Distance = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x003DE184 File Offset: 0x003DC384
		// (set) Token: 0x06001FB9 RID: 8121 RVA: 0x003DE17A File Offset: 0x003DC37A
		private GridEXRow gridExRow { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06001FBB RID: 8123 RVA: 0x003DE19C File Offset: 0x003DC39C
		// (set) Token: 0x06001FBC RID: 8124 RVA: 0x003DE1B3 File Offset: 0x003DC3B3
		private Color getColorMessage { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06001FBD RID: 8125 RVA: 0x003DE1BC File Offset: 0x003DC3BC
		// (set) Token: 0x06001FBE RID: 8126 RVA: 0x003DE1D3 File Offset: 0x003DC3D3
		private string Maluotkham { get; set; }

		// Token: 0x06001FBF RID: 8127 RVA: 0x003DE1DC File Offset: 0x003DC3DC
		private void CauHinh()
		{
			try
			{
				this.dtPaymentDate.ReadOnly = Utility.Coquyen("quyen_suangay_thanhtoan");
				this.chkHoixacnhanhuythanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan;
				this.chkHienthiDichvusaukhinhannutthanhtoan.Checked = PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan;
				this.chkHoixacnhanthanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan;
				this.chkPreviewHoadon.Checked = PropertyLib._MayInProperties.PreviewInHoadon;
				this.chkPreviewInBienlai.Checked = PropertyLib._MayInProperties.PreviewInBienlai;
				this.chkPreviewInphoiBHYT.Checked = PropertyLib._MayInProperties.PreviewInPhoiBHYT;
				this.chkTudonginhoadonsauthanhtoan.Checked = PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan;
				this.chkViewtruockhihuythanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan;
				this.cbomayinhoadon.Text = PropertyLib._MayInProperties.TenMayInHoadon;
				this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
				this.tabPageThongTinDaThanhToan.TabVisible = !PropertyLib._ThanhtoanProperties.AnTabDaThanhtoan;
				this.cmdHoanung.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NGOAITRU_TUDONGHOANUNG_KHITHANHTOANNGOAITRU", "0", false) == "0");
				this.chkLayHoadon.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.pnlSeri.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.tabpageHoaDon.TabVisible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.grdList.Height = ((PropertyLib._ThanhtoanProperties.ChieucaohienthiLuoidanhsachBNthanhtoan <= 0) ? 0 : PropertyLib._ThanhtoanProperties.ChieucaohienthiLuoidanhsachBNthanhtoan);
				this.grdPayment.RootTable.Columns[KcbThanhtoan.Columns.Serie].Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.uiStatusBar1.Visible = !PropertyLib._ThanhtoanProperties.HideStatusBar;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1")
				{
					this.LoadInvoiceInfo();
				}
				bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1";
				this.serperator1.Visible = (this.serperator2.Visible = (this.mnuInLaiBienLai.Visible = flag));
				this.mnuSuaSoBienLai.Visible = (Utility.Coquyen("thanhtoan_quyen_suasobienlai") && flag);
				this.mnuLayhoadondo.Visible = (Utility.Coquyen("thanhtoan_quyen_laysobienlai") && flag);
				this.TabPageTamung.TabVisible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KICHHOAT_TAMUNG_NGOAITRU", "0", false) == "1");
				this.cmdHoanung.Visible = (this.lblThuathieu.Visible = (this.txtThuathieu.Visible = this.TabPageTamung.TabVisible));
				this.lblTiennop.Text = (this.TabPageTamung.TabVisible ? "Tổng tiền DV:" : "BN Nộp tiền");
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_HIENTHIPHANTICHGIA_TRENLUOI", "0", false);
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_KHONG_PHUTHU"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BN_KHONG_PHUTHU"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BHYT"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_PHUTHU"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BN"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["bnhan_chitra"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["phu_thu"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["bhyt_chitra"].Visible = (a == "1");
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_KHONG_PHUTHU"].Visible = (a == "1");
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_BN_KHONG_PHUTHU"].Visible = (a == "1");
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_BHYT"].Visible = (a == "1");
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_PHUTHU"].Visible = (a == "1");
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_BN"].Visible = (a == "1");
				this.grdThongTinDaThanhToan.RootTable.Columns["bnhan_chitra"].Visible = (a == "1");
				this.grdThongTinDaThanhToan.RootTable.Columns["phu_thu"].Visible = (a == "1");
				this.grdThongTinDaThanhToan.RootTable.Columns["bhyt_chitra"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.KieuChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinChuaThanhToan.RootTable.Columns["CHON"].Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHOPHEP_CHONCHITIET_THANHTOAN", "0", false) == "1");
				switch (PropertyLib._ThanhtoanProperties.CachChietkhau)
				{
				case 0:
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].EditType = EditType.NoEdit;
					break;
				case 1:
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = false;
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].EditType = EditType.TextBox;
					break;
				case 2:
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].EditType = EditType.TextBox;
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
					this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].EditType = EditType.TextBox;
					break;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x003DEA5C File Offset: 0x003DCC5C
		private void LoadLaserPrinters()
		{
			try
			{
				this.cbomayinphoiBHYT.Items.Clear();
				this.cbomayinhoadon.Items.Clear();
				for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
				{
					string value = PrinterSettings.InstalledPrinters[i];
					this.cbomayinphoiBHYT.Items.Add(value);
					this.cbomayinhoadon.Items.Add(value);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi kho nạp danh sách máy in \n" + ex.Message);
			}
			finally
			{
				if (this.cbomayinphoiBHYT.Items.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy máy in cài đặt trong máy tính của bạn", "Cảnh báo");
				}
			}
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x003DEB40 File Offset: 0x003DCD40
		private void setProperties()
		{
			try
			{
				foreach (object obj in this.pnlThongtintien.Controls)
				{
					Control control = (Control)obj;
					if (control is EditBox)
					{
						EditBox editBox = new EditBox();
						editBox = (EditBox)control;
						editBox.Clear();
						editBox.ReadOnly = true;
						editBox.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
						editBox.KeyPress += this.txtEventTongTien_KeyPress;
						editBox.TextChanged += this.txtEventTongTien_TextChanged;
					}
				}
				foreach (object obj2 in this.pnlThongtinBN.Controls)
				{
					Control control = (Control)obj2;
					if (control is EditBox)
					{
						EditBox editBox2 = new EditBox();
						if (editBox2.Tag != "NO")
						{
							editBox2 = (EditBox)control;
							editBox2.ReadOnly = true;
							editBox2.BackColor = Color.White;
						}
						editBox2.ForeColor = Color.Black;
					}
					if (control is UICheckBox)
					{
						UICheckBox uicheckBox = new UICheckBox();
						if (uicheckBox.Tag != "NO")
						{
							uicheckBox = (UICheckBox)control;
							uicheckBox.Enabled = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x003DED40 File Offset: 0x003DCF40
		private void ModifyCommand()
		{
			try
			{
				this.TuybiennutchuyenCLS();
				this.cmdChiphithem.Enabled = (Utility.isValidGrid(this.grdList) && this.objLuotkham != null);
				this.cmdChuyenDT.Enabled = (Utility.isValidGrid(this.grdList) && this.objLuotkham != null);
				this.cmdHuyThanhToan.Enabled = (Utility.isValidGrid(this.grdList) && Utility.isValidGrid(this.grdPayment) && this.objLuotkham != null);
				this.cmdThanhToan.Enabled = (Utility.isValidGrid(this.grdList) && this.grdThongTinChuaThanhToan.GetCheckedRows().Length > 0 && this.objLuotkham != null);
				this.cmdHoanung.Enabled = (!this.cmdHuyThanhToan.Enabled && this.ucTamung1.grdTamung.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdTraLaiTien.Enabled = (Utility.isValidGrid(this.grdList) && this.grdThongTinDaThanhToan.GetCheckedRows().Length > 0 && this.objLuotkham != null);
				this.cmdInPhieuChi.Enabled = (Utility.isValidGrid(this.grdList) && this.grdPhieuChi.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdInhoadon.Enabled = (Utility.isValidGrid(this.grdList) && Utility.isValidGrid(this.grdPayment) && this.objLuotkham != null);
				this.cmdInBienlai.Visible = (Utility.isValidGrid(this.grdList) && Utility.isValidGrid(this.grdPayment) && this.objLuotkham != null);
				this.pnlBHYT.Visible = (Utility.isValidGrid(this.grdList) && this.objLuotkham.MaDoituongKcb == "BHYT" && this.objLuotkham != null);
				this.cmdInphoiBHYT.Visible = (Utility.isValidGrid(this.grdList) && this._chuathanhtoan <= 0m && Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text) <= 0m && this.objLuotkham.MaDoituongKcb == "BHYT" && this.grdPayment.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdInphieuDCT.Visible = (Utility.isValidGrid(this.grdList) && this.objLuotkham.MaDoituongKcb == "BHYT" && this.grdPayment.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdInBienlaiTonghop.Visible = (Utility.isValidGrid(this.grdList) && Utility.isValidGrid(this.grdPayment) && this.grdPayment.GetDataRows().Length > 1 && this.objLuotkham != null);
				this.cmdChiphithem.Visible = (this.cmdNhapDichVu.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KECHIPHITHEM", "0", false) == "1"));
				this.cmdChiphithem.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KEDONTHUOC", "0", false) == "1");
			}
			catch (Exception arg)
			{
				this.log.Trace("Loi: " + arg);
			}
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x003DF120 File Offset: 0x003DD320
		private void txtEventTongTien_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x003DF12C File Offset: 0x003DD32C
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x003DF148 File Offset: 0x003DD348
		private void chkCreateDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkCreateDate.Checked);
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x003DF17C File Offset: 0x003DD37C
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TimKiemBenhNhan();
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x003DF188 File Offset: 0x003DD388
		private void TimKiemBenhNhan()
		{
			try
			{
				string kieuTimKiem = "DANGKY";
				this.m_dtDataTimKiem = this._THANHTOAN.LayDsachBenhnhanThanhtoan(-1, Utility.sDbnull(this.txtMaLanKham.Text), Utility.sDbnull(this.txtTenBenhNhan.Text), this.chkCreateDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900"), this.chkCreateDate.Checked ? this.dtToDate.Value : globalVariables.SysDate, Utility.sDbnull(this.cboObjectType_ID.SelectedValue), 0, new byte?(0), kieuTimKiem, globalVariables.MA_KHOA_THIEN, this.kieukham);
				Utility.AddColumToDataTable(ref this.m_dtDataTimKiem, "CHON", typeof(int));
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtDataTimKiem, true, true, "1=1", "");
				this.FilterThanhToan();
				this.ClearControl();
				this.objLuotkham = null;
				this.objBenhnhan = null;
				this.mnuHuyChietkhau.Enabled = (this.objLuotkham != null);
				this.grdList.MoveFirst();
				this.UpdateGroup();
				Utility.GonewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, this.txtPatient_Code.Text);
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Messge:" + ex.Message);
			}
			finally
			{
				if (PropertyLib._ThanhtoanProperties.AutoSelectpatientAfterSearch && this.grdList.RowCount == 1)
				{
					this.grdList.MoveFirst();
					this.grdList_DoubleClick(this.grdList, new EventArgs());
				}
			}
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x003DF378 File Offset: 0x003DD578
		private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "CHONBN")
			{
				this.GetData();
			}
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x003DF3EC File Offset: 0x003DD5EC
		private void UpdateGroup()
		{
			try
			{
				var source = from x in this.m_dtDataTimKiem.AsEnumerable()
				group x by x.Field("ma_doituong_kcb") into g
				select new
				{
					Key = g.Key,
					Count = g.Count<DataRow>()
				};
				if (source.Count() >= 2)
				{
					if (this.grdList.RootTable.Groups.Count <= 0)
					{
						GridEXColumn column = this.grdList.RootTable.Columns["ma_doituong_kcb"];
						GridEXGroup gridEXGroup = new GridEXGroup(column);
						gridEXGroup.GroupPrefix = "Nhóm đối tượng KCB: ";
						this.grdList.RootTable.Groups.Add(gridEXGroup);
					}
				}
				else
				{
					GridEXColumn column = this.grdList.RootTable.Columns["ma_doituong_kcb"];
					GridEXGroup gridEXGroup = new GridEXGroup(column);
					this.grdList.RootTable.Groups.Clear();
				}
				this.grdList.UpdateData();
				this.grdList.Refresh();
			}
			catch
			{
			}
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x003DF53C File Offset: 0x003DD73C
		private void ClearControl()
		{
			try
			{
				foreach (object obj in this.pnlThongtintien.Controls)
				{
					Control control = (Control)obj;
					if (control is EditBox)
					{
						((EditBox)control).Clear();
					}
				}
				foreach (object obj2 in this.pnlThongtinBN.Controls)
				{
					Control control = (Control)obj2;
					if (control is EditBox)
					{
						((EditBox)control).Clear();
					}
				}
				this.dtPaymentDate.Value = (this.dtNgayInPhoi.Value = globalVariables.SysDate);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x003DF668 File Offset: 0x003DD868
		private void GetData()
		{
			try
			{
				this.ClearControl();
				Utility.FreeLockObject(this.txtPatient_Code.Text);
				this.txtPatient_Code.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
				if (Utility.CheckLockObject(this.txtPatient_Code.Text, "Thanh toán", "TT"))
				{
					this.txtPatient_ID.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
					this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.txtPatient_ID.Text);
					this.objLuotkham = this.CreatePatientExam();
					this.mnuHuyChietkhau.Enabled = (this.objLuotkham != null);
					DataTable dataTable = this.m_dtDataTimKiem.Select(string.Concat(new object[]
					{
						"ma_luotkham = '",
						this.txtPatient_Code.Text.Trim(),
						"' And id_benhnhan = ",
						Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)
					})).CopyToDataTable<DataRow>();
					this.gridExRow = this.grdList.GetRow();
					if (Utility.isValidGrid(this.grdList))
					{
						if (dataTable.Rows.Count > 0)
						{
							DataRow dataRow = dataTable.Rows[0];
							this.dtInput_Date.Value = Convert.ToDateTime(dataRow[KcbLuotkham.Columns.NgayTiepdon]);
							this.txtPatient_ID.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
							this.txtPatient_Code.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaLuotkham], "");
							this.txtYear_Of_Birth.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.NamSinh], globalVariables.SysDate.Year);
							this.txtPatientName.Text = string.Concat(new string[]
							{
								Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan], ""),
								" - ",
								Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.GioiTinh], ""),
								" - ",
								Utility.sDbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.txtYear_Of_Birth.Text)),
								" tuổi "
							});
							this.txtObjectType_Name.Text = Utility.sDbnull(dataRow[DmucDoituongkcb.Columns.TenDoituongKcb], "");
							this.txtSoBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MatheBhyt], "");
							string text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaDoituongKcb], "DV");
							if (text != null)
							{
								if (!(text == "BHYT"))
								{
									if (text == "DV")
									{
										this.txtDTTT.Visible = false;
										this.dtpBHYTFfromDate.Value = globalVariables.SysDate;
										this.dtpBHYTToDate.Value = globalVariables.SysDate;
									}
								}
								else
								{
									this.txtDTTT.Text = ((Utility.Int32Dbnull(dataRow[KcbLuotkham.Columns.DungTuyen], 0) == 1) ? "Đúng tuyến" : "Trái tuyến");
									this.txtDTTT.Visible = true;
									this.dtpBHYTFfromDate.Value = Convert.ToDateTime(dataRow[KcbLuotkham.Columns.NgaybatdauBhyt]);
									this.dtpBHYTToDate.Value = Convert.ToDateTime(dataRow[KcbLuotkham.Columns.NgayketthucBhyt]);
								}
							}
							if (this.objLuotkham != null)
							{
								this.cmdCapnhatngayBHYT.Visible = (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && Utility.Coquyen("quyen_suathongtintheBHYT_khithanhtoan"));
								this.txtICD.ReadOnly = !Utility.Coquyen("quyen_nhapICD_khithanhtoan");
								this.cmdSaveICD.Visible = Utility.Coquyen("quyen_nhapICD_khithanhtoan");
								this.txtObjectType_Code.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaDoituongKcb], "");
								this.txtPtramBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.PtramBhyt], "0") + "%";
								this.txtICD.SetCode(Utility.sDbnull(dataRow[KcbLuotkham.Columns.MabenhChinh], ""));
								this.txtDiaChi.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiaChi], "");
								this.txtDiachiBHYT.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiachiBhyt], "");
								this.toolTip1.SetToolTip(this.lblBHYT, Utility.DoTrim(this.txtDiachiBHYT.Text));
								if (this.TabPageTamung.TabVisible)
								{
									NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(NoitruTamung.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruTamung.Columns.KieuTamung).IsEqualTo(1).And(NoitruTamung.Columns.Noitru).IsEqualTo(0).ExecuteSingle<NoitruTamung>();
									this.ucTamung1.ChangePatients(this.objLuotkham, string.Empty);
									this.cmdHoanung.Text = ((noitruTamung == null) ? "Hoàn ứng" : "Hủy hoàn ứng");
									this.cmdHoanung.Tag = ((noitruTamung == null) ? "0" : "1");
								}
							}
							this.KiemTraDaInPhoiBhyt();
							this.GetDataChiTiet();
							this.LaydanhsachLichsuthanhtoan_phieuchi();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.GetThongtincanhbao(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1));
				this.ModifyCommand();
				if (PropertyLib._ThanhtoanProperties.AutoTab)
				{
					this.tabThongTinCanThanhToan.SelectedIndex = 0;
				}
			}
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x003DFD08 File Offset: 0x003DDF08
		private void KiemTraDaInPhoiBhyt()
		{
			SqlQuery sqlQuery = new Select().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtPatient_Code.Text)).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).And(KcbPhieuDct.Columns.LoaiThanhtoan).IsEqualTo(Utility.Int32Dbnull(KieuThanhToan.NgoaiTru));
			if (sqlQuery.GetRecordCount() > 0)
			{
				this.pnlSuangayinphoi.Visible = true;
				this.objPhieuDct = new KcbPhieuDct();
				this.objPhieuDct = sqlQuery.ExecuteSingle<KcbPhieuDct>();
				if (this.objPhieuDct != null)
				{
					this.dtNgayInPhoi.Value = Convert.ToDateTime(this.objPhieuDct.NgayTao);
					this.cmdHuyInPhoiBHYT.Enabled = true;
					this.cmdCapnhatngayinphoiBHYT.Enabled = true;
					this.lblMessage.Visible = true;
					this.lblMessage.BackColor = this.getColorMessage;
					Utility.SetMsg(this.lblMessage, string.Format("Đã in phôi bởi {0}, vào lúc: {1}", this.objPhieuDct.NguoiTao, this.objPhieuDct.NgayTao), false);
					if (this.objPhieuDct.TrangthaiXml == 1)
					{
						Utility.SetMsg(this.lblMessage, string.Format("Đã tạo dữ liệu BHYT {0}, vào lúc: {1}", this.objPhieuDct.NguoiTao, this.objPhieuDct.NgayTao), false);
						this.cmdChuyenGiamDinh.Enabled = false;
					}
					if (this.objPhieuDct.TrangthaiXml > 1)
					{
						Utility.SetMsg(this.lblMessage, string.Format("Đã chuyển giám định {0}, vào lúc: {1}", this.objPhieuDct.NguoiTao, this.objPhieuDct.NgayTao), false);
						this.cmdChuyenGiamDinh.Enabled = false;
					}
					else
					{
						this.cmdChuyenGiamDinh.Enabled = true;
					}
				}
			}
			else
			{
				this.pnlSuangayinphoi.Visible = false;
				this.dtNgayInPhoi.Value = globalVariables.SysDate;
				this.cmdHuyInPhoiBHYT.Enabled = false;
				this.dtNgayInPhoi.Enabled = true;
				this.cmdCapnhatngayinphoiBHYT.Enabled = false;
				if (Utility.sDbnull(this.txtObjectType_Code.Text) == "BHYT")
				{
					this.lblMessage.Visible = true;
					Utility.SetMsg(this.lblMessage, string.Format("Bệnh nhân chưa in phôi bảo hiểm y tế", new object[0]), true);
				}
				else
				{
					if (!this.cmdThanhToan.Enabled)
					{
						this.lblMessage.Visible = true;
						Utility.SetMsg(this.lblMessage, string.Format("Bệnh nhân dịch vụ đã thanh toán", new object[0]), false);
					}
					else
					{
						this.lblMessage.Visible = true;
						Utility.SetMsg(this.lblMessage, string.Format("Bệnh nhân dịch vụ chưa thanh toán", new object[0]), true);
					}
					this.lblMessage.Visible = false;
				}
			}
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x003E0108 File Offset: 0x003DE308
		private void TuybiennutchuyenCLS()
		{
			try
			{
				if (this.objLuotkham != null)
				{
					IEnumerable<GridEXRow> source = from p in this.grdThongTinChuaThanhToan.GetDataRows().AsEnumerable<GridEXRow>()
					where Utility.Int32Dbnull(p.Cells["trangthai_chuyencls"].Value, -1) == 1 && Utility.Int32Dbnull(p.Cells["id_loaithanhtoan"].Value, -1) == 2
					select p;
					this.cmdDungChuyenCLS.Enabled = (source.Count<GridEXRow>() > 0);
					source = from p in this.grdThongTinChuaThanhToan.GetDataRows().AsEnumerable<GridEXRow>()
					where Utility.Int32Dbnull(p.Cells["trangthai_chuyencls"].Value, -1) == 0 && Utility.Int32Dbnull(p.Cells["id_loaithanhtoan"].Value, -1) == 2
					select p;
					this.cmdChuyenCLS.Enabled = (source.Count<GridEXRow>() > 0);
				}
			}
			catch (Exception ex)
			{
				this.cmdChuyenCLS.Enabled = true;
				this.cmdDungChuyenCLS.Enabled = true;
			}
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x003E01F0 File Offset: 0x003DE3F0
		private void GetDataChiTiet()
		{
			try
			{
				this.m_dtChiPhiThanhtoan = this._THANHTOAN.LayThongtinChuaThanhtoan(this.txtPatient_Code.Text, Utility.Int32Dbnull(this.txtPatient_ID.Text), 0, globalVariables.MA_KHOA_THIEN, Utility.sDbnull(this.txtObjectType_Code.Text), this.kieukham);
				this.LayDsChiPhiThanhToan();
				Utility.AddColumToDataTable(ref this.m_dtChiPhiThanhtoan, "colCHON", typeof(byte));
				this.m_dtChiPhiThanhtoan.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdThongTinChuaThanhToan, this.m_dtChiPhiThanhtoan, false, true, "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : ""), "");
				this.GetChiPhiDaThanhToan();
				this.UpdateTuCheckKhiChuaThanhToan();
				this.SetSumTotalProperties();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x003E043C File Offset: 0x003DE63C
		private void LayDsChiPhiThanhToan()
		{
			try
			{
				var dataSource = (from q in this.m_dtChiPhiThanhtoan.AsEnumerable()
				where q["trangthai_huy"].ToString() == "0" && q["trong_goi"].ToString() == "0"
				group q by new
				{
					MA = q[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString(),
					TEN = q[KcbThanhtoanChitiet.Columns.TenLoaithanhtoan].ToString()
				} into r
				select new
				{
					CHON = 1,
					MA = r.Key.MA,
					TEN = r.Key.TEN,
					Tong_tien = (from c in r
					where c["trangthai_thanhtoan"].ToString() == "0"
					select c).Sum((DataRow g) => g.Field("TT"))
				}).ToList();
				this.grdDSKCB.DataSource = dataSource;
				this.grdDSKCB.Refetch();
				foreach (GridEXRow gridEXRow in this.grdDSKCB.GetRows())
				{
					gridEXRow.BeginEdit();
					DataRow[] array = this.m_dtChiPhiThanhtoan.Select("trangthai_thanhtoan = 0 AND trangthai_huy = 0 AND id_loaithanhtoan =" + gridEXRow.Cells["MA"].Value);
					int num = array.Length;
					gridEXRow.IsChecked = (num > 0);
					gridEXRow.EndEdit();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x003E0598 File Offset: 0x003DE798
		private void GetChiPhiDaThanhToan()
		{
			try
			{
				this.m_dtChiPhiDaThanhToan = this._THANHTOAN.LayThongtinDaThanhtoan(this.txtPatient_Code.Text, Utility.Int32Dbnull(this.txtPatient_ID.Text), 0);
				Utility.SetDataSourceForDataGridEx(this.grdThongTinDaThanhToan, this.m_dtChiPhiDaThanhToan, false, true, "1=1", "");
				if (this.m_dtChiPhiDaThanhToan.Rows.Count > 0)
				{
					this.dtPaymentDate.ReadOnly = true;
					this.txtPttt.Enabled = false;
					this.dtPaymentDate.Value = Convert.ToDateTime(this.m_dtChiPhiDaThanhToan.Rows[0]["ngay_thanhtoan"].ToString());
				}
				else
				{
					this.dtPaymentDate.ReadOnly = false;
					this.txtPttt.Enabled = true;
					this.dtPaymentDate.Value = globalVariables.SysDate;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x003E06B8 File Offset: 0x003DE8B8
		private void UpdateTuCheckKhiChuaThanhToan()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetDataRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						gridEXRow.IsChecked = (Utility.Int32Dbnull(gridEXRow.Cells["trangthai_thanhtoan"].Value, 0) == 0 && Utility.Int32Dbnull(gridEXRow.Cells["trangthai_huy"].Value, 0) == 0);
					}
				}
				this.grdThongTinChuaThanhToan.UpdateData();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x003E0790 File Offset: 0x003DE990
		private void SetSumTotalProperties()
		{
			try
			{
				if (this.objLuotkham == null)
				{
					this.objLuotkham = this.CreatePatientExam();
				}
				string text = "";
				decimal num = Utility.DecimaltoDbnull(this.txtPtramBHChiTra.Text, 0);
				this._THANHTOAN.TinhlaitienBhyTtruocThanhtoan(this.m_dtChiPhiThanhtoan, this.TaophieuThanhtoan(), this.objLuotkham, this.Taodulieuthanhtoanchitiet(ref text), ref num);
				this.txtPtramBHChiTra.Text = num.ToString();
				GridEXColumn gridExColumn = this.getGridExColumn(this.grdThongTinChuaThanhToan, "trangthai_thanhtoan");
				GridEXColumn gridExColumn2 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "TT_KHONG_PHUTHU");
				GridEXColumn gridExColumn3 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "TT_BN_KHONG_TUTUC");
				GridEXColumn gridExColumn4 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "TT");
				GridEXColumn gridExColumn5 = this.getGridExColumn(this.grdThongTinChuaThanhToan, KcbThanhtoanChitiet.Columns.TienChietkhau);
				GridEXColumn gridExColumn6 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "TT_BHYT");
				GridEXColumn gridExColumn7 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "TT_BN");
				GridEXColumn gridExColumn8 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "tu_tuc");
				GridEXColumn gridExColumn9 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "trangthai_huy");
				GridEXColumn gridExColumn10 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "TT_PHUTHU");
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition2 = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 1);
				GridEXFilterCondition gridEXFilterCondition3 = new GridEXFilterCondition(gridExColumn, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition4 = new GridEXFilterCondition(gridExColumn, ConditionOperator.Equal, 1);
				GridEXFilterCondition gridEXFilterCondition5 = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 1);
				GridEXFilterCondition condition = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition6 = new GridEXFilterCondition(gridExColumn9, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition7 = new GridEXFilterCondition(gridExColumn9, ConditionOperator.Equal, 0);
				gridEXFilterCondition7.AddCondition(condition);
				GridEXColumn gridExColumn11 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "bnhan_chitra");
				decimal num2 = 0m;
				decimal num3 = 0m;
				decimal d = 0m;
				decimal d2 = 0m;
				decimal num4 = 0m;
				decimal num5 = 0m;
				decimal d3 = 0m;
				this._chuathanhtoan = 0m;
				decimal num6 = 0m;
				decimal num7 = 0m;
				foreach (object obj in this.m_dtChiPhiThanhtoan.DefaultView)
				{
					DataRowView dataRowView = (DataRowView)obj;
					if (Utility.Int32Dbnull(dataRowView["tinh_chiphi"], 0) == 1 && Utility.Int32Dbnull(dataRowView["trangthai_huy"], 0) == 0)
					{
						num3 += Utility.DecimaltoDbnull(dataRowView["TT"], 0);
						if (Utility.sDbnull(dataRowView["colCHON"], "1") == "1")
						{
							if (Utility.Int32Dbnull(dataRowView["tu_tuc"], 0) == 0)
							{
								num2 += Utility.DecimaltoDbnull(dataRowView["TT_BN_KHONG_TUTUC"], 0);
							}
							d += Utility.DecimaltoDbnull(dataRowView[KcbThanhtoanChitiet.Columns.TienChietkhau], 0);
							d2 += Utility.DecimaltoDbnull(dataRowView["TT_KHONG_PHUTHU"], 0);
							num4 += Utility.DecimaltoDbnull(dataRowView["TT_BHYT"], 0);
							num5 += Utility.DecimaltoDbnull(dataRowView["TT_BN"], 0);
							d3 += Utility.DecimaltoDbnull(dataRowView["TT_BN"], 0);
							if (Utility.Int32Dbnull(dataRowView["trangthai_thanhtoan"], 0) == 0)
							{
								this._chuathanhtoan += Utility.DecimaltoDbnull(dataRowView["TT_BN"], 0);
							}
							num6 += Utility.DecimaltoDbnull(dataRowView["TT_PHUTHU"], 0);
							if (Utility.Int32Dbnull(dataRowView["tu_tuc"], 0) == 1)
							{
								num7 += Utility.DecimaltoDbnull(dataRowView["TT_TUTUC"], 0);
							}
						}
					}
				}
				this.txtTongChiPhi.Text = Utility.sDbnull(num3);
				d2 -= num7;
				this.txtTongtienDCT.Text = ((this.objLuotkham.MaDoituongKcb == "DV") ? "0" : Utility.sDbnull(num4 + num2));
				this.txtPhuThu.Text = Utility.sDbnull(num6);
				if (Utility.DecimaltoDbnull(num7) > 0m)
				{
					this.txtTuTuc.BackColor = Color.Red;
				}
				else
				{
					this.txtTuTuc.BackColor = Color.Honeydew;
				}
				this.txtTuTuc.Text = Utility.sDbnull(num7);
				this.txtBHCT.Text = Utility.sDbnull(num4, "0");
				decimal num8 = num2;
				this.txtBNCT.Text = Utility.sDbnull(num8);
				decimal num9 = num8 + Utility.DecimaltoDbnull(this.txtTuTuc.Text, 0) + Utility.DecimaltoDbnull(this.txtPhuThu.Text);
				this.txtBNPhaiTra.Text = Utility.sDbnull(num5);
				this.TinhToanSoTienPhaithu();
				decimal num10 = 0m;
				if (this.TabPageTamung.TabVisible)
				{
					if (this.ucTamung1.m_dtTamung != null)
					{
						num10 = Utility.DecimaltoDbnull(this.ucTamung1.m_dtTamung.Compute("SUM(so_tien)", "1=1"), 0);
						if (Math.Abs(num10) != 0m)
						{
							decimal num11 = this._chuathanhtoan - num10;
							if (num11 > 0m)
							{
								this.lblThuathieu.Text = "BN Nộp tiền";
								this.txtThuathieu.Text = num11.ToString();
							}
							else
							{
								this.lblThuathieu.Text = "Trả lại BN";
								this.txtThuathieu.Text = Math.Abs(num11).ToString();
							}
						}
					}
				}
				else
				{
					this.lblTiennop.Text = "BN Nộp tiền";
				}
				if (num10 == 0m)
				{
					this.lblThuathieu.Text = "BN Nộp tiền";
					this.txtThuathieu.Text = this.txtSoTienCanNop.Text;
				}
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x003E1028 File Offset: 0x003DF228
		private void TinhToanSoTienPhaithu()
		{
			try
			{
				List<GridEXRow> source = (from thanhtoan in this.grdThongTinChuaThanhToan.GetCheckedRows()
				where Utility.Int32Dbnull(thanhtoan.Cells["trangthai_huy"].Value) == 0 && Utility.Int32Dbnull(thanhtoan.Cells["trangthai_thanhtoan"].Value) == 0
				select thanhtoan).ToList<GridEXRow>();
				List<GridEXRow> source2 = (from thanhtoan in this.grdThongTinChuaThanhToan.GetCheckedRows()
				where Utility.Int32Dbnull(thanhtoan.Cells["trangthai_huy"].Value) == 0
				select thanhtoan).ToList<GridEXRow>();
				decimal d = source.Sum((GridEXRow c) => Utility.DecimaltoDbnull(c.Cells["TT_BN"].Value));
				decimal num = source2.Sum((GridEXRow c) => Utility.DecimaltoDbnull(c.Cells["tien_chietkhau"].Value));
				this.txtSoTienCanNop.Text = Utility.sDbnull(d - num);
				this.txtTienChietkhau.Text = Utility.sDbnull(num);
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x003E115C File Offset: 0x003DF35C
		private GridEXColumn getGridExColumn(GridEX gridEx, string colName)
		{
			return gridEx.RootTable.Columns[colName];
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x003E117F File Offset: 0x003DF37F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x003E118C File Offset: 0x003DF38C
		private void frm_THANHTOAN_NGOAITRU_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.txtPttt.Init();
			this.setProperties();
			this.LoadPrinter();
			this.AutocompleteIcd();
			this.LoadInvoiceInfo();
			this.ClearControl();
			if (PropertyLib._ThanhtoanProperties.SearchWhenStart)
			{
				this.cmdSearch_Click(this.cmdSearch, e);
			}
			this.m_blnHasloaded = true;
			this.txtMaLanKham.Focus();
			this.txtMaLanKham.SelectAll();
			this.ModifyCommand();
			if (File.Exists(Application.StartupPath + "\\PathXML.txt"))
			{
				string text = File.ReadAllText(Application.StartupPath + "\\PathXML.txt");
				this.PathXml = text.Trim();
			}
			else
			{
				this.PathXml = "C:";
			}
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x003E1264 File Offset: 0x003DF464
		private void AutocompleteIcd()
		{
			try
			{
				if (globalVariables.gv_dtDmucBenh != null)
				{
					if (!globalVariables.gv_dtDmucBenh.Columns.Contains("ShortCut"))
					{
						globalVariables.gv_dtDmucBenh.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					this.txtICD.Init(globalVariables.gv_dtDmucBenh, new List<string>
					{
						DmucBenh.Columns.IdBenh,
						DmucBenh.Columns.MaBenh,
						DmucBenh.Columns.TenBenh
					});
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x003E1320 File Offset: 0x003DF520
		private void LoadInvoiceInfo()
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) != "1"))
				{
					Utility.ResetMessageError(this.errorProvider1);
					if (globalVariables.UserName != null)
					{
						this.dtCapPhat = this._THANHTOAN.LayHoaDonCapPhat(globalVariables.IsAdmin ? "ADMIN" : globalVariables.UserName);
						this.hasLoadedRedInvoice = true;
						if (this.dtCapPhat.Rows.Count <= 0)
						{
							this.gpThongTinHoaDon.Enabled = false;
							Utility.SetMsgError(this.errorProvider1, this.gpThongTinHoaDon, "Đã xử dụng hết hóa đơn được cấp ");
						}
						this.grdHoaDonCapPhat.DataSource = this.dtCapPhat;
						this.grdHoaDonCapPhat.AutoSizeColumns();
						HoadonLog hoadonLog = new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.MaNhanvien).IsEqualTo(globalVariables.UserName).OrderDesc(new string[]
						{
							HoadonLog.Columns.IdHdonLog
						}).And(HoadonLog.Columns.TrangThai).IsEqualTo(0).ExecuteSingle<HoadonLog>();
						if (hoadonLog != null)
						{
							Utility.GotoNewRowJanus(this.grdHoaDonCapPhat, HoadonCapphat.Columns.IdCapphat, Utility.sDbnull(hoadonLog.IdCapphat));
						}
						else
						{
							this.grdHoaDonCapPhat.MoveFirst();
						}
					}
				}
			}
			catch
			{
				this.hasLoadedRedInvoice = false;
			}
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x003E14B8 File Offset: 0x003DF6B8
		private void grdHoaDonCapPhat_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) != "1"))
				{
					if (this.grdHoaDonCapPhat.CurrentRow != null)
					{
						if (this.grdHoaDonCapPhat.CurrentRow.RowType == RowType.Record)
						{
							this.LoadHoaDonDoNgoaiTruTheoCoSo(1);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x003E1554 File Offset: 0x003DF754
		private void LoadHoaDonDoNgoaiTruTheoCoSo(int status)
		{
			try
			{
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				int num = Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonMau.Columns.IdHoadonMau));
				string empty = string.Empty;
				HoadonMau hoadonMau = ReadOnlyRecord<HoadonMau>.FetchByID(num);
				if (hoadonMau != null)
				{
					StoredProcedure storedProcedure = SPs.SinhSysHoadonMau(new int?(num), hoadonMau.MauHoadon, hoadonMau.KiHieu, hoadonMau.MaQuyen, "BV01", new int?(1));
					DataTable dataTable = storedProcedure.GetDataSet().Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.MauHoadon]);
						text4 = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.SerieHientai]);
						text2 = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.KiHieu]);
						text3 = Utility.sDbnull(dataTable.Rows[0][SysHoadonMau.Columns.MaQuyen]);
					}
				}
				this.txtMauHD.Text = text;
				this.txtserihientai.Text = text4;
				this.txtKiHieu.Text = text2;
				this.txtSerieDau.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value, "");
				this.txtSerieCuoi.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieCuoi].Value, "");
				int num2 = Utility.Int32Dbnull(text4);
				this.txtSerie.Text = Utility.sDbnull((num2 <= 0) ? Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value, 0) : num2);
				this.txtSerie.MaxLength = Utility.DoTrim(this.txtSerieCuoi.Text).Length;
				this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value).Length, '0');
				this.txtMaQuyen.Text = text3;
				this.HOADON_CAPPHAT_ID = Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.IdCapphat].Value, 0);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x003E1840 File Offset: 0x003DFA40
		private void InitData()
		{
			try
			{
				DataTable gv_dtDoituong = globalVariables.gv_dtDoituong;
				this.m_blnHasloaded = true;
				DataBinding.BindDataCombobox(this.cboObjectType_ID, gv_dtDoituong, DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Đối tượng---", false);
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x003E18AC File Offset: 0x003DFAAC
		private void cmdThanhToan_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdThanhToan.Enabled = false;
				if (!this.blnJustPayment)
				{
					this.blnJustPayment = true;
					if (this.IsValidata())
					{
						this.PayCheckDate(this.dtInput_Date.Value);
						this.PerformAction();
						this.blnJustPayment = false;
						this.chkLayHoadon.Checked = false;
					}
				}
			}
			catch
			{
				this.blnJustPayment = false;
			}
			finally
			{
				this.cmdThanhToan.Enabled = true;
				this.ModifyCommand();
				this.blnJustPayment = false;
			}
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x003E1968 File Offset: 0x003DFB68
		private void LaydanhsachLichsuthanhtoan_phieuchi()
		{
			try
			{
				this.m_dtPayment = null;
				this.m_dtPhieuChi = null;
				this.m_dtPayment = this._THANHTOAN.LaythongtinCacLanthanhtoan(Utility.sDbnull(this.txtPatient_Code.Text, ""), new int?(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)), new int?(0), new byte?(0), 0, globalVariables.MA_KHOA_THIEN);
				this.m_dtPhieuChi = this._THANHTOAN.LaythongtinCacLanthanhtoan(Utility.sDbnull(this.txtPatient_Code.Text, ""), new int?(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)), new int?(0), new byte?(0), 1, globalVariables.MA_KHOA_THIEN);
				Utility.SetDataSourceForDataGridEx(this.grdPayment, this.m_dtPayment, false, true, "1=1", "");
				Utility.SetDataSourceForDataGridEx(this.grdPhieuChi, this.m_dtPhieuChi, false, true, "1=1", "");
				if (this.m_dtPayment.Rows.Count <= 0)
				{
					this.txtsotiendathu.Text = "0";
					this.txtDachietkhau.Text = "0";
				}
				else
				{
					this.txtDachietkhau.Text = this.m_dtPayment.Compute("SUM(tongtien_chietkhau)", "1=1").ToString();
					this.txtsotiendathu.Text = (Utility.DecimaltoDbnull(this.m_dtPayment.Compute("SUM(TT_BN)", "1=1"), 0) - Utility.DecimaltoDbnull(this.txtDachietkhau.Text, 0)).ToString();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi lấy thông tin lịch sử thanh toán của bệnh nhân", ex);
			}
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x003E1B4C File Offset: 0x003DFD4C
		private KcbLuotkham CreatePatientExam()
		{
			KcbLuotkham kcbLuotkham = new KcbLuotkham();
			return new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).ExecuteSingle<KcbLuotkham>();
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x003E1BB8 File Offset: 0x003DFDB8
		private void PerformAction()
		{
			try
			{
				this.objLuotkham = this.CreatePatientExam();
				if (this.objLuotkham != null)
				{
					if (!this.INPHIEU_CLICK)
					{
						if (PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan && !Utility.AcceptQuestion("Bạn có muốn thanh toán cho bệnh nhân này không", "Thông báo thanh toán", true))
						{
							return;
						}
					}
					string text = "";
					long idHdonLog = -1L;
					bool flag = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text, 0) > 0m;
					if (flag)
					{
						if (this.chkLayHoadon.Checked)
						{
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1")
							{
								if (this.grdHoaDonCapPhat.RowCount <= 0)
								{
									this.uiTabHoadon_chiphi.SelectedTab = this.tabpageHoaDon;
									Utility.ShowMsg("Bạn cần khai báo quyển hóa đơn đỏ trước khi sử dụng tính năng thanh toán với hóa đơn đỏ");
									return;
								}
								if (!Utility.isValidGrid(this.grdHoaDonCapPhat))
								{
									this.uiTabHoadon_chiphi.SelectedTab = this.tabpageHoaDon;
									Utility.ShowMsg("Mời bạn chọn quyển hóa đơn thanh toán");
									return;
								}
								if (!this.checkSerie(ref idHdonLog))
								{
									return;
								}
							}
						}
					}
					List<KcbThanhtoanChitiet> list = this.Taodulieuthanhtoanchitiet(ref text);
					if (list == null)
					{
						Utility.ShowMsg("Lỗi khi tạo dữ liệu thanh toán chi tiết. Liên hệ đơn vị cung cấp phần mềm để được hỗ trợ\n" + text);
					}
					else
					{
						this.TongtienCkChitiet = Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
						if (this.chkChietkhauthem.Checked || this.TongtienCkChitiet > 0m)
						{
							frm_ChietkhauTrenHoadon frm_ChietkhauTrenHoadon = new frm_ChietkhauTrenHoadon();
							frm_ChietkhauTrenHoadon.TongCKChitiet = Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
							frm_ChietkhauTrenHoadon.TongtienBN = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text) + Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
							frm_ChietkhauTrenHoadon.ShowDialog();
							if (!frm_ChietkhauTrenHoadon.m_blnCancel)
							{
								this.TongtienCk = frm_ChietkhauTrenHoadon.TongtienCK;
								this.TongtienCkHoadon = frm_ChietkhauTrenHoadon.TongCKHoadon;
								this.MaLdoCk = frm_ChietkhauTrenHoadon.ma_ldoCk;
							}
							else
							{
								if (this.TongtienCkChitiet > 0m)
								{
									Utility.ShowMsg("Bạn vừa thực hiện hủy thao tác nhập thông tin chiết khấu. Yêu cầu bạn nhập lý do chiết khấu(Do tiền chiết khấu >0). Mời bạn bấm lại nút thanh toán để bắt đầu lại");
									return;
								}
								if (!Utility.AcceptQuestion("Bạn vừa thực hiện hủy thao tác nhập thông tin chiết khấu. Bạn có muốn tiếp tục thanh toán không cần chiết khấu hay không?", "Xác nhận chiết khấu", true))
								{
									return;
								}
							}
						}
						decimal d = 0m;
						text = "";
						ActionResult actionResult = this._THANHTOAN.ThanhtoanChiphiDvuKcb(this.TaophieuThanhtoan(), this.objLuotkham, list, ref this.v_Payment_ID, idHdonLog, this.chkLayHoadon.Checked && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1", ref d, ref text);
						flag = (d > 0m);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 != ActionResult.Success)
							{
								if (actionResult2 == ActionResult.Cancel)
								{
									Utility.ShowMsg(text);
								}
							}
							else
							{
								this.LaydanhsachLichsuthanhtoan_phieuchi();
								this.GetDataChiTiet();
								Utility.GotoNewRowJanus(this.grdPayment, KcbThanhtoan.Columns.IdThanhtoan, this.v_Payment_ID.ToString());
								if (this.v_Payment_ID <= 0)
								{
									this.grdPayment.MoveFirst();
								}
								this.txtMaLanKham.Focus();
								this.txtMaLanKham.SelectAll();
								if (flag && PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan)
								{
									int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KIEUINHOADON", "1", false));
									if (num == 1 || num == 3)
									{
										this.InHoadon();
									}
									if (num == 2 || num == 3)
									{
										new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, this.v_Payment_ID, this.objLuotkham);
									}
								}
								if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1")
								{
									if (this.grdHoaDonCapPhat.CurrentRow != null)
									{
										if (this.grdHoaDonCapPhat.CurrentRow.RowType == RowType.Record)
										{
											this.LoadHoaDonDoNgoaiTruTheoCoSo(1);
										}
									}
								}
								if (PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan)
								{
									this.ShowPaymentDetail(this.v_Payment_ID);
								}
								if (this.TabPageTamung.TabVisible)
								{
									NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(NoitruTamung.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruTamung.Columns.KieuTamung).IsEqualTo(1).And(NoitruTamung.Columns.Noitru).IsEqualTo(0).ExecuteSingle<NoitruTamung>();
									this.ucTamung1.ChangePatients(this.objLuotkham, string.Empty);
									this.cmdHoanung.Text = ((noitruTamung == null) ? "Hoàn ứng" : "Hủy hoàn ứng");
									this.cmdHoanung.Tag = ((noitruTamung == null) ? "0" : "1");
								}
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Hand);
						}
						this.INPHIEU_CLICK = false;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.TongtienCk = 0m;
				this.TongtienCkChitiet = 0m;
				this.TongtienCkHoadon = 0m;
				this.MaLdoCk = "";
				this.ModifyCommand();
				GC.Collect();
			}
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x003E21FC File Offset: 0x003E03FC
		private void ShowPaymentDetail(int v_Payment_ID)
		{
			if (this.objLuotkham == null)
			{
				this.objLuotkham = this.CreatePatientExam();
			}
			if (this.objLuotkham != null)
			{
				new frm_HuyThanhtoan
				{
					objLuotkham = this.objLuotkham,
					v_Payment_Id = v_Payment_ID,
					Chuathanhtoan = this._chuathanhtoan,
					txtSoTienCanNop = 
					{
						Text = this.txtSoTienCanNop.Text
					},
					TotalPayment = this.grdPayment.GetDataRows().Length,
					ShowCancel = false
				}.ShowDialog();
			}
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x003E2298 File Offset: 0x003E0498
		private List<KcbThanhtoanChitiet> Taodulieuthanhtoanchitiet(ref string errMsg)
		{
			List<KcbThanhtoanChitiet> result;
			try
			{
				List<KcbThanhtoanChitiet> list = new List<KcbThanhtoanChitiet>();
				foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetCheckedRows())
				{
					KcbThanhtoanChitiet kcbThanhtoanChitiet = new KcbThanhtoanChitiet();
					kcbThanhtoanChitiet.IdThanhtoan = -1L;
					kcbThanhtoanChitiet.IdChitiet = -1L;
					kcbThanhtoanChitiet.TinhChiphi = new byte?(Utility.ByteDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TinhChiphi].Value, 1));
					if (this.objLuotkham.PtramBhyt != null)
					{
						kcbThanhtoanChitiet.PtramBhyt = this.objLuotkham.PtramBhyt.Value;
					}
					if (this.objLuotkham.PtramBhytGoc != null)
					{
						kcbThanhtoanChitiet.PtramBhytGoc = new decimal?(this.objLuotkham.PtramBhytGoc.Value);
					}
					kcbThanhtoanChitiet.SoLuong = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.SoLuong].Value, 0));
					kcbThanhtoanChitiet.BnhanChitra = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.BnhanChitra].Value, 0);
					kcbThanhtoanChitiet.BhytChitra = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.BhytChitra].Value, 0);
					kcbThanhtoanChitiet.DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.DonGia].Value, 0);
					kcbThanhtoanChitiet.TyleTt = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TyleTt].Value, 0));
					kcbThanhtoanChitiet.PhuThu = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.PhuThu].Value, 0);
					kcbThanhtoanChitiet.TienChietkhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TienChietkhau].Value, 0m));
					kcbThanhtoanChitiet.TileChietkhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TileChietkhau].Value, 0m));
					kcbThanhtoanChitiet.TrongGoi = new byte?(Utility.ByteDbnull(gridEXRow.Cells["trong_goi"].Value, 0));
					kcbThanhtoanChitiet.TuTuc = Utility.ByteDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TuTuc].Value, 0);
					kcbThanhtoanChitiet.IdPhieu = Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value);
					kcbThanhtoanChitiet.IdKham = new long?((long)Utility.Int32Dbnull(gridEXRow.Cells["Id_Kham"].Value));
					kcbThanhtoanChitiet.IdPhieuChitiet = Utility.Int32Dbnull(gridEXRow.Cells["Id_Phieu_Chitiet"].Value, -1);
					kcbThanhtoanChitiet.IdDichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells["Id_dichvu"].Value, -1);
					kcbThanhtoanChitiet.IdChitietdichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells["Id_Chitietdichvu"].Value, -1);
					kcbThanhtoanChitiet.TenChitietdichvu = Utility.sDbnull(gridEXRow.Cells["Ten_Chitietdichvu"].Value, "Không xác định").Trim();
					kcbThanhtoanChitiet.TenBhyt = Utility.sDbnull(gridEXRow.Cells["ten_bhyt"].Value, "Không xác định").Trim();
					kcbThanhtoanChitiet.DonviTinh = Utility.chuanhoachuoi(Utility.sDbnull(gridEXRow.Cells["Ten_donvitinh"].Value, "Lượt"));
					kcbThanhtoanChitiet.SttIn = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["stt_in"].Value, 0));
					kcbThanhtoanChitiet.IdKhoakcb = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["id_khoakcb"].Value, -1));
					kcbThanhtoanChitiet.IdPhongkham = new short?(Utility.Int16Dbnull(gridEXRow.Cells["id_phongkham"].Value, -1));
					kcbThanhtoanChitiet.IdBacsiChidinh = new short?(Utility.Int16Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdBacsiChidinh].Value, -1));
					kcbThanhtoanChitiet.IdLoaithanhtoan = Utility.ByteDbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1);
					kcbThanhtoanChitiet.IdLichsuDoituongKcb = new long?(Utility.Int64Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdLichsuDoituongKcb].Value, -1));
					kcbThanhtoanChitiet.MatheBhyt = Utility.sDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.MatheBhyt].Value, -1);
					kcbThanhtoanChitiet.TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan(Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1));
					kcbThanhtoanChitiet.MaDoituongKcb = this.objLuotkham.MaDoituongKcb;
					kcbThanhtoanChitiet.KieuChietkhau = "%";
					kcbThanhtoanChitiet.IdThanhtoanhuy = new long?(-1L);
					kcbThanhtoanChitiet.TrangthaiHuy = new byte?(0);
					kcbThanhtoanChitiet.TrangthaiBhyt = new byte?(0);
					kcbThanhtoanChitiet.TrangthaiChuyen = new byte?(0);
					kcbThanhtoanChitiet.NoiTru = 0;
					kcbThanhtoanChitiet.NguonGoc = new byte?(0);
					kcbThanhtoanChitiet.NgayTao = globalVariables.SysDate;
					kcbThanhtoanChitiet.NguoiTao = globalVariables.UserName;
					list.Add(kcbThanhtoanChitiet);
				}
				result = list;
			}
			catch (Exception ex)
			{
				errMsg = ex.Message;
				result = null;
			}
			return result;
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x003E2894 File Offset: 0x003E0A94
		private void PayCheckDate(DateTime InputDate)
		{
			if (globalVariables.SysDate.Date != InputDate.Date || THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHOPHEPCHONGAYTHANHTOAN", "1", false) == "1")
			{
				frm_ChonngayThanhtoan frm_ChonngayThanhtoan = new frm_ChonngayThanhtoan();
				frm_ChonngayThanhtoan.pdt_InputDate = this.dtInput_Date.Value;
				frm_ChonngayThanhtoan.ShowDialog();
				if (frm_ChonngayThanhtoan.b_Cancel)
				{
					this.dtPaymentDate.Value = frm_ChonngayThanhtoan.pdt_InputDate;
				}
			}
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x003E2920 File Offset: 0x003E0B20
		private KcbThanhtoan TaophieuThanhtoan()
		{
			KcbThanhtoan kcbThanhtoan = new KcbThanhtoan();
			kcbThanhtoan.IdThanhtoan = -1L;
			kcbThanhtoan.MaLuotkham = Utility.sDbnull(this.txtPatient_Code.Text, "");
			kcbThanhtoan.IdBenhnhan = (long)Utility.Int32Dbnull(this.txtPatient_ID.Text, -1);
			kcbThanhtoan.NgayThanhtoan = this.dtPaymentDate.Value;
			kcbThanhtoan.IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien;
			kcbThanhtoan.KieuThanhtoan = 0;
			kcbThanhtoan.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
			kcbThanhtoan.NoiTru = 0;
			kcbThanhtoan.TrangthaiIn = new int?(0);
			kcbThanhtoan.NgayIn = null;
			kcbThanhtoan.NguoiIn = string.Empty;
			kcbThanhtoan.MaPttt = this.txtPttt.myCode;
			kcbThanhtoan.NgayTonghop = null;
			kcbThanhtoan.NguoiTonghop = string.Empty;
			kcbThanhtoan.NgayChot = null;
			kcbThanhtoan.TrangthaiChot = new byte?(0);
			kcbThanhtoan.TongTien = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text, 0);
			kcbThanhtoan.BnhanChitra = -1m;
			kcbThanhtoan.BhytChitra = -1m;
			kcbThanhtoan.TileChietkhau = 0m;
			kcbThanhtoan.KieuChietkhau = "T";
			kcbThanhtoan.TongtienChietkhau = this.TongtienCk;
			kcbThanhtoan.TongtienChietkhauChitiet = new decimal?(this.TongtienCkChitiet);
			kcbThanhtoan.TongtienChietkhauHoadon = new decimal?(this.TongtienCkHoadon);
			if (this.chkLayHoadon.Checked && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1")
			{
				kcbThanhtoan.MauHoadon = Utility.DoTrim(this.txtMauHD.Text);
				kcbThanhtoan.KiHieu = Utility.DoTrim(this.txtKiHieu.Text);
				kcbThanhtoan.IdCapphat = new int?(Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat), -1));
				kcbThanhtoan.MaQuyen = Utility.DoTrim(this.txtMaQuyen.Text);
				kcbThanhtoan.Serie = Utility.DoTrim(this.txtSerie.Text);
			}
			kcbThanhtoan.MaLydoChietkhau = this.MaLdoCk;
			kcbThanhtoan.NgayTao = globalVariables.SysDate;
			kcbThanhtoan.NguoiTao = globalVariables.UserName;
			kcbThanhtoan.IpMaytao = globalVariables.gv_strIPAddress;
			kcbThanhtoan.TenMaytao = globalVariables.gv_strComputerName;
			return kcbThanhtoan;
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x003E2BA4 File Offset: 0x003E0DA4
		private bool IsValidata()
		{
			bool flag = false;
			bool result;
			if (this.grdThongTinChuaThanhToan.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất một dịch vụ chưa thanh toán để thực hiện thanh toán", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdThongTinChuaThanhToan.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetCheckedRows())
				{
					if (gridEXRow.Cells["trangthai_thanhtoan"].Value.ToString() == "1")
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Bạn phải chọn các bản ghi chưa thực hiện thanh toán mới thanh toán được", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdThongTinChuaThanhToan.Focus();
					result = false;
				}
				else
				{
					foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetCheckedRows())
					{
						if (gridEXRow.Cells["trangthai_huy"].Value.ToString() == "1")
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						Utility.ShowMsg("Bạn phải chọn bản ghi chưa được hủy mới thanh toán", "Thông báo", MessageBoxIcon.Exclamation);
						this.grdThongTinChuaThanhToan.Focus();
						result = false;
					}
					else if (this.txtPttt.myCode == "-1")
					{
						Utility.ShowMsg("Bạn phải chọn phương thức thanh toán trước khi thực hiện thanh toán");
						this.txtPttt.Focus();
						result = false;
					}
					else
					{
						this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text, -1), Utility.sDbnull(this.txtPatient_Code.Text));
						if (this.objLuotkham == null)
						{
							Utility.ShowMsg("Không lấy được thông tin bệnh nhân cần thanh toán. Đề nghị liên hệ IT để được giải quyết");
							result = false;
						}
						else if (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && Utility.DoTrim(this.objLuotkham.MatheBhyt) == "")
						{
							Utility.ShowMsg("Bệnh nhân BHYT cần nhập mã thẻ BHYT trước khi thanh toán");
							result = false;
						}
						else if ((int)this.objLuotkham.TrangthaiNoitru >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
						{
							Utility.ShowMsg("Bệnh nhân này đã phát sinh dịch vụ nội trú(Nộp tiền tạm ứng, Lập phiếu điều trị...) nên hệ thống không cho phép thanh toán ngoại trú nữa");
							result = false;
						}
						else
						{
							if (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BHYT_NHIEULAN", "0", false) == "0")
							{
								KcbThanhtoan kcbThanhtoan = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbThanhtoan.Columns.KieuThanhtoan).IsNotEqualTo((KieuThanhToan)4).ExecuteSingle<KcbThanhtoan>();
								if (kcbThanhtoan != null)
								{
									Utility.ShowMsg(string.Format("Bệnh nhân {0} thuộc đối tượng BHYT đã được thanh toán ít nhất một lần.\nHệ thống đang cấu hình không cho phép đối tượng BHYT thanh toán nhiều lần\nDo vậy bạn cần hủy thanh toán của các lần thanh toán trước để thực hiện một lần thanh toán duy nhất cho đối tượng này", this.txtTenBenhNhan.Text));
									return false;
								}
							}
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NGOAITRU_TUDONGHOANUNG_KHITHANHTOANNGOAITRU", "0", false) == "0")
							{
								NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(NoitruTamung.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruTamung.Columns.TrangThai).IsEqualTo(0).And(NoitruTamung.Columns.KieuTamung).IsEqualTo(0).And(NoitruTamung.Columns.Noitru).IsEqualTo(0).ExecuteSingle<NoitruTamung>();
								if (noitruTamung != null)
								{
									Utility.ShowMsg("Bạn cần thực hiện thao tác hoàn ứng tiền cho bệnh nhân trước khi thực hiện thanh toán ngoại trú");
									return false;
								}
							}
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x003E2FDF File Offset: 0x003E11DF
		private void txtLuongCoBan_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x003E2FE4 File Offset: 0x003E11E4
		private void grdPayment_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "cmdPHIEU_THU")
			{
				this.CallPhieuThu();
			}
			if (e.Column.Key == "cmdHUY_PHIEUTHU")
			{
				this.HuyThanhtoan();
			}
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x003E303C File Offset: 0x003E123C
		private void HuyThanhtoan()
		{
			try
			{
				this.ma_lydohuy = "";
				if (Utility.isValidGrid(this.grdPayment))
				{
					if (this.grdPayment.CurrentRow != null)
					{
						if (this.objLuotkham == null)
						{
							this.objLuotkham = this.CreatePatientExam();
						}
						if ((int)this.objLuotkham.TrangthaiNoitru >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
						{
							Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép hủy thanh toán ngoại trú nữa");
						}
						else
						{
							this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.IdThanhtoan].Value, -1);
							KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
							if (kcbThanhtoan != null)
							{
								int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SONGAY_HUYTHANHTOAN", "0", true), 0);
								int num2 = (int)Math.Ceiling((globalVariables.SysDate.Date - kcbThanhtoan.NgayThanhtoan.Date).TotalDays);
								if (num2 > num)
								{
									Utility.ShowMsg("Hệ thống không cho phép bạn hủy thanh toán đã quá ngày. Cần liên hệ quản trị hệ thống để được trợ giúp");
								}
								else if (Utility.Byte2Bool(kcbThanhtoan.TrangthaiChot))
								{
									Utility.ShowMsg("Thanh toán đang chọn đã được chốt nên bạn không thể hủy thanh toán. Mời bạn xem lại!");
								}
								else if (PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan)
								{
									frm_HuyThanhtoan frm_HuyThanhtoan = new frm_HuyThanhtoan();
									frm_HuyThanhtoan.objLuotkham = this.objLuotkham;
									frm_HuyThanhtoan.v_Payment_Id = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1);
									frm_HuyThanhtoan.Chuathanhtoan = this._chuathanhtoan;
									frm_HuyThanhtoan.TotalPayment = this.grdPayment.GetDataRows().Length;
									frm_HuyThanhtoan.txtSoTienCanNop.Text = this.txtSoTienCanNop.Text;
									frm_HuyThanhtoan.ShowCancel = true;
									frm_HuyThanhtoan.ShowDialog();
									if (!frm_HuyThanhtoan.m_blnCancel)
									{
										this.GetData();
									}
								}
								else if (!PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan || Utility.AcceptQuestion(string.Format("Bạn có muốn hủy lần thanh toán với Mã thanh toán {0}", kcbThanhtoan.IdThanhtoan), "Thông báo", true))
								{
									if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYTHANHTOAN", "1", false) == "1")
									{
										frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOHUYTHANHTOAN", "Hủy thanh toán tiền Bệnh nhân", "Nhập lý do hủy thanh toán trước khi thực hiện", "Lý do hủy thanh toán");
										frm_Chondanhmucdungchung.ShowDialog();
										if (frm_Chondanhmucdungchung.m_blnCancel)
										{
											return;
										}
										this.ma_lydohuy = frm_Chondanhmucdungchung.ma;
										this.lydo_huy = frm_Chondanhmucdungchung.ten;
									}
									int idHdonLog = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value, -1);
									bool huyBienlai = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYTHANHTOAN_HUYBIENLAI", "1", true) == "1";
									ActionResult actionResult = this._THANHTOAN.HuyThanhtoan(kcbThanhtoan, this.objLuotkham, this.lydo_huy, idHdonLog, huyBienlai);
									ActionResult actionResult2 = actionResult;
									switch (actionResult2)
									{
									case ActionResult.Error:
										Utility.ShowMsg("Lỗi trong quá trình hủy thông tin thanh toán", "Thông báo", MessageBoxIcon.Hand);
										break;
									case ActionResult.Exceed:
									case ActionResult.Exception:
									case ActionResult.NotEnoughDrugInStock:
										break;
									case ActionResult.ExistedRecord:
										break;
									case ActionResult.Success:
										this.GetData();
										THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Hủy thanh toán ngoại trú của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1} bởi {2}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan, globalVariables.UserName), action.Delete, "UI");
										break;
									case ActionResult.UNKNOW:
										Utility.ShowMsg("Lỗi không xác định", "Thông báo", MessageBoxIcon.Hand);
										break;
									default:
										if (actionResult2 != ActionResult.Cancel)
										{
										}
										break;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x003E3488 File Offset: 0x003E1688
		private void CallPhieuThu()
		{
			if (this.grdPayment.CurrentRow != null)
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
				if (this.objLuotkham == null)
				{
					this.objLuotkham = this.CreatePatientExam();
				}
				if (kcbThanhtoan != null)
				{
					if (this.objLuotkham != null)
					{
						new frm_HuyThanhtoan
						{
							objLuotkham = this.objLuotkham,
							v_Payment_Id = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1),
							Chuathanhtoan = this._chuathanhtoan,
							TotalPayment = this.grdPayment.GetDataRows().Length,
							txtSoTienCanNop = 
							{
								Text = this.txtSoTienCanNop.Text
							},
							ShowCancel = false
						}.ShowDialog();
					}
				}
			}
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x003E3588 File Offset: 0x003E1788
		private void cmdInphoiBHYT_Click(object sender, EventArgs e)
		{
			this.objLuotkham = this.CreatePatientExam();
			Utility.SetMsg(this.lblMessage, "", false);
			if (this.objLuotkham == null)
			{
				Utility.SetMsg(this.lblMessage, "Bạn cần chọn Bệnh nhân cần thanh toán", true);
			}
			else if (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb))
			{
				if (string.IsNullOrEmpty(this.objLuotkham.MabenhChinh))
				{
					Utility.SetMsg(this.lblMessage, "Chưa có mã bệnh ICD. Quay lại phòng khám của bác sĩ để nhập", true);
					this.txtICD.Focus();
				}
				else
				{
					DataTable dataTable = SPs.KcbThanhtoanKiemtraTrangthaiketthuc(this.objLuotkham.MaLuotkham, new long?(Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan))).GetDataSet().Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						Utility.ShowMsg(string.Format("Bệnh nhân còn phòng khám {0} chưa được kết thúc. Mời quay lại kết thúc trước khi in phôi BHYT!", dataTable.Rows[0]["ten_khoaphong"]));
					}
					else if (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && Utility.Int16Dbnull(this.objLuotkham.TrangthaiNgoaitru, 0) < 1 && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BHYT_ISKETTHUC", "0", false) == "1")
					{
						Utility.ShowMsg("Bệnh nhân cần được kết thúc trước khi in phôi BHYT");
					}
					else
					{
						this.INPHIEU_CLICK = true;
						if (this.THANHTOAN_BHYT_INPHIEU())
						{
							this.InPhoiBhyt();
						}
					}
				}
			}
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x003E3778 File Offset: 0x003E1978
		private bool THANHTOAN_BHYT_INPHIEU()
		{
			bool result;
			try
			{
				if (!THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb.Value))
				{
					result = false;
				}
				else
				{
					List<GridEXRow> list = (from thanhtoan in this.grdThongTinChuaThanhToan.GetDataRows()
					where Utility.Int32Dbnull(thanhtoan.Cells[KcbThanhtoanChitiet.Columns.TrangthaiHuy].Value) == 0 && Utility.Int32Dbnull(thanhtoan.Cells["trangthai_thanhtoan"].Value) == 0
					select thanhtoan).ToList<GridEXRow>();
					if (list.Count > 0)
					{
						if (!(Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text, 0) == 0m))
						{
							Utility.ShowMsg(string.Format("Hệ thống phát hiện còn một số dịch vụ chưa được thanh toán. Bạn cần thanh toán hết các dịch vụ của Bệnh nhân BHYT trước khi thực hiện in phôi BHYT", new object[0]));
							return false;
						}
						this.cmdThanhToan_Click(this.cmdThanhToan, new EventArgs());
					}
					result = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Có lỗi trong quá trình tự động thanh toán cho đối tượng hưởng BHYT 100% khi nhấn nút In phôi BHYT");
				result = false;
			}
			return result;
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x003E3878 File Offset: 0x003E1A78
		private void cmdHuyThanhToan_Click(object sender, EventArgs e)
		{
			if (!Utility.Coquyen("quyen_huythanhtoan_tatca"))
			{
				Utility.ShowMsg("Bạn không được cấp quyền hủy thanh toán");
			}
			else
			{
				this.HuyThanhtoan();
			}
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x003E38AC File Offset: 0x003E1AAC
		private void grdPayment_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoan.Columns.NgayThanhtoan)
			{
				this.UpdatePaymentDate();
			}
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x003E38E0 File Offset: 0x003E1AE0
		private void UpdatePaymentDate()
		{
			if (Utility.AcceptQuestion("Bạn có muốn thay đổi thông tin chỉnh ngày thanh toán,Nếu bạn chỉnh ngày thanh toán, sẽ ảnh hưởng tới báo cáo", "Thông báo", true))
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells["Id_thanhtoan"].Value, -1);
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
				if (kcbThanhtoan != null)
				{
					kcbThanhtoan.NgayThanhtoan = Convert.ToDateTime(this.grdPayment.GetValue(KcbThanhtoan.Columns.NgayThanhtoan));
					ActionResult actionResult = this._THANHTOAN.UpdateNgayThanhtoan(kcbThanhtoan);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							Utility.ShowMsg("Bạn chỉnh sửa ngày thanh toán thành công", "Thông báo");
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x003E39AC File Offset: 0x003E1BAC
		private void UpdatePhieuChiPaymentDate()
		{
			if (Utility.AcceptQuestion("Bạn có muốn thay đổi thông tin chỉnh ngày thanh toán,Nếu bạn chỉnh ngày thanh toán, sẽ ảnh hưởng tới báo cáo", "Thông báo", true))
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPhieuChi.CurrentRow.Cells["Id_thanhtoan"].Value, -1);
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
				if (kcbThanhtoan != null)
				{
					kcbThanhtoan.NgayThanhtoan = Convert.ToDateTime(this.grdPhieuChi.GetValue(KcbThanhtoan.Columns.NgayThanhtoan));
					ActionResult actionResult = this._THANHTOAN.UpdateNgayThanhtoan(kcbThanhtoan);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							Utility.ShowMsg("Bạn chỉnh sửa ngày thanh toán thành công", "Thông báo");
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x003E3A78 File Offset: 0x003E1C78
		private void grdPhieuChi_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoan.Columns.NgayThanhtoan)
			{
				this.UpdatePhieuChiPaymentDate();
			}
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x003E3AAC File Offset: 0x003E1CAC
		private void frm_THANHTOAN_NGOAITRU_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F3 || (e.Control && e.KeyCode == Keys.F))
			{
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.Select();
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdChuyenGiamDinh.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInphoiBHYT.PerformClick();
			}
			if (e.KeyCode == Keys.T && e.Control)
			{
				this.cmdThanhToan.PerformClick();
			}
			if (e.Alt && e.KeyCode == Keys.D1)
			{
				this.tabThongTinCanThanhToan.SelectedIndex = 0;
			}
			if (e.Alt && e.KeyCode == Keys.D2)
			{
				this.tabThongTinCanThanhToan.SelectedIndex = 1;
			}
			if (e.Alt && e.KeyCode == Keys.D3)
			{
				this.tabThongTinCanThanhToan.SelectedIndex = 2;
			}
			if (e.KeyCode == Keys.F7)
			{
				this.uiTabHoadon_chiphi.SelectedIndex = 0;
			}
			if (e.KeyCode == Keys.F8)
			{
				this.uiTabHoadon_chiphi.SelectedIndex = 1;
			}
			if (e.KeyCode == Keys.D4 && e.Alt)
			{
				this.tabThongTinThanhToan.SelectedTab = this.tabPagePayment;
			}
			if (e.KeyCode == Keys.D5 && e.Alt)
			{
				this.tabThongTinThanhToan.SelectedTab = this.tabPagePhieuChi;
			}
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x003E3C98 File Offset: 0x003E1E98
		private void cmdLaylaiThongTin_Click(object sender, EventArgs e)
		{
			this.GetData();
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x003E3CA4 File Offset: 0x003E1EA4
		private void grdThongTinChuaThanhToan_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x003E3CE8 File Offset: 0x003E1EE8
		private void grdThongTinChuaThanhToan_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdThongTinChuaThanhToan.RowCheckStateChanged -= this.grdThongTinChuaThanhToan_RowCheckStateChanged;
				if (this.grdThongTinChuaThanhToan.CurrentRow != null)
				{
					foreach (GridEXRow gridEXRow in this.grdDSKCB.GetDataRows())
					{
						gridEXRow.IsChecked = this.grdThongTinChuaThanhToan.CurrentRow.IsChecked;
					}
				}
				this.SetSumTotalProperties();
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.grdThongTinChuaThanhToan.RowCheckStateChanged += this.grdThongTinChuaThanhToan_RowCheckStateChanged;
			}
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x003E3DC8 File Offset: 0x003E1FC8
		private void grdPhieuChi_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (e.Column.Key == "cmdPHIEU_THU")
				{
					this.CallPhieuChi();
				}
				if (e.Column.Key == "cmdHUY_PHIEUTHU")
				{
					this.HuyPhieuchi();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x003E3E3C File Offset: 0x003E203C
		private void HuyPhieuchi()
		{
			this.ma_lydohuy = "";
			if (Utility.isValidGrid(this.grdPhieuChi))
			{
				if (this.grdPhieuChi.CurrentRow != null)
				{
					if (this.objLuotkham == null)
					{
						this.objLuotkham = this.CreatePatientExam();
					}
					if ((int)this.objLuotkham.TrangthaiNoitru >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
					{
						Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép hủy phiếu chi ngoại trú nữa");
					}
					else
					{
						this.v_Payment_ID = Utility.Int32Dbnull(this.grdPhieuChi.CurrentRow.Cells[KcbThanhtoan.Columns.IdThanhtoan].Value, -1);
						KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
						if (kcbThanhtoan != null)
						{
							int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SONGAY_HUYPHIEUCHI", "0", true), 0);
							int num2 = (int)Math.Ceiling((globalVariables.SysDate.Date - kcbThanhtoan.NgayThanhtoan.Date).TotalDays);
							if (num2 > num)
							{
								Utility.ShowMsg(string.Format("Ngày lập phiếu chi {0} - Ngày hủy phiếu chi {1}. Hệ thống không cho phép bạn hủy phiếu chi đã quá {2} ngày. Cần liên hệ quản trị hệ thống để được trợ giúp", kcbThanhtoan.NgayThanhtoan.ToString("dd/MM/yyyy"), globalVariables.SysDate.ToString("dd/MM/yyyy"), num.ToString()));
								return;
							}
							if (PropertyLib._ThanhtoanProperties.Hienthihuyphieuchi)
							{
								frm_Tralaitien frm_Tralaitien = new frm_Tralaitien();
								frm_Tralaitien.objLuotkham = this.objLuotkham;
								frm_Tralaitien.v_Payment_Id = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1);
								frm_Tralaitien.Chuathanhtoan = this._chuathanhtoan;
								frm_Tralaitien.TotalPayment = this.grdPayment.GetDataRows().Length;
								frm_Tralaitien.ShowCancel = true;
								frm_Tralaitien.ShowDialog();
								if (!frm_Tralaitien.m_blnCancel)
								{
									this.GetData();
								}
							}
							else
							{
								if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYPHIEUCHI", "1", false) == "1")
								{
									frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOTRATIEN", "Trả lại tiền cho Bệnh nhân", "Nhập lý do trả lại tiền trước khi thực hiện...", "Lý do trả lại tiền");
									frm_Chondanhmucdungchung.ShowDialog();
									if (frm_Chondanhmucdungchung.m_blnCancel)
									{
										return;
									}
									this.ma_lydohuy = frm_Chondanhmucdungchung.ma;
									this.lydo_huy = frm_Chondanhmucdungchung.ten;
								}
								ActionResult actionResult = this._THANHTOAN.HuyPhieuchi(kcbThanhtoan, this.objLuotkham, this.lydo_huy);
								ActionResult actionResult2 = actionResult;
								if (actionResult2 != ActionResult.Error)
								{
									if (actionResult2 == ActionResult.Success)
									{
										this.grdPhieuChi.CurrentRow.Delete();
										this.ModifyCommand();
										Utility.ShowMsg("Bạn hủy thông tin phiếu chi thành công", "Thông báo");
										this.GetData();
									}
								}
								else
								{
									Utility.ShowMsg("Lỗi trong quá trình hủy phiếu chi", "Thông báo lỗi", MessageBoxIcon.Hand);
								}
							}
						}
						this.ModifyCommand();
					}
				}
			}
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x003E4140 File Offset: 0x003E2340
		private void CallPhieuChi()
		{
			try
			{
				new frm_Tralaitien
				{
					objLuotkham = this.objLuotkham,
					v_Payment_Id = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPhieuChi, KcbThanhtoan.Columns.IdThanhtoan), -1),
					Chuathanhtoan = this._chuathanhtoan,
					TotalPayment = this.grdPayment.GetDataRows().Length,
					ShowCancel = false
				}.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x003E41CC File Offset: 0x003E23CC
		private void grdThongTinDaThanhToan_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoanChitiet.Columns.TrangthaiHuy)
			{
			}
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x003E41F8 File Offset: 0x003E23F8
		private void grdThongTinDaThanhToan_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x003E4202 File Offset: 0x003E2402
		private void grdThongTinDaThanhToan_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x003E420C File Offset: 0x003E240C
		private void cmdLayThongTinDaThanhToan_Click(object sender, EventArgs e)
		{
			this.GetChiPhiDaThanhToan();
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x003E4216 File Offset: 0x003E2416
		private void txtYear_Of_Birth_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x003E4219 File Offset: 0x003E2419
		private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x003E421C File Offset: 0x003E241C
		private void grdThongTinChuaThanhToan_GroupsChanged(object sender, GroupsChangedEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x003E4228 File Offset: 0x003E2428
		private void grdThongTinChuaThanhToan_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "tile_chietkhau" || e.Column.Key == "tien_chietkhau")
			{
				if (Utility.isValidGrid(this.grdThongTinChuaThanhToan) && Utility.Int64Dbnull(this.grdThongTinChuaThanhToan.CurrentRow.Cells["trangthai_thanhtoan"].Value, 1) == 1L)
				{
					Utility.ShowMsg("Chi tiết bạn chọn đã được thanh toán nên bạn không thể chiết khấu được nữa. Mời bạn kiểm tra lại");
					return;
				}
				if (e.Column.Key == "tile_chietkhau")
				{
					if (Utility.DecimaltoDbnull(e.Value, 0) > 100m)
					{
						Utility.ShowMsg("Tỉ lệ chiết khấu không được phép vượt quá 100 %. Mời bạn kiểm tra lại");
						e.Cancel = true;
						return;
					}
					this.grdThongTinChuaThanhToan.CurrentRow.Cells["tien_chietkhau"].Value = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.CurrentRow.Cells["TT_BN"].Value, 0) * Utility.DecimaltoDbnull(e.Value, 0) / 100m;
				}
				else
				{
					if (Utility.DecimaltoDbnull(e.Value, 0) > Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.CurrentRow.Cells["TT_BN"].Value, 0))
					{
						Utility.ShowMsg("Tiền chiết khấu không được lớn hơn(>) tiền Bệnh nhân chi trả(" + Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.CurrentRow.Cells["TT_BN"].Value, 0).ToString() + "). Mời bạn kiểm tra lại");
						e.Cancel = true;
						return;
					}
					this.grdThongTinChuaThanhToan.CurrentRow.Cells["tile_chietkhau"].Value = Utility.DecimaltoDbnull(e.Value, 0) / Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.CurrentRow.Cells["TT_BN"].Value, 0) * 100m;
				}
			}
			this.ModifyCommand();
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x003E44B4 File Offset: 0x003E26B4
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				this.GetData();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x003E44FC File Offset: 0x003E26FC
		private void grdThongTinChuaThanhToan_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			this.SetSumTotalProperties();
			e.Column.InputMask = "{0:#,#.##}";
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x003E4518 File Offset: 0x003E2718
		private void txtMaLanKham_LostFocus(object sender, EventArgs eventArgs)
		{
			try
			{
				this.Maluotkham = Utility.sDbnull(this.txtMaLanKham.Text.Trim());
				if (!string.IsNullOrEmpty(this.Maluotkham) && this.txtMaLanKham.Text.Length < 8)
				{
					this.Maluotkham = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLanKham.Text, 0), "000000");
					this.txtMaLanKham.Text = this.Maluotkham;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x003E45D4 File Offset: 0x003E27D4
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.Maluotkham = Utility.sDbnull(this.txtMaLanKham.Text.Trim());
				if (!string.IsNullOrEmpty(this.Maluotkham) && this.txtMaLanKham.Text.Length < 8)
				{
					this.Maluotkham = Utility.AutoFullPatientCode(this.txtMaLanKham.Text);
					if (this.Args == "KN" && !this.Maluotkham.Contains("KN"))
					{
						this.Maluotkham = "KN" + this.Maluotkham;
					}
					this.txtMaLanKham.Text = this.Maluotkham;
					this.txtMaLanKham.Select(this.txtMaLanKham.Text.Length, this.txtMaLanKham.Text.Length);
				}
				if (!string.IsNullOrEmpty(this.txtMaLanKham.Text))
				{
					this.cmdSearch_Click(this.cmdSearch, new EventArgs());
					if (this.grdList.RowCount == 1)
					{
						this.grdList.MoveFirst();
						this.grdList_DoubleClick(this.grdList, new EventArgs());
					}
				}
			}
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x003E4738 File Offset: 0x003E2938
		private void txtTenBenhNhan_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch_Click(this.cmdSearch, new EventArgs());
				if (this.grdList.RowCount == 1)
				{
					this.grdList.MoveFirst();
					this.grdList_DoubleClick(this.grdList, new EventArgs());
				}
			}
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x003E47A0 File Offset: 0x003E29A0
		private void mnuSuaSoBienLai_Click(object sender, EventArgs e)
		{
			this.SuaSoBienLai();
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x003E47AC File Offset: 0x003E29AC
		private void SuaSoBienLai()
		{
			try
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				HoadonLog hoadonLog = new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdThanhtoan).IsEqualTo(this.v_Payment_ID).And(HoadonLog.Columns.TrangThai).IsEqualTo(0).ExecuteSingle<HoadonLog>();
				if (hoadonLog != null)
				{
					frm_SUA_SOBIENLAI frm_SUA_SOBIENLAI = new frm_SUA_SOBIENLAI();
					frm_SUA_SOBIENLAI._HoadonLog = hoadonLog;
					frm_SUA_SOBIENLAI.ShowDialog();
					if (!frm_SUA_SOBIENLAI.m_blnCancel)
					{
						this.grdPayment.CurrentRow.BeginEdit();
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.MauHoadon].Value = frm_SUA_SOBIENLAI._HoadonLog.MauHoadon;
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.KiHieu].Value = frm_SUA_SOBIENLAI._HoadonLog.KiHieu;
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.MaQuyen].Value = frm_SUA_SOBIENLAI._HoadonLog.MaQuyen;
						this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.Serie].Value = frm_SUA_SOBIENLAI._HoadonLog.Serie;
						this.grdPayment.CurrentRow.EndEdit();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình sửa số biên lai");
			}
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x003E4950 File Offset: 0x003E2B50
		private void mnuInLaiBienLai_Click(object sender, EventArgs e)
		{
			try
			{
				string a = Utility.sDbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.Serie), "");
				if (a != "")
				{
					this.InHoaDon_BanHang();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình in phiếu");
				throw;
			}
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x003E49B8 File Offset: 0x003E2BB8
		private void mnuHuyHoaDon_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPayment))
				{
					if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy hóa đơn này không. Chú ý: Hủy hóa đơn đồng nghĩa với việc bạn hủy thanh toán?", "Xác nhận hủy hóa đơn", true))
					{
						int num = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value, -1);
						if (num > 0)
						{
							int num2 = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
							DataTable dataTable = this._THANHTOAN.KiemtraTrangthaidonthuocTruockhihuythanhtoan((long)num2);
							if (dataTable.Rows.Count > 0)
							{
								Utility.ShowMsg("Đã có thuốc được duyệt cấp phát. Bạn không thể hủy thanh toán.");
							}
							else
							{
								bool huyBienlai = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYHOADON_XOABIENLAI", "0", true) == "1";
								ActionResult actionResult = this._THANHTOAN.HuyThongTinLanThanhToan(ReadOnlyRecord<KcbThanhtoan>.FetchByID(num2), this.objLuotkham, "", num, huyBienlai);
								if (actionResult == ActionResult.Success)
								{
									this.HuyThanhtoan();
									Utility.ShowMsg("Đã hủy hóa đơn thành công");
									this.LaydanhsachLichsuthanhtoan_phieuchi();
									this.GetData();
								}
								else if (actionResult == ActionResult.Error)
								{
									Utility.ShowMsg("Có lỗi trong quá trình hủy thanh toán");
								}
								else
								{
									Utility.ShowMsg("Có lỗi trong quá trình hủy hóa đơn thanh toán.");
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình hủy hóa đơn");
				throw;
			}
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x003E4B50 File Offset: 0x003E2D50
		private void IN_HOADON()
		{
			try
			{
				if (Utility.isValidGrid(this.grdPayment))
				{
					int num = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
					try
					{
						this.dtPatientPayment = this._THANHTOAN.Laythongtinhoadondo((long)num);
						this.dtPatientPayment.Rows[0]["sotien_bangchu"] = new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(this.dtPatientPayment.Rows[0]["TONG_TIEN"]));
						int length = this.txtSerieDau.Text.Length;
						string pVal = "";
						string path = "";
						ReportDocument report = Utility.GetReport("thanhtoan_Hoadondo", ref pVal, ref path);
						if (report != null)
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
							frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
							frmPrintPreview.mv_sReportCode = "thanhtoan_Hoadondo";
							report.PrintOptions.PrinterName = this.cbomayinhoadon.Text;
							report.SetDataSource(this.dtPatientPayment);
							Utility.SetParameterValue(report, "NGUOIIN", Utility.sDbnull(globalVariables.gv_strTenNhanvien, ""));
							Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "DateTime", Utility.FormatDateTime(globalVariables.SysDate));
							Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
							Utility.SetParameterValue(report, "sTitleReport", pVal);
							frmPrintPreview.crptViewer.ReportSource = report;
							if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInHoadon, PropertyLib._MayInProperties.PreviewInHoadon))
							{
								frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInHoadon, 1);
								frmPrintPreview.ShowDialog();
							}
							else
							{
								frmPrintPreview.addTrinhKy_OnFormLoad();
								report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInHoadon;
								report.PrintToPrinter(1, false, 0, 0);
							}
						}
					}
					catch (Exception ex)
					{
						Utility.ShowMsg("Lỗi khi thực hiện in hóa đơn mẫu. Liên hệ IT để được trợ giúp-->" + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				Utility.ShowMsg(ex2.Message);
			}
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x003E4DEC File Offset: 0x003E2FEC
		private void LoadPrinter()
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x003E4E14 File Offset: 0x003E3014
		private void SavePrinterConfig()
		{
			try
			{
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x003E4E48 File Offset: 0x003E3048
		private bool ValidDataHoaDon()
		{
			bool result;
			try
			{
				if (this.txtSerieDau.Text.Length != this.txtSerie.Text.Length)
				{
					Utility.ShowMsg("Số ký tự serie không đúng");
					result = false;
				}
				else if (Utility.Int32Dbnull(this.txtSerieDau.Text) > Utility.Int32Dbnull(this.txtSerie.Text) || Utility.Int32Dbnull(this.txtSerie.Text) > Utility.Int32Dbnull(this.txtSerieCuoi.Text))
				{
					Utility.ShowMsg(string.Format("Số ký tự serie không trong khoảng cho phép ({0} - {1})", Utility.sDbnull(this.dtCapPhat.Rows[0]["SERIE_DAU"]), Utility.sDbnull(this.dtCapPhat.Rows[0]["SERIE_CUOI"])));
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x003E4F5C File Offset: 0x003E315C
		private void ModifyContextMenu()
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) != "1"))
				{
					int num = Utility.Int32Dbnull(this.grdPayment.GetValue(HoadonLog.Columns.IdHdonLog), -1);
					int num2 = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.TrangthaiChot), 0);
					this.mnuSuaSoBienLai.Visible = (num > 0 && Utility.Coquyen("thanhtoan_quyen_suasobienlai"));
					this.mnuLayhoadondo.Visible = (num <= 0 && Utility.Coquyen("thanhtoan_quyen_laysobienlai"));
					this.mnuInLaiBienLai.Visible = (num > 0);
					if (num2 == 0 && num <= 0)
					{
						this.mnuLayhoadondo.Text = "Lấy hóa đơn đỏ cho thanh toán đang chọn";
						this.mnuLayhoadondo.Tag = 1;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tùy biến menu biên lai", ex);
			}
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x003E5070 File Offset: 0x003E3270
		private void grdPayment_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyContextMenu();
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x003E507A File Offset: 0x003E327A
		private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x003E5080 File Offset: 0x003E3280
		private void txtSerie_Leave(object sender, EventArgs e)
		{
			try
			{
				this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.txtSerieDau.Text).Length, '0');
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình định dạng dữ liệu");
				throw;
			}
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x003E50E8 File Offset: 0x003E32E8
		private void txtSerie_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				try
				{
					this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.txtSerieDau.Text).Length, '0');
				}
				catch (Exception)
				{
					Utility.ShowMsg("Có lỗi trong quá trình định dạng dữ liệu");
					throw;
				}
			}
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x003E5160 File Offset: 0x003E3360
		private void grdDSKCB_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetDataRows())
				{
					gridEXRow.BeginEdit();
					if (Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1) == Utility.Int32Dbnull(this.grdDSKCB.GetValue("MA")))
					{
						if (Utility.Int32Dbnull(gridEXRow.Cells["trangthai_huy"].Value, 0) == 0 && Utility.Int32Dbnull(gridEXRow.Cells["trangthai_thanhtoan"].Value, 0) == 0)
						{
							gridEXRow.CheckState = e.CheckState;
						}
						else
						{
							gridEXRow.IsChecked = false;
						}
						gridEXRow.Cells["colChon"].Value = Utility.Bool2byte(gridEXRow.IsChecked);
					}
					gridEXRow.EndEdit();
				}
				this.SetSumTotalProperties();
				this.ModifyCommand();
			}
			catch
			{
			}
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x003E52B0 File Offset: 0x003E34B0
		private void grdDSKCB_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdDSKCB.RowCheckStateChanged -= this.grdDSKCB_RowCheckStateChanged;
				foreach (GridEXRow gridEXRow in this.grdDSKCB.GetDataRows())
				{
					foreach (GridEXRow gridEXRow2 in this.grdThongTinChuaThanhToan.GetDataRows())
					{
						gridEXRow2.BeginEdit();
						if (Utility.Int32Dbnull(gridEXRow2.Cells["Id_Loaithanhtoan"].Value, -1) == Utility.Int32Dbnull(gridEXRow.Cells["MA"].Value))
						{
							if (Utility.Int32Dbnull(gridEXRow2.Cells["trangthai_huy"].Value, 0) == 0 && Utility.Int32Dbnull(gridEXRow2.Cells["trangthai_thanhtoan"].Value, 0) == 0)
							{
								gridEXRow2.CheckState = gridEXRow.CheckState;
							}
							else
							{
								gridEXRow2.IsChecked = false;
							}
							gridEXRow2.Cells["colChon"].Value = Utility.Bool2byte(gridEXRow2.IsChecked);
						}
						gridEXRow2.EndEdit();
					}
				}
				this.SetSumTotalProperties();
				this.ModifyCommand();
				this.grdDSKCB.RowCheckStateChanged += this.grdDSKCB_RowCheckStateChanged;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xử lý thông tin");
			}
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x003E547C File Offset: 0x003E367C
		private void InPhoiBhyt()
		{
			try
			{
				if (new INPHIEU_THANHTOAN_NGOAITRU().InPhoiBHYT(this.objLuotkham, this.m_dtPayment, this.pnlSuangayinphoi.Visible ? this.dtNgayInPhoi.Value : this.dtPaymentDate.Value))
				{
					this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
					this.LaydanhsachLichsuthanhtoan_phieuchi();
					this.KiemTraDaInPhoiBhyt();
					this.cmdChuyenGiamDinh.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x003E5548 File Offset: 0x003E3748
		private KcbPhieuDct CreatePhieuDongChiTra()
		{
			return new KcbPhieuDct
			{
				MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham),
				IdBenhnhan = new long?((long)Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan)),
				LoaiThanhtoan = new byte?(0),
				NguoiTao = globalVariables.UserName,
				NgayTao = globalVariables.SysDate,
				TongTien = new decimal?((decimal)this.m_dtPayment.Compute("SUM(TONGTIEN_GOC)", "1=1")),
				BnhanChitra = new decimal?((decimal)this.m_dtPayment.Compute("SUM(BN_CT)", "1=1")),
				BhytChitra = new decimal?((decimal)this.m_dtPayment.Compute("SUM(BHYT_CT)", "1=1"))
			};
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x003E5634 File Offset: 0x003E3834
		private void cmdCapnhatngayinphoiBHYT_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdCapnhatngayinphoiBHYT, false);
				int num = new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.NgayTao).EqualTo(this.dtNgayInPhoi.Value).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).And(KcbPhieuDct.Columns.LoaiThanhtoan).IsEqualTo(Utility.Int32Dbnull(KieuThanhToan.NgoaiTru)).Execute();
				if (num > 0)
				{
					Utility.ShowMsg("Đã cập nhật thông tin thành công.");
				}
				else
				{
					Utility.ShowMsg("Cập nhật thông tin không thành công.");
				}
			}
			catch (Exception arg)
			{
				Utility.ShowMsg("Có lỗi trong quá trình chỉnh sửa dữ liệu ngày in phiếu Đồng Chi Trả \n" + arg);
			}
			finally
			{
				Utility.EnableButton(this.cmdCapnhatngayinphoiBHYT, true);
			}
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x003E58FC File Offset: 0x003E3AFC
		private void cmdChuyenCLS_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdChuyenCLS, false);
				Utility.WaitNow(this);
				List<string> lstIdchidinhchitiet = new List<string>();
				if (this.objLuotkham != null)
				{
					DataRow[] array = this.m_dtChiPhiThanhtoan.Select("id_loaithanhtoan=2 and trangthai_chuyencls=0");
					if (array.Length == 0)
					{
						Utility.SetMsg(this.lblMessage, string.Format("Các chỉ định CLS đã được chuyển hết", new object[0]), false);
					}
					else
					{
						foreach (DataRow dataRow in array)
						{
							dataRow["trangthai_chuyencls"] = 1;
						}
						this.m_dtChiPhiThanhtoan.AcceptChanges();
						int num = new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbChidinhclsChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.TrangThai).IsEqualTo(0).And(KcbChidinhclsChitiet.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbChidinhclsChitiet.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).Execute();
						DataSet dataSet = SPs.HisLisLaydulieuchuyensangLis(this.dtInput_Date.Value.ToString("dd/MM/yyyy"), new long?(this.objLuotkham.IdBenhnhan), this.objLuotkham.MaLuotkham).GetDataSet();
						DataTable dtData = dataSet.Tables[1].Copy();
						List<long> lstIchidinh = (from q in this.grdThongTinChuaThanhToan.GetDataRows()
						select Utility.Int64Dbnull(q.Cells["id_phieu"].Value, 0)).ToList<long>();
						List<DataRow> source = (from p in dataSet.Tables[0].AsEnumerable()
						where lstIchidinh.Contains(Utility.Int64Dbnull(p.Field("id_chidinh"))) && Utility.Int64Dbnull(p["trang_thai"], 0) == 1L
						select p).ToList<DataRow>();
						List<DataRow> source2 = (from p in dataSet.Tables[1].AsEnumerable()
						where lstIchidinh.Contains(Utility.Int64Dbnull(p.Field("id_chidinh"))) && Utility.Int64Dbnull(p["trang_thai"], 0) == 1L
						select p).ToList<DataRow>();
						if (source.Any<DataRow>())
						{
							dtData = source2.CopyToDataTable<DataRow>();
							lstIdchidinhchitiet = (from p in source
							select Utility.sDbnull(p.Field("id_chidinh"), 0)).Distinct<string>().ToList<string>();
							int num2 = RocheCommunication.WriteOrderMessage(THU_VIEN_CHUNG.Laygiatrithamsohethong("ASTM_ORDERS_FOLDER", "\\\\192.168.1.254\\Orders", false), dtData);
							if (num2 == 0)
							{
								SPs.HisLisCapnhatdulieuchuyensangLis(string.Join(",", lstIdchidinhchitiet.ToArray()), new byte?(2), new byte?(1)).Execute();
								(from c in dataSet.Tables[0].AsEnumerable()
								where lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field("id_chidinh")))
								select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
								{
									c1["trang_thai"] = 2;
								});
								(from c in dataSet.Tables[1].AsEnumerable()
								where lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field("id_chidinh")))
								select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
								{
									c1["trang_thai"] = 2;
								});
								dataSet.AcceptChanges();
								Utility.SetMsg(this.lblMessage, string.Format("Các dữ liệu dịch vụ cận lâm sàng của Bệnh nhân đã được gửi thành công sang LIS", new object[0]), false);
							}
						}
						Utility.SetMsg(this.lblMessage, string.Format("Bạn vừa chuyển CLS thành công {0} dịch vụ", num.ToString()), false);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.TuybiennutchuyenCLS();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x003E5D70 File Offset: 0x003E3F70
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ThanhtoanProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x003E5D98 File Offset: 0x003E3F98
		private void cmdDungChuyenCLS_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdDungChuyenCLS, false);
				Utility.WaitNow(this);
				SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).In(new object[]
				{
					new Select(new string[]
					{
						KcbChidinhcl.Columns.IdChidinh
					}).From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).And(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text))
				}).And(KcbChidinhclsChitiet.Columns.TrangThai).IsEqualTo(1);
				bool flag = sqlQuery.GetRecordCount() > 0;
				if (sqlQuery.GetRecordCount() <= 0)
				{
					Utility.SetMsg(this.lblMessage, string.Format("Không có chỉ định CLS có thể hủy chuyển", new object[0]), false);
				}
				else
				{
					DataRow[] array = this.m_dtChiPhiThanhtoan.Select("id_loaithanhtoan=2 and trangthai_chuyencls=1");
					foreach (DataRow dataRow in array)
					{
						dataRow["trangthai_chuyencls"] = 0;
					}
					this.m_dtChiPhiThanhtoan.AcceptChanges();
					int num = new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbChidinhclsChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.TrangThai).IsEqualTo(2).And(KcbChidinhclsChitiet.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbChidinhclsChitiet.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).Execute();
					Utility.SetMsg(this.lblMessage, string.Format("Bạn vừa hủy chuyển CLS thành công {0} dịch vụ", num.ToString()), false);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.TuybiennutchuyenCLS();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x003E6018 File Offset: 0x003E4218
		private void cmdChuyenDT_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.objLuotkham == null)
				{
					Utility.ShowMsg("Bạn cần chọn một bệnh nhân trước khi thực hiện tính năng chuyển đối tượng", "Thông báo");
				}
				else if (this.grdThongTinDaThanhToan.GetDataRows().Length > 0)
				{
					Utility.ShowMsg(string.Format("Bệnh nhân {0} đã được thanh toán nên không thể chuyển đối tượng\n.Bạn cần liên hệ với nhân viên quầy thanh toán để hủy thanh toán nếu muốn sử dụng chức năng này", this.txtTenBenhNhan.Text), "Thông báo");
				}
				else
				{
					frm_chuyendoituongkcb frm_chuyendoituongkcb = new frm_chuyendoituongkcb();
					frm_chuyendoituongkcb.objLuotkham = this.objLuotkham;
					frm_chuyendoituongkcb.ShowDialog();
					if (frm_chuyendoituongkcb.m_blnSuccess)
					{
						this.RefreshData(frm_chuyendoituongkcb.objLuotkhamMoi, frm_chuyendoituongkcb.lblClinicName.Text);
						this.UpdateGroup();
						this.GetData();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình chuyển đối tượng");
			}
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x003E60FC File Offset: 0x003E42FC
		private void RefreshData(KcbLuotkham objNew, string ten_kcbbd)
		{
			try
			{
				DataRow[] array = this.m_dtDataTimKiem.Select(string.Concat(new object[]
				{
					KcbLuotkham.Columns.IdBenhnhan,
					"=",
					objNew.IdBenhnhan,
					" AND ",
					KcbLuotkham.Columns.MaLuotkham,
					"='",
					objNew.MaLuotkham,
					"'"
				}));
				foreach (DataRow dataRow in array)
				{
					dataRow[KcbLuotkham.Columns.MatheBhyt] = objNew.MatheBhyt;
					dataRow[KcbLuotkham.Columns.NgaybatdauBhyt] = Utility.null2DBNull(objNew.NgaybatdauBhyt, DBNull.Value);
					dataRow[KcbLuotkham.Columns.NgayketthucBhyt] = Utility.null2DBNull(objNew.NgayketthucBhyt, DBNull.Value);
					dataRow[KcbLuotkham.Columns.DiachiBhyt] = objNew.DiachiBhyt;
					dataRow[KcbLuotkham.Columns.MaDoituongKcb] = objNew.MaDoituongKcb;
					dataRow[KcbLuotkham.Columns.PtramBhyt] = objNew.PtramBhyt;
					dataRow[KcbLuotkham.Columns.DungTuyen] = objNew.DungTuyen;
					dataRow[KcbLuotkham.Columns.MaKcbbd] = objNew.MaKcbbd;
					dataRow["ten_kcbbd"] = ((objNew.IdLoaidoituongKcb == 1) ? "" : ten_kcbbd);
				}
				this.m_dtDataTimKiem.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x003E62B0 File Offset: 0x003E44B0
		private void txtMaLanKham_TextChanged(object sender, EventArgs e)
		{
			this.Maluotkham = Utility.sDbnull(this.txtMaLanKham.Text);
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x003E62CC File Offset: 0x003E44CC
		private void cmdInhoadon_Click(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdPayment))
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất một phiếu thanh toán để in hóa đơn trong lưới bên dưới", "thông báo");
			}
			else
			{
				this.InHoadon();
				string a = Utility.sDbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.Serie), "");
				if (a != "")
				{
					this.InHoaDon_BanHang();
				}
			}
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x003E633C File Offset: 0x003E453C
		private void InHoaDon_BanHang()
		{
			try
			{
				int paymentID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				new INPHIEU_THANHTOAN_NGOAITRU().InHoaDon_BanHang(paymentID);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình in hóa đơn\n" + ex.Message, "Thông báo lỗi");
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x003E63BC File Offset: 0x003E45BC
		private void InHoadon()
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				decimal num2 = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells["BN_CT"].Value, -1);
				ActionResult actionResult = new KCB_THANHTOAN().Capnhattrangthaithanhtoan((long)num);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(num);
					}
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình in hóa đơn", "Thông báo lỗi", MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình in hóa đơn\n" + ex.Message, "Thông báo lỗi");
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x003E649C File Offset: 0x003E469C
		private void InPhieuchi()
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdPhieuChi.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				decimal num2 = Utility.Int32Dbnull(this.grdPhieuChi.CurrentRow.Cells["BN_CT"].Value, -1);
				ActionResult actionResult = new KCB_THANHTOAN().Capnhattrangthaithanhtoan((long)num);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						new INPHIEU_THANHTOAN_NGOAITRU().InPhieuchi((long)num);
					}
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình in phiếu chi", "Thông báo lỗi", MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x003E6558 File Offset: 0x003E4758
		private void InPhieuDCT()
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InphieuDCT_Benhnhan(this.objLuotkham, this.m_dtPayment);
			this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x003E6588 File Offset: 0x003E4788
		private void InPhieuDichVu(string mau, decimal TONG_TIEN)
		{
			this.PrintPhieuThu_DM("PHIẾU THU", TONG_TIEN);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x003E6598 File Offset: 0x003E4798
		private void PrintPhieuThu_YHHQ(string sTitleReport, decimal TONG_TIEN)
		{
			ReportDocument reportDocument = new ReportDocument();
			Utility.WaitNow(this);
			string text = "";
			string text2 = "";
			reportDocument = Utility.GetReport("thanhtoan_PhieuThu", ref text, ref text2);
			if (reportDocument != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", reportDocument, true, true);
				reportDocument.SetDataSource(this.m_dtReportPhieuThu);
				Utility.SetParameterValue(reportDocument, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(reportDocument, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(reportDocument, "DateTime", Utility.FormatDateTime(globalVariables.SysDate));
				Utility.SetParameterValue(reportDocument, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
				Utility.SetParameterValue(reportDocument, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(reportDocument, "CharacterMoney", new MoneyByLetter().sMoneyToLetter(TONG_TIEN.ToString()));
				DataRow dataRow = this.m_dtReportPhieuThu.Rows[0];
				frmPrintPreview.crptViewer.ReportSource = reportDocument;
				frmPrintPreview.ShowDialog();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x003E66A4 File Offset: 0x003E48A4
		private void PrintPhieuThu_DM(string sTitleReport, decimal TONG_TIEN)
		{
			Utility.WaitNow(this);
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("thanhtoan_PhieuThu_DM", ref text, ref text2);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
				try
				{
					report.SetDataSource(this.m_dtReportPhieuThu);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "DateTime", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "CharacterMoney", new MoneyByLetter().sMoneyToLetter(TONG_TIEN.ToString()));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
					Utility.DefaultNow(this);
				}
				catch (Exception ex)
				{
					Utility.DefaultNow(this);
				}
			}
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x003E67B8 File Offset: 0x003E49B8
		private void cmdHuyInPhoiBHYT_Click(object sender, EventArgs e)
		{
			if (Utility.AcceptQuestion("Bạn có chắc sẽ hủy phôi bảo hiểm y tế này không,\n Nếu bạn hủy phôi sẽ hủy kết thúc bệnh nhân", "Thông báo", true))
			{
				if (this.objLuotkham == null)
				{
					this.objLuotkham = this.CreatePatientExam();
				}
				if (this.objLuotkham != null)
				{
					if (!BAOCAO_BHYT.BhytKiemtratruockhiHuyinphoiBHYT(this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham))
					{
						Utility.ShowMsg("Bệnh nhân đã được cấp phát thuốc nên bạn không được phép hủy in phôi BHYT. Mời bạn kiểm tra lại");
					}
					else
					{
						ActionResult actionResult = this._THANHTOAN.UpdateHuyInPhoiBHYT(this.objLuotkham, KieuThanhToan.NgoaiTru);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								this.KiemTraDaInPhoiBhyt();
								THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Hủy in phôi của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1} bởi {2}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan, globalVariables.UserName), action.Delete, "UI");
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình hủy in phôi bảo hiểm", "Thông báo", MessageBoxIcon.Hand);
						}
					}
				}
			}
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x003E68BC File Offset: 0x003E4ABC
		private void GetThongtincanhbao(int patientId)
		{
			try
			{
				Utility.SetMsg(this.lblwarningMsg, "", false);
				this.cmdsave.Enabled = true;
				DmucCanhbaoCollection dmucCanhbaoCollection = new Select().From(DmucCanhbao.Schema).Where(DmucCanhbao.MaBnColumn).IsEqualTo(patientId).ExecuteAsCollection<DmucCanhbaoCollection>();
				if (dmucCanhbaoCollection.Count > 0)
				{
					this.txtCanhbao.Text = dmucCanhbaoCollection[0].CanhBao;
				}
				else
				{
					this.txtCanhbao.Clear();
				}
				this.cmdxoa.Enabled = (dmucCanhbaoCollection.Count > 0);
			}
			catch
			{
			}
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x003E697C File Offset: 0x003E4B7C
		private void cmdsave_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtPatient_ID.Text, -1) > 0)
				{
					DmucCanhbaoCollection dmucCanhbaoCollection = new Select().From(DmucCanhbao.Schema).Where(DmucCanhbao.MaBnColumn).IsEqualTo(this.txtPatient_ID.Text).ExecuteAsCollection<DmucCanhbaoCollection>();
					if (dmucCanhbaoCollection.Count > 0)
					{
						if (this.txtCanhbao.Text.TrimStart(new char[0]).TrimEnd(new char[0]) == "")
						{
							new Delete().From(DmucCanhbao.Schema).Where(DmucCanhbao.Columns.MaBn).IsEqualTo(this.txtPatient_ID.Text).Execute();
							this.cmdxoa.Enabled = false;
						}
						else
						{
							new Update(DmucCanhbao.Schema).Set(DmucCanhbao.CanhBaoColumn).EqualTo(this.txtCanhbao.Text.TrimStart(new char[0]).TrimEnd(new char[0])).Set(DmucCanhbao.NgaySuaColumn).EqualTo(globalVariables.SysDate).Set(DmucCanhbao.NguoiSuaColumn).EqualTo(globalVariables.UserName).Where(DmucCanhbao.Columns.MaBn).IsEqualTo(this.txtPatient_ID.Text).Execute();
						}
						Utility.SetMsg(this.lblwarningMsg, "Đã cập nhật thông tin cảnh báo thành công!", false);
					}
					else if (this.txtCanhbao.Text.TrimStart(new char[0]).TrimEnd(new char[0]) == "")
					{
						Utility.SetMsg(this.lblwarningMsg, "Bạn cần nhập thông tin cảnh báo!", true);
						this.txtCanhbao.Focus();
					}
					else
					{
						new DmucCanhbao
						{
							CanhBao = this.txtCanhbao.Text.TrimStart(new char[0]).TrimEnd(new char[0]),
							MaBn = Utility.Int32Dbnull(this.txtPatient_ID.Text, -1),
							NgayTao = globalVariables.SysDate.Date,
							NguoiTao = globalVariables.UserName,
							IsNew = true
						}.Save();
						Utility.SetMsg(this.lblwarningMsg, "Đã lưu thông tin cảnh báo thành công!", false);
						this.cmdxoa.Enabled = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x003E6C1C File Offset: 0x003E4E1C
		private void cmdxoa_Click(object sender, EventArgs e)
		{
			try
			{
				DmucCanhbaoCollection dmucCanhbaoCollection = new Select().From(DmucCanhbao.Schema).Where(DmucCanhbao.MaBnColumn).IsEqualTo(this.txtPatient_ID.Text).ExecuteAsCollection<DmucCanhbaoCollection>();
				if (dmucCanhbaoCollection.Count > 0)
				{
					new Delete().From(DmucCanhbao.Schema).Where(DmucCanhbao.Columns.MaBn).IsEqualTo(this.txtPatient_ID.Text).Execute();
					Utility.SetMsg(this.lblwarningMsg, "Đã xóa thông tin cảnh báo thành công!", false);
					this.cmdxoa.Enabled = false;
					this.txtCanhbao.Clear();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x003E6CE0 File Offset: 0x003E4EE0
		private void frm_THANHTOAN_NGOAITRU_FormClosing(object sender, FormClosingEventArgs e)
		{
			Utility.FreeLockObject(this.txtPatient_Code.Text);
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x003E6CF4 File Offset: 0x003E4EF4
		private void cmdCapnhatngayBHYT_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new Select().From<KcbLuotkham>().Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).And(KcbLuotkham.Columns.MaDoituongKcb).IsEqualTo("BHYT");
			if (sqlQuery.GetRecordCount() <= 0)
			{
				Utility.ShowMsg("Bệnh nhân không phải là bảo hiểm, Không thể chính sửa được ngày hết hạn thẻ bảo hiểm\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else if (this.dtpBHYTFfromDate.Value > this.dtpBHYTToDate.Value)
			{
				Utility.ShowMsg("Ngày hết hạn nhỏ hơn ngày bắt đầu của thẻ BHYT\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
				this.dtpBHYTFfromDate.Focus();
			}
			else if (this.dtpBHYTToDate.Value < globalVariables.SysDate)
			{
				Utility.ShowMsg("Ngày hết hạn đã hết hạn, nhỏ hơn ngày hiện tại \n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
				this.dtpBHYTToDate.Focus();
			}
			else if (Utility.AcceptQuestion("Bạn có muốn update thông tin ngày thẻ bảo hiểm y tế không", "Thông báo", true))
			{
				new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.NgaybatdauBhyt).EqualTo(this.dtpBHYTFfromDate.Value).Set(KcbLuotkham.Columns.NgayketthucBhyt).EqualTo(this.dtpBHYTToDate.Value).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).Execute();
			}
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x003E6EDF File Offset: 0x003E50DF
		private void cmdLuuLai_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x003E6EE4 File Offset: 0x003E50E4
		private bool IsValidCancelData()
		{
			bool result;
			if (this.grdThongTinDaThanhToan.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn chọn bản ghi thực hiện hủy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdThongTinDaThanhToan.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdThongTinDaThanhToan.GetCheckedRows())
				{
					int keyValue = Utility.Int32Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdPhieuChitiet].Value);
					switch (Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value))
					{
					case 1:
					{
						KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(keyValue);
						if (kcbDangkyKcb != null && Utility.Byte2Bool(kcbDangkyKcb.TrangThai))
						{
							Utility.ShowMsg("Bản ghi khám đã thực hiện,Bạn không thể hủy, Mời bạn xem lại\n Mời bạn chọn những bản ghi chưa thực hiện", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						if (kcbDangkyKcb != null && Utility.Byte2Bool(kcbDangkyKcb.TrangthaiHuy))
						{
							Utility.ShowMsg("Bản ghi khám đã hủy,Bạn không thể hủy, Mời bạn xem lại\n Mời bạn chọn những bản ghi chưa hủy thông tin", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						break;
					}
					case 2:
					{
						KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(keyValue);
						if (kcbChidinhclsChitiet != null && kcbChidinhclsChitiet.TrangThai >= 3)
						{
							Utility.ShowMsg("Bản ghi cận lâm sàng đã thực hiện,Bạn không thể hủy, Mời bạn xem lại \n  Mời bạn chọn những bản ghi chưa thực hiện", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						if (kcbChidinhclsChitiet != null && Utility.Byte2Bool(kcbChidinhclsChitiet.TrangthaiHuy))
						{
							Utility.ShowMsg("Bản ghi cận lâm sàng đã hủy,Bạn không thể hủy, Mời bạn xem lại \n  Mời bạn chọn những bản ghi chưa hủy thông tin", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						break;
					}
					case 3:
					case 5:
					{
						KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(keyValue);
						if (kcbDonthuocChitiet != null && Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
						{
							Utility.ShowMsg("Bản ghi thuốc đã thực hiện,Bạn không thể hủy, Mời bạn xem lại \n  Mời bạn chọn những bản ghi chưa thực hiện", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						if (kcbDonthuocChitiet != null && Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiHuy))
						{
							Utility.ShowMsg("Bản ghi thuốc đã hủy thông tin,Bạn không thể hủy, Mời bạn xem lại \n  Mời bạn chọn những bản ghi chưa hủy", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						break;
					}
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x003E71B4 File Offset: 0x003E53B4
		private void cmdTraLaiTien_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidCancelData())
				{
					if (Utility.AcceptQuestion("Bạn có chắc chắn muốn trả lại tiền các dịch vụ đang được chọn cho Bệnh nhân hay không?", "Thông báo", true))
					{
						if (this.objLuotkham == null)
						{
							this.objLuotkham = this.CreatePatientExam();
						}
						if ((int)this.objLuotkham.TrangthaiNoitru >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
						{
							Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép trả lại tiền ngoại trú nữa");
						}
						else
						{
							KcbThanhtoan kcbThanhtoan = this.TaophieuThanhtoanHuy();
							string[] value = (from p in this.grdThongTinDaThanhToan.GetCheckedRows()
							select Utility.sDbnull(p.Cells["ten_chitietdichvu"].Value, "")).ToArray<string>();
							string noidunghuy = string.Join(";", value);
							frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOTRATIEN", "TRẢ TIỀN LẠI CHO BỆNH NHÂN", "Chọn lý do trả trước khi thực hiện", "Lý do trả tiền");
							frm_Chondanhmucdungchung.ShowDialog();
							if (!frm_Chondanhmucdungchung.m_blnCancel)
							{
								ActionResult actionResult = this._THANHTOAN.Tratien(kcbThanhtoan, this.objLuotkham, this.TaodulieuthanhtoanchitietHuy(), frm_Chondanhmucdungchung.ma, noidunghuy, frm_Chondanhmucdungchung.ten);
								ActionResult actionResult2 = actionResult;
								if (actionResult2 != ActionResult.Error)
								{
									if (actionResult2 != ActionResult.Success)
									{
										switch (actionResult2)
										{
										case ActionResult.PresIsConfirmed:
											Utility.ShowMsg("Đã có thuốc được xác nhận cấp phát. Bạn không thể trả lại tiền !", "Thông báo");
											break;
										case ActionResult.AssginIsConfirmed:
											Utility.ShowMsg("Đã có dịch vụ được thực hiện rồi. Bạn không thể trả lại tiền !", "Thông báo");
											break;
										}
									}
									else
									{
										this.tabThongTinThanhToan.SelectedTab = this.tabPagePhieuChi;
										this.LaydanhsachLichsuthanhtoan_phieuchi();
										foreach (GridEXRow gridEXRow in this.grdThongTinDaThanhToan.GetCheckedRows())
										{
											gridEXRow.BeginEdit();
											gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TrangthaiHuy].Value = 1;
											gridEXRow.EndEdit();
											this.grdThongTinDaThanhToan.UpdateData();
											this.m_dtChiPhiDaThanhToan.AcceptChanges();
										}
										Utility.GotoNewRowJanus(this.grdPhieuChi, KcbThanhtoan.Columns.IdThanhtoan, Utility.sDbnull(kcbThanhtoan.IdThanhtoan));
										if (PropertyLib._MayInProperties.TudonginPhieuchiSaukhitratien)
										{
											new INPHIEU_THANHTOAN_NGOAITRU().InPhieuchi(kcbThanhtoan.IdThanhtoan);
										}
										if (PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhitratien)
										{
											this.CallPhieuChi();
										}
										this.ModifyCommand();
									}
								}
								else
								{
									Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin", "Thông báo");
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x003E7498 File Offset: 0x003E5698
		private KcbThanhtoan TaophieuThanhtoanHuy()
		{
			return new KcbThanhtoan
			{
				MaLuotkham = Utility.sDbnull(this.txtPatient_Code.Text, ""),
				IdBenhnhan = (long)Utility.Int32Dbnull(this.txtPatient_ID.Text, -1),
				NgayTao = globalVariables.SysDate,
				NguoiTao = globalVariables.UserName,
				KieuThanhtoan = 1,
				MaKhoaThuchien = globalVariables.MA_KHOA_THIEN,
				NoiTru = 0,
				TrangthaiIn = new int?(0),
				NgayIn = null,
				NguoiIn = string.Empty,
				NgayTonghop = null,
				NguoiTonghop = string.Empty,
				NgayChot = null,
				TrangthaiChot = new byte?(0),
				MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(globalVariables.SysDate),
				NgayThanhtoan = globalVariables.SysDate,
				IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien,
				IpMaytao = globalVariables.gv_strIPAddress,
				TenMaytao = globalVariables.gv_strComputerName
			};
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x003E75F0 File Offset: 0x003E57F0
		private List<long> TaodulieuthanhtoanchitietHuy()
		{
			return (from q in this.grdThongTinDaThanhToan.GetCheckedRows()
			select Utility.Int64Dbnull(q.Cells[KcbThanhtoanChitiet.Columns.IdChitiet].Value)).ToList<long>();
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x003E7638 File Offset: 0x003E5838
		private void cmdInPhieuChi_Click(object sender, EventArgs e)
		{
			if (this.grdPhieuChi.CurrentRow != null)
			{
				this.CallPhieuChi();
			}
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x003E7664 File Offset: 0x003E5864
		private void cmdDanhsachinphoi_Click(object sender, EventArgs e)
		{
			FrmDanhsachBenhnhanInphoiBhyt frmDanhsachBenhnhanInphoiBhyt = new FrmDanhsachBenhnhanInphoiBhyt();
			frmDanhsachBenhnhanInphoiBhyt.ShowDialog();
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x003E7680 File Offset: 0x003E5880
		private void FilterThanhToan()
		{
			try
			{
				string rowFilter = "1=1";
				if (this.radChuathanhtoan.Checked)
				{
					rowFilter = string.Format("{0}={1}", "trangthai", 0);
				}
				if (this.radDaThanhtoan.Checked)
				{
					rowFilter = string.Format("{0}={1}", "trangthai", 1);
				}
				this.m_dtDataTimKiem.DefaultView.RowFilter = rowFilter;
				this.m_dtDataTimKiem.AcceptChanges();
			}
			catch (Exception)
			{
				Utility.ShowMsgBox("Lỗi trong quá trình Defaultview");
			}
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x003E7728 File Offset: 0x003E5928
		private void radTatca_CheckedChanged(object sender, EventArgs e)
		{
			this.FilterThanhToan();
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x003E7732 File Offset: 0x003E5932
		private void radDaThanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			this.FilterThanhToan();
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x003E773C File Offset: 0x003E593C
		private void radChuathanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			this.FilterThanhToan();
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x003E7748 File Offset: 0x003E5948
		private void cmdChuyenGiamDinh_Click(object sender, EventArgs e)
		{
			this.cmdChuyenGiamDinh.Enabled = false;
			Thread.Sleep(80);
			bool flag = false;
			if (this.txtPatient_Code.Text.Trim() != "")
			{
				flag = this.kcbBhyt.ProcessCreateTemp(Utility.sDbnull(this.txtPatient_Code.Text.Trim()), Utility.Int64Dbnull(this.txtPatient_ID.Text));
			}
			else
			{
				this.cmdChuyenGiamDinh.Enabled = true;
			}
			if (flag)
			{
				bool flag2 = this.kcbBhyt.ProcessCreateXml(Utility.sDbnull(this.txtPatient_Code.Text.Trim()), Utility.sDbnull(this.PathXml), Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong_off("XML_CONGVAN", "3", false)));
				if (flag2)
				{
					new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml).EqualTo(2).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text.Trim()).Execute();
					this.KiemTraDaInPhoiBhyt();
				}
			}
			else
			{
				this.cmdChuyenGiamDinh.Enabled = true;
			}
			Thread.Sleep(50);
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x003E7890 File Offset: 0x003E5A90
		private void cmdNhapDichVu_Click(object sender, EventArgs e)
		{
			DataRow[] array = this.m_dtChiPhiThanhtoan.Select(KcbThanhtoanChitiet.Columns.IdLoaithanhtoan + "=9");
			if (array.Length <= 0)
			{
				this.ThemMoiDichVu();
			}
			else
			{
				this.CapnhatChiPhiDichVu(Utility.Int64Dbnull(array[0]["id_phieu"], 0));
			}
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x003E78EC File Offset: 0x003E5AEC
		private void ThemMoiDichVu()
		{
			try
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.Exam_ID = Utility.Int32Dbnull(this.grdThongTinChuaThanhToan.CurrentRow.Cells["id_kham"].Value, -1);
				frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
				frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
				frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.GetData();
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi:" + ex.Message);
			}
			finally
			{
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.SelectAll();
			}
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x003E7A04 File Offset: 0x003E5C04
		private void CapnhatChiPhiDichVu(long idChidinh)
		{
			try
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.Exam_ID = Utility.Int32Dbnull(this.grdThongTinChuaThanhToan.CurrentRow.Cells["id_kham"].Value, -1);
				frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
				frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
				frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = idChidinh.ToString();
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.GetData();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.SelectAll();
			}
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x003E7B00 File Offset: 0x003E5D00
		private bool CheckPatientSelected()
		{
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn phải chọn Bệnh nhân trước khi thực hiện các công việc chỉ định Thăm khám, CLS, Kê đơn");
				result = false;
			}
			else if (this.objkcbdangky == null)
			{
				Utility.ShowMsg("Bệnh nhân bạn chọn chưa đăng ký phòng khám nên không được phép thăm khám. Mời bạn kiểm tra lại");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x003E7B90 File Offset: 0x003E5D90
		private bool ExistsDonThuoc()
		{
			bool result;
			try
			{
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("KE_NHIEU_DON", "N", false);
				KcbDonthuocCollection kcbDonthuocCollection = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.MaLuotkhamColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.MaLuotkham)).And(KcbDonthuoc.IdBenhnhanColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.IdBenhnhan)).ExecuteAsCollection<KcbDonthuocCollection>();
				IEnumerable<KcbDonthuoc> source = from p in kcbDonthuocCollection
				where p.IdKham == this.objkcbdangky.IdKham
				select p;
				if (this.objLuotkham.MaDoituongKcb == "BHYT")
				{
					if (a == "Y" && source.Count<KcbDonthuoc>() <= 0)
					{
						result = false;
					}
					else if (a == "N" && kcbDonthuocCollection.Count > 0 && source.Count<KcbDonthuoc>() <= 0)
					{
						Utility.ShowMsg("Chú ý: Bệnh nhân này thuộc đối tượng BHYT và đã được kê đơn thuốc tại phòng khám khác. Bạn cần trao đổi với Quản trị hệ thống để được cấu hình kê đơn thuốc tại nhiều phòng khác khác nhau với đối tượng BHYT này", "Thông báo");
						result = false;
					}
					else
					{
						result = (kcbDonthuocCollection.Count > 0);
					}
				}
				else if (source.Count<KcbDonthuoc>() > 0)
				{
					if (source.FirstOrDefault<KcbDonthuoc>().TrangthaiThanhtoan == 0)
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi kiểm tra số lượng đơn thuốc của lần khám\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x003E7D34 File Offset: 0x003E5F34
		private void cmdCreatePres_Click(object sender, EventArgs e)
		{
			if (!this.cmdThanhToan.Enabled && this.txtObjectType_Code.Text.Trim() == "BHYT")
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán! Không thể kê thêm thuốc được");
			}
			else
			{
				frm_KCB_THAMKHAM frm_KCB_THAMKHAM = new frm_KCB_THAMKHAM("KT-P,KSK-P");
				frm_KCB_THAMKHAM.ma_luotkham = this.txtPatient_Code.Text;
				frm_KCB_THAMKHAM.ShowDialog();
				if (!frm_KCB_THAMKHAM.m_blnCancel)
				{
					this.GetData();
				}
			}
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x003E7DBB File Offset: 0x003E5FBB
		private void ctxBienlai_Opening(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x003E7DBE File Offset: 0x003E5FBE
		private void cmdLoadLaiHoaDon_Click(object sender, EventArgs e)
		{
			this.LoadInvoiceInfo();
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x003E7DC8 File Offset: 0x003E5FC8
		private void cmdThanhToan_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x003E7DCB File Offset: 0x003E5FCB
		private void mnuLayhoadondo_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x003E7DD0 File Offset: 0x003E5FD0
		private void cmdupdatethongtinngay_Click(object sender, EventArgs e)
		{
			FrmUpdateNgaykham frmUpdateNgaykham = new FrmUpdateNgaykham(Utility.sDbnull(this.txtPatient_Code.Text.Trim()));
			frmUpdateNgaykham.ShowDialog();
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x003E7E00 File Offset: 0x003E6000
		private void mnucapnhapgia_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham != null)
			{
				this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteSingle<KcbLuotkham>();
				if (THU_VIEN_CHUNG.UpdatePtramBhyt(this.objLuotkham, -1) == ActionResult.Success)
				{
					this.GetData();
				}
			}
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x003E7E90 File Offset: 0x003E6090
		private void mnuTronggoi_Click(object sender, EventArgs e)
		{
			try
			{
				string name = ((ContextMenuStrip)((ToolStripMenuItem)sender).Owner).SourceControl.Name;
				if (this.mnuTronggoi.Tag.ToString() == "0")
				{
					if (name == this.grdThongTinChuaThanhToan.Name)
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdThongTinChuaThanhToan, "id_phieu_chitiet"), -1);
						int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdThongTinChuaThanhToan, "trangthai_thanhtoan", "0"), 0);
						int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdThongTinChuaThanhToan, "id_loaithanhtoan", "0"), 0);
						if (num2 > 0)
						{
							Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái trong gói/ngoài gói. Đề nghị bạn kiểm tra lại");
							return;
						}
						switch (num3)
						{
						case 1:
							new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrongGoi).EqualTo(1).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(num).And(KcbDangkyKcb.Columns.LaPhidichvukemtheo).IsNotEqualTo(1).Execute();
							break;
						case 2:
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
							break;
						case 3:
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
							break;
						case 5:
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
							break;
						case 9:
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
							break;
						case 11:
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
							break;
						case 12:
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
							break;
						}
						this.grdThongTinChuaThanhToan.CurrentRow.BeginEdit();
						this.grdThongTinChuaThanhToan.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrongGoi].Value = 1;
						this.grdThongTinChuaThanhToan.CurrentRow.EndEdit();
						this.grdThongTinChuaThanhToan.Refresh();
						this.ChangeMenu(this.grdThongTinChuaThanhToan.CurrentRow);
					}
				}
				else if (name == this.grdThongTinChuaThanhToan.Name)
				{
					long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdThongTinChuaThanhToan, "id_phieu_chitiet"), -1);
					int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdThongTinChuaThanhToan, "trangthai_thanhtoan", "0"), 0);
					int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdThongTinChuaThanhToan, "id_loaithanhtoan", "0"), 0);
					if (num2 > 0)
					{
						Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái trong gói/ngoài gói. Đề nghị bạn kiểm tra lại");
						return;
					}
					switch (num3)
					{
					case 1:
						new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrongGoi).EqualTo(0).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(num).And(KcbDangkyKcb.Columns.LaPhidichvukemtheo).IsNotEqualTo(1).Execute();
						break;
					case 2:
						new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
						break;
					case 3:
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(10).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
						break;
					case 5:
						new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
						break;
					case 9:
						new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
						break;
					case 11:
						new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
						break;
					case 12:
						new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
						break;
					}
					this.grdThongTinChuaThanhToan.CurrentRow.BeginEdit();
					this.grdThongTinChuaThanhToan.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrongGoi].Value = 0;
					this.grdThongTinChuaThanhToan.CurrentRow.EndEdit();
					this.grdThongTinChuaThanhToan.Refresh();
					this.ChangeMenu(this.grdThongTinChuaThanhToan.CurrentRow);
				}
				this.GetDataChiTiet();
			}
			catch (Exception ex)
			{
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x04003370 RID: 13168
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();

		// Token: 0x04003371 RID: 13169
		private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistance.txt");

		// Token: 0x04003372 RID: 13170
		private int Distance = 400;

		// Token: 0x04003373 RID: 13171
		private int HOADON_CAPPHAT_ID = -1;

		// Token: 0x04003374 RID: 13172
		private bool INPHIEU_CLICK = false;

		// Token: 0x04003375 RID: 13173
		private bool m_blnHasloaded;

		// Token: 0x04003376 RID: 13174
		private bool blnJustPayment;

		// Token: 0x04003377 RID: 13175
		private DataTable dtCapPhat;

		// Token: 0x04003378 RID: 13176
		private DataTable dtPatientPayment;

		// Token: 0x04003379 RID: 13177
		private DataTable m_dtChiPhiDaThanhToan = new DataTable();

		// Token: 0x0400337A RID: 13178
		private DataTable m_dtChiPhiThanhtoan;

		// Token: 0x0400337B RID: 13179
		private string Args = "ALL";

		// Token: 0x0400337C RID: 13180
		private string kieukham = "ALL";

		// Token: 0x0400337D RID: 13181
		private DataTable m_dtDataTimKiem = new DataTable();

		// Token: 0x0400337E RID: 13182
		private DataTable m_dtPayment;

		// Token: 0x0400337F RID: 13183
		private DataTable m_dtPhieuChi = new DataTable();

		// Token: 0x04003380 RID: 13184
		private DataTable m_dtReportPhieuThu;

		// Token: 0x04003381 RID: 13185
		private KcbLuotkham objLuotkham;

		// Token: 0x04003382 RID: 13186
		private KcbDanhsachBenhnhan objBenhnhan;

		// Token: 0x04003383 RID: 13187
		private string sFileName = "RedInvoicePrinterConfig.txt";

		// Token: 0x04003384 RID: 13188
		private int v_Payment_ID = -1;

		// Token: 0x04003385 RID: 13189
		private Logger log;

		// Token: 0x04003386 RID: 13190
		private KcbPhieuDct objPhieuDct;

		// Token: 0x04003387 RID: 13191
		private decimal _chuathanhtoan = 0m;

		// Token: 0x04003388 RID: 13192
		private string PathXml = "";

		// Token: 0x04003389 RID: 13193
		private bool hasLoadedRedInvoice = false;

		// Token: 0x0400338A RID: 13194
		public decimal TongtienCk = 0m;

		// Token: 0x0400338B RID: 13195
		public decimal TongtienCkHoadon = 0m;

		// Token: 0x0400338C RID: 13196
		public decimal TongtienCkChitiet = 0m;

		// Token: 0x0400338D RID: 13197
		public string MaLdoCk = "";

		// Token: 0x0400338E RID: 13198
		private string ma_lydohuy = "";

		// Token: 0x0400338F RID: 13199
		private string lydo_huy = "";

		// Token: 0x04003390 RID: 13200
		private KCB_BHYT kcbBhyt = new KCB_BHYT();

		// Token: 0x04003391 RID: 13201
		private DataTable dt_ICD = new DataTable();

		// Token: 0x04003392 RID: 13202
		private DataTable dt_ICD_PHU = new DataTable();

		// Token: 0x04003393 RID: 13203
		private KcbDangkyKcb objkcbdangky = new KcbDangkyKcb();

		// Token: 0x04003394 RID: 13204
		private KcbChandoanKetluan _KcbChandoanKetluan = new KcbChandoanKetluan();
	}
}
