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

namespace VNS.HIS.UI.Forms.Baocao.BaocaoNoitru
{
	// Token: 0x02000058 RID: 88
	public partial class Frm_Sokhambenh_NoiTru : Form
	{
		// Token: 0x060005AB RID: 1451 RVA: 0x000BFB20 File Offset: 0x000BDD20
		public Frm_Sokhambenh_NoiTru()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000BFB84 File Offset: 0x000BDD84
		public Frm_Sokhambenh_NoiTru(string sThamSo)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.thamso = sThamSo;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x000BFC34 File Offset: 0x000BDE34
		private void Initevents()
		{
			this.cmdExit.Click += this.cmdExit_Click;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x000BFC4F File Offset: 0x000BDE4F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000BFC88 File Offset: 0x000BDE88
		private void Frm_Sokhambenh_NoiTru_Load(object sender, EventArgs e)
		{
			try
			{
				this.Autocompletenhanvien();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				this.dtNgayInPhieu.Value = globalVariables.SysDate;
				this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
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

		// Token: 0x060005B0 RID: 1456 RVA: 0x000BFEA8 File Offset: 0x000BE0A8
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

		// Token: 0x060005B1 RID: 1457 RVA: 0x000C0174 File Offset: 0x000BE374
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x000C01A8 File Offset: 0x000BE3A8
		private void Frm_Sokhambenh_NoiTru_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060005B3 RID: 1459 RVA: 0x000C0210 File Offset: 0x000BE410
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				this._dtData = SPs.BaocaoThongkeSonoitru(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.txtNhanvientiepdon.txtMyID, -1)), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), this.thamso, new int?((int)Utility.Int16Dbnull(this.cboTinhTrang.SelectedValue, -1))).GetDataSet().Tables[0];
				if (this._dtData.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, true, true, "1=1", "");
					string pathExcel = Utility.GetPathExcel("baocao_thongke_sokhambenh_noitru");
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dtData = this._dtData;
					int num = 9;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Tình trạng :{3}", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex >= 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.cboTinhTrang.SelectedIndex > 0) ? Utility.sDbnull(this.cboKhoa.Text) : "Tất cả"
					});
					xlsheet[4, num2].SetValue(Convert.ToString(value), HamDungChung.styleStringCenter(c1XLBook));
					for (int i = 0; i < dtData.Rows.Count; i++)
					{
						xlsheet[num, num2].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToString(dtData.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dtData.Rows[i]["tuoinam"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(dtData.Rows[i]["tuoinu"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(dtData.Rows[i]["IsCongNhanVienChuc"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(dtData.Rows[i]["Isbhyt"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(dtData.Rows[i]["thanh_thi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(dtData.Rows[i]["nong_thon"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(dtData.Rows[i]["Nho12thang"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToString(dtData.Rows[i]["tu1den15tuoi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToString(dtData.Rows[i]["nghe_nghiep"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToString(dtData.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToString(dtData.Rows[i]["noi_gioithieu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToString(dtData.Rows[i]["ngay_vaovien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToString(dtData.Rows[i]["ngay_chuyenvien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToString(dtData.Rows[i]["ngay_ravien"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 16].SetValue(Convert.ToString(dtData.Rows[i]["tu_vong"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 17].SetValue(Convert.ToString(dtData.Rows[i]["tu_vong_24h"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 18].SetValue(Convert.ToString(dtData.Rows[i]["chandoantuyenduoi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 19].SetValue(Convert.ToString(dtData.Rows[i]["ten_benh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 20].SetValue(Convert.ToString(dtData.Rows[i]["chandoan_khoa_dtri"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 21].SetValue(Convert.ToString(dtData.Rows[i]["chandoan_khoa_giaiphau"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 22].SetValue(Convert.ToString(dtData.Rows[i]["khoi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 23].SetValue(Convert.ToString(dtData.Rows[i]["do_giam"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 24].SetValue(Convert.ToString(dtData.Rows[i]["nang_hon"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 25].SetValue(Convert.ToString(dtData.Rows[i]["khong_thay_doi"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 26].SetValue(Convert.ToString(dtData.Rows[i]["songay_dieutri"]), HamDungChung.styleStringLeft(c1XLBook));
						num++;
					}
					string str = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_thongke_sokhambenh_noitru" + str + ".xls");
					Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\baocao_thongke_sokhambenh_noitru" + str + ".xls"));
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

		// Token: 0x060005B4 RID: 1460 RVA: 0x000C0A78 File Offset: 0x000BEC78
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = SPs.BaocaoThongkeSonoitru(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.txtNhanvientiepdon.txtMyID, -1)), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), this.thamso, new int?((int)Utility.Int16Dbnull(this.cboTinhTrang.SelectedValue, -1))).GetDataSet().Tables[0];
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

		// Token: 0x04000A18 RID: 2584
		private readonly string thamso = "";

		// Token: 0x04000A19 RID: 2585
		public DataTable _dtData = new DataTable();

		// Token: 0x04000A1A RID: 2586
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x04000A1B RID: 2587
		private string reportname = "";

		// Token: 0x04000A1C RID: 2588
		private string tieude = "";
	}
}
