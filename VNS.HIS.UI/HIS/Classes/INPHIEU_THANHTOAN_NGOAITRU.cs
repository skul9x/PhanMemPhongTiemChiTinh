using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.Classes
{
	// Token: 0x0200000A RID: 10
	public class INPHIEU_THANHTOAN_NGOAITRU
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00008168 File Offset: 0x00006368
		private decimal SumOfTotal(DataTable dataTable)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(TONG_BN)+sum(PHU_THU)", "1=1"), 0);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00008195 File Offset: 0x00006395
		public INPHIEU_THANHTOAN_NGOAITRU(DateTime NGAYINPHIEU)
		{
			this.NGAYINPHIEU = NGAYINPHIEU;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000081BD File Offset: 0x000063BD
		public INPHIEU_THANHTOAN_NGOAITRU()
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000081FC File Offset: 0x000063FC
		private decimal TinhTongBienLai(DataTable dataTable)
		{
			return dataTable.AsEnumerable().Sum((DataRow c) => c.Field("tongtien_bnhan"));
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000085A8 File Offset: 0x000067A8
		public void INBIENLAI_QUAYTHUOC(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string khogiay)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			ReportDocument reportDocument = new ReportDocument();
			string pVal = "";
			string path = "";
			string mv_sReportCode;
			if (khogiay != null)
			{
				if (khogiay == "A4")
				{
					mv_sReportCode = "quaythuoc_bienlaithanhtoan_A4";
					reportDocument = Utility.GetReport("quaythuoc_bienlaithanhtoan_A4", ref pVal, ref path);
					goto IL_B0;
				}
				if (khogiay == "A5")
				{
					mv_sReportCode = "quaythuoc_bienlaithanhtoan_A5";
					reportDocument = Utility.GetReport("quaythuoc_bienlaithanhtoan_A5", ref pVal, ref path);
					goto IL_B0;
				}
				if (khogiay == "A6")
				{
					mv_sReportCode = "quaythuoc_bienlaithanhtoan_A6";
					reportDocument = Utility.GetReport("quaythuoc_bienlaithanhtoan_A6", ref pVal, ref path);
					goto IL_B0;
				}
			}
			mv_sReportCode = "quaythuoc_bienlaithanhtoan_A4";
			reportDocument = Utility.GetReport("quaythuoc_bienlaithanhtoan_A4", ref pVal, ref path);
			IL_B0:
			if (reportDocument != null)
			{
				ReportDocument reportDocument2 = reportDocument;
				var source = (from q in m_dtReportPhieuThu.AsEnumerable()
				group q by q.Field(KcbThanhtoan.Columns.IdThanhtoan) into r
				select new
				{
					_key = r.Key,
					tongtien_chietkhau_hoadon = r.Min((DataRow g) => g.Field("tongtien_chietkhau_hoadon")),
					tongtien_chietkhau_chitiet = r.Min((DataRow g) => g.Field("tongtien_chietkhau_chitiet")),
					tongtien_chietkhau = r.Min((DataRow g) => g.Field("tongtien_chietkhau"))
				}).ToList();
				decimal num = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TT_BN"));
				decimal num2 = source.Sum(c => c.tongtien_chietkhau_hoadon);
				decimal num3 = source.Sum(c => c.tongtien_chietkhau);
				num -= num3;
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", reportDocument2, true, true);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				if (khogiay != null)
				{
					if (khogiay == "A6")
					{
						frmPrintPreview.mv_sReportCode = mv_sReportCode;
						reportDocument2.SetDataSource(m_dtReportPhieuThu.DefaultView);
						goto IL_23A;
					}
				}
				frmPrintPreview.mv_sReportCode = mv_sReportCode;
				reportDocument2.SetDataSource(m_dtReportPhieuThu.DefaultView);
				reportDocument2.Subreports[0].SetDataSource(m_dtReportPhieuThu.DefaultView);
				reportDocument2.Subreports[1].SetDataSource(m_dtReportPhieuThu.DefaultView);
				IL_23A:
				Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(reportDocument2, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(reportDocument2, "tienmiengiam_hdon", num2);
				Utility.SetParameterValue(reportDocument2, "tong_miengiam", num3);
				Utility.SetParameterValue(reportDocument2, "tongtien_bn", num);
				Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(reportDocument2, "sTitleReport", pVal);
				Utility.SetParameterValue(reportDocument2, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(num)));
				Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				frmPrintPreview.crptViewer.ReportSource = reportDocument2;
				frmPrintPreview.NGAY = NgayInPhieu;
				if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
				{
					frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
					frmPrintPreview.ShowDialog();
				}
				else
				{
					frmPrintPreview.addTrinhKy_OnFormLoad();
					reportDocument2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
					reportDocument2.PrintToPrinter(1, false, 0, 0);
				}
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00008950 File Offset: 0x00006B50
		public void LAOKHOA_INPHIEU_DICHVU(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport("thanhtoan_crpt_PhieuDV_A5", ref text, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = "thanhtoan_crpt_PhieuDV_A5";
				report.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(report, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(m_dtReportPhieuThu).ToString()));
				Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.ShowDialog();
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00008A70 File Offset: 0x00006C70
		public void LAOKHOA_INPHIEU_BIENLAI_BHYT_CHO_BN(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport("thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5", ref text, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = "thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5";
				report.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(report, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(m_dtReportPhieuThu).ToString()));
				Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.ShowDialog();
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00008B90 File Offset: 0x00006D90
		public void INPHIEU_DONGCHITRA(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport("thanhtoan_PHIEUTHU_DONGCHITRA", ref text, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = "thanhtoan_PHIEUTHU_DONGCHITRA";
				report.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(report, "sMoneyLetter", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(m_dtReportPhieuThu, "SO_TIEN").ToString()));
				Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				frmPrintPreview.crptViewer.ReportSource = report;
				if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
				{
					frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
					frmPrintPreview.ShowDialog();
				}
				else
				{
					frmPrintPreview.addTrinhKy_OnFormLoad();
					report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
					report.PrintToPrinter(1, false, 0, 0);
				}
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00008D08 File Offset: 0x00006F08
		public void LAOKHOA_INPHIEU_BAOHIEM_NGOAITRU(DataTable m_dtReportPhieuThu, string sTitleReport, DateTime ngayIn)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, true);
			m_dtReportPhieuThu.DefaultView.Sort = "THU_TU ASC";
			m_dtReportPhieuThu.AcceptChanges();
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport("BHYT_InPhoi", ref text, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = "BHYT_InPhoi";
				report.SetDataSource(m_dtReportPhieuThu.DefaultView);
				Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(ngayIn));
				Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "THANH_TIEN").ToString()));
				Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_BH", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "BHCT").ToString()));
				Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_BN", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "BNCT").ToString()));
				Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_Khac", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "PHU_THU").ToString()));
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.addTrinhKy_OnFormLoad();
				PrintDialog printDialog = new PrintDialog();
				if (printDialog.ShowDialog() == DialogResult.OK)
				{
					report.PrintOptions.PrinterName = printDialog.PrinterSettings.PrinterName;
					report.PrintToPrinter((int)printDialog.PrinterSettings.Copies, printDialog.PrinterSettings.Collate, printDialog.PrinterSettings.FromPage, printDialog.PrinterSettings.ToPage);
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00008F10 File Offset: 0x00007110
		public void INPHOI_BHYT(DataTable mDtReportPhieuThu, DateTime ngayIn, KcbLuotkham objPatientExam)
		{
			Utility.UpdateLogotoDatatable(ref mDtReportPhieuThu);
			if (objPatientExam.Noitru == 1)
			{
				THU_VIEN_CHUNG.NoiTru_Sapxepthutuin(ref mDtReportPhieuThu, true);
			}
			else
			{
				THU_VIEN_CHUNG.Sapxepthutuin(ref mDtReportPhieuThu, true);
			}
			mDtReportPhieuThu.DefaultView.Sort = "stt_in,stt_hthi_dichvu,stt_hthi_chitiet,stt_in_thuoc";
			mDtReportPhieuThu.AcceptChanges();
			string text = string.Format("{0}_{1}", "BHYT_InPhoi", objPatientExam.KieuKham);
			string text2 = "";
			string path = "";
			THU_VIEN_CHUNG.CreateXML(mDtReportPhieuThu, text + ".XML");
			ReportDocument report = Utility.GetReport(text, ref text2, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(text2, report, true, true);
				try
				{
					frmPrintPreview.NGAY = this.NGAYINPHIEU;
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = text;
					report.SetDataSource(mDtReportPhieuThu.DefaultView);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(ngayIn));
					Utility.SetParameterValue(report, "sTitleReport", text2);
					Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(mDtReportPhieuThu, "TT_KHONG_PHUTHU").ToString()));
					Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_BH", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(mDtReportPhieuThu, "TT_BHYT").ToString()));
					Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_BN", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(mDtReportPhieuThu, "TT_BN").ToString()));
					Utility.SetParameterValue(report, "sMoneyCharacter_Thanhtien_Khac", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(mDtReportPhieuThu, "TT_PHUTHU").ToString()));
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, this.NGAYINPHIEU));
					frmPrintPreview.crptViewer.ReportSource = report;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInPhoiBHYT))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						if (frmPrintPreview.ShowDialog() == DialogResult.OK)
						{
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).Execute();
						}
					}
					else
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).Execute();
						frmPrintPreview.addTrinhKy_OnFormLoad();
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
					this.log.Trace(ex.Message);
				}
				finally
				{
					Utility.FreeMemory(report);
				}
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000933C File Offset: 0x0000753C
		private decimal SumOfTotal(DataTable dataTable, string FiledName)
		{
			return Utility.DecimaltoDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(FiledName)));
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000094C4 File Offset: 0x000076C4
		public void INPHIEU_DICHVU(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string khogiay)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			m_dtReportPhieuThu.DefaultView.Sort = "stt_in ASC";
			m_dtReportPhieuThu.AcceptChanges();
			ReportDocument reportDocument = new ReportDocument();
			string pVal = "";
			string path = "";
			string mv_sReportCode = "";
			if (khogiay != null)
			{
				if (!(khogiay == "A4"))
				{
					if (khogiay == "A5")
					{
						mv_sReportCode = "thanhtoan_Bienlai_Dichvu_A5";
						reportDocument = Utility.GetReport("thanhtoan_Bienlai_Dichvu_A5", ref pVal, ref path);
					}
				}
				else
				{
					mv_sReportCode = "thanhtoan_Bienlai_Dichvu_A4";
					reportDocument = Utility.GetReport("thanhtoan_Bienlai_Dichvu_A4", ref pVal, ref path);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument reportDocument2 = reportDocument;
				var source = (from q in m_dtReportPhieuThu.AsEnumerable()
				group q by q.Field(KcbThanhtoan.Columns.IdThanhtoan) into r
				select new
				{
					_key = r.Key,
					tongtien_chietkhau_hoadon = r.Min((DataRow g) => g.Field("tongtien_chietkhau_hoadon")),
					tongtien_chietkhau_chitiet = r.Min((DataRow g) => g.Field("tongtien_chietkhau_chitiet")),
					tongtien_chietkhau = r.Min((DataRow g) => g.Field("tongtien_chietkhau"))
				}).ToList();
				decimal num = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TT_BN"));
				decimal num2 = source.Sum(c => c.tongtien_chietkhau_hoadon);
				decimal num3 = source.Sum(c => c.tongtien_chietkhau);
				num -= num3;
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", reportDocument2, true, true);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = mv_sReportCode;
				reportDocument2.SetDataSource(m_dtReportPhieuThu.DefaultView);
				Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(reportDocument2, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(reportDocument2, "tienmiengiam_hdon", num2);
				Utility.SetParameterValue(reportDocument2, "tong_miengiam", num3);
				Utility.SetParameterValue(reportDocument2, "tongtien_bn", num);
				Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(reportDocument2, "sTitleReport", pVal);
				Utility.SetParameterValue(reportDocument2, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(num)));
				Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				Utility.SetParameterValue(reportDocument2, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, this.NGAYINPHIEU));
				frmPrintPreview.crptViewer.ReportSource = reportDocument2;
				if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
				{
					frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
					frmPrintPreview.ShowDialog();
				}
				else
				{
					frmPrintPreview.addTrinhKy_OnFormLoad();
					reportDocument2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
					reportDocument2.PrintToPrinter(1, false, 0, 0);
				}
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00009944 File Offset: 0x00007B44
		public void INPHIEU_BIENLAI_BHYT(DataTable m_dtReportPhieuThu, DateTime ngayIn, string khogiay)
		{
			if (m_dtReportPhieuThu.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy bản ghi nào", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
				m_dtReportPhieuThu.DefaultView.Sort = "stt_in ASC";
				m_dtReportPhieuThu.AcceptChanges();
				decimal num = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TT_BN"));
				string text = "";
				string path = "";
				string mv_sReportCode = "thanhtoan_Bienlai_BHYT_A4_new";
				ReportDocument report = Utility.GetReport("thanhtoan_Bienlai_BHYT_A4_new", ref text, ref path);
				if (khogiay != null)
				{
					if (!(khogiay == "A4"))
					{
						if (khogiay == "A5")
						{
							mv_sReportCode = "thanhtoan_Bienlai_BHYT_A5_new";
							report = Utility.GetReport("thanhtoan_Bienlai_BHYT_A5_new", ref text, ref path);
						}
					}
					else
					{
						mv_sReportCode = "thanhtoan_Bienlai_BHYT_A4_new";
						report = Utility.GetReport("thanhtoan_Bienlai_BHYT_A4_new", ref text, ref path);
					}
				}
				if (report != null)
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, true);
					var source = (from q in m_dtReportPhieuThu.AsEnumerable()
					group q by q.Field(KcbThanhtoan.Columns.IdThanhtoan) into r
					select new
					{
						_key = r.Key,
						tongtien_chietkhau_hoadon = r.Min((DataRow g) => g.Field("tongtien_chietkhau_hoadon")),
						tongtien_chietkhau_chitiet = r.Min((DataRow g) => g.Field("tongtien_chietkhau_chitiet")),
						tongtien_chietkhau = r.Min((DataRow g) => g.Field("tongtien_chietkhau"))
					}).ToList();
					decimal num2 = source.Sum(c => c.tongtien_chietkhau_hoadon);
					decimal num3 = source.Sum(c => c.tongtien_chietkhau);
					num -= num3;
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = mv_sReportCode;
					report.SetDataSource(m_dtReportPhieuThu.DefaultView);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Telephone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "tienmiengiam_hdon", num2);
					Utility.SetParameterValue(report, "tong_miengiam", num3);
					Utility.SetParameterValue(report, "tongtien_bn", num);
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(report, "sTitleReport", text);
					Utility.SetParameterValue(report, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(num)));
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, this.NGAYINPHIEU));
					frmPrintPreview.crptViewer.ReportSource = report;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						frmPrintPreview.ShowDialog();
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00009CAC File Offset: 0x00007EAC
		private decimal SumOfTotal_BH(DataTable dataTable, string sFildName)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + sFildName + ")", "1=1"), 0);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00009CE4 File Offset: 0x00007EE4
		public void InBienlai(bool IsTongHop, int _Payment_ID, KcbLuotkham objLuotkham)
		{
			try
			{
				ActionResult actionResult = new KCB_THANHTOAN().Capnhattrangthaithanhtoan((long)_Payment_ID);
				if (actionResult == ActionResult.Success)
				{
					string maDoituongKcb = objLuotkham.MaDoituongKcb;
					if (maDoituongKcb != null)
					{
						if (maDoituongKcb == "DV")
						{
							this.Inbienlai_Dichvu(_Payment_ID, IsTongHop);
							goto IL_62;
						}
						if (maDoituongKcb == "BHYT")
						{
							this.Inbienlai_BHYT(_Payment_ID, IsTongHop);
							goto IL_62;
						}
					}
					this.Inbienlai_Dichvu(_Payment_ID, IsTongHop);
					IL_62:;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(string.Format("Lỗi trong quá trình in phiếu dịch vụ ={0}", ex.ToString()));
			}
			finally
			{
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00009D98 File Offset: 0x00007F98
		public void InBienlaiQuaythuoc(bool IsTongHop, int _Payment_ID)
		{
			try
			{
				ActionResult actionResult = new KCB_THANHTOAN().Capnhattrangthaithanhtoan((long)_Payment_ID);
				if (actionResult == ActionResult.Success)
				{
					this.Inbienlai_quaythuoc(_Payment_ID, IsTongHop);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(string.Format("Lỗi trong quá trình in phiếu dịch vụ ={0}", ex.ToString()));
			}
			finally
			{
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00009E0C File Offset: 0x0000800C
		private void Inbienlai_Dichvu(int payment_id, bool IsTongHop)
		{
			try
			{
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(payment_id);
				if (IsTongHop)
				{
					kcbThanhtoan.IdThanhtoan = -1L;
				}
				DataTable dataTable = new KCB_THANHTOAN().LaythongtininbienlaiDichvu(kcbThanhtoan);
				THU_VIEN_CHUNG.Sapxepthutuin(ref dataTable, false);
				dataTable.DefaultView.Sort = "stt_in ,stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu";
				THU_VIEN_CHUNG.CreateXML(dataTable, Application.StartupPath + "\\Xml4Reports\\Thanhtoan_InBienLai_DV.XML");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu in phiếu (KCB_THANHTOAN_LAYTHONGTIN_INPHIEU_DICHVU)", "Thông báo");
				}
				else
				{
					this.INPHIEU_DICHVU(dataTable, globalVariables.SysDate, (PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A4) ? "A4" : "A5");
				}
			}
			catch (Exception ex)
			{
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00009EE8 File Offset: 0x000080E8
		private void Inbienlai_quaythuoc(int paymentID, bool isTongHop)
		{
			try
			{
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(paymentID);
				if (isTongHop)
				{
					kcbThanhtoan.IdThanhtoan = -1L;
				}
				DataTable dataTable = new KCB_THANHTOAN().LaythongtininbienlaiDichvuQuayThuoc(kcbThanhtoan);
				THU_VIEN_CHUNG.Sapxepthutuin(ref dataTable, false);
				dataTable.DefaultView.Sort = "stt_in ,stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu";
				THU_VIEN_CHUNG.CreateXML(dataTable, "Thanhtoan_InBienLai_DV.XML");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu in phiếu (KCB_THANHTOAN_LAYTHONGTIN_INPHIEU_DICHVU)", "Thông báo");
				}
				else
				{
					string khogiay;
					if (PropertyLib._MayInProperties.CoGiayInBienlaiTaiQuay == Papersize.A4)
					{
						khogiay = "A4";
					}
					else if (PropertyLib._MayInProperties.CoGiayInBienlaiTaiQuay == (Papersize)3)
					{
						khogiay = "A6";
					}
					else
					{
						khogiay = "A5";
					}
					this.INBIENLAI_QUAYTHUOC(dataTable, Convert.ToDateTime(dataTable.Rows[0]["ngay_thanhtoan"]), khogiay);
				}
			}
			catch (Exception ex)
			{
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000A010 File Offset: 0x00008210
		private void Inbienlai_BHYT(int payment_id, bool IsTongHop)
		{
			try
			{
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(payment_id);
				if (IsTongHop)
				{
					kcbThanhtoan.IdThanhtoan = -1L;
				}
				DataTable dataTable = new KCB_THANHTOAN().LaythongtininbienlaiDichvu(kcbThanhtoan);
				THU_VIEN_CHUNG.Sapxepthutuin(ref dataTable, true);
				dataTable.DefaultView.Sort = "stt_in ,stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu";
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy bản ghi ", "Thông báo");
				}
				else
				{
					this.INPHIEU_BIENLAI_BHYT(dataTable, globalVariables.SysDate, (PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A5) ? "A5" : "A4");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000A0EC File Offset: 0x000082EC
		public void InHoaDon_BanHang(int paymentID)
		{
			try
			{
				KcbThanhtoan objThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(paymentID);
				DataTable dataTable = new KCB_THANHTOAN().LaythongtininbienlaiDichvu(objThanhtoan);
				THU_VIEN_CHUNG.Sapxepthutuin(ref dataTable, true);
				dataTable.DefaultView.Sort = "stt_in ,stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu";
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy bản ghi ", "Thông báo");
				}
				else
				{
					this.InPhieuHoaDonBanHang(dataTable, globalVariables.SysDate, (PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A4) ? "A4" : "A5");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000A300 File Offset: 0x00008500
		private void InPhieuHoaDonBanHang(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string khogiay)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			m_dtReportPhieuThu.DefaultView.Sort = "stt_in ASC";
			m_dtReportPhieuThu.AcceptChanges();
			ReportDocument reportDocument = new ReportDocument();
			string pVal = "";
			string path = "";
			string text = "";
			if (khogiay != null)
			{
				if (!(khogiay == "A4"))
				{
					if (khogiay == "A5")
					{
						text = "thanhtoan_hoadondo_viettel_A5";
						reportDocument = Utility.GetReport("thanhtoan_hoadondo_viettel_A5", ref pVal, ref path);
					}
				}
				else
				{
					text = "thanhtoan_hoadondo_viettel_A4";
					reportDocument = Utility.GetReport("thanhtoan_hoadondo_viettel_A4", ref pVal, ref path);
				}
			}
			THU_VIEN_CHUNG.CreateXML(m_dtReportPhieuThu, text + ".XML");
			if (reportDocument != null)
			{
				ReportDocument reportDocument2 = reportDocument;
				var source = (from q in m_dtReportPhieuThu.AsEnumerable()
				group q by q.Field(KcbThanhtoan.Columns.IdThanhtoan) into r
				select new
				{
					_key = r.Key,
					tongtien_chietkhau_hoadon = r.Min((DataRow g) => g.Field("tongtien_chietkhau_hoadon")),
					tongtien_chietkhau_chitiet = r.Min((DataRow g) => g.Field("tongtien_chietkhau_chitiet")),
					tongtien_chietkhau = r.Min((DataRow g) => g.Field("tongtien_chietkhau"))
				}).ToList();
				decimal num = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TT_BN"));
				decimal num2 = source.Sum(c => c.tongtien_chietkhau_hoadon);
				decimal num3 = source.Sum(c => c.tongtien_chietkhau);
				num -= num3;
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", reportDocument2, true, true);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				reportDocument2.SetDataSource(m_dtReportPhieuThu.DefaultView);
				Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(reportDocument2, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(reportDocument2, "tienmiengiam_hdon", num2);
				Utility.SetParameterValue(reportDocument2, "tong_miengiam", num3);
				Utility.SetParameterValue(reportDocument2, "tongtien_bn", num);
				Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(reportDocument2, "sTitleReport", pVal);
				Utility.SetParameterValue(reportDocument2, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(num)));
				Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				Utility.SetParameterValue(reportDocument2, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, this.NGAYINPHIEU));
				frmPrintPreview.crptViewer.ReportSource = reportDocument2;
				if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
				{
					frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
					frmPrintPreview.ShowDialog();
				}
				else
				{
					frmPrintPreview.addTrinhKy_OnFormLoad();
					reportDocument2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
					reportDocument2.PrintToPrinter(1, false, 0, 0);
				}
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000A648 File Offset: 0x00008848
		public void IN_HOADON(int paymentID)
		{
			try
			{
				DataTable dataTable = new KCB_THANHTOAN().Laythongtinhoadondo((long)paymentID);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thanhtoan_Hoadondo.xml");
				Utility.UpdateLogotoDatatable(ref dataTable);
				dataTable.Rows[0]["sotien_bangchu"] = new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(dataTable.Rows[0]["TONG_TIEN"]));
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thanhtoan_Hoadondo", ref pVal, ref path);
				if (report != null)
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thanhtoan_Hoadondo";
					report.SetDataSource(dataTable);
					Utility.SetParameterValue(report, "NGUOIIN", Utility.sDbnull(globalVariables.gv_strTenNhanvien, ""));
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "DateTime", Utility.FormatDateTime(Convert.ToDateTime(dataTable.Rows[0]["ngay_thanhtoan"])));
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithLocation(Convert.ToDateTime(dataTable.Rows[0]["ngay_thanhtoan"]), globalVariables.gv_strDiadiem));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, Convert.ToDateTime(dataTable.Rows[0]["ngay_thanhtoan"])));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview frmPrintPreview2 = frmPrintPreview;
					Convert.ToDateTime(dataTable.Rows[0]["ngay_thanhtoan"]);
					frmPrintPreview2.NGAY = Convert.ToDateTime(dataTable.Rows[0]["ngay_thanhtoan"]);
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInHoadon, PropertyLib._MayInProperties.PreviewInHoadon))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInHoadon, 1);
						frmPrintPreview.ShowDialog();
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInHoadon;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000A8FC File Offset: 0x00008AFC
		public void InPhieuchi(long payment_ID)
		{
			try
			{
				DataTable dataTable = new KCB_THANHTOAN().KcbThanhtoanLaythongtinphieuchi(payment_ID);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thanhtoan_phieuchi.xml");
				dataTable.Rows[0]["sotien_bangchu"] = new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(dataTable.Rows[0]["SO_TIEN"]));
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thanhtoan_phieuchi", ref pVal, ref path);
				if (report != null)
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thanhtoan_phieuchi";
					report.SetDataSource(dataTable);
					Utility.SetParameterValue(report, "NGUOIIN", Utility.sDbnull(globalVariables.gv_strTenNhanvien, ""));
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "DateTime", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					frmPrintPreview.crptViewer.ReportSource = report;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInHoadon, PropertyLib._MayInProperties.PreviewInHoadon))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInHoadon, 1);
						frmPrintPreview.ShowDialog();
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInHoadon;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thực hiện in hóa đơn mẫu. Liên hệ IT để được trợ giúp-->" + ex.Message);
				this.log.Trace(ex.Message);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000AB18 File Offset: 0x00008D18
		public void InphieuDCT_Benhnhan(KcbLuotkham objLuotkham, DataTable dtDataPayment)
		{
			try
			{
				if (objLuotkham != null)
				{
					ActionResult actionResult = ActionResult.Success;
					if (PropertyLib._ThanhtoanProperties.TaodulieuDCTkhiInphieuDCT)
					{
						KcbPhieuDct objPhieuDct = this.CreatePhieuDongChiTra(objLuotkham, dtDataPayment);
						actionResult = new KCB_THANHTOAN().UpdatePhieuDCT(objPhieuDct, objLuotkham);
					}
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							DataTable dataTable = SPs.BhytLaydulieuinphieudct(objLuotkham.MaLuotkham, new int?(Utility.Int32Dbnull(objLuotkham.IdBenhnhan))).GetDataSet().Tables[0];
							if (dataTable.Rows.Count <= 0)
							{
								Utility.ShowMsg("Không tìm thấy thông tin phiếu đồng chi trả. Bạn cần kiểm tra xem đã in phôi BHYT chưa?", "Thông báo", MessageBoxIcon.Exclamation);
							}
							else if (Utility.DecimaltoDbnull(dataTable.Compute("SUM(so_tien)", "1=1"), 0) > 0m)
							{
								new INPHIEU_THANHTOAN_NGOAITRU().INPHIEU_DONGCHITRA(dataTable, globalVariables.SysDate, "PHIẾU THU ĐỒNG CHI TRẢ");
							}
							else
							{
								Utility.ShowMsg("Bệnh nhân này đã được BHYT chi trả 100% nên không cần in phiếu đồng chi trả", "Thông báo lỗi", MessageBoxIcon.Hand);
							}
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin đồng  chi trả", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000ACA4 File Offset: 0x00008EA4
		private void GetChanDoanPhu(string IDC_Phu, ref string ICD_Name, ref string ICD_Code)
		{
			try
			{
				List<string> list = IDC_Phu.Split(new char[]
				{
					','
				}).ToList<string>();
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string row = enumerator.Current;
						DataRow dataRow = (from p in globalVariables.gv_dtDmucBenh.AsEnumerable()
						where row != null && p[DmucBenh.Columns.MaBenh].Equals(row)
						select p).FirstOrDefault<DataRow>();
						if (dataRow != null)
						{
							ICD_Name = ICD_Name + dataRow["ten_benh"].ToString() + ";";
							ICD_Code = ICD_Code + dataRow["ma_benh"].ToString() + ";";
						}
					}
				}
				if (ICD_Name.Trim() != "")
				{
					ICD_Name = ICD_Name.Substring(0, ICD_Name.Length - 1);
				}
				if (ICD_Code.Trim() != "")
				{
					ICD_Code = ICD_Code.Substring(0, ICD_Code.Length - 1);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000AEE4 File Offset: 0x000090E4
		public bool InPhoiBHYT(KcbLuotkham objLuotkham, DataTable m_dtPayment, DateTime ngayIn)
		{
			bool result;
			try
			{
				KcbPhieuDct kcbPhieuDct = this.CreatePhieuDongChiTra(objLuotkham, m_dtPayment);
				kcbPhieuDct.NgayTao = ngayIn;
				ActionResult actionResult = new KCB_THANHTOAN().UpdatePhieuDCT(kcbPhieuDct, objLuotkham);
				if (actionResult == ActionResult.Success)
				{
					DataTable dataTable = new KCB_THANHTOAN().LaythongtinInphoiBHYT(-1, Utility.sDbnull(objLuotkham.MaLuotkham, ""), new int?(Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1)), 0);
					THU_VIEN_CHUNG.CreateXML(dataTable);
					Utility.CreateBarcodeData(ref dataTable, Utility.sDbnull(objLuotkham.MaLuotkham));
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu để in phôi BHYT ", "Thông báo");
						return false;
					}
					string text = "";
					string text2 = "";
					if (dataTable.Rows.Count > 0)
					{
						this.GetChanDoanPhu(Utility.sDbnull(dataTable.Rows[0]["ma_benhphu"], ""), ref text, ref text2);
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["chuan_doanphu"] = ((Utility.sDbnull(dataRow["chuan_doanphu"]).Trim() == "") ? text : (Utility.sDbnull(dataRow["chuan_doanphu"]) + ";" + text));
						if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "1" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "0" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "4" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "8")
						{
							dataRow["ten_loaidichvu"] = string.Empty;
							dataRow["STT"] = 1;
							dataRow["id_loaidichvu"] = -1;
						}
						else if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "2")
						{
							string maLoaidichvu = Utility.sDbnull(dataRow["id_loaidichvu"], -1);
							DataRow dataRow2 = (from p in globalVariables.gv_dtDmucChung.AsEnumerable()
							where p[DmucChung.Columns.Loai].Equals("LOAIDICHVUCLS") && p[DmucChung.Columns.Ma].Equals(maLoaidichvu)
							select p).FirstOrDefault<DataRow>();
							if (dataRow2 != null)
							{
								dataRow["ten_loaidichvu"] = Utility.sDbnull(dataRow2["ten"].ToString());
								dataRow["STT"] = Utility.sDbnull(dataRow2["stt_hthi"]);
							}
						}
						else if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "3")
						{
							int drugId = Utility.Int32Dbnull(dataRow["id_dichvu"], -1);
							DataRow objDrug = (from p in globalVariables.gv_dtDanhMucThuoc.AsEnumerable()
							where p[DmucThuoc.Columns.IdThuoc].Equals(drugId)
							select p).FirstOrDefault<DataRow>();
							DataRow dataRow3 = (from p in globalVariables.gv_dtLoaiThuoc.AsEnumerable()
							where objDrug != null && p[DmucLoaithuoc.Columns.IdLoaithuoc].Equals(objDrug["id_loaithuoc"].ToString())
							select p).FirstOrDefault<DataRow>();
							if (dataRow3 != null && objDrug != null)
							{
								objDrug["kieu_thuocvattu"] = dataRow3["kieu_thuocvattu"];
							}
							if (objDrug != null && objDrug["kieu_thuocvattu"].ToString() == "THUOC")
							{
								dataRow["id_loaidichvu"] = "THUOC";
								dataRow["STT"] = 1;
								dataRow["ten_loaidichvu"] = "3.1 Trong danh mục BHYT";
							}
							else
							{
								dataRow["id_loaidichvu"] = "VTTH";
								dataRow["STT"] = 2;
								dataRow["ten_loaidichvu"] = "Vật tư tiêu hao";
							}
						}
						else if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "5")
						{
							dataRow["id_loaidichvu"] = "VTTH";
							dataRow["STT"] = 2;
							dataRow["ten_loaidichvu"] = "Vật tư tiêu hao";
						}
						if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "11")
						{
							dataRow["id_loaidichvu"] = 1;
							dataRow["STT"] = 1;
							dataRow["ten_loaidichvu"] = "Chi phí thêm  ";
						}
					}
					dataTable.AcceptChanges();
					new INPHIEU_THANHTOAN_NGOAITRU(kcbPhieuDct.NgayTao).INPHOI_BHYT(dataTable, ngayIn, objLuotkham);
				}
				result = (actionResult == ActionResult.Success);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thực hiện in phôi BHYT\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000B4C8 File Offset: 0x000096C8
		private KcbPhieuDct CreatePhieuDongChiTra(KcbLuotkham objLuotkham, DataTable m_dtPayment)
		{
			return new KcbPhieuDct
			{
				MaPhieuDct = Utility.sDbnull(THU_VIEN_CHUNG.TaomaDongChiTra(globalVariables.SysDate)),
				MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham),
				IdBenhnhan = new long?((long)Utility.Int32Dbnull(objLuotkham.IdBenhnhan)),
				LoaiThanhtoan = new byte?(0),
				NguoiTao = globalVariables.UserName,
				TrangthaiXml = new byte?(0),
				NgayTao = globalVariables.SysDate,
				IpMaytao = globalVariables.gv_strIPAddress,
				MatheBhyt = Utility.sDbnull(objLuotkham.MatheBhyt, ""),
				MaKhoaThuchien = Utility.sDbnull(objLuotkham.MaKhoaThuchien, ""),
				TenMaytao = globalVariables.gv_strComputerName,
				TongTien = new decimal?((decimal)m_dtPayment.Compute("SUM(TT_DCT)", "1=1")),
				BnhanChitra = new decimal?((decimal)m_dtPayment.Compute("SUM(BN_CT)", "1=1")),
				BhytChitra = new decimal?((decimal)m_dtPayment.Compute("SUM(BHYT_CT)", "1=1")),
				TrangthaiXml = new byte?(0)
			};
		}

		// Token: 0x0400001D RID: 29
		private Logger log;

		// Token: 0x0400001E RID: 30
		private DateTime NGAYINPHIEU;

		// Token: 0x0400001F RID: 31
		private MoneyByLetter sMoneyByLetter = new MoneyByLetter();

		// Token: 0x04000020 RID: 32
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
