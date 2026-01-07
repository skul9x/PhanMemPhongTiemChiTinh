using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using CrystalDecisions.CrystalReports.Engine;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.Classess
{
	// Token: 0x02000008 RID: 8
	public class KcbInphieu
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00005420 File Offset: 0x00003620
		public static void INPHIEU_KHAM(string maDoiTuong, DataTable mDtReport, string sTitleReport, string khoGiay)
		{
			Utility.UpdateLogotoDatatable(ref mDtReport);
			if (maDoiTuong != null)
			{
				if (maDoiTuong == "DV")
				{
					KcbInphieu.InPhieuKCB_DV(mDtReport, sTitleReport, khoGiay);
					return;
				}
				if (maDoiTuong == "BHYT")
				{
					KcbInphieu.InPhieuKCB_BHYT(mDtReport, sTitleReport, khoGiay);
					return;
				}
			}
			KcbInphieu.InPhieuKCB_DV(mDtReport, sTitleReport, khoGiay);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00005478 File Offset: 0x00003678
		public static void INPHIEU_HEN(DataTable mDtReport, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref mDtReport);
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport("thamkham_inphieuhen_benhnhan", ref pVal, ref path);
			if (report != null)
			{
				ReportDocument reportDocument = report;
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, reportDocument, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thamkham_inphieuhen_benhnhan";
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

		// Token: 0x06000021 RID: 33 RVA: 0x000055EC File Offset: 0x000037EC
		public static void INMAU_CHUYENKHAM_CHUYENKHOA(DataTable mDtReport, string sTitleReport, string report, string lydochuyen)
		{
			Utility.UpdateLogotoDatatable(ref mDtReport);
			string pVal = "";
			string path = "";
			ReportDocument reportDocument = (report == "PHIEUKHAM_CHUYENKHOA") ? Utility.GetReport("thamkham_phieukham_chuyenkhoa", ref pVal, ref path) : Utility.GetReport("thamkham_phieuxn_benhpham", ref pVal, ref path);
			if (reportDocument != null)
			{
				ReportDocument reportDocument2 = reportDocument;
				frmPrintPreview frmPrintPreview = new frmPrintPreview(sTitleReport, reportDocument2, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = "thamkham_phieukham_chuyenkhoa";
					reportDocument2.SetDataSource(mDtReport);
					Utility.SetParameterValue(reportDocument2, "Phone", globalVariables.Branch_Phone + globalVariables.SOMAYLE);
					Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(reportDocument2, "sTitleReport", pVal);
					Utility.SetParameterValue(reportDocument2, "lydochuyen", lydochuyen);
					Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(reportDocument2, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = reportDocument2;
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

		// Token: 0x06000022 RID: 34 RVA: 0x00005784 File Offset: 0x00003984
		public static void InPhieuKCB_DV(DataTable mDtReport, string sTitleReport, string khoGiay)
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
						reportDocument = Utility.GetReport("tiepdon_PhieuKCB_Dvu_A5", ref text, ref text2);
					}
				}
				else
				{
					reportDocument = Utility.GetReport("tiepdon_PhieuKCB_Dvu_A4", ref text, ref text2);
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
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInPhieuKCB, PropertyLib._MayInProperties.PreviewPhieuKCB))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInPhieuKCB, 0);
						frmPrintPreview.ShowDialog();
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						reportDocument2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInPhieuKCB;
						reportDocument2.PrintToPrinter(1, false, 0, 0);
					}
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

		// Token: 0x06000023 RID: 35 RVA: 0x00005990 File Offset: 0x00003B90
		public static void InPhieuKCB_BHYT(DataTable mDtReport, string sTitleReport, string khoGiay)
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
						reportDocument = Utility.GetReport("tiepdon_PhieuKCB_BHYT_A5", ref text, ref text2);
					}
				}
				else
				{
					reportDocument = Utility.GetReport("tiepdon_PhieuKCB_BHYT_A4", ref text, ref text2);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument reportDocument2 = reportDocument;
				frmPrintPreview frmPrintPreview = new frmPrintPreview("", reportDocument2, true, mDtReport.Rows.Count > 0);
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
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInPhieuKCB, PropertyLib._MayInProperties.PreviewPhieuKCB))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInPhieuKCB, 0);
						frmPrintPreview.ShowDialog();
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						reportDocument2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInPhieuKCB;
						reportDocument2.PrintToPrinter(1, false, 0, 0);
					}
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

		// Token: 0x06000024 RID: 36 RVA: 0x00005BA0 File Offset: 0x00003DA0
		public static bool InTachToanBoPhieuCls(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, List<string> listnhomincls, int selectedIndex, bool inTach, ref string mayin)
		{
			try
			{
				mayin = "";
				DataTable dataTable = new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode, "ALL").Tables[0];
				foreach (string text in listnhomincls.ToList<string>())
				{
					DataTable dataTable2 = dataTable.Select("nhom_in_cls = '" + text + "'").CopyToDataTable<DataRow>();
					if (dataTable2 == null || dataTable2.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu in. Mời bạn kiểm tra lại");
					}
					else
					{
						THU_VIEN_CHUNG.CreateXML(dataTable2, "Thamkham_InTachToanBophieuCLS.XML");
						Utility.UpdateLogotoDatatable(ref dataTable2);
						string value = vAssignCode;
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", false) == "1")
						{
							value = vAssignCode.Replace(".", "");
						}
						Utility.CreateBarcodeData(ref dataTable2, value);
						string text2 = text;
						string pVal = "";
						ReportDocument report = Utility.GetReport(text2, ref pVal, ref text2);
						if (report == null)
						{
							return false;
						}
						try
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", report, true, true)
							{
								mv_sReportFileName = Path.GetFileName(text2),
								mv_sReportCode = text2
							};
							report.Database.Tables[0].SetDataSource(dataTable2);
							Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "sTitleReport", pVal);
							Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
							if (!inTach && selectedIndex == 0)
							{
								foreach (object obj in dataTable2.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									dataRow[VKcbChidinhcl.Columns.TenNhominphieucls] = THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG", "PHIẾU CHỈ ĐỊNH", true);
								}
							}
							else
							{
								Utility.SetParameterValue(report, "TitleReport", pVal);
							}
							Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem));
							frmPrintPreview.crptViewer.ReportSource = report;
							if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
							{
								frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
								frmPrintPreview.ShowDialog();
								mayin = PropertyLib._MayInProperties.TenMayInBienlai;
							}
							else
							{
								frmPrintPreview.addTrinhKy_OnFormLoad();
								report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
								mayin = PropertyLib._MayInProperties.TenMayInBienlai;
								report.PrintToPrinter(1, false, 0, 0);
							}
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
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
				return false;
			}
			return true;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00005FA8 File Offset: 0x000041A8
		public static void NoitruInTachToanBoPhieuCls(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, List<string> listnhomincls, string nhomin, bool inTach, DateTime ngayin, ref string mayin)
		{
			try
			{
				mayin = "";
				DataTable dataTable = new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode, "ALL").Tables[0];
				if (nhomin == "ALL")
				{
					foreach (string text in listnhomincls.ToList<string>())
					{
						DataTable dataTable2 = dataTable.Select("nhom_in_cls = '" + text + "'").CopyToDataTable<DataRow>();
						if (dataTable2 == null || dataTable2.Rows.Count <= 0)
						{
							Utility.ShowMsg("Không có dữ liệu in. Mời bạn kiểm tra lại");
						}
						else
						{
							THU_VIEN_CHUNG.CreateXML(dataTable2, "Thamkham_InTachToanBophieuCLS.XML");
							Utility.UpdateLogotoDatatable(ref dataTable2);
							string value = vAssignCode;
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", false) == "1")
							{
								value = vAssignCode.Replace(".", "");
							}
							Utility.CreateBarcodeData(ref dataTable2, value);
							string text2 = text;
							string pVal = "";
							ReportDocument report = Utility.GetReport(text2, ref pVal, ref text2);
							if (report == null)
							{
								break;
							}
							try
							{
								frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", report, true, true)
								{
									mv_sReportFileName = Path.GetFileName(text2),
									mv_sReportCode = text2
								};
								report.SetDataSource(dataTable2);
								Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(report, "sTitleReport", pVal);
								Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
								if (!inTach)
								{
									foreach (object obj in dataTable2.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										dataRow[VKcbChidinhcl.Columns.TenNhominphieucls] = THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG", "PHIẾU CHỈ ĐỊNH", true);
									}
								}
								else
								{
									Utility.SetParameterValue(report, "TitleReport", pVal);
								}
								Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithLocation(ngayin, globalVariables.gv_strDiadiem));
								frmPrintPreview.crptViewer.ReportSource = report;
								if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
								{
									frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
									frmPrintPreview.ShowDialog();
									mayin = PropertyLib._MayInProperties.TenMayInBienlai;
								}
								else
								{
									frmPrintPreview.addTrinhKy_OnFormLoad();
									report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
									mayin = PropertyLib._MayInProperties.TenMayInBienlai;
									report.PrintToPrinter(1, false, 0, 0);
								}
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
				}
				else
				{
					DataTable dataTable2 = dataTable.Select("nhom_in_cls = '" + nhomin + "'").CopyToDataTable<DataRow>();
					if (dataTable2 == null || dataTable2.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu in. Mời bạn kiểm tra lại");
					}
					else
					{
						THU_VIEN_CHUNG.CreateXML(dataTable2, "Thamkham_InTachToanBophieuCLS.XML");
						Utility.UpdateLogotoDatatable(ref dataTable2);
						string value = vAssignCode;
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", false) == "1")
						{
							value = vAssignCode.Replace(".", "");
						}
						Utility.CreateBarcodeData(ref dataTable2, value);
						string text2 = nhomin;
						string pVal = "";
						ReportDocument report = Utility.GetReport(text2, ref pVal, ref text2);
						if (report != null)
						{
							try
							{
								frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", report, true, true)
								{
									mv_sReportFileName = Path.GetFileName(text2),
									mv_sReportCode = text2
								};
								report.SetDataSource(dataTable2);
								Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(report, "sTitleReport", pVal);
								Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
								Utility.SetParameterValue(report, "TitleReport", pVal);
								Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithLocation(ngayin, globalVariables.gv_strDiadiem));
								frmPrintPreview.crptViewer.ReportSource = report;
								if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
								{
									frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
									frmPrintPreview.ShowDialog();
									mayin = PropertyLib._MayInProperties.TenMayInBienlai;
								}
								else
								{
									frmPrintPreview.addTrinhKy_OnFormLoad();
									report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
									mayin = PropertyLib._MayInProperties.TenMayInBienlai;
									report.PrintToPrinter(1, false, 0, 0);
								}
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
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00006628 File Offset: 0x00004828
		public static ActionResult InphieuDangkyKiemnghiem(int vIntIdMauKn)
		{
			return ActionResult.Success;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000663C File Offset: 0x0000483C
		public static ActionResult InphieuBangiaoMauKiemnghiem(int vIntIdMauKn)
		{
			return ActionResult.Success;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000669C File Offset: 0x0000489C
		public static bool InphieuChidinhCls(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, string nhomincls, int selectedIndex, bool inTach, ref string mayin)
		{
			try
			{
				mayin = "";
				DataTable dataTable = new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode, nhomincls).Tables[0];
				if (dataTable == null || dataTable.Rows.Count <= 0)
				{
					return false;
				}
				THU_VIEN_CHUNG.CreateXML(dataTable, "Thamkham_InphieuCLS.XML");
				Utility.UpdateLogotoDatatable(ref dataTable);
				string value = vAssignCode;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", true) == "1")
				{
					value = vAssignCode.Replace(".", "");
				}
				Utility.CreateBarcodeData(ref dataTable, value);
				string a = "A5";
				bool flag = false;
				string pVal = "";
				string path = "";
				if (PropertyLib._MayInProperties.CoGiayInCLS == Papersize.A4)
				{
					a = "A4";
				}
				string text;
				if (a == "A5")
				{
					if (inTach)
					{
						if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
						{
							switch (selectedIndex)
							{
							case 0:
								text = "thamkham_InphieuchidinhCLS_RIENG_A5";
								goto IL_16C;
							case 1:
								text = "thamkham_InphieuXetNghiem_A5";
								goto IL_16C;
							case 2:
								text = "thamkham_InphieuSieuAm_A5";
								goto IL_16C;
							case 3:
								text = "thamkham_InphieuXQuang_A5";
								goto IL_16C;
							case 5:
								text = "thamkham_InphieuNoiSoi_A5";
								goto IL_16C;
							case 6:
								text = "thamkham_InphieuDienTim_A5";
								goto IL_16C;
							}
							text = "thamkham_InphieuchidinhCLS_RIENG_A5";
							IL_16C:;
						}
						else
						{
							text = "thamkham_InphieuchidinhCLS_RIENG_A5";
						}
					}
					else
					{
						flag = true;
						text = "thamkham_InphieuchidinhCLS_A5";
					}
				}
				else if (inTach && selectedIndex == 0)
				{
					if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
					{
						switch (selectedIndex)
						{
						case 0:
							text = "thamkham_InphieuchidinhCLS_RIENG_A4";
							goto IL_219;
						case 1:
							text = "thamkham_InphieuXetNghiem_A4";
							goto IL_219;
						case 2:
							text = "thamkham_InphieuSieuAm_A4";
							goto IL_219;
						case 3:
							text = "thamkham_InphieuXQuang_A4";
							goto IL_219;
						case 5:
							text = "thamkham_InphieuNoiSoi_A4";
							goto IL_219;
						case 6:
							text = "thamkham_InphieuDienTim_A4";
							goto IL_219;
						}
						text = "thamkham_InphieuchidinhCLS_RIENG_A4";
						IL_219:;
					}
					else
					{
						text = "thamkham_InphieuchidinhCLS_RIENG_A4";
					}
				}
				else
				{
					flag = true;
					text = "thamkham_InphieuchidinhCLS_A4";
				}
				ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
				if (report == null)
				{
					return false;
				}
				if (flag)
				{
					List<string> list = (from p in dataTable.AsEnumerable()
					where Utility.DoTrim(Utility.sDbnull(p.Field("nhom_in_cls"))) != ""
					select p.Field("nhom_in_cls")).Distinct<string>().ToList<string>();
					if (list.Count > 1)
					{
						string value2 = THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_TENPHIEU_INCHUNG", "PHIẾU CHỈ ĐỊNH CẬN LÂM SÀNG", true);
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							dataRow["ten_nhominphieucls"] = value2;
						}
					}
				}
				frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", report, true, true)
				{
					mv_sReportFileName = Path.GetFileName(path),
					mv_sReportCode = text
				};
				try
				{
					report.Database.Tables[0].SetDataSource(dataTable);
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					if (!inTach && selectedIndex == 0)
					{
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							dataRow[VKcbChidinhcl.Columns.TenNhominphieucls] = THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG", "PHIẾU CHỈ ĐỊNH", true);
						}
					}
					else
					{
						Utility.SetParameterValue(report, "TitleReport", pVal);
					}
					Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem));
					frmPrintPreview.crptViewer.ReportSource = report;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						frmPrintPreview.ShowDialog();
						mayin = PropertyLib._MayInProperties.TenMayInBienlai;
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						mayin = PropertyLib._MayInProperties.TenMayInBienlai;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
					return false;
				}
				finally
				{
					Utility.FreeMemory(report);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				GC.Collect();
			}
			return true;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00006D10 File Offset: 0x00004F10
		public static void NoitruInphieuChidinhCls(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, string nhomincls, int selectedIndex, bool inTach, ref string mayin)
		{
			try
			{
				mayin = "";
				DataTable dataTable = new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode, nhomincls).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					Utility.UpdateLogotoDatatable(ref dataTable);
					string value = vAssignCode;
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", true) == "1")
					{
						value = vAssignCode.Replace(".", "");
					}
					Utility.CreateBarcodeData(ref dataTable, value);
					string a = "A5";
					bool flag = false;
					string pVal = "";
					string path = "";
					if (PropertyLib._MayInProperties.CoGiayInCLS == Papersize.A4)
					{
						a = "A4";
					}
					string text;
					if (a == "A5")
					{
						if (inTach)
						{
							if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
							{
								switch (selectedIndex)
								{
								case 0:
									text = "thamkham_InphieuchidinhCLS_RIENG_A5";
									goto IL_15D;
								case 1:
									text = "thamkham_InphieuXetNghiem_A5";
									goto IL_15D;
								case 2:
									text = "thamkham_InphieuSieuAm_A5";
									goto IL_15D;
								case 3:
									text = "thamkham_InphieuXQuang_A5";
									goto IL_15D;
								case 5:
									text = "thamkham_InphieuNoiSoi_A5";
									goto IL_15D;
								case 6:
									text = "thamkham_InphieuDienTim_A5";
									goto IL_15D;
								}
								text = "thamkham_InphieuchidinhCLS_RIENG_A5";
								IL_15D:;
							}
							else
							{
								text = "thamkham_InphieuchidinhCLS_RIENG_A5";
							}
						}
						else
						{
							flag = true;
							text = "thamkham_InphieuchidinhCLS_A5";
						}
					}
					else if (inTach && selectedIndex == 0)
					{
						if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
						{
							switch (selectedIndex)
							{
							case 0:
								text = "thamkham_InphieuchidinhCLS_RIENG_A4";
								goto IL_20A;
							case 1:
								text = "thamkham_InphieuXetNghiem_A4";
								goto IL_20A;
							case 2:
								text = "thamkham_InphieuSieuAm_A4";
								goto IL_20A;
							case 3:
								text = "thamkham_InphieuXQuang_A4";
								goto IL_20A;
							case 5:
								text = "thamkham_InphieuNoiSoi_A4";
								goto IL_20A;
							case 6:
								text = "thamkham_InphieuDienTim_A4";
								goto IL_20A;
							}
							text = "thamkham_InphieuchidinhCLS_RIENG_A4";
							IL_20A:;
						}
						else
						{
							text = "thamkham_InphieuchidinhCLS_RIENG_A4";
						}
					}
					else
					{
						flag = true;
						text = "thamkham_InphieuchidinhCLS_A4";
					}
					ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
					if (report != null)
					{
						if (flag)
						{
							List<string> list = (from p in dataTable.AsEnumerable()
							where Utility.DoTrim(Utility.sDbnull(p.Field("nhom_in_cls"))) != ""
							select p.Field("nhom_in_cls")).Distinct<string>().ToList<string>();
							if (list.Count > 1)
							{
								string value2 = THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_TENPHIEU_INCHUNG", "PHIẾU CHỈ ĐỊNH CẬN LÂM SÀNG", true);
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									dataRow["ten_nhominphieucls"] = value2;
								}
							}
						}
						frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", report, true, true)
						{
							mv_sReportFileName = Path.GetFileName(path),
							mv_sReportCode = text
						};
						try
						{
							report.Database.Tables[0].SetDataSource(dataTable);
							Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
							if (!inTach && selectedIndex == 0)
							{
								foreach (object obj2 in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj2;
									dataRow[VKcbChidinhcl.Columns.TenNhominphieucls] = THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG", "PHIẾU CHỈ ĐỊNH", true);
								}
							}
							else
							{
								Utility.SetParameterValue(report, "TitleReport", pVal);
							}
							Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem));
							frmPrintPreview.crptViewer.ReportSource = report;
							if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
							{
								frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
								frmPrintPreview.ShowDialog();
								mayin = PropertyLib._MayInProperties.TenMayInBienlai;
							}
							else
							{
								frmPrintPreview.addTrinhKy_OnFormLoad();
								report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
								mayin = PropertyLib._MayInProperties.TenMayInBienlai;
								report.PrintToPrinter(1, false, 0, 0);
							}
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
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000731C File Offset: 0x0000551C
		public static void InPhieuKetQua(DataTable mDtReport, DateTime ngayin, string condition, string khoGiay, bool isQuick, string reportCode)
		{
			string val = string.Format("Ngày {0} tháng {1} năm {2}", ngayin.Day, ngayin.Month, ngayin.Year);
			Utility.UpdateLogotoDatatable(ref mDtReport);
			string val2 = "";
			string path = "";
			ReportDocument report = Utility.GetReport(reportCode, ref val2, ref path);
			if (report != null)
			{
				try
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", report, true, true);
					report.SetDataSource(mDtReport);
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = reportCode;
					report.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
					report.SetParameterValue("BranchName", globalVariables.Branch_Name);
					report.SetParameterValue("ReportTitle", val2);
					report.SetParameterValue("Website", string.Format("{0}", globalVariables.Branch_Website));
					report.SetParameterValue("sPhone", string.Format("{0}", globalVariables.Branch_Phone));
					report.SetParameterValue("Address", globalVariables.Branch_Address);
					report.SetParameterValue("PrintDate", val);
					report.SetParameterValue("sTenBacSyChiDinh", globalVariables.UserName);
					report.SetParameterValue("sTenUser", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
					frmPrintPreview.crptViewer.ReportSource = report;
					if (!isQuick)
					{
						frmPrintPreview.ShowDialog();
					}
					else
					{
						report.PrintOptions.PrinterName = Utility.GetDefaultPrinter();
						report.PrintToPrinter(0, true, 0, 0);
						report.Dispose();
						Utility.CleanTemporaryFolders();
					}
					frmPrintPreview.Dispose();
					report.Close();
					report.Dispose();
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
	}
}
