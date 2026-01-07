using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using Microsoft.VisualBasic;
using SubSonic;
using VMS.LIS.Model;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000090 RID: 144
	public class SystemReports
	{
		// Token: 0x06000736 RID: 1846 RVA: 0x00027048 File Offset: 0x00025248
		public static string GetPathReport(string reportcode)
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + "Report\\";
			SqlQuery sqlQuery = new Select(new string[]
			{
				SysReport.Columns.MaBaocao,
				SysReport.Columns.TieuDe,
				SysReport.Columns.FileChuan,
				SysReport.Columns.FileRieng,
				SysReport.Columns.MoTa
			}).From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(reportcode);
			SysReport sysReport = sqlQuery.ExecuteSingle<SysReport>();
			string text2 = text;
			if (sysReport != null)
			{
				string filename;
				if (!string.IsNullOrEmpty(sysReport.FileRieng))
				{
					filename = Utility.sDbnull(sysReport.FileRieng);
					text2 = text + Utility.sDbnull(sysReport.FileRieng);
					if (!GlobalVariables.GvReportFtp)
					{
						if (!File.Exists(text2))
						{
							text2 = text + Utility.sDbnull(sysReport.FileChuan);
							filename = Utility.sDbnull(sysReport.FileChuan);
						}
					}
				}
				else
				{
					text2 = text + Utility.sDbnull(sysReport.FileChuan);
					filename = Utility.sDbnull(sysReport.FileChuan);
				}
				try
				{
					if (GlobalVariables.GvReportFtp)
					{
						new FtpReportClient().LoadReport(filename);
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
			return text2;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000271C4 File Offset: 0x000253C4
		public static bool IsThamKemTheo(string reportcode)
		{
			SqlQuery sqlQuery = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(reportcode);
			return sqlQuery.GetRecordCount() > 0;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00027200 File Offset: 0x00025400
		public static string TieuDeBaoCao(string reportcode)
		{
			string result = "";
			SqlQuery sqlQuery = new Select(new string[]
			{
				SysReport.Columns.TieuDe,
				SysReport.Columns.MaBaocao
			}).From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(reportcode);
			SysReport sysReport = sqlQuery.ExecuteSingle<SysReport>();
			if (sysReport != null)
			{
				if (!string.IsNullOrEmpty(sysReport.TieuDe))
				{
					result = Utility.sDbnull(sysReport.TieuDe);
				}
			}
			return result;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00027288 File Offset: 0x00025488
		public static void LoadThamSoBaoCao(string reportcode, ReportDocument crpt, DateTime ngayin, DataTable dataTable)
		{
			SqlQuery sqlQuery = new Select().From<SysThamSoReport>().Where(SysThamSoReport.Columns.MaBaoCao).IsEqualTo(reportcode);
			SysThamSoReportCollection sysThamSoReportCollection = sqlQuery.ExecuteAsCollection<SysThamSoReportCollection>();
			foreach (SysThamSoReport sysThamSoReport in sysThamSoReportCollection)
			{
				if (Utility.Int32Dbnull(sysThamSoReport.BangChu) == 1)
				{
					decimal num = Utility.DecimaltoDbnull(Utility.SumOfTotal(dataTable, sysThamSoReport.GiaTri));
					crpt.SetParameterValue(sysThamSoReport.TenThamSo, new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(num)));
				}
				else if (sysThamSoReport.TrinhKy != null && sysThamSoReport.TrinhKy.Value)
				{
					string fieldName = string.IsNullOrEmpty(sysThamSoReport.TenThamSo) ? "Formula_1" : Utility.sDbnull(sysThamSoReport.TenThamSo);
					crpt.DataDefinition.FormulaFields[fieldName].Text = Strings.Chr(34) + "    Nhân viên                                                                   ".Replace("#$X$#", Strings.Chr(34) + "&Chr(13)&" + Strings.Chr(34)) + Strings.Chr(34);
				}
				else
				{
					string tenThamSo = sysThamSoReport.TenThamSo;
					if (tenThamSo == null)
					{
						goto IL_42D;
					}
					if (<PrivateImplementationDetails>{CAA5209B-9D37-4162-978E-903D1A0FEB9D}.$$method0x6000730-1 == null)
					{
						<PrivateImplementationDetails>{CAA5209B-9D37-4162-978E-903D1A0FEB9D}.$$method0x6000730-1 = new Dictionary<string, int>(11)
						{
							{
								"ParentBranchName",
								0
							},
							{
								"BranchName",
								1
							},
							{
								"sPhone",
								2
							},
							{
								"Phone",
								3
							},
							{
								"Telephone",
								4
							},
							{
								"Address",
								5
							},
							{
								"sTitleReport",
								6
							},
							{
								"CurrentDate",
								7
							},
							{
								"sCurrentDate",
								8
							},
							{
								"BottomCondition",
								9
							},
							{
								"Staff_Name",
								10
							}
						};
					}
					int num2;
					if (!<PrivateImplementationDetails>{CAA5209B-9D37-4162-978E-903D1A0FEB9D}.$$method0x6000730-1.TryGetValue(tenThamSo, out num2))
					{
						goto IL_42D;
					}
					switch (num2)
					{
					case 0:
						crpt.SetParameterValue("ParentBranchName", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? GlobalVariables.ParentBranchName : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					case 1:
						crpt.SetParameterValue("BranchName", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? GlobalVariables.BranchName : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					case 2:
						crpt.SetParameterValue("sPhone", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? GlobalVariables.BranchPhone : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					case 3:
						crpt.SetParameterValue("Phone", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? GlobalVariables.BranchPhone : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					case 4:
						crpt.SetParameterValue("Telephone", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? GlobalVariables.BranchPhone : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					case 5:
						crpt.SetParameterValue("Address", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? GlobalVariables.BranchAddress : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					case 6:
						crpt.SetParameterValue("sTitleReport", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? SystemReports.TieuDeBaoCao(reportcode) : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					case 7:
						crpt.SetParameterValue("CurrentDate", Utility.FormatDateTime(ngayin));
						break;
					case 8:
						crpt.SetParameterValue("sCurrentDate", Utility.FormatDateTime(ngayin));
						break;
					case 9:
						crpt.SetParameterValue("BottomCondition", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? BusinessHelper.BottomCondition() : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					case 10:
						crpt.SetParameterValue("Staff_Name", string.IsNullOrEmpty(sysThamSoReport.GiaTri) ? GlobalVariables.GvSStaffName : Utility.sDbnull(sysThamSoReport.GiaTri));
						break;
					default:
						goto IL_42D;
					}
					continue;
					IL_42D:
					crpt.SetParameterValue(sysThamSoReport.TenThamSo, Utility.sDbnull(sysThamSoReport.GiaTri));
				}
			}
		}

		// Token: 0x04000428 RID: 1064
		public static FTPclient FtpClient;
	}
}
