using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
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
	// Token: 0x02000043 RID: 67
	public partial class frm_BHYT_baocao_dongchitra : Form
	{
		// Token: 0x060003F6 RID: 1014 RVA: 0x0007E14C File Offset: 0x0007C34C
		public frm_BHYT_baocao_dongchitra()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0007E1C4 File Offset: 0x0007C3C4
		private void frm_BHYT_baocao_dongchitra_Load(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, dataTable, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in dataTable.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				this.txtNhanvien.Init("-1");
				if (source.Any<DataRow>())
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				this.dtFromDate.Value = (this.dtToDate.Value = (this.dtNgayInPhieu.Value = DateTime.Now));
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0007E2B0 File Offset: 0x0007C4B0
		private void cmdInPhieu_Click(object sender, EventArgs e)
		{
			int value = -1;
			DataTable dataTable = SPs.BhytBaocaoDongchitra(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), Utility.sDbnull(this.cboKhoa.SelectedValue, "KKB"), new int?((int)globalVariables.gv_intIDNhanvien), new int?(value)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdResult, dataTable, false, false, "", "");
			THU_VIEN_CHUNG.CreateXML(dataTable, "BHYT_baocao_dongchitra.XML");
			Utility.UpdateLogotoDatatable(ref dataTable);
			string text = "BHYT_baocao_dongchitra";
			string val = string.Format("Từ ngày {0} đến {1} - Khoa KCB :{2}", this.dtFromDate.Text, this.dtToDate.Text, globalVariables.MA_KHOA_THIEN);
			ReportDocument report = Utility.GetReport(text, ref this.tieude, ref this.reportname);
			if (report != null)
			{
				string val2 = globalVariables.gv_strTenNhanvien;
				if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
				{
					val2 = globalVariables.UserName;
				}
				try
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, dataTable.Rows.Count > 0);
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
					frmPrintPreview.mv_sReportCode = text;
					report.SetParameterValue("StaffName", val2);
					report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
					report.SetParameterValue("BranchName", globalVariables.Branch_Name);
					report.SetParameterValue("Address", globalVariables.Branch_Address);
					report.SetParameterValue("Phone", globalVariables.Branch_Phone);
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

		// Token: 0x060003F9 RID: 1017 RVA: 0x0007E544 File Offset: 0x0007C744
		private void radTatca_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0007E548 File Offset: 0x0007C748
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				ExcelUtlity.ExportGridEx(this.grdResult);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x040006FA RID: 1786
		private string Args = "ALL";

		// Token: 0x040006FB RID: 1787
		private string reportname = "";

		// Token: 0x040006FC RID: 1788
		private string tieude = "";
	}
}
