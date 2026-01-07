using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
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
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UCs.Noitru;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.Dungchung;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.Forms.THANHTOAN;
using VNS.HIS.UI.HOADONDO;
using VNS.HIS.UI.NGOAITRU;
using VNS.HIS.UI.NOITRU;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000121 RID: 289
	public partial class frm_THANHTOAN_NOITRU : Form
	{
		// Token: 0x06001E5B RID: 7771 RVA: 0x003B87BC File Offset: 0x003B69BC
		public frm_THANHTOAN_NOITRU(string Args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.Args = Args;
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
			this.cmdCauHinh.Visible = globalVariables.IsAdmin;
			this.LoadLaserPrinters();
			this.CauHinh();
			this.log = LogManager.GetLogger(base.Name);
			this.getColorMessage = this.lblMessage.BackColor;
			this.InitEvents();
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x003B8A18 File Offset: 0x003B6C18
		private void InitEvents()
		{
			base.Load += this.frm_THANHTOAN_NOITRU_Load;
			base.FormClosing += this.frm_THANHTOAN_NOITRU_FormClosing;
			base.KeyDown += this.frm_THANHTOAN_NOITRU_KeyDown;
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
			this.cmdInphoiBHYT.Click += this.cmdInphoiBHYT_Click_2;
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
			this.mnuUpdatePrice.Click += this.mnuUpdatePrice_Click;
			this.tabThongTinCanThanhToan.SelectedTabChanged += this.tabThongTinCanThanhToan_SelectedTabChanged;
			this.mnuHuyChietkhau.Click += this.mnuHuyChietkhau_Click;
			this.cmdKhaibaoHoadondo.Click += this.cmdKhaibaoHoadondo_Click;
			this.cmdSaveICD.Click += this.cmdSaveICD_Click;
			this.optAll.CheckedChanged += this.optAll_CheckedChanged;
			this.optNoitru.CheckedChanged += this.optAll_CheckedChanged;
			this.optNgoaitru.CheckedChanged += this.optAll_CheckedChanged;
			this.cmdCalculator.Click += this.cmdCalculator_Click;
			this.cmdHoanung.Click += this.cmdHoanung_Click;
			this.txtPttt._OnShowData += this.txtPttt__OnShowData;
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x003B91D8 File Offset: 0x003B73D8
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

		// Token: 0x06001E5E RID: 7774 RVA: 0x003B923C File Offset: 0x003B743C
		private void cmdHoanung_Click(object sender, EventArgs e)
		{
			this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
			if (this.cmdHoanung.Tag.ToString() == "0")
			{
				if (this.objLuotkham.TrangthaiNoitru <= 3)
				{
					Utility.ShowMsg("Bệnh nhân chưa được xác nhận chuyển thanh toán nội trú nên bạn không được phép hoàn ứng");
				}
				else
				{
					SPs.NoitruHoanung(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan), new DateTime?(this.dtPaymentDate.Value), new int?((int)globalVariables.gv_intIDNhanvien), globalVariables.UserName, new int?(Utility.Int32Dbnull(this.objLuotkham.IdKhoanoitru, -1)), new long?(Utility.Int64Dbnull(this.objLuotkham.IdRavien, -1)), new int?(Utility.Int32Dbnull(this.objLuotkham.IdBuong, -1)), new int?(Utility.Int32Dbnull(this.objLuotkham.IdGiuong, -1)), new byte?(1)).Execute();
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
				SPs.NoitruHuyhoanung(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan), new byte?(1)).Execute();
				this.cmdHoanung.Tag = "0";
				this.cmdHoanung.Text = "Hoàn ứng";
			}
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x003B9420 File Offset: 0x003B7620
		private void cmdCalculator_Click(object sender, EventArgs e)
		{
			Utility.OpenProcess("Calc");
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x003B9430 File Offset: 0x003B7630
		private void optAll_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				string rowFilter = "1=1";
				PropertyLib._ThanhtoanProperties.CachhienthidulieuNoitru = 0;
				if (this.optNoitru.Checked)
				{
					PropertyLib._ThanhtoanProperties.CachhienthidulieuNoitru = 1;
					rowFilter = "noi_tru=1";
				}
				if (this.optNgoaitru.Checked)
				{
					PropertyLib._ThanhtoanProperties.CachhienthidulieuNoitru = 2;
					rowFilter = "noi_tru=0";
				}
				this.m_dtChiPhiThanhtoan.DefaultView.RowFilter = rowFilter;
				this.m_dtChiPhiThanhtoan.AcceptChanges();
				PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x003B94E0 File Offset: 0x003B76E0
		private void cmdSaveICD_Click(object sender, EventArgs e)
		{
			if (this.isValidICD())
			{
				this._THANHTOAN.UpdateIcd10(this.objLuotkham, Utility.DoTrim(this.txtICD.MyCode), Utility.DoTrim(this.txtICD.MyText));
			}
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x003B952C File Offset: 0x003B772C
		private bool isValidICD()
		{
			if (Utility.DoTrim(this.txtICD.MyCode) == "-1")
			{
				Utility.ShowMsg("Bạn cần nhập mã bệnh chính theo chuẩn ICD 10 trước khi lưu");
				this.txtICD.Focus();
			}
			if (globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + "='" + Utility.DoTrim(this.txtICD.MyCode) + "'").Length <= 0)
			{
				Utility.ShowMsg("Mã bệnh chính bạn nhập không tồn tại trong hệ thống của chúng tôi\nBạn có thể kiểm tra danh mục ICD 10 và thêm mã này vào.\nMời bạn nhấn OK để chọn mã bệnh từ danh mục");
			}
			return true;
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x003B95C0 File Offset: 0x003B77C0
		private void cmdKhaibaoHoadondo_Click(object sender, EventArgs e)
		{
			frm_List_RedInvoice frm_List_RedInvoice = new frm_List_RedInvoice();
			frm_List_RedInvoice.ShowDialog();
			this.LoadInvoiceInfo();
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x003B95E4 File Offset: 0x003B77E4
		private void cmdPrintProperties_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._MayInProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x003B960C File Offset: 0x003B780C
		private void chkPreviewInBienlai_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInBienlai = this.chkPreviewInBienlai.Checked;
			}
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x003B963C File Offset: 0x003B783C
		private void grdThongTinChuaThanhToan_EditingCell(object sender, EditingCellEventArgs e)
		{
			if (this.grdThongTinChuaThanhToan.CurrentColumn != null)
			{
				this.grdThongTinChuaThanhToan.CurrentColumn.InputMask = "";
			}
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x003B9674 File Offset: 0x003B7874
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

		// Token: 0x06001E68 RID: 7784 RVA: 0x003B9B6C File Offset: 0x003B7D6C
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
							if (Utility.Int32Dbnull(hoadonLog.TrangThai) <= 0)
							{
								Utility.ShowMsg(string.Format("Seri đã được in cho bệnh nhân mã {0}. Mời bạn kiểm tra và chọn seri khác. Chú ý: Nếu bạn vẫn muốn in serie này thì cần tìm thanh toán của bệnh nhân ID: {1}- Mã: {2} để hủy serie đó", hoadonLog.MaLuotkham, this.objLuotkham.IdBenhnhan.ToString(), this.objLuotkham.MaLuotkham));
								this.txtSerie.Focus();
								return false;
							}
							if (Utility.AcceptQuestion(string.Format("Số seri {0} đã được hủy. Bạn có chắc chắn muốn sử dụng lại serie này cho thanh toán đang chọn ?", this.txtSerie.Text), "Xác nhận", true))
							{
								IdHdonLog = hoadonLog.IdHdonLog;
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

		// Token: 0x06001E69 RID: 7785 RVA: 0x003B9EBC File Offset: 0x003B80BC
		private void grdThongTinChuaThanhToan_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			this.SetSumTotalProperties();
			this.ModifyCommand();
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x003B9ED0 File Offset: 0x003B80D0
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

		// Token: 0x06001E6B RID: 7787 RVA: 0x003B9FAC File Offset: 0x003B81AC
		private void mnuUpdatePrice_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham != null)
			{
				this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteSingle<KcbLuotkham>();
				if (THU_VIEN_CHUNG.UpdatePtramBhyt(this.objLuotkham, -1) == ActionResult.Success)
				{
					this.getData();
				}
			}
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x003BA03C File Offset: 0x003B823C
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.isValidGrid(this.grdList) && e.KeyCode == Keys.Return)
			{
				this.getData();
			}
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x003BA075 File Offset: 0x003B8275
		private void tabThongTinCanThanhToan_SelectedTabChanged(object sender, TabEventArgs e)
		{
			this.tabThongTinThanhToan.Height = ((this.tabThongTinCanThanhToan.SelectedTab == this.TabpageCauhinh) ? 0 : 168);
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x003BA0A0 File Offset: 0x003B82A0
		private void cmdInphieuDCT_Click(object sender, EventArgs e)
		{
			this.InPhieuDCT();
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x003BA0AC File Offset: 0x003B82AC
		private void cmdInBienlaiTonghop_Click(object sender, EventArgs e)
		{
			int payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(true, payment_ID, this.objLuotkham);
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x003BA0EC File Offset: 0x003B82EC
		private void cmdInBienlai_Click(object sender, EventArgs e)
		{
			int payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, payment_ID, this.objLuotkham);
			this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x003BA140 File Offset: 0x003B8340
		private void chkHienthichuathanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded && this.m_dtChiPhiThanhtoan != null && this.m_dtChiPhiThanhtoan.Columns.Count > 0 && this.m_dtChiPhiThanhtoan.Rows.Count > 0)
			{
				this.m_dtChiPhiThanhtoan.DefaultView.RowFilter = "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : "");
			}
			PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan = this.chkHienthiDichvusaukhinhannutthanhtoan.Checked;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x003BA1D9 File Offset: 0x003B83D9
		private void cmdSaveforNext_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x003BA1F4 File Offset: 0x003B83F4
		private void cbomayinphoiBHYT_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInBienlai = this.cbomayinphoiBHYT.Text;
			}
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x003BA224 File Offset: 0x003B8424
		private void cbomayinhoadon_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInHoadon = this.cbomayinhoadon.Text;
			}
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x003BA254 File Offset: 0x003B8454
		private void chkViewtruockhihuythanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan = this.chkViewtruockhihuythanhtoan.Checked;
			}
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x003BA284 File Offset: 0x003B8484
		private void chkTudonginhoadonsauthanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan = this.chkTudonginhoadonsauthanhtoan.Checked;
			}
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x003BA2B4 File Offset: 0x003B84B4
		private void chkPreviewInphoiBHYT_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInPhoiBHYT = this.chkPreviewInphoiBHYT.Checked;
			}
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x003BA2E4 File Offset: 0x003B84E4
		private void chkPreviewHoadon_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInHoadon = this.chkPreviewHoadon.Checked;
			}
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x003BA314 File Offset: 0x003B8514
		private void chkHoixacnhanthanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan = this.chkHoixacnhanthanhtoan.Checked;
			}
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x003BA344 File Offset: 0x003B8544
		private void chkHoixacnhanhuythanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan = this.chkHoixacnhanhuythanhtoan.Checked;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06001E7B RID: 7803 RVA: 0x003BA374 File Offset: 0x003B8574
		// (set) Token: 0x06001E7C RID: 7804 RVA: 0x003BA38C File Offset: 0x003B858C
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x003BA3A0 File Offset: 0x003B85A0
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x003BA396 File Offset: 0x003B8596
		private GridEXRow gridExRow { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x003BA3B8 File Offset: 0x003B85B8
		// (set) Token: 0x06001E80 RID: 7808 RVA: 0x003BA3CF File Offset: 0x003B85CF
		private Color getColorMessage { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x003BA3D8 File Offset: 0x003B85D8
		// (set) Token: 0x06001E82 RID: 7810 RVA: 0x003BA3EF File Offset: 0x003B85EF
		private string Maluotkham { get; set; }

		// Token: 0x06001E83 RID: 7811 RVA: 0x003BA3F8 File Offset: 0x003B85F8
		private void CauHinh()
		{
			try
			{
				this.dtPaymentDate.Enabled = Utility.Coquyen("quyen_suangay_thanhtoan");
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
				this.chkLayHoadon.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.pnlSeri.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.tabpageHoaDon.TabVisible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.cmdHoanung.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_TUDONGHOANUNG_KHITHANHTOANNOITRU", "0", false) == "0");
				this.grdList.Height = ((PropertyLib._ThanhtoanProperties.ChieucaohienthiLuoidanhsachBNthanhtoan <= 0) ? 0 : PropertyLib._ThanhtoanProperties.ChieucaohienthiLuoidanhsachBNthanhtoan);
				this.grdPayment.RootTable.Columns[KcbThanhtoan.Columns.Serie].Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.uiStatusBar1.Visible = !PropertyLib._ThanhtoanProperties.HideStatusBar;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1")
				{
					this.LoadInvoiceInfo();
				}
				bool visible = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1";
				this.serperator1.Visible = (this.serperator2.Visible = (this.mnuHuyHoaDon.Visible = (this.mnuInLaiBienLai.Visible = (this.mnuLayhoadondo.Visible = (this.mnuSuaSoBienLai.Visible = visible)))));
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_HIENTHIPHANTICHGIA_TRENLUOI", "0", false);
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_KHONG_PHUTHU"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BN_KHONG_PHUTHU"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BHYT"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_PHUTHU"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BN"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["bnhan_chitra"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["phu_thu"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns["bhyt_chitra"].Visible = (a == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.KieuChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinChuaThanhToan.RootTable.Columns["CHON"].Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHOPHEP_CHONCHITIET_THANHTOAN", "0", false) == "1");
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.BnhanChitra].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.BhytChitra].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BN"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BHYT"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_BN_KHONG_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_KHONG_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.PhuThu].Visible = PropertyLib._ThanhtoanProperties.Hienthiphuthu;
				this.grdThongTinChuaThanhToan.RootTable.Columns["TT_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.KieuChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.BnhanChitra].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.BhytChitra].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_BN"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_BHYT"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_BN_KHONG_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_KHONG_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
				this.grdThongTinDaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.PhuThu].Visible = PropertyLib._ThanhtoanProperties.Hienthiphuthu;
				this.grdThongTinDaThanhToan.RootTable.Columns["TT_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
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

		// Token: 0x06001E84 RID: 7812 RVA: 0x003BADB4 File Offset: 0x003B8FB4
		private void LoadLaserPrinters()
		{
			try
			{
				this.cbomayinphoiBHYT.Items.Clear();
				this.cbomayinhoadon.Items.Clear();
				for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
				{
					string item = PrinterSettings.InstalledPrinters[i];
					this.cbomayinphoiBHYT.Items.Add(item);
					this.cbomayinhoadon.Items.Add(item);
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

		// Token: 0x06001E85 RID: 7813 RVA: 0x003BAE98 File Offset: 0x003B9098
		private void SetProperties()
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
				this.log.Trace("Loi: " + ex.Message);
			}
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x003BB0B4 File Offset: 0x003B92B4
		private void ModifyCommand()
		{
			try
			{
				this.cmdHoanung.Enabled = (this.ucTamung1.grdTamung.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdChuyenDT.Enabled = (Utility.isValidGrid(this.grdList) && this.objLuotkham != null);
				this.cmdHuyThanhToan.Enabled = (Utility.isValidGrid(this.grdList) && Utility.isValidGrid(this.grdPayment) && this.objLuotkham != null);
				this.cmdThanhToan.Enabled = (Utility.isValidGrid(this.grdList) && this.grdThongTinChuaThanhToan.GetCheckedRows().Length > 0 && this.objLuotkham != null && Utility.Byte2Bool(this.objLuotkham.TthaiThopNoitru) && this.objLuotkham.TrangthaiNoitru == 4);
				this.cmdTraLaiTien.Enabled = (Utility.isValidGrid(this.grdList) && this.grdThongTinDaThanhToan.GetCheckedRows().Length > 0 && this.objLuotkham != null);
				this.cmdInPhieuChi.Enabled = (Utility.isValidGrid(this.grdList) && this.grdPhieuChi.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdInhoadon.Enabled = (Utility.isValidGrid(this.grdList) && Utility.isValidGrid(this.grdPayment) && this.objLuotkham != null);
				this.cmdInBienlai.Visible = (Utility.isValidGrid(this.grdList) && Utility.isValidGrid(this.grdPayment) && this.objLuotkham != null);
				this.pnlBHYT.Visible = (Utility.isValidGrid(this.grdList) && this.objLuotkham.MaDoituongKcb == "BHYT" && this.objLuotkham != null);
				this.cmdInphoiBHYT.Visible = (Utility.isValidGrid(this.grdList) && this.Chuathanhtoan <= 0m && Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text) <= 0m && this.objLuotkham.MaDoituongKcb == "BHYT" && this.grdPayment.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdInphieuDCT.Visible = (Utility.isValidGrid(this.grdList) && this.objLuotkham.MaDoituongKcb == "BHYT" && this.grdPayment.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdInBienlaiTonghop.Visible = (Utility.isValidGrid(this.grdList) && Utility.isValidGrid(this.grdPayment) && this.grdPayment.GetDataRows().Length > 1 && this.objLuotkham != null);
			}
			catch (Exception arg)
			{
				this.log.Trace("Loi: " + arg);
			}
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x003BB418 File Offset: 0x003B9618
		private void txtEventTongTien_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x003BB424 File Offset: 0x003B9624
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x003BB440 File Offset: 0x003B9640
		private void chkCreateDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkCreateDate.Checked);
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x003BB474 File Offset: 0x003B9674
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TimKiemBenhNhan();
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x003BB480 File Offset: 0x003B9680
		private void FilterThanhToan()
		{
			try
			{
				string rowFilter = "1=1";
				this.m_dtDataTimKiem.DefaultView.RowFilter = rowFilter;
				this.m_dtDataTimKiem.AcceptChanges();
			}
			catch (Exception)
			{
				Utility.ShowMsgBox("Lỗi trong quá trình Defaultview");
			}
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x003BB4D8 File Offset: 0x003B96D8
		private void TimKiemBenhNhan()
		{
			try
			{
				string kieuTimKiem = "DANGKY";
				this.m_dtDataTimKiem = this._THANHTOAN.LayDsachBenhnhanThanhtoan(-1, Utility.sDbnull(this.txtMaLanKham.Text), Utility.sDbnull(this.txtTenBenhNhan.Text), this.chkCreateDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900"), this.chkCreateDate.Checked ? this.dtToDate.Value : globalVariables.SysDate, Utility.sDbnull(this.cboObjectType_ID.SelectedValue), -1, new byte?(1), kieuTimKiem, globalVariables.MA_KHOA_THIEN, this.Args);
				Utility.AddColumToDataTable(ref this.m_dtDataTimKiem, "CHON", typeof(int));
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtDataTimKiem, true, true, "1=1", "");
				this.ClearControl();
				this.objLuotkham = null;
				this.mnuUpdatePrice.Enabled = (this.objLuotkham != null);
				this.grdList.MoveFirst();
				this.UpdateGroup();
				Utility.GonewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, this.txtPatient_Code.Text);
				this.ModifyCommand();
			}
			catch
			{
			}
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x003BB644 File Offset: 0x003B9844
		private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "CHONBN")
			{
				this.getData();
			}
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x003BB6B8 File Offset: 0x003B98B8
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

		// Token: 0x06001E8F RID: 7823 RVA: 0x003BB808 File Offset: 0x003B9A08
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

		// Token: 0x06001E90 RID: 7824 RVA: 0x003BB934 File Offset: 0x003B9B34
		private void getData()
		{
			try
			{
				this.ClearControl();
				this.txtPatient_Code.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
				this.txtPatient_ID.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
				this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
				this.mnuUpdatePrice.Enabled = (this.objLuotkham != null);
				DataTable dataTable = this._THANHTOAN.LaythongtinBenhnhan(this.txtPatient_Code.Text, new int?(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)));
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
							", ",
							Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.GioiTinh], ""),
							", ",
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
								if (Utility.Int32Dbnull(dataRow[KcbLuotkham.Columns.DungTuyen], 0) == 1)
								{
									this.txtDTTT.Text = "Đúng tuyến";
								}
								else
								{
									this.txtDTTT.Text = "Trái tuyến";
								}
								this.txtDTTT.Visible = true;
								this.dtpBHYTFfromDate.Value = Convert.ToDateTime(dataRow[KcbLuotkham.Columns.NgaybatdauBhyt]);
								this.dtpBHYTToDate.Value = Convert.ToDateTime(dataRow[KcbLuotkham.Columns.NgayketthucBhyt]);
							}
						}
						this.cmdCapnhatngayBHYT.Visible = (Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaDoituongKcb], "DV") == "BHYT" && Utility.Coquyen("quyen_suathongtintheBHYT_khithanhtoan"));
						this.txtICD.ReadOnly = !Utility.Coquyen("quyen_nhapICD_khithanhtoan");
						this.cmdSaveICD.Visible = Utility.Coquyen("quyen_nhapICD_khithanhtoan");
						this.txtObjectType_Code.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaDoituongKcb], "");
						this.txtPtramBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.PtramBhytGoc], "0") + " %";
						this.txtICD.SetCode(Utility.sDbnull(dataRow[KcbLuotkham.Columns.MabenhChinh], ""));
						this.txtDiaChi.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiaChi], "");
						this.txtDiachiBHYT.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiachiBhyt], "");
						this.toolTip1.SetToolTip(this.lblBHYT, Utility.DoTrim(this.txtDiachiBHYT.Text));
						this.ucTamung1.ChangePatients(this.objLuotkham, string.Empty);
						this.ModifyHoanUngButtons();
						this.KiemTraDaInPhoiBhyt();
						this.GetDataChiTiet();
						this.LaydanhsachLichsuthanhtoan_phieuchi();
					}
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
			}
			finally
			{
				this.getThongtincanhbao(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1));
				this.ModifyCommand();
				if (PropertyLib._ThanhtoanProperties.AutoTab)
				{
					this.tabThongTinCanThanhToan.SelectedIndex = 0;
				}
			}
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x003BBEC4 File Offset: 0x003BA0C4
		private void ModifyHoanUngButtons()
		{
			NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(NoitruTamung.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruTamung.Columns.KieuTamung).IsEqualTo(1).And(NoitruTamung.Columns.Noitru).IsEqualTo(1).ExecuteSingle<NoitruTamung>();
			this.cmdHoanung.Text = ((noitruTamung == null) ? "Hoàn ứng" : "Hủy hoàn ứng");
			this.cmdHoanung.Tag = ((noitruTamung == null) ? "0" : "1");
			this.cmdHoanung.Enabled = (this.ucTamung1.grdTamung.GetDataRows().Length > 0);
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x003BBFA4 File Offset: 0x003BA1A4
		private void KiemTraDaInPhoiBhyt()
		{
			SqlQuery sqlQuery = new Select().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtPatient_Code.Text)).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).And(KcbPhieuDct.Columns.LoaiThanhtoan).IsEqualTo(Utility.Int32Dbnull(KieuThanhToan.NgoaiTru));
			if (sqlQuery.GetRecordCount() > 0)
			{
				this.pnlSuangayinphoi.Visible = true;
				KcbPhieuDct kcbPhieuDct = sqlQuery.ExecuteSingle<KcbPhieuDct>();
				if (kcbPhieuDct != null)
				{
					this.dtNgayInPhoi.Value = Convert.ToDateTime(kcbPhieuDct.NgayTao);
					this.cmdHuyInPhoiBHYT.Enabled = true;
					this.cmdCapnhatngayinphoiBHYT.Enabled = true;
					this.lblMessage.Visible = true;
					this.lblMessage.BackColor = this.getColorMessage;
					Utility.SetMsg(this.lblMessage, string.Format("Đã in phôi bởi {0}, vào lúc: {1}", kcbPhieuDct.NguoiTao, kcbPhieuDct.NgayTao), false);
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
					Utility.SetMsg(this.lblMessage, string.Format("", new object[0]), true);
					this.lblMessage.Visible = false;
				}
			}
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x003BC198 File Offset: 0x003BA398
		private void GetDataChiTiet()
		{
			try
			{
				this.m_dtChiPhiThanhtoan = this._THANHTOAN.NoitruKcbThanhtoanLaythongtindvuChuathanhtoan(this.txtPatient_Code.Text, Utility.Int32Dbnull(this.txtPatient_ID.Text), 1, globalVariables.MA_KHOA_THIEN, Utility.sDbnull(this.txtObjectType_Code.Text));
				this.LayDSChiPhiThanhToan();
				this.m_dtChiPhiThanhtoan.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdThongTinChuaThanhToan, this.m_dtChiPhiThanhtoan, false, true, "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : ""), "");
				this.GetChiPhiDaThanhToan();
				this.UpdateTuCheckKhiChuaThanhToan();
				this.SetSumTotalProperties();
			}
			catch (Exception arg)
			{
				this.log.Trace("Loi: " + arg);
			}
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x003BC714 File Offset: 0x003BA914
		private void LayDSChiPhiThanhToan()
		{
			try
			{
				var dataSource = (from q in this.m_dtChiPhiThanhtoan.AsEnumerable()
				where q["trangthai_huy"].ToString() == "0"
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
					if (num > 0)
					{
						gridEXRow.IsChecked = true;
					}
					else
					{
						gridEXRow.IsChecked = false;
					}
					gridEXRow.EndEdit();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy danh sách chi phí thanh toán");
			}
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x003BC878 File Offset: 0x003BAA78
		private void GetChiPhiDaThanhToan()
		{
			this.m_dtChiPhiDaThanhToan = this._THANHTOAN.LayThongtinDaThanhtoan(this.txtPatient_Code.Text, Utility.Int32Dbnull(this.txtPatient_ID.Text), 1);
			Utility.SetDataSourceForDataGridEx(this.grdThongTinDaThanhToan, this.m_dtChiPhiDaThanhToan, false, true, "1=1", "");
			if (this.m_dtChiPhiDaThanhToan.Rows.Count > 0)
			{
				this.dtPaymentDate.Enabled = false;
				this.dtPaymentDate.Value = Convert.ToDateTime(this.m_dtChiPhiDaThanhToan.Rows[0]["ngay_thanhtoan"].ToString());
			}
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x003BC92C File Offset: 0x003BAB2C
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
			catch (Exception)
			{
			}
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x003BC9E8 File Offset: 0x003BABE8
		private void SetSumTotalProperties()
		{
			try
			{
				if (this.objLuotkham == null)
				{
					this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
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
				this.Chuathanhtoan = 0m;
				decimal num6 = 0m;
				decimal num7 = 0m;
				foreach (object obj in this.m_dtChiPhiThanhtoan.DefaultView)
				{
					DataRowView dataRowView = (DataRowView)obj;
					if (Utility.Int32Dbnull(dataRowView["tinh_chiphi"], 0) == 1)
					{
						if (Utility.Int32Dbnull(dataRowView["tu_tuc"], 0) == 0)
						{
							num2 += Utility.DecimaltoDbnull(dataRowView["TT_BN_KHONG_TUTUC"], 0);
						}
						if (Utility.Int32Dbnull(dataRowView["trangthai_huy"], 0) == 0)
						{
							num3 += Utility.DecimaltoDbnull(dataRowView["TT"], 0);
							d += Utility.DecimaltoDbnull(dataRowView[KcbThanhtoanChitiet.Columns.TienChietkhau], 0);
							d2 += Utility.DecimaltoDbnull(dataRowView["TT_KHONG_PHUTHU"], 0);
							num4 += Utility.DecimaltoDbnull(dataRowView["TT_BHYT"], 0);
							num5 += Utility.DecimaltoDbnull(dataRowView["TT_BN"], 0);
							d3 += Utility.DecimaltoDbnull(dataRowView["TT_BN"], 0);
						}
						if (Utility.Int32Dbnull(dataRowView["trangthai_thanhtoan"], 0) == 0)
						{
							this.Chuathanhtoan += Utility.DecimaltoDbnull(dataRowView["TT_BN"], 0);
						}
						num6 += Utility.DecimaltoDbnull(dataRowView["TT_PHUTHU"], 0);
						if (Utility.Int32Dbnull(dataRowView["tu_tuc"], 0) == 1)
						{
							num7 += Utility.DecimaltoDbnull(dataRowView["TT_TUTUC"], 0);
						}
					}
				}
				this.txtTongChiPhi.Text = Utility.sDbnull(num3);
				d2 -= num7;
				this.txtTongtienDCT.Text = ((this.objLuotkham.MaDoituongKcb == "DV") ? "0" : Utility.sDbnull(num4 + num2));
				this.txtPhuThu.Text = Utility.sDbnull(num6);
				this.txtTuTuc.Text = Utility.sDbnull(num7);
				this.txtBHCT.Text = Utility.sDbnull(num4, "0");
				decimal num8 = num2;
				this.txtBNCT.Text = Utility.sDbnull(num8);
				decimal num9 = num8 + Utility.DecimaltoDbnull(this.txtTuTuc.Text, 0) + Utility.DecimaltoDbnull(this.txtPhuThu.Text);
				this.txtBNPhaiTra.Text = Utility.sDbnull(num5);
				this.TinhToanSoTienPhaithu();
				decimal num10 = 0m;
				if (this.ucTamung1.m_dtTamung != null)
				{
					num10 = Utility.DecimaltoDbnull(this.ucTamung1.m_dtTamung.Compute("SUM(so_tien)", "1=1"), 0);
					if (Math.Abs(num10) != 0m)
					{
						decimal num11 = this.Chuathanhtoan - num10;
						if (this.cmdHoanung.Tag.ToString() == "1")
						{
							num11 = 0m;
						}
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
				if (num10 == 0m)
				{
					this.lblThuathieu.Text = "BN Nộp tiền";
					this.txtThuathieu.Text = this.txtSoTienCanNop.Text;
				}
				this.ModifyCommand();
			}
			catch
			{
			}
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x003BD21C File Offset: 0x003BB41C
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
			catch (Exception)
			{
			}
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x003BD338 File Offset: 0x003BB538
		private GridEXColumn getGridExColumn(GridEX gridEx, string colName)
		{
			return gridEx.RootTable.Columns[colName];
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x003BD35B File Offset: 0x003BB55B
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x003BD368 File Offset: 0x003BB568
		private void frm_THANHTOAN_NOITRU_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.txtPttt.Init();
			this.SetProperties();
			this.LoadPrinter();
			this.AutocompleteICD();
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
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x003BD478 File Offset: 0x003BB678
		private void AutocompleteICD()
		{
			try
			{
				if (globalVariables.gv_dtDmucBenh != null)
				{
					if (!globalVariables.gv_dtDmucBenh.Columns.Contains("ShortCut"))
					{
						globalVariables.gv_dtDmucBenh.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in globalVariables.gv_dtDmucBenh.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucBenh.Columns.TenBenh].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucBenh.Columns.TenBenh].ToString().Trim());
						string text2 = dataRow[DmucBenh.Columns.MaBenh].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in globalVariables.gv_dtDmucBenh.AsEnumerable()
				select string.Concat(new string[]
				{
					Utility.sDbnull(p[DmucBenh.Columns.IdBenh]),
					"#",
					Utility.sDbnull(p[DmucBenh.Columns.MaBenh]),
					"@",
					Utility.sDbnull(p[DmucBenh.Columns.TenBenh]),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtICD.AutoCompleteList = autoCompleteList;
				this.txtICD.TextAlign = HorizontalAlignment.Center;
				this.txtICD.CaseSensitive = false;
				this.txtICD.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x003BD744 File Offset: 0x003BB944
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

		// Token: 0x06001E9E RID: 7838 RVA: 0x003BD8DC File Offset: 0x003BBADC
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
							this.txtMauHD.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.MauHoadon].Value, "");
							this.txtKiHieu.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.KiHieu].Value, "");
							this.txtSerieDau.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value, "");
							this.txtSerieCuoi.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieCuoi].Value, "");
							int num = Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieHientai].Value, 0);
							this.txtSerie.Text = Utility.sDbnull((num <= 0) ? Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value, 0) : (num + 1));
							this.txtSerie.MaxLength = Utility.DoTrim(this.txtSerieCuoi.Text).Length;
							this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieDau].Value).Length, '0');
							this.txtMaQuyen.Text = Utility.sDbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.MaQuyen].Value, "");
							this.HOADON_CAPPHAT_ID = Utility.Int32Dbnull(this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.IdCapphat].Value, 0);
						}
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin mẫu hóa đơn trên lưới.");
			}
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x003BDB90 File Offset: 0x003BBD90
		private void InitData()
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.LaydanhsachDoituongKcb();
				this.m_blnHasloaded = true;
				DataBinding.BindDataCombobox(this.cboObjectType_ID, dataTable, DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Đối tượng---", false);
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x003BDBFC File Offset: 0x003BBDFC
		private void cmdThanhToan_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdThanhToan, false);
				if (!this.blnJustPayment)
				{
					this.blnJustPayment = true;
					if (this.IsValidata())
					{
						this.PayCheckDate(this.dtInput_Date.Value);
						this.PerformAction();
						this.blnJustPayment = false;
					}
				}
			}
			catch
			{
				this.blnJustPayment = false;
			}
			finally
			{
				Utility.EnableButton(this.cmdThanhToan, true);
				this.ModifyCommand();
				this.blnJustPayment = false;
			}
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x003BDCA8 File Offset: 0x003BBEA8
		private void PayCheckDate(DateTime InputDate)
		{
			frm_ChonngayThanhtoan frm_ChonngayThanhtoan = new frm_ChonngayThanhtoan();
			frm_ChonngayThanhtoan.pdt_InputDate = this.dtInput_Date.Value;
			frm_ChonngayThanhtoan.ShowDialog();
			if (frm_ChonngayThanhtoan.b_Cancel)
			{
				this.dtPaymentDate.Value = frm_ChonngayThanhtoan.pdt_InputDate;
			}
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x003BDCF8 File Offset: 0x003BBEF8
		private void LaydanhsachLichsuthanhtoan_phieuchi()
		{
			try
			{
				this.m_dtPayment = null;
				this.m_dtPhieuChi = null;
				this.m_dtPayment = this._THANHTOAN.LaythongtinCacLanthanhtoan(Utility.sDbnull(this.txtPatient_Code.Text, ""), new int?(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)), new int?(1), new byte?(1), 0, globalVariables.MA_KHOA_THIEN);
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

		// Token: 0x06001EA3 RID: 7843 RVA: 0x003BDEDC File Offset: 0x003BC0DC
		private void PerformAction()
		{
			try
			{
				this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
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
						this.TongtienCK_chitiet = Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
						if (this.chkChietkhauthem.Checked || this.TongtienCK_chitiet > 0m)
						{
							frm_ChietkhauTrenHoadon frm_ChietkhauTrenHoadon = new frm_ChietkhauTrenHoadon();
							frm_ChietkhauTrenHoadon.TongCKChitiet = Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
							frm_ChietkhauTrenHoadon.TongtienBN = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text) + Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
							frm_ChietkhauTrenHoadon.ShowDialog();
							if (!frm_ChietkhauTrenHoadon.m_blnCancel)
							{
								this.TongtienCk = frm_ChietkhauTrenHoadon.TongtienCK;
								this.TongtienCK_Hoadon = frm_ChietkhauTrenHoadon.TongCKHoadon;
								this.ma_ldoCk = frm_ChietkhauTrenHoadon.ma_ldoCk;
							}
							else
							{
								if (this.TongtienCK_chitiet > 0m)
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
								this.txtPatient_Code.Focus();
								this.txtPatient_Code.SelectAll();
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
									this.grdHoaDonCapPhat.CurrentRow.BeginEdit();
									this.grdHoaDonCapPhat.CurrentRow.Cells[HoadonCapphat.Columns.SerieHientai].Value = Utility.sDbnull(this.txtSerie.Text);
									this.grdHoaDonCapPhat.CurrentRow.EndEdit();
									this.txtSerie.Text = Utility.sDbnull(Utility.Int32Dbnull(this.txtSerie.Text) + 1);
									this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.txtSerieDau.Text).Length, '0');
								}
								if (PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan)
								{
									this.ShowPaymentDetail(this.v_Payment_ID);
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
			}
			finally
			{
				this.TongtienCk = 0m;
				this.TongtienCK_chitiet = 0m;
				this.TongtienCK_Hoadon = 0m;
				this.ma_ldoCk = "";
				this.ModifyCommand();
			}
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x003BE4B4 File Offset: 0x003BC6B4
		private void ShowPaymentDetail(int v_Payment_ID)
		{
			if (this.objLuotkham == null)
			{
				this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
			}
			if (this.objLuotkham != null)
			{
				new frm_HuyThanhtoan
				{
					objLuotkham = this.objLuotkham,
					v_Payment_Id = v_Payment_ID,
					Chuathanhtoan = this.Chuathanhtoan,
					txtSoTienCanNop = 
					{
						Text = this.txtSoTienCanNop.Text
					},
					TotalPayment = this.grdPayment.GetDataRows().Length,
					ShowCancel = false
				}.ShowDialog();
			}
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x003BE56C File Offset: 0x003BC76C
		private List<KcbThanhtoanChitiet> Taodulieuthanhtoanchitiet(ref string errMsg)
		{
			List<KcbThanhtoanChitiet> result;
			try
			{
				List<KcbThanhtoanChitiet> list = new List<KcbThanhtoanChitiet>();
				foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetCheckedRows())
				{
					list.Add(new KcbThanhtoanChitiet
					{
						IdThanhtoan = -1L,
						IdChitiet = -1L,
						TinhChiphi = new byte?(Utility.ByteDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TinhChiphi].Value, 1)),
						TrongGoi = new byte?(Utility.ByteDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TrongGoi].Value, 1)),
						PtramBhyt = this.objLuotkham.PtramBhyt.Value,
						PtramBhytGoc = new decimal?(this.objLuotkham.PtramBhytGoc.Value),
						SoLuong = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.SoLuong].Value, 0)),
						BnhanChitra = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.BnhanChitra].Value, 0),
						BhytChitra = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.BhytChitra].Value, 0),
						DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells["don_gia"].Value, 0),
						TyleTt = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells["tyle_tt"].Value, 0)),
						PhuThu = Utility.DecimaltoDbnull(gridEXRow.Cells["PHU_THU"].Value, 0),
						TuTuc = Utility.ByteDbnull(gridEXRow.Cells["tu_tuc"].Value, 0),
						IdPhieu = Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value),
						IdKham = new long?((long)Utility.Int32Dbnull(gridEXRow.Cells["Id_Kham"].Value)),
						IdPhieuChitiet = Utility.Int32Dbnull(gridEXRow.Cells["Id_Phieu_Chitiet"].Value, -1),
						IdDichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells["Id_dichvu"].Value, -1),
						IdChitietdichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells["Id_Chitietdichvu"].Value, -1),
						TenChitietdichvu = Utility.sDbnull(gridEXRow.Cells["Ten_Chitietdichvu"].Value, "Không xác định").Trim(),
						TenBhyt = Utility.sDbnull(gridEXRow.Cells["ten_bhyt"].Value, "Không xác định").Trim(),
						DonviTinh = Utility.chuanhoachuoi(Utility.sDbnull(gridEXRow.Cells["Ten_donvitinh"].Value, "Lượt")),
						SttIn = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["stt_in"].Value, 0)),
						IdKhoakcb = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["id_khoakcb"].Value, -1)),
						IdPhongkham = new short?(Utility.Int16Dbnull(gridEXRow.Cells["id_phongkham"].Value, -1)),
						IdLichsuDoituongKcb = new long?(Utility.Int64Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdLichsuDoituongKcb].Value, -1)),
						MatheBhyt = Utility.sDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.MatheBhyt].Value, -1),
						IdBacsiChidinh = new short?(Utility.Int16Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdBacsiChidinh].Value, -1)),
						IdLoaithanhtoan = Utility.ByteDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].Value, -1),
						TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan(Utility.Int32Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].Value, -1)),
						TienChietkhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TienChietkhau].Value, 0m)),
						TileChietkhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TileChietkhau].Value, 0m)),
						MaDoituongKcb = this.objLuotkham.MaDoituongKcb,
						KieuChietkhau = "%",
						IdThanhtoanhuy = new long?(-1L),
						TrangthaiHuy = new byte?(0),
						TrangthaiBhyt = new byte?(0),
						TrangthaiChuyen = new byte?(0),
						NoiTru = 1,
						NguonGoc = new byte?(Utility.ByteDbnull(gridEXRow.Cells["noi_tru"].Value, -1)),
						NgayTao = globalVariables.SysDate,
						NguoiTao = globalVariables.UserName
					});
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

		// Token: 0x06001EA6 RID: 7846 RVA: 0x003BEB4C File Offset: 0x003BCD4C
		private KcbThanhtoan TaophieuThanhtoan()
		{
			KcbThanhtoan kcbThanhtoan = new KcbThanhtoan();
			kcbThanhtoan.IdThanhtoan = -1L;
			kcbThanhtoan.MaLuotkham = Utility.sDbnull(this.txtPatient_Code.Text, "");
			kcbThanhtoan.IdBenhnhan = (long)Utility.Int32Dbnull(this.txtPatient_ID.Text, -1);
			kcbThanhtoan.NgayThanhtoan = this.dtPaymentDate.Value;
			kcbThanhtoan.IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien;
			kcbThanhtoan.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
			kcbThanhtoan.KieuThanhtoan = 0;
			kcbThanhtoan.NoiTru = 1;
			kcbThanhtoan.TrangthaiIn = new int?(0);
			kcbThanhtoan.NgayIn = null;
			kcbThanhtoan.NguoiIn = string.Empty;
			kcbThanhtoan.MaPttt = this.txtPttt.myCode;
			kcbThanhtoan.NgayTonghop = null;
			kcbThanhtoan.NguoiTonghop = string.Empty;
			kcbThanhtoan.NgayChot = null;
			kcbThanhtoan.TrangthaiChot = new byte?(0);
			kcbThanhtoan.TongTien = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text, 0);
			kcbThanhtoan.NgayRavien = this.objLuotkham.NgayRavien;
			kcbThanhtoan.BnhanChitra = -1m;
			kcbThanhtoan.BhytChitra = -1m;
			kcbThanhtoan.TileChietkhau = 0m;
			kcbThanhtoan.KieuChietkhau = "T";
			kcbThanhtoan.TongtienChietkhau = this.TongtienCk;
			kcbThanhtoan.TongtienChietkhauChitiet = new decimal?(this.TongtienCK_chitiet);
			kcbThanhtoan.TongtienChietkhauHoadon = new decimal?(this.TongtienCK_Hoadon);
			if (this.chkLayHoadon.Checked && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1")
			{
				kcbThanhtoan.MauHoadon = Utility.DoTrim(this.txtMauHD.Text);
				kcbThanhtoan.KiHieu = Utility.DoTrim(this.txtKiHieu.Text);
				kcbThanhtoan.IdCapphat = new int?(Utility.Int32Dbnull(this.grdHoaDonCapPhat.GetValue(HoadonCapphat.Columns.IdCapphat), -1));
				kcbThanhtoan.MaQuyen = Utility.DoTrim(this.txtMaQuyen.Text);
				kcbThanhtoan.Serie = Utility.DoTrim(this.txtSerie.Text);
			}
			kcbThanhtoan.MaLydoChietkhau = this.ma_ldoCk;
			kcbThanhtoan.NgayTao = globalVariables.SysDate;
			kcbThanhtoan.NguoiTao = globalVariables.UserName;
			kcbThanhtoan.IpMaytao = globalVariables.gv_strIPAddress;
			kcbThanhtoan.TenMaytao = globalVariables.gv_strComputerName;
			return kcbThanhtoan;
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x003BEDE0 File Offset: 0x003BCFE0
		private bool IsValidata()
		{
			this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
			bool result;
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
			else if (!Utility.Byte2Bool(this.objLuotkham.TthaiThopNoitru))
			{
				Utility.ShowMsg("Bệnh nhân chưa được Khoa nội trú tổng hợp xuất viện nên không được phép thanh toán");
				result = false;
			}
			else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_TAICHINH_DUYET_TRUOCKHITHANHTOAN", "0", true) == "1" && Utility.Int32Dbnull(this.objLuotkham.TrangthaiNoitru, -1) == 4)
			{
				Utility.ShowMsg("Bệnh nhân chưa được duyệt thanh toán nội trú nên không thể thanh toán. Đề nghị bạn kiểm tra lại");
				result = false;
			}
			else if (Utility.Byte2Bool(this.objLuotkham.TthaiThanhtoannoitru) || this.objLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể thanh toán tiếp. Đề nghị kiểm tra lại");
				result = false;
			}
			else
			{
				if (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BHYT_NHIEULAN", "0", false) == "0")
				{
					KcbThanhtoan kcbThanhtoan = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteSingle<KcbThanhtoan>();
					if (kcbThanhtoan != null)
					{
						Utility.ShowMsg(string.Format("Bệnh nhân {0} thuộc đối tượng BHYT đã được thanh toán ít nhất một lần.\nHệ thống đang cấu hình không cho phép đối tượng BHYT thanh toán nhiều lần\nDo vậy bạn cần hủy thanh toán của các lần thanh toán trước để thực hiện một lần thanh toán duy nhất cho đối tượng này", this.txtTenBenhNhan.Text));
						return false;
					}
				}
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_TUDONGHOANUNG_KHITHANHTOANNOITRU", "0", false) == "0")
				{
					NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(NoitruTamung.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruTamung.Columns.TrangThai).IsEqualTo(0).And(NoitruTamung.Columns.KieuTamung).IsEqualTo(0).And(NoitruTamung.Columns.Noitru).IsEqualTo(1).ExecuteSingle<NoitruTamung>();
					if (noitruTamung != null)
					{
						Utility.ShowMsg("Bạn cần thực hiện thao tác hoàn ứng tiền cho bệnh nhân trước khi thực hiện thanh toán nội trú");
						return false;
					}
				}
				bool flag = false;
				GridEXRow[] checkedRows = this.grdThongTinChuaThanhToan.GetCheckedRows();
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
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x003BF28E File Offset: 0x003BD48E
		private void txtLuongCoBan_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x003BF294 File Offset: 0x003BD494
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

		// Token: 0x06001EAA RID: 7850 RVA: 0x003BF2EC File Offset: 0x003BD4EC
		private void HuyThanhtoan()
		{
			this.ma_lydohuy = "";
			if (Utility.isValidGrid(this.grdPayment))
			{
				if (this.grdPayment.CurrentRow != null)
				{
					if (this.objLuotkham == null)
					{
						this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
					}
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_TUDONGHOANUNG_KHITHANHTOANNOITRU", "0", false) == "0")
					{
						NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(NoitruTamung.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruTamung.Columns.TrangThai).IsEqualTo(0).And(NoitruTamung.Columns.KieuTamung).IsEqualTo(1).And(NoitruTamung.Columns.Noitru).IsEqualTo(1).ExecuteSingle<NoitruTamung>();
						if (noitruTamung != null)
						{
							Utility.ShowMsg("Bạn cần thực hiện thao tác hủy hoàn ứng tiền cho bệnh nhân trước khi thực hiện hủy thanh toán nội trú");
							return;
						}
					}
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
						else if (PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan)
						{
							frm_HuyThanhtoan frm_HuyThanhtoan = new frm_HuyThanhtoan();
							frm_HuyThanhtoan.objLuotkham = this.objLuotkham;
							frm_HuyThanhtoan.v_Payment_Id = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1);
							frm_HuyThanhtoan.Chuathanhtoan = this.Chuathanhtoan;
							frm_HuyThanhtoan.TotalPayment = this.grdPayment.GetDataRows().Length;
							frm_HuyThanhtoan.txtSoTienCanNop.Text = this.txtSoTienCanNop.Text;
							frm_HuyThanhtoan.ShowCancel = true;
							frm_HuyThanhtoan.ShowDialog();
							if (!frm_HuyThanhtoan.m_blnCancel)
							{
								this.getData();
							}
						}
						else if (!PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan || Utility.AcceptQuestion(string.Format("Bạn có muốn hủy lần thanh toán với Mã thanh toán {0}", kcbThanhtoan.IdThanhtoan.ToString()), "Thông báo", true))
						{
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYTHANHTOAN", "1", false) == "1")
							{
								frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOHUYTHANHTOAN", "Hủy thanh toán tiền Bệnh nhân", "Nhập lý do hủy thanh toán trước khi thực hiện...", "Lý do hủy thanh toán");
								frm_Chondanhmucdungchung.ShowDialog();
								if (frm_Chondanhmucdungchung.m_blnCancel)
								{
									return;
								}
								this.ma_lydohuy = frm_Chondanhmucdungchung.ma;
							}
							int idHdonLog = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value, -1);
							bool huyBienlai = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYTHANHTOAN_HUYBIENLAI", "1", true) == "1";
							ActionResult actionResult = this._THANHTOAN.HuyThanhtoan(kcbThanhtoan, this.objLuotkham, this.ma_lydohuy, idHdonLog, huyBienlai);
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
								this.getData();
								THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Hủy thanh toán nội trú của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1} bởi {2}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan, globalVariables.UserName), action.Delete, "UI");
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

		// Token: 0x06001EAB RID: 7851 RVA: 0x003BF760 File Offset: 0x003BD960
		private void CallPhieuThu()
		{
			if (this.grdPayment.CurrentRow != null)
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
				if (this.objLuotkham == null)
				{
					this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
				}
				if (kcbThanhtoan != null)
				{
					if (this.objLuotkham != null)
					{
						new frm_HuyThanhtoan
						{
							objLuotkham = this.objLuotkham,
							v_Payment_Id = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1),
							Chuathanhtoan = this.Chuathanhtoan,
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

		// Token: 0x06001EAC RID: 7852 RVA: 0x003BF880 File Offset: 0x003BDA80
		private void cmdInphoiBHYT_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.lblMessage, "", false);
			if (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb.Value))
			{
				if (this.objLuotkham == null)
				{
					Utility.SetMsg(this.lblMessage, "Bạn cần chọn Bệnh nhân cần thanh toán", true);
				}
				else if (string.IsNullOrEmpty(this.txtICD.Text))
				{
					Utility.SetMsg(this.lblMessage, "Chưa có mã bệnh ICD. Quay lại phòng khám của bác sĩ để nhập", true);
					this.txtICD.Focus();
				}
				else
				{
					this.INPHIEU_CLICK = true;
					if (this.THANHTOAN_BHYT_INPHIEU())
					{
						this.InPhoiBHYT();
					}
				}
			}
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x003BF988 File Offset: 0x003BDB88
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
					where Utility.Int32Dbnull(thanhtoan.Cells["trangthai_huy"].Value) == 0 && Utility.Int32Dbnull(thanhtoan.Cells["trangthai_thanhtoan"].Value) == 0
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

		// Token: 0x06001EAE RID: 7854 RVA: 0x003BFA88 File Offset: 0x003BDC88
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

		// Token: 0x06001EAF RID: 7855 RVA: 0x003BFABC File Offset: 0x003BDCBC
		private void grdPayment_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoan.Columns.NgayThanhtoan)
			{
				this.UpdatePaymentDate();
			}
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x003BFAF0 File Offset: 0x003BDCF0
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

		// Token: 0x06001EB1 RID: 7857 RVA: 0x003BFBBC File Offset: 0x003BDDBC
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

		// Token: 0x06001EB2 RID: 7858 RVA: 0x003BFC88 File Offset: 0x003BDE88
		private void grdPhieuChi_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoan.Columns.NgayThanhtoan)
			{
				this.UpdatePhieuChiPaymentDate();
			}
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x003BFCBC File Offset: 0x003BDEBC
		private void frm_THANHTOAN_NOITRU_KeyDown(object sender, KeyEventArgs e)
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
				this.getData();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInphoiBHYT.PerformClick();
			}
			if (e.KeyCode == Keys.T && e.Control)
			{
				this.cmdThanhToan.PerformClick();
			}
			if (e.KeyCode == Keys.F1)
			{
				this.tabThongTinCanThanhToan.SelectedIndex = 0;
			}
			if (e.KeyCode == Keys.F2)
			{
				this.tabThongTinCanThanhToan.SelectedIndex = 1;
			}
			if (e.KeyCode == Keys.F7)
			{
				this.uiTabHoadon_chiphi.SelectedIndex = 0;
			}
			if (e.KeyCode == Keys.F8)
			{
				this.uiTabHoadon_chiphi.SelectedIndex = 1;
			}
			if (e.KeyCode == Keys.D1 && e.Alt)
			{
				this.tabThongTinThanhToan.SelectedTab = this.tabPagePayment;
			}
			if (e.KeyCode == Keys.D2 && e.Alt)
			{
				this.tabThongTinThanhToan.SelectedTab = this.tabPagePhieuChi;
			}
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x003BFE61 File Offset: 0x003BE061
		private void cmdLaylaiThongTin_Click(object sender, EventArgs e)
		{
			this.getData();
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x003BFE6C File Offset: 0x003BE06C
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

		// Token: 0x06001EB6 RID: 7862 RVA: 0x003BFEB0 File Offset: 0x003BE0B0
		private void grdThongTinChuaThanhToan_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdThongTinChuaThanhToan.RowCheckStateChanged -= this.grdThongTinChuaThanhToan_RowCheckStateChanged;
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

		// Token: 0x06001EB7 RID: 7863 RVA: 0x003BFF3C File Offset: 0x003BE13C
		private void grdPhieuChi_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (e.Column.Key == "cmdPHIEUCHI")
				{
					this.CallPhieuChi();
				}
				if (e.Column.Key == "cmdHuyPhieuChi")
				{
					this.CallHuyPhieuChi();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x003BFFB0 File Offset: 0x003BE1B0
		private void CallHuyPhieuChi()
		{
			if (Utility.AcceptQuestion("Bạn có muốn hủy thông tin phiếu chi đang chọn không ?", "Thông báo", true))
			{
				int keyValue = Utility.Int32Dbnull(this.grdPhieuChi.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(keyValue);
				if (kcbThanhtoan != null)
				{
					ActionResult actionResult = this._THANHTOAN.HuyPhieuchi(kcbThanhtoan, this.objLuotkham, "");
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.grdPhieuChi.CurrentRow.Delete();
							this.ModifyCommand();
							Utility.ShowMsg("Bạn hủy thông tin phiếu chi thành công", "Thông báo");
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình hủy phiếu chi", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x003C0074 File Offset: 0x003BE274
		private void CallPhieuChi()
		{
			try
			{
				new frm_Tralaitien
				{
					objLuotkham = this.objLuotkham,
					v_Payment_Id = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPhieuChi, KcbThanhtoan.Columns.IdThanhtoan), -1),
					Chuathanhtoan = this.Chuathanhtoan,
					TotalPayment = this.grdPayment.GetDataRows().Length,
					ShowCancel = false
				}.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x003C0100 File Offset: 0x003BE300
		private void grdThongTinDaThanhToan_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoanChitiet.Columns.TrangthaiHuy)
			{
			}
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x003C012C File Offset: 0x003BE32C
		private void grdThongTinDaThanhToan_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x003C0136 File Offset: 0x003BE336
		private void grdThongTinDaThanhToan_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x003C0140 File Offset: 0x003BE340
		private void cmdLayThongTinDaThanhToan_Click(object sender, EventArgs e)
		{
			this.GetChiPhiDaThanhToan();
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x003C014A File Offset: 0x003BE34A
		private void txtYear_Of_Birth_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x003C014D File Offset: 0x003BE34D
		private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x003C0150 File Offset: 0x003BE350
		private void grdThongTinChuaThanhToan_GroupsChanged(object sender, GroupsChangedEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x003C015C File Offset: 0x003BE35C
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

		// Token: 0x06001EC2 RID: 7874 RVA: 0x003C03E8 File Offset: 0x003BE5E8
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				this.getData();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x003C0418 File Offset: 0x003BE618
		private void grdThongTinChuaThanhToan_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			this.SetSumTotalProperties();
			e.Column.InputMask = "{0:#,#.##}";
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x003C0434 File Offset: 0x003BE634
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

		// Token: 0x06001EC5 RID: 7877 RVA: 0x003C04F0 File Offset: 0x003BE6F0
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.Maluotkham = Utility.sDbnull(this.txtMaLanKham.Text.Trim());
				if (!string.IsNullOrEmpty(this.Maluotkham) && this.txtMaLanKham.Text.Length < 8)
				{
					this.Maluotkham = Utility.AutoFullPatientCode(this.txtMaLanKham.Text);
					this.txtMaLanKham.Text = this.Maluotkham;
					this.txtMaLanKham.Select(this.txtMaLanKham.Text.Length, this.txtMaLanKham.Text.Length);
				}
				if (!string.IsNullOrEmpty(this.txtMaLanKham.Text))
				{
					bool @checked = this.chkCreateDate.Checked;
					this.chkCreateDate.Checked = false;
					this.cmdSearch_Click(this.cmdSearch, new EventArgs());
					this.chkCreateDate.Checked = @checked;
					if (this.grdList.RowCount == 1)
					{
						this.grdList.MoveFirst();
						this.grdList_DoubleClick(this.grdList, new EventArgs());
					}
				}
			}
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x003C0638 File Offset: 0x003BE838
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

		// Token: 0x06001EC7 RID: 7879 RVA: 0x003C06A0 File Offset: 0x003BE8A0
		private void mnuSuaSoBienLai_Click(object sender, EventArgs e)
		{
			this.SuaSoBienLai();
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x003C06AC File Offset: 0x003BE8AC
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

		// Token: 0x06001EC9 RID: 7881 RVA: 0x003C0850 File Offset: 0x003BEA50
		private void mnuInLaiBienLai_Click(object sender, EventArgs e)
		{
			try
			{
				this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
				DataTable dataSource = this._THANHTOAN.Laythongtinhoadondo((long)this.v_Payment_ID);
				string text = "";
				string text2 = "";
				ReportDocument report = Utility.GetReport("thanhtoan_RedInvoice", ref text, ref text2);
				if (report != null)
				{
					if (this.printDialog1.ShowDialog() == DialogResult.OK)
					{
						report.PrintOptions.PrinterName = Utility.sDbnull(this.printDialog1.PrinterSettings.PrinterName);
						report.SetDataSource(dataSource);
						report.PrintToPrinter(0, true, 0, 0);
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình in phiếu");
				throw;
			}
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x003C0930 File Offset: 0x003BEB30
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
									this.getData();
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

		// Token: 0x06001ECB RID: 7883 RVA: 0x003C0AC8 File Offset: 0x003BECC8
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
						string val = "";
						string path = "";
						ReportDocument report = Utility.GetReport("thanhtoan_Hoadondo", ref val, ref path);
						if (report != null)
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
							frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
							frmPrintPreview.mv_sReportCode = "thanhtoan_Hoadondo";
							report.PrintOptions.PrinterName = this.cbomayinhoadon.Text;
							report.SetDataSource(this.dtPatientPayment);
							report.SetParameterValue("NGUOIIN", Utility.sDbnull(globalVariables.gv_strTenNhanvien, ""));
							report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
							report.SetParameterValue("BranchName", globalVariables.Branch_Name);
							report.SetParameterValue("DateTime", Utility.FormatDateTime(globalVariables.SysDate));
							report.SetParameterValue("CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
							report.SetParameterValue("sTitleReport", val);
							frmPrintPreview.crptViewer.ReportSource = report;
							if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInHoadon, PropertyLib._MayInProperties.PreviewInHoadon))
							{
								frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInHoadon, 1);
								frmPrintPreview.ShowDialog();
							}
							else
							{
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

		// Token: 0x06001ECC RID: 7884 RVA: 0x003C0D5C File Offset: 0x003BEF5C
		private void LoadPrinter()
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x003C0D84 File Offset: 0x003BEF84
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

		// Token: 0x06001ECE RID: 7886 RVA: 0x003C0DB8 File Offset: 0x003BEFB8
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

		// Token: 0x06001ECF RID: 7887 RVA: 0x003C0ECC File Offset: 0x003BF0CC
		private void ModifyContextMenu()
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) != "1"))
				{
					int num = Utility.Int32Dbnull(this.grdPayment.GetValue(HoadonLog.Columns.IdHdonLog), -1);
					int num2 = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.TrangthaiChot), 0);
					this.mnuSuaSoBienLai.Visible = (num > 0);
					this.mnuHuyHoaDon.Visible = (num > 0 && num2 == 0);
					this.mnuInLaiBienLai.Visible = (num > 0);
					if (num2 == 0)
					{
						if (num > 0)
						{
							this.mnuLayhoadondo.Text = "Bỏ hóa đơn đỏ cho thanh toán đang chọn";
							this.mnuLayhoadondo.Tag = 0;
						}
						else
						{
							this.mnuLayhoadondo.Text = "Lấy hóa đơn đỏ cho thanh toán đang chọn";
							this.mnuLayhoadondo.Tag = 1;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tùy biến menu biên lai", ex);
			}
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x003C0FFC File Offset: 0x003BF1FC
		private void grdPayment_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyContextMenu();
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x003C1006 File Offset: 0x003BF206
		private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x003C100C File Offset: 0x003BF20C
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

		// Token: 0x06001ED3 RID: 7891 RVA: 0x003C1074 File Offset: 0x003BF274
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

		// Token: 0x06001ED4 RID: 7892 RVA: 0x003C10EC File Offset: 0x003BF2EC
		private void grdDSKCB_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetDataRows())
				{
					if (Utility.Int32Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].Value, -1) == Utility.Int32Dbnull(this.grdDSKCB.GetValue("MA")))
					{
						if (Utility.Int32Dbnull(gridEXRow.Cells["trangthai_huy"].Value, 0) == 0 && Utility.Int32Dbnull(gridEXRow.Cells["trangthai_thanhtoan"].Value, 0) == 0)
						{
							gridEXRow.CheckState = e.CheckState;
						}
						else
						{
							gridEXRow.IsChecked = false;
						}
					}
				}
				this.SetSumTotalProperties();
				this.ModifyCommand();
			}
			catch
			{
			}
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x003C11F8 File Offset: 0x003BF3F8
		private void grdDSKCB_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdDSKCB.RowCheckStateChanged -= this.grdDSKCB_RowCheckStateChanged;
				foreach (GridEXRow gridEXRow in this.grdDSKCB.GetDataRows())
				{
					foreach (GridEXRow gridEXRow2 in this.grdThongTinChuaThanhToan.GetDataRows())
					{
						if (Utility.Int32Dbnull(gridEXRow2.Cells[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].Value, -1) == Utility.Int32Dbnull(gridEXRow.Cells["MA"].Value))
						{
							if (Utility.Int32Dbnull(gridEXRow2.Cells["trangthai_huy"].Value, 0) == 0 && Utility.Int32Dbnull(gridEXRow2.Cells["trangthai_thanhtoan"].Value, 0) == 0)
							{
								gridEXRow2.CheckState = gridEXRow.CheckState;
							}
							else
							{
								gridEXRow2.IsChecked = false;
							}
						}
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

		// Token: 0x06001ED6 RID: 7894 RVA: 0x003C138C File Offset: 0x003BF58C
		private void InPhoiBHYT()
		{
			try
			{
				if (new INPHIEU_THANHTOAN_NOITRU().InPhoiBHYT(this.objLuotkham, this.m_dtPayment, this.dtPaymentDate.Value))
				{
					this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
					this.LaydanhsachLichsuthanhtoan_phieuchi();
					this.KiemTraDaInPhoiBhyt();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x003C1418 File Offset: 0x003BF618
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

		// Token: 0x06001ED8 RID: 7896 RVA: 0x003C1504 File Offset: 0x003BF704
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

		// Token: 0x06001ED9 RID: 7897 RVA: 0x003C1620 File Offset: 0x003BF820
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ThanhtoanProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x003C1648 File Offset: 0x003BF848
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
						this.getData();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình chuyển đối tượng");
			}
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x003C172C File Offset: 0x003BF92C
		private void RefreshData(KcbLuotkham objNew, string ten_kcbbd)
		{
			try
			{
				DataRow[] array = this.m_dtDataTimKiem.Select(string.Concat(new string[]
				{
					KcbLuotkham.Columns.IdBenhnhan,
					"=",
					objNew.IdBenhnhan.ToString(),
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

		// Token: 0x06001EDC RID: 7900 RVA: 0x003C18E8 File Offset: 0x003BFAE8
		private void txtMaLanKham_TextChanged(object sender, EventArgs e)
		{
			this.Maluotkham = Utility.sDbnull(this.txtMaLanKham.Text);
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x003C1904 File Offset: 0x003BFB04
		private void cmdInhoadon_Click(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdPayment))
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất một phiếu thanh toán để in hóa đơn trong lưới bên dưới", "thông báo");
			}
			else
			{
				this.InHoadon();
			}
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x003C193C File Offset: 0x003BFB3C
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
			}
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x003C1A0C File Offset: 0x003BFC0C
		private void InPhieuDCT()
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InphieuDCT_Benhnhan(this.objLuotkham, this.m_dtPayment);
			this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x003C1A3C File Offset: 0x003BFC3C
		private void InPhieuDichVu(string mau, decimal TONG_TIEN)
		{
			this.PrintPhieuThu_DM("PHIẾU THU", TONG_TIEN);
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x003C1A4C File Offset: 0x003BFC4C
		private void PrintPhieuThu_YHHQ(string sTitleReport, decimal tongTien)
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
				Utility.SetParameterValue(reportDocument, "CharacterMoney", new MoneyByLetter().sMoneyToLetter(tongTien.ToString()));
				DataRow dataRow = this.m_dtReportPhieuThu.Rows[0];
				frmPrintPreview.crptViewer.ReportSource = reportDocument;
				frmPrintPreview.ShowDialog();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x003C1B58 File Offset: 0x003BFD58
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

		// Token: 0x06001EE3 RID: 7907 RVA: 0x003C1C6C File Offset: 0x003BFE6C
		private void cmdInphoiBHYT_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x003C1C70 File Offset: 0x003BFE70
		private void cmdHuyInPhoiBHYT_Click(object sender, EventArgs e)
		{
			if (Utility.AcceptQuestion("Bạn có chắc sẽ hủy phôi bảo hiểm y tế này không,\n Nếu bạn hủy phôi sẽ hủy kết thúc bệnh nhân", "Thông báo", true))
			{
				if (this.objLuotkham == null)
				{
					this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
				}
				if (this.objLuotkham != null)
				{
					ActionResult actionResult = this._THANHTOAN.UpdateHuyInPhoiBHYT(this.objLuotkham, KieuThanhToan.NgoaiTru);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.KiemTraDaInPhoiBhyt();
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình hủy in phôi bảo hiểm", "Thông báo", MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x003C1D24 File Offset: 0x003BFF24
		private void cmdDanhSachPhoiBHYT_Click(object sender, EventArgs e)
		{
			FrmDanhsachBenhnhanInphoiBhyt frmDanhsachBenhnhanInphoiBhyt = new FrmDanhsachBenhnhanInphoiBhyt();
			frmDanhsachBenhnhanInphoiBhyt.ShowDialog();
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x003C1D3F File Offset: 0x003BFF3F
		private void cmdInphoiBHYT_Click_2(object sender, EventArgs e)
		{
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x003C1D44 File Offset: 0x003BFF44
		private void getThongtincanhbao(int patientID)
		{
			try
			{
				Utility.SetMsg(this.lblwarningMsg, "", false);
				this.cmdsave.Enabled = true;
				DmucCanhbaoCollection dmucCanhbaoCollection = new Select().From(DmucCanhbao.Schema).Where(DmucCanhbao.MaBnColumn).IsEqualTo(patientID).ExecuteAsCollection<DmucCanhbaoCollection>();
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

		// Token: 0x06001EE8 RID: 7912 RVA: 0x003C1E04 File Offset: 0x003C0004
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

		// Token: 0x06001EE9 RID: 7913 RVA: 0x003C20A4 File Offset: 0x003C02A4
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

		// Token: 0x06001EEA RID: 7914 RVA: 0x003C2168 File Offset: 0x003C0368
		private void frm_THANHTOAN_NOITRU_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x003C216C File Offset: 0x003C036C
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

		// Token: 0x06001EEC RID: 7916 RVA: 0x003C2357 File Offset: 0x003C0557
		private void cmdUpdateTheBHYT_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x003C235A File Offset: 0x003C055A
		private void cmdCapnhatngayinphoiBHYT_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x003C235D File Offset: 0x003C055D
		private void cmdLuuLai_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x003C2360 File Offset: 0x003C0560
		private bool InValiHuy()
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
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdPhieuChitiet].Value);
					switch (Utility.Int32Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].Value))
					{
					case 1:
					{
						SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(num).And(KcbDangkyKcb.Columns.TrangThai).IsEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Bản ghi khám đã thực hiện,Bạn không thể hủy, Mời bạn xem lại\n Mời bạn chọn những bản ghi chưa thực hiện", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(num).And(KcbDangkyKcb.Columns.TrangthaiHuy).IsEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Bản ghi khám đã hủy,Bạn không thể hủy, Mời bạn xem lại\n Mời bạn chọn những bản ghi chưa hủy thông tin", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						break;
					}
					case 2:
					{
						SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangThai).IsGreaterThanOrEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Bản ghi cận lâm sàng đã thực hiện,Bạn không thể hủy, Mời bạn xem lại \n  Mời bạn chọn những bản ghi chưa thực hiện", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiHuy).IsEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Bản ghi cận lâm sàng đã hủy,Bạn không thể hủy, Mời bạn xem lại \n  Mời bạn chọn những bản ghi chưa hủy thông tin", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						break;
					}
					case 3:
					{
						SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).And(KcbDonthuocChitiet.Columns.TrangThai).IsGreaterThanOrEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Bản ghi thuốc đã thực hiện,Bạn không thể hủy, Mời bạn xem lại \n  Mời bạn chọn những bản ghi chưa thực hiện", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdThongTinDaThanhToan.Focus();
							return false;
						}
						sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).And(KcbDonthuocChitiet.Columns.TrangthaiHuy).IsEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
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

		// Token: 0x06001EF0 RID: 7920 RVA: 0x003C271C File Offset: 0x003C091C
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
							this.objLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), Utility.DoTrim(this.txtPatient_Code.Text));
						}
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
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x003C2A0C File Offset: 0x003C0C0C
		private List<long> TaodulieuthanhtoanchitietHuy()
		{
			return (from q in this.grdThongTinDaThanhToan.GetCheckedRows()
			select Utility.Int64Dbnull(q.Cells[KcbThanhtoanChitiet.Columns.IdChitiet].Value)).ToList<long>();
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x003C2A54 File Offset: 0x003C0C54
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

		// Token: 0x06001EF3 RID: 7923 RVA: 0x003C2CF4 File Offset: 0x003C0EF4
		private KcbThanhtoan TaophieuThanhtoanHuy()
		{
			return new KcbThanhtoan
			{
				MaLuotkham = Utility.sDbnull(this.txtPatient_Code.Text, ""),
				IdBenhnhan = (long)Utility.Int32Dbnull(this.txtPatient_ID.Text, -1),
				NgayTao = globalVariables.SysDate,
				NguoiTao = globalVariables.UserName,
				MaKhoaThuchien = globalVariables.MA_KHOA_THIEN,
				KieuThanhtoan = 1,
				NoiTru = 0,
				TrangthaiIn = new int?(0),
				NgayIn = null,
				NguoiIn = string.Empty,
				NgayTonghop = null,
				NguoiTonghop = string.Empty,
				NgayChot = null,
				TrangthaiChot = new byte?(0),
				NgayRavien = this.objLuotkham.NgayRavien,
				MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(globalVariables.SysDate),
				NgayThanhtoan = globalVariables.SysDate,
				IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien,
				IpMaytao = globalVariables.gv_strIPAddress,
				TenMaytao = globalVariables.gv_strComputerName
			};
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x003C2E30 File Offset: 0x003C1030
		private void cmdInPhieuChi_Click(object sender, EventArgs e)
		{
			if (this.grdPhieuChi.CurrentRow != null)
			{
				this.CallPhieuChi();
			}
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x003C2E5C File Offset: 0x003C105C
		private void cmdTongHopRaVien_Click(object sender, EventArgs e)
		{
			try
			{
				if (!string.IsNullOrEmpty(this.txtPatient_Code.Text))
				{
					frm_TonghopRavien frm_TonghopRavien = new frm_TonghopRavien(globalVariables.MA_KHOA_THIEN);
					frm_TonghopRavien.ma_luotkham = Utility.sDbnull(this.txtPatient_Code.Text, "");
					frm_TonghopRavien.ShowDialog();
					if (!frm_TonghopRavien.bCancel)
					{
						this.getData();
					}
				}
				else
				{
					Utility.ShowMsg("Bạn chưa chọn bệnh nhân để xem tổng hợp ra viện!", "Thông báo", MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi: " + ex.Message);
			}
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x003C2F10 File Offset: 0x003C1110
		private void cmdupdatethongtinngay_Click(object sender, EventArgs e)
		{
			FrmUpdateNgaykham frmUpdateNgaykham = new FrmUpdateNgaykham(Utility.sDbnull(this.txtPatient_Code.Text.Trim()));
			frmUpdateNgaykham.ShowDialog();
		}

		// Token: 0x04003189 RID: 12681
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();

		// Token: 0x0400318A RID: 12682
		private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistance.txt");

		// Token: 0x0400318B RID: 12683
		private int Distance = 400;

		// Token: 0x0400318C RID: 12684
		private int HOADON_CAPPHAT_ID = -1;

		// Token: 0x0400318D RID: 12685
		private bool INPHIEU_CLICK;

		// Token: 0x0400318E RID: 12686
		private bool m_blnHasloaded;

		// Token: 0x0400318F RID: 12687
		private bool blnJustPayment;

		// Token: 0x04003190 RID: 12688
		private DataTable dtCapPhat;

		// Token: 0x04003191 RID: 12689
		private DataTable dtPatientPayment;

		// Token: 0x04003192 RID: 12690
		private DataTable m_dtChiPhiDaThanhToan = new DataTable();

		// Token: 0x04003193 RID: 12691
		private DataTable m_dtChiPhiThanhtoan;

		// Token: 0x04003194 RID: 12692
		private string Args = "ALL";

		// Token: 0x04003195 RID: 12693
		private Logger log;

		// Token: 0x04003196 RID: 12694
		private DataTable m_dtDataTimKiem = new DataTable();

		// Token: 0x04003197 RID: 12695
		private DataTable m_dtPayment;

		// Token: 0x04003198 RID: 12696
		private DataTable m_dtPhieuChi = new DataTable();

		// Token: 0x04003199 RID: 12697
		private DataTable m_dtReportPhieuThu;

		// Token: 0x0400319A RID: 12698
		private KcbLuotkham objLuotkham;

		// Token: 0x0400319B RID: 12699
		private string sFileName = "RedInvoicePrinterConfig.txt";

		// Token: 0x0400319C RID: 12700
		private int v_Payment_ID = -1;

		// Token: 0x0400319D RID: 12701
		private decimal Chuathanhtoan = 0m;

		// Token: 0x0400319E RID: 12702
		private bool hasLoadedRedInvoice = false;

		// Token: 0x0400319F RID: 12703
		public decimal TongtienCk = 0m;

		// Token: 0x040031A0 RID: 12704
		public decimal TongtienCK_Hoadon = 0m;

		// Token: 0x040031A1 RID: 12705
		public decimal TongtienCK_chitiet = 0m;

		// Token: 0x040031A2 RID: 12706
		public string ma_ldoCk = "";

		// Token: 0x040031A3 RID: 12707
		private string ma_lydohuy = "";
	}
}
