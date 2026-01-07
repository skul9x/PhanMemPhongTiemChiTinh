using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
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
	// Token: 0x02000057 RID: 87
	public partial class frm_sokhambenh : Form
	{
		// Token: 0x0600059A RID: 1434 RVA: 0x000BD2E0 File Offset: 0x000BB4E0
		public frm_sokhambenh(string sThamSo)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.thamso = sThamSo;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000BD390 File Offset: 0x000BB590
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000BD420 File Offset: 0x000BB620
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				this.Autocompletenhanvien();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Any<DataRow>())
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000BD600 File Offset: 0x000BB800
		private void Autocompletenhanvien()
		{
			DataTable dataTable = SPs.DmucLaydanhsachNhanvienTiepdon().GetDataSet().Tables[0];
			try
			{
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucNhanvien.Columns.TenNhanvien].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucNhanvien.Columns.TenNhanvien].ToString().Trim());
						string text2 = dataRow[DmucNhanvien.Columns.UserName].ToString().Trim();
						string[] source = text.ToLower().Split(new char[]
						{
							' '
						});
						string str = (from word in source
						where word.Trim() != ""
						select word).Aggregate("", (string current, string word) => current + word + " ");
						text2 += str;
						text2 = (from word in source
						where word.Trim() != ""
						select word).Aggregate(text2, (string current, string word) => current + word.Substring(0, 1));
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				if (dataTable != null)
				{
					EnumerableRowCollection<string> source2 = from p in dataTable.AsEnumerable()
					select string.Concat(new object[]
					{
						p[DmucNhanvien.Columns.IdNhanvien],
						"#",
						Utility.sDbnull(p[DmucNhanvien.Columns.UserName], ""),
						"@",
						p.Field(DmucNhanvien.Columns.TenNhanvien),
						"@",
						p.Field("shortcut")
					});
					List<string> autoCompleteList = source2.ToList<string>();
					this.txtNhanvientiepdon.AutoCompleteList = autoCompleteList;
				}
				this.txtNhanvientiepdon.TextAlign = HorizontalAlignment.Center;
				this.txtNhanvientiepdon.CaseSensitive = false;
				this.txtNhanvientiepdon.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000BD8CC File Offset: 0x000BBACC
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x000BD900 File Offset: 0x000BBB00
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

		// Token: 0x060005A0 RID: 1440 RVA: 0x000BD965 File Offset: 0x000BBB65
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x000BD970 File Offset: 0x000BBB70
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = SPs.BaocaoThongkeSokhambenh(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.txtNhanvientiepdon.txtMyID, -1)), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), this.thamso, new int?((int)Utility.Int16Dbnull(this.cboTinhTrang.SelectedValue, -1))).GetDataSet().Tables[0];
				if (this._dtData.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("baocao_thongke_sokhambenh");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dtData = this._dtData;
					int num = 7;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3} - Người tiếp đón: {4}", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả",
						(this.txtNhanvientiepdon.MyCode == "-1") ? "Tất cả" : this.txtNhanvientiepdon.Text
					});
					xlsheet[3, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					for (int i = 0; i < dtData.Rows.Count; i++)
					{
						if (i == 0)
						{
							xlsheet[num, num2].SetValue(string.Format("{0} {1}", "Ngày: ", Convert.ToString(dtData.Rows[i]["ngay_tiepdon"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
						}
						else if (dtData.Rows[i]["ngay_tiepdon"].ToString() != dtData.Rows[i - 1]["ngay_tiepdon"].ToString())
						{
							xlsheet[num, num2].SetValue(string.Format("{0} {1}", "Ngày: ", Convert.ToString(dtData.Rows[i]["ngay_tiepdon"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num++;
						}
						xlsheet[num, num2].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToString(dtData.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dtData.Rows[i]["nam_sinh_nam"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(dtData.Rows[i]["nam_sinh_nu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(dtData.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(dtData.Rows[i]["mathe_bhyt"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(dtData.Rows[i]["noi_gioithieu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(dtData.Rows[i]["chandoan_tuyenduoi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(dtData.Rows[i]["ten_benh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToString(dtData.Rows[i]["ChiDinhVaDieuTri"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToString(dtData.Rows[i]["Vaovien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToString(dtData.Rows[i]["Tuyentren"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToString(dtData.Rows[i]["Tuyenduoi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToString(dtData.Rows[i]["NgoaiTru"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToString(dtData.Rows[i]["Venha"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToString(dtData.Rows[i]["Thuthuat"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 16].SetValue(Convert.ToString(dtData.Rows[i]["KhamChuyenkhoa"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 17].SetValue(Convert.ToString(dtData.Rows[i]["ten_nhanvien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 18].SetValue(Convert.ToString(dtData.Rows[i]["Doituongthuphi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 19].SetValue(Convert.ToString(dtData.Rows[i]["Doituongmienphi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 20].SetValue(Convert.ToString(dtData.Rows[i]["DoituongCapCuu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 21].SetValue(Convert.ToString(dtData.Rows[i]["ngay_tiepdon"]), HamDungChung.styleStringLeft(c1XLBook));
						num++;
					}
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_thongke_sokhambenh" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_thongke_sokhambenh" + str + ".xls"));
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

		// Token: 0x060005A2 RID: 1442 RVA: 0x000BE1EC File Offset: 0x000BC3EC
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = SPs.BaocaoThongkeSokhambenh(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.txtNhanvientiepdon.txtMyID, -1)), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), this.thamso, new int?((int)Utility.Int16Dbnull(this.cboTinhTrang.SelectedValue, -1))).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
			THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thongke_sokhambenh.XML");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref this._dtData);
				this.reportname = "baocao_thongke_sokhambenh";
				string val = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Khoa KCB :{3} - Người tiếp đón: {4}", new object[]
				{
					this.dtFromDate.Text,
					this.dtToDate.Text,
					(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
					(this.cboKhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả",
					(this.txtNhanvientiepdon.MyCode == "-1") ? "Tất cả" : this.txtNhanvientiepdon.Text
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

		// Token: 0x040009F3 RID: 2547
		private readonly string thamso = "";

		// Token: 0x040009F4 RID: 2548
		public DataTable _dtData = new DataTable();

		// Token: 0x040009F5 RID: 2549
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040009F6 RID: 2550
		private string reportname = "";

		// Token: 0x040009F7 RID: 2551
		private string tieude = "";
	}
}
