using System;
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
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x0200004F RID: 79
	public partial class frm_baocaochidinh_hangngay : Form
	{
		// Token: 0x06000522 RID: 1314 RVA: 0x000ADBE0 File Offset: 0x000ABDE0
		public frm_baocaochidinh_hangngay(string kieukham)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x000ADC8C File Offset: 0x000ABE8C
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x000ADCF0 File Offset: 0x000ABEF0
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x000ADD48 File Offset: 0x000ABF48
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x000ADD7C File Offset: 0x000ABF7C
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

		// Token: 0x06000527 RID: 1319 RVA: 0x000ADDE1 File Offset: 0x000ABFE1
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x000ADDEC File Offset: 0x000ABFEC
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = SPs.BaoCaoChiDinhHangNgay(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.cboTinhTrang.SelectedValue, -1))).GetDataSet().Tables[0];
				if (this._dtData.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("BAOCAO_HANGNGAY");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dtData = this._dtData;
					int num = 5;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Trạng thái :{3} ", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cboTinhTrang.SelectedIndex > 0) ? Utility.sDbnull(this.cboTinhTrang.Text) : "Tất cả"
					});
					xlsheet[3, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					for (int i = 0; i < dtData.Rows.Count; i++)
					{
						if (i == 0)
						{
							xlsheet[num, num2].SetValue(Convert.ToString(dtData.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
						}
						else if (dtData.Rows[i]["DoiTuong"].ToString() != dtData.Rows[i - 1]["DoiTuong"].ToString())
						{
							xlsheet[num, num2].SetValue(Convert.ToString(dtData.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
						}
						xlsheet[num, num2].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToInt64(dtData.Rows[i]["id_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dtData.Rows[i]["ma_luotkham"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(dtData.Rows[i]["ten_benhnhan"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(dtData.Rows[i]["nam_sinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(dtData.Rows[i]["gioitinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(dtData.Rows[i]["mathe_bhyt"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(dtData.Rows[i]["gt_the_tu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(dtData.Rows[i]["gt_the_den"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToString(dtData.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToString(dtData.Rows[i]["mabenh_chinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToString(dtData.Rows[i]["mabenh_phu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToString(dtData.Rows[i]["ma_kcbbd"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToString(dtData.Rows[i]["ngay_vao"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToString(dtData.Rows[i]["ngay_ra"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(dtData.Rows[i]["tong_tien"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(dtData.Rows[i]["t_bhyt_chitra"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(dtData.Rows[i]["t_bnhan_chitra"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 18].SetValue(Convert.ToString(dtData.Rows[i]["loai_kcb"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 19].SetValue(Convert.ToString(dtData.Rows[i]["loai_dichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 20].SetValue(Convert.ToString(dtData.Rows[i]["ma_dichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 21].SetValue(Convert.ToString(dtData.Rows[i]["ten_dichvu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 22].SetValue(Convert.ToDecimal(dtData.Rows[i]["so_luong"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 23].SetValue(Convert.ToDecimal(dtData.Rows[i]["don_gia"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 24].SetValue(Convert.ToDecimal(dtData.Rows[i]["thanh_tien"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 25].SetValue(Convert.ToDecimal(dtData.Rows[i]["bhyt_chitra"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 26].SetValue(Convert.ToDecimal(dtData.Rows[i]["bnhan_chitra"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 27].SetValue(Convert.ToString(dtData.Rows[i]["ngay_thanhtoan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 28].SetValue(Convert.ToString(dtData.Rows[i]["ten_dung_tuyen"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 29].SetValue(Convert.ToString(dtData.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft(c1XLBook));
						num++;
					}
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\BAOCAO_HANGNGAY" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\BAOCAO_HANGNGAY" + str + ".xls"));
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

		// Token: 0x06000529 RID: 1321 RVA: 0x000AE7BC File Offset: 0x000AC9BC
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = SPs.BaoCaoChiDinhHangNgay(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.cboTinhTrang.SelectedValue, -1))).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
			THU_VIEN_CHUNG.CreateXML(this._dtData, "BAOCAO_HANGNGAY.XML");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref this._dtData);
				this.reportname = "BAOCAO_HANGNGAY";
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Trạng thái :{3} ", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboTinhTrang.SelectedIndex > 0) ? Utility.sDbnull(this.cboTinhTrang.Text) : "Tất cả"
				});
				ReportDocument report = Utility.GetReport(this.reportname, ref this.tieude, ref this.reportname);
				if (report != null)
				{
					string val2 = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						val2 = globalVariables.UserName;
					}
					try
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._dtData.Rows.Count > 0);
						report.SetDataSource(this._dtData);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = this.reportname;
						report.SetParameterValue("StaffName", val2);
						report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
						report.SetParameterValue("BranchName", globalVariables.Branch_Name);
						report.SetParameterValue("Address", globalVariables.Branch_Address);
						report.SetParameterValue("FromDateToDate", val);
						report.SetParameterValue("sTitleReport", this.tieude);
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

		// Token: 0x0600052A RID: 1322 RVA: 0x000AEAF0 File Offset: 0x000ACCF0
		private void cboXuatTrenLuoi_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = SPs.BaoCaoChiDinhHangNgay(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.cboTinhTrang.SelectedValue, -1))).GetDataSet().Tables[0];
				if (this._dtData.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("BAOCAO_HANGNGAY");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dtData = this._dtData;
					int num = 5;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Trạng thái :{3} ", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cboTinhTrang.SelectedIndex > 0) ? Utility.sDbnull(this.cboTinhTrang.Text) : "Tất cả"
					});
					xlsheet[3, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					int num3 = 0;
					foreach (GridEXRow gridEXRow in this.grdList.GetDataRows())
					{
						if (num3 == 0)
						{
							xlsheet[num, num2].SetValue(Convert.ToString(gridEXRow.Cells["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
						}
						else if (dtData.Rows[num3]["DoiTuong"].ToString() != dtData.Rows[num3 - 1]["DoiTuong"].ToString())
						{
							xlsheet[num, num2].SetValue(Convert.ToString(gridEXRow.Cells["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
						}
						xlsheet[num, num2].SetValue(Convert.ToString(num3 + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToInt64(gridEXRow.Cells["id_benhnhan"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(gridEXRow.Cells["ma_luotkham"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(gridEXRow.Cells["ten_benhnhan"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(gridEXRow.Cells["nam_sinh"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(gridEXRow.Cells["gioitinh"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(gridEXRow.Cells["mathe_bhyt"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(gridEXRow.Cells["gt_the_tu"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(gridEXRow.Cells["gt_the_den"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToString(gridEXRow.Cells["dia_chi"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToString(gridEXRow.Cells["mabenh_chinh"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToString(gridEXRow.Cells["mabenh_phu"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToString(gridEXRow.Cells["ma_kcbbd"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToString(gridEXRow.Cells["ngay_vao"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToString(gridEXRow.Cells["ngay_ra"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(gridEXRow.Cells["tong_tien"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(gridEXRow.Cells["t_bhyt_chitra"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(gridEXRow.Cells["t_bnhan_chitra"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 18].SetValue(Convert.ToString(gridEXRow.Cells["loai_kcb"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 19].SetValue(Convert.ToString(gridEXRow.Cells["loai_dichvu"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 20].SetValue(Convert.ToString(gridEXRow.Cells["ma_dichvu"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 21].SetValue(Convert.ToString(gridEXRow.Cells["ten_dichvu"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 22].SetValue(Convert.ToDecimal(gridEXRow.Cells["so_luong"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 23].SetValue(Convert.ToDecimal(gridEXRow.Cells["don_gia"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 24].SetValue(Convert.ToDecimal(gridEXRow.Cells["thanh_tien"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 25].SetValue(Convert.ToDecimal(gridEXRow.Cells["bhyt_chitra"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 26].SetValue(Convert.ToDecimal(gridEXRow.Cells["bnhan_chitra"].Value), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 27].SetValue(Convert.ToString(gridEXRow.Cells["ngay_thanhtoan"].Value), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 28].SetValue(Convert.ToString(gridEXRow.Cells["ten_dung_tuyen"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 29].SetValue(Convert.ToString(gridEXRow.Cells["DoiTuong"]), HamDungChung.styleStringLeft(c1XLBook));
						num3++;
						num++;
					}
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\BAOCAO_HANGNGAY" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\BAOCAO_HANGNGAY" + str + ".xls"));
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

		// Token: 0x040008F2 RID: 2290
		private readonly string thamso = "";

		// Token: 0x040008F3 RID: 2291
		public DataTable _dtData = new DataTable();

		// Token: 0x040008F4 RID: 2292
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040008F5 RID: 2293
		private string reportname = "";

		// Token: 0x040008F6 RID: 2294
		private string tieude = "";
	}
}
