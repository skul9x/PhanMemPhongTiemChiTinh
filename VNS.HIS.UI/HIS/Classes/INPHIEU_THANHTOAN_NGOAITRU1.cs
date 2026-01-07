using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.Classes
{
	// Token: 0x02000009 RID: 9
	public class INPHIEU_THANHTOAN_NGOAITRU1
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00007558 File Offset: 0x00005758
		private decimal SumOfTotal(DataTable dataTable)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(TONG_BN)+sum(PHU_THU)", "1=1"), 0);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00007585 File Offset: 0x00005785
		public INPHIEU_THANHTOAN_NGOAITRU1(DateTime NGAYINPHIEU)
		{
			this.NGAYINPHIEU = NGAYINPHIEU;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000075AD File Offset: 0x000057AD
		public INPHIEU_THANHTOAN_NGOAITRU1()
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000075EC File Offset: 0x000057EC
		private decimal TinhTongBienLai(DataTable dataTable)
		{
			return dataTable.AsEnumerable().Sum((DataRow c) => c.Field("TONG_BN"));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00007648 File Offset: 0x00005848
		public void KYDONG_INPHIEU_DICHVU(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport, string khogiay)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			ReportDocument reportDocument = new ReportDocument();
			string text = "";
			string text2 = "";
			if (khogiay != null)
			{
				if (!(khogiay == "A4"))
				{
					if (khogiay == "A5")
					{
						reportDocument = Utility.GetReport("thanhtoan_13", ref text, ref text2);
					}
				}
				else
				{
					reportDocument = Utility.GetReport("thanhtoan_Bienlai_Dichvu_A4", ref text, ref text2);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument reportDocument2 = reportDocument;
				decimal num = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TONG_BN"));
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", reportDocument2, true, true);
				reportDocument2.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(reportDocument2, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(reportDocument2, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(reportDocument2, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(num)));
				Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				frmPrintPreview.crptViewer.ReportSource = reportDocument2;
				frmPrintPreview.ShowDialog();
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000077BC File Offset: 0x000059BC
		public void LAOKHOA_INPHIEU_DICHVU(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("thanhtoan_crpt_PhieuDV_A5", ref text, ref text2);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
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

		// Token: 0x06000036 RID: 54 RVA: 0x000078C4 File Offset: 0x00005AC4
		public void LAOKHOA_INPHIEU_BIENLAI_BHYT_CHO_BN(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5", ref text, ref text2);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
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

		// Token: 0x06000037 RID: 55 RVA: 0x000079CC File Offset: 0x00005BCC
		public void LAOKHOA_INPHIEU_DONGCHITRA(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("thanhtoan_PHIEUTHU_DONGCHITRA", ref text, ref text2);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
				report.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(report, "sMoneyLetter", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(m_dtReportPhieuThu, "SO_TIEN").ToString()));
				Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.ShowDialog();
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00007AC8 File Offset: 0x00005CC8
		public void LAOKHOA_INPHIEU_BAOHIEM_NGOAITRU(DataTable m_dtReportPhieuThu, string sTitleReport, DateTime ngayIn)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, true);
			m_dtReportPhieuThu.DefaultView.Sort = "THU_TU ASC";
			m_dtReportPhieuThu.AcceptChanges();
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("BHYT_InPhoi", ref text, ref text2);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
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

		// Token: 0x06000039 RID: 57 RVA: 0x00007CB8 File Offset: 0x00005EB8
		public void LAOKHOA_INPHIEU_BAOHIEM_NGOAITRU(DataTable m_dtReportPhieuThu, string sTitleReport, DateTime ngayIn, KcbLuotkham objPatientExam)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, true);
			m_dtReportPhieuThu.DefaultView.Sort = "THU_TU ASC";
			m_dtReportPhieuThu.AcceptChanges();
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("BHYT_Inphoi", ref text, ref text2);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", report, true, true);
				frmPrintPreview.NGAY = this.NGAYINPHIEU;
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
				try
				{
					PrintDialog printDialog = new PrintDialog();
					if (printDialog.ShowDialog() == DialogResult.OK)
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).Execute();
						report.PrintOptions.PrinterName = printDialog.PrinterSettings.PrinterName;
						report.PrintToPrinter((int)printDialog.PrinterSettings.Copies, printDialog.PrinterSettings.Collate, printDialog.PrinterSettings.FromPage, printDialog.PrinterSettings.ToPage);
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Bạn cần cấu hình lại máy in ", "Thông báo", MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00007F48 File Offset: 0x00006148
		private decimal SumOfTotal(DataTable dataTable, string FiledName)
		{
			return Utility.DecimaltoDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(FiledName)));
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00007F88 File Offset: 0x00006188
		public void LAOKHOA_INPHIEU_BIENLAI_BHYT(DataTable m_dtReportPhieuThu, string sTitleReport, DateTime ngayIn)
		{
			if (m_dtReportPhieuThu.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy bản ghi nào", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
				THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, true);
				m_dtReportPhieuThu.DefaultView.Sort = "THU_TU ASC";
				m_dtReportPhieuThu.AcceptChanges();
				decimal d = this.SumOfTotal(m_dtReportPhieuThu, "PHU_THU");
				decimal d2 = this.SumOfTotal(m_dtReportPhieuThu, "BNCT");
				decimal num = d2 + d;
				string text = "";
				string text2 = "";
				ReportDocument report = Utility.GetReport("thanhtoan_Bienlai_BHYT_A4", ref text, ref text2);
				if (PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A4)
				{
					report = Utility.GetReport("thanhtoan_Bienlai_BHYT_A4", ref text, ref text2);
				}
				else
				{
					report = Utility.GetReport("thanhtoan_Bienlai_BHYT_A5", ref text, ref text2);
				}
				if (report != null)
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
					report.SetDataSource(m_dtReportPhieuThu.DefaultView);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(ngayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "sMoneyLetter", this._moneyByLetter.sMoneyToLetter(num.ToString()));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00008130 File Offset: 0x00006330
		private decimal SumOfTotal_BH(DataTable dataTable, string sFildName)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + sFildName + ")", "1=1"), 0);
		}

		// Token: 0x04000018 RID: 24
		private DateTime NGAYINPHIEU;

		// Token: 0x04000019 RID: 25
		private MoneyByLetter sMoneyByLetter = new MoneyByLetter();

		// Token: 0x0400001A RID: 26
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
