using System;
using System.Data;
using System.IO;
using System.Transactions;
using CrystalDecisions.CrystalReports.Engine;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.BHYT.Class
{
	// Token: 0x02000008 RID: 8
	public class NghiOm
	{
		// Token: 0x06000048 RID: 72 RVA: 0x000115FB File Offset: 0x0000F7FB
		public NghiOm()
		{
			this._log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00011614 File Offset: 0x0000F814
		public DataTable BaoCaoDanhSachNghiOm(DateTime tuNgay, DateTime denNgay, string maKhoaThucHien, int trangThai)
		{
			return SPs.BaocaoDanhsachThongtinNghiom(new DateTime?(tuNgay), new DateTime?(denNgay), maKhoaThucHien, new int?(trangThai)).GetDataSet().Tables[0];
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00011654 File Offset: 0x0000F854
		public void InBaoCaoNghiOm(DataTable mDtReport, string sTitleReport, string condition)
		{
			Utility.UpdateLogotoDatatable(ref mDtReport);
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport("baocao_danhsach_nghiom", ref pVal, ref path);
			if (report != null)
			{
				ReportDocument reportDocument = report;
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, reportDocument, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "baocao_danhsach_nghiom";
					reportDocument.SetDataSource(mDtReport);
					Utility.SetParameterValue(reportDocument, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(reportDocument, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(reportDocument, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(reportDocument, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(reportDocument, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(reportDocument, "sTitleReport", pVal);
					Utility.SetParameterValue(reportDocument, "Condition", condition);
					Utility.SetParameterValue(reportDocument, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(reportDocument, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = reportDocument;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.ToString());
				}
				finally
				{
					Utility.FreeMemory(reportDocument);
				}
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000117D4 File Offset: 0x0000F9D4
		public void InPhieuChungNhan(DataTable mDtReport, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref mDtReport);
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport("nghiom_giaychungnhan", ref pVal, ref path);
			if (report != null)
			{
				ReportDocument reportDocument = report;
				THU_VIEN_CHUNG.CreateXML(mDtReport, "nghiom_giaychungnhan.xml");
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, reportDocument, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "nghiom_giaychungnhan";
					reportDocument.SetDataSource(mDtReport);
					Utility.SetParameterValue(reportDocument, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(reportDocument, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(reportDocument, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(reportDocument, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(reportDocument, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(reportDocument, "sTitleReport", pVal);
					Utility.SetParameterValue(reportDocument, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(reportDocument, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = reportDocument;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.ToString());
				}
				finally
				{
					Utility.FreeMemory(reportDocument);
				}
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00011954 File Offset: 0x0000FB54
		public DataTable LayNghiomCapPhat(string userName)
		{
			return SPs.NghiomLaydanhsachNghiomDacapphatTheouser(userName).GetDataSet().Tables[0];
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0001197C File Offset: 0x0000FB7C
		public int ThemMoiNghiOmLog(NghiomLog objNghiomLog)
		{
			int num = -1;
			int result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						StoredProcedure storedProcedure = SPs.NghiomLogsInsert(new long?(objNghiomLog.IdNghiomLog), new long?(objNghiomLog.IdCapphat), objNghiomLog.MauNghiom, objNghiomLog.KiHieu, objNghiomLog.MaQuyen, objNghiomLog.Serie, new long?(objNghiomLog.IdBenhnhan), objNghiomLog.MaLuotkham, objNghiomLog.DonviLamviec, objNghiomLog.ChandoanPpdt, new DateTime?(objNghiomLog.NghiTungay), new DateTime?(objNghiomLog.NghiDenngay), new decimal?(objNghiomLog.NghiSongay), objNghiomLog.HotenCha, objNghiomLog.HotenMe, new short?(globalVariables.gv_intIDNhanvien), objNghiomLog.BacsyKhambenh, objNghiomLog.TrangThai, objNghiomLog.MaLydo, objNghiomLog.GhiChu, new DateTime?(objNghiomLog.NgayCapphat), objNghiomLog.NgayTao, objNghiomLog.NguoiTao, objNghiomLog.IpMaytao);
						num = storedProcedure.Execute();
						objNghiomLog.IdNghiomLog = Utility.Int64Dbnull(storedProcedure.OutputValues[0]);
						new Update(NghiomCapphat.Schema).Set(NghiomCapphat.Columns.SerieHientai).EqualTo(objNghiomLog.Serie).Set(NghiomCapphat.Columns.TrangThai).EqualTo(1).Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(objNghiomLog.IdCapphat).Execute();
						new Update(SysNghiomMau.Schema).Set(SysNghiomMau.Columns.KhoaLai).EqualTo(1).Where(SysNghiomMau.Columns.MauNghiom).IsEqualTo(objNghiomLog.MauNghiom).And(SysNghiomMau.Columns.MaQuyen).IsEqualTo(objNghiomLog.MaQuyen).And(SysNghiomMau.Columns.KiHieu).IsEqualTo(objNghiomLog.KiHieu).And(SysNghiomMau.Columns.SerieHientai).IsEqualTo(Utility.Int32Dbnull(objNghiomLog.Serie)).Execute();
						SqlQuery sqlQuery = new Select().From<NghiomMau>().Where(NghiomMau.Columns.MauNghiom).IsEqualTo(objNghiomLog.MauNghiom);
						NghiomMau nghiomMau = sqlQuery.ExecuteSingle<NghiomMau>();
						if (nghiomMau != null)
						{
							if (Utility.Int64Dbnull(nghiomMau.SerieCuoi) <= Utility.Int64Dbnull(objNghiomLog.Serie))
							{
								nghiomMau.MarkOld();
								nghiomMau.TrangThai = new short?(2);
								nghiomMau.Save();
							}
						}
					}
					transactionScope.Complete();
					result = num;
				}
			}
			catch (Exception ex)
			{
				this._log.Trace(ex.Message);
				result = num;
			}
			return result;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00011C64 File Offset: 0x0000FE64
		public int CapNhatNghiOmLog(NghiomLog objNghiomLog)
		{
			int num = -1;
			int result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						StoredProcedure storedProcedure = SPs.NghiomLogsUpdate(new long?(objNghiomLog.IdNghiomLog), new long?(objNghiomLog.IdCapphat), objNghiomLog.MauNghiom, objNghiomLog.KiHieu, objNghiomLog.MaQuyen, objNghiomLog.Serie, new long?(objNghiomLog.IdBenhnhan), objNghiomLog.MaLuotkham, objNghiomLog.DonviLamviec, objNghiomLog.ChandoanPpdt, new DateTime?(objNghiomLog.NghiTungay), new DateTime?(objNghiomLog.NghiDenngay), new decimal?(objNghiomLog.NghiSongay), objNghiomLog.HotenCha, objNghiomLog.HotenMe, new short?(globalVariables.gv_intIDNhanvien), objNghiomLog.BacsyKhambenh, objNghiomLog.TrangThai, objNghiomLog.MaLydo, objNghiomLog.GhiChu, new DateTime?(objNghiomLog.NgayCapphat), objNghiomLog.NgaySua, objNghiomLog.NguoiSua, objNghiomLog.IpMaysua);
						num = storedProcedure.Execute();
					}
					transactionScope.Complete();
					result = num;
				}
			}
			catch (Exception ex)
			{
				this._log.Trace(ex.Message);
				result = num;
			}
			return result;
		}

		// Token: 0x04000074 RID: 116
		private readonly Logger _log;
	}
}
