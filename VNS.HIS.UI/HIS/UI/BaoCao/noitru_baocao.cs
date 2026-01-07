using System;
using System.Data;
using System.IO;
using System.Linq;
using CrystalDecisions.CrystalReports.Engine;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000007 RID: 7
	public class noitru_baocao
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00004FB0 File Offset: 0x000031B0
		public static void Inphieunhapvien(DataTable mDtReport, string sTitleReport, DateTime ngayIn)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport("noitru_phieunhapvien", ref pVal, ref path);
			if (report != null)
			{
				THU_VIEN_CHUNG.CreateXML(mDtReport, "noitru_phieunhapvien.xml");
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, mDtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref mDtReport);
				try
				{
					report.SetDataSource(mDtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "noitru_phieunhapvien";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(ngayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					if (globalVariables.IsAdmin)
					{
						Utility.ShowMsg(ex.ToString());
					}
				}
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000050E0 File Offset: 0x000032E0
		public static void InBanCamKetPhauThuat(DataTable mDtReport, string sTitleReport, DateTime ngayIn)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport("noitru_giaycamketPT_A5", ref pVal, ref path);
			if (report != null)
			{
				THU_VIEN_CHUNG.CreateXML(mDtReport, "noitru_giaycamketPT_A5.xml");
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, mDtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref mDtReport);
				try
				{
					report.SetDataSource(mDtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "noitru_giaycamketPT_A5";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithThanhPho(ngayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					if (globalVariables.IsAdmin)
					{
						Utility.ShowMsg(ex.ToString());
					}
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00005234 File Offset: 0x00003434
		private static string TinhTong(DataTable dataTable)
		{
			return Utility.sDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(TPhieuNhapxuatthuocChitiet.ThanhTienColumn.ColumnName)));
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000052A4 File Offset: 0x000034A4
		private static string TinhTong(DataTable dataTable, string colName)
		{
			return Utility.sDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(colName)));
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000052E8 File Offset: 0x000034E8
		public static void InTricbienbanhoichan(DataTable mDtReport, string sTitleReport, DateTime ngayIn)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport("noitru_trichbienbanhoichan_A4", ref pVal, ref path);
			if (report != null)
			{
				THU_VIEN_CHUNG.CreateXML(mDtReport, "noitru_trichbienbanhoichan_A4.xml");
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, mDtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref mDtReport);
				try
				{
					report.SetDataSource(mDtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "noitru_trichbienbanhoichan_A4";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithThanhPho(ngayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					if (globalVariables.IsAdmin)
					{
						Utility.ShowMsg(ex.ToString());
					}
				}
			}
		}
	}
}
