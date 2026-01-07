using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200000B RID: 11
	public class thuoc_phieuin_nhapxuat
	{
		// Token: 0x0600007B RID: 123 RVA: 0x0000B610 File Offset: 0x00009810
		public static void InphieuNhapkho(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = new THUOC_NHAPKHO().Laythongtininphieunhapkhothuoc(new int?(IDPhieuNhap));
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieu_nhapkho.xml");
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				string strNumber = thuoc_phieuin_nhapxuat.TinhTong(dataTable, TPhieuNhapxuatthuocChitiet.ThanhTienColumn.ColumnName);
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_phieunhapkho", ref pVal, ref path);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, dataTable.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref dataTable);
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_phieunhapkho";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x0600007C RID: 124 RVA: 0x0000B7C8 File Offset: 0x000099C8
		public static void InphieuNhapkhoKiemNhap(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = new THUOC_NHAPKHO().Laythongtininphieunhapkhothuoc(new int?(IDPhieuNhap));
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				string strNumber = thuoc_phieuin_nhapxuat.TinhTong(dataTable, TPhieuNhapxuatthuocChitiet.ThanhTienColumn.ColumnName);
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_phieunhapkho_kiemnhap", ref pVal, ref path);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, dataTable.Rows.Count > 0);
				Utility.UpdateLogotoDatatable(ref dataTable);
				Utility.InsertThanhphanKiemKe(ref dataTable, -1, "KIEMNHAP");
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieu_nhapkhokiemnhap.xml");
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_phieunhapkho";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x0600007D RID: 125 RVA: 0x0000B988 File Offset: 0x00009B88
		public static void InphieuThanhly(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = SPs.ThuocLaythongtininphieuXuatkhothuoc(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				string strNumber = thuoc_phieuin_nhapxuat.TinhTong(dataTable, TPhieuNhapxuatthuocChitiet.ThanhTienColumn.ColumnName);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_bienban_thanhly");
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_bienban_thanhly", ref pVal, ref path);
				Utility.UpdateLogotoDatatable(ref dataTable);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_bienban_thanhly";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x0600007E RID: 126 RVA: 0x0000BB38 File Offset: 0x00009D38
		public static void InphieuHuythuoc(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = SPs.ThuocLaythongtininphieuXuatkhothuoc(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				MoneyByLetter moneyByLetter = new MoneyByLetter();
				string strNumber = thuoc_phieuin_nhapxuat.TinhTong(dataTable, TPhieuNhapxuatthuocChitiet.ThanhTienColumn.ColumnName);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_bienban_huythuoc");
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_bienban_huythuoc", ref pVal, ref path);
				Utility.UpdateLogotoDatatable(ref dataTable);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_bienban_huythuoc";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x0600007F RID: 127 RVA: 0x0000BCE8 File Offset: 0x00009EE8
		public static void InphieuDutru(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = SPs.ThuocLaydulieuinphieuchuyenkho2lien(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieudutru");
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_phieudutru", ref pVal, ref path);
				Utility.UpdateLogotoDatatable(ref dataTable);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_phieudutru";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x06000080 RID: 128 RVA: 0x0000BE60 File Offset: 0x0000A060
		public static void Inphieulinhtaikhoa(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = SPs.ThuocLaydulieuinphieuchuyenkho2lien(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieulinh_taikhoa");
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_phieulinh_taikhoa", ref pVal, ref path);
				string strNumber = thuoc_phieuin_nhapxuat.TinhTong(dataTable, "THANHTIEN_XUAT");
				Utility.UpdateLogotoDatatable(ref dataTable);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_phieulinh_taikhoa";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "sMoneyLetter", new MoneyByLetter().sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x06000081 RID: 129 RVA: 0x0000BFFC File Offset: 0x0000A1FC
		public static void InphieuXuatkho(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = SPs.ThuocLaydulieuinphieuchuyenkho2lien(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieu_xuatkho_1lien");
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_phieu_xuatkho_1lien", ref pVal, ref path);
				string strNumber = thuoc_phieuin_nhapxuat.TinhTong(dataTable, "THANHTIEN_XUAT");
				Utility.UpdateLogotoDatatable(ref dataTable);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_phieu_xuatkho_1lien";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "sMoneyLetter", new MoneyByLetter().sMoneyToLetter(strNumber));
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x06000082 RID: 130 RVA: 0x0000C198 File Offset: 0x0000A398
		public static void InBienBanGiaoHang(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			DataTable dataTable = SPs.ThuocLaydulieuinphieuchuyenkho2lien(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieu_bienbangiaohang");
				string pVal = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thuoc_phieu_bienbangiaohang", ref pVal, ref path);
				Utility.UpdateLogotoDatatable(ref dataTable);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_phieu_bienbangiaohang";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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
				finally
				{
					Utility.FreeMemory(report);
				}
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000C328 File Offset: 0x0000A528
		public static void Inphieulinhtaikhoa_2lien(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			try
			{
				DataTable dataTable = SPs.ThuocLaydulieuinphieuchuyenkho2lien(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					MoneyByLetter moneyByLetter = new MoneyByLetter();
					string strNumber = thuoc_phieuin_nhapxuat.TinhTong(dataTable, "THANHTIEN_XUAT");
					THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieulinh_taikhoa_2lien.xml");
					string text = "";
					string path = "";
					string text2 = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INPHIEUXUATKHO_2LIEN", "0", false) == "1") ? "thuoc_phieulinh_taikhoa_2lien" : "thuoc_phieulinh_taikhoa_1lien";
					ReportDocument report = Utility.GetReport(text2, ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, true);
						Utility.UpdateLogotoDatatable(ref dataTable);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text2;
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "sTitleReport", text);
						Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi in báo cáo InphieuXuatkho_2lien()-->\n" + ex.Message);
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000C500 File Offset: 0x0000A700
		public static void InphieuXuatkho_2lien(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			try
			{
				DataTable dataTable = SPs.ThuocLaydulieuinphieuchuyenkho2lien(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					MoneyByLetter moneyByLetter = new MoneyByLetter();
					string strNumber = thuoc_phieuin_nhapxuat.TinhTong(dataTable, "THANHTIEN_XUAT");
					THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieu_xuatkho_2lien.xml");
					string text = "";
					string path = "";
					string text2 = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INPHIEUXUATKHO_2LIEN", "0", false) == "1") ? "thuoc_phieu_xuatkho_2lien" : "thuoc_phieu_xuatkho_1lien";
					ReportDocument report = Utility.GetReport(text2, ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, true);
						Utility.UpdateLogotoDatatable(ref dataTable);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text2;
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "sTitleReport", text);
						Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(strNumber));
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi in báo cáo InphieuXuatkho_2lien()-->\n" + ex.Message);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000C6D8 File Offset: 0x0000A8D8
		public static void InphieuTraKholeVeKhochan(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			try
			{
				DataTable dataTable = SPs.ThuocLaythongtininphieutrakholevekhochan(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieutrakholevekhochan.xml");
					Utility.UpdateLogotoDatatable(ref dataTable);
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("thuoc_phieutrakholevekhochan", ref text, ref path);
					frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, dataTable.Rows.Count > 0);
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_phieutrakholevekhochan";
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", text);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "sMoneybyletter", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000C870 File Offset: 0x0000AA70
		public static void Inphieuxuatthuockhoa(int idPhieuNhap, string sTitleReport, DateTime ngayIn)
		{
			DataTable dataTable = SPs.ThuocLaythongtininphieuXuatkhothuoc(new int?(idPhieuNhap)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				string text = "";
				string path = "";
				ReportDocument report = Utility.GetReport("CRPT_PHIEUXUAT_KHOLE_TOIKHOA", ref text, ref path);
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
				Utility.UpdateLogotoDatatable(ref dataTable);
				try
				{
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "CRPT_PHIEUXUAT_KHOLE_TOIKHOA";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(ngayIn));
					Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x06000087 RID: 135 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		public static void InphieuTranhacungcap(int IDPhieuNhap, string sTitleReport, DateTime NgayIn)
		{
			try
			{
				DataTable dataTable = SPs.ThuocLaydulieuinphieuchuyenkho2lien(new int?(IDPhieuNhap)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_phieutranhacungcap");
					string pVal = "";
					string path = "";
					ReportDocument report = Utility.GetReport("thuoc_phieutranhacungcap", ref pVal, ref path);
					Utility.UpdateLogotoDatatable(ref dataTable);
					frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, report, true, true);
					dataTable.AcceptChanges();
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thuoc_phieutranhacungcap";
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(NgayIn));
					Utility.SetParameterValue(report, "sTitleReport", pVal);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000CB88 File Offset: 0x0000AD88
		private static string TinhTong(DataTable dataTable, string colname)
		{
			string result;
			try
			{
				string text = Utility.sDbnull(dataTable.AsEnumerable().Sum((DataRow c) => c.Field(colname)));
				result = text;
			}
			catch (Exception)
			{
				result = "0";
			}
			return result;
		}
	}
}
