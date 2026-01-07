using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200000C RID: 12
	public class thuoc_baocao
	{
		// Token: 0x0600008A RID: 138 RVA: 0x0000CBF8 File Offset: 0x0000ADF8
		public static void BaocaoNhapxuatThuoc(DataTable m_dtReport, string kieubaocao, string kieuthuoc_vt, string sTitleReport, string _tondau, string _toncuoi, DateTime NgayIn, string FromDateToDate, string tenkho, bool theonhom)
		{
			string pVal = "";
			string path = "";
			string text;
			if (theonhom)
			{
				if (kieubaocao == "0")
				{
					text = "thuoc_baocao_nhapxuatthuoc_theonhom";
				}
				else if (kieubaocao == "1")
				{
					text = "thuoc_baocao_nhapthuoc_theonhom";
				}
				else
				{
					text = "thuoc_baocao_xuatthuoc_theonhom";
				}
			}
			else if (kieubaocao == "0")
			{
				text = "thuoc_baocao_nhapxuatthuoc";
			}
			else if (kieubaocao == "1")
			{
				text = "thuoc_baocao_nhapthuoc";
			}
			else
			{
				text = "thuoc_baocao_xuatthuoc";
			}
			ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					if (theonhom)
					{
						m_dtReport.DefaultView.Sort = "stt_hthi_nhom,tenbietduoc";
					}
					else
					{
						m_dtReport.DefaultView.Sort = "tenbietduoc";
					}
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000CE50 File Offset: 0x0000B050
		public static void Baocao_thuoc_bangcandoi(DataTable m_dtReport, string kieubaocao, string kieuthuoc_vt, string sTitleReport, string _tondau, string _toncuoi, DateTime NgayIn, string FromDateToDate, string tenkho, bool theonhom)
		{
			string pVal = "";
			string path = "";
			string text = "thuoc_baocao_bangcandoi";
			ReportDocument reportDocument = null;
			reportDocument = Utility.GetReport(text, ref pVal, ref path);
			if (reportDocument != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, reportDocument, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					reportDocument.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(reportDocument, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(reportDocument, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(reportDocument, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(reportDocument, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(reportDocument, "Tondau", _tondau);
					Utility.SetParameterValue(reportDocument, "Toncuoi", _toncuoi);
					Utility.SetParameterValue(reportDocument, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(reportDocument, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(reportDocument, "tenkho", tenkho);
					Utility.SetParameterValue(reportDocument, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(reportDocument, "sTitleReport", pVal);
					Utility.SetParameterValue(reportDocument, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(reportDocument, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = reportDocument;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
				finally
				{
					Utility.FreeMemory(reportDocument);
				}
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000D024 File Offset: 0x0000B224
		public static void BaocaoNhapxuattonTheoquy(DataTable m_dtReport, string kieubaocao, string kieuthuoc_vt, string sTitleReport, string _tondau, string _toncuoi, DateTime NgayIn, string FromDateToDate, string tenkho, bool theonhom)
		{
			string pVal = "";
			string path = "";
			string text;
			if (kieuthuoc_vt.Contains("THUOC"))
			{
				if (theonhom)
				{
					if (kieubaocao == "0")
					{
						text = "thuoc_baocao_nhapxuatton_theoquy_theonhom";
					}
					else if (kieubaocao == "1")
					{
						text = "thuoc_baocao_nhap_theoquy_theonhom";
					}
					else
					{
						text = "thuoc_baocao_xuat_theoquy_theonhom";
					}
				}
				else if (kieubaocao == "0")
				{
					text = "thuoc_baocao_nhapxuatton_theoquy";
				}
				else if (kieubaocao == "1")
				{
					text = "thuoc_baocao_nhap_theoquy";
				}
				else
				{
					text = "thuoc_baocao_xuat_theoquy";
				}
			}
			else if (theonhom)
			{
				text = "vt_baocao_nhapxuatton_theoquy_theonhom";
			}
			else
			{
				text = "vt_baocao_nhapxuatton_theoquy";
			}
			ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				string strNumber = thuoc_baocao.TinhTong(m_dtReport, "TT_TONCUOI");
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					if (theonhom)
					{
						m_dtReport.DefaultView.Sort = "stt_hthi_nhom,tenbietduoc";
					}
					else
					{
						m_dtReport.DefaultView.Sort = "tenbietduoc";
					}
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "Tondau", _tondau);
					Utility.SetParameterValue(report, "Toncuoi", _toncuoi);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "thanhtien_bangchu", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000D2F4 File Offset: 0x0000B4F4
		public static void BaocaoXuatthuoctheoKhoaNoitru(DataTable m_dtReport, string kieubaocao, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho, string tenkhoa, bool theonhom)
		{
			string pVal = "";
			string path = "";
			string text = "thuoc_baocao_xuatthuocnoitru";
			if (kieubaocao == "0")
			{
				text = "thuoc_baocao_xuatthuocnoitru_tonghop";
			}
			ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "Khoalinh", tenkhoa);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
		public static void Inphieutonghoplinhthuocnoitru(TPhieuCapphatNoitru objDPhieuCapphat, DataTable dataTable)
		{
			if (objDPhieuCapphat != null)
			{
				if (objDPhieuCapphat.KieuThuocVt == "VT")
				{
					thuoc_baocao.PhieuTongHopLinhThuoc(dataTable, objDPhieuCapphat.NgayNhap, "thuoc_noitru_phieutonghopvattunoitru");
				}
				else
				{
					EnumerableRowCollection<DataRow> source = from thuoc in dataTable.AsEnumerable()
					where Utility.Int32Dbnull(thuoc[DmucThuoc.Columns.TinhChat]) >= 1
					select thuoc;
					if (source.Any<DataRow>())
					{
						DataTable dataTable2 = source.CopyToDataTable<DataRow>();
						if (dataTable2 != null)
						{
							thuoc_baocao.PhieuTongHopLinhThuoc(dataTable2, objDPhieuCapphat.NgayNhap, "thuoc_noitru_phieutonghopthuocgaynghiennoitru");
						}
						source = from thuoc in dataTable.AsEnumerable()
						where Utility.Int32Dbnull(thuoc[DmucThuoc.Columns.TinhChat]) == 0
						select thuoc;
						if (source.Any<DataRow>())
						{
							DataTable dataTable3 = source.CopyToDataTable<DataRow>();
							if (dataTable3 != null)
							{
								thuoc_baocao.PhieuTongHopLinhThuoc(dataTable3, objDPhieuCapphat.NgayNhap, "thuoc_noitru_phieutonghopthuocnoitru");
							}
						}
					}
					else
					{
						source = from thuoc in dataTable.AsEnumerable()
						where Utility.Int32Dbnull(thuoc[DmucThuoc.Columns.TinhChat], 0) == 0
						select thuoc;
						if (source.Any<DataRow>())
						{
							dataTable = source.CopyToDataTable<DataRow>();
							if (dataTable != null)
							{
								DataTable dataTable4 = thuoc_baocao.PhieuLinhThuoc(dataTable, "THUOC");
								if (dataTable4 != null)
								{
									thuoc_baocao.PhieuTongHopLinhThuoc(dataTable, objDPhieuCapphat.NgayNhap, "thuoc_noitru_phieutonghopthuocnoitru");
								}
								dataTable4 = thuoc_baocao.PhieuLinhThuoc(dataTable, "VT");
								if (dataTable4 != null)
								{
									thuoc_baocao.PhieuTongHopLinhThuoc(dataTable, objDPhieuCapphat.NgayNhap, "thuoc_noitru_phieutonghopvattunoitru");
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000D6A0 File Offset: 0x0000B8A0
		public static void InPhieutrathuocthua(TPhieutrathuocthua objPhieutrathuocthua, string sTitleReport, DateTime NgayIn)
		{
			if (PropertyLib._TrathuocthuaProperties.Kieuin == 1)
			{
				thuoc_baocao.InPhieutrathuocthuaTonghop(objPhieutrathuocthua, sTitleReport, NgayIn);
			}
			else if (PropertyLib._TrathuocthuaProperties.Kieuin == 2)
			{
				thuoc_baocao.InPhieutrathuocthuaChitiet(objPhieutrathuocthua, sTitleReport, NgayIn);
			}
			else
			{
				thuoc_baocao.InPhieutrathuocthuaTonghop(objPhieutrathuocthua, sTitleReport, NgayIn);
				thuoc_baocao.InPhieutrathuocthuaChitiet(objPhieutrathuocthua, sTitleReport, NgayIn);
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000D700 File Offset: 0x0000B900
		public static void InPhieutrathuocthuaTonghop(TPhieutrathuocthua objPhieutrathuocthua, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = SPs.ThuocNoitruInTonghopPhieutrathuocthua(new long?(objPhieutrathuocthua.Id)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_noitru_phieutrathuocthua");
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_noitru_phieutrathuocthua", ref pVal, ref path);
				if (report != null)
				{
					Utility.UpdateLogotoDatatable(ref dataTable);
					frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
					try
					{
						dataTable.AcceptChanges();
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "thuoc_noitru_phieutrathuocthua";
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "sTitleReport", pVal);
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
					catch (Exception ex)
					{
						Utility.CatchException(ex);
					}
				}
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000D84C File Offset: 0x0000BA4C
		public static void InPhieutrathuocthuaChitiet(TPhieutrathuocthua objPhieutrathuocthua, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = SPs.ThuocNoitruInChitietPhieutrathuocthua(new long?(objPhieutrathuocthua.Id)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_noitru_phieutrathuocthua_chitiet");
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_noitru_phieutrathuocthua_chitiet", ref pVal, ref path);
				if (report != null)
				{
					Utility.UpdateLogotoDatatable(ref dataTable);
					frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
					try
					{
						dataTable.AcceptChanges();
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "thuoc_noitru_phieutrathuocthua_chitiet";
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "sTitleReport", pVal);
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
					catch (Exception ex)
					{
						Utility.CatchException(ex);
					}
				}
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000D998 File Offset: 0x0000BB98
		public static void PhieuTongHopLinhThuoc(DataTable m_dtReport, DateTime Ngaylapphieu, string reportcode)
		{
			try
			{
				if (m_dtReport.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu để in. Mời bạn kiểm tra lại", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport(reportcode, ref text, ref path);
					if (report != null)
					{
						THU_VIEN_CHUNG.CreateXML(m_dtReport, "thuoc_noitru_phieutonghopvattunoitru.XML");
						report.SetDataSource(m_dtReport);
						frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, m_dtReport.Rows.Count > 0);
						Utility.UpdateLogotoDatatable(ref m_dtReport);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = reportcode;
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(Ngaylapphieu));
						Utility.SetParameterValue(report, "sTitleReport", text);
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000DB38 File Offset: 0x0000BD38
		private static DataTable PhieuLinhThuoc(DataTable m_dtreport, string kieuvattuthuoc)
		{
			EnumerableRowCollection<DataRow> source = from thuoc in m_dtreport.AsEnumerable()
			where Utility.sDbnull(thuoc[DmucThuoc.Columns.KieuThuocvattu]) == kieuvattuthuoc
			select thuoc;
			DataTable result;
			if (source.Any<DataRow>())
			{
				result = source.CopyToDataTable<DataRow>();
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000DB88 File Offset: 0x0000BD88
		public static void Baocaoxuatvacxintuyehuyen(DataTable m_dtReport, string tenbaocao, string sTitleReport, DateTime NgayIn, string FromDateToDate)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport(tenbaocao, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				string text = thuoc_baocao.TinhTong(m_dtReport);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = tenbaocao;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, NgayIn));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		public static void BaocaoNhapkhoChitiet(DataTable m_dtReport, string tenbaocao, string sTitleReport, DateTime NgayIn, string FromDateToDate)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport(tenbaocao, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				string text = thuoc_baocao.TinhTong(m_dtReport);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = tenbaocao;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000DDF8 File Offset: 0x0000BFF8
		public static void BaocaohuythuocChitiet(DataTable m_dtReport, string tenbaocao, string sTitleReport, DateTime NgayIn, string FromDateToDate)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport(tenbaocao, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				string strNumber = thuoc_baocao.TinhTong(m_dtReport);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = tenbaocao;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000DF30 File Offset: 0x0000C130
		public static void Baocaotrathuocnhacungcap(DataTable m_dtReport, string tenbaocao, string sTitleReport, DateTime NgayIn, string FromDateToDate)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport(tenbaocao, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				string strNumber = thuoc_baocao.TinhTong(m_dtReport);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = tenbaocao;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000E068 File Offset: 0x0000C268
		public static void BaocaoThanhlythuoc(DataTable m_dtReport, string tenbaocao, string sTitleReport, DateTime NgayIn, string FromDateToDate)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport(tenbaocao, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				string strNumber = thuoc_baocao.TinhTong(m_dtReport);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = tenbaocao;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000E1A0 File Offset: 0x0000C3A0
		public static void BaocaoNhapxuattonKhochan(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho, bool theonhom)
		{
			string text = "";
			string path = "";
			string text2;
			if (kieuthuoc_vt == "THUOC")
			{
				if (theonhom)
				{
					text2 = "thuoc_baocao_nhapxuatton_khochan_theonhom";
				}
				else
				{
					text2 = "thuoc_baocao_nhapxuatton_khochan";
				}
			}
			else if (theonhom)
			{
				text2 = "vt_baocao_nhapxuatton_khochan_theonhom";
			}
			else
			{
				text2 = "vt_baocao_nhapxuatton_khochan";
			}
			ReportDocument report = Utility.GetReport(text2, ref text, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text2;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000E350 File Offset: 0x0000C550
		public static void BaocaoPhanungthongthuongSautiemchung(DataTable m_dtReport, DateTime NgayIn, string FromDateToDate, bool theonhom)
		{
			string text = "";
			string path = "";
			string text2;
			if (theonhom)
			{
				text2 = "vacxin_baocao_phanungthongthuong_sautiemchung_theonhom";
			}
			else
			{
				text2 = "vacxin_baocao_phanungthongthuong_sautiemchung";
			}
			ReportDocument report = Utility.GetReport(text2, ref text, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text2;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					if (theonhom)
					{
						m_dtReport.DefaultView.Sort = "stt_hthi_loaithuoc,tenthuoc_bietduoc";
					}
					else
					{
						m_dtReport.DefaultView.Sort = "tenthuoc_bietduoc";
					}
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", text);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
		public static void BaocaoPhanungnangSautiemchung(DataTable m_dtReport, DateTime NgayIn, string FromDateToDate, bool theonhom)
		{
			string text = "";
			string path = "";
			string text2;
			if (theonhom)
			{
				text2 = "vacxin_baocao_phanungnang_sautiemchung_theonhom";
			}
			else
			{
				text2 = "vacxin_baocao_phanungnang_sautiemchung";
			}
			ReportDocument report = Utility.GetReport(text2, ref text, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text2;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					if (theonhom)
					{
						m_dtReport.DefaultView.Sort = "stt_hthi_loaithuoc,ten_benhnhan,tenthuoc_bietduoc";
					}
					else
					{
						m_dtReport.DefaultView.Sort = "ten_benhnhan,tenthuoc_bietduoc";
					}
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "ten_donvi", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", text);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000E610 File Offset: 0x0000C810
		public static void BaocaotinhinhsudungVacxin(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, string _tondau, string _toncuoi, DateTime NgayIn, string FromDateToDate, string tenkho, bool theonhom)
		{
			string pVal = "";
			string path = "";
			string text;
			if (theonhom)
			{
				text = "vacxin_baocao_tinhinhsudung_theonhom";
			}
			else
			{
				text = "vacxin_baocao_tinhinhsudung";
			}
			ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					if (theonhom)
					{
						m_dtReport.DefaultView.Sort = "stt_hthi_nhom,tenbietduoc";
					}
					else
					{
						m_dtReport.DefaultView.Sort = "tenbietduoc";
					}
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "Tondau", _tondau);
					Utility.SetParameterValue(report, "Toncuoi", _toncuoi);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000E788 File Offset: 0x0000C988
		public static void BaocaoNhapxuattonTheoquy(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, string _tondau, string _toncuoi, DateTime NgayIn, string FromDateToDate, string tenkho, bool theonhom)
		{
			string pVal = "";
			string path = "";
			string text;
			if (kieuthuoc_vt.Contains("THUOC"))
			{
				if (theonhom)
				{
					text = "thuoc_baocao_nhapxuatton_theoquy_theonhom";
				}
				else
				{
					text = "thuoc_baocao_nhapxuatton_theoquy";
				}
			}
			else if (theonhom)
			{
				text = "vt_baocao_nhapxuatton_theoquy_theonhom";
			}
			else
			{
				text = "vt_baocao_nhapxuatton_theoquy";
			}
			ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				string strNumber = thuoc_baocao.TinhTong(m_dtReport, "TT_TONCUOI");
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					if (theonhom)
					{
						m_dtReport.DefaultView.Sort = "stt_hthi_nhom,tenbietduoc";
					}
					else
					{
						m_dtReport.DefaultView.Sort = "tenbietduoc";
					}
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "Tondau", _tondau);
					Utility.SetParameterValue(report, "Toncuoi", _toncuoi);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "thanhtien_bangchu", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000E9C8 File Offset: 0x0000CBC8
		public static void BaocaoNhapxuattonTheoKhoanoitru(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, string _tondau, string _toncuoi, DateTime NgayIn, string FromDateToDate, string tenkhoa, bool theonhom)
		{
			string pVal = "";
			string path = "";
			string text;
			if (kieuthuoc_vt.Contains("THUOC"))
			{
				if (theonhom)
				{
					text = "thuoc_baocao_nhapxuatton_theokhoanoitru_theonhom";
				}
				else
				{
					text = "thuoc_baocao_nhapxuatton_theokhoanoitru";
				}
			}
			else if (theonhom)
			{
				text = "vt_baocao_nhapxuatton_theokhoanoitru_theonhom";
			}
			else
			{
				text = "vt_baocao_nhapxuatton_theokhoanoitru";
			}
			ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				string strNumber = thuoc_baocao.TinhTong(m_dtReport, "TT_TONCUOI");
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					if (theonhom)
					{
						m_dtReport.DefaultView.Sort = "stt_hthi_nhom,tenbietduoc";
					}
					else
					{
						m_dtReport.DefaultView.Sort = "tenbietduoc";
					}
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "Tondau", _tondau);
					Utility.SetParameterValue(report, "Toncuoi", _toncuoi);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkhoa", tenkhoa);
					Utility.SetParameterValue(report, "thanhtien_bangchu", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000EC08 File Offset: 0x0000CE08
		public static void Baocaohuychot(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, string dieukienbaocao, bool theonhom)
		{
			string pVal = "";
			string path = "";
			string text;
			if (kieuthuoc_vt.Contains("THUOC"))
			{
				if (theonhom)
				{
					text = "thuoc_baocao_huychot_theonhom";
				}
				else
				{
					text = "thuoc_baocao_huychot";
				}
			}
			else if (theonhom)
			{
				text = "vt_baocao_huychot_theonhom";
			}
			else
			{
				text = "vt_baocao_huychot";
			}
			ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = text;
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					if (theonhom)
					{
						m_dtReport.DefaultView.Sort = "stt_hthi_nhom,tenbietduoc";
					}
					else
					{
						m_dtReport.DefaultView.Sort = "tenbietduoc";
					}
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport.DefaultView);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "dieukienbaocao", dieukienbaocao);
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txttrinhky", "");
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000EDDC File Offset: 0x0000CFDC
		public static void BaocaoNhapxuattonKhochanTheonhom(DataTable m_dtReport, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport("CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI", ref text, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI";
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000EF34 File Offset: 0x0000D134
		public static void BaocaoNhapxuattonKhole(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho, bool Nhomthuoc)
		{
			string pVal = "";
			string path = "";
			string mv_sReportCode;
			ReportDocument report;
			if (kieuthuoc_vt.Contains("THUOC"))
			{
				if (Nhomthuoc)
				{
					mv_sReportCode = "thuoc_baocao_nhapxuattonkhole_theonhom";
					report = Utility.GetReport("thuoc_baocao_nhapxuattonkhole_theonhom", ref pVal, ref path);
				}
				else
				{
					mv_sReportCode = "thuoc_baocao_nhapxuattonkhole";
					report = Utility.GetReport("thuoc_baocao_nhapxuattonkhole", ref pVal, ref path);
				}
			}
			else if (Nhomthuoc)
			{
				mv_sReportCode = "vt_baocao_nhapxuattonkhole_theonhom";
				report = Utility.GetReport("vt_baocao_nhapxuattonkhole_theonhom", ref pVal, ref path);
			}
			else
			{
				mv_sReportCode = "vt_baocao_nhapxuattonkhole";
				report = Utility.GetReport("vt_baocao_nhapxuattonkhole", ref pVal, ref path);
			}
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = mv_sReportCode;
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000F114 File Offset: 0x0000D314
		public static void ThuocSovatlieuchitiet(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_sovatlieu_chitiet" : "thuoc_sovatlieu_chitiet", ref pVal, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ((kieuthuoc_vt == "THUOC") ? "thuoc_sovatlieu_chitiet" : "thuoc_sovatlieu_chitiet");
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000F280 File Offset: 0x0000D480
		public static void ThuocBaocaophatsinh(DataTable m_dtReport, string ma_baocao, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport(ma_baocao, ref pVal, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ma_baocao;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		public static void ThethuocChitiet(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_chitiet" : "vt_thevt_chitiet", ref pVal, ref path);
			THU_VIEN_CHUNG.CreateXML(m_dtReport, "thuoc_thethuoc_chitiet.XML");
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_chitiet" : "vt_thevt_chitiet");
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000F54C File Offset: 0x0000D74C
		public static void Thethuoc(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc" : "vt_thevt", ref text, ref path);
			THU_VIEN_CHUNG.CreateXML(m_dtReport, "thuoc_thethuoc.XML");
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc" : "vt_thevt");
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000F704 File Offset: 0x0000D904
		public static void ThethuocThang(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_thang" : "vt_thevt_thang", ref text, ref path);
			THU_VIEN_CHUNG.CreateXML(m_dtReport, "thuoc_thethuoc_thang.XML");
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_thang" : "vt_thevt_thang");
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000F8BC File Offset: 0x0000DABC
		public static void ThethuocNgay(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_ngay" : "vt_thevt_ngay", ref text, ref path);
			THU_VIEN_CHUNG.CreateXML(m_dtReport, "thuoc_thethuoc_ngay.XML");
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_ngay" : "vt_thevt_ngay");
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000FA74 File Offset: 0x0000DC74
		public static void Thethuockhochan(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_khochan" : "vt_thevt_khochan", ref text, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_khochan" : "vt_thevt_khochan");
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000FBF8 File Offset: 0x0000DDF8
		public static void Bienbankiemkethuoc(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho, int songayhethan)
		{
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_bienban_kiemkethuoc" : "thuoc_bienban_kiemkevattu", ref text, ref text2);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				Utility.InsertThanhphanKiemKe(ref m_dtReport, -1, "KIEMKE");
				try
				{
					THU_VIEN_CHUNG.CreateXML(m_dtReport, "Bienbankiemkethuoc.XML");
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(text2);
					frmPrintPreview.mv_sReportCode = text2;
					Utility.SetParameterValue(report, "ReportCondition", FromDateToDate);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "ReportTitle", text);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "DayOfWarning", songayhethan);
					Utility.SetParameterValue(report, "ngay_in", NgayIn.ToString("dd/MM/yyyy"));
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
				finally
				{
					Utility.FreeMemory(report);
				}
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000FDC8 File Offset: 0x0000DFC8
		public static void Thethuoctutruc(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_tutruc" : "vt_thevt_tutruc", ref text, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_tutruc" : "vt_thevt_tutruc");
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", text);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000FF4C File Offset: 0x0000E14C
		public static void ThethuocKhole(DataTable m_dtReport, string kieuthuoc_vt, string sTitleReport, DateTime NgayIn, string FromDateToDate, string tenkho)
		{
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_khole" : "vt_thevt_khole", ref text, ref path);
			if (report != null)
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, m_dtReport.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = ((kieuthuoc_vt == "THUOC") ? "thuoc_thethuoc_khole" : "vt_thevt_khole");
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "tenkho", tenkho);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", text);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000100D0 File Offset: 0x0000E2D0
		public static void baocao_nhapthuoctheo_nhacungcap(DataTable m_dtReport, string tenbaocao, string sTitleReport, DateTime NgayIn, string FromDateToDate)
		{
			MoneyByLetter moneyByLetter = new MoneyByLetter();
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport(tenbaocao, ref pVal, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				string text = thuoc_baocao.TinhTong(m_dtReport, "thanhtien");
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = tenbaocao;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "Department_Name", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(text));
					Utility.SetParameterValue(report, "TongSoTien", text);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00010254 File Offset: 0x0000E454
		public static void Baocaothuochethan(DataTable m_dtReport, string sTitleReport, DateTime NgayIn, string FromDateToDate)
		{
			MoneyByLetter moneyByLetter = new MoneyByLetter();
			string text = "";
			string path = "";
			ReportDocument report = Utility.GetReport("thuoc_baocao_thuochethan", ref text, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, m_dtReport.Rows.Count > 0);
				string text2 = thuoc_baocao.TinhTong(m_dtReport, "thanhtien");
				Utility.UpdateLogotoDatatable(ref m_dtReport);
				try
				{
					m_dtReport.AcceptChanges();
					report.SetDataSource(m_dtReport);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_baocao_thuochethan";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "FromDateToDate", FromDateToDate);
					Utility.SetParameterValue(report, "KhoaPhong", globalVariables.KhoaDuoc);
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(text2));
					Utility.SetParameterValue(report, "TongSoTien", text2);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000103E0 File Offset: 0x0000E5E0
		private static string TinhTong(DataTable dataTable)
		{
			return Utility.sDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(TPhieuNhapxuatthuocChitiet.ThanhTienColumn.ColumnName)));
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00010450 File Offset: 0x0000E650
		private static string TinhTong(DataTable dataTable, string ColName)
		{
			return Utility.sDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(ColName)));
		}
	}
}
