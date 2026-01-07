using System;
using System.Data;
using System.Transactions;
using CrystalDecisions.CrystalReports.Engine;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace newBus.Ngoaitru
{
	// Token: 0x02000016 RID: 22
	public class KCB_GUIMAU
	{
		// Token: 0x06000170 RID: 368 RVA: 0x00017058 File Offset: 0x00015258
		public KCB_GUIMAU()
		{
			this.log = LogManager.GetLogger("KCB_GUIMAU");
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00017074 File Offset: 0x00015274
		public ActionResult Mau_ThemMoiBBTuChoi(KcbBienbanTuchoi objBienbanTuchoi, ref long id)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objBienbanTuchoi.IsNew = true;
						objBienbanTuchoi.Save();
						id = objBienbanTuchoi.Id;
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Trace(ex.Message);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00017120 File Offset: 0x00015320
		public ActionResult Mau_CapnhatBBTuChoi(KcbBienbanTuchoi objBienbanTuchoi)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						objBienbanTuchoi.MarkOld();
						objBienbanTuchoi.IsNew = false;
						objBienbanTuchoi.Save();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				this.log.Trace(ex.Message);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000171C8 File Offset: 0x000153C8
		public void Mau_InBienBanTuChoi(DataTable mDtReport, string sTitleReport, string khoGiay)
		{
			ReportDocument reportDocument = new ReportDocument();
			string text = "";
			string text2 = "";
			if (khoGiay != null)
			{
				if (!(khoGiay == "A4"))
				{
					if (khoGiay == "A5")
					{
						reportDocument = Utility.GetReport("mau_bienban_tuchoi_A5", ref text, ref text2);
					}
				}
				else
				{
					reportDocument = Utility.GetReport("mau_bienban_tuchoi_A4", ref text, ref text2);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument reportDocument2 = reportDocument;
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, reportDocument2, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					reportDocument2.SetDataSource(mDtReport);
					Utility.SetParameterValue(reportDocument2, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(reportDocument2, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(reportDocument2, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = reportDocument2;
					frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInPhieuKCB, 0);
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.ToString());
				}
				finally
				{
					GC.Collect();
				}
			}
		}

		// Token: 0x04000031 RID: 49
		private readonly Logger log;
	}
}
