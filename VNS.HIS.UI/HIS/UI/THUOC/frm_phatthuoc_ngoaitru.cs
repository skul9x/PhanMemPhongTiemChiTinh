using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A4 RID: 164
	public partial class frm_phatthuoc_ngoaitru : Form
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0019CCD0 File Offset: 0x0019AED0
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x0019CCE8 File Offset: 0x0019AEE8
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

		// Token: 0x06000CEA RID: 3306 RVA: 0x0019CCF4 File Offset: 0x0019AEF4
		public frm_phatthuoc_ngoaitru(string kieuthuocVt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.kieuthuoc_vt = kieuthuocVt;
			this.InitEvents();
			this.dtFromdate.Value = globalVariables.SysDate;
			this.dtToDate.Value = globalVariables.SysDate;
			this.log = LogManager.GetLogger(base.Name);
			this.dtNgayPhatThuoc.Value = globalVariables.SysDate;
			this.CauHinh();
			this.cmdConfig.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0019CDF8 File Offset: 0x0019AFF8
		private void InitEvents()
		{
			base.Load += this.frm_phatthuoc_ngoaitru_Load;
			base.KeyDown += this.frm_phatthuoc_ngoaitru_KeyDown;
			this.txtPres_ID.Click += this.txtPres_ID_Click;
			this.txtPres_ID.KeyDown += this.txtPres_ID_KeyDown;
			this.txtPID.KeyDown += this.txtPID_KeyDown_1;
			this.radTatCa.CheckedChanged += this.radTatCa_CheckedChanged;
			this.radChuaXacNhan.CheckedChanged += this.radChuaXacNhan_CheckedChanged;
			this.radDaXacNhan.CheckedChanged += this.radDaXacNhan_CheckedChanged;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdKiemTraSoLuong.Click += this.cmdKiemTraSoLuong_Click;
			this.grdPres.ApplyingFilter += this.grdPres_ApplyingFilter;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0019CF1C File Offset: 0x0019B11C
		private void CauHinh()
		{
			this.cmdHuyDonThuoc.Visible = PropertyLib._HisDuocProperties.HuyXacNhan;
			this.dtNgayPhatThuoc.Enabled = PropertyLib._HisDuocProperties.ChoPhepChinhNgayDuyet;
			this.grdPresDetail.RootTable.Groups.Clear();
			if (PropertyLib._ThamKhamProperties.Hienthinhomthuoc)
			{
				GridEXColumn column = this.grdPresDetail.RootTable.Columns["ma_loaithuoc"];
				GridEXGroup gridEXGroup = new GridEXGroup(column);
				gridEXGroup.GroupPrefix = "Loại thuốc: ";
				this.grdPresDetail.RootTable.Groups.Add(gridEXGroup);
			}
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0019CFC4 File Offset: 0x0019B1C4
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0019CFD0 File Offset: 0x0019B1D0
		private void frm_phatthuoc_ngoaitru_Load(object sender, EventArgs e)
		{
			if (this.kieuthuoc_vt == "THUOC")
			{
				this.m_dtKhothuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE();
			}
			else
			{
				this.m_dtKhothuoc = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NGOAITRU"
				});
			}
			DataRow[] source = this.m_dtKhothuoc.Select("chophep_kedon = 1");
			if (source.Any<DataRow>())
			{
				this.m_dtKhothuoc = source.CopyToDataTable<DataRow>();
			}
			DataBinding.BindData(this.cboKho, this.m_dtKhothuoc, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
			this.dtNgayPhatThuoc.Value = globalVariables.SysDate;
			this.TimKiemThongTinDonThuoc();
			this.txtPID.Focus();
			this.txtPID.SelectAll();
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0019D0A4 File Offset: 0x0019B2A4
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0019D0D8 File Offset: 0x0019B2D8
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTinDonThuoc();
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0019D0E4 File Offset: 0x0019B2E4
		private void TimKiemThongTinDonThuoc()
		{
			try
			{
				int value = -1;
				if (this.radChuaXacNhan.Checked)
				{
					value = 0;
				}
				if (this.radDaXacNhan.Checked)
				{
					value = 1;
				}
				this._mDtDataDonThuoc = SPs.ThuocTimkiemdonthuocCapphatngoaitru(new int?(Utility.Int32Dbnull(this.txtPres_ID.Text, -1)), this.txtPID.Text, Utility.sDbnull(this.txtTenBN.Text), "ALL", this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(value), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), this.kieuthuoc_vt).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdPres, this._mDtDataDonThuoc, true, true, "1=1", "ten_benhnhan");
				this.grdPres.AutoSizeColumns();
				this.RowFilterView();
				if (this.grdPres.GetDataRows().Length <= 0)
				{
					this._mDtDataPresDetail.Rows.Clear();
				}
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
				this.ModifyCommand();
			}
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0019D2B0 File Offset: 0x0019B4B0
		private void RowFilterView()
		{
			if (PropertyLib._HisDuocProperties.LocDonThuocKhiDuyet)
			{
				string rowFilter = "1=1";
				if (this.radChuaXacNhan.Checked)
				{
					rowFilter = string.Format("{0}={1}", KcbDonthuoc.Columns.TrangThai, 0);
				}
				if (this.radDaXacNhan.Checked)
				{
					rowFilter = string.Format("{0}={1}", KcbDonthuoc.Columns.TrangThai, 1);
				}
				this._mDtDataDonThuoc.DefaultView.RowFilter = rowFilter;
				this._mDtDataDonThuoc.AcceptChanges();
			}
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0019D345 File Offset: 0x0019B545
		private void txtPres_ID_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0019D348 File Offset: 0x0019B548
		private void txtPres_ID_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.Int32Dbnull(this.txtPres_ID.Text) > 0)
			{
				if (e.KeyCode == Keys.Return)
				{
					this.cmdSearch.PerformClick();
				}
			}
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0019D394 File Offset: 0x0019B594
		private void grdPres_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPres))
				{
					this.Pres_ID = Utility.Int32Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
					string text = Utility.sDbnull(this.grdPres.GetValue("ngay_thanhtoan"), "");
					this.GetDataPresDetail();
					this.dtNgayPhatThuoc.Value = ((text == "") ? globalVariables.SysDate : Convert.ToDateTime(text));
				}
				else
				{
					this.grdPresDetail.DataSource = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			this.ModifyCommand();
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0019D464 File Offset: 0x0019B664
		private void ModifyCommand()
		{
			if (!Utility.isValidGrid(this.grdPres) || !Utility.isValidGrid(this.grdPresDetail))
			{
				this.cmdPhatThuoc.Enabled = false;
				this.cmdHuyDonThuoc.Enabled = false;
				this.cmdKiemTraSoLuong.Enabled = false;
			}
			else
			{
				int num = this._mDtDataPresDetail.Select(KcbDonthuocChitiet.Columns.TrangThai + "=1").Length;
				this.cmdHuyDonThuoc.Enabled = !this.cmdPhatThuoc.Enabled;
				this.cmdHuyDonThuoc.Enabled = Utility.Coquyen("quyen_huycapphatthuoc_ngoaitru");
				this.cmdKiemTraSoLuong.Enabled = (num <= 0);
				Thread.Sleep(400);
				this.cmdPhatThuoc.Enabled = (num <= 0);
			}
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0019D540 File Offset: 0x0019B740
		private void GetDataPresDetail()
		{
			this._mDtDataPresDetail = SPs.DonthuocLaychitietCapphat(new int?(this.Pres_ID), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1)), this.kieuthuoc_vt).GetDataSet().Tables[0];
			if (!this._mDtDataPresDetail.Columns.Contains("CHON"))
			{
				this._mDtDataPresDetail.Columns.Add("CHON", typeof(int));
			}
			foreach (object obj in this._mDtDataPresDetail.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = 0;
			}
			this._mDtDataPresDetail.AcceptChanges();
			Utility.SetDataSourceForDataGridEx(this.grdPresDetail, this._mDtDataPresDetail, false, true, "1=1", KcbDonthuocChitiet.Columns.SttIn);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0019D668 File Offset: 0x0019B868
		private void frm_phatthuoc_ngoaitru_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.txtPID.Clear();
				this.txtPID.Focus();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.grdPres_SelectionChanged(this.grdPres, new EventArgs());
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdPhatThuoc_Click(this.cmdPhatThuoc, new EventArgs());
			}
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0019D730 File Offset: 0x0019B930
		private void cmdPhatThuoc_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar2.Panels[1], "", false);
			if (this.InValiKiemTraDonThuoc())
			{
				Utility.EnableButton(this.cmdPhatThuoc, false);
				this.cmdPhatThuoc.Cursor = Cursors.WaitCursor;
				long num = Utility.Int64Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
				short num2 = Utility.Int16Dbnull(this._mDtDataPresDetail.Rows[0][KcbDonthuocChitiet.Columns.IdKho]);
				if (num > 0L && num2 > 0)
				{
					try
					{
						ActionResult actionResult = new XuatThuoc().LinhThuocBenhNhan(num, num2, this.dtNgayPhatThuoc.Value);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							switch (actionResult2)
							{
							case ActionResult.Success:
								this.UpdateHasConfirm();
								Utility.SetMsg(this.uiStatusBar2.Panels[1], "Bạn thực hiện việc phát thuốc thành công", false);
								break;
							case ActionResult.NotEnoughDrugInStock:
								Utility.SetMsg(this.uiStatusBar2.Panels[1], "Thuốc không đủ cấp phát. Mời bạn kiểm tra lại", true);
								break;
							}
						}
						else
						{
							Utility.SetMsg(this.uiStatusBar2.Panels[1], "Lỗi trong quá trình phát thuốc cho bệnh nhân", true);
						}
					}
					catch (Exception ex)
					{
						Utility.ShowMsg("Lỗi trong quá trình phát thuốc" + ex.Message);
					}
				}
				this.cmdPhatThuoc.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0019D8F0 File Offset: 0x0019BAF0
		private void UpdateHasConfirm()
		{
			foreach (GridEXRow gridEXRow in this.grdPresDetail.GetDataRows())
			{
				gridEXRow.BeginEdit();
				gridEXRow.Cells[KcbDonthuocChitiet.Columns.TrangThai].Value = 1;
				gridEXRow.EndEdit();
			}
			this.grdPresDetail.UpdateData();
			this._mDtDataPresDetail.AcceptChanges();
			IEnumerable<GridEXRow> source = from donthuoc in this.grdPresDetail.GetDataRows().AsEnumerable<GridEXRow>()
			where Utility.Int32Dbnull(donthuoc.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value) == this.Pres_ID
			select donthuoc;
			if (source.Any<GridEXRow>())
			{
				this.Pres_ID = Utility.Int32Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
				SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(this.Pres_ID).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
				int num = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
				if (PropertyLib._HisDuocProperties.KieuDuyetDonThuoc == "DONTHUOC")
				{
					this.grdPres.CurrentRow.BeginEdit();
					this.grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.TrangThai].Value = num;
					this.grdPres.CurrentRow.EndEdit();
					this.grdPres.UpdateData();
					this._mDtDataDonThuoc.AcceptChanges();
				}
				else
				{
					this.grdPres.CurrentRow.BeginEdit();
					this.grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.TrangThai].Value = num;
					this.grdPres.CurrentRow.EndEdit();
					this.grdPres.UpdateData();
					this._mDtDataDonThuoc.AcceptChanges();
				}
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0019DB28 File Offset: 0x0019BD28
		private void UpdateHuyHasConfirm()
		{
			foreach (GridEXRow gridEXRow in this.grdPresDetail.GetDataRows())
			{
				gridEXRow.BeginEdit();
				gridEXRow.Cells[KcbDonthuocChitiet.Columns.TrangThai].Value = 0;
				gridEXRow.EndEdit();
			}
			this.grdPresDetail.UpdateData();
			this._mDtDataPresDetail.AcceptChanges();
			IEnumerable<GridEXRow> source = from donthuoc in this.grdPresDetail.GetDataRows().AsEnumerable<GridEXRow>()
			where Utility.Int32Dbnull(donthuoc.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value) == this.Pres_ID
			select donthuoc;
			if (source.Any<GridEXRow>())
			{
				this.Pres_ID = Utility.Int32Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
				SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(this.Pres_ID).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
				int num = (sqlQuery.GetRecordCount() <= 0) ? 1 : 0;
				if (PropertyLib._HisDuocProperties.KieuDuyetDonThuoc == "DONTHUOC")
				{
					this.grdPres.CurrentRow.BeginEdit();
					this.grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.TrangThai].Value = num;
					this.grdPres.CurrentRow.EndEdit();
					this.grdPres.UpdateData();
					this._mDtDataDonThuoc.AcceptChanges();
				}
				else
				{
					this.grdPres.CurrentRow.BeginEdit();
					this.grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.TrangThai].Value = num;
					this.grdPres.CurrentRow.EndEdit();
					this.grdPres.UpdateData();
					this._mDtDataDonThuoc.AcceptChanges();
				}
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0019DD2C File Offset: 0x0019BF2C
		private bool InValiDonthuoc()
		{
			int num = Utility.Int32Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
			SqlQuery sqlQuery = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.TrangThai).IsEqualTo(1).And(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Đơn thuốc đã phát thuốc, Mời bạn xem lại thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0019DDBC File Offset: 0x0019BFBC
		private bool InValiHuyDonthuoc()
		{
			bool result;
			if (this.grdPresDetail.GetDataRows().Length <= 0)
			{
				Utility.ShowMsg("Không tìm thấy chi tiết đơn thuốc. Bạn cần chọn ít nhất 1 đơn thuốc có chi tiết để thao tác", "Thông báo", MessageBoxIcon.Hand);
				result = false;
			}
			else
			{
				int num = Utility.Int32Dbnull(this.grdPres.GetValue("tthai_chot"), -1);
				if (num == 1)
				{
					Utility.ShowMsg("Đơn thuốc đã được chốt nên không thể hủy. Đề nghị bạn kiểm tra lại", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else if (this._mDtDataPresDetail.Select(KcbDonthuocChitiet.Columns.TrangThai + "=1").Length <= 0)
				{
					Utility.ShowMsg("Đơn thuốc chưa phát thuốc nên không thể hủy. Đề nghị bạn kiểm tra lại", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0019DE74 File Offset: 0x0019C074
		private TPhieuXuatthuocBenhnhanChitiet[] CreatePhieuXuaChiTiet()
		{
			int num = 0;
			int num2 = 0;
			TPhieuXuatthuocBenhnhanChitiet[] array = new TPhieuXuatthuocBenhnhanChitiet[num];
			foreach (GridEXRow gridEXRow in this.grdPresDetail.GetDataRows())
			{
				if (gridEXRow.RowType == RowType.Record)
				{
					array[num2] = new TPhieuXuatthuocBenhnhanChitiet();
					array[num2].ChiDan = Utility.sDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.MotaThem].Value);
					array[num2].SoLuong = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.SoLuong].Value);
					array[num2].IdThuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
					array[num2].DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value);
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0019DF84 File Offset: 0x0019C184
		private void cmdKiemTraSoLuong_Click(object sender, EventArgs e)
		{
			if (this.InValiKiemTraDonThuoc())
			{
				Utility.ShowMsg("Bạn có thể xác nhận phiếu lĩnh thuốc của bệnh nhân\n Mời bạn phát thuốc", "Thông báo", MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0019DFB4 File Offset: 0x0019C1B4
		private bool InValiKiemTraDonThuoc()
		{
			bool result;
			try
			{
				if (!this.radChuaXacNhan.Checked && !this.grdPres.GetDataRows().Any<GridEXRow>())
				{
					result = false;
				}
				else
				{
					string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdPres, "id_loaidoituong_kcb");
					string text = Utility.sDbnull(this.grdPres.GetValue("id_phieu_dct"), "0");
					string valueFromGridColumn2 = Utility.GetValueFromGridColumn(this.grdPres, "dathanhtoan");
					long value = (long)Utility.Int32Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
					string maluotkham = Utility.sDbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.MaLuotkham));
					string arg = Utility.sDbnull(this.grdPres.GetValue(KcbDanhsachBenhnhan.Columns.TenBenhnhan));
					DataSet dataSet = SPs.KcbNgoaitruKiemtraCapphatthuoc(new long?(value), maluotkham).GetDataSet();
					if (dataSet.Tables[0].Rows.Count <= 0)
					{
						Utility.ShowMsg(string.Format("Đơn thuốc của bệnh nhân {0} không tồn tại nữa! Bạn cần tìm kiếm lại thông tin đơn thuốc", arg));
						this.log.Trace(string.Format("Đơn thuốc của bệnh nhân {0} không tồn tại nữa! Bạn cần tìm kiếm lại thông tin đơn thuốc", arg));
						result = false;
					}
					else if (dataSet.Tables[1].Rows.Count > 0)
					{
						Utility.ShowMsg(string.Format("Đơn thuốc của bệnh nhân {0} đã được cấp phát!", arg));
						this.log.Trace(string.Format("Đơn thuốc của bệnh nhân {0} đã được cấp phát!", arg));
						result = false;
					}
					else
					{
						if (valueFromGridColumn == "1")
						{
							if (dataSet.Tables[2].Rows.Count > 0)
							{
								Utility.ShowMsg(string.Format("Đối tượng bệnh nhân Dịch vụ đang chọn chưa thanh toán đơn thuốc nên bạn không thể thực hiện cấp phát.\nĐề nghị bệnh nhân đi nộp tiền thanh toán trước khi quay lại lĩnh thuốc", new object[0]));
								return false;
							}
						}
						else if (dataSet.Tables[2].Rows.Count <= 0)
						{
							Utility.ShowMsg(string.Format("Đối tượng bệnh nhân BHYT đang chọn chưa in phôi BHYT nên bạn không thể thực hiện cấp phát thuốc.\nĐề nghị bệnh nhân đến quầy thanh toán in phôi BHYT trước khi quay lại lĩnh thuốc", new object[0]));
							return false;
						}
						if (valueFromGridColumn == "0")
						{
							if (dataSet.Tables[3].Rows.Count > 0)
							{
								Utility.ShowMsg(string.Format("Trong đơn thuốc có thuốc chưa được thanh toán hết bản ghi.\nĐề nghị bệnh nhân đến quầy thanh toán để xem lại số lượng thuốc cấp phát", new object[0]));
								return false;
							}
						}
						foreach (object obj in this._mDtDataPresDetail.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							long id_donthuoc = (long)Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdDonthuoc]);
							int id_thuoc = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc]);
							string arg2 = Utility.sDbnull(dataRow["tenthuoc_bietduoc"]);
							int idkho = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdKho]);
							int num = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuockho]);
							decimal d = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]);
							decimal d2 = CommonLoadDuoc.SoLuongTonTrongKho(id_donthuoc, idkho, id_thuoc, (long)num, new int?(0), 0);
							if (d2 < d)
							{
								Utility.ShowMsg(string.Format("Bạn không thể xác nhận đơn thuốc, Vì thuốc :{0} số lượng tồn hiện tại trong kho không đủ\n Mời bạn xem lại số lượng", arg2));
								Utility.GonewRowJanus(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdThuoc, id_thuoc.ToString());
								return false;
							}
						}
						result = true;
					}
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0019E38C File Offset: 0x0019C58C
		private void grdPres_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0019E398 File Offset: 0x0019C598
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._HisDuocProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi" + ex.Message);
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0019E3F0 File Offset: 0x0019C5F0
		private void LoadLayout()
		{
			string path = this.GetLayoutDirectory() + "\\GridEXLayout.gxl";
			if (File.Exists(path))
			{
				FileStream fileStream = new FileStream(path, FileMode.Open);
				this.grdPresDetail.LoadLayoutFile(fileStream);
				fileStream.Close();
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0019E43C File Offset: 0x0019C63C
		private string GetLayoutDirectory()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Application.ExecutablePath).Parent;
			directoryInfo = new DirectoryInfo(directoryInfo.FullName + "\\LayoutData");
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return directoryInfo.FullName;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0019E48B File Offset: 0x0019C68B
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.grdPres_SelectionChanged(this.grdPres, e);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0019E49C File Offset: 0x0019C69C
		private void cmdHuyDonThuoc_Click(object sender, EventArgs e)
		{
			if (Utility.AcceptQuestion("Bạn có muốn thực hiện hủy phát thuốc cho bệnh nhân \n Dữ liệu hủy sẽ được trả lại kho phát thuốc", "Thông báo", true))
			{
				if (this.InValiHuyDonthuoc())
				{
					frm_NhaplydoHuy frm_NhaplydoHuy = new frm_NhaplydoHuy("LYDOHUYXACNHAN", "HỦY XÁC NHẬN ĐƠN THUỐC", "Chọn lý do hủy xác nhận trước khi thực hiện...", "Lý do hủy", "Ngày hủy");
					frm_NhaplydoHuy.ShowDialog();
					if (!frm_NhaplydoHuy.m_blnCancel)
					{
						int num = Utility.Int32Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
						short id_kho = Utility.Int16Dbnull(this._mDtDataPresDetail.Rows[0][KcbDonthuocChitiet.Columns.IdKho]);
						this.dtNgayPhatThuoc.Value = globalVariables.SysDate;
						try
						{
							ActionResult actionResult = new XuatThuoc().HuyXacNhanDonThuocBN((long)num, (int)id_kho, frm_NhaplydoHuy.ngay_thuchien, frm_NhaplydoHuy.ten);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 != ActionResult.Error)
							{
								if (actionResult2 != ActionResult.Success)
								{
									if (actionResult2 == (ActionResult)17)
									{
										Utility.ShowMsg("Một trong các thuốc bạn chọn đã được sử dụng nên bạn không thể thực hiện hủy xác nhận", "thông báo", MessageBoxIcon.Asterisk);
									}
								}
								else
								{
									this.UpdateHuyHasConfirm();
									THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Hủy phát thuốc của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1}. Đơn thuốc {2} bởi {3}", new object[]
									{
										Utility.sDbnull(this.grdPres.CurrentRow.Cells["ma_luotkham"].Value),
										Utility.sDbnull(this.grdPres.CurrentRow.Cells["id_benhnhan"].Value),
										Utility.sDbnull(this.grdPres.CurrentRow.Cells["id_donthuoc"].Value),
										globalVariables.UserName
									}), action.Delete, "UI");
									Utility.ShowMsg("Bạn thực hiện việc hủy phát thuốc thành công", "thông báo", MessageBoxIcon.Asterisk);
								}
							}
							else
							{
								Utility.ShowMsg("Lỗi trong quá trình hủy phát thuốc cho bệnh nhân", "Thông báo", MessageBoxIcon.Hand);
							}
						}
						catch (Exception ex)
						{
							Utility.ShowMsg("Lỗi trong quá trình hủy đơn thuốc" + ex.Message);
						}
					}
				}
			}
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0019E848 File Offset: 0x0019CA48
		private KcbDonthuocChitiet[] CreatePresDetail()
		{
			int num = 0;
			IEnumerable<bool> source = from chitiet in this.grdPresDetail.GetDataRows()
			let y = chitiet.RowType == RowType.Record
			select y;
			int num2 = source.Count<bool>();
			KcbDonthuocChitiet[] array = new KcbDonthuocChitiet[num2];
			foreach (GridEXRow gridEXRow in this.grdPresDetail.GetDataRows())
			{
				array[num] = new KcbDonthuocChitiet();
				array[num].IdDonthuoc = (long)Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value);
				array[num].IdThuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value);
				array[num].IdChitietdonthuoc = (long)Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value);
				array[num].IdKho = new int?(Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdKho].Value));
				array[num].DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value);
				array[num].PhuThu = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.PhuThu].Value));
				array[num].SoLuong = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.SoLuong].Value);
				array[num].MotaThem = Utility.sDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.MotaThem].Value);
				array[num].ChidanThem = Utility.sDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.ChidanThem].Value);
				array[num].CachDung = Utility.sDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.CachDung].Value);
				array[num].DonviTinh = Utility.sDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonviTinh].Value);
				array[num].SoluongDung = Utility.sDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.SoluongDung].Value);
				array[num].SolanDung = Utility.sDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.SolanDung].Value);
				array[num].IdThanhtoan = new int?(Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThanhtoan].Value));
				array[num].TuTuc = new byte?(Utility.ByteDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.TuTuc].Value));
				num++;
			}
			return array;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0019EB3C File Offset: 0x0019CD3C
		private bool InValiXoaThongTin()
		{
			bool result;
			if (this.grdPresDetail.GetDataRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi để thực hiện việc xóa thông tin đơn thuốc", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
				{
					SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Bản ghi đã thanh toán, bạn không thể xóa thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
						return false;
					}
				}
				foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
				{
					SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(1).And(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Bạn phải chọn những bản ghi chưa xác nhận", "Thông báo", MessageBoxIcon.Exclamation);
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0019ECDB File Offset: 0x0019CEDB
		private void radTatCa_CheckedChanged(object sender, EventArgs e)
		{
			this.RowFilterView();
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0019ECE5 File Offset: 0x0019CEE5
		private void radChuaXacNhan_CheckedChanged(object sender, EventArgs e)
		{
			this.RowFilterView();
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0019ECEF File Offset: 0x0019CEEF
		private void radDaXacNhan_CheckedChanged(object sender, EventArgs e)
		{
			this.RowFilterView();
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0019ECFC File Offset: 0x0019CEFC
		private void txtPID_KeyDown_1(object sender, KeyEventArgs e)
		{
			if (this.txtPID.Text.Trim() != "" && Utility.Int32Dbnull(this.txtPID.Text) > 0)
			{
				if (e.KeyCode == Keys.Return)
				{
					try
					{
						string text = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtPID.Text, 0), "000000");
						this.txtPID.Text = text;
						int value = -1;
						this._mDtDataDonThuoc = SPs.ThuocTimkiemdonthuocCapphatngoaitru(new int?(-1), this.txtPID.Text, "", "ALL", "01/01/1900", "01/01/1900", new int?(value), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), this.kieuthuoc_vt).GetDataSet().Tables[0];
						Utility.SetDataSourceForDataGridEx(this.grdPres, this._mDtDataDonThuoc, true, true, "1=1", "ten_benhnhan asc");
						this.RowFilterView();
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
						this.ModifyCommand();
					}
				}
			}
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0019EE7C File Offset: 0x0019D07C
		private void GetChanDoan(string icdChinh, string idcPhu, ref string icdName, ref string icdCode)
		{
			try
			{
				List<string> paramValue = icdChinh.Split(new char[]
				{
					','
				}).ToList<string>();
				DmucBenhCollection dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					icdName = icdName + dmucBenh.TenBenh + "; ";
					icdCode = icdCode + dmucBenh.MaBenh + "; ";
				}
				paramValue = idcPhu.Split(new char[]
				{
					','
				}).ToList<string>();
				dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh2 in dmucBenhCollection)
				{
					icdName = icdName + dmucBenh2.TenBenh + "; ";
					icdCode = icdCode + dmucBenh2.MaBenh + "; ";
				}
				if (icdName.Trim() != "")
				{
					icdName = icdName.Substring(0, icdName.Length - 1);
				}
				if (icdCode.Trim() != "")
				{
					icdCode = icdCode.Substring(0, icdCode.Length - 1);
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0019F0A4 File Offset: 0x0019D2A4
		private void cmdPrintPres_Click(object sender, EventArgs e)
		{
			try
			{
				long num = (long)Utility.Int32Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
				string maluotkham = Utility.sDbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.MaLuotkham));
				DataSet dataSet = SPs.KcbNgoaitruKiemtraCapphatthuoc(new long?(num), maluotkham).GetDataSet();
				if (dataSet.Tables[1].Rows.Count > 0)
				{
					DataTable dataTable = this._kcbKedonthuoc.LaythongtinDonthuoc_In(Utility.Int32Dbnull(num));
					Utility.AddColumToDataTable(ref dataTable, "trangthai_indon", typeof(string));
					Utility.AddColumToDataTable(ref dataTable, "BarCode", typeof(byte[]));
					Utility.CreateBarcodeData(ref dataTable, num.ToString(CultureInfo.InvariantCulture));
					string text = "";
					string value = "";
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						this.GetChanDoan(Utility.sDbnull(dataTable.Rows[0]["mabenh_chinh"], ""), Utility.sDbnull(dataTable.Rows[0]["mabenh_phu"], ""), ref text, ref value);
					}
					if (dataTable != null)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							dataRow["chan_doan"] = ((Utility.sDbnull(dataRow["chan_doan"]).Trim() == "") ? text : (Utility.sDbnull(dataRow["chan_doan"]) + ";" + text));
							dataRow["ma_icd"] = value;
							dataRow["trangthai_indon"] = "Đơn thuốc đã cấp phát";
						}
						dataTable.AcceptChanges();
						THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA5.xml");
						Utility.UpdateLogotoDatatable(ref dataTable);
						string text2 = "A5";
						if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
						{
							text2 = "A4";
						}
						string pVal = "";
						string path = "";
						string text3 = text2;
						string mv_sReportCode;
						ReportDocument report;
						if (text3 != null)
						{
							if (text3 == "A5")
							{
								mv_sReportCode = "thamkham_InDonthuocA5";
								report = Utility.GetReport("thamkham_InDonthuocA5", ref pVal, ref path);
								goto IL_2CF;
							}
							if (text3 == "A4")
							{
								mv_sReportCode = "thamkham_InDonthuocA4";
								report = Utility.GetReport("thamkham_InDonthuocA4", ref pVal, ref path);
								goto IL_2CF;
							}
						}
						mv_sReportCode = "thamkham_InDonthuocA5";
						report = Utility.GetReport("thamkham_InDonthuocA5", ref pVal, ref path);
						IL_2CF:
						if (report != null)
						{
							Utility.WaitNow(this);
							ReportDocument reportDocument = report;
							frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN THUỐC BỆNH NHÂN", reportDocument, true, true);
							try
							{
								frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
								frmPrintPreview.mv_sReportCode = mv_sReportCode;
								reportDocument.SetDataSource(dataTable);
								Utility.SetParameterValue(reportDocument, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(reportDocument, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(reportDocument, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(reportDocument, "Phone", globalVariables.Branch_Phone);
								Utility.SetParameterValue(reportDocument, "ReportTitle", pVal);
								Utility.SetParameterValue(reportDocument, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
								Utility.SetParameterValue(reportDocument, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
								frmPrintPreview.crptViewer.ReportSource = reportDocument;
								if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
								{
									frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
									frmPrintPreview.ShowDialog();
								}
								else
								{
									frmPrintPreview.addTrinhKy_OnFormLoad();
									reportDocument.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
									reportDocument.PrintToPrinter(1, false, 0, 0);
								}
								Utility.DefaultNow(this);
							}
							catch (Exception ex)
							{
								Utility.DefaultNow(this);
								Utility.ShowMsg("Lỗi: " + ex.Message);
							}
						}
					}
				}
				else
				{
					Utility.ShowMsg("Đơn thuốc chưa cấp phát! \n Nên bạn không thể in được đơn thuốc");
				}
			}
			catch (Exception ex2)
			{
				Utility.ShowMsg("Lỗi:" + ex2.Message);
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0019F57C File Offset: 0x0019D77C
		private void cmdcauhinh_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._MayInProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi" + ex.Message);
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0019F5D4 File Offset: 0x0019D7D4
		private void cmdChuyenLoThuoc_Click(object sender, EventArgs e)
		{
			int id_kho = Utility.Int32Dbnull(this.grdPresDetail.GetValue("id_kho"));
			int id_thuockho = Utility.Int32Dbnull(this.grdPresDetail.GetValue("id_thuockho"));
			int id_thuoc = Utility.Int32Dbnull(this.grdPresDetail.GetValue("id_thuoc"));
			double sl_ke = Utility.DoubletoDbnull(this.grdPresDetail.GetValue("so_luong"));
			double dongia = Utility.DoubletoDbnull(this.grdPresDetail.GetValue("don_gia"));
			double phuthu = Utility.DoubletoDbnull(this.grdPresDetail.GetValue("phu_thu"));
			int num = Utility.Int32Dbnull(this.grdPresDetail.GetValue("id_chitietdonthuoc"));
			string patient_code = Utility.sDbnull(this.grdPres.GetValue("ma_luotkham"));
			string tenthuoc = Utility.sDbnull(this.grdPresDetail.GetValue("tenthuoc_bietduoc"));
			KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(Utility.Int32Dbnull(num));
			if (kcbDonthuocChitiet != null && Utility.Int32Dbnull(kcbDonthuocChitiet.TrangthaiTonghop, 0) == 0)
			{
				KcbDonthuoc objPrescriptiond = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Utility.Int32Dbnull(kcbDonthuocChitiet.IdDonthuoc));
				new frm_DanhSachLoThuoc
				{
					id_kho = id_kho,
					id_thuockho = id_thuockho,
					id_thuoc = id_thuoc,
					sl_ke = sl_ke,
					iddonthuocct = num,
					patient_code = patient_code,
					tenthuoc = tenthuoc,
					dongia = dongia,
					phuthu = phuthu,
					objPrescriptiondetail = kcbDonthuocChitiet,
					objPrescriptiond = objPrescriptiond
				}.ShowDialog();
			}
			try
			{
				if (this.grdPres.CurrentRow != null && this.grdPres.CurrentRow.RowType == RowType.Record)
				{
					this.Pres_ID = Utility.Int32Dbnull(this.grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
					id_kho = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdKho));
					this.GetDataPresDetail();
				}
				else
				{
					this.grdPresDetail.DataSource = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			this.ModifyCommand();
		}

		// Token: 0x04001673 RID: 5747
		private int Distance = 488;

		// Token: 0x04001674 RID: 5748
		private Logger log;

		// Token: 0x04001675 RID: 5749
		private string _fileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistancefrm_PhieuXuatBN.txt", new object[0]));

		// Token: 0x04001676 RID: 5750
		private DataTable _mDtDataDonThuoc = new DataTable();

		// Token: 0x04001677 RID: 5751
		private DataTable _mDtDataPresDetail = new DataTable();

		// Token: 0x04001678 RID: 5752
		private string kieuthuoc_vt = "THUOC";

		// Token: 0x04001679 RID: 5753
		private DataTable m_dtKhothuoc = new DataTable();

		// Token: 0x0400167A RID: 5754
		private int Pres_ID = -1;

		// Token: 0x0400167B RID: 5755
		private readonly KCB_KEDONTHUOC _kcbKedonthuoc = new KCB_KEDONTHUOC();
	}
}
