using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using C1.C1Excel;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x0200004D RID: 77
	public partial class frm_baocaochidinh_guimau : Form
	{
		// Token: 0x06000509 RID: 1289 RVA: 0x000A91D4 File Offset: 0x000A73D4
		public frm_baocaochidinh_guimau(string kieukham)
		{
			try
			{
				this.InitializeComponent();
				Utility.SetVisualStyle(this);
				this.thamso = kieukham;
				this.Initevents();
				this.dtNgayInPhieu.Value = globalVariables.SysDate;
				this.dtToDate.Value = (this.dtFromDate.Value = globalVariables.SysDate);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000A929C File Offset: 0x000A749C
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000A9300 File Offset: 0x000A7500
		private void AutocompleteBenhvien()
		{
			DataTable gv_dtDmucBenhVien = globalVariables.gv_dtDmucBenhVien;
			try
			{
				if (gv_dtDmucBenhVien != null)
				{
					if (!gv_dtDmucBenhVien.Columns.Contains("ShortCut"))
					{
						gv_dtDmucBenhVien.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					this.txtidbenhvienchuyen.Init(gv_dtDmucBenhVien, new List<string>
					{
						DmucBenhvien.Columns.IdBenhvien,
						DmucBenhvien.Columns.MaBenhvien,
						DmucBenhvien.Columns.TenBenhvien
					});
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000A93B8 File Offset: 0x000A75B8
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.AutocompleteBenhvien();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x000A9414 File Offset: 0x000A7614
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000A9448 File Offset: 0x000A7648
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInPhieuXN.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000A94AD File Offset: 0x000A76AD
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000A94B8 File Offset: 0x000A76B8
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = SPs.BaoCaoChiDinhGuimau(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.txtidbenhvienchuyen.MyID, -1)), this.thamso).GetDataSet().Tables[0];
				if (this._dtData.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("BAOCAO_HANGNGAY_GUIMAU");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dtData = this._dtData;
					int num = 6;
					int num2 = 0;
					string value = string.Format("Ngày thực hiện: Từ ngày {0} đến {1} - Đối tượng : {2}", this.dtFromDate.Text, this.dtToDate.Text, (this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả");
					string value2 = string.Format("Nơi gửi mẫu: {0}", (Utility.Int32Dbnull(this.txtidbenhvienchuyen.MyID, -1) > 0) ? this.txtidbenhvienchuyen.Text : "Tất cả");
					xlsheet[2, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					xlsheet[3, num2].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
					for (int i = 0; i < dtData.Rows.Count; i++)
					{
						xlsheet[num, num2].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToInt64(dtData.Rows[i]["id_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dtData.Rows[i]["ma_luotkham"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(dtData.Rows[i]["ten_benhnhan"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(dtData.Rows[i]["nam_sinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(dtData.Rows[i]["gioitinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(dtData.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(dtData.Rows[i]["mathe_bhyt"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(dtData.Rows[i]["ma_kcbbd"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToString(dtData.Rows[i]["ma_dichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToString(dtData.Rows[i]["ten_dichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dtData.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(dtData.Rows[i]["don_gia"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(dtData.Rows[i]["thanh_tien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToString(dtData.Rows[i]["ngay_thanhtoan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToString(dtData.Rows[i]["noi_guimau"]), HamDungChung.styleStringLeft(c1XLBook));
						num++;
					}
					xlsheet[num, 10].SetValue(Convert.ToString("Tổng cộng: "), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, 11].SetValue(Convert.ToDecimal(dtData.Compute("Sum(so_luong)", string.Empty)), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, 13].SetValue(Convert.ToDecimal(dtData.Compute("Sum(thanh_tien)", string.Empty)), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num + 1, 10].SetValue(Convert.ToString("Số tiền bằng chữ: "), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num + 1, 11].SetValue(Convert.ToString(new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(dtData))), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num + 3, 2].SetValue(Convert.ToString("Giám định BHYT: "), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num + 3, 6].SetValue(Convert.ToString("Kế toán thu: "), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num + 3, 9].SetValue(Convert.ToString("Kế toán trưởng: "), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num + 3, 12].SetValue(Convert.ToString("Giám đốc: "), HamDungChung.styleStringLeft(c1XLBook));
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\BAOCAO_HANGNGAY_GUIMAU" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\BAOCAO_HANGNGAY_GUIMAU" + str + ".xls"));
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu để báo cáo!");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x000A9C24 File Offset: 0x000A7E24
		private string SumOfTotal(DataTable dataTable)
		{
			return Utility.sDbnull(dataTable.Compute("SUM(THANH_TIEN)", "1=1"));
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x000A9C4C File Offset: 0x000A7E4C
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = SPs.BaoCaoChiDinhGuimau(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.txtidbenhvienchuyen.MyID, -1)), this.thamso).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
			THU_VIEN_CHUNG.CreateXML(this._dtData, "BAOCAO_HANGNGAY_GUIMAU.XML");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref this._dtData);
				this.reportname = "BAOCAO_HANGNGAY_GUIMAU";
				string val = string.Format("Ngày thực hiện: Từ ngày {0} đến {1} - Đối tượng : {2}", this.dtFromDate.Text, this.dtToDate.Text, (this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả");
				string val2 = string.Format("Nơi gửi mẫu: {0}", (Utility.Int32Dbnull(this.txtidbenhvienchuyen.MyID, -1) > 0) ? this.txtidbenhvienchuyen.Text : "Tất cả");
				ReportDocument report = Utility.GetReport(this.reportname, ref this.tieude, ref this.reportname);
				if (report != null)
				{
					string val3 = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						val3 = globalVariables.UserName;
					}
					try
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._dtData.Rows.Count > 0);
						report.SetDataSource(this._dtData);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = this.reportname;
						report.SetParameterValue("StaffName", val3);
						report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
						report.SetParameterValue("BranchName", globalVariables.Branch_Name);
						report.SetParameterValue("Address", globalVariables.Branch_Address);
						report.SetParameterValue("FromDateToDate", val);
						report.SetParameterValue("sTitleReport", this.tieude);
						report.SetParameterValue("NoiGuiMau", val2);
						report.SetParameterValue("sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						report.SetParameterValue("BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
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
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x000A9F90 File Offset: 0x000A8190
		private void cboXuatTrenLuoi_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = SPs.BaoCaoChiDinhGuimau(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.txtidbenhvienchuyen.MyID, -1)), this.thamso).GetDataSet().Tables[0];
				if (this._dtData.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("BAOCAO_HANGNGAY_GUIMAU");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dtData = this._dtData;
					int num = 6;
					int num2 = 0;
					string value = string.Format("Ngày thực hiện: Từ ngày {0} đến {1} - Đối tượng : {2}", this.dtFromDate.Text, this.dtToDate.Text, (this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả");
					string value2 = string.Format("Nơi gửi mẫu: {0}", (Utility.Int32Dbnull(this.txtidbenhvienchuyen.MyID, -1) > 0) ? this.txtidbenhvienchuyen.Text : "Tất cả");
					xlsheet[2, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					xlsheet[3, num2].SetValue(Convert.ToString(value2), HamDungChung.styleStringCenter(c1XLBook));
					int num3 = 0;
					foreach (GridEXRow gridEXRow in this.grdList.GetDataRows())
					{
						xlsheet[num, num2].SetValue(Convert.ToString(num3 + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToInt64(gridEXRow.Cells["id_benhnhan"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(gridEXRow.Cells["ma_luotkham"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(gridEXRow.Cells["ten_benhnhan"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(gridEXRow.Cells["nam_sinh"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(gridEXRow.Cells["gioitinh"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(gridEXRow.Cells["dia_chi"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(gridEXRow.Cells["mathe_bhyt"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(gridEXRow.Cells["ma_kcbbd"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToString(gridEXRow.Cells["ma_dichvu"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToString(gridEXRow.Cells["ten_dichvu"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(gridEXRow.Cells["so_luong"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(gridEXRow.Cells["don_gia"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(gridEXRow.Cells["thanh_tien"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToString(gridEXRow.Cells["ngay_thanhtoan"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToString(gridEXRow.Cells["noi_guimau"].Value), HamDungChung.styleNumber(c1XLBook));
						num3++;
						num++;
					}
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\BAOCAO_HANGNGAY_GUIMAU" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\BAOCAO_HANGNGAY_GUIMAU" + str + ".xls"));
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu để báo cáo!");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x040008B0 RID: 2224
		private string thamso = "";

		// Token: 0x040008B1 RID: 2225
		public DataTable _dtData = new DataTable();

		// Token: 0x040008B2 RID: 2226
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040008B3 RID: 2227
		private string reportname = "";

		// Token: 0x040008B4 RID: 2228
		private string tieude = "";
	}
}
