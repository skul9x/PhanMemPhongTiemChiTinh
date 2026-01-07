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
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.Forms.THANHTOAN;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x0200012B RID: 299
	public partial class frm_THANHTOAN_NGOAITRU_TRONVIEN : Form
	{
		// Token: 0x0600205B RID: 8283 RVA: 0x003F3114 File Offset: 0x003F1314
		public frm_THANHTOAN_NGOAITRU_TRONVIEN(string Args)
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
			this.getColorMessage = this.lblMessage.BackColor;
			this.InitEvents();
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x003F3368 File Offset: 0x003F1568
		private void InitEvents()
		{
			base.Load += this.frm_THANHTOAN_NGOAITRU_TRONVIEN_Load;
			base.FormClosing += this.frm_THANHTOAN_NGOAITRU_TRONVIEN_FormClosing;
			base.KeyDown += this.frm_THANHTOAN_NGOAITRU_TRONVIEN_KeyDown;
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
			this.tsmSuaSoBienLai.Click += this.tsmSuaSoBienLai_Click;
			this.tsmInLaiBienLai.Click += this.tsmInLaiBienLai_Click;
			this.tmsHuyHoaDon.Click += this.tmsHuyHoaDon_Click;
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
			this.cmdChuyenCLS.Click += this.cmdChuyenCLS_Click;
			this.cmdDungChuyenCLS.Click += this.cmdDungChuyenCLS_Click;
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
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x003F3A98 File Offset: 0x003F1C98
		private void cmdPrintProperties_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._MayInProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x003F3AC0 File Offset: 0x003F1CC0
		private void chkPreviewInBienlai_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInBienlai = this.chkPreviewInBienlai.Checked;
			}
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x003F3AF0 File Offset: 0x003F1CF0
		private void grdThongTinChuaThanhToan_EditingCell(object sender, EditingCellEventArgs e)
		{
			if (this.grdThongTinChuaThanhToan.CurrentColumn != null)
			{
				this.grdThongTinChuaThanhToan.CurrentColumn.InputMask = "";
			}
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x003F3B28 File Offset: 0x003F1D28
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

		// Token: 0x06002061 RID: 8289 RVA: 0x003F3FEC File Offset: 0x003F21EC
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

		// Token: 0x06002062 RID: 8290 RVA: 0x003F433C File Offset: 0x003F253C
		private void grdThongTinChuaThanhToan_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			this.TinhToanSoTienPhaithu();
			this.ModifyCommand();
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x003F4350 File Offset: 0x003F2550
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
				this.TinhToanSoTienPhaithu();
			}
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x003F442C File Offset: 0x003F262C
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

		// Token: 0x06002065 RID: 8293 RVA: 0x003F44BC File Offset: 0x003F26BC
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.isValidGrid(this.grdList) && e.KeyCode == Keys.Return)
			{
				this.getData();
			}
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x003F44F5 File Offset: 0x003F26F5
		private void tabThongTinCanThanhToan_SelectedTabChanged(object sender, TabEventArgs e)
		{
			this.tabThongTinThanhToan.Height = ((this.tabThongTinCanThanhToan.SelectedTab == this.TabpageCauhinh) ? 0 : 168);
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x003F4520 File Offset: 0x003F2720
		private void cmdInphieuDCT_Click(object sender, EventArgs e)
		{
			this.InPhieuDCT();
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x003F452C File Offset: 0x003F272C
		private void cmdInBienlaiTonghop_Click(object sender, EventArgs e)
		{
			int payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(true, payment_ID, this.objLuotkham);
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x003F456C File Offset: 0x003F276C
		private void cmdInBienlai_Click(object sender, EventArgs e)
		{
			int payment_ID = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, payment_ID, this.objLuotkham);
			this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x003F45C0 File Offset: 0x003F27C0
		private void chkHienthichuathanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded && this.m_dtChiPhiThanhtoan != null && this.m_dtChiPhiThanhtoan.Columns.Count > 0 && this.m_dtChiPhiThanhtoan.Rows.Count > 0)
			{
				this.m_dtChiPhiThanhtoan.DefaultView.RowFilter = "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : "");
			}
			PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan = this.chkHienthiDichvusaukhinhannutthanhtoan.Checked;
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x003F4659 File Offset: 0x003F2859
		private void cmdSaveforNext_Click(object sender, EventArgs e)
		{
			PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x003F4674 File Offset: 0x003F2874
		private void cbomayinphoiBHYT_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInBienlai = this.cbomayinphoiBHYT.Text;
			}
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x003F46A4 File Offset: 0x003F28A4
		private void cbomayinhoadon_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInHoadon = this.cbomayinhoadon.Text;
			}
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x003F46D4 File Offset: 0x003F28D4
		private void chkViewtruockhihuythanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan = this.chkViewtruockhihuythanhtoan.Checked;
			}
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x003F4704 File Offset: 0x003F2904
		private void chkTudonginhoadonsauthanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan = this.chkTudonginhoadonsauthanhtoan.Checked;
			}
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x003F4734 File Offset: 0x003F2934
		private void chkPreviewInphoiBHYT_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInPhoiBHYT = this.chkPreviewInphoiBHYT.Checked;
			}
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x003F4764 File Offset: 0x003F2964
		private void chkPreviewHoadon_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewInHoadon = this.chkPreviewHoadon.Checked;
			}
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x003F4794 File Offset: 0x003F2994
		private void chkHoixacnhanthanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan = this.chkHoixacnhanthanhtoan.Checked;
			}
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x003F47C4 File Offset: 0x003F29C4
		private void chkHoixacnhanhuythanhtoan_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan = this.chkHoixacnhanhuythanhtoan.Checked;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06002074 RID: 8308 RVA: 0x003F47F4 File Offset: 0x003F29F4
		// (set) Token: 0x06002075 RID: 8309 RVA: 0x003F480C File Offset: 0x003F2A0C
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06002077 RID: 8311 RVA: 0x003F4820 File Offset: 0x003F2A20
		// (set) Token: 0x06002076 RID: 8310 RVA: 0x003F4816 File Offset: 0x003F2A16
		private GridEXRow gridExRow { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06002078 RID: 8312 RVA: 0x003F4838 File Offset: 0x003F2A38
		// (set) Token: 0x06002079 RID: 8313 RVA: 0x003F484F File Offset: 0x003F2A4F
		private Color getColorMessage { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x003F4858 File Offset: 0x003F2A58
		// (set) Token: 0x0600207B RID: 8315 RVA: 0x003F486F File Offset: 0x003F2A6F
		private string Maluotkham { get; set; }

		// Token: 0x0600207C RID: 8316 RVA: 0x003F4878 File Offset: 0x003F2A78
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
				this.grdPayment.RootTable.Columns[KcbThanhtoan.Columns.Serie].Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
				this.uiStatusBar1.Visible = !PropertyLib._ThanhtoanProperties.HideStatusBar;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1")
				{
					this.LoadInvoiceInfo();
				}
				this.grdPayment.ContextMenuStrip = ((THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1") ? this.ctxBienlai : null);
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
				this.grdThongTinChuaThanhToan.RootTable.Columns[KcbThanhtoanChitiet.Columns.KieuChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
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

		// Token: 0x0600207D RID: 8317 RVA: 0x003F4FF4 File Offset: 0x003F31F4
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

		// Token: 0x0600207E RID: 8318 RVA: 0x003F50D8 File Offset: 0x003F32D8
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

		// Token: 0x0600207F RID: 8319 RVA: 0x003F52D8 File Offset: 0x003F34D8
		private void ModifyCommand()
		{
			try
			{
				this.cmdHuyThanhToan.Enabled = false;
				this.cmdThanhToan.Enabled = true;
				this.cmdTraLaiTien.Enabled = false;
				this.cmdInPhieuChi.Enabled = false;
				this.cmdInhoadon.Enabled = false;
				this.cmdInBienlai.Visible = false;
				this.pnlBHYT.Visible = false;
				this.cmdInphoiBHYT.Visible = Utility.Byte2Bool(this.objLuotkham.BoVien);
				this.cmdInphieuDCT.Visible = false;
				this.cmdInBienlaiTonghop.Visible = false;
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x003F5394 File Offset: 0x003F3594
		private void txtEventTongTien_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x003F53A0 File Offset: 0x003F35A0
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x003F53BC File Offset: 0x003F35BC
		private void chkCreateDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkCreateDate.Checked);
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x003F53F0 File Offset: 0x003F35F0
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TimKiemBenhNhan();
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x003F53FC File Offset: 0x003F35FC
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

		// Token: 0x06002085 RID: 8325 RVA: 0x003F5454 File Offset: 0x003F3654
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

		// Token: 0x06002086 RID: 8326 RVA: 0x003F55C0 File Offset: 0x003F37C0
		private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "CHONBN")
			{
				this.getData();
			}
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x003F5634 File Offset: 0x003F3834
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

		// Token: 0x06002088 RID: 8328 RVA: 0x003F5784 File Offset: 0x003F3984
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

		// Token: 0x06002089 RID: 8329 RVA: 0x003F58B0 File Offset: 0x003F3AB0
		private void getData()
		{
			try
			{
				this.ClearControl();
				this.txtPatient_Code.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
				this.txtPatient_ID.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
				this.objLuotkham = this.CreatePatientExam();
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
						this.cmdCapnhatngayBHYT.Visible = (Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaDoituongKcb], "DV") == "BHYT");
						this.txtObjectType_Code.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaDoituongKcb], "");
						this.txtPtramBHYT.Text = (this.txtPtramBHChiTra.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.PtramBhyt], "0") + "%");
						this.txtChanDoan.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.ChanDoan], "");
						this.txtICD.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MabenhChinh], "");
						this.txtClinic_Code.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaKcbbd], "");
						this.txtClinic_Name.Text = Utility.sDbnull(dataRow[DmucNoiKCBBD.Columns.TenKcbbd], "");
						this.cmdChuyenCLS.Enabled = (Utility.sDbnull(this.txtObjectType_Code.Text) != "DV");
						this.cmdDungChuyenCLS.Enabled = (Utility.sDbnull(this.txtObjectType_Code.Text) != "DV");
						this.chkTronvien.Checked = Utility.Byte2Bool(this.objLuotkham.BoVien);
						this.txtDiaChi.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiaChi], "");
						this.txtDiachiBHYT.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiachiBhyt], "");
						this.toolTip1.SetToolTip(this.lblBHYT, Utility.DoTrim(this.txtDiachiBHYT.Text));
						this.KiemTraDaInPhoiBHYT();
						this.GetDataChiTiet();
						this.LaydanhsachLichsuthanhtoan_phieuchi();
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.getThongtincanhbao(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1));
				this.ModifyCommand();
				this.TuybiennutchuyenCLS();
				this.tabThongTinCanThanhToan.SelectedIndex = 0;
			}
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x003F5E74 File Offset: 0x003F4074
		private void KiemTraDaInPhoiBHYT()
		{
			try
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
						Utility.SetMsg(this.lblMessage, string.Format("Đã in phôi bởi {0}, vào lúc: {1}", kcbPhieuDct.NguoiTao, kcbPhieuDct.NgayTao), true);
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
						this.lblMessage.Visible = false;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x003F6070 File Offset: 0x003F4270
		private void GetDataChiTiet()
		{
			try
			{
				this.m_dtChiPhiThanhtoan = this._THANHTOAN.LayThongtinChuaThanhtoan(this.txtPatient_Code.Text, Utility.Int32Dbnull(this.txtPatient_ID.Text), 0, globalVariables.MA_KHOA_THIEN, Utility.sDbnull(this.txtObjectType_Code.Text), "ALL");
				this.LayDSChiPhiThanhToan();
				this.m_dtChiPhiThanhtoan.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdThongTinChuaThanhToan, this.m_dtChiPhiThanhtoan, false, true, "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : ""), "");
				this.GetChiPhiDaThanhToan();
				this.UpdateTuCheckKhiChuaThanhToan();
				this.SetSumTotalProperties();
			}
			catch
			{
			}
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x003F6268 File Offset: 0x003F4468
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

		// Token: 0x0600208D RID: 8333 RVA: 0x003F63CC File Offset: 0x003F45CC
		private void GetChiPhiDaThanhToan()
		{
			try
			{
				this.m_dtChiPhiDaThanhToan = this._THANHTOAN.LayThongtinDaThanhtoan(this.txtPatient_Code.Text, Utility.Int32Dbnull(this.txtPatient_ID.Text), 0);
				Utility.SetDataSourceForDataGridEx(this.grdThongTinDaThanhToan, this.m_dtChiPhiDaThanhToan, false, true, "1=1", "");
			}
			catch
			{
			}
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x003F6440 File Offset: 0x003F4640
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

		// Token: 0x0600208F RID: 8335 RVA: 0x003F64FC File Offset: 0x003F46FC
		private void SetSumTotalProperties()
		{
			try
			{
				if (this.objLuotkham == null)
				{
					this.objLuotkham = this.CreatePatientExam();
				}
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
				GridEXFilterCondition defaultVal = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 0);
				GridEXFilterCondition filterCondition = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 1);
				GridEXFilterCondition filterCondition2 = new GridEXFilterCondition(gridExColumn, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition(gridExColumn, ConditionOperator.Equal, 1);
				GridEXFilterCondition gridEXFilterCondition2 = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 1);
				GridEXFilterCondition condition = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition3 = new GridEXFilterCondition(gridExColumn9, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition4 = new GridEXFilterCondition(gridExColumn9, ConditionOperator.Equal, 0);
				gridEXFilterCondition4.AddCondition(condition);
				GridEXColumn gridExColumn11 = this.getGridExColumn(this.grdThongTinChuaThanhToan, "bnhan_chitra");
				decimal num = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn3, Janus.Windows.GridEX.AggregateFunction.Sum), defaultVal);
				decimal num2 = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn4, Janus.Windows.GridEX.AggregateFunction.Sum), gridEXFilterCondition3);
				decimal num3 = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn5, Janus.Windows.GridEX.AggregateFunction.Sum), gridEXFilterCondition3);
				decimal d = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn2, Janus.Windows.GridEX.AggregateFunction.Sum), gridEXFilterCondition3);
				decimal num4 = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn6, Janus.Windows.GridEX.AggregateFunction.Sum, gridEXFilterCondition3));
				decimal num5 = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn7, Janus.Windows.GridEX.AggregateFunction.Sum, gridEXFilterCondition3));
				decimal num6 = Utility.DecimaltoDbnull(this.grdThongTinDaThanhToan.GetTotal(gridExColumn7, Janus.Windows.GridEX.AggregateFunction.Sum, gridEXFilterCondition3));
				this.Chuathanhtoan = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn7, Janus.Windows.GridEX.AggregateFunction.Sum, filterCondition2));
				decimal num7 = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn10, Janus.Windows.GridEX.AggregateFunction.Sum));
				decimal num8 = Utility.DecimaltoDbnull(this.grdThongTinChuaThanhToan.GetTotal(gridExColumn11, Janus.Windows.GridEX.AggregateFunction.Sum, filterCondition));
				this.txtTongChiPhi.Text = Utility.sDbnull(num2);
				d -= num8;
				this.txtTongtienDCT.Text = ((this.objLuotkham.MaDoituongKcb == "DV") ? "0" : Utility.sDbnull(num4 + num));
				this.txtPhuThu.Text = Utility.sDbnull(num7);
				this.txtTuTuc.Text = Utility.sDbnull(num8);
				this.txtBHCT.Text = Utility.sDbnull(num4, "0");
				decimal num9 = num;
				this.txtBNCT.Text = Utility.sDbnull(num9);
				decimal num10 = num9 + Utility.DecimaltoDbnull(this.txtTuTuc.Text, 0) + Utility.DecimaltoDbnull(this.txtPhuThu.Text);
				this.txtBNPhaiTra.Text = Utility.sDbnull(num5);
				this.txtSoTienCanNop.Text = Utility.sDbnull(this.Chuathanhtoan);
				this.TinhToanSoTienPhaithu();
				this.ModifyCommand();
			}
			catch
			{
			}
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x003F69A4 File Offset: 0x003F4BA4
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

		// Token: 0x06002091 RID: 8337 RVA: 0x003F6AC0 File Offset: 0x003F4CC0
		private GridEXColumn getGridExColumn(GridEX gridEx, string colName)
		{
			return gridEx.RootTable.Columns[colName];
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x003F6AE3 File Offset: 0x003F4CE3
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x003F6AF0 File Offset: 0x003F4CF0
		private void frm_THANHTOAN_NGOAITRU_TRONVIEN_Load(object sender, EventArgs e)
		{
			this.InitalData();
			this.setProperties();
			this.LoadPrinter();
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

		// Token: 0x06002094 RID: 8340 RVA: 0x003F6B68 File Offset: 0x003F4D68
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

		// Token: 0x06002095 RID: 8341 RVA: 0x003F6D00 File Offset: 0x003F4F00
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

		// Token: 0x06002096 RID: 8342 RVA: 0x003F6F94 File Offset: 0x003F5194
		private void InitalData()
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

		// Token: 0x06002097 RID: 8343 RVA: 0x003F7000 File Offset: 0x003F5200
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
						if (this.chkTronvien.Checked)
						{
							this.PayCheckDate(this.dtInput_Date.Value);
							this.PerformAction();
						}
						else
						{
							this.HuyThanhtoan();
						}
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

		// Token: 0x06002098 RID: 8344 RVA: 0x003F70D0 File Offset: 0x003F52D0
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
					this.txtsotiendathu.Text = (Utility.DecimaltoDbnull(this.m_dtPayment.Compute("SUM(BN_CT)", "1=1"), 0) - Utility.DecimaltoDbnull(this.txtDachietkhau.Text, 0)).ToString();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi lấy thông tin lịch sử thanh toán của bệnh nhân", ex);
			}
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x003F72B4 File Offset: 0x003F54B4
		private KcbLuotkham CreatePatientExam()
		{
			KcbLuotkham kcbLuotkham = new KcbLuotkham();
			return new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).ExecuteSingle<KcbLuotkham>();
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x003F7320 File Offset: 0x003F5520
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
					string str = "";
					long idHdonLog = -1L;
					bool flag = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text, 0) > 0m;
					List<KcbThanhtoanChitiet> list = this.Taodulieuthanhtoanchitiet(ref str);
					if (list == null)
					{
						Utility.ShowMsg("Lỗi khi tạo dữ liệu thanh toán chi tiết. Liên hệ đơn vị cung cấp phần mềm để được hỗ trợ\n" + str);
					}
					else
					{
						this.TongtienCK_chitiet = Utility.DecimaltoDbnull(this.txtTienChietkhau.Text);
						this.objLuotkham.BoVien = new byte?(Utility.Bool2byte(this.chkTronvien.Checked));
						this.objLuotkham.NguoiSua = globalVariables.UserName;
						this.objLuotkham.NgaySua = new DateTime?(globalVariables.SysDate);
						this.objLuotkham.IpMaysua = globalVariables.gv_strIPAddress;
						this.objLuotkham.TenMaysua = globalVariables.gv_strComputerName;
						ActionResult actionResult = this._THANHTOAN.ThanhtoanChiphiDVuKCB_Ao(this.CreatePayment(), this.objLuotkham, list, ref this.v_Payment_ID, idHdonLog, this.chkLayHoadon.Checked && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1");
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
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
				this.TongtienCK = 0m;
				this.TongtienCK_chitiet = 0m;
				this.TongtienCK_Hoadon = 0m;
				this.ma_ldoCk = "";
				this.ModifyCommand();
			}
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x003F75C0 File Offset: 0x003F57C0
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

		// Token: 0x0600209C RID: 8348 RVA: 0x003F765C File Offset: 0x003F585C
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
						PtramBhyt = this.objLuotkham.PtramBhyt.Value,
						SoLuong = new decimal?(Utility.Int32Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.SoLuong].Value, 0)),
						BnhanChitra = -1m,
						BhytChitra = -1m,
						DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells["don_gia"].Value, 0),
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
						IdPhongkham = new short?(Utility.Int16Dbnull(gridEXRow.Cells["id_phongkham"].Value, -1)),
						IdBacsiChidinh = new short?(Utility.Int16Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdBacsiChidinh].Value, -1)),
						IdLoaithanhtoan = Utility.ByteDbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1),
						TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan(Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value, -1)),
						TienChietkhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TienChietkhau].Value, 0m)),
						TileChietkhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.TileChietkhau].Value, 0m)),
						IdLichsuDoituongKcb = new long?(Utility.Int64Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdLichsuDoituongKcb].Value, -1)),
						MatheBhyt = Utility.sDbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.MatheBhyt].Value, -1),
						MaDoituongKcb = this.objLuotkham.MaDoituongKcb,
						KieuChietkhau = "%",
						IdThanhtoanhuy = new long?(-1L),
						TrangthaiHuy = new byte?(0),
						TrangthaiBhyt = new byte?(0),
						TrangthaiChuyen = new byte?(0),
						NoiTru = 0,
						NguonGoc = new byte?(0),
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

		// Token: 0x0600209D RID: 8349 RVA: 0x003F7B20 File Offset: 0x003F5D20
		private void PayCheckDate(DateTime InputDate)
		{
			if (globalVariables.SysDate.Date != InputDate.Date)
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

		// Token: 0x0600209E RID: 8350 RVA: 0x003F7B8C File Offset: 0x003F5D8C
		private KcbThanhtoan CreatePayment()
		{
			KcbThanhtoan kcbThanhtoan = new KcbThanhtoan();
			kcbThanhtoan.IdThanhtoan = -1L;
			kcbThanhtoan.MaLuotkham = Utility.sDbnull(this.txtPatient_Code.Text, "");
			kcbThanhtoan.IdBenhnhan = (long)Utility.Int32Dbnull(this.txtPatient_ID.Text, -1);
			kcbThanhtoan.NgayThanhtoan = this.dtPaymentDate.Value;
			kcbThanhtoan.IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien;
			kcbThanhtoan.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
			kcbThanhtoan.KieuThanhtoan = 2;
			kcbThanhtoan.TrangthaiIn = new int?(0);
			kcbThanhtoan.NgayIn = null;
			kcbThanhtoan.NguoiIn = string.Empty;
			kcbThanhtoan.NgayTonghop = null;
			kcbThanhtoan.NguoiTonghop = string.Empty;
			kcbThanhtoan.NgayChot = null;
			kcbThanhtoan.TrangthaiChot = new byte?(0);
			kcbThanhtoan.TongTien = Utility.DecimaltoDbnull(this.txtSoTienCanNop.Text, 0);
			kcbThanhtoan.BnhanChitra = -1m;
			kcbThanhtoan.BhytChitra = -1m;
			kcbThanhtoan.TileChietkhau = 0m;
			kcbThanhtoan.KieuChietkhau = "T";
			kcbThanhtoan.TongtienChietkhau = this.TongtienCK;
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

		// Token: 0x0600209F RID: 8351 RVA: 0x003F7DF4 File Offset: 0x003F5FF4
		private bool IsValidata()
		{
			SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtPatient_Code.Text)).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)).And(KcbLuotkham.Columns.IdLoaidoituongKcb).IsEqualTo(0).AndExpression(KcbLuotkham.Columns.MatheBhyt).IsEqualTo("").Or(KcbLuotkham.Columns.MatheBhyt).IsNull().CloseExpression();
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Bệnh nhân này chưa nhập thẻ bảo hiểm, Yêu cầu bạn nhập thẻ BHYT mới thanh toán", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else
			{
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
						else
						{
							foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetCheckedRows())
							{
								switch (Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value))
								{
								case 1:
								{
									int num = Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value);
									sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(num);
									if (sqlQuery.GetRecordCount() <= 0)
									{
										Utility.ShowMsg("Bản ghi liên quan đến tiền khám đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa", "Thông báo", MessageBoxIcon.Exclamation);
										return false;
									}
									break;
								}
								case 2:
								{
									int num2 = Utility.Int32Dbnull(gridEXRow.Cells["Id_Phieu_Chitiet"].Value);
									sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num2);
									if (sqlQuery.GetRecordCount() <= 0)
									{
										Utility.ShowMsg("Bản ghi liên quan đến dịch vụ Cận lâm sàng đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa", "Thông báo", MessageBoxIcon.Exclamation);
										return false;
									}
									break;
								}
								case 3:
								{
									int num3 = Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value);
									int num4 = Utility.Int32Dbnull(gridEXRow.Cells[KcbThanhtoanChitiet.Columns.IdDichvu].Value);
									sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(num3).And(KcbDonthuocChitiet.Columns.IdThuoc).IsEqualTo(num4);
									if (sqlQuery.GetRecordCount() <= 0)
									{
										Utility.ShowMsg("Bản ghi liên quan đến đơn thuốc đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa", "Thông báo", MessageBoxIcon.Exclamation);
										return false;
									}
									break;
								}
								}
							}
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x003F8229 File Offset: 0x003F6429
		private void txtLuongCoBan_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x003F822C File Offset: 0x003F642C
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

		// Token: 0x060020A2 RID: 8354 RVA: 0x003F8284 File Offset: 0x003F6484
		private void HuyThanhtoan()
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
					this.v_Payment_ID = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.IdThanhtoan].Value, -1);
					KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_ID);
					if (kcbThanhtoan != null)
					{
						int idHdonLog = Utility.Int32Dbnull(this.grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value, -1);
						bool huyBienlai = true;
						ActionResult actionResult = this._THANHTOAN.HuyThongTinLanThanhToan_Ao(Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan, -1), this.objLuotkham, this.ma_lydohuy, idHdonLog, huyBienlai);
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
							Utility.ShowMsg("Bệnh nhân đã quay lại với trạng thái bình thường. Bạn có thể chuyển bệnh nhân sang phòng thanh toán để thu tiền", "Thông báo", MessageBoxIcon.Hand);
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

		// Token: 0x060020A3 RID: 8355 RVA: 0x003F840C File Offset: 0x003F660C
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

		// Token: 0x060020A4 RID: 8356 RVA: 0x003F850C File Offset: 0x003F670C
		private void cmdInphoiBHYT_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtICD.Text))
			{
				Utility.ShowMsg("Chưa có mã bệnh ICD. Quay lại phòng khám của bác sĩ để nhập");
			}
			else if (!Utility.Byte2Bool(this.objLuotkham.BoVien))
			{
				Utility.ShowMsg("Bạn cần đánh dấu Bệnh nhân bỏ viện và nhấn nút Cập nhật trước khi thực hiện in phôi BHYT ảo cho Bệnh nhân");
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

		// Token: 0x060020A5 RID: 8357 RVA: 0x003F85CC File Offset: 0x003F67CC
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

		// Token: 0x060020A6 RID: 8358 RVA: 0x003F86CC File Offset: 0x003F68CC
		private void cmdHuyThanhToan_Click(object sender, EventArgs e)
		{
			this.HuyThanhtoan();
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x003F86D8 File Offset: 0x003F68D8
		private void grdPayment_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoan.Columns.NgayThanhtoan)
			{
				this.UpdatePaymentDate();
			}
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x003F870C File Offset: 0x003F690C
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

		// Token: 0x060020A9 RID: 8361 RVA: 0x003F87D8 File Offset: 0x003F69D8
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

		// Token: 0x060020AA RID: 8362 RVA: 0x003F88A4 File Offset: 0x003F6AA4
		private void grdPhieuChi_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoan.Columns.NgayThanhtoan)
			{
				this.UpdatePhieuChiPaymentDate();
			}
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x003F88D8 File Offset: 0x003F6AD8
		private void frm_THANHTOAN_NGOAITRU_TRONVIEN_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060020AC RID: 8364 RVA: 0x003F8A7D File Offset: 0x003F6C7D
		private void cmdLaylaiThongTin_Click(object sender, EventArgs e)
		{
			this.getData();
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x003F8A88 File Offset: 0x003F6C88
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

		// Token: 0x060020AE RID: 8366 RVA: 0x003F8ACC File Offset: 0x003F6CCC
		private void grdThongTinChuaThanhToan_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdThongTinChuaThanhToan.RowCheckStateChanged -= this.grdThongTinChuaThanhToan_RowCheckStateChanged;
				this.TinhToanSoTienPhaithu();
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

		// Token: 0x060020AF RID: 8367 RVA: 0x003F8B58 File Offset: 0x003F6D58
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

		// Token: 0x060020B0 RID: 8368 RVA: 0x003F8BCC File Offset: 0x003F6DCC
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

		// Token: 0x060020B1 RID: 8369 RVA: 0x003F8C90 File Offset: 0x003F6E90
		private void CallPhieuChi()
		{
			try
			{
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x003F8CB8 File Offset: 0x003F6EB8
		private void grdThongTinDaThanhToan_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == KcbThanhtoanChitiet.Columns.TrangthaiHuy)
			{
			}
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x003F8CE4 File Offset: 0x003F6EE4
		private void grdThongTinDaThanhToan_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x003F8CEE File Offset: 0x003F6EEE
		private void grdThongTinDaThanhToan_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x003F8CF8 File Offset: 0x003F6EF8
		private void cmdLayThongTinDaThanhToan_Click(object sender, EventArgs e)
		{
			this.GetChiPhiDaThanhToan();
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x003F8D02 File Offset: 0x003F6F02
		private void txtYear_Of_Birth_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x003F8D05 File Offset: 0x003F6F05
		private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x003F8D08 File Offset: 0x003F6F08
		private void grdThongTinChuaThanhToan_GroupsChanged(object sender, GroupsChangedEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x003F8D14 File Offset: 0x003F6F14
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

		// Token: 0x060020BA RID: 8378 RVA: 0x003F8FA0 File Offset: 0x003F71A0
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

		// Token: 0x060020BB RID: 8379 RVA: 0x003F8FD0 File Offset: 0x003F71D0
		private void grdThongTinChuaThanhToan_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			this.TinhToanSoTienPhaithu();
			e.Column.InputMask = "{0:#,#.##}";
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x003F8FEC File Offset: 0x003F71EC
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

		// Token: 0x060020BD RID: 8381 RVA: 0x003F90A8 File Offset: 0x003F72A8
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
					this.cmdSearch_Click(this.cmdSearch, new EventArgs());
					if (this.grdList.RowCount == 1)
					{
						this.grdList.MoveFirst();
						this.grdList_DoubleClick(this.grdList, new EventArgs());
					}
				}
			}
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x003F91C8 File Offset: 0x003F73C8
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

		// Token: 0x060020BF RID: 8383 RVA: 0x003F9230 File Offset: 0x003F7430
		private void tsmSuaSoBienLai_Click(object sender, EventArgs e)
		{
			this.SuaSoBienLai();
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x003F923C File Offset: 0x003F743C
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

		// Token: 0x060020C1 RID: 8385 RVA: 0x003F93E0 File Offset: 0x003F75E0
		private void tsmInLaiBienLai_Click(object sender, EventArgs e)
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

		// Token: 0x060020C2 RID: 8386 RVA: 0x003F94C0 File Offset: 0x003F76C0
		private void tmsHuyHoaDon_Click(object sender, EventArgs e)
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

		// Token: 0x060020C3 RID: 8387 RVA: 0x003F9658 File Offset: 0x003F7858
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

		// Token: 0x060020C4 RID: 8388 RVA: 0x003F98EC File Offset: 0x003F7AEC
		private void LoadPrinter()
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x003F9914 File Offset: 0x003F7B14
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

		// Token: 0x060020C6 RID: 8390 RVA: 0x003F9948 File Offset: 0x003F7B48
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

		// Token: 0x060020C7 RID: 8391 RVA: 0x003F9A5C File Offset: 0x003F7C5C
		private void ModifyContextMenu()
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) != "1"))
				{
					int num = Utility.Int32Dbnull(this.grdPayment.GetValue(HoadonLog.Columns.IdHdonLog), -1);
					int num2 = Utility.Int32Dbnull(this.grdPayment.GetValue(KcbThanhtoan.Columns.TrangthaiChot), 0);
					this.tsmSuaSoBienLai.Visible = (num > 0);
					this.tmsHuyHoaDon.Visible = (num > 0 && num2 == 0);
					this.tsmInLaiBienLai.Visible = (num > 0);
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

		// Token: 0x060020C8 RID: 8392 RVA: 0x003F9B8C File Offset: 0x003F7D8C
		private void grdPayment_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyContextMenu();
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x003F9B96 File Offset: 0x003F7D96
		private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x003F9B9C File Offset: 0x003F7D9C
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

		// Token: 0x060020CB RID: 8395 RVA: 0x003F9C04 File Offset: 0x003F7E04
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

		// Token: 0x060020CC RID: 8396 RVA: 0x003F9C7C File Offset: 0x003F7E7C
		private void grdDSKCB_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdThongTinChuaThanhToan.GetDataRows())
				{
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
					}
				}
				this.TinhToanSoTienPhaithu();
				this.ModifyCommand();
			}
			catch
			{
			}
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x003F9D88 File Offset: 0x003F7F88
		private void grdDSKCB_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdDSKCB.RowCheckStateChanged -= this.grdDSKCB_RowCheckStateChanged;
				foreach (GridEXRow gridEXRow in this.grdDSKCB.GetDataRows())
				{
					foreach (GridEXRow gridEXRow2 in this.grdThongTinChuaThanhToan.GetDataRows())
					{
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
						}
					}
				}
				this.TinhToanSoTienPhaithu();
				this.ModifyCommand();
				this.grdDSKCB.RowCheckStateChanged += this.grdDSKCB_RowCheckStateChanged;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xử lý thông tin");
			}
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x003F9F1C File Offset: 0x003F811C
		private void InPhoiBHYT()
		{
			try
			{
				if (new INPHIEU_THANHTOAN_NGOAITRU().InPhoiBHYT(this.objLuotkham, this.m_dtPayment, this.dtPaymentDate.Value))
				{
					this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
					this.LaydanhsachLichsuthanhtoan_phieuchi();
					this.KiemTraDaInPhoiBHYT();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x003F9F94 File Offset: 0x003F8194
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

		// Token: 0x060020D0 RID: 8400 RVA: 0x003FA080 File Offset: 0x003F8280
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

		// Token: 0x060020D1 RID: 8401 RVA: 0x003FA19C File Offset: 0x003F839C
		private void cmdChuyenCLS_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdChuyenCLS, false);
				Utility.WaitNow(this);
				if (this.objLuotkham != null)
				{
					SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).In(new object[]
					{
						new Select(new string[]
						{
							KcbChidinhcl.Columns.IdChidinh
						}).From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).And(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text))
					}).And(KcbChidinhclsChitiet.Columns.TrangThai).IsEqualTo(0);
					if (sqlQuery.GetRecordCount() <= 0)
					{
						Utility.SetMsg(this.lblMsg, string.Format("Các chỉ định CLS đã được chuyển hết", new object[0]), false);
					}
					else
					{
						KcbChidinhclsChitietCollection kcbChidinhclsChitietCollection = sqlQuery.ExecuteAsCollection<KcbChidinhclsChitietCollection>();
						foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in kcbChidinhclsChitietCollection)
						{
							kcbChidinhclsChitiet.TrangThai = new byte?(1);
							kcbChidinhclsChitiet.NguoiSua = globalVariables.UserName;
							kcbChidinhclsChitiet.NgaySua = new DateTime?(globalVariables.SysDate);
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbChidinhclsChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(kcbChidinhclsChitiet.TrangThai).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(kcbChidinhclsChitiet.IdChitietchidinh).Execute();
						}
						Utility.SetMsg(this.lblMsg, string.Format("Bạn vừa chuyển CLS thành công {0} chỉ định", sqlQuery.GetRecordCount().ToString()), false);
					}
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.TuybiennutchuyenCLS();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x003FA418 File Offset: 0x003F8618
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ThanhtoanProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x003FA440 File Offset: 0x003F8640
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
					Utility.SetMsg(this.lblMsg, string.Format("Không có chỉ định CLS có thể hủy chuyển", new object[0]), false);
				}
				else
				{
					KcbChidinhclsChitietCollection kcbChidinhclsChitietCollection = sqlQuery.ExecuteAsCollection<KcbChidinhclsChitietCollection>();
					foreach (KcbChidinhclsChitiet kcbChidinhclsChitiet in kcbChidinhclsChitietCollection)
					{
						kcbChidinhclsChitiet.TrangThai = new byte?(0);
						kcbChidinhclsChitiet.NguoiSua = globalVariables.UserName;
						kcbChidinhclsChitiet.NgaySua = new DateTime?(globalVariables.SysDate);
						new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbChidinhclsChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(kcbChidinhclsChitiet.TrangThai).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(kcbChidinhclsChitiet.IdChitietchidinh).Execute();
					}
					Utility.SetMsg(this.lblMsg, string.Format("Bạn vừa hủy chuyển CLS {0} chỉ định", sqlQuery.GetRecordCount().ToString()), false);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.TuybiennutchuyenCLS();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x003FA770 File Offset: 0x003F8970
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

		// Token: 0x060020D5 RID: 8405 RVA: 0x003FA858 File Offset: 0x003F8A58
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

		// Token: 0x060020D6 RID: 8406 RVA: 0x003FA93C File Offset: 0x003F8B3C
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

		// Token: 0x060020D7 RID: 8407 RVA: 0x003FAAF8 File Offset: 0x003F8CF8
		private void txtMaLanKham_TextChanged(object sender, EventArgs e)
		{
			this.Maluotkham = Utility.sDbnull(this.txtMaLanKham.Text);
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x003FAB14 File Offset: 0x003F8D14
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

		// Token: 0x060020D9 RID: 8409 RVA: 0x003FAB4C File Offset: 0x003F8D4C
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

		// Token: 0x060020DA RID: 8410 RVA: 0x003FAC1C File Offset: 0x003F8E1C
		private void InPhieuDCT()
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InphieuDCT_Benhnhan(this.objLuotkham, this.m_dtPayment);
			this.cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x003FAC4C File Offset: 0x003F8E4C
		private KcbPhieuthu CreatePhieuThu(int _Payment_ID, decimal TONG_TIEN)
		{
			return new KcbPhieuthu
			{
				IdThanhtoan = (long)_Payment_ID,
				MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 0),
				SoluongChungtugoc = new short?(1),
				LoaiPhieuthu = new byte?(Convert.ToByte(0)),
				NgayThuchien = globalVariables.SysDate,
				SoTien = TONG_TIEN,
				SotienGoc = new decimal?(TONG_TIEN),
				NguoiNop = globalVariables.UserName,
				TaikhoanCo = "",
				TaikhoanNo = "",
				LydoNop = "Thu tiền bệnh nhân"
			};
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x003FACF0 File Offset: 0x003F8EF0
		private void InPhieuDichVu(string mau, decimal TONG_TIEN)
		{
			this.PrintPhieuThu_DM("PHIẾU THU", TONG_TIEN);
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x003FAD00 File Offset: 0x003F8F00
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

		// Token: 0x060020DE RID: 8414 RVA: 0x003FAE0C File Offset: 0x003F900C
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

		// Token: 0x060020DF RID: 8415 RVA: 0x003FAF20 File Offset: 0x003F9120
		private void cmdInphoiBHYT_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x003FAF24 File Offset: 0x003F9124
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
					ActionResult actionResult = this._THANHTOAN.UpdateHuyInPhoiBHYT(this.objLuotkham, KieuThanhToan.NgoaiTru);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.KiemTraDaInPhoiBHYT();
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình hủy in phôi bảo hiểm", "Thông báo", MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x003FAFB4 File Offset: 0x003F91B4
		private void cmdDanhSachPhoiBHYT_Click(object sender, EventArgs e)
		{
			FrmDanhsachBenhnhanInphoiBhyt frmDanhsachBenhnhanInphoiBhyt = new FrmDanhsachBenhnhanInphoiBhyt();
			frmDanhsachBenhnhanInphoiBhyt.ShowDialog();
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x003FAFCF File Offset: 0x003F91CF
		private void cmdInphoiBHYT_Click_2(object sender, EventArgs e)
		{
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x003FAFD4 File Offset: 0x003F91D4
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

		// Token: 0x060020E4 RID: 8420 RVA: 0x003FB094 File Offset: 0x003F9294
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

		// Token: 0x060020E5 RID: 8421 RVA: 0x003FB334 File Offset: 0x003F9534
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

		// Token: 0x060020E6 RID: 8422 RVA: 0x003FB3F8 File Offset: 0x003F95F8
		private void frm_THANHTOAN_NGOAITRU_TRONVIEN_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x003FB3FC File Offset: 0x003F95FC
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

		// Token: 0x060020E8 RID: 8424 RVA: 0x003FB5E7 File Offset: 0x003F97E7
		private void cmdUpdateTheBHYT_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x003FB5EA File Offset: 0x003F97EA
		private void cmdCapnhatngayinphoiBHYT_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x003FB5ED File Offset: 0x003F97ED
		private void cmdLuuLai_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x003FB5F0 File Offset: 0x003F97F0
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
					switch (Utility.Int32Dbnull(gridEXRow.Cells["Id_Loaithanhtoan"].Value))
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

		// Token: 0x060020EC RID: 8428 RVA: 0x003FB9AC File Offset: 0x003F9BAC
		private void cmdTraLaiTien_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.InValiHuy())
				{
					if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc hủy thông tin đã thanh toán này không", "Thông báo", true))
					{
						if (this.objLuotkham == null)
						{
							this.objLuotkham = this.CreatePatientExam();
						}
						KcbThanhtoan kcbThanhtoan = this.CreatePaymentHuy();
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

		// Token: 0x060020ED RID: 8429 RVA: 0x003FBC50 File Offset: 0x003F9E50
		private KcbThanhtoan CreatePaymentHuy()
		{
			return new KcbThanhtoan
			{
				MaLuotkham = Utility.sDbnull(this.txtPatient_Code.Text, ""),
				IdBenhnhan = (long)Utility.Int32Dbnull(this.txtPatient_ID.Text, -1),
				NgayTao = globalVariables.SysDate,
				NguoiTao = globalVariables.UserName,
				KieuThanhtoan = 1,
				MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(globalVariables.SysDate),
				NgayThanhtoan = globalVariables.SysDate,
				IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien
			};
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x003FBD18 File Offset: 0x003F9F18
		private List<long> TaodulieuthanhtoanchitietHuy()
		{
			return (from q in this.grdThongTinDaThanhToan.GetCheckedRows()
			select Utility.Int64Dbnull(q.Cells[KcbThanhtoanChitiet.Columns.IdChitiet].Value)).ToList<long>();
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x003FBD60 File Offset: 0x003F9F60
		private void cmdInPhieuChi_Click(object sender, EventArgs e)
		{
			if (this.grdPhieuChi.CurrentRow != null)
			{
				this.CallPhieuChi();
			}
		}

		// Token: 0x04003476 RID: 13430
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();

		// Token: 0x04003477 RID: 13431
		private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistance.txt");

		// Token: 0x04003478 RID: 13432
		private int Distance = 400;

		// Token: 0x04003479 RID: 13433
		private int HOADON_CAPPHAT_ID = -1;

		// Token: 0x0400347A RID: 13434
		private bool INPHIEU_CLICK;

		// Token: 0x0400347B RID: 13435
		private bool m_blnHasloaded;

		// Token: 0x0400347C RID: 13436
		private bool blnJustPayment;

		// Token: 0x0400347D RID: 13437
		private DataTable dtCapPhat;

		// Token: 0x0400347E RID: 13438
		private DataTable dtPatientPayment;

		// Token: 0x0400347F RID: 13439
		private DataTable m_dtChiPhiDaThanhToan = new DataTable();

		// Token: 0x04003480 RID: 13440
		private DataTable m_dtChiPhiThanhtoan;

		// Token: 0x04003481 RID: 13441
		private bool Bovien = true;

		// Token: 0x04003482 RID: 13442
		private string Args = "ALL";

		// Token: 0x04003483 RID: 13443
		private DataTable m_dtDataTimKiem = new DataTable();

		// Token: 0x04003484 RID: 13444
		private DataTable m_dtPayment;

		// Token: 0x04003485 RID: 13445
		private DataTable m_dtPhieuChi = new DataTable();

		// Token: 0x04003486 RID: 13446
		private DataTable m_dtReportPhieuThu;

		// Token: 0x04003487 RID: 13447
		private KcbLuotkham objLuotkham;

		// Token: 0x04003488 RID: 13448
		private string sFileName = "RedInvoicePrinterConfig.txt";

		// Token: 0x04003489 RID: 13449
		private int v_Payment_ID = -1;

		// Token: 0x0400348A RID: 13450
		private decimal Chuathanhtoan = 0m;

		// Token: 0x0400348B RID: 13451
		private bool hasLoadedRedInvoice = false;

		// Token: 0x0400348C RID: 13452
		public decimal TongtienCK = 0m;

		// Token: 0x0400348D RID: 13453
		public decimal TongtienCK_Hoadon = 0m;

		// Token: 0x0400348E RID: 13454
		public decimal TongtienCK_chitiet = 0m;

		// Token: 0x0400348F RID: 13455
		public string ma_ldoCk = "";

		// Token: 0x04003490 RID: 13456
		private string ma_lydohuy = "";
	}
}
