using System;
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
using VNS.HIS.DAL;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x02000042 RID: 66
	public partial class frm_BHYT_baocao_tonghop_chiphitangthem : Form
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x0007CC04 File Offset: 0x0007AE04
		public frm_BHYT_baocao_tonghop_chiphitangthem()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0007CC7C File Offset: 0x0007AE7C
		private void frm_thongke_danhsachbenhnhanh_sieuam_Load(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, dataTable, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in dataTable.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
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

		// Token: 0x060003F0 RID: 1008 RVA: 0x0007CD58 File Offset: 0x0007AF58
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

		// Token: 0x060003F1 RID: 1009 RVA: 0x0007CFEC File Offset: 0x0007B1EC
		private void radTatca_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0007CFF0 File Offset: 0x0007B1F0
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

		// Token: 0x040006DF RID: 1759
		private string Args = "ALL";

		// Token: 0x040006E0 RID: 1760
		private string reportname = "";

		// Token: 0x040006E1 RID: 1761
		private string tieude = "";
	}
}
