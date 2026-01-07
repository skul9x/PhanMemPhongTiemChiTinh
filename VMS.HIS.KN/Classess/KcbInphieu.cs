using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Transactions;
using CrystalDecisions.CrystalReports.Engine;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VMS.HIS.KN.Classess
{
	// Token: 0x02000004 RID: 4
	public class KcbInphieu
	{
		// Token: 0x06000042 RID: 66 RVA: 0x000059D4 File Offset: 0x00003BD4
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

		// Token: 0x06000043 RID: 67 RVA: 0x00005A2C File Offset: 0x00003C2C
		public static void INPHIEU_HEN(DataTable mDtReport, string sTitleReport)
		{
			Utility.UpdateLogotoDatatable(ref mDtReport);
			string tieude = "";
			string reportname = "";
			ReportDocument reportDocument = Utility.GetReport("thamkham_inphieuhen_benhnhan", ref tieude, ref reportname);
			if (reportDocument != null)
			{
				ReportDocument crpt = reportDocument;
				frmPrintPreview objForm = new frmPrintPreview(sTitleReport, crpt, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					objForm.mv_sReportFileName = Path.GetFileName(reportname);
					objForm.mv_sReportCode = "thamkham_inphieuhen_benhnhan";
					crpt.SetDataSource(mDtReport);
					Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(crpt, "sTitleReport", tieude);
					Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
					objForm.crptViewer.ReportSource = crpt;
					objForm.ShowDialog();
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.ToString());
				}
				finally
				{
					Utility.FreeMemory(crpt);
				}
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005BA0 File Offset: 0x00003DA0
		public static void INMAU_CHUYENKHAM_CHUYENKHOA(DataTable mDtReport, string sTitleReport, string report, string lydochuyen)
		{
			Utility.UpdateLogotoDatatable(ref mDtReport);
			string tieude = "";
			string reportname = "";
			ReportDocument reportDocument = (report == "PHIEUKHAM_CHUYENKHOA") ? Utility.GetReport("thamkham_phieukham_chuyenkhoa", ref tieude, ref reportname) : Utility.GetReport("thamkham_phieuxn_benhpham", ref tieude, ref reportname);
			if (reportDocument != null)
			{
				ReportDocument crpt = reportDocument;
				frmPrintPreview objForm = new frmPrintPreview(sTitleReport, crpt, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					objForm.mv_sReportFileName = Path.GetFileName(reportname);
					objForm.mv_sReportCode = "thamkham_phieukham_chuyenkhoa";
					crpt.SetDataSource(mDtReport);
					Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone + globalVariables.SOMAYLE);
					Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(crpt, "sTitleReport", tieude);
					Utility.SetParameterValue(crpt, "lydochuyen", lydochuyen);
					Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
					objForm.crptViewer.ReportSource = crpt;
					objForm.ShowDialog();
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

		// Token: 0x06000045 RID: 69 RVA: 0x00005D38 File Offset: 0x00003F38
		public static void InPhieuKCB_DV(DataTable mDtReport, string sTitleReport, string khoGiay)
		{
			ReportDocument reportDocument = new ReportDocument();
			string tieude = "";
			string reportname = "";
			if (khoGiay != null)
			{
				if (!(khoGiay == "A4"))
				{
					if (khoGiay == "A5")
					{
						reportDocument = Utility.GetReport("tiepdon_PhieuKCB_Dvu_A5", ref tieude, ref reportname);
					}
				}
				else
				{
					reportDocument = Utility.GetReport("tiepdon_PhieuKCB_Dvu_A4", ref tieude, ref reportname);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument crpt = reportDocument;
				frmPrintPreview objForm = new frmPrintPreview(sTitleReport, crpt, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					crpt.SetDataSource(mDtReport);
					Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
					objForm.crptViewer.ReportSource = crpt;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInPhieuKCB, PropertyLib._MayInProperties.PreviewPhieuKCB))
					{
						objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInPhieuKCB, 0);
						objForm.ShowDialog();
					}
					else
					{
						objForm.addTrinhKy_OnFormLoad();
						crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInPhieuKCB;
						crpt.PrintToPrinter(1, false, 0, 0);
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

		// Token: 0x06000046 RID: 70 RVA: 0x00005F44 File Offset: 0x00004144
		public static void InPhieuKCB_BHYT(DataTable mDtReport, string sTitleReport, string khoGiay)
		{
			ReportDocument reportDocument = new ReportDocument();
			string tieude = "";
			string reportname = "";
			if (khoGiay != null)
			{
				if (!(khoGiay == "A4"))
				{
					if (khoGiay == "A5")
					{
						reportDocument = Utility.GetReport("tiepdon_PhieuKCB_BHYT_A5", ref tieude, ref reportname);
					}
				}
				else
				{
					reportDocument = Utility.GetReport("tiepdon_PhieuKCB_BHYT_A4", ref tieude, ref reportname);
				}
			}
			if (reportDocument != null)
			{
				ReportDocument crpt = reportDocument;
				frmPrintPreview objForm = new frmPrintPreview("", crpt, true, mDtReport.Rows.Count > 0);
				try
				{
					mDtReport.AcceptChanges();
					crpt.SetDataSource(mDtReport);
					Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
					Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
					objForm.crptViewer.ReportSource = crpt;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInPhieuKCB, PropertyLib._MayInProperties.PreviewPhieuKCB))
					{
						objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInPhieuKCB, 0);
						objForm.ShowDialog();
					}
					else
					{
						objForm.addTrinhKy_OnFormLoad();
						crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInPhieuKCB;
						crpt.PrintToPrinter(1, false, 0, 0);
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

		// Token: 0x06000047 RID: 71 RVA: 0x00006154 File Offset: 0x00004354
		public static ActionResult InTachToanBoPhieuCls(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, List<string> listnhomincls, int selectedIndex, bool inTach, ref string mayin)
		{
			ActionResult result;
			using (TransactionScope scope = new TransactionScope())
			{
				using (new SharedDbConnectionScope())
				{
					try
					{
						mayin = "";
						DataTable dtAll = new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode, "ALL").Tables[0];
						foreach (string nhomcls in listnhomincls.ToList<string>())
						{
							DataTable dt = dtAll.Select("nhom_in_cls = '" + nhomcls + "'").CopyToDataTable<DataRow>();
							if (dt == null || dt.Rows.Count <= 0)
							{
								Utility.ShowMsg("Không có dữ liệu in. Mời bạn kiểm tra lại");
							}
							else
							{
								Utility.UpdateLogotoDatatable(ref dt);
								string vMachidinh = vAssignCode;
								if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", false) == "1")
								{
									vMachidinh = vAssignCode.Replace(".", "");
								}
								Utility.CreateBarcodeData(ref dt, vMachidinh);
								string manhomcls = nhomcls;
								string tieude = "";
								ReportDocument crpt = Utility.GetReport(manhomcls, ref tieude, ref manhomcls);
								if (crpt == null)
								{
									return ActionResult.Error;
								}
								try
								{
									frmPrintPreview objForm = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", crpt, true, true)
									{
										mv_sReportFileName = Path.GetFileName(manhomcls),
										mv_sReportCode = manhomcls
									};
									crpt.SetDataSource(dt);
									Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
									Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
									Utility.SetParameterValue(crpt, "sTitleReport", tieude);
									Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
									Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
									if (!inTach && selectedIndex == 0)
									{
										foreach (object obj in dt.Rows)
										{
											DataRow dr = (DataRow)obj;
											dr[VKcbChidinhcl.Columns.TenNhominphieucls] = THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG", "PHIẾU CHỈ ĐỊNH", true);
										}
									}
									else
									{
										Utility.SetParameterValue(crpt, "TitleReport", tieude);
									}
									Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem));
									objForm.crptViewer.ReportSource = crpt;
									if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
									{
										objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
										objForm.ShowDialog();
										mayin = PropertyLib._MayInProperties.TenMayInBienlai;
									}
									else
									{
										objForm.addTrinhKy_OnFormLoad();
										crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
										mayin = PropertyLib._MayInProperties.TenMayInBienlai;
										crpt.PrintToPrinter(1, false, 0, 0);
									}
								}
								catch (Exception ex)
								{
									Utility.ShowMsg("Lỗi:" + ex.Message);
								}
								finally
								{
									Utility.FreeMemory(crpt);
								}
							}
						}
					}
					catch (Exception ex)
					{
						Utility.ShowMsg("Lỗi:" + ex.Message);
						return ActionResult.Error;
					}
				}
				scope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000065B4 File Offset: 0x000047B4
		public static ActionResult NoitruInTachToanBoPhieuCls(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, List<string> listnhomincls, int selectedIndex, bool inTach, DateTime ngayin, ref string mayin)
		{
			ActionResult result;
			using (TransactionScope scope = new TransactionScope())
			{
				using (new SharedDbConnectionScope())
				{
					try
					{
						mayin = "";
						DataTable dtAll = new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode, "ALL").Tables[0];
						foreach (string nhomcls in listnhomincls.ToList<string>())
						{
							DataTable dt = dtAll.Select("nhom_in_cls = '" + nhomcls + "'").CopyToDataTable<DataRow>();
							if (dt == null || dt.Rows.Count <= 0)
							{
								Utility.ShowMsg("Không có dữ liệu in. Mời bạn kiểm tra lại");
							}
							else
							{
								Utility.UpdateLogotoDatatable(ref dt);
								string vMachidinh = vAssignCode;
								if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", false) == "1")
								{
									vMachidinh = vAssignCode.Replace(".", "");
								}
								Utility.CreateBarcodeData(ref dt, vMachidinh);
								string manhomcls = nhomcls;
								string tieude = "";
								ReportDocument crpt = Utility.GetReport(manhomcls, ref tieude, ref manhomcls);
								if (crpt == null)
								{
									return ActionResult.Error;
								}
								try
								{
									frmPrintPreview objForm = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", crpt, true, true)
									{
										mv_sReportFileName = Path.GetFileName(manhomcls),
										mv_sReportCode = manhomcls
									};
									crpt.SetDataSource(dt);
									Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
									Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
									Utility.SetParameterValue(crpt, "sTitleReport", tieude);
									Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
									Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
									if (!inTach && selectedIndex == 0)
									{
										foreach (object obj in dt.Rows)
										{
											DataRow dr = (DataRow)obj;
											dr[VKcbChidinhcl.Columns.TenNhominphieucls] = THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG", "PHIẾU CHỈ ĐỊNH", true);
										}
									}
									else
									{
										Utility.SetParameterValue(crpt, "TitleReport", tieude);
									}
									Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTimeWithLocation(ngayin, globalVariables.gv_strDiadiem));
									objForm.crptViewer.ReportSource = crpt;
									if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
									{
										objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
										objForm.ShowDialog();
										mayin = PropertyLib._MayInProperties.TenMayInBienlai;
									}
									else
									{
										objForm.addTrinhKy_OnFormLoad();
										crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
										mayin = PropertyLib._MayInProperties.TenMayInBienlai;
										crpt.PrintToPrinter(1, false, 0, 0);
									}
								}
								catch (Exception ex)
								{
									Utility.ShowMsg("Lỗi:" + ex.Message);
								}
								finally
								{
									Utility.FreeMemory(crpt);
								}
							}
						}
					}
					catch (Exception ex)
					{
						Utility.ShowMsg("Lỗi:" + ex.Message);
						return ActionResult.Error;
					}
				}
				scope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00006A10 File Offset: 0x00004C10
		public static ActionResult InphieuDangkyKiemnghiem(int vIntIdMauKn)
		{
			return ActionResult.Success;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00006A24 File Offset: 0x00004C24
		public static ActionResult InphieuBangiaoMauKiemnghiem(int vIntIdMauKn)
		{
			return ActionResult.Success;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00006A84 File Offset: 0x00004C84
		public static ActionResult InphieuChidinhCls(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, string nhomincls, int selectedIndex, bool inTach, ref string mayin)
		{
			ActionResult result;
			using (TransactionScope scope = new TransactionScope())
			{
				using (new SharedDbConnectionScope())
				{
					try
					{
						mayin = "";
						DataTable dt = new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode, nhomincls).Tables[0];
						if (dt == null || dt.Rows.Count <= 0)
						{
							return ActionResult.Error;
						}
						Utility.UpdateLogotoDatatable(ref dt);
						string vMachidinh = vAssignCode;
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", true) == "1")
						{
							vMachidinh = vAssignCode.Replace(".", "");
						}
						Utility.CreateBarcodeData(ref dt, vMachidinh);
						string khoGiay = "A5";
						bool inchung = false;
						string tieude = "";
						string reportname = "";
						if (PropertyLib._MayInProperties.CoGiayInCLS == Papersize.A4)
						{
							khoGiay = "A4";
						}
						string reportCode;
						if (khoGiay == "A5")
						{
							if (inTach)
							{
								if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
								{
									switch (selectedIndex)
									{
									case 0:
										reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
										goto IL_172;
									case 1:
										reportCode = "thamkham_InphieuXetNghiem_A5";
										goto IL_172;
									case 2:
										reportCode = "thamkham_InphieuSieuAm_A5";
										goto IL_172;
									case 3:
										reportCode = "thamkham_InphieuXQuang_A5";
										goto IL_172;
									case 5:
										reportCode = "thamkham_InphieuNoiSoi_A5";
										goto IL_172;
									case 6:
										reportCode = "thamkham_InphieuDienTim_A5";
										goto IL_172;
									}
									reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
									IL_172:;
								}
								else
								{
									reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
								}
							}
							else
							{
								inchung = true;
								reportCode = "thamkham_InphieuchidinhCLS_A5";
							}
						}
						else if (inTach && selectedIndex == 0)
						{
							if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
							{
								switch (selectedIndex)
								{
								case 0:
									reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
									goto IL_21F;
								case 1:
									reportCode = "thamkham_InphieuXetNghiem_A4";
									goto IL_21F;
								case 2:
									reportCode = "thamkham_InphieuSieuAm_A4";
									goto IL_21F;
								case 3:
									reportCode = "thamkham_InphieuXQuang_A4";
									goto IL_21F;
								case 5:
									reportCode = "thamkham_InphieuNoiSoi_A4";
									goto IL_21F;
								case 6:
									reportCode = "thamkham_InphieuDienTim_A4";
									goto IL_21F;
								}
								reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
								IL_21F:;
							}
							else
							{
								reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
							}
						}
						else
						{
							inchung = true;
							reportCode = "thamkham_InphieuchidinhCLS_A4";
						}
						ReportDocument crpt = Utility.GetReport(reportCode, ref tieude, ref reportname);
						if (crpt == null)
						{
							return ActionResult.Error;
						}
						if (inchung)
						{
							List<string> lstNhominCls = (from p in dt.AsEnumerable()
							where Utility.DoTrim(Utility.sDbnull(p.Field("nhom_in_cls"))) != ""
							select p.Field("nhom_in_cls")).Distinct<string>().ToList<string>();
							if (lstNhominCls.Count > 1)
							{
								string tenphieuchidinh = THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_TENPHIEU_INCHUNG", "PHIẾU CHỈ ĐỊNH CẬN LÂM SÀNG", true);
								foreach (object obj in dt.Rows)
								{
									DataRow dr = (DataRow)obj;
									dr["ten_nhominphieucls"] = tenphieuchidinh;
								}
							}
						}
						frmPrintPreview objForm = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", crpt, true, true)
						{
							mv_sReportFileName = Path.GetFileName(reportname),
							mv_sReportCode = reportCode
						};
						try
						{
							crpt.SetDataSource(dt);
							Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
							if (!inTach && selectedIndex == 0)
							{
								foreach (object obj2 in dt.Rows)
								{
									DataRow dr = (DataRow)obj2;
									dr[VKcbChidinhcl.Columns.TenNhominphieucls] = THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG", "PHIẾU CHỈ ĐỊNH", true);
								}
							}
							else
							{
								Utility.SetParameterValue(crpt, "TitleReport", tieude);
							}
							Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem));
							objForm.crptViewer.ReportSource = crpt;
							if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
							{
								objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
								objForm.ShowDialog();
								mayin = PropertyLib._MayInProperties.TenMayInBienlai;
							}
							else
							{
								objForm.addTrinhKy_OnFormLoad();
								crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
								mayin = PropertyLib._MayInProperties.TenMayInBienlai;
								crpt.PrintToPrinter(1, false, 0, 0);
							}
						}
						catch (Exception ex)
						{
							Utility.ShowMsg("Lỗi:" + ex.Message);
							return ActionResult.Error;
						}
						finally
						{
							Utility.FreeMemory(crpt);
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
				scope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00007150 File Offset: 0x00005350
		public static ActionResult NoitruInphieuChidinhCls(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, string nhomincls, int selectedIndex, bool inTach, ref string mayin)
		{
			ActionResult result;
			using (TransactionScope scope = new TransactionScope())
			{
				using (new SharedDbConnectionScope())
				{
					try
					{
						mayin = "";
						DataTable dt = new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode, nhomincls).Tables[0];
						if (dt == null || dt.Rows.Count <= 0)
						{
							return ActionResult.Error;
						}
						Utility.UpdateLogotoDatatable(ref dt);
						string vMachidinh = vAssignCode;
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", true) == "1")
						{
							vMachidinh = vAssignCode.Replace(".", "");
						}
						Utility.CreateBarcodeData(ref dt, vMachidinh);
						string khoGiay = "A5";
						bool inchung = false;
						string tieude = "";
						string reportname = "";
						if (PropertyLib._MayInProperties.CoGiayInCLS == Papersize.A4)
						{
							khoGiay = "A4";
						}
						string reportCode;
						if (khoGiay == "A5")
						{
							if (inTach)
							{
								if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
								{
									switch (selectedIndex)
									{
									case 0:
										reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
										goto IL_172;
									case 1:
										reportCode = "thamkham_InphieuXetNghiem_A5";
										goto IL_172;
									case 2:
										reportCode = "thamkham_InphieuSieuAm_A5";
										goto IL_172;
									case 3:
										reportCode = "thamkham_InphieuXQuang_A5";
										goto IL_172;
									case 5:
										reportCode = "thamkham_InphieuNoiSoi_A5";
										goto IL_172;
									case 6:
										reportCode = "thamkham_InphieuDienTim_A5";
										goto IL_172;
									}
									reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
									IL_172:;
								}
								else
								{
									reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
								}
							}
							else
							{
								inchung = true;
								reportCode = "thamkham_InphieuchidinhCLS_A5";
							}
						}
						else if (inTach && selectedIndex == 0)
						{
							if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
							{
								switch (selectedIndex)
								{
								case 0:
									reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
									goto IL_21F;
								case 1:
									reportCode = "thamkham_InphieuXetNghiem_A4";
									goto IL_21F;
								case 2:
									reportCode = "thamkham_InphieuSieuAm_A4";
									goto IL_21F;
								case 3:
									reportCode = "thamkham_InphieuXQuang_A4";
									goto IL_21F;
								case 5:
									reportCode = "thamkham_InphieuNoiSoi_A4";
									goto IL_21F;
								case 6:
									reportCode = "thamkham_InphieuDienTim_A4";
									goto IL_21F;
								}
								reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
								IL_21F:;
							}
							else
							{
								reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
							}
						}
						else
						{
							inchung = true;
							reportCode = "thamkham_InphieuchidinhCLS_A4";
						}
						ReportDocument crpt = Utility.GetReport(reportCode, ref tieude, ref reportname);
						if (crpt == null)
						{
							return ActionResult.Error;
						}
						if (inchung)
						{
							List<string> lstNhominCls = (from p in dt.AsEnumerable()
							where Utility.DoTrim(Utility.sDbnull(p.Field("nhom_in_cls"))) != ""
							select p.Field("nhom_in_cls")).Distinct<string>().ToList<string>();
							if (lstNhominCls.Count > 1)
							{
								string tenphieuchidinh = THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_TENPHIEU_INCHUNG", "PHIẾU CHỈ ĐỊNH CẬN LÂM SÀNG", true);
								foreach (object obj in dt.Rows)
								{
									DataRow dr = (DataRow)obj;
									dr["ten_nhominphieucls"] = tenphieuchidinh;
								}
							}
						}
						frmPrintPreview objForm = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", crpt, true, true)
						{
							mv_sReportFileName = Path.GetFileName(reportname),
							mv_sReportCode = reportCode
						};
						try
						{
							crpt.SetDataSource(dt);
							Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
							if (!inTach && selectedIndex == 0)
							{
								foreach (object obj2 in dt.Rows)
								{
									DataRow dr = (DataRow)obj2;
									dr[VKcbChidinhcl.Columns.TenNhominphieucls] = THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG", "PHIẾU CHỈ ĐỊNH", true);
								}
							}
							else
							{
								Utility.SetParameterValue(crpt, "TitleReport", tieude);
							}
							Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem));
							objForm.crptViewer.ReportSource = crpt;
							if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInCLS))
							{
								objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
								objForm.ShowDialog();
								mayin = PropertyLib._MayInProperties.TenMayInBienlai;
							}
							else
							{
								objForm.addTrinhKy_OnFormLoad();
								crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
								mayin = PropertyLib._MayInProperties.TenMayInBienlai;
								crpt.PrintToPrinter(1, false, 0, 0);
							}
						}
						catch (Exception ex)
						{
							Utility.ShowMsg("Lỗi:" + ex.Message);
							return ActionResult.Error;
						}
						finally
						{
							Utility.FreeMemory(crpt);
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
				scope.Complete();
				result = ActionResult.Success;
			}
			return result;
		}
	}
}
