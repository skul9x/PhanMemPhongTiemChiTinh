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
	// Token: 0x02000002 RID: 2
	public class INPHIEU_THANHTOAN_NGOAITRU1
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		private decimal SumOfTotal(DataTable dataTable)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(TONG_BN)+sum(PHU_THU)", "1=1"), 0);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000207D File Offset: 0x0000027D
		public INPHIEU_THANHTOAN_NGOAITRU1(DateTime NGAYINPHIEU)
		{
			this.NGAYINPHIEU = NGAYINPHIEU;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020A5 File Offset: 0x000002A5
		public INPHIEU_THANHTOAN_NGOAITRU1()
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020E4 File Offset: 0x000002E4
		private decimal TinhTongBienLai(DataTable dataTable)
		{
			return dataTable.AsEnumerable().Sum((DataRow c) => c.Field("TONG_BN"));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002140 File Offset: 0x00000340
		public void KYDONG_INPHIEU_DICHVU(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport, string khogiay)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			ReportDocument reportDocument = new ReportDocument();
			string tieude = "";
			string reportname = "";
			if (khogiay != null)
			{
				if (!(khogiay == "A4"))
				{
					if (khogiay == "A5")
					{
						reportDocument = Utility.GetReport("thanhtoan_13", ref tieude, ref reportname);
					}
				}
				else
				{
					reportDocument = Utility.GetReport("thanhtoan_Bienlai_Dichvu_A4", ref tieude, ref reportname);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument crpt = reportDocument;
				decimal tong = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TONG_BN"));
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				crpt.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(crpt, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(tong)));
				Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				objForm.crptViewer.ReportSource = crpt;
				objForm.ShowDialog();
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000022B4 File Offset: 0x000004B4
		public void LAOKHOA_INPHIEU_DICHVU(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("thanhtoan_crpt_PhieuDV_A5", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				crpt.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(crpt, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(m_dtReportPhieuThu).ToString()));
				Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				objForm.crptViewer.ReportSource = crpt;
				objForm.ShowDialog();
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000023BC File Offset: 0x000005BC
		public void LAOKHOA_INPHIEU_BIENLAI_BHYT_CHO_BN(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				crpt.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(crpt, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(m_dtReportPhieuThu).ToString()));
				Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				objForm.crptViewer.ReportSource = crpt;
				objForm.ShowDialog();
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000024C4 File Offset: 0x000006C4
		public void LAOKHOA_INPHIEU_DONGCHITRA(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("thanhtoan_PHIEUTHU_DONGCHITRA", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				crpt.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(crpt, "sMoneyLetter", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(m_dtReportPhieuThu, "SO_TIEN").ToString()));
				Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				objForm.crptViewer.ReportSource = crpt;
				objForm.ShowDialog();
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000025C0 File Offset: 0x000007C0
		public void LAOKHOA_INPHIEU_BAOHIEM_NGOAITRU(DataTable m_dtReportPhieuThu, string sTitleReport, DateTime ngayIn)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, true);
			m_dtReportPhieuThu.DefaultView.Sort = "THU_TU ASC";
			m_dtReportPhieuThu.AcceptChanges();
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("BHYT_InPhoi", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				crpt.SetDataSource(m_dtReportPhieuThu.DefaultView);
				Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(ngayIn));
				Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "THANH_TIEN").ToString()));
				Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_BH", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "BHCT").ToString()));
				Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_BN", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "BNCT").ToString()));
				Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_Khac", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "PHU_THU").ToString()));
				objForm.crptViewer.ReportSource = crpt;
				objForm.addTrinhKy_OnFormLoad();
				PrintDialog frmPrint = new PrintDialog();
				if (frmPrint.ShowDialog() == DialogResult.OK)
				{
					crpt.PrintOptions.PrinterName = frmPrint.PrinterSettings.PrinterName;
					crpt.PrintToPrinter((int)frmPrint.PrinterSettings.Copies, frmPrint.PrinterSettings.Collate, frmPrint.PrinterSettings.FromPage, frmPrint.PrinterSettings.ToPage);
				}
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000027B0 File Offset: 0x000009B0
		public void LAOKHOA_INPHIEU_BAOHIEM_NGOAITRU(DataTable m_dtReportPhieuThu, string sTitleReport, DateTime ngayIn, KcbLuotkham objPatientExam)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, true);
			m_dtReportPhieuThu.DefaultView.Sort = "THU_TU ASC";
			m_dtReportPhieuThu.AcceptChanges();
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("BHYT_Inphoi", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				objForm.NGAY = this.NGAYINPHIEU;
				crpt.SetDataSource(m_dtReportPhieuThu.DefaultView);
				Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(ngayIn));
				Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "THANH_TIEN").ToString()));
				Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_BH", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "BHCT").ToString()));
				Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_BN", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "BNCT").ToString()));
				Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_Khac", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "PHU_THU").ToString()));
				objForm.crptViewer.ReportSource = crpt;
				objForm.addTrinhKy_OnFormLoad();
				try
				{
					PrintDialog frmPrint = new PrintDialog();
					if (frmPrint.ShowDialog() == DialogResult.OK)
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).Execute();
						crpt.PrintOptions.PrinterName = frmPrint.PrinterSettings.PrinterName;
						crpt.PrintToPrinter((int)frmPrint.PrinterSettings.Copies, frmPrint.PrinterSettings.Collate, frmPrint.PrinterSettings.FromPage, frmPrint.PrinterSettings.ToPage);
					}
				}
				catch (Exception exception)
				{
					Utility.ShowMsg("Bạn cần cấu hình lại máy in ", "Thông báo", MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002A40 File Offset: 0x00000C40
		private decimal SumOfTotal(DataTable dataTable, string FiledName)
		{
			return Utility.DecimaltoDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(FiledName)));
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002A80 File Offset: 0x00000C80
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
				decimal phuthu = this.SumOfTotal(m_dtReportPhieuThu, "PHU_THU");
				decimal bnct = this.SumOfTotal(m_dtReportPhieuThu, "BNCT");
				decimal Total = bnct + phuthu;
				string tieude = "";
				string reportname = "";
				ReportDocument crpt = Utility.GetReport("thanhtoan_Bienlai_BHYT_A4", ref tieude, ref reportname);
				if (PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A4)
				{
					crpt = Utility.GetReport("thanhtoan_Bienlai_BHYT_A4", ref tieude, ref reportname);
				}
				else
				{
					crpt = Utility.GetReport("thanhtoan_Bienlai_BHYT_A5", ref tieude, ref reportname);
				}
				if (crpt != null)
				{
					frmPrintPreview objForm = new frmPrintPreview(sTitleReport, crpt, true, true);
					crpt.SetDataSource(m_dtReportPhieuThu.DefaultView);
					Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(ngayIn));
					Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(crpt, "sMoneyLetter", this._moneyByLetter.sMoneyToLetter(Total.ToString()));
					objForm.crptViewer.ReportSource = crpt;
					objForm.ShowDialog();
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002C28 File Offset: 0x00000E28
		private decimal SumOfTotal_BH(DataTable dataTable, string sFildName)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + sFildName + ")", "1=1"), 0);
		}

		// Token: 0x04000001 RID: 1
		private DateTime NGAYINPHIEU;

		// Token: 0x04000002 RID: 2
		private MoneyByLetter sMoneyByLetter = new MoneyByLetter();

		// Token: 0x04000003 RID: 3
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
