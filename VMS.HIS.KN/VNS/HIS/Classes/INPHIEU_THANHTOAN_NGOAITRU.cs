using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.Classes
{
	// Token: 0x02000003 RID: 3
	public class INPHIEU_THANHTOAN_NGOAITRU
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002C60 File Offset: 0x00000E60
		private decimal SumOfTotal(DataTable dataTable)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(TONG_BN)+sum(PHU_THU)", "1=1"), 0);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002C8D File Offset: 0x00000E8D
		public INPHIEU_THANHTOAN_NGOAITRU(DateTime NGAYINPHIEU)
		{
			this.NGAYINPHIEU = NGAYINPHIEU;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002CB5 File Offset: 0x00000EB5
		public INPHIEU_THANHTOAN_NGOAITRU()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002CF4 File Offset: 0x00000EF4
		private decimal TinhTongBienLai(DataTable dataTable)
		{
			return dataTable.AsEnumerable().Sum((DataRow c) => c.Field("tongtien_bnhan"));
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000030A0 File Offset: 0x000012A0
		public void INBIENLAI_QUAYTHUOC(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string khogiay)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			ReportDocument reportDocument = new ReportDocument();
			string tieude = "";
			string reportname = "";
			string reportcode = "";
			if (khogiay != null)
			{
				if (!(khogiay == "A4"))
				{
					if (khogiay == "A5")
					{
						reportcode = "quaythuoc_bienlaithanhtoan_A5";
						reportDocument = Utility.GetReport("quaythuoc_bienlaithanhtoan_A5", ref tieude, ref reportname);
					}
				}
				else
				{
					reportcode = "quaythuoc_bienlaithanhtoan_A4";
					reportDocument = Utility.GetReport("quaythuoc_bienlaithanhtoan_A4", ref tieude, ref reportname);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument crpt = reportDocument;
				var p = (from q in m_dtReportPhieuThu.AsEnumerable()
				group q by q.Field(KcbThanhtoan.Columns.IdThanhtoan) into r
				select new
				{
					_key = r.Key,
					tongtien_chietkhau_hoadon = r.Min((DataRow g) => g.Field("tongtien_chietkhau_hoadon")),
					tongtien_chietkhau_chitiet = r.Min((DataRow g) => g.Field("tongtien_chietkhau_chitiet")),
					tongtien_chietkhau = r.Min((DataRow g) => g.Field("tongtien_chietkhau"))
				}).ToList();
				decimal tong = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TT_BN"));
				decimal tong_ck_hoadon = p.Sum(c => c.tongtien_chietkhau_hoadon);
				decimal tong_ck = p.Sum(c => c.tongtien_chietkhau);
				tong -= tong_ck;
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				objForm.mv_sReportFileName = Path.GetFileName(reportname);
				objForm.mv_sReportCode = reportcode;
				crpt.SetDataSource(m_dtReportPhieuThu.DefaultView);
				Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(crpt, "tienmiengiam_hdon", tong_ck_hoadon);
				Utility.SetParameterValue(crpt, "tong_miengiam", tong_ck);
				Utility.SetParameterValue(crpt, "tongtien_bn", tong);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(crpt, "sTitleReport", tieude);
				Utility.SetParameterValue(crpt, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(tong)));
				Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				objForm.crptViewer.ReportSource = crpt;
				if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
				{
					objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
					objForm.ShowDialog();
				}
				else
				{
					objForm.addTrinhKy_OnFormLoad();
					crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
					crpt.PrintToPrinter(1, false, 0, 0);
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000033A0 File Offset: 0x000015A0
		public void LAOKHOA_INPHIEU_DICHVU(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("thanhtoan_crpt_PhieuDV_A5", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				objForm.mv_sReportFileName = Path.GetFileName(reportname);
				objForm.mv_sReportCode = "thanhtoan_crpt_PhieuDV_A5";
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

		// Token: 0x06000016 RID: 22 RVA: 0x000034C0 File Offset: 0x000016C0
		public void LAOKHOA_INPHIEU_BIENLAI_BHYT_CHO_BN(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				objForm.mv_sReportFileName = Path.GetFileName(reportname);
				objForm.mv_sReportCode = "thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5";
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

		// Token: 0x06000017 RID: 23 RVA: 0x000035E0 File Offset: 0x000017E0
		public void INPHIEU_DONGCHITRA(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("thanhtoan_PHIEUTHU_DONGCHITRA", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				objForm.mv_sReportFileName = Path.GetFileName(reportname);
				objForm.mv_sReportCode = "thanhtoan_PHIEUTHU_DONGCHITRA";
				crpt.SetDataSource(m_dtReportPhieuThu);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(crpt, "sMoneyLetter", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(m_dtReportPhieuThu, "SO_TIEN").ToString()));
				Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				objForm.crptViewer.ReportSource = crpt;
				if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
				{
					objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
					objForm.ShowDialog();
				}
				else
				{
					objForm.addTrinhKy_OnFormLoad();
					crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
					crpt.PrintToPrinter(1, false, 0, 0);
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003758 File Offset: 0x00001958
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
				objForm.mv_sReportFileName = Path.GetFileName(reportname);
				objForm.mv_sReportCode = "BHYT_InPhoi";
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

		// Token: 0x06000019 RID: 25 RVA: 0x00003960 File Offset: 0x00001B60
		public void INPHOI_BHYT(DataTable m_dtReportPhieuThu, DateTime ngayIn, KcbLuotkham objPatientExam)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			if (objPatientExam.Noitru == 1)
			{
				THU_VIEN_CHUNG.NoiTru_Sapxepthutuin(ref m_dtReportPhieuThu, true);
			}
			else
			{
				THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, true);
			}
			m_dtReportPhieuThu.DefaultView.Sort = "stt_in,stt_hthi_dichvu,stt_hthi_chitiet,stt_in_thuoc,ten_chitietdichvu";
			m_dtReportPhieuThu.AcceptChanges();
			string tieude = "";
			string reportname = "";
			ReportDocument crpt = Utility.GetReport("BHYT_InPhoi", ref tieude, ref reportname);
			if (crpt != null)
			{
				frmPrintPreview objForm = new frmPrintPreview(tieude, crpt, true, true);
				objForm.NGAY = this.NGAYINPHIEU;
				try
				{
					objForm.mv_sReportFileName = Path.GetFileName(reportname);
					objForm.mv_sReportCode = "BHYT_InPhoi";
					crpt.SetDataSource(m_dtReportPhieuThu.DefaultView);
					Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(ngayIn));
					Utility.SetParameterValue(crpt, "sTitleReport", tieude);
					Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "TT_KHONG_PHUTHU").ToString()));
					Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_BH", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "TT_BHYT").ToString()));
					Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_BN", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "TT_BN").ToString()));
					Utility.SetParameterValue(crpt, "sMoneyCharacter_Thanhtien_Khac", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal_BH(m_dtReportPhieuThu, "TT_PHUTHU").ToString()));
					Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, this.NGAYINPHIEU));
					objForm.crptViewer.ReportSource = crpt;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInPhoiBHYT))
					{
						objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						if (objForm.ShowDialog() == DialogResult.OK)
						{
							new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).Execute();
						}
					}
					else
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(globalVariables.SysDate).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(globalVariables.UserName).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objPatientExam.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objPatientExam.IdBenhnhan).Execute();
						objForm.addTrinhKy_OnFormLoad();
						crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						crpt.PrintToPrinter(1, false, 0, 0);
					}
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
				finally
				{
					Utility.FreeMemory(crpt);
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003D50 File Offset: 0x00001F50
		private decimal SumOfTotal(DataTable dataTable, string FiledName)
		{
			return Utility.DecimaltoDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(FiledName)));
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003ED8 File Offset: 0x000020D8
		public void INPHIEU_DICHVU(DataTable m_dtReportPhieuThu, DateTime NgayInPhieu, string khogiay)
		{
			Utility.UpdateLogotoDatatable(ref m_dtReportPhieuThu);
			m_dtReportPhieuThu.DefaultView.Sort = "stt_in ASC";
			m_dtReportPhieuThu.AcceptChanges();
			ReportDocument reportDocument = new ReportDocument();
			string tieude = "";
			string reportname = "";
			string reportCode = "";
			if (khogiay != null)
			{
				if (!(khogiay == "A4"))
				{
					if (khogiay == "A5")
					{
						reportCode = "thanhtoan_Bienlai_Dichvu_A5";
						reportDocument = Utility.GetReport("thanhtoan_Bienlai_Dichvu_A5", ref tieude, ref reportname);
					}
				}
				else
				{
					reportCode = "thanhtoan_Bienlai_Dichvu_A4";
					reportDocument = Utility.GetReport("thanhtoan_Bienlai_Dichvu_A4", ref tieude, ref reportname);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument crpt = reportDocument;
				var p = (from q in m_dtReportPhieuThu.AsEnumerable()
				group q by q.Field(KcbThanhtoan.Columns.IdThanhtoan) into r
				select new
				{
					_key = r.Key,
					tongtien_chietkhau_hoadon = r.Min((DataRow g) => g.Field("tongtien_chietkhau_hoadon")),
					tongtien_chietkhau_chitiet = r.Min((DataRow g) => g.Field("tongtien_chietkhau_chitiet")),
					tongtien_chietkhau = r.Min((DataRow g) => g.Field("tongtien_chietkhau"))
				}).ToList();
				decimal tong = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TT_BN"));
				decimal tong_ck_hoadon = p.Sum(c => c.tongtien_chietkhau_hoadon);
				decimal tong_ck = p.Sum(c => c.tongtien_chietkhau);
				tong -= tong_ck;
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, true);
				objForm.mv_sReportFileName = Path.GetFileName(reportname);
				objForm.mv_sReportCode = reportCode;
				crpt.SetDataSource(m_dtReportPhieuThu.DefaultView);
				Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(crpt, "Telephone", globalVariables.Branch_Phone);
				Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
				Utility.SetParameterValue(crpt, "tienmiengiam_hdon", tong_ck_hoadon);
				Utility.SetParameterValue(crpt, "tong_miengiam", tong_ck);
				Utility.SetParameterValue(crpt, "tongtien_bn", tong);
				Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(NgayInPhieu));
				Utility.SetParameterValue(crpt, "sTitleReport", tieude);
				Utility.SetParameterValue(crpt, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(tong)));
				Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, this.NGAYINPHIEU));
				objForm.crptViewer.ReportSource = crpt;
				if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
				{
					objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
					objForm.ShowDialog();
				}
				else
				{
					objForm.addTrinhKy_OnFormLoad();
					crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
					crpt.PrintToPrinter(1, false, 0, 0);
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00004358 File Offset: 0x00002558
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
				decimal tong = m_dtReportPhieuThu.AsEnumerable().Sum((DataRow c) => c.Field("TT_BN"));
				string tieude = "";
				string reportname = "";
				string reportcode = "thanhtoan_Bienlai_BHYT_A4_new";
				ReportDocument crpt = Utility.GetReport("thanhtoan_Bienlai_BHYT_A4_new", ref tieude, ref reportname);
				if (khogiay != null)
				{
					if (!(khogiay == "A4"))
					{
						if (khogiay == "A5")
						{
							reportcode = "thanhtoan_Bienlai_BHYT_A5_new";
							crpt = Utility.GetReport("thanhtoan_Bienlai_BHYT_A5_new", ref tieude, ref reportname);
						}
					}
					else
					{
						reportcode = "thanhtoan_Bienlai_BHYT_A4_new";
						crpt = Utility.GetReport("thanhtoan_Bienlai_BHYT_A4_new", ref tieude, ref reportname);
					}
				}
				if (crpt != null)
				{
					frmPrintPreview objForm = new frmPrintPreview(tieude, crpt, true, true);
					var p = (from q in m_dtReportPhieuThu.AsEnumerable()
					group q by q.Field(KcbThanhtoan.Columns.IdThanhtoan) into r
					select new
					{
						_key = r.Key,
						tongtien_chietkhau_hoadon = r.Min((DataRow g) => g.Field("tongtien_chietkhau_hoadon")),
						tongtien_chietkhau_chitiet = r.Min((DataRow g) => g.Field("tongtien_chietkhau_chitiet")),
						tongtien_chietkhau = r.Min((DataRow g) => g.Field("tongtien_chietkhau"))
					}).ToList();
					decimal tong_ck_hoadon = p.Sum(c => c.tongtien_chietkhau_hoadon);
					decimal tong_ck = p.Sum(c => c.tongtien_chietkhau);
					tong -= tong_ck;
					objForm.mv_sReportFileName = Path.GetFileName(reportname);
					objForm.mv_sReportCode = reportcode;
					crpt.SetDataSource(m_dtReportPhieuThu.DefaultView);
					Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(crpt, "Telephone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(crpt, "tienmiengiam_hdon", tong_ck_hoadon);
					Utility.SetParameterValue(crpt, "tong_miengiam", tong_ck);
					Utility.SetParameterValue(crpt, "tongtien_bn", tong);
					Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(crpt, "sTitleReport", tieude);
					Utility.SetParameterValue(crpt, "sMoneyCharacter", new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(tong)));
					Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, this.NGAYINPHIEU));
					objForm.crptViewer.ReportSource = crpt;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
					{
						objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						objForm.ShowDialog();
					}
					else
					{
						objForm.addTrinhKy_OnFormLoad();
						crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						crpt.PrintToPrinter(1, false, 0, 0);
					}
				}
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000046C0 File Offset: 0x000028C0
		private decimal SumOfTotal_BH(DataTable dataTable, string sFildName)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + sFildName + ")", "1=1"), 0);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000046F8 File Offset: 0x000028F8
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

		// Token: 0x0600001F RID: 31 RVA: 0x000047AC File Offset: 0x000029AC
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

		// Token: 0x06000020 RID: 32 RVA: 0x00004820 File Offset: 0x00002A20
		private void Inbienlai_Dichvu(int payment_id, bool IsTongHop)
		{
			try
			{
				KcbThanhtoan objPayment = ReadOnlyRecord<KcbThanhtoan>.FetchByID(payment_id);
				if (IsTongHop)
				{
					objPayment.IdThanhtoan = -1L;
				}
				DataTable m_dtReportPhieuThu = new KCB_THANHTOAN().LaythongtininbienlaiDichvu(objPayment);
				THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, false);
				m_dtReportPhieuThu.DefaultView.Sort = "stt_in ,stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu";
				THU_VIEN_CHUNG.CreateXML(m_dtReportPhieuThu, Application.StartupPath + "\\Xml4Reports\\Thanhtoan_InBienLai_DV.XML");
				if (m_dtReportPhieuThu.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu in phiếu (KCB_THANHTOAN_LAYTHONGTIN_INPHIEU_DICHVU)", "Thông báo");
				}
				else
				{
					this.INPHIEU_DICHVU(m_dtReportPhieuThu, globalVariables.SysDate, (PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A4) ? "A4" : "A5");
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000048EC File Offset: 0x00002AEC
		private void Inbienlai_quaythuoc(int payment_id, bool IsTongHop)
		{
			try
			{
				KcbThanhtoan objPayment = ReadOnlyRecord<KcbThanhtoan>.FetchByID(payment_id);
				if (IsTongHop)
				{
					objPayment.IdThanhtoan = -1L;
				}
				DataTable m_dtReportPhieuThu = new KCB_THANHTOAN().LaythongtininbienlaiDichvu(objPayment);
				THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, false);
				m_dtReportPhieuThu.DefaultView.Sort = "stt_in ,stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu";
				THU_VIEN_CHUNG.CreateXML(m_dtReportPhieuThu, Application.StartupPath + "\\Xml4Reports\\Thanhtoan_InBienLai_DV.XML");
				if (m_dtReportPhieuThu.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu in phiếu (KCB_THANHTOAN_LAYTHONGTIN_INPHIEU_DICHVU)", "Thông báo");
				}
				else
				{
					this.INBIENLAI_QUAYTHUOC(m_dtReportPhieuThu, globalVariables.SysDate, (PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A4) ? "A4" : "A5");
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000049B8 File Offset: 0x00002BB8
		private void Inbienlai_BHYT(int payment_id, bool IsTongHop)
		{
			try
			{
				KcbThanhtoan objPayment = ReadOnlyRecord<KcbThanhtoan>.FetchByID(payment_id);
				if (IsTongHop)
				{
					objPayment.IdThanhtoan = -1L;
				}
				DataTable m_dtReportPhieuThu = new KCB_THANHTOAN().LaythongtininbienlaiDichvu(objPayment);
				THU_VIEN_CHUNG.Sapxepthutuin(ref m_dtReportPhieuThu, true);
				m_dtReportPhieuThu.DefaultView.Sort = "stt_in ,stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu";
				if (m_dtReportPhieuThu.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy bản ghi ", "Thông báo");
				}
				else
				{
					this.INPHIEU_BIENLAI_BHYT(m_dtReportPhieuThu, globalVariables.SysDate, (PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A5) ? "A5" : "A4");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00004A84 File Offset: 0x00002C84
		public void IN_HOADON(int payment_ID)
		{
			try
			{
				DataTable dtPatientPayment = new KCB_THANHTOAN().Laythongtinhoadondo((long)payment_ID);
				THU_VIEN_CHUNG.CreateXML(dtPatientPayment, "thanhtoan_Hoadondo.xml");
				Utility.UpdateLogotoDatatable(ref dtPatientPayment);
				dtPatientPayment.Rows[0]["sotien_bangchu"] = new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(dtPatientPayment.Rows[0]["TONG_TIEN"]));
				string tieude = "";
				string reportname = "";
				ReportDocument report = Utility.GetReport("thanhtoan_Hoadondo", ref tieude, ref reportname);
				if (report != null)
				{
					frmPrintPreview objForm = new frmPrintPreview("", report, true, true);
					objForm.mv_sReportFileName = Path.GetFileName(reportname);
					objForm.mv_sReportCode = "thanhtoan_Hoadondo";
					report.SetDataSource(dtPatientPayment);
					Utility.SetParameterValue(report, "NGUOIIN", Utility.sDbnull(globalVariables.gv_strTenNhanvien, ""));
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "DateTime", Utility.FormatDateTime(Convert.ToDateTime(dtPatientPayment.Rows[0]["ngay_thanhtoan"])));
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithLocation(Convert.ToDateTime(dtPatientPayment.Rows[0]["ngay_thanhtoan"]), globalVariables.gv_strDiadiem));
					Utility.SetParameterValue(report, "sTitleReport", tieude);
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, Convert.ToDateTime(dtPatientPayment.Rows[0]["ngay_thanhtoan"])));
					objForm.crptViewer.ReportSource = report;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInHoadon, PropertyLib._MayInProperties.PreviewInHoadon))
					{
						objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInHoadon, 1);
						objForm.ShowDialog();
					}
					else
					{
						objForm.addTrinhKy_OnFormLoad();
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInHoadon;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004CE8 File Offset: 0x00002EE8
		public void InPhieuchi(long payment_ID)
		{
			try
			{
				DataTable dtPatientPayment = new KCB_THANHTOAN().KcbThanhtoanLaythongtinphieuchi(payment_ID);
				THU_VIEN_CHUNG.CreateXML(dtPatientPayment, "thanhtoan_phieuchi.xml");
				dtPatientPayment.Rows[0]["sotien_bangchu"] = new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(dtPatientPayment.Rows[0]["SO_TIEN"]));
				string tieude = "";
				string reportname = "";
				ReportDocument report = Utility.GetReport("thanhtoan_phieuchi", ref tieude, ref reportname);
				if (report != null)
				{
					frmPrintPreview objForm = new frmPrintPreview("", report, true, true);
					objForm.mv_sReportFileName = Path.GetFileName(reportname);
					objForm.mv_sReportCode = "thanhtoan_phieuchi";
					report.SetDataSource(dtPatientPayment);
					Utility.SetParameterValue(report, "NGUOIIN", Utility.sDbnull(globalVariables.gv_strTenNhanvien, ""));
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "DateTime", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem));
					Utility.SetParameterValue(report, "sTitleReport", tieude);
					objForm.crptViewer.ReportSource = report;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInHoadon, PropertyLib._MayInProperties.PreviewInHoadon))
					{
						objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInHoadon, 1);
						objForm.ShowDialog();
					}
					else
					{
						objForm.addTrinhKy_OnFormLoad();
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInHoadon;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thực hiện in hóa đơn mẫu. Liên hệ IT để được trợ giúp-->" + ex.Message);
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004EF0 File Offset: 0x000030F0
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
							DataTable dtData = SPs.BhytLaydulieuinphieudct(objLuotkham.MaLuotkham, new int?(Utility.Int32Dbnull(objLuotkham.IdBenhnhan))).GetDataSet().Tables[0];
							if (dtData.Rows.Count <= 0)
							{
								Utility.ShowMsg("Không tìm thấy thông tin phiếu đồng chi trả. Bạn cần kiểm tra xem đã in phôi BHYT chưa?", "Thông báo", MessageBoxIcon.Exclamation);
							}
							else if (Utility.DecimaltoDbnull(dtData.Compute("SUM(so_tien)", "1=1"), 0) > 0m)
							{
								new INPHIEU_THANHTOAN_NGOAITRU().INPHIEU_DONGCHITRA(dtData, globalVariables.SysDate, "PHIẾU THU ĐỒNG CHI TRẢ");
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
			catch (Exception exception)
			{
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000507C File Offset: 0x0000327C
		private void GetChanDoanPhu(string IDC_Phu, ref string ICD_Name, ref string ICD_Code)
		{
			try
			{
				List<string> lstICD = IDC_Phu.Split(new char[]
				{
					','
				}).ToList<string>();
				using (List<string>.Enumerator enumerator = lstICD.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string row = enumerator.Current;
						DataRow item = (from p in globalVariables.gv_dtDmucBenh.AsEnumerable()
						where row != null && p[DmucBenh.Columns.MaBenh].Equals(row)
						select p).FirstOrDefault<DataRow>();
						if (item != null)
						{
							ICD_Name = ICD_Name + item["ten_benh"].ToString() + ";";
							ICD_Code = ICD_Code + item["ma_benh"].ToString() + ";";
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

		// Token: 0x06000027 RID: 39 RVA: 0x000052BC File Offset: 0x000034BC
		public bool InPhoiBHYT(KcbLuotkham objLuotkham, DataTable m_dtPayment, DateTime ngayIn)
		{
			bool result;
			try
			{
				KcbPhieuDct objPhieuDct = this.CreatePhieuDongChiTra(objLuotkham, m_dtPayment);
				objPhieuDct.NgayTao = ngayIn;
				ActionResult actionResult = new KCB_THANHTOAN().UpdatePhieuDCT(objPhieuDct, objLuotkham);
				if (actionResult == ActionResult.Success)
				{
					DataTable mDtReportPhieuThu = new KCB_THANHTOAN().LaythongtinInphoiBHYT(-1, Utility.sDbnull(objLuotkham.MaLuotkham, ""), new int?(Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1)), 0);
					THU_VIEN_CHUNG.CreateXML(mDtReportPhieuThu);
					if (mDtReportPhieuThu.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu để in phôi BHYT ", "Thông báo");
						return false;
					}
					string ICD_Name = "";
					string ICD_Code = "";
					if (mDtReportPhieuThu.Rows.Count > 0)
					{
						this.GetChanDoanPhu(Utility.sDbnull(mDtReportPhieuThu.Rows[0]["ma_benhphu"], ""), ref ICD_Name, ref ICD_Code);
					}
					foreach (object obj in mDtReportPhieuThu.Rows)
					{
						DataRow drv = (DataRow)obj;
						drv["chuan_doanphu"] = ((Utility.sDbnull(drv["chuan_doanphu"]).Trim() == "") ? ICD_Name : (Utility.sDbnull(drv["chuan_doanphu"]) + ";" + ICD_Name));
						if (drv[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "1" || drv[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "0" || drv[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "4" || drv[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "8")
						{
							drv["ten_loaidichvu"] = string.Empty;
							drv["STT"] = 1;
							drv["id_loaidichvu"] = -1;
						}
						else if (drv[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "2")
						{
							string maLoaidichvu = Utility.sDbnull(drv["id_loaidichvu"], -1);
							DataRow objService = (from p in globalVariables.gv_dtDmucChung.AsEnumerable()
							where p[DmucChung.Columns.Loai].Equals("LOAIDICHVUCLS") && p[DmucChung.Columns.Ma].Equals(maLoaidichvu)
							select p).FirstOrDefault<DataRow>();
							if (objService != null)
							{
								drv["ten_loaidichvu"] = Utility.sDbnull(objService["ten"].ToString());
								drv["STT"] = Utility.sDbnull(objService["stt_hthi"]);
							}
						}
						else if (drv[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "3")
						{
							int drugId = Utility.Int32Dbnull(drv["id_dichvu"], -1);
							DataRow objDrug = (from p in globalVariables.gv_dtDanhMucThuoc.AsEnumerable()
							where p[DmucThuoc.Columns.IdThuoc].Equals(drugId)
							select p).FirstOrDefault<DataRow>();
							DataRow objLoaithuoc = (from p in globalVariables.gv_dtLoaiThuoc.AsEnumerable()
							where objDrug != null && p[DmucLoaithuoc.Columns.IdLoaithuoc].Equals(objDrug["id_loaithuoc"].ToString())
							select p).FirstOrDefault<DataRow>();
							if (objLoaithuoc != null && objDrug != null)
							{
								objDrug["kieu_thuocvattu"] = objLoaithuoc["kieu_thuocvattu"];
							}
							if (objDrug != null && objDrug["kieu_thuocvattu"].ToString() == "THUOC")
							{
								drv["id_loaidichvu"] = "THUOC";
								drv["STT"] = 1;
								drv["ten_loaidichvu"] = "3.1 Trong danh mục BHYT";
							}
							else
							{
								drv["id_loaidichvu"] = "VTTH";
								drv["STT"] = 2;
								drv["ten_loaidichvu"] = "Vật tư tiêu hao";
							}
						}
						else if (drv[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "5")
						{
							drv["id_loaidichvu"] = "VTTH";
							drv["STT"] = 2;
							drv["ten_loaidichvu"] = "Vật tư tiêu hao";
						}
						if (drv[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "11")
						{
							drv["id_loaidichvu"] = 1;
							drv["STT"] = 1;
							drv["ten_loaidichvu"] = "Chi phí thêm  ";
						}
					}
					mDtReportPhieuThu.AcceptChanges();
					new INPHIEU_THANHTOAN_NGOAITRU(objPhieuDct.NgayTao).INPHOI_BHYT(mDtReportPhieuThu, ngayIn, objLuotkham);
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

		// Token: 0x06000028 RID: 40 RVA: 0x0000588C File Offset: 0x00003A8C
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

		// Token: 0x04000006 RID: 6
		private DateTime NGAYINPHIEU;

		// Token: 0x04000007 RID: 7
		private MoneyByLetter sMoneyByLetter = new MoneyByLetter();

		// Token: 0x04000008 RID: 8
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
