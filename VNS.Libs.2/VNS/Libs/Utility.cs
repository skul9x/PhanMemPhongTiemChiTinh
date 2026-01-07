using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using BarcodeLibs;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using Leadtools.Barcode;
using Mabry.Windows.Forms.Barcode;
using Microsoft.VisualBasic;
using Microsoft.Win32;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Properties;

namespace VNS.Libs
{
	// Token: 0x02000058 RID: 88
	public class Utility
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x0000AD78 File Offset: 0x00008F78
		public static void SetVisualStyle(Control parent)
		{
			try
			{
				foreach (object obj in parent.Controls)
				{
					Control control = (Control)obj;
					if (control is GridEX)
					{
						((GridEX)control).VisualStyle = (Janus.Windows.GridEX.VisualStyle)PropertyLib._AppProperties.NormalVisualStyle;
					}
					else if (control is CalendarCombo)
					{
						((CalendarCombo)control).VisualStyle = (Janus.Windows.CalendarCombo.VisualStyle)PropertyLib._AppProperties.NormalVisualStyle;
					}
					else if (control is UIButton)
					{
						((UIButton)control).VisualStyle = (Janus.Windows.UI.VisualStyle)PropertyLib._AppProperties.Sta_Cbo_CmdVisualStyle;
					}
					else if (control is UIGroupBox)
					{
						((UIGroupBox)control).VisualStyle = (PanelVisualStyle)PropertyLib._AppProperties.Panel_VisualStyle;
					}
					else if (control is UIComboBox)
					{
						((UIComboBox)control).VisualStyle = (Janus.Windows.UI.VisualStyle)PropertyLib._AppProperties.Sta_Cbo_CmdVisualStyle;
						control.Font = ((control.Font.Size < 9f) ? new Font("Arial", 9f, FontStyle.Regular) : new Font("Arial", control.Font.Size, control.Font.Style));
					}
					else if (control is UIStatusBar)
					{
						((UIStatusBar)control).VisualStyle = (Janus.Windows.UI.VisualStyle)PropertyLib._AppProperties.Sta_Cbo_CmdVisualStyle;
					}
					else if (control is UITab)
					{
						((UITab)control).VisualStyle = (TabVisualStyle)PropertyLib._AppProperties.TabVisualStyle;
					}
					else if (control is MultiColumnCombo)
					{
						((MultiColumnCombo)control).VisualStyle = (Janus.Windows.GridEX.VisualStyle)PropertyLib._AppProperties.NormalVisualStyle;
					}
					else if (control is EditBox)
					{
						((EditBox)control).VisualStyle = (Janus.Windows.GridEX.VisualStyle)PropertyLib._AppProperties.NormalVisualStyle;
					}
					else if (control is MaskedEditBox)
					{
						((MaskedEditBox)control).VisualStyle = (Janus.Windows.GridEX.VisualStyle)PropertyLib._AppProperties.NormalVisualStyle;
					}
					control.Font = ((control.Font.Size < 9f) ? new Font("Arial", 9f, FontStyle.Regular) : new Font("Arial", control.Font.Size, control.Font.Style));
					Utility.SetVisualStyle(control);
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000B060 File Offset: 0x00009260
		public static string BoDau(string str)
		{
			for (int i = 1; i < Utility.VietnameseSigns.Length; i++)
			{
				for (int j = 0; j < Utility.VietnameseSigns[i].Length; j++)
				{
					str = str.Replace(Utility.VietnameseSigns[i][j], Utility.VietnameseSigns[0][i - 1]);
				}
			}
			return str;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000B0CC File Offset: 0x000092CC
		public static void FreeMemory(ReportDocument RptDoc)
		{
			try
			{
				if (RptDoc != null)
				{
					RptDoc.Close();
					RptDoc.Dispose();
					GC.Collect();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				Utility.CleanTemporaryFolders();
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000B12C File Offset: 0x0000932C
		public static NetworkCredential CreateCredentials(string UID, string PWD)
		{
			return new NetworkCredential(UID, PWD);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000B148 File Offset: 0x00009348
		public static long GetSequence()
		{
			long result;
			try
			{
				SysSequence sysSequence = new SysSequence();
				sysSequence.IsNew = true;
				sysSequence.Save();
				result = sysSequence.SeqId;
			}
			catch (Exception ex)
			{
				result = -1L;
			}
			return result;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000B190 File Offset: 0x00009390
		public static string getTrinhky(string reportName, DateTime NgayinphoiBHYT)
		{
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(reportName);
				dataTable = sqlQuery.ExecuteDataSet().Tables[0];
				string text;
				if (dataTable.Rows.Count > 0)
				{
					text = Utility.sDbnull(dataTable.Rows[0][SysTrinhky.Columns.Trinhky], "");
				}
				else
				{
					text = "";
				}
				text = text.Replace("&DIADIEM", Utility.GetRtfUnicodeEscapedString(Utility.Laygiatrithamsohethong("DIA_DIEM", "Địa điểm", false)));
				text = text.Replace("&NHANVIEN", globalVariables.gv_strTenNhanvien);
				text = text.Replace("&NGAYIN", Utility.GetRtfUnicodeEscapedString(Utility.FormatDateTimeWithLocation(NgayinphoiBHYT, globalVariables.gv_strDiadiem)));
				text = text.Replace("&NGUOIIN", Utility.GetRtfUnicodeEscapedString(globalVariables.gv_strTenNhanvien));
				text = text.Replace("&PHUT", Strings.Right("0" + NgayinphoiBHYT.Minute, 2)).Replace("&GIO", Strings.Right("0" + NgayinphoiBHYT.Hour, 2)).Replace("&NGAY", Strings.Right("0" + NgayinphoiBHYT.Day, 2)).Replace("&THANG", Strings.Right("0" + NgayinphoiBHYT.Month, 2)).Replace("&NAM", NgayinphoiBHYT.Year.ToString());
				result = text;
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000B36C File Offset: 0x0000956C
		public static Dotuoi Laydotuoi(int Tuoi)
		{
			string text = Utility.Laygiatrithamsohethong("DOTUOI_TRESOSINH", "0-1", false);
			string text2 = Utility.Laygiatrithamsohethong("DOTUOI_TREEM", "2-17", false);
			string text3 = Utility.Laygiatrithamsohethong("DOTUOI_NGUOILON", "18-500", false);
			int num = Utility.Int32Dbnull(text.Split(new char[]
			{
				'-'
			})[0]);
			int num2 = Utility.Int32Dbnull(text.Split(new char[]
			{
				'-'
			})[1]);
			Dotuoi result;
			if (Tuoi >= num && Tuoi <= num2)
			{
				result = Dotuoi.TreSosinh;
			}
			else
			{
				num = Utility.Int32Dbnull(text2.Split(new char[]
				{
					'-'
				})[0]);
				num2 = Utility.Int32Dbnull(text2.Split(new char[]
				{
					'-'
				})[1]);
				if (Tuoi >= num && Tuoi <= num2)
				{
					result = Dotuoi.TreEm;
				}
				else
				{
					result = Dotuoi.Nguoilon;
				}
			}
			return result;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000B460 File Offset: 0x00009660
		public static bool Coquyen(string maquyen)
		{
			return globalVariables.IsAdmin || (globalVariablesPrivate.objNhanvien != null && globalVariables.gv_dtQuyenNhanvien.Select(QheNhanvienQuyensudung.Columns.Ma + "='" + maquyen + "'").Length > 0);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000B4AC File Offset: 0x000096AC
		public static bool CoquyenTruycapDanhmuc(string id_danhmuc, string loai)
		{
			return globalVariables.IsAdmin || (globalVariablesPrivate.objNhanvien != null && globalVariables.gv_dtQuyenNhanvien_Dmuc.Select(string.Concat(new string[]
			{
				QheNhanvienDanhmuc.Columns.IdDichvu,
				"='",
				id_danhmuc,
				"' AND ",
				QheNhanvienDanhmuc.Columns.Loai,
				"='",
				loai,
				"'"
			})).Length > 0);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000B528 File Offset: 0x00009728
		public static void LoadProperties()
		{
			PropertyLib._TrathuocthuaProperties = PropertyLib.GetTrathuocthuaProperties();
			PropertyLib._FTPProperties = PropertyLib.GetFTPProperties();
			PropertyLib._BenhAnProperties = PropertyLib.GetBenhAnProperties();
			PropertyLib._DuocNoitruProperties = PropertyLib.GetDuocNoitruProperties();
			PropertyLib._HisDuocProperties = PropertyLib.GetHisDuocProperties();
			PropertyLib._HISQMSProperties = PropertyLib.GetHISQMSProperties();
			PropertyLib._NoitruProperties = PropertyLib.GetNoitruProperties();
			PropertyLib._QMSPrintProperties = PropertyLib.GetQMSPrintProperties();
			PropertyLib._KCBProperties = PropertyLib.GetKCBProperties();
			PropertyLib._ThamKhamProperties = PropertyLib.GetThamKhamProperties();
			PropertyLib._ThanhtoanProperties = PropertyLib.GetThanhtoanProperties();
			PropertyLib._MayInProperties = PropertyLib.GetMayInProperties();
			PropertyLib._HISCLSProperties = PropertyLib.GetHISCLSProperties();
			PropertyLib._QheGiaCLSProperties = PropertyLib.GetQheGiaCLSProperties();
			PropertyLib._ThuocProperties = PropertyLib.GetThuocProperties();
			PropertyLib._QheGiaThuocProperties = PropertyLib.GetQheGiaThuocProperties();
			PropertyLib._NhapkhoProperties = PropertyLib.GetNhapkhoProperties();
			PropertyLib._ChuyenkhoProperties = PropertyLib.GetChuyenkhoProperties();
			PropertyLib._QuaythuocProperties = PropertyLib.GetQuaythuocProperties();
			PropertyLib._DynamicInputProperties = PropertyLib.GetDynamicInputProperties();
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000B600 File Offset: 0x00009800
		public static void SaveValue2File(string fileName, string value)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(fileName))
				{
					streamWriter.Write(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000B668 File Offset: 0x00009868
		public static string Try2DelFile(string file)
		{
			string result;
			try
			{
				if (File.Exists(file))
				{
					File.Delete(file);
				}
				result = string.Empty;
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000B750 File Offset: 0x00009950
		public static void AutoCompeleteAddress(DataTable dtData)
		{
			try
			{
				if (globalVariables.dtAutocompleteAddress == null || globalVariables.dtAutocompleteAddress.Columns.Count <= 0)
				{
					globalVariables.dtAutocompleteAddress = new DataTable();
					globalVariables.dtAutocompleteAddress.Columns.AddRange(new DataColumn[]
					{
						new DataColumn("ShortCutXP", typeof(string)),
						new DataColumn("ShortCutQH", typeof(string)),
						new DataColumn("ShortCutTP", typeof(string)),
						new DataColumn("Value", typeof(string)),
						new DataColumn("ComparedValue", typeof(string)),
						new DataColumn("ma_diachinh", typeof(string))
					});
				}
				if (globalVariables.dtAutocompleteAddress != null)
				{
					if (!globalVariables.dtAutocompleteAddress.Columns.Contains("ShortCut"))
					{
						globalVariables.dtAutocompleteAddress.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (DataRow dataRow in dtData.Select("loai_diachinh=0"))
					{
						DataRow dataRow2 = globalVariables.dtAutocompleteAddress.NewRow();
						DataRow[] array2 = dtData.Select("ma_cha='" + Utility.sDbnull(dataRow[DmucDiachinh.Columns.MaDiachinh], "") + "'");
						foreach (DataRow dataRow3 in array2)
						{
							DataRow[] array4 = dtData.Select("ma_cha='" + Utility.sDbnull(dataRow3[DmucDiachinh.Columns.MaDiachinh], "") + "'");
							foreach (DataRow dataRow4 in array4)
							{
								dataRow2 = globalVariables.dtAutocompleteAddress.NewRow();
								string text = dataRow4[DmucDiachinh.Columns.TenDiachinh] + ", ";
								string text2 = dataRow4[DmucDiachinh.Columns.TenDiachinh] + ", ";
								text2 = text2 + Utility.Bodau(Utility.sDbnull(dataRow4[DmucDiachinh.Columns.TenDiachinh], "")) + ", ";
								dataRow2["ShortCutXP"] = dataRow4["mota_them"].ToString().Trim();
								text = text + dataRow3[DmucDiachinh.Columns.TenDiachinh] + ", ";
								text2 = dataRow3[DmucDiachinh.Columns.TenDiachinh] + ", ";
								text2 = text2 + Utility.Bodau(Utility.sDbnull(dataRow3[DmucDiachinh.Columns.TenDiachinh], "")) + ", ";
								dataRow2["ShortCutQH"] = dataRow3["mota_them"].ToString().Trim();
								text += dataRow[DmucDiachinh.Columns.TenDiachinh].ToString();
								text2 = dataRow[DmucDiachinh.Columns.TenDiachinh] + ", ";
								text2 = text2 + Utility.Bodau(Utility.sDbnull(dataRow[DmucDiachinh.Columns.TenDiachinh], "")) + ", ";
								dataRow2["ShortCutTP"] = dataRow["mota_them"].ToString().Trim();
								dataRow2["ComparedValue"] = text2.Replace("Không Xác định,", "");
								dataRow2["Value"] = text.Replace("Không Xác định,", "");
								globalVariables.dtAutocompleteAddress.Rows.Add(dataRow2);
							}
							if (array4.Length <= 0)
							{
								dataRow2 = globalVariables.dtAutocompleteAddress.NewRow();
								dataRow2["ShortCutXP"] = "kx";
								string text = dataRow3[DmucDiachinh.Columns.TenDiachinh] + ", ";
								string text2 = dataRow3[DmucDiachinh.Columns.TenDiachinh] + ", ";
								text2 = text2 + Utility.Bodau(Utility.sDbnull(dataRow3[DmucDiachinh.Columns.TenDiachinh], "")) + ", ";
								dataRow2["ShortCutQH"] = dataRow3["mota_them"].ToString().Trim();
								text += dataRow[DmucDiachinh.Columns.TenDiachinh].ToString();
								text2 = dataRow[DmucDiachinh.Columns.TenDiachinh] + ", ";
								text2 = text2 + Utility.Bodau(Utility.sDbnull(dataRow[DmucDiachinh.Columns.TenDiachinh], "")) + ", ";
								dataRow2["ShortCutTP"] = dataRow["mota_them"].ToString().Trim();
								dataRow2["ComparedValue"] = text2.Replace("Không Xác định,", "");
								dataRow2["Value"] = text.Replace("Không Xác định,", "");
								globalVariables.dtAutocompleteAddress.Rows.Add(dataRow2);
							}
						}
						if (array2.Length <= 0)
						{
							dataRow2 = globalVariables.dtAutocompleteAddress.NewRow();
							dataRow2["ShortCutXP"] = "kx";
							dataRow2["ShortCutQH"] = "kx";
							dataRow2["ShortCutTP"] = dataRow["mota_them"].ToString().Trim();
							string text = dataRow[DmucDiachinh.Columns.TenDiachinh].ToString();
							string text2 = dataRow[DmucDiachinh.Columns.TenDiachinh] + ", ";
							dataRow2["ComparedValue"] = text2.Replace("Không Xác định,", "");
							dataRow2["Value"] = text.Replace("Không Xác định,", "");
							globalVariables.dtAutocompleteAddress.Rows.Add(dataRow2);
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				List<string> lstAutocompleteAddressSource = new List<string>();
				EnumerableRowCollection<string> source = from p in globalVariables.dtAutocompleteAddress.AsEnumerable()
				select string.Concat(new string[]
				{
					p.Field("ShortCutTP").ToString(),
					"#",
					p.Field("ShortCutQH").ToString(),
					"#",
					p.Field("ShortCutXP").ToString(),
					"@",
					p.Field("Value").ToString(),
					"@",
					p.Field("Value").ToString()
				});
				lstAutocompleteAddressSource = source.ToList<string>();
				globalVariables.LstAutocompleteAddressSource = lstAutocompleteAddressSource;
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000BE20 File Offset: 0x0000A020
		public static string GetStrValuefromDataRow(DataRow dr, string fieldName, string defaultVal)
		{
			string result;
			try
			{
				if (dr == null || dr.Table == null || dr.Table.Columns.Count <= 0)
				{
					result = defaultVal;
				}
				else
				{
					result = Utility.sDbnull(dr[fieldName], defaultVal);
				}
			}
			catch
			{
				result = "EX." + defaultVal;
			}
			return result;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000BE8C File Offset: 0x0000A08C
		public static string GetStrValuefromDataRow(DataRow dr, string fieldName)
		{
			string text = "NULL";
			string result;
			try
			{
				if (dr == null || dr.Table == null || dr.Table.Columns.Count <= 0)
				{
					result = text;
				}
				else
				{
					result = Utility.sDbnull(dr[fieldName], text);
				}
			}
			catch
			{
				result = "EX." + text;
			}
			return result;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000BF00 File Offset: 0x0000A100
		public static void OpenProcess(string appName)
		{
			try
			{
				Utility.KillProcess(appName);
				Process.Start(appName);
			}
			catch
			{
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000BF38 File Offset: 0x0000A138
		public static void KillProcess(string appName)
		{
			try
			{
				appName = Path.GetFileNameWithoutExtension(appName);
				Process[] processesByName = Process.GetProcessesByName(appName);
				if (processesByName.Length > 0)
				{
					processesByName[0].Kill();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000BF88 File Offset: 0x0000A188
		public static bool ExistsProcess(string processName)
		{
			bool result;
			try
			{
				Process[] processesByName = Process.GetProcessesByName(processName);
				result = (processesByName.Length > 0);
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
		public static void CatchException(Exception ex)
		{
			if (globalVariables.IsAdmin)
			{
				Utility.ShowMsg(ex.ToString());
			}
			else
			{
				Utility.ShowMsg("Có lỗi trong quá trình thực hiện. Liên hệ bộ phận IT để được trợ giúp");
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
		public static void CatchException(string warning, Exception ex)
		{
			if (globalVariables.IsAdmin)
			{
				Utility.ShowMsg(warning + "\n" + ex.ToString());
			}
			else if (Utility.DoTrim(warning) != "")
			{
				Utility.ShowMsg(warning);
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000C050 File Offset: 0x0000A250
		public static string getTenloaiDiachinh(int _type)
		{
			return (_type == 0) ? "Tỉnh/Thành phố" : ((_type == 1) ? "Quận/huyện" : "Xã/Phường");
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000C0A8 File Offset: 0x0000A2A8
		public static string SumOfTotal(DataTable dataTable, string FieldName)
		{
			decimal num = (from x in dataTable.AsEnumerable()
			select x.Field(FieldName)).Sum();
			return Utility.sDbnull(num);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000C0F0 File Offset: 0x0000A2F0
		public static string DoTrim(string value)
		{
			return value.TrimStart(new char[0]).TrimEnd(new char[0]);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000C11C File Offset: 0x0000A31C
		public static object getValueOfGridCell(GridEX grd, string FieldName)
		{
			object result;
			try
			{
				if (!Utility.isValidGrid(grd))
				{
					result = null;
				}
				else
				{
					DataRow row = ((DataRowView)grd.CurrentRow.DataRow).Row;
					result = Utility.sDbnull(row[FieldName], "");
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000C17C File Offset: 0x0000A37C
		public static DataRow getCurrentDataRow(GridEX grd)
		{
			DataRow result;
			try
			{
				if (!Utility.isValidGrid(grd))
				{
					result = null;
				}
				else
				{
					DataRow row = ((DataRowView)grd.CurrentRow.DataRow).Row;
					result = row;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000C1CC File Offset: 0x0000A3CC
		public static bool isValidDatatable(DataTable dtData, bool checkColumns)
		{
			bool result;
			try
			{
				if (dtData != null && (!checkColumns || dtData.Columns.Count > 0))
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000C220 File Offset: 0x0000A420
		public static bool isValidGrid(GridEX grd)
		{
			bool result;
			try
			{
				if (grd != null && grd.RowCount > 0 && grd.SelectedItems != null && grd.CurrentRow != null && grd.CurrentRow.RowType == RowType.Record)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000C284 File Offset: 0x0000A484
		public static bool isValidCheckedGrid(GridEX grd)
		{
			bool result;
			try
			{
				if (grd != null && grd.RowCount > 0 && grd.GetCheckedRows().Length > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000C2D8 File Offset: 0x0000A4D8
		public static void CleanTemporaryFolders()
		{
			try
			{
				string folderName = Environment.ExpandEnvironmentVariables("%TEMP%");
				string tempPath = Path.GetTempPath();
				Utility.EmptyFolderContents(folderName);
				Utility.EmptyFolderContents(tempPath);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000C320 File Offset: 0x0000A520
		private static void EmptyFolderContents(string folderName)
		{
			foreach (string path in Directory.GetDirectories(folderName))
			{
				try
				{
					Directory.Delete(path, true);
				}
				catch (Exception value)
				{
					Debug.WriteLine(value);
				}
			}
			foreach (string path2 in Directory.GetFiles(folderName))
			{
				try
				{
					File.Delete(path2);
				}
				catch (Exception value)
				{
					Debug.WriteLine(value);
				}
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000C3CC File Offset: 0x0000A5CC
		public static void CreateFolder(string fileName)
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(fileName)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(fileName));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000C410 File Offset: 0x0000A610
		public static bool IsBetweenManyTimeranges(DateTime t, string timerange)
		{
			string[] array = timerange.Split(new char[]
			{
				';'
			});
			foreach (string timerange2 in array)
			{
				bool flag = Utility.IsBetweenTimerange(t, timerange2);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000C478 File Offset: 0x0000A678
		public static bool IsBetweenTimerange(DateTime t, string timerange)
		{
			DateTime dateTime = Convert.ToDateTime(timerange.Split(new char[]
			{
				'-'
			})[0]);
			DateTime dateTime2 = Convert.ToDateTime(timerange.Split(new char[]
			{
				'-'
			})[1]);
			TimeSpan timeOfDay = t.TimeOfDay;
			TimeSpan timeOfDay2 = dateTime.TimeOfDay;
			TimeSpan timeOfDay3 = dateTime2.TimeOfDay;
			bool result;
			if (timeOfDay2 <= timeOfDay3)
			{
				result = (timeOfDay2 <= timeOfDay && timeOfDay <= timeOfDay3);
			}
			else
			{
				result = (timeOfDay2 <= timeOfDay || timeOfDay <= timeOfDay3);
			}
			return result;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000C520 File Offset: 0x0000A720
		public static bool TimeOfDayIsBetween(DateTime t, DateTime start, DateTime end)
		{
			TimeSpan timeOfDay = t.TimeOfDay;
			TimeSpan timeOfDay2 = start.TimeOfDay;
			TimeSpan timeOfDay3 = end.TimeOfDay;
			bool result;
			if (timeOfDay2 <= timeOfDay3)
			{
				result = (timeOfDay2 <= timeOfDay && timeOfDay <= timeOfDay3);
			}
			else
			{
				result = (timeOfDay2 <= timeOfDay || timeOfDay <= timeOfDay3);
			}
			return result;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000C588 File Offset: 0x0000A788
		public static string TenLoaiPhieu(LoaiPhieu _loaiphieu)
		{
			string result;
			if (_loaiphieu == LoaiPhieu.PhieuXuatKhoLeTraKhoChan)
			{
				result = "PXKTL";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuNhapKho)
			{
				result = "PNK";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuXuatKhoa)
			{
				result = "PXKHOA";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuXuatKho)
			{
				result = "PXK";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuXuatKhoBenhNhan)
			{
				result = "PXKBN";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuNhapTraLaiKhoLeVeKhoChan)
			{
				result = "PNTL";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuNhapTraKhoLe)
			{
				result = "PNTKL";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuHuy)
			{
				result = "PHUY";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuXuatkhoTuyenXaHuyen)
			{
				result = "PXKTH";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuThanhly)
			{
				result = "PTL";
			}
			else if (_loaiphieu == LoaiPhieu.PhieuTraNcc)
			{
				result = "PTNCC";
			}
			else if (_loaiphieu == LoaiPhieu.Phieutrathuocthua)
			{
				result = "PTraTThua";
			}
			else
			{
				result = "PNK";
			}
			return result;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000C698 File Offset: 0x0000A898
		public static void VisiableGridEx(GridEX gridEx, string colName, bool b_ColVisiable)
		{
			if (gridEx.RootTable.Columns.Contains(colName))
			{
				gridEx.RootTable.Columns[colName].Visible = b_ColVisiable;
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000C6D8 File Offset: 0x0000A8D8
		public static void EnableCellGridEx(GridEX gridEx, string colName, bool b_ColVisiable)
		{
			if (gridEx.RootTable.Columns.Contains(colName))
			{
				gridEx.RootTable.Columns[colName].Selectable = b_ColVisiable;
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000C718 File Offset: 0x0000A918
		public static bool isPrintPreview(string printerName, bool _PrintPreview)
		{
			bool result;
			if (_PrintPreview)
			{
				result = true;
			}
			else if (Utility.DoTrim(printerName) == "")
			{
				result = true;
			}
			else
			{
				for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
				{
					string value = PrinterSettings.InstalledPrinters[i];
					if (Utility.DoTrim(value).ToUpper() == Utility.DoTrim(printerName).ToUpper())
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000C7A0 File Offset: 0x0000A9A0
		public static void SetControlProperty(Control control, string propertyName, object propertyValue)
		{
			if (control.InvokeRequired)
			{
				control.Invoke(new Utility.SetControlPropertyDelegate(Utility.SetControlProperty), new object[]
				{
					control,
					propertyName,
					propertyValue
				});
			}
			else
			{
				control.GetType().InvokeMember(propertyName, BindingFlags.SetProperty, null, control, new object[]
				{
					propertyValue
				});
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000C808 File Offset: 0x0000AA08
		public static void AddDataColInDataTable(ref DataTable dataTable, DataRow drv, string filedName, object value)
		{
			if (dataTable.Columns.Contains(filedName))
			{
				drv[filedName] = value;
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000C838 File Offset: 0x0000AA38
		public static object InvokeMethod(Control control, string methodName, params object[] paramValues)
		{
			if (control != null && !string.IsNullOrEmpty(methodName))
			{
				object result;
				if (control.InvokeRequired)
				{
					result = control.Invoke(new Utility.MethodInvoker(Utility.InvokeMethod), new object[]
					{
						control,
						methodName,
						paramValues
					});
				}
				else
				{
					MethodInfo method;
					if (paramValues != null && paramValues.Length > 0)
					{
						Type[] array = new Type[paramValues.Length - 1];
						for (int i = 0; i <= paramValues.Length - 1; i++)
						{
							if (paramValues[i] != null)
							{
								array[i] = paramValues[i].GetType();
							}
						}
						method = control.GetType().GetMethod(methodName, array);
					}
					else
					{
						method = control.GetType().GetMethod(methodName);
					}
					if (!(method != null))
					{
						throw new InvalidOperationException();
					}
					result = method.Invoke(control, paramValues);
				}
				return result;
			}
			throw new ArgumentNullException();
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000C944 File Offset: 0x0000AB44
		private static PropertyInfo GetProperty(Control control, string propertyName)
		{
			if (control == null || string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException();
			}
			PropertyInfo property = control.GetType().GetProperty(propertyName);
			if (property == null)
			{
				throw new Exception(control.GetType().ToString() + " does not contain '" + propertyName + "' property.");
			}
			return property;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000C9B0 File Offset: 0x0000ABB0
		public static void SetPropertyValue(Control control, string propertyName, object value)
		{
			if (control != null && !string.IsNullOrEmpty(propertyName))
			{
				if (control.InvokeRequired)
				{
					control.Invoke(new Utility.PropertySetInvoker(Utility.SetPropertyValue), new object[]
					{
						control,
						propertyName,
						value
					});
				}
				else
				{
					PropertyInfo property = Utility.GetProperty(control, propertyName);
					if (property != null)
					{
						if (!property.CanWrite)
						{
							throw new Exception(control.GetType().ToString() + "." + propertyName + " is read-only property.");
						}
						property.SetValue(control, value, null);
					}
				}
				return;
			}
			throw new ArgumentNullException();
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000CA6C File Offset: 0x0000AC6C
		public static object GetPropertyValue(Control control, string propertyName)
		{
			if (control != null && !string.IsNullOrEmpty(propertyName))
			{
				object result;
				if (control.InvokeRequired)
				{
					result = control.Invoke(new Utility.PropertyGetInvoker(Utility.GetPropertyValue), new object[]
					{
						control,
						propertyName
					});
				}
				else
				{
					PropertyInfo property = Utility.GetProperty(control, propertyName);
					if (property != null)
					{
						if (!property.CanRead)
						{
							throw new Exception(control.GetType().ToString() + "." + propertyName + " is write-only property.");
						}
						result = property.GetValue(control, null);
					}
					else
					{
						result = null;
					}
				}
				return result;
			}
			throw new ArgumentNullException();
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		public static void GonewRowJanus(GridEX grdList, string ColumnName, string sValue)
		{
			GridEXRow row2 = (from row in grdList.GetDataRows()
			let loz2 = row.Cells[ColumnName].Value
			where loz2 != null && loz2.ToString().Equals(sValue)
			select row).FirstOrDefault<GridEXRow>();
			grdList.MoveTo(row2);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000CD70 File Offset: 0x0000AF70
		public static bool TryToSetBindData(object objectToBind, string propertyName, object sourceData, string memberName)
		{
			bool result;
			try
			{
				try
				{
					((Control)objectToBind).DataBindings.Clear();
				}
				catch (Exception ex)
				{
				}
				((Control)objectToBind).DataBindings.Add(new Binding(propertyName, sourceData, memberName, true, DataSourceUpdateMode.OnPropertyChanged));
				result = true;
			}
			catch (Exception ex)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000CE30 File Offset: 0x0000B030
		public static bool CheckUnicode(string s)
		{
			List<string> inner = (from c in s.ToLower().ToCharArray()
			select c.ToString()).ToList<string>();
			IEnumerable<string> source = from p in Utility.lstUnicode
			join p1 in inner on p equals p1
			select p;
			return source.Any<string>();
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000CEE8 File Offset: 0x0000B0E8
		public static string Bodau(string s)
		{
			if (!string.IsNullOrEmpty(s.Trim()))
			{
				for (int i = 1; i <= s.Length; i++)
				{
					string text = Strings.Mid(s, i, 1);
					string text2 = text;
					switch (text2)
					{
					case "â":
					case "ă":
					case "ấ":
					case "ầ":
					case "ậ":
					case "ẫ":
					case "ẩ":
					case "ắ":
					case "ằ":
					case "ẵ":
					case "ẳ":
					case "ặ":
					case "á":
					case "à":
					case "ả":
					case "ã":
					case "ạ":
						s = s.Replace(text, "a");
						break;
					case "Â":
					case "Ă":
					case "Ấ":
					case "Ầ":
					case "Ậ":
					case "Ẫ":
					case "Ẩ":
					case "Ắ":
					case "Ằ":
					case "Ẵ":
					case "Ẳ":
					case "Ặ":
					case "Á":
					case "À":
					case "Ả":
					case "Ã":
					case "Ạ":
						s = s.Replace(text, "A");
						break;
					case "ó":
					case "ò":
					case "ỏ":
					case "õ":
					case "ọ":
					case "ô":
					case "ố":
					case "ồ":
					case "ổ":
					case "ỗ":
					case "ộ":
					case "ơ":
					case "ớ":
					case "ờ":
					case "ợ":
					case "ở":
					case "ỡ":
						s = s.Replace(text, "o");
						break;
					case "Ó":
					case "Ò":
					case "Ỏ":
					case "Õ":
					case "Ọ":
					case "Ô":
					case "Ố":
					case "Ồ":
					case "Ổ":
					case "Ỗ":
					case "Ộ":
					case "Ơ":
					case "Ớ":
					case "Ờ":
					case "Ợ":
					case "Ở":
					case "Ỡ":
						s = s.Replace(text, "O");
						break;
					case "ư":
					case "ứ":
					case "ừ":
					case "ự":
					case "ử":
					case "ữ":
					case "ù":
					case "ú":
					case "ủ":
					case "ũ":
					case "ụ":
						s = s.Replace(text, "u");
						break;
					case "Ư":
					case "Ứ":
					case "Ừ":
					case "Ự":
					case "Ử":
					case "Ữ":
					case "Ù":
					case "Ú":
					case "Ủ":
					case "Ũ":
					case "Ụ":
						s = s.Replace(text, "U");
						break;
					case "ê":
					case "ế":
					case "ề":
					case "ệ":
					case "ể":
					case "ễ":
					case "è":
					case "é":
					case "ẻ":
					case "ẽ":
					case "ẹ":
						s = s.Replace(text, "e");
						break;
					case "Ê":
					case "Ế":
					case "Ề":
					case "Ệ":
					case "Ể":
					case "Ễ":
					case "È":
					case "É":
					case "Ẻ":
					case "Ẽ":
					case "Ẹ":
						s = s.Replace(text, "E");
						break;
					case "í":
					case "ì":
					case "ị":
					case "ỉ":
					case "ĩ":
						s = s.Replace(text, "i");
						break;
					case "Í":
					case "Ì":
					case "Ỉ":
					case "Ĩ":
					case "Ị":
						s = s.Replace(text, "I");
						break;
					case "ý":
					case "ỳ":
					case "ỵ":
					case "ỷ":
					case "ỹ":
						s = s.Replace(text, "y");
						break;
					case "Ý":
					case "Ỳ":
					case "Ỵ":
					case "Ỷ":
					case "Ỹ":
						s = s.Replace(text, "Y");
						break;
					case "đ":
						s = s.Replace(text, "d");
						break;
					case "Đ":
						s = s.Replace(text, "D");
						break;
					}
				}
			}
			return s;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000D968 File Offset: 0x0000BB68
		public Image GetThumbnail(Image imgToResize, Size size)
		{
			int width = imgToResize.Width;
			int height = imgToResize.Height;
			float num = (float)size.Width / (float)width;
			float num2 = (float)size.Height / (float)height;
			float num3;
			if (num2 < num)
			{
				num3 = num2;
			}
			else
			{
				num3 = num;
			}
			int width2 = (int)((float)width * num3);
			int height2 = (int)((float)height * num3);
			Bitmap bitmap = new Bitmap(width2, height2);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.DrawImage(imgToResize, 0, 0, width2, height2);
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0000DA24 File Offset: 0x0000BC24
		public static void grdExVisiableColName(GridEX grdList, string colName, bool b_Visiable)
		{
			if (grdList.RootTable.Columns.Contains(colName))
			{
				grdList.RootTable.Columns[colName].Visible = b_Visiable;
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000DA64 File Offset: 0x0000BC64
		public static void SetGridEXSortKey(GridEX grdList, GridEXColumn gridExColumn, Janus.Windows.GridEX.SortOrder sortOrder)
		{
			try
			{
				GridEXSortKey sortKey = new GridEXSortKey(gridExColumn, sortOrder);
				grdList.RootTable.SortKeys.Add(sortKey);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000DAA8 File Offset: 0x0000BCA8
		public static void SetGridEXSortKey(GridEX grdList, string gridExColumnName, Janus.Windows.GridEX.SortOrder sortOrder)
		{
			try
			{
				if (grdList.RootTable.Columns.Contains(gridExColumnName))
				{
					GridEXColumn column = grdList.RootTable.Columns[gridExColumnName];
					GridEXSortKey sortKey = new GridEXSortKey(column, sortOrder);
					grdList.RootTable.SortKeys.Add(sortKey);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000DB18 File Offset: 0x0000BD18
		public static object GetValueDatatableColụmn(DataTable dt, string SearchColumn, string ValueColumn, object sValue)
		{
			object result;
			try
			{
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow[SearchColumn].ToString() == sValue.ToString())
					{
						return dataRow[ValueColumn];
					}
				}
				result = null;
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000DBBC File Offset: 0x0000BDBC
		public static object GetValueOfDataRowFields(DataRow dr, string fieldName, object defaultVal)
		{
			object result;
			try
			{
				if (!dr.Table.Columns.Contains(fieldName))
				{
					result = defaultVal;
				}
				else
				{
					result = dr[fieldName];
				}
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000DC08 File Offset: 0x0000BE08
		public static string ConvertDayVietnamese(string DayEn)
		{
			string result = "";
			switch (DayEn)
			{
			case "Monday":
				result = "Thứ 2";
				break;
			case "Tuesday":
				result = "Thứ 3";
				break;
			case "Wednesday":
				result = "Thứ 4";
				break;
			case "Thursday":
				result = "Thứ 5";
				break;
			case "Friday":
				result = "Thứ 6";
				break;
			case "Saturday":
				result = "Thứ 7";
				break;
			case "Sunday":
				result = "Chủ nhật";
				break;
			}
			return result;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0000DD00 File Offset: 0x0000BF00
		public static string GetPatientSex(int PatientSex)
		{
			string result = "Nam";
			switch (PatientSex)
			{
			case 0:
				result = "Nam";
				break;
			case 1:
				result = "Nữ";
				break;
			case 2:
				result = "Khác";
				break;
			}
			return result;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0000DD48 File Offset: 0x0000BF48
		public static string UpperCaseFirstLetter(string str)
		{
			string result;
			try
			{
				string text = str;
				if (!string.IsNullOrEmpty(str))
				{
					string[] array = str.Split(new char[]
					{
						' '
					});
					for (int i = 0; i < array.Length; i++)
					{
						string text2 = array[i].ToLower();
						if (text2.Trim().Length > 0)
						{
							array[i] = text2[0].ToString().ToUpper() + text2.Substring(1);
						}
					}
					text = string.Join(" ", array);
				}
				result = text;
			}
			catch
			{
				result = str;
			}
			return result;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0000DE08 File Offset: 0x0000C008
		public static bool IsCheckConnected(string strservers, string DbName, string users, string password)
		{
			string text = "";
			bool result = false;
			text = text + "packet size=4096;workstation id=" + strservers;
			text = text + ";data source=" + strservers;
			text = text + " ;persist security info=False;initial catalog=" + DbName;
			text = text + ";uid=" + users;
			text = text + ";pwd=" + password;
			SqlConnection sqlConnection = new SqlConnection(text);
			try
			{
				sqlConnection.Open();
				sqlConnection.Close();
				sqlConnection.Dispose();
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0000DEA0 File Offset: 0x0000C0A0
		public static string RemoveSpecialCharacters(string str)
		{
			string text = "~`!@#$%^&)([]{}|+-;'\"?><\\";
			string text2 = "";
			for (int i = 0; i <= str.Length - 1; i++)
			{
				string text3 = str.Substring(i, 1);
				if (text.Contains(text3))
				{
					text3 = "";
				}
				text2 += text3;
			}
			return text2;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000DF08 File Offset: 0x0000C108
		public static void InitSubSonic(string SqlConnstr, string ProviderName)
		{
			DataService.Providers = new DataProviderCollection();
			CustomSqlProvider provider = new CustomSqlProvider(SqlConnstr);
			if (DataService.Providers[ProviderName] == null)
			{
				DataService.Providers.Add(provider);
				DataService.Provider = provider;
			}
			else
			{
				DataService.Provider.DefaultConnectionString = SqlConnstr;
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000DF64 File Offset: 0x0000C164
		public static void AddColumnAlltoDataTable(ref DataTable dt, string SelectedValueName, string DisplayValueName, string FirstValueToDisplay)
		{
			if (dt != null)
			{
				DataRow dataRow = dt.NewRow();
				dataRow[SelectedValueName] = -1;
				dataRow[DisplayValueName] = FirstValueToDisplay;
				if (dt.Columns.Contains(DmucDoituongkcb.Columns.SttHthi))
				{
					dataRow[DmucDoituongkcb.Columns.SttHthi] = 0;
				}
				if (dt.Columns.Contains(SysRole.Columns.IParentRole))
				{
					dataRow[SysRole.Columns.IParentRole] = 1;
				}
				if (dt.Columns.Contains(SysRole.Columns.FpSBranchID))
				{
					dataRow[SysRole.Columns.FpSBranchID] = globalVariables.Branch_ID;
				}
				if (dt.Columns.Contains(DmucNhanvien.Columns.MaLoainhanvien))
				{
					dataRow[DmucNhanvien.Columns.MaLoainhanvien] = 1;
				}
				if (dt.Columns.Contains(DmucKhoaphong.Columns.IdKhoaphong))
				{
					dataRow[DmucKhoaphong.Columns.IdKhoaphong] = -1;
				}
				if (dt.Columns.Contains(DmucChung.Columns.TrangThai))
				{
					dataRow[DmucChung.Columns.TrangThai] = 1;
				}
				if (dt.Columns.Contains(DmucKhoaphong.Columns.PhongChucnang))
				{
					dataRow[DmucKhoaphong.Columns.PhongChucnang] = 1;
				}
				if (dt.Columns.Contains(DmucKhoaphong.Columns.KieuKhoaphong))
				{
					dataRow[DmucKhoaphong.Columns.KieuKhoaphong] = 0;
				}
				if (dt.Columns.Contains(DmucKhoaphong.Columns.MaCha))
				{
					dataRow[DmucKhoaphong.Columns.MaCha] = 0;
				}
				if (dt.Columns.Contains(TDmucKho.Columns.MaKho))
				{
					dataRow[TDmucKho.Columns.MaKho] = "";
				}
				if (dt.Columns.Contains(DmucDoituongkcb.Columns.SttHthi))
				{
					dataRow[DmucDoituongkcb.Columns.SttHthi] = 0;
				}
				if (dt.Columns.Contains(DmucDoituongkcb.Columns.PhantramDungtuyen))
				{
					dataRow[DmucDoituongkcb.Columns.PhantramDungtuyen] = 0;
				}
				if (dt.Columns.Contains(DmucDoituongkcb.Columns.IdLoaidoituongKcb))
				{
					dataRow[DmucDoituongkcb.Columns.IdLoaidoituongKcb] = 0;
				}
				dt.Rows.Add(dataRow);
				dt.AcceptChanges();
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
		public static void AddColumnAlltoUserDataTable(ref DataTable dt, string SelectedValueName, string FirstValueToDisplay)
		{
			if (dt != null)
			{
				DataRow dataRow = dt.NewRow();
				dataRow[SelectedValueName] = FirstValueToDisplay;
				if (dt.Columns.Contains(SysRole.Columns.FpSBranchID))
				{
					dataRow[SysRole.Columns.FpSBranchID] = "";
				}
				dt.Rows.Add(dataRow);
				dt.AcceptChanges();
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000E244 File Offset: 0x0000C444
		public static int GetItemsChecked(DataTable dt, string CheckColumnName)
		{
			int num = 0;
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow[CheckColumnName] != DBNull.Value && dataRow[CheckColumnName] != null && Convert.ToInt16(dataRow[CheckColumnName]) == 1)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000E2E8 File Offset: 0x0000C4E8
		public static void SetMsg(Label lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
			Application.DoEvents();
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000E32C File Offset: 0x0000C52C
		public static KcbLuotkham getKcbLuotkhamFromGrid(GridEX grdlist)
		{
			KcbLuotkham result;
			try
			{
				result = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.GetValueFromGridColumn(grdlist, KcbLuotkham.Columns.IdBenhnhan)).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.GetValueFromGridColumn(grdlist, KcbLuotkham.Columns.MaLuotkham)).ExecuteSingle<KcbLuotkham>();
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000E3A0 File Offset: 0x0000C5A0
		public static KcbLuotkham getKcbLuotkham(KcbLuotkham objKcbLuotkham)
		{
			KcbLuotkham result;
			try
			{
				result = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objKcbLuotkham.IdBenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objKcbLuotkham.MaLuotkham).ExecuteSingle<KcbLuotkham>();
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000E410 File Offset: 0x0000C610
		public static KcbLuotkham getKcbLuotkham(long idbenhnhan, string maluotkham)
		{
			KcbLuotkham result;
			try
			{
				result = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(idbenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(maluotkham).ExecuteSingle<KcbLuotkham>();
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000E474 File Offset: 0x0000C674
		public static KcbLuotkham getKcbLuotkham(object idbenhnhan, object maluotkham)
		{
			KcbLuotkham result;
			try
			{
				result = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(idbenhnhan).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(maluotkham).ExecuteSingle<KcbLuotkham>();
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000E4D4 File Offset: 0x0000C6D4
		public static NoitruPhieudieutri getNoitruPhieudieutri(long idbenhnhan, string maluotkham)
		{
			NoitruPhieudieutri result;
			try
			{
				result = new Select().From(NoitruPhieudieutri.Schema).Where(NoitruPhieudieutri.Columns.IdBenhnhan).IsEqualTo(idbenhnhan).And(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(maluotkham).ExecuteSingle<NoitruPhieudieutri>();
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000E538 File Offset: 0x0000C738
		public static KcbLuotkham getKcbLuotkham(string maluotkham)
		{
			KcbLuotkham result;
			try
			{
				result = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(maluotkham).ExecuteSingle<KcbLuotkham>();
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000E588 File Offset: 0x0000C788
		public static void SetColor(Label lblMsg, Color _color)
		{
			lblMsg.ForeColor = _color;
			Application.DoEvents();
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000E59C File Offset: 0x0000C79C
		public static void SetMsg(ToolStripStatusLabel lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
			Application.DoEvents();
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
		public static void SetMsg(UIStatusBarPanel lblMsg, string Message, bool isErr)
		{
			if (isErr)
			{
				lblMsg.FormatStyle.ForeColor = Color.Red;
			}
			else
			{
				lblMsg.FormatStyle.ForeColor = Color.DarkBlue;
			}
			lblMsg.Text = Message;
			Application.DoEvents();
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000E62C File Offset: 0x0000C82C
		public static void SetMsg(UIStatusBarPanel lblMsg, string Message)
		{
			lblMsg.Text = Message;
			Application.DoEvents();
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000E640 File Offset: 0x0000C840
		public static byte Bool2byte(bool obj)
		{
			return obj ? Convert.ToByte(1) : Convert.ToByte(0);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000E664 File Offset: 0x0000C864
		public static bool Byte2Bool(byte obj)
		{
			return obj == 1;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000E67C File Offset: 0x0000C87C
		public static bool Byte2Bool(byte? obj)
		{
			byte? b = obj;
			int? num = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
			return num != null && obj.Value == 1;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000E6CC File Offset: 0x0000C8CC
		public static bool Byte2Bool(object obj)
		{
			return obj != null && Utility.Int32Dbnull(obj, 0) == 1;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000E6F4 File Offset: 0x0000C8F4
		public static byte ByteDbnull(object obj)
		{
			byte result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = 0;
			}
			else
			{
				result = Convert.ToByte(obj);
			}
			return result;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000E72C File Offset: 0x0000C92C
		public static byte ByteDbnull(object obj, object DefaultVal)
		{
			byte result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToByte(DefaultVal);
			}
			else
			{
				result = Convert.ToByte(obj);
			}
			return result;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000E768 File Offset: 0x0000C968
		public static byte isTrue(byte _value, byte truevalue, byte falsevalue)
		{
			byte result;
			if (Utility.ByteDbnull(_value, 0) == 1)
			{
				result = truevalue;
			}
			else
			{
				result = falsevalue;
			}
			return result;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000E79C File Offset: 0x0000C99C
		public static byte isTrue(byte? _value, byte truevalue, byte falsevalue)
		{
			byte result;
			if (Utility.ByteDbnull(_value, 0) == 1)
			{
				result = truevalue;
			}
			else
			{
				result = falsevalue;
			}
			return result;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000E7D0 File Offset: 0x0000C9D0
		public static bool isTrue(byte _value)
		{
			return Utility.ByteDbnull(_value, 0) == 1;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000E7F8 File Offset: 0x0000C9F8
		public static bool isTrue(byte? _value)
		{
			return Utility.ByteDbnull(_value, 0) == 1;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000E820 File Offset: 0x0000CA20
		public static void TryToFilter(DataView dv, string RowFilter)
		{
			try
			{
				dv.RowFilter = RowFilter;
			}
			catch
			{
				dv.RowFilter = "1=1";
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000E85C File Offset: 0x0000CA5C
		public static int GetItemsChecked(DataView dtv, string CheckColumnName)
		{
			int num = 0;
			foreach (object obj in dtv)
			{
				DataRowView dataRowView = (DataRowView)obj;
				if (dataRowView[CheckColumnName] != DBNull.Value && dataRowView[CheckColumnName] != null && Convert.ToInt16(dataRowView[CheckColumnName]) == 1)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000E8FC File Offset: 0x0000CAFC
		public static bool NumbersOnly(char pstrChar, TextBox oTextBox)
		{
			return pstrChar.ToString() != "\b" && (!Utility.IsNumeric(pstrChar) && !Utility.IsNumeric(pstrChar.ToString() + oTextBox.Text));
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000E958 File Offset: 0x0000CB58
		public static DataRow FetchOnebyCondition(DataTable dt, string filterExpression)
		{
			DataRow result;
			try
			{
				DataRow[] array = dt.Select(filterExpression);
				if (array.GetLength(0) > 0)
				{
					result = array[0];
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000E9B0 File Offset: 0x0000CBB0
		private static string GetStaffRowFilter(string StaffType)
		{
			string text = "";
			string[] array = StaffType.Split(new char[]
			{
				','
			});
			for (int i = 0; i <= array.Length - 1; i++)
			{
				if (!Utility.IsNumeric(array[i]))
				{
					return "1=1";
				}
				text = text + " StaffType_ID=" + array[i] + " OR ";
			}
			return text.Substring(0, text.LastIndexOf(" OR "));
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000EA38 File Offset: 0x0000CC38
		public static string GetOnlyGuardians()
		{
			return Utility.GetStaffRowFilter(globalVariables.Guardian);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000EA54 File Offset: 0x0000CC54
		public static string GetOnlyClerks()
		{
			return Utility.GetStaffRowFilter(globalVariables.Clerk);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000EA70 File Offset: 0x0000CC70
		public static string GetOnlyAssistants()
		{
			return Utility.GetStaffRowFilter(globalVariables.Assistant);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000EA8C File Offset: 0x0000CC8C
		public static string GetOnlyReceptionists()
		{
			return Utility.GetStaffRowFilter(globalVariables.Receptionist);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		public static string GetLoaiBenhAn(LoaiBenhAn _loaibenhan)
		{
			string result;
			if (_loaibenhan == LoaiBenhAn.BA_Thuong)
			{
				result = "THU";
			}
			else if (_loaibenhan == LoaiBenhAn.BA_DaiThaoDuong)
			{
				result = "DTD";
			}
			else if (_loaibenhan == LoaiBenhAn.BA_TangHuyetAp)
			{
				result = "THA";
			}
			else if (_loaibenhan == LoaiBenhAn.BA_Basedow)
			{
				result = "BAS";
			}
			else if (_loaibenhan == LoaiBenhAn.BA_Cop)
			{
				result = "COP";
			}
			else if (_loaibenhan == LoaiBenhAn.BA_ViemGanB)
			{
				result = "VGB";
			}
			else if (_loaibenhan == LoaiBenhAn.BA_TaiMuiHong)
			{
				result = "TMH";
			}
			else if (_loaibenhan == LoaiBenhAn.BA_RangHamMat)
			{
				result = "RHM";
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000EB5C File Offset: 0x0000CD5C
		public static string GetOnlyDiagnosticDoctors()
		{
			return Utility.GetStaffRowFilter(globalVariables.DiagnosticDoctor);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000EB78 File Offset: 0x0000CD78
		public static string GetOnlyAssignDoctors()
		{
			return Utility.GetStaffRowFilter(globalVariables.AssignDoctor);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000EB94 File Offset: 0x0000CD94
		public static string GetOnlyAccountants()
		{
			return Utility.GetStaffRowFilter(globalVariables.Accountant);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000EBB0 File Offset: 0x0000CDB0
		public static string GetOnlyDruggists()
		{
			return Utility.GetStaffRowFilter(globalVariables.Druggist);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		public static string GetOnlyDoctors()
		{
			return Utility.GetStaffRowFilter(globalVariables.Doctors);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000EBE8 File Offset: 0x0000CDE8
		public static string GetOnlyStoreKeepers()
		{
			return Utility.GetStaffRowFilter(globalVariables.StoreKeepers);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000EC04 File Offset: 0x0000CE04
		public static DataRow[] FetchAllsbyCondition(DataTable dt, string filterExpression)
		{
			DataRow[] result;
			try
			{
				DataRow[] array = dt.Select(filterExpression);
				if (array.GetLength(0) > 0)
				{
					result = array;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000EC58 File Offset: 0x0000CE58
		public static void FromObjectToDatarow(object obj, ref DataRow dr)
		{
			try
			{
				if (dr != null && obj != null)
				{
					foreach (object obj2 in dr.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj2;
						foreach (PropertyInfo propertyInfo in obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (propertyInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper() || propertyInfo.Name.Replace("_", "").ToUpper() == dataColumn.ColumnName.Replace("_", "").ToUpper())
							{
								try
								{
									dr[dataColumn.ColumnName] = ((propertyInfo.GetValue(obj, null) == null) ? DBNull.Value : propertyInfo.GetValue(obj, null));
								}
								catch
								{
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000EE00 File Offset: 0x0000D000
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataTable Entity)
		{
			try
			{
				if (Entity != null && ObjectInfo != null && Entity.Rows.Count > 0)
				{
					foreach (object obj in Entity.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (Entity.Rows[0][dataColumn.ColumnName] == DBNull.Value || Entity.Rows[0][dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, Entity.Rows[0][dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000EF90 File Offset: 0x0000D190
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataRowView DRV)
		{
			try
			{
				if (DRV != null && ObjectInfo != null)
				{
					foreach (object obj in DRV.DataView.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (DRV[dataColumn.ColumnName] == DBNull.Value || DRV[dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, DRV[dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000F0FC File Offset: 0x0000D2FC
		public static void MapValueFromEntityIntoObjectInfor(object ObjectInfo, DataRow Entity)
		{
			try
			{
				if (Entity != null && ObjectInfo != null)
				{
					foreach (object obj in Entity.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						foreach (FieldInfo fieldInfo in ObjectInfo.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							if (fieldInfo.Name.ToUpper() == dataColumn.ColumnName.ToUpper())
							{
								if (Entity[dataColumn.ColumnName] == DBNull.Value || Entity[dataColumn.ColumnName] == null)
								{
									fieldInfo.SetValue(ObjectInfo, null);
								}
								else
								{
									fieldInfo.SetValue(ObjectInfo, Entity[dataColumn.ColumnName]);
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000F264 File Offset: 0x0000D464
		public static string GetIPAddress()
		{
			string result;
			try
			{
				result = Dns.Resolve(Dns.GetHostName()).AddressList[0].ToString();
			}
			catch (Exception ex)
			{
				result = "127.0.0.1";
			}
			return result;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000F2A8 File Offset: 0x0000D4A8
		public static string GetComputerName()
		{
			return Environment.MachineName;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
		public static string GetAccountName()
		{
			return Environment.UserName;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000F2D8 File Offset: 0x0000D4D8
		public static ActionResult SaveTrace(TraceInfor trace, SqlTransaction Trans)
		{
			ActionResult result;
			if (trace == null)
			{
				result = ActionResult.Success;
			}
			else
			{
				result = new TraceController(trace).Save(Trans);
			}
			return result;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0000F308 File Offset: 0x0000D508
		public static TraceInfor GetTraceObjectFromHeader(DataTable Header)
		{
			TraceInfor traceInfor = new TraceInfor();
			TraceInfor result;
			try
			{
				if (Header.Equals(null))
				{
					result = null;
				}
				else
				{
					traceInfor.pID = Utility.Int32Dbnull(Header.Rows[0]["ID"], 0);
					traceInfor.pBranchID = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["BranchID"]));
					traceInfor.pUserName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["UserName"]));
					traceInfor.pCreatedDate = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["CreatedDate"]));
					traceInfor.pIPAddress = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["IPAddress"]));
					traceInfor.ComputerName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["ComputerName"]));
					traceInfor.AccountName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["AccountName"]));
					traceInfor.DLLName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["DLLName"]));
					traceInfor.pSubSystemName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["SubSystemName"]));
					traceInfor.pFunctionID = (int)Utility.Int16Dbnull(Header.Rows[0]["FunctionID"]);
					traceInfor.FunctionName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["FunctionName"]));
					traceInfor.pTableName = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["TableName"]));
					traceInfor.pDesc = Utility.CorrectStringValue(Utility.sDbnull(Header.Rows[0]["Desc"]));
					traceInfor.pLO = Utility.Int16Dbnull(Header.Rows[0]["LOT"], 0);
					result = traceInfor;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy đối tượng vết từ Header:\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000F58C File Offset: 0x0000D78C
		public static TraceInfor GetTraceObjectFromHeader(DataSet Header)
		{
			TraceInfor traceInfor = new TraceInfor();
			TraceInfor result;
			try
			{
				if (Header.Equals(null) || Header.Tables.Count <= 0 || Header.Tables["Header"].Rows.Count <= 0)
				{
					result = null;
				}
				else
				{
					traceInfor.pID = Utility.Int32Dbnull(Header.Tables["Header"].Rows[0]["ID"], 0);
					traceInfor.pBranchID = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["BranchID"]));
					traceInfor.pUserName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["UserName"]));
					traceInfor.pCreatedDate = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["CreatedDate"]));
					traceInfor.pIPAddress = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["IPAddress"]));
					traceInfor.ComputerName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["ComputerName"]));
					traceInfor.AccountName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["AccountName"]));
					traceInfor.DLLName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["DLLName"]));
					traceInfor.pSubSystemName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["SubSystemName"]));
					traceInfor.pFunctionID = (int)Utility.Int16Dbnull(Header.Tables["Header"].Rows[0]["FunctionID"]);
					traceInfor.FunctionName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["FunctionName"]));
					traceInfor.pTableName = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["TableName"]));
					traceInfor.pDesc = Utility.CorrectStringValue(Utility.sDbnull(Header.Tables["Header"].Rows[0]["Desc"]));
					traceInfor.pLO = Utility.Int16Dbnull(Header.Tables["Header"].Rows[0]["LOT"], 0);
					result = traceInfor;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy đối tượng vết từ Header:\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000F910 File Offset: 0x0000DB10
		public static object DateTimeToNUll(DateTime dt)
		{
			object result;
			if (dt.ToShortDateString() == DateTime.MinValue.ToShortDateString())
			{
				result = null;
			}
			else
			{
				result = dt;
			}
			return result;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000F94C File Offset: 0x0000DB4C
		public static bool IsNumeric(object Value)
		{
			return Information.IsNumeric(Value);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000F964 File Offset: 0x0000DB64
		public static bool NumbersOnly(char newChar, string CurrentString)
		{
			return newChar.ToString() != "\b" && (!Utility.IsNumeric(newChar.ToString()) && !Utility.IsNumeric(newChar.ToString() + CurrentString));
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000F9BC File Offset: 0x0000DBBC
		public static void SetDataSourceForDataGridView(DataGridView varDataGridView, DataTable DataSource, bool AutogeneratedColumns, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					varDataGridView.AutoGenerateColumns = false;
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000FAC0 File Offset: 0x0000DCC0
		public static void SetCurrentCellOfDataGridView(DataGridView grd)
		{
			if (grd.RowCount > 0)
			{
				string firstColumnVisibleOfDataGridView = Utility.GetFirstColumnVisibleOfDataGridView(grd);
				if (firstColumnVisibleOfDataGridView != "")
				{
					grd.CurrentCell = grd[firstColumnVisibleOfDataGridView, 0];
				}
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000FB08 File Offset: 0x0000DD08
		public static string GetFirstColumnVisibleOfDataGridView(DataGridView grd)
		{
			foreach (object obj in grd.Columns)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj;
				if (dataGridViewColumn.Visible)
				{
					return dataGridViewColumn.Name;
				}
			}
			return "";
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000FB8C File Offset: 0x0000DD8C
		public static void SetValue(ref object obj, string EqualValue, string WantedValue)
		{
			if (obj == null || obj == DBNull.Value)
			{
				obj = EqualValue;
			}
			if (obj.ToString() == EqualValue)
			{
				obj = WantedValue;
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0000FBD0 File Offset: 0x0000DDD0
		public static void SetValue(object Compareobj, string EqualValue, ref object ObjectValueChanged, string ChangedValue)
		{
			if (Compareobj == null)
			{
				Compareobj = EqualValue;
			}
			if (Compareobj.ToString() == EqualValue)
			{
				ObjectValueChanged = ChangedValue;
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0000FC08 File Offset: 0x0000DE08
		public static void CopyData(DataTable SourceTable, DataTable DesTable, bool ClearAllRowsBeforeCopy)
		{
			try
			{
				if (SourceTable == null || DesTable == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo bảng nguồn và bảng đích! Một trong 2 bảng này đang có giá trị null.");
				}
				else
				{
					if (ClearAllRowsBeforeCopy)
					{
						DesTable.Rows.Clear();
					}
					foreach (object obj in SourceTable.Rows)
					{
						DataRow row = (DataRow)obj;
						DesTable.ImportRow(row);
					}
					DesTable.AcceptChanges();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0000FCC4 File Offset: 0x0000DEC4
		public static void CopyData(DataRow SourceRow, ref DataRow DesRow)
		{
			try
			{
				if (SourceRow == null || DesRow == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo Datarow nguồn và Datarow đích! Một trong 2 Datarow này đang có giá trị null.");
				}
				foreach (object obj in SourceRow.Table.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (DesRow.Table.Columns.Contains(dataColumn.ColumnName) && DesRow.Table.Columns[dataColumn.ColumnName].GetType().Equals(SourceRow.Table.Columns[dataColumn.ColumnName].GetType()))
					{
						DesRow[dataColumn.ColumnName] = SourceRow[dataColumn.ColumnName];
					}
				}
				DesRow.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		public static DataRow CopyData(DataRow SourceRow, DataTable DesTable)
		{
			DataRow dataRow = DesTable.NewRow();
			DataRow result;
			try
			{
				if (SourceRow == null || dataRow == null)
				{
					Utility.ShowMsg("Bạn chưa khởi tạo Datarow nguồn và Datarow đích! Một trong 2 Datarow này đang có giá trị null.");
					result = null;
				}
				else
				{
					foreach (object obj in SourceRow.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						dataRow[dataColumn.ColumnName] = SourceRow[dataColumn.ColumnName];
					}
					result = dataRow;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000FEB0 File Offset: 0x0000E0B0
		public static DataRow GetDataRow(DataTable SourceTable, string[] fieldName, object[] Value)
		{
			DataRow result;
			try
			{
				foreach (object obj in SourceTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool flag = true;
					for (int i = 0; i <= fieldName.Length - 1; i++)
					{
						flag = (flag && dataRow[fieldName[i]].ToString() == Value[i].ToString());
					}
					if (flag)
					{
						return dataRow;
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000FF84 File Offset: 0x0000E184
		public static DataRow GetDataRow(DataTable SourceTable, string fieldName, object Value)
		{
			DataRow result;
			try
			{
				foreach (object obj in SourceTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow[fieldName].ToString() == Value.ToString())
					{
						return dataRow;
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00010024 File Offset: 0x0000E224
		public static Exception NewException(string ExMsg)
		{
			return new Exception(ExMsg);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001003C File Offset: 0x0000E23C
		public static string GetValue(string OriginVal, bool RevalCanbeNull)
		{
			string result;
			if (RevalCanbeNull && string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = null;
			}
			else
			{
				result = Utility.NotEmptyStrValue(Utility.CorrectStringValue(OriginVal), " ");
			}
			return result;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001007C File Offset: 0x0000E27C
		public static object FromDBNullToNull(object value)
		{
			object result;
			if (value == DBNull.Value)
			{
				result = null;
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000100A4 File Offset: 0x0000E2A4
		public static object FromNullToDBNull(object value)
		{
			object result;
			if (value == null)
			{
				result = DBNull.Value;
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000100CC File Offset: 0x0000E2CC
		public static string ChangeEmptyStringToNull(string OriginVal)
		{
			string result;
			if (string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = null;
			}
			else
			{
				result = OriginVal;
			}
			return result;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000100F8 File Offset: 0x0000E2F8
		public static string NotEmptyStrValue(string OriginVal, string ReplaceVal)
		{
			string result;
			if (string.IsNullOrEmpty(OriginVal.Trim()))
			{
				result = ReplaceVal;
			}
			else
			{
				result = OriginVal;
			}
			return result;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00010124 File Offset: 0x0000E324
		public static string CorrectStringValue(string obj)
		{
			return obj.Replace("'", "''");
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00010148 File Offset: 0x0000E348
		public static bool AcceptQuestion(string msg, string title, bool YesNoOrOKCancel)
		{
			return MessageBox.Show(msg, title, YesNoOrOKCancel ? MessageBoxButtons.YesNo : MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == (YesNoOrOKCancel ? DialogResult.Yes : DialogResult.OK);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00010181 File Offset: 0x0000E381
		public static void ShowMsg(string Message)
		{
			MessageBox.Show(Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00010193 File Offset: 0x0000E393
		public static void ShowMsg(string Message, string Title)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000101A1 File Offset: 0x0000E3A1
		public static void ShowMsg(string Message, string Title, MessageBoxIcon Icon)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, Icon);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000101B0 File Offset: 0x0000E3B0
		public static string getTenNhanvien()
		{
			string result;
			if (globalVariablesPrivate.objNhanvien != null)
			{
				result = globalVariablesPrivate.objNhanvien.TenNhanvien;
			}
			else
			{
				result = globalVariables.UserName;
			}
			return result;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000101E0 File Offset: 0x0000E3E0
		public static string sDbnull(object obj, bool NotAllowedEmptyString)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				if (NotAllowedEmptyString)
				{
					result = " ";
				}
				else
				{
					result = "";
				}
			}
			else
			{
				result = Utility.DoTrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00010230 File Offset: 0x0000E430
		public static string GetPaymentStatus(int PaymentStatus)
		{
			string result = "Chưa thanh toán";
			switch (PaymentStatus)
			{
			case 0:
				result = "Chưa thanh toán";
				break;
			case 1:
				result = "Đã thanh toán";
				break;
			}
			return result;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001026C File Offset: 0x0000E46C
		public static bool CheckLockObject(string maluotkham, string tenchucnang, string machucnang)
		{
			bool result;
			try
			{
				result = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
				result = true;
			}
			return result;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000102A0 File Offset: 0x0000E4A0
		public static void FreeLockObject(string maluotkham)
		{
			try
			{
				SPs.KcbUnLockObject(maluotkham, globalVariables.UserName).Execute();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000102E0 File Offset: 0x0000E4E0
		public static string sDbnull(object obj, object DefaultVal)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = DefaultVal.ToString();
			}
			else
			{
				result = Utility.DoTrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00010320 File Offset: 0x0000E520
		public static string EmptytoDefaultValue(string obj, string DefaultVal)
		{
			string result;
			if (string.IsNullOrEmpty(obj.Trim()))
			{
				result = DefaultVal;
			}
			else
			{
				result = Utility.GetValue(obj, false);
			}
			return result;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00010354 File Offset: 0x0000E554
		public static string FormatDecimal()
		{
			return "{0:#,#.###}";
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001036C File Offset: 0x0000E56C
		public static string FormatDecimal1()
		{
			return "{0:#,#.000}";
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00010384 File Offset: 0x0000E584
		public static string FormatDigit()
		{
			return "{0:#,#}";
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001039C File Offset: 0x0000E59C
		public static string sDbnull(object obj)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = string.Empty;
			}
			else
			{
				result = Utility.DoTrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000103DC File Offset: 0x0000E5DC
		public static double fDbnull(object obj)
		{
			double result;
			if (obj == null || obj == DBNull.Value)
			{
				result = 0.0;
			}
			else
			{
				result = Convert.ToDouble(obj);
			}
			return result;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00010418 File Offset: 0x0000E618
		public static void FocusAndSelectAll(TextBox txt)
		{
			txt.Focus();
			txt.SelectAll();
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001042C File Offset: 0x0000E62C
		public static string GetYYYYMMDDHHMMSS(DateTime dtp)
		{
			return string.Concat(new string[]
			{
				dtp.Year.ToString(),
				dtp.Month.ToString().PadLeft(2, '0'),
				dtp.Day.ToString().PadLeft(2, '0'),
				dtp.Hour.ToString().PadLeft(2, '0'),
				dtp.Minute.ToString().PadLeft(2, '0'),
				dtp.Second.ToString().PadLeft(2, '0')
			});
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000104E0 File Offset: 0x0000E6E0
		public static string GetHHMMSS(DateTime dtp)
		{
			return dtp.Hour.ToString().PadLeft(2, '0') + dtp.Minute.ToString().PadLeft(2, '0') + dtp.Second.ToString().PadLeft(2, '0');
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001053C File Offset: 0x0000E73C
		public static string GetYYMMDDHHMMSS(DateTime dtp)
		{
			return dtp.ToString("yyMMddHHmmss");
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001055C File Offset: 0x0000E75C
		public static string GetFormatDateTime(DateTime dtp, string sFormatDateTime)
		{
			string result = "";
			try
			{
				result = dtp.ToString(sFormatDateTime);
			}
			catch (Exception)
			{
				result = dtp.ToString();
			}
			return result;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000105A8 File Offset: 0x0000E7A8
		public static void CreateHeader(ref DataTable Header, action action, TraceInfor trace)
		{
			try
			{
				if (Header == null)
				{
					Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
				}
				else if (trace != null)
				{
					DataRow dataRow = Header.NewRow();
					dataRow["action"] = action;
					dataRow["ID"] = trace.pID;
					dataRow["BranchID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pBranchID));
					dataRow["UserName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pUserName));
					dataRow["CreatedDate"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pCreatedDate));
					dataRow["IPAddress"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pIPAddress));
					dataRow["ComputerName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.ComputerName));
					dataRow["AccountName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.AccountName));
					dataRow["DLLName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.DLLName));
					dataRow["SubSystemName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pSubSystemName));
					dataRow["FunctionID"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pFunctionID));
					dataRow["FunctionName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.FunctionName));
					dataRow["TableName"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pTableName));
					dataRow["Desc"] = Utility.CorrectStringValue(Utility.sDbnull(trace.pDesc));
					dataRow["LOT"] = Utility.Int32Dbnull(trace.pLO, 0);
					Header.Rows.Add(dataRow);
					Header.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Header từ Trace:\n" + ex.Message);
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000107E4 File Offset: 0x0000E9E4
		public static void CreateHeader(ref DataTable Header, action action, string BranchID, string UserName, string CreatedDate, string IPAddress, string SubSystemName, string FunctionID)
		{
			if (Header == null)
			{
				Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
			}
			else
			{
				Header.Rows.Clear();
				DataRow dataRow = Header.NewRow();
				dataRow["action"] = action;
				dataRow["BranchID"] = BranchID;
				dataRow["UserName"] = UserName;
				dataRow["CreatedDate"] = CreatedDate;
				dataRow["IPAddress"] = IPAddress;
				dataRow["SubSystemName"] = SubSystemName;
				dataRow["FunctionID"] = FunctionID;
				Header.Rows.Add(dataRow);
				Header.AcceptChanges();
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000108A0 File Offset: 0x0000EAA0
		public static void CreateHeader(ref DataTable Header, action action, string BranchID, string UserName, string CreatedDate, string IPAddress, string SubSystemName, string FunctionID, string TableName, string Desc, short LO)
		{
			if (Header == null)
			{
				Utility.ShowMsg("Header chưa được khởi tạo. Đề nghị LTV khai báo Header=new Header() trước khi sử dụng thủ tục này!");
			}
			else
			{
				Header.Rows.Clear();
				DataRow dataRow = Header.NewRow();
				dataRow["action"] = action;
				dataRow["BranchID"] = BranchID;
				dataRow["UserName"] = UserName;
				dataRow["CreatedDate"] = CreatedDate;
				dataRow["IPAddress"] = IPAddress;
				dataRow["SubSystemName"] = SubSystemName;
				dataRow["FunctionID"] = FunctionID;
				dataRow["TableName"] = TableName;
				dataRow["Desc"] = Desc;
				dataRow["LO"] = LO;
				Header.Rows.Add(dataRow);
				Header.AcceptChanges();
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001098C File Offset: 0x0000EB8C
		public static void MergeHeader(ref DataSet Entity, DataTable Header)
		{
			try
			{
				if (Entity.Equals(null))
				{
					Utility.ShowMsg("Bạn phải khởi tạo Entity trước khi thực hiện hàm này");
				}
				else if (Header.Equals(null))
				{
					Utility.ShowMsg("Bạn phải khởi tạo Header trước khi thực hiện hàm này");
				}
				else if (Entity.Tables.Contains(Header.TableName))
				{
					Entity.Tables.Remove(Header.TableName);
					Entity.AcceptChanges();
					Entity.Merge(Header);
					Entity.AcceptChanges();
				}
				else
				{
					Entity.Merge(Header);
					Entity.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi gắn Header vào Entity:\n" + ex.Message);
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00010A64 File Offset: 0x0000EC64
		public static void ResetEntity(ref DataTable Entity)
		{
			if (Entity != null)
			{
				Entity.Rows.Clear();
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00010A8C File Offset: 0x0000EC8C
		public static void ResetEntity(ref DataSet Entity)
		{
			if (Entity != null)
			{
				Entity.Tables.Clear();
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00010AB4 File Offset: 0x0000ECB4
		public static string FormatCurrecy()
		{
			return "{0:#,#.##}";
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00010ACC File Offset: 0x0000ECCC
		public static string FormatCurrecy_zero()
		{
			return "{0:0,0.0}";
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00010AE4 File Offset: 0x0000ECE4
		public static void FormatCurrencyHIS(TextBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				if (Utility.DecimaltoDbnull(txtBox.Text, 0) > 0m)
				{
					txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
				}
				else
				{
					txtBox.Text = string.Format(Utility.FormatCurrecy_zero(), Convert.ToDouble(txtBox.Text));
				}
			}
			if (txtBox.Text != null)
			{
				txtBox.Select(txtBox.Text.Length, 0);
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00010BA4 File Offset: 0x0000EDA4
		public static void FormatCurrencyHISofWindow(TextBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
			}
			if (txtBox.Text != null)
			{
				txtBox.Select(txtBox.Text.Length, 0);
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00010C1C File Offset: 0x0000EE1C
		public static void FormatCurrencyHIS(EditBox txtBox)
		{
			if (Utility.IsNumeric(txtBox.Text))
			{
				if (txtBox.Text != null && txtBox.Text.Trim() != "")
				{
					if (Utility.DecimaltoDbnull(txtBox.Text, 0) > 0m)
					{
						txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
					}
					else
					{
						txtBox.Text = string.Format(Utility.FormatCurrecy_zero(), Convert.ToDouble(txtBox.Text));
					}
				}
				if (txtBox.Text != null)
				{
					txtBox.Select(txtBox.Text.Length, 0);
				}
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00010CF0 File Offset: 0x0000EEF0
		public static void FormatCurrencyHIS(Label lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00010D48 File Offset: 0x0000EF48
		public static void FormatCurrencyHIS(ToolStripStatusLabel lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		public static void FormatCurrencyHIS(ToolStripLabel lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		public static void FormatCurrencyHIS(MaskedEditBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				if (Utility.DecimaltoDbnull(txtBox.Text, 0) > 0m)
				{
					txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
				}
				else
				{
					txtBox.Text = string.Format(Utility.FormatCurrecy_zero(), Convert.ToDouble(txtBox.Text));
				}
			}
			if (txtBox.Text != null)
			{
				txtBox.Select(txtBox.Text.Length, 0);
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00010EB8 File Offset: 0x0000F0B8
		public static action Getaction(DataTable DT)
		{
			action result;
			try
			{
				if (DT.Rows.Count > 0)
				{
					if (DT.Rows[0]["action"].ToString() == "-1" || DT.Rows[0]["action"] == null)
					{
						result = action.Error;
					}
					else
					{
						string text = DT.Rows[0]["action"].ToString();
						if (text != null)
						{
							if (text == "0")
							{
								return action.Insert;
							}
							if (text == "1")
							{
								return action.Update;
							}
							if (text == "2")
							{
								return action.Delete;
							}
							if (text == "3")
							{
								return action.Select;
							}
						}
						result = action.Error;
					}
				}
				else
				{
					result = action.Error;
				}
			}
			catch (Exception ex)
			{
				result = action.Error;
			}
			return result;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00010FB8 File Offset: 0x0000F1B8
		public static string CorrectParameterNameOfSQLServer(string ParameterName)
		{
			string result;
			if (ParameterName.Substring(0, 1) != "@")
			{
				ParameterName = (result = "@" + ParameterName);
			}
			else
			{
				result = ParameterName;
			}
			return result;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00010FF8 File Offset: 0x0000F1F8
		public static string CorrectParameterNameOfOracleServer(string ParameterName)
		{
			string result;
			if (ParameterName.Substring(0, 1) == "@")
			{
				result = ParameterName.Substring(1);
			}
			else
			{
				result = ParameterName;
			}
			return result;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00011030 File Offset: 0x0000F230
		public static void StartMSDTC()
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = "sc.exe";
			processStartInfo.Arguments = "start msdtc";
			processStartInfo.CreateNoWindow = true;
			processStartInfo.UseShellExecute = false;
			try
			{
				Utility.ExecuteProcess(processStartInfo);
			}
			catch (Exception ex)
			{
				Utility.CatchException("Could not start MSDTC\n", ex);
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001109C File Offset: 0x0000F29C
		private static void ExecuteProcess(ProcessStartInfo startInfo)
		{
			using (Process process = new Process())
			{
				process.StartInfo = startInfo;
				process.Start();
				if (!process.WaitForExit(60000))
				{
					Utility.ShowMsg("Quá trình khởi tạo MSDTC không thành công. Các giao dịch của bạn không được theo dõi bởi Transaction và không được đảm bảo tính toàn vẹn dữ liệu");
				}
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00011104 File Offset: 0x0000F304
		public static void DisabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = false;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00011117 File Offset: 0x0000F317
		public static void EnabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = true;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001112A File Offset: 0x0000F32A
		public static void DisabledTextBox(TextBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00011141 File Offset: 0x0000F341
		public static void DisabledTextBox(MaskedEditBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00011158 File Offset: 0x0000F358
		public static void DisabledTextBox(EditBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001116F File Offset: 0x0000F36F
		public static void EnabledTextBox(TextBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00011186 File Offset: 0x0000F386
		public static void EnabledTextBox(MaskedEditBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001119D File Offset: 0x0000F39D
		public static void EnabledTextBox(EditBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000111B4 File Offset: 0x0000F3B4
		public static void DisabledComboBox(ComboBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000111CB File Offset: 0x0000F3CB
		public static void EnabledComboBox(ComboBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000111E2 File Offset: 0x0000F3E2
		public static void EnabledComboBox(UIComboBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000111FC File Offset: 0x0000F3FC
		public static string GetDiscountType(int discountType_ID)
		{
			string result = "Khấu trừ %";
			if (discountType_ID == 1)
			{
				result = "Khấu trừ số lượng";
			}
			if (discountType_ID == 2)
			{
				result = "Khấu trừ tiền";
			}
			return result;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00011238 File Offset: 0x0000F438
		public static short Int16Dbnull(object obj)
		{
			short result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt16(obj);
			}
			return result;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00011270 File Offset: 0x0000F470
		public static long Int64Dbnull(object obj)
		{
			long result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = 0L;
			}
			else
			{
				result = Convert.ToInt64(obj);
			}
			return result;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000112A8 File Offset: 0x0000F4A8
		public static long Int64Dbnull(object obj, object DefaultVal)
		{
			long result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt64(DefaultVal);
			}
			else
			{
				result = Convert.ToInt64(obj);
			}
			return result;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x000112E4 File Offset: 0x0000F4E4
		public static short Int16Dbnull(object obj, object DefaultVal)
		{
			short result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt16(DefaultVal);
			}
			else
			{
				result = Convert.ToInt16(obj);
			}
			return result;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00011320 File Offset: 0x0000F520
		public static int Int32Dbnull(object obj, object DefaultVal)
		{
			int result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt32(DefaultVal);
			}
			else
			{
				result = Convert.ToInt32(obj);
			}
			return result;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001135C File Offset: 0x0000F55C
		public static string ConvertHexStrToUnicode(string hexString)
		{
			int length = hexString.Length;
			byte[] array = new byte[length / 2];
			for (int i = 0; i < length; i += 2)
			{
				array[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
			}
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000113B4 File Offset: 0x0000F5B4
		public static object null2DBNull(object obj, object reval)
		{
			object result;
			if (obj == null)
			{
				result = reval;
			}
			else
			{
				result = obj;
			}
			return result;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x000113D8 File Offset: 0x0000F5D8
		public static string GetDefaultPrinter()
		{
			string empty;
			try
			{
				PrinterSettings printerSettings = new PrinterSettings();
				foreach (object obj in PrinterSettings.InstalledPrinters)
				{
					string text = (string)obj;
					printerSettings.PrinterName = text;
					if (printerSettings.IsDefaultPrinter)
					{
						return text;
					}
				}
				empty = string.Empty;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Bạn cần kiểm tra services PrintSpooler.ex và đặt service ở chế độ tự động(Automatic)\nNội dung lỗi:\n", ex);
				empty = string.Empty;
			}
			return empty;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00011490 File Offset: 0x0000F690
		public static void autoStartWServices(List<string> lstWServiceNames)
		{
			try
			{
				ServiceController[] services = ServiceController.GetServices();
				foreach (ServiceController serviceController in services)
				{
					if (lstWServiceNames.Contains(serviceController.ServiceName) && (serviceController.Status == ServiceControllerStatus.Stopped || serviceController.Status == ServiceControllerStatus.Paused))
					{
						try
						{
							serviceController.Start();
							break;
						}
						catch
						{
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00011528 File Offset: 0x0000F728
		public static int Int32Dbnull(object obj)
		{
			int result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt32("0");
			}
			else
			{
				result = Convert.ToInt32(obj);
			}
			return result;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00011568 File Offset: 0x0000F768
		public static decimal DecimaltoDbnull(object obj)
		{
			decimal result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToDecimal("0");
			}
			else
			{
				result = Convert.ToDecimal(obj);
			}
			return result;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000115A8 File Offset: 0x0000F7A8
		public static double DoubletoDbnull(object obj)
		{
			double result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToDouble("0");
			}
			else
			{
				result = Convert.ToDouble(obj);
			}
			return result;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000115E8 File Offset: 0x0000F7E8
		public static double DoubletoDbnull(object obj, object DefaultVal)
		{
			double result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToDouble(DefaultVal);
			}
			else
			{
				result = Convert.ToDouble(obj);
			}
			return result;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00011624 File Offset: 0x0000F824
		public static decimal DecimaltoDbnull(object obj, object DefaultVal)
		{
			decimal result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToDecimal(DefaultVal);
			}
			else
			{
				result = Convert.ToDecimal(obj);
			}
			return result;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00011660 File Offset: 0x0000F860
		public static int GetMinute(DateTime _time)
		{
			return _time.Hour * 60 + _time.Minute;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00011684 File Offset: 0x0000F884
		public static string sGetCurrentDay()
		{
			return string.Concat(new object[]
			{
				"Ngày ",
				Strings.Right("0" + DateTime.Now.Day, 2),
				" tháng ",
				Strings.Right("0" + DateTime.Now.Month, 2),
				" năm ",
				DateTime.Now.Year
			});
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001171A File Offset: 0x0000F91A
		public static void SetValueForGridColumn(DataGridView grdList, string ColumnName, int RowIndex, object objValue)
		{
			grdList[ColumnName, RowIndex].Value = objValue;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001172C File Offset: 0x0000F92C
		public static string GetValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return Utility.sDbnull(grdList[ColumnName, RowIndex].Value);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00011750 File Offset: 0x0000F950
		public static string GetValueFromGridColumn(GridEX grdList, string ColumnName)
		{
			string result;
			try
			{
				result = Utility.sDbnull(grdList.CurrentRow.Cells[ColumnName].Value);
			}
			catch (Exception)
			{
				result = "null";
			}
			return result;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001179C File Offset: 0x0000F99C
		public static string GetValueFromGridColumn(GridEX grdList, string ColumnName, string defaultVal)
		{
			string result;
			try
			{
				result = Utility.sDbnull(grdList.CurrentRow.Cells[ColumnName].Value, defaultVal);
			}
			catch (Exception)
			{
				result = defaultVal;
			}
			return result;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000117E4 File Offset: 0x0000F9E4
		public static string GetValueFromGridColumn(GridEXRow row, string ColumnName, string defaultVal)
		{
			string result;
			try
			{
				result = Utility.sDbnull(row.Cells[ColumnName].Value, defaultVal);
			}
			catch (Exception)
			{
				result = defaultVal;
			}
			return result;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00011828 File Offset: 0x0000FA28
		public static string GetValueFromGridColumn(GridEXRow row, string ColumnName)
		{
			string result;
			try
			{
				result = Utility.sDbnull(row.Cells[ColumnName].Value);
			}
			catch (Exception)
			{
				result = "null";
			}
			return result;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001186C File Offset: 0x0000FA6C
		public static List<string> GetVisibleColumns(GridEX grdList)
		{
			List<string> result;
			try
			{
				List<string> list = new List<string>();
				foreach (object obj in grdList.RootTable.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.Visible)
					{
						list.Add(gridEXColumn.DataMember);
					}
				}
				result = list;
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00011914 File Offset: 0x0000FB14
		public static void ShowColumns(GridEX grdList, List<string> LstColumns)
		{
			try
			{
				if (LstColumns != null && LstColumns.Count > 0)
				{
					grdList.SuspendLayout();
					foreach (object obj in grdList.RootTable.Columns)
					{
						GridEXColumn gridEXColumn = (GridEXColumn)obj;
						gridEXColumn.Visible = false;
						if (LstColumns.Contains(gridEXColumn.DataMember))
						{
							gridEXColumn.Visible = true;
						}
					}
					grdList.ResumeLayout();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000119DC File Offset: 0x0000FBDC
		public static object GetObjectValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return grdList[ColumnName, RowIndex].Value;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000119FC File Offset: 0x0000FBFC
		public static int GetSelectedIndex(ComboBox cbo, string Value)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue != null && cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00011A78 File Offset: 0x0000FC78
		public static int GetSelectedIndex(ComboBox cbo, string Value, int defaultval)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue != null && cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = defaultval;
			}
			return result;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00011AF4 File Offset: 0x0000FCF4
		public static int GetSelectedIndex(UIComboBox cbo, string Value)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00011B64 File Offset: 0x0000FD64
		public static int GetSelectedIndex(ComboBox cbo, string Value, bool SourceAsDataView)
		{
			int result;
			if (!SourceAsDataView)
			{
				result = Utility.GetSelectedIndex(cbo, Value);
			}
			else if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					cbo.SelectedIndex = i;
					if (cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00011BE4 File Offset: 0x0000FDE4
		public static int GetSelectedIndex(ComboBox cbo, string Value, char Seperator, int idx)
		{
			int result;
			if (Value == "-1")
			{
				result = -1;
			}
			else if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else
			{
				for (int i = 0; i <= cbo.Items.Count - 1; i++)
				{
					if (cbo.Items[i].ToString().Split(new char[]
					{
						Seperator
					})[idx].ToUpper() == Value.ToUpper())
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00011C83 File Offset: 0x0000FE83
		public static void CreateMessage(Label obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00011C98 File Offset: 0x0000FE98
		public static void GotoNewRow(DataGridView grdList, string ColumnName, string Value)
		{
			for (int i = 0; i <= grdList.RowCount - 1; i++)
			{
				if (Utility.sDbnull(grdList[ColumnName, i].Value).Trim() == Value.Trim())
				{
					foreach (object obj in grdList.Columns)
					{
						DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj;
						if (dataGridViewColumn.Visible)
						{
							grdList.CurrentCell = grdList[dataGridViewColumn.Name, i];
							break;
						}
					}
					break;
				}
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00011DF0 File Offset: 0x0000FFF0
		public static void GotoNewRowJanus(GridEX grdList, string ColumnName, string value)
		{
			try
			{
				GridEXRow gridEXRow = (from row in grdList.GetDataRows()
				let loz2 = row.Cells[ColumnName].Value
				where loz2 != null && loz2.ToString().Equals(value)
				select row).FirstOrDefault<GridEXRow>();
				if (gridEXRow != null)
				{
					grdList.MoveTo(gridEXRow);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00011EA8 File Offset: 0x000100A8
		public static bool CompareDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Parse(pv_sDate2, new CultureInfo("vi-VN")) >= DateTime.Parse(pv_sDate1, new CultureInfo("vi-VN"));
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00011EF0 File Offset: 0x000100F0
		public static bool CompareToDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Compare(Convert.ToDateTime(pv_sDate1), Convert.ToDateTime(pv_sDate2)) > 0;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00011F1C File Offset: 0x0001011C
		public static bool isValidNumber(int fromNum, int toNum)
		{
			return toNum >= fromNum;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00011F38 File Offset: 0x00010138
		public static bool isValidDate(DateTime fromDate, DateTime toDate)
		{
			return Utility.Int32Dbnull(Utility.GetYYMMDD(toDate)) >= Utility.Int32Dbnull(Utility.GetYYMMDD(fromDate));
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00011F68 File Offset: 0x00010168
		public static bool CompareEqualToDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Compare(Convert.ToDateTime(pv_sDate1), Convert.ToDateTime(pv_sDate2)) >= 0;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00011F94 File Offset: 0x00010194
		public static bool CompareDateUsingDateTimePicker(string pv_sDate1, string pv_sDate2)
		{
			DateTimePicker dateTimePicker = new DateTimePicker();
			DateTimePicker dateTimePicker2 = new DateTimePicker();
			bool result;
			try
			{
				dateTimePicker.Text = pv_sDate1;
				dateTimePicker2.Text = pv_sDate2;
				if (dateTimePicker.Value > dateTimePicker2.Value)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00011FFC File Offset: 0x000101FC
		public static string ToShortDateString(DateTime _Date)
		{
			if (_Date.ToString().Contains("AM"))
			{
			}
			return string.Concat(new string[]
			{
				Strings.Right("0" + _Date.Day.ToString(), 2),
				"/",
				Strings.Right("0" + _Date.Month.ToString(), 2),
				"/",
				_Date.Year.ToString(),
				" ",
				_Date.ToLongTimeString()
			});
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000120CC File Offset: 0x000102CC
		public static DateTime ConvertDate(string pv_sDate)
		{
			return DateTime.ParseExact(pv_sDate, "dd/MM/yyyy", new CultureInfo("vi-VN", false));
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000120F4 File Offset: 0x000102F4
		public static void WaitNow(Form _me)
		{
			_me.Cursor = Cursors.WaitCursor;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00012103 File Offset: 0x00010303
		public static void DefaultNow(Form _me)
		{
			_me.Cursor = Cursors.Default;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00012114 File Offset: 0x00010314
		public static string GetYYYYMMDD(DateTime tDate)
		{
			return tDate.Year.ToString() + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00012178 File Offset: 0x00010378
		public static string GetYYYYMM(DateTime tDate)
		{
			return tDate.Year.ToString() + Strings.Right("0" + tDate.Month.ToString(), 2);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000121C0 File Offset: 0x000103C0
		public static string GetYYYYMMDD(DateTime? tDate, DateTime defaultVal)
		{
			string result;
			if (tDate.Equals(null) || tDate.Equals(DBNull.Value))
			{
				result = defaultVal.Year.ToString() + Strings.Right("0" + defaultVal.Month.ToString(), 2) + Strings.Right("0" + defaultVal.Day.ToString(), 2);
			}
			else
			{
				result = tDate.Value.Year.ToString() + Strings.Right("0" + tDate.Value.Month.ToString(), 2) + Strings.Right("0" + tDate.Value.Day.ToString(), 2);
			}
			return result;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000122C0 File Offset: 0x000104C0
		public static string GetYYYYMMDD(string sDate)
		{
			string[] array = sDate.Split(new char[]
			{
				'/'
			});
			return array[2] + Strings.Right("0" + array[1], 2) + Strings.Right("0" + array[2], 2);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00012314 File Offset: 0x00010514
		public static DateTime FromYYYYMMDD2Datetime(string YYYYMMDD)
		{
			return new DateTime(Utility.Int32Dbnull(YYYYMMDD.Substring(0, 4), 1900), Utility.Int32Dbnull(YYYYMMDD.Substring(4, 2), 1), Utility.Int32Dbnull(YYYYMMDD.Substring(6, 2), 1));
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00012368 File Offset: 0x00010568
		public static bool isNullValue(object obj)
		{
			return obj.Equals(DBNull.Value);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00012388 File Offset: 0x00010588
		public static string FormatNumberToString(int iNumber, string Format)
		{
			return Strings.Right(Format + iNumber.ToString(), Format.Length);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000123B4 File Offset: 0x000105B4
		public static void focusCell(GridEX grdList, string ColName)
		{
			try
			{
				grdList.Focus();
				grdList.MoveFirst();
				GridEXColumn gridEXColumn = grdList.RootTable.Columns[ColName];
				grdList.Col = gridEXColumn.Position;
			}
			catch
			{
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001240C File Offset: 0x0001060C
		public static void Showhelps(string modulename, string sformName)
		{
			try
			{
				SysFunction sysFunction = new Select().From(SysFunction.Schema).Where(SysFunction.Columns.SDLLname).IsEqualTo(modulename).And(SysFunction.Columns.SFormName).IsEqualTo(sformName).ExecuteSingle<SysFunction>();
				if (sysFunction != null)
				{
					Utility.ShowMsg(sysFunction.SDesc.Replace("|", "\\n"));
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00012490 File Offset: 0x00010690
		public static string AutoFullPatientCode(string _value)
		{
			string result;
			if (Utility.DoTrim(_value).Length == 0)
			{
				result = _value;
			}
			else if (!Utility.IsNumeric(_value))
			{
				Utility.ShowMsg("Mã lượt khám phải là chữ số");
				result = _value;
			}
			else if (Utility.DoTrim(_value).Length <= 6)
			{
				result = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(_value, 0), "000000");
			}
			else
			{
				result = _value;
			}
			return result;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00012510 File Offset: 0x00010710
		public static string GetYYMMDD(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2) + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001257C File Offset: 0x0001077C
		public static string GetYY(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000125A4 File Offset: 0x000107A4
		public static string GetHHMM(DateTime tDate)
		{
			return Strings.Right("0" + tDate.Hour.ToString(), 2) + ":" + Strings.Right("0" + tDate.Minute.ToString(), 2);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00012600 File Offset: 0x00010800
		public static string CapitalizeWords(string value)
		{
			string result;
			if (globalVariables.CHARACTERCASING == 1)
			{
				result = value;
			}
			else if (value == null)
			{
				result = "";
			}
			else if (value.Length == 0)
			{
				result = value;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(value);
				stringBuilder[0] = char.ToUpper(stringBuilder[0]);
				for (int i = 1; i < stringBuilder.Length; i++)
				{
					if (char.IsWhiteSpace(stringBuilder[i - 1]))
					{
						stringBuilder[i] = char.ToUpper(stringBuilder[i]);
					}
					else
					{
						stringBuilder[i] = char.ToLower(stringBuilder[i]);
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000126CC File Offset: 0x000108CC
		public static byte[] bytGetImage(string pv_sImgPath)
		{
			byte[] result;
			try
			{
				if (File.Exists(pv_sImgPath))
				{
					FileStream fileStream = new FileStream(pv_sImgPath, FileMode.Open);
					BinaryReader binaryReader = new BinaryReader(fileStream);
					byte[] array = binaryReader.ReadBytes((int)fileStream.Length);
					fileStream.Flush();
					fileStream.Close();
					result = array;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00012740 File Offset: 0x00010940
		private static void objGetCurrentDataGridView(Control objMain, string pv_sName)
		{
			foreach (object obj in objMain.Controls)
			{
				Control control = (Control)obj;
				if (control.Name == pv_sName)
				{
					globalVariables.CurrDtGridView = (DataGridView)control;
				}
				else
				{
					Utility.objGetCurrentDataGridView(control, pv_sName);
				}
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000127CC File Offset: 0x000109CC
		public static void ResetProgressBar(ProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000127F7 File Offset: 0x000109F7
		public static void ResetProgressBarJanus(UIProgressBar prgb, int Max, bool visi)
		{
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001281C File Offset: 0x00010A1C
		public static void UpdateOrderInDataTable(ref DataTable dataTable, string ColumnName)
		{
			int num = 1;
			if (!dataTable.Columns.Contains(ColumnName))
			{
				dataTable.Columns.Add(ColumnName, typeof(int));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[ColumnName] = num;
				num++;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000128C4 File Offset: 0x00010AC4
		public static void UpdateOrderInDataTable(ref DataTable dataTable)
		{
			int num = 1;
			if (!dataTable.Columns.Contains("STT"))
			{
				dataTable.Columns.Add("STT", typeof(int));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["STT"] = num;
				num++;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00012978 File Offset: 0x00010B78
		public static void ResetProgressBarHavePercent(ProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			int num = (int)((double)prgb.Value / (double)prgb.Maximum * 100.0);
			prgb.CreateGraphics().DrawString("Đang cập nhập :" + num.ToString() + "%", new Font("Arial", 8.25f, FontStyle.Regular), Brushes.Black, new PointF((float)(prgb.Width / 2 - 10), (float)(prgb.Height / 2 - 7)));
			prgb.Value = 0;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00012A1C File Offset: 0x00010C1C
		public static void ResetToolTipProgressBar(ToolStripProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00012A48 File Offset: 0x00010C48
		public static string TranslateSex(string Sex)
		{
			string result;
			if (Sex.ToUpper() == "M")
			{
				result = "Nam";
			}
			else
			{
				result = "Nữ";
			}
			return result;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00012A80 File Offset: 0x00010C80
		public static string TranslateSex(int PatientSex)
		{
			string result;
			if (PatientSex.ToString().ToUpper() == "0")
			{
				result = "Nam";
			}
			else
			{
				result = "Nữ";
			}
			return result;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00012AC0 File Offset: 0x00010CC0
		public static int intGetCoboVal(ComboBox cbo)
		{
			int result;
			if (cbo.Items.Count <= 0)
			{
				result = -1;
			}
			else if (cbo.Text.Trim().ToUpper() == "Tất cả".ToUpper())
			{
				result = -1;
			}
			else
			{
				result = Utility.Int32Dbnull(cbo.Text.Split(new char[]
				{
					'-'
				})[0]);
			}
			return result;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00012B34 File Offset: 0x00010D34
		public static void SetField(Type t, string FieldName, object FieldValue)
		{
			try
			{
				t.InvokeMember(FieldName.Trim(), BindingFlags.SetField, null, t, new object[]
				{
					FieldValue
				});
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00012B7C File Offset: 0x00010D7C
		public static string FromArrayListToString(ArrayList ArrDelegateUser)
		{
			string text = "";
			for (int i = 0; i <= ArrDelegateUser.Count - 1; i++)
			{
				text = text + ArrDelegateUser[i].ToString() + ",";
			}
			if (text != "")
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00012BEC File Offset: 0x00010DEC
		public static void ShowMsgBox(string MsgCode)
		{
			if (!File.Exists(Application.StartupPath + "\\HISLinkMessage.XML"))
			{
				Utility.ShowMsg("Chưa tồn tại file HISLinkMessage.XML để hiển thị các thông báo trong hệ thống. Đề nghị liên hệ với Admin để có file này!");
			}
			else
			{
				DataSet dataSet = new DataSet();
				dataSet.ReadXml(Application.StartupPath + "\\HISLinkMessage.XML");
				if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
				{
					Utility.ShowMsg("Nội dung Message chưa có gì. Đề nghị liên hệ với Admin để có file HISLinkMessage.XML");
				}
				else
				{
					DataRow[] array = dataSet.Tables[0].Select("Msg_Code='" + MsgCode + "'");
					if (array.GetLength(0) <= 0)
					{
						Utility.ShowMsg("Không tồn tại Message có mã: " + MsgCode.ToString() + "\n.Đề nghị bạn xem lại");
					}
					else
					{
						string text = Utility.sDbnull(array[0]["VnMsg_Content"], "Không có nội dung Message. Liên hệ với Admin");
						string text2 = Utility.sDbnull(array[0]["EnMsg_Content"], "There is no Message contents. Plz contact with your Admin");
						string msgType = Utility.sDbnull(array[0]["Msg_Type"], "Infor");
						string title = Utility.sDbnull(array[0]["VnMsg_Title"], "");
						string title2 = Utility.sDbnull(array[0]["EnMsg_Title"], "");
						string displayLanguage = globalVariables.DisplayLanguage;
						if (displayLanguage != null)
						{
							if (displayLanguage == "VN")
							{
								MessageBox.Show(text, Utility.GetTitle(msgType, title), Utility.GetMsgButton(msgType), Utility.GetMsgIcon(msgType));
								return;
							}
							if (displayLanguage == "EN")
							{
								MessageBox.Show(text2, Utility.GetTitle(msgType, title2), Utility.GetMsgButton(msgType), Utility.GetMsgIcon(msgType));
								return;
							}
						}
						Utility.ShowMsg("Không xác định được loại ngôn ngữ hiển thị trên giao diện của bạn. Đề nghị liên hệ với đơn vị cung cấp phần mềm để được giải đáp");
					}
				}
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00012DCC File Offset: 0x00010FCC
		public static bool AcceptQuestion(string MsgCode)
		{
			bool result;
			if (!File.Exists(Application.StartupPath + "\\HISLinkMessage.XML"))
			{
				Utility.ShowMsg("Chưa tồn tại file HISLinkMessage.XML để hiển thị các thông báo trong hệ thống. Đề nghị liên hệ với Admin để có file này!");
				result = false;
			}
			else
			{
				DataSet dataSet = new DataSet();
				dataSet.ReadXml(Application.StartupPath + "\\HISLinkMessage.XML");
				if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
				{
					Utility.ShowMsg("Nội dung Message chưa có gì. Đề nghị liên hệ với Admin để có file Message.XML");
					result = false;
				}
				else
				{
					DataRow[] array = dataSet.Tables[0].Select("Msg_Code='" + MsgCode + "'");
					if (array.GetLength(0) <= 0)
					{
						Utility.ShowMsg("Không tồn tại Message có mã: " + MsgCode.ToString() + "\n.Đề nghị bạn xem lại");
						result = false;
					}
					else
					{
						string text = Utility.sDbnull(array[0]["VnMsg_Content"], "Không có nội dung Message. Liên hệ với Admin");
						string text2 = Utility.sDbnull(array[0]["EnMsg_Content"], "There is no Message contents. Plz contact with Admin");
						string msgType = Utility.sDbnull(array[0]["Msg_Type"], "Infor");
						string title = Utility.sDbnull(array[0]["VnMsg_Title"], "");
						string title2 = Utility.sDbnull(array[0]["EnMsg_Title"], "");
						string displayLanguage = globalVariables.DisplayLanguage;
						if (displayLanguage != null)
						{
							if (displayLanguage == "VN")
							{
								DialogResult dialogResult = MessageBox.Show(text, Utility.GetTitle(msgType, title), Utility.GetMsgButton(msgType), Utility.GetMsgIcon(msgType));
								return dialogResult == DialogResult.OK || dialogResult == DialogResult.Yes;
							}
							if (displayLanguage == "EN")
							{
								DialogResult dialogResult = MessageBox.Show(text2, Utility.GetTitle(msgType, title2), Utility.GetMsgButton(msgType), Utility.GetMsgIcon(msgType));
								return dialogResult == DialogResult.OK || dialogResult == DialogResult.Yes;
							}
						}
						Utility.ShowMsg("Không xác định được loại ngôn ngữ hiển thị trên giao diện của bạn. ");
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00012FE0 File Offset: 0x000111E0
		private static string GetTitle(string MsgType, string Title)
		{
			string result;
			if (Title.Trim() != "")
			{
				result = Title;
			}
			else
			{
				string text = globalVariables.DisplayLanguage;
				if (text != null)
				{
					if (text == "VN")
					{
						text = MsgType.ToUpper();
						if (text != null)
						{
							if (text == "INFOR")
							{
								return "Thông báo";
							}
							if (text == "WARN")
							{
								return "Cảnh báo";
							}
							if (text == "YESN")
							{
								return "Xác nhận";
							}
							if (text == "OKC")
							{
								return "Xác nhận";
							}
						}
						return "Thông báo";
					}
					if (text == "EN")
					{
						text = MsgType.ToUpper();
						if (text != null)
						{
							if (text == "INFOR")
							{
								return "Information";
							}
							if (text == "WARN")
							{
								return "Warning";
							}
							if (text == "YESN")
							{
								return "Confirm";
							}
							if (text == "OKC")
							{
								return "Confirm";
							}
						}
						return "Information";
					}
				}
				result = "";
			}
			return result;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001311C File Offset: 0x0001131C
		private static MessageBoxIcon GetMsgIcon(string MsgType)
		{
			string text = MsgType.ToUpper();
			if (text != null)
			{
				if (text == "ERR")
				{
					return MessageBoxIcon.Hand;
				}
				if (text == "INFOR")
				{
					return MessageBoxIcon.Asterisk;
				}
				if (text == "WARN")
				{
					return MessageBoxIcon.Exclamation;
				}
				if (text == "YESN")
				{
					return MessageBoxIcon.Question;
				}
				if (text == "OKC")
				{
					return MessageBoxIcon.Question;
				}
			}
			return MessageBoxIcon.Asterisk;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00013198 File Offset: 0x00011398
		private static MessageBoxButtons GetMsgButton(string MsgType)
		{
			string text = MsgType.ToUpper();
			if (text != null)
			{
				if (text == "ERR")
				{
					return MessageBoxButtons.OK;
				}
				if (text == "INFOR")
				{
					return MessageBoxButtons.OK;
				}
				if (text == "WARN")
				{
					return MessageBoxButtons.OK;
				}
				if (text == "YESN")
				{
					return MessageBoxButtons.YesNo;
				}
				if (text == "OKC")
				{
					return MessageBoxButtons.OKCancel;
				}
			}
			return MessageBoxButtons.OK;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0001320C File Offset: 0x0001140C
		private static DialogResult GetMsgDialogResult(string MsgType)
		{
			string text = MsgType.ToUpper();
			if (text != null)
			{
				if (text == "YESN")
				{
					return DialogResult.Yes;
				}
				if (text == "OKC")
				{
					return DialogResult.OK;
				}
			}
			return DialogResult.OK;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00013250 File Offset: 0x00011450
		public static string sGetConditionFromDelegate(string sDelegateUser)
		{
			string text = "";
			string[] array = sDelegateUser.Split(new char[]
			{
				','
			});
			for (int i = 0; i <= array.Length - 1; i++)
			{
				text = text + " upper(CreatedBy)=N'" + array[i].ToString().ToUpper() + "' OR ";
			}
			if (text != "")
			{
				text = text.Substring(0, text.LastIndexOf("OR "));
				text = " AND ( " + text + " ) ";
			}
			return text;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000132F4 File Offset: 0x000114F4
		public static string sGetConditionFromDelegate(ArrayList ArrDelegateUser)
		{
			string text = "";
			for (int i = 0; i <= ArrDelegateUser.Count - 1; i++)
			{
				text = text + " upper(CreatedBy)=N'" + ArrDelegateUser[i].ToString().ToUpper() + "' OR ";
			}
			if (text != "")
			{
				text = text.Substring(0, text.LastIndexOf("OR "));
				text = " AND ( " + text + " ) ";
			}
			return text;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00013384 File Offset: 0x00011584
		public static ArrayList FromStringToArrayList(string DelegateUser)
		{
			ArrayList arrayList = new ArrayList();
			string[] array = DelegateUser.Split(new char[]
			{
				','
			});
			for (int i = 0; i <= array.Length - 1; i++)
			{
				arrayList.Add(array[i].ToString());
			}
			return arrayList;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000133E0 File Offset: 0x000115E0
		public static string sGetDelegateUser(DataTable dtDelegate)
		{
			string text = "";
			foreach (object obj in dtDelegate.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text = text + dataRow["MainUser"].ToString() + ",";
			}
			if (text != "")
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00013494 File Offset: 0x00011694
		public static string sGetName(string pv_sTableName, string FieldToTake, string pv_sFieldName, int pv_ID)
		{
			string result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new object[]
				{
					"SELECT ",
					FieldToTake,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sFieldName,
					"=",
					pv_ID
				}), globalVariables.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = Utility.sDbnull(dataTable.Rows[0][FieldToTake]);
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00013560 File Offset: 0x00011760
		public static string GetHosStatus(byte HosStatus)
		{
			string result = "Ngoại trú";
			if (Convert.ToInt32(HosStatus) == 2)
			{
				result = "Chờ ra viện";
			}
			if (Convert.ToInt32(HosStatus) == 3)
			{
				result = "Đã xuất viện";
			}
			if (Convert.ToInt32(HosStatus) == 0)
			{
				result = "Ngoại trú";
			}
			if (Convert.ToInt32(HosStatus) == 1)
			{
				result = "Nội trú";
			}
			return result;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000135D4 File Offset: 0x000117D4
		public static DateTime getSysDate()
		{
			DateTime result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT GETDATE()", globalVariables.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				result = Convert.ToDateTime(dataTable.Rows[0][0]);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy thời gian của hệ thống");
				result = DateTime.Now;
			}
			return result;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00013644 File Offset: 0x00011844
		public static void CreateMessage(ToolStripStatusLabel obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00013658 File Offset: 0x00011858
		public static string sGetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT ",
					pv_sFieldName,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sCondition
				}), globalVariables.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = Utility.sDbnull(dataTable.Rows[0][0]);
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00013710 File Offset: 0x00011910
		public static DataRow drGetDatarow(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			DataRow result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT ",
					pv_sFieldName,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sCondition
				}), globalVariables.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Rows[0];
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000137B8 File Offset: 0x000119B8
		public static void FillComboBox(DataSet pv_ds, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00013834 File Offset: 0x00011A34
		public static void FillComboBox(DataSet pv_ds, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = "SNAME";
				pv_oCboBox.ValueMember = "ID";
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x000138B8 File Offset: 0x00011AB8
		public static void FillComboBoxNoUsingValueMember(DataSet pv_ds, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				foreach (object obj in pv_ds.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow["ID"] + "-" + dataRow["sName"]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00013994 File Offset: 0x00011B94
		public static void FillComboBoxNoUsingValueMember(DataSet pv_ds, ComboBox pv_oCboBox, string FirstItem)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				pv_oCboBox.Items.Add(FirstItem);
				foreach (object obj in pv_ds.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow["ID"] + "-" + dataRow["sName"]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00013A7C File Offset: 0x00011C7C
		public static void FillComboBoxHavingOrderData(DataSet pv_ds, ComboBox pv_oCboBox, string sDisplaymember, string sValueMember, string OrderExpression)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_ds.Tables[0].DefaultView.Sort = OrderExpression;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00013B1C File Offset: 0x00011D1C
		public static void FillComboBox(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = dataTable.DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00013BBC File Offset: 0x00011DBC
		public static void FillComboBoxNoUsingValueMember(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox, string FirstItem)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.Items.Add(FirstItem);
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow[sValueMember] + "-" + dataRow[sDisplaymember]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00013CC0 File Offset: 0x00011EC0
		public static void FillComboBoxNoUsingValueMember(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow[sValueMember] + "-" + dataRow[sDisplaymember]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00013DB8 File Offset: 0x00011FB8
		public static void FillComboBox(string pv_sTableName, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName + " ORDER BY intSTT ASC", globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = dataTable.DefaultView;
				pv_oCboBox.DisplayMember = "SNAME";
				pv_oCboBox.ValueMember = "ID";
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00013E64 File Offset: 0x00012064
		public static int getNextMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.SqlConn);
			int result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = (Information.IsDBNull(dataTable.Rows[0][0]) ? 1 : Utility.Int32Dbnull(dataTable.Rows[0][0])) + 1;
				}
				else
				{
					result = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00013F18 File Offset: 0x00012118
		public static int getNextMaxID(string pv_sFieldName, string pv_sTableName, short Val)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new object[]
			{
				"SELECT MAX(",
				pv_sFieldName,
				") FROM ",
				pv_sTableName,
				" where Parent_ID=",
				Val
			}), globalVariables.SqlConn);
			int result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = (Information.IsDBNull(dataTable.Rows[0][0]) ? 1 : Utility.Int32Dbnull(dataTable.Rows[0][0])) + 1;
				}
				else
				{
					result = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00013FF8 File Offset: 0x000121F8
		public static int getCurrentMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.SqlConn);
			int result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = (Information.IsDBNull(dataTable.Rows[0][0]) ? 1 : Utility.Int32Dbnull(dataTable.Rows[0][0]));
				}
				else
				{
					result = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000140AC File Offset: 0x000122AC
		public static double dblgetExchangeRate(int pv_MoneyID, string pv_sMoneyName)
		{
			SqlDataAdapter sqlDataAdapter;
			if (pv_MoneyID != -1)
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT fRate FROM TBL_MONEYUNIT WHERE ID=" + pv_MoneyID, globalVariables.SqlConn);
			}
			else
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT fRate FROM TBL_MONEYUNIT WHERE sName=N'" + pv_sMoneyName + "'", globalVariables.SqlConn);
			}
			DataSet dataSet = new DataSet();
			double result;
			try
			{
				sqlDataAdapter.Fill(dataSet, "TBL_MONEYUNIT");
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = (double)dataSet.Tables[0].Rows[0][0];
				}
				else
				{
					result = 0.0;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 0.0;
			}
			return result;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00014198 File Offset: 0x00012398
		public static bool bIsExisted(string pv_sTableName, string pv_sFieldName, object pv_objValue, bool pv_bIsDigit)
		{
			bool result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT * FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sFieldName,
					Utility.sGetCondition(pv_objValue, pv_bIsDigit)
				}), globalVariables.SqlConn);
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet, pv_sTableName);
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00014248 File Offset: 0x00012448
		public static bool bIsExisted(string pv_sTableName, string sCondition)
		{
			bool result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT 1 FROM " + pv_sTableName + " WHERE " + sCondition, globalVariables.SqlConn);
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet, pv_sTableName);
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000142D4 File Offset: 0x000124D4
		public static string sGetCondition(object pv_objValue, bool pv_bIsDigit)
		{
			string result;
			if (pv_bIsDigit)
			{
				result = " =" + Utility.Int32Dbnull(pv_objValue);
			}
			else
			{
				result = " =N'" + Utility.sDbnull(pv_objValue) + "'";
			}
			return result;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00014320 File Offset: 0x00012520
		public static DataTable ImportDataRowToDatatable(DataTable dt, DataRow[] arrDr)
		{
			DataTable dataTable = new DataTable();
			dataTable = dt.Clone();
			foreach (DataRow row in arrDr)
			{
				dataTable.ImportRow(row);
			}
			dataTable.AcceptChanges();
			return dataTable;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00014374 File Offset: 0x00012574
		public static string GetCheckedID(DataTable dt, string colFilter, string colID)
		{
			string text = "-1";
			foreach (DataRow dataRow in dt.Select(colFilter))
			{
				text = text + "," + dataRow[colID].ToString();
			}
			return text;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x000143D0 File Offset: 0x000125D0
		public static void InsertValueToDatatable(ref DataTable dataTable, string FiledName, string FiledValue)
		{
			if (!dataTable.Columns.Contains("CHON"))
			{
				dataTable.Columns.Add("CHON", typeof(int));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[FiledName] = FiledValue;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00014474 File Offset: 0x00012674
		public static string findFirstCharacter(string yymmdd)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select max(Left(RegNo+'0',1)) from TBL_REGSERVICE where RIGHT('000'+REGNO,3)<='999' AND RIGHT(LEFT(REGNO+'0000000',7),6)='" + yymmdd + "'", globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					if (Information.IsDBNull(dataTable.Rows[0][0]))
					{
						result = "A";
					}
					else if (Strings.InStr("ABCDEFGHIJKNMLOPQSRTVWZX", Utility.sDbnull(dataTable.Rows[0][0]), CompareMethod.Text) > 0)
					{
						result = Utility.CharacterFound(Utility.sDbnull(dataTable.Rows[0][0]), Utility.sDbnull(dataTable.Rows[0][0]) + yymmdd);
					}
					else
					{
						result = "A";
					}
				}
				else
				{
					result = "A";
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = "A";
			}
			return result;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00014598 File Offset: 0x00012798
		private static string CharacterFound(string C, string CYYMMDD)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select 1 from TBL_REGSERVICE where RIGHT('000'+REGNO,3)='999' AND LEFT(REGNO+'0000000',7)='" + CYYMMDD + "'", globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					string[] array = "A,B,C,D,E,F,G,H,I,J,K,N,M,L,O,P,Q,S,R,T,V,W,X,Y,Z".Split(new char[]
					{
						','
					});
					int num = 0;
					for (int i = 0; i <= array.GetLength(0) - 1; i++)
					{
						if (array[i] == C)
						{
							num = i;
							break;
						}
					}
					if (num < array.GetLength(0) - 1)
					{
						result = array[num + 1];
					}
					else
					{
						Utility.ShowMsg("Hệ thống sinh mã đã đạt tới giới hạn trong ngày Z_YYMMDD_999\r\nBạn cần phải xem lại hệ thống trước khi tiếp tục sử dụng chương trình.");
						result = "-A";
					}
				}
				else
				{
					result = C;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = C;
			}
			return result;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000146A8 File Offset: 0x000128A8
		public static object GetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string selectCommandText = string.Concat(new string[]
			{
				"SELECT ",
				pv_sFieldName,
				" FROM ",
				pv_sTableName,
				" WHERE ",
				pv_sCondition
			});
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			object result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Rows[0][0];
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001476C File Offset: 0x0001296C
		public static AutoCompleteStringCollection GetAutoCompleteStringCollection(DataTable datasource, string FieldName)
		{
			AutoCompleteStringCollection result;
			try
			{
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				foreach (object obj in datasource.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = "";
					text += dataRow[FieldName].ToString();
					autoCompleteStringCollection.Add(text);
				}
				result = autoCompleteStringCollection;
			}
			catch
			{
				result = new AutoCompleteStringCollection();
			}
			return result;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001481C File Offset: 0x00012A1C
		public static AutoCompleteStringCollection GetAutoCompleteStringCollection(DataView datasource, string FieldName)
		{
			AutoCompleteStringCollection result;
			try
			{
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				foreach (object obj in datasource)
				{
					DataRowView dataRowView = (DataRowView)obj;
					string text = "";
					text += dataRowView[FieldName].ToString();
					autoCompleteStringCollection.Add(text);
				}
				result = autoCompleteStringCollection;
			}
			catch
			{
				result = new AutoCompleteStringCollection();
			}
			return result;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000148C8 File Offset: 0x00012AC8
		public static AutoCompleteStringCollection GetAutoCompleteStringCollection(DataTable datasource, ArrayList arrField, ArrayList Seperator)
		{
			AutoCompleteStringCollection result;
			try
			{
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				if (arrField.Count != Seperator.Count)
				{
					result = autoCompleteStringCollection;
				}
				else
				{
					foreach (object obj in datasource.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = "";
						for (int i = 0; i <= arrField.Count - 1; i++)
						{
							text = text + dataRow[arrField[i].ToString()].ToString() + Seperator[i].ToString();
						}
						text = text.Substring(0, text.LastIndexOf(Seperator[Seperator.Count - 1].ToString()));
						autoCompleteStringCollection.Add(text);
					}
					result = autoCompleteStringCollection;
				}
			}
			catch
			{
				result = new AutoCompleteStringCollection();
			}
			return result;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000149F4 File Offset: 0x00012BF4
		public static AutoCompleteStringCollection GetAutoCompleteStringCollection(DataView datasource, ArrayList arrField, ArrayList Seperator)
		{
			AutoCompleteStringCollection result;
			try
			{
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				if (arrField.Count != Seperator.Count)
				{
					result = autoCompleteStringCollection;
				}
				else
				{
					foreach (object obj in datasource)
					{
						DataRowView dataRowView = (DataRowView)obj;
						string text = "";
						for (int i = 0; i <= arrField.Count - 1; i++)
						{
							text = text + dataRowView[arrField[i].ToString()].ToString() + Seperator[i].ToString();
						}
						text = text.Substring(0, text.LastIndexOf(Seperator[Seperator.Count - 1].ToString()));
						autoCompleteStringCollection.Add(text);
					}
					result = autoCompleteStringCollection;
				}
			}
			catch
			{
				result = new AutoCompleteStringCollection();
			}
			return result;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00014B18 File Offset: 0x00012D18
		public static DataRow[] ArrGetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string selectCommandText = string.Concat(new string[]
			{
				"SELECT ",
				pv_sFieldName,
				" FROM ",
				pv_sTableName,
				" WHERE ",
				pv_sCondition
			});
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, globalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			DataRow[] result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Select("1=1");
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00014BD4 File Offset: 0x00012DD4
		public static void LoadParamsValues(Assembly pv_objAss)
		{
			try
			{
				foreach (Type type in pv_objAss.GetTypes())
				{
					Type type2 = type;
					FieldInfo[] fields = type2.GetFields(BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public);
					int j = 0;
					while (j <= fields.Length - 1)
					{
						FieldInfo fieldInfo = fields[j];
						string name = fieldInfo.Name;
						switch (name)
						{
						case "Branch_Name":
							Utility.SetField(type2, "Branch_Name", globalVariables.Branch_Name);
							break;
						case "gv_StaffID":
							Utility.SetField(type2, "gv_StaffID", globalVariables.gv_intIDNhanvien);
							break;
						case "Branch_Address":
							Utility.SetField(type2, "Branch_Address", globalVariables.Branch_Address);
							break;
						case "gv_sStaffName":
							Utility.SetField(type2, "gv_sStaffName", globalVariables.gv_strTenNhanvien);
							break;
						case "gv_intServiceType_ID":
							Utility.SetField(type2, "gv_intServiceType_ID", globalVariables.gv_intServiceType_ID);
							break;
						case "Branch_Phone":
							Utility.SetField(type2, "Branch_Phone", globalVariables.Branch_Phone);
							break;
						case "Branch_Email":
							Utility.SetField(type2, "Branch_Email", globalVariables.Branch_Email);
							break;
						case "Branch_Website":
							Utility.SetField(type2, "Branch_Website", globalVariables.Branch_Website);
							break;
						case "globalVariables.SqlConn":
							Utility.SetField(type2, "globalVariables.SqlConn", globalVariables.SqlConn);
							break;
						case "Branch_ID":
							Utility.SetField(type2, "Branch_ID", globalVariables.Branch_ID);
							break;
						case "gv_intCurrMonth":
							Utility.SetField(type2, "gv_intCurrMonth", globalVariables.gv_intCurrMonth);
							break;
						case "gv_intCurrYear":
							Utility.SetField(type2, "gv_intCurrYear", globalVariables.gv_intCurrYear);
							break;
						case "UserName":
							Utility.SetField(type2, "UserName", globalVariables.UserName);
							break;
						case "ParentBranch_Name":
							Utility.SetField(type2, "ParentBranch_Name", globalVariables.ParentBranch_Name);
							break;
						case "DisplayLanguage":
							Utility.SetField(type2, "DisplayLanguage", globalVariables.DisplayLanguage);
							break;
						}
						IL_2C7:
						j++;
						continue;
						goto IL_2C7;
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.ToString(), MsgBoxStyle.Exclamation, "DVC");
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00014F40 File Offset: 0x00013140
		public static bool HasNull(DataTable table)
		{
			using (IEnumerator enumerator = table.Columns.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DataColumn column = (DataColumn)enumerator.Current;
					if (table.Rows.OfType<DataRow>().Any((DataRow r) => r.IsNull(column)))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00014FEC File Offset: 0x000131EC
		public DataTable ConvertTableRowToColumn(DataTable inputTable)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(inputTable.Columns[0].ColumnName.ToString());
			foreach (object obj in inputTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string columnName = dataRow[0].ToString();
				dataTable.Columns.Add(columnName);
			}
			for (int i = 1; i <= inputTable.Columns.Count - 1; i++)
			{
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = inputTable.Columns[i].ColumnName.ToString();
				for (int j = 0; j <= inputTable.Rows.Count - 1; j++)
				{
					string value = inputTable.Rows[j][i].ToString();
					dataRow2[j + 1] = value;
				}
				dataTable.Rows.Add(dataRow2);
			}
			return dataTable;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001514C File Offset: 0x0001334C
		public void Try2CreateFolder(string file)
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(file)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(file));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00015190 File Offset: 0x00013390
		public static string chuanhoachuoi(string chuoi)
		{
			string text = Strings.StrConv(chuoi, VbStrConv.ProperCase, 0);
			text = text.Trim();
			while (Strings.InStr(text, "  ", CompareMethod.Binary) > 0)
			{
				text = text.Replace("  ", " ");
			}
			return text;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000151DD File Offset: 0x000133DD
		public static void FormatSystemDateTime(string sFormatDate)
		{
			Registry.SetValue("HKEY_CURRENT_USER\\Control Panel\\International", "sShortDate", sFormatDate);
			Registry.SetValue("HKEY_CURRENT_USER\\Control Panel\\International", "sLongDate", sFormatDate);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00015204 File Offset: 0x00013404
		public static void UpdateDataInColWhenValueIsNull(ref DataTable dataTable, string sFieldName, string sValue)
		{
			if (dataTable.Columns.Contains(sFieldName))
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Utility.Int32Dbnull(dataRow[sFieldName], -1) < 0)
					{
						dataRow[sFieldName] = sValue;
					}
				}
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000152AC File Offset: 0x000134AC
		public static void AddDataInColumnToDatatable(ref DataTable dataTable, string FieldName, string sValues)
		{
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[FieldName] = sValues;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00015320 File Offset: 0x00013520
		public static void AddColumToDataTable(ref DataTable dataTable, string FieldName, Type type)
		{
			if (!dataTable.Columns.Contains(FieldName))
			{
				dataTable.Columns.Add(FieldName, type);
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00015358 File Offset: 0x00013558
		public static void InsertValueIdentity(ref DataTable dt, string colFieldName)
		{
			if (!dt.Columns.Contains(colFieldName))
			{
				dt.Columns.Add(colFieldName, typeof(int));
			}
			int num = 1;
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow[colFieldName] = num;
				num++;
			}
			dt.AcceptChanges();
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00015400 File Offset: 0x00013600
		public static Bitmap LoadBitmap(string path)
		{
			Bitmap result;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				using (BinaryReader binaryReader = new BinaryReader(fileStream))
				{
					MemoryStream stream = new MemoryStream(binaryReader.ReadBytes((int)fileStream.Length));
					fileStream.Dispose();
					binaryReader.Close();
					result = new Bitmap(stream);
				}
			}
			return result;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001548C File Offset: 0x0001368C
		public static void CreateFileName(string sFathName, string sValue)
		{
			if (!Directory.Exists(globalVariables.sFolderName))
			{
				Directory.CreateDirectory(globalVariables.sFolderName);
			}
			if (File.Exists(sFathName))
			{
				File.WriteAllText(sFathName, sValue);
			}
			else
			{
				File.WriteAllText(sFathName, sValue);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x000154D8 File Offset: 0x000136D8
		public static void SetResize(Form vForm)
		{
			if (!Directory.Exists(globalVariables.sFolderName))
			{
				Directory.CreateDirectory(globalVariables.sFolderName);
			}
			string path = globalVariables.sFolderName + vForm.Name + ".txt";
			string[] contents = new string[]
			{
				vForm.Width.ToString(),
				vForm.Height.ToString()
			};
			if (File.Exists(path))
			{
				File.WriteAllLines(path, contents);
			}
			else
			{
				File.WriteAllLines(path, contents);
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00015568 File Offset: 0x00013768
		public static string[] ReadFileName(string sFathName)
		{
			string[] result = new string[]
			{
				"100",
				"100"
			};
			if (File.Exists(sFathName))
			{
				result = File.ReadAllLines(sFathName);
			}
			return result;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000155AC File Offset: 0x000137AC
		public static void GetResizeForm(Form vForm)
		{
			string text = globalVariables.sFolderName + vForm.Name + ".txt";
			if (!File.Exists(text))
			{
				Utility.SetResize(vForm);
			}
			Size size = vForm.Size;
			try
			{
				string[] array = Utility.ReadFileName(text);
				if (array.GetLength(0) > 0)
				{
					Point pt = new Point(Utility.Int32Dbnull(array[0]), Utility.Int32Dbnull(array[1]));
					Size size2 = new Size(pt);
					vForm.Size = size2;
				}
			}
			catch (Exception)
			{
				vForm.Size = size;
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00015654 File Offset: 0x00013854
		public static void UpdateColumnToDefultValueIsnull(ref DataTable dataTable, string sColName, string sValue)
		{
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (string.IsNullOrEmpty(dataRow[sColName].ToString()))
				{
					dataRow[sColName] = sValue;
				}
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000156E0 File Offset: 0x000138E0
		public static Image resizeImage(Image imgToResize, Size size)
		{
			int width = imgToResize.Width;
			int height = imgToResize.Height;
			float num = (float)size.Width / (float)width;
			float num2 = (float)size.Height / (float)height;
			float num3;
			if (num2 < num)
			{
				num3 = num2;
			}
			else
			{
				num3 = num;
			}
			int width2 = (int)((float)width * num3);
			int height2 = (int)((float)height * num3);
			Bitmap bitmap = new Bitmap(width2, height2);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.DrawImage(imgToResize, 0, 0, width2, height2);
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00015788 File Offset: 0x00013988
		public static void LoadImageLogo()
		{
			if (globalVariables.SysLogo == null)
			{
				string text = Application.StartupPath + "\\logo\\logo.jpg";
				byte[] sysLogo;
				if (File.Exists(text))
				{
					sysLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Jpeg);
				}
				else
				{
					text = Application.StartupPath + "\\logo\\logo.bmp";
					if (File.Exists(text))
					{
						sysLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Bmp);
					}
					else
					{
						text = Application.StartupPath + "\\logo\\logo.png";
						sysLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Bmp);
					}
				}
				globalVariables.SysLogo = sysLogo;
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00015838 File Offset: 0x00013A38
		public static void SetParameterValue(ReportDocument crpt, string pName, object pVal)
		{
			try
			{
				foreach (object obj in crpt.ParameterFields)
				{
					ParameterField parameterField = (ParameterField)obj;
					if (parameterField.Name.ToUpper() == pName.ToUpper())
					{
						crpt.SetParameterValue(pName, pVal);
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000158E0 File Offset: 0x00013AE0
		public static void SetParameterValueNoCheckExists(ReportDocument crpt, string pName, object pVal)
		{
			try
			{
				crpt.SetParameterValue(pName, pVal);
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00015918 File Offset: 0x00013B18
		public static void UpdateLogotoDatatable(ref DataTable dataTable)
		{
			Utility.LoadImageLogo();
			if (!dataTable.Columns.Contains("LOGO"))
			{
				dataTable.Columns.Add("LOGO", typeof(byte[]));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["LOGO"] = globalVariables.SysLogo;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000159CC File Offset: 0x00013BCC
		public static void InsertThanhphanKiemKe(ref DataTable dataTable, int idKho, string loai)
		{
			string value = "";
			TThanhphanKiemke tthanhphanKiemke = new Select().From(TThanhphanKiemke.Schema).Where(TThanhphanKiemke.Columns.Mota).IsEqualTo(loai).ExecuteSingle<TThanhphanKiemke>();
			if (tthanhphanKiemke != null)
			{
				value = tthanhphanKiemke.ThanhPhan;
			}
			if (!dataTable.Columns.Contains("thanhphankiemke"))
			{
				dataTable.Columns.Add("thanhphankiemke", typeof(string));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["thanhphankiemke"] = value;
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00015AB0 File Offset: 0x00013CB0
		public static void CreateBarcodeData(ref DataTable dt, string _value)
		{
			try
			{
				string text = "";
				int resolution = Utility.Int32Dbnull(Utility.Laygiatrithamsohethong("BARCODE_RESOLUTION", "300", false), 300);
				int width = Utility.Int32Dbnull(Utility.Laygiatrithamsohethong("BARCODE_WIDTH", "600", false), 600);
				int height = Utility.Int32Dbnull(Utility.Laygiatrithamsohethong("BARCODE_HEIGHT", "200", false), 200);
				bool usingMemory = Utility.Laygiatrithamsohethong("BARCODE_MEMORY", "0", false) == "1";
				if (!dt.Columns.Contains("BarCode"))
				{
					dt.Columns.Add("BarCode", typeof(byte[]));
				}
				byte[] array = BarcodeCreator.CreateBarcode(BarcodeSymbology.Code128, _value, resolution, width, height, true, usingMemory, ref text);
				if (array == null)
				{
					Utility.CreateBarcodeDataMarby(ref dt, _value);
				}
				else
				{
					foreach (object obj in dt.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["BarCode"] = array;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00015C44 File Offset: 0x00013E44
		public static void CreateBarcodeDataMarby(ref DataTable dt, string _value)
		{
			try
			{
				if (!dt.Columns.Contains("BarCode"))
				{
					dt.Columns.Add("BarCode", typeof(byte[]));
				}
				byte[] value = Utility.GenerateBarCode(new Barcode
				{
					BackColor = Color.White,
					BarColor = Color.Black,
					BarRatio = 2f,
					Name = "barcode",
					Size = new Size(140, 80),
					Symbology = Barcode.BarcodeSymbologies.Code128,
					Data = _value,
					Font = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Pixel, 0)
				});
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["BarCode"] = value;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00015D94 File Offset: 0x00013F94
		public static string ConvertDataTableToXML(DataTable dtData)
		{
			DataSet dataSet = new DataSet();
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringWriter writer = new StringWriter(stringBuilder);
				dataSet.Merge(dtData, true, MissingSchemaAction.AddWithKey);
				dataSet.Tables[0].TableName = "SampleDataTable";
				foreach (object obj in dataSet.Tables[0].Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					dataColumn.ColumnMapping = MappingType.Attribute;
				}
				dataSet.WriteXml(writer, XmlWriteMode.WriteSchema);
				string text = stringBuilder.ToString();
				result = text;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00015E74 File Offset: 0x00014074
		public static string TotaltoDataTable(DataTable dt, string DataField)
		{
			decimal num = 0m;
			if (dt.Rows.Count > 0)
			{
				num = Utility.DecimaltoDbnull(dt.Compute("Sum(" + DataField + ")", "1=1"), 0);
			}
			return num.ToString();
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00015ED4 File Offset: 0x000140D4
		public static string ConvertDate(DateTime dt)
		{
			return dt.ToShortDateString();
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00015EF0 File Offset: 0x000140F0
		public static byte[] imageToByteArray(Image imageIn)
		{
			MemoryStream memoryStream = new MemoryStream();
			imageIn.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Gif);
			return memoryStream.ToArray();
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00015F1C File Offset: 0x0001411C
		public static Image byteArrayToImage(byte[] byteArrayIn)
		{
			MemoryStream stream = new MemoryStream(byteArrayIn);
			return Image.FromStream(stream);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00015F40 File Offset: 0x00014140
		public static byte[] GenerateBarCode(Barcode barcode)
		{
			MemoryStream memoryStream = new MemoryStream();
			barcode.Size = new Size(140, 60);
			barcode.Font = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
			barcode.Image().Save(memoryStream, System.Drawing.Imaging.ImageFormat.Jpeg);
			byte[] array = new byte[memoryStream.Length];
			memoryStream.Position = 0L;
			memoryStream.Read(array, 0, (int)memoryStream.Length);
			return array;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00015FC0 File Offset: 0x000141C0
		public static void OnlyDigit(KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
			else if (char.IsControl(e.KeyChar))
			{
				int keyChar = (int)e.KeyChar;
				if (keyChar == 26 || keyChar == 24 || keyChar == 3 || keyChar == 22 || keyChar == 1)
				{
					e.Handled = true;
				}
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001603D File Offset: 0x0001423D
		public static void EnableButton(UIButton cmdControl, bool b_ColVisiable)
		{
			cmdControl.Enabled = b_ColVisiable;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00016048 File Offset: 0x00014248
		public static void EnableButton(Button cmdControl, bool b_ColVisiable)
		{
			cmdControl.Enabled = b_ColVisiable;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00016053 File Offset: 0x00014253
		public static void EnableButton(ToolStripButton cmdControl, bool b_ColVisiable)
		{
			cmdControl.Enabled = b_ColVisiable;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001605E File Offset: 0x0001425E
		public static void VisiableButton(UIButton cmdControl, bool b_ColVisiable)
		{
			cmdControl.Visible = b_ColVisiable;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00016069 File Offset: 0x00014269
		public static void VisiableToolStripButton(ToolStripButton control, bool b_ColVisiable)
		{
			control.Visible = b_ColVisiable;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00016074 File Offset: 0x00014274
		public static void VisiableToolStripSeparator(ToolStripSeparator control, bool b_ColVisiable)
		{
			control.Visible = b_ColVisiable;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00016080 File Offset: 0x00014280
		public static void OnlyDigit(object sender, KeyPressEventArgs e)
		{
			if (!Regex.IsMatch(e.KeyChar.ToString(), "\\d+"))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000160B4 File Offset: 0x000142B4
		public static void OnlyDigitNative(KeyPressEventArgs e)
		{
			if (e.KeyChar < '0' || e.KeyChar > '9')
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x000160EC File Offset: 0x000142EC
		public static string DocSoThanhChu(string number)
		{
			string text = "";
			string text2 = number;
			while (text2.Length > 0 && text2.Substring(0, 1) == "0")
			{
				text2 = text2.Substring(1);
			}
			string[] array = new string[]
			{
				"không",
				"một",
				"hai",
				"ba",
				"bốn",
				"năm",
				"sáu",
				"bảy",
				"tám",
				"chín"
			};
			string[] array2 = new string[]
			{
				"",
				"nghìn",
				"triệu",
				"tỷ"
			};
			bool flag = false;
			decimal num = 0m;
			try
			{
				num = Convert.ToDecimal(text2.ToString());
			}
			catch
			{
			}
			if (num < 0m)
			{
				num = -num;
				flag = true;
			}
			int i = text2.Length;
			if (i == 0)
			{
				text = array[0] + text;
			}
			else
			{
				int num2 = 0;
				while (i > 0)
				{
					int num3 = Convert.ToInt32(text2.Substring(i - 1, 1));
					i--;
					int num4;
					if (i > 0)
					{
						num4 = Convert.ToInt32(text2.Substring(i - 1, 1));
					}
					else
					{
						num4 = -1;
					}
					i--;
					int num5;
					if (i > 0)
					{
						num5 = Convert.ToInt32(text2.Substring(i - 1, 1));
					}
					else
					{
						num5 = -1;
					}
					i--;
					if (num3 > 0 || num4 > 0 || num5 > 0 || num2 == 3)
					{
						text = array2[num2] + text;
					}
					num2++;
					if (num2 > 3)
					{
						num2 = 1;
					}
					if (num3 == 1 && num4 > 1)
					{
						text = "mốt " + text;
					}
					else if (num3 == 5 && num4 > 0)
					{
						text = "lăm " + text;
					}
					else if (num3 > 0)
					{
						text = array[num3] + " " + text;
					}
					if (num4 < 0)
					{
						break;
					}
					if (num4 == 0 && num3 > 0)
					{
						text = "linh " + text;
					}
					if (num4 == 1)
					{
						text = "mười " + text;
					}
					if (num4 > 1)
					{
						text = array[num4] + " mươi " + text;
					}
					if (num5 < 0)
					{
						break;
					}
					if (num5 > 0 || num4 > 0 || num3 > 0)
					{
						text = array[num5] + " trăm " + text;
					}
					text = " " + text;
				}
			}
			if (flag)
			{
				text = "Âm " + text;
			}
			return text.Trim().Substring(0, 1).ToUpper() + text.Trim().Substring(1) + " đồng chẵn";
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001647C File Offset: 0x0001467C
		public static string FormatDateTime(DateTime dt)
		{
			string text = "Ngày ";
			text += Strings.Right("0" + dt.Day.ToString(), 2);
			text += " Tháng ";
			text += Strings.Right("0" + dt.Month.ToString(), 2);
			text += " Năm ";
			return text + dt.Year;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001650C File Offset: 0x0001470C
		public static string FormatDateTimeWithLocation(DateTime dt, string location)
		{
			string text = location + ", Ngày ";
			text += Strings.Right("0" + dt.Day.ToString(), 2);
			text += " Tháng ";
			text += Strings.Right("0" + dt.Month.ToString(), 2);
			text += " Năm ";
			return text + dt.Year;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x000165A4 File Offset: 0x000147A4
		public static string GetCityCode1()
		{
			string result = "";
			SqlQuery sqlQuery = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(globalVariables.gv_strNoicapBHYT);
			DmucDiachinh dmucDiachinh = sqlQuery.ExecuteSingle<DmucDiachinh>();
			if (dmucDiachinh != null)
			{
				result = dmucDiachinh.TenDiachinh;
			}
			return result;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x000165FC File Offset: 0x000147FC
		public static string FormatDateTimeWithThanhPho(DateTime dt)
		{
			string text = Utility.Laygiatrithamsohethong("DIA_DIEM", "Hà Nội", false);
			text += ", Ngày ";
			text += Strings.Right("0" + dt.Day.ToString(), 2);
			text += " Tháng ";
			text += Strings.Right("0" + dt.Month.ToString(), 2);
			text += " Năm ";
			return text + dt.Year;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000166A4 File Offset: 0x000148A4
		public static void SetDataSourceForDataGridEx(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource == null || DataSource.Columns.Count <= 0)
				{
					varDataGridView.DataSource = null;
				}
				else
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
					}
					else
					{
						varDataGridView.FilterMode = FilterMode.None;
					}
					if (globalVariables.IsAdmin)
					{
						if (DataSource.Columns.Contains("IP_MAY_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_SUA", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAY_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_SUA", ColumnType.Text);
							}
						}
					}
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					varDataGridView.BackColor = Color.Silver;
					varDataGridView.GroupRowFormatStyle.ForeColor = Color.Black;
					varDataGridView.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
					varDataGridView.MoveFirst();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00016948 File Offset: 0x00014B48
		public static void SetDataSourceForDataGridEx_Basic(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
					}
					else
					{
						varDataGridView.FilterMode = FilterMode.None;
					}
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					if (varDataGridView.GetDataRows().Length > 0)
					{
						varDataGridView.MoveFirst();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00016AA0 File Offset: 0x00014CA0
		public static void SetDataSourceForDataGridEx_BasicNofilter(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					if (varDataGridView.GetDataRows().Length > 0)
					{
						varDataGridView.MoveFirst();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00016BAC File Offset: 0x00014DAC
		public static string GetPathExcel(string mabaocao)
		{
			string result;
			try
			{
				SysReport sysReport = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(mabaocao).ExecuteSingle<SysReport>();
				if (sysReport == null)
				{
					Utility.ShowMsg("Không tồn tại báo cáo có mã:" + mabaocao + "\nKiểm tra lại chức năng khai báo");
					result = null;
				}
				else
				{
					string text = Utility.DoTrim(sysReport.FileChuan);
					string text2 = Utility.Laygiatrithamsohethong("ExcelFolder", "0", true);
					text2 = ((text2 == "0") ? (Application.StartupPath + "\\Excel\\") : text2);
					text = text.ToUpper().Replace("XLSX", "").Replace(".RPT", "");
					string text3 = text2 + text.ToUpper().Replace(".XLS", "") + ".XLS";
					if (File.Exists(text3))
					{
						result = text3;
					}
					else
					{
						Utility.ShowMsg("Không tồn tại file báo cáo tại đường dẫn sau\n" + text3, "thông báo");
						result = null;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi nạp báo cáo " + mabaocao + "-->\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00016D14 File Offset: 0x00014F14
		public static ReportDocument GetReport(string mabaocao, ref string tieude, ref string fileName)
		{
			ReportDocument result;
			try
			{
				tieude = "";
				ReportDocument reportDocument = new ReportDocument();
				SysReport sysReport = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(mabaocao).ExecuteSingle<SysReport>();
				if (sysReport == null)
				{
					Utility.ShowMsg("Không tồn tại báo cáo có mã:" + mabaocao + "\nKiểm tra lại chức năng khai báo");
					result = null;
				}
				else
				{
					string text = Utility.DoTrim(sysReport.FileChuan);
					if (Utility.DoTrim(sysReport.FileRieng) != "")
					{
						text = Utility.DoTrim(sysReport.FileRieng);
					}
					fileName = text.ToUpper().Replace(".RPT", "") + ".RPT";
					tieude = sysReport.TieuDe;
					string text2 = Utility.Laygiatrithamsohethong("REPORT_FOLDER", "0", true);
					text2 = ((text2 == "0") ? (Application.StartupPath + "\\reports\\") : text2);
					string text3 = text2 + text.ToUpper().Replace(".RPT", "") + ".RPT";
					if (Utility.Laygiatrithamsohethong("REPORT_LOADFROMDLL", "0", false) == "1")
					{
						Assembly assembly = Assembly.LoadFile(Application.StartupPath + "\\reports.dll");
						Type[] types = assembly.GetTypes();
						foreach (Type type in types)
						{
							if (type.Name.ToUpper() == text.ToUpper().Replace(".RPT", ""))
							{
								reportDocument = (assembly.CreateInstance(type.FullName, true) as ReportDocument);
								break;
							}
						}
					}
					else
					{
						if (!File.Exists(text3))
						{
							Utility.ShowMsg("Không tồn tại file báo cáo tại đường dẫn sau\n" + text3, "thông báo");
							return null;
						}
						reportDocument.Load(text3);
					}
					result = reportDocument;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi nạp báo cáo " + mabaocao + "-->\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00016F74 File Offset: 0x00015174
		public static string GetRtfUnicodeEscapedString(string s)
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (char c in s)
				{
					if (c == '\\' || c == '{' || c == '}')
					{
						stringBuilder.Append("\\" + c);
					}
					else if (c <= '\u007f')
					{
						stringBuilder.Append(c);
					}
					else
					{
						stringBuilder.Append("\\u" + Convert.ToUInt32(c) + "?");
					}
				}
				result = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				Utility.CatchException("GetRtfUnicodeEscapedString.Exception", ex);
				result = s;
			}
			return result;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00017050 File Offset: 0x00015250
		public static string MoveFile(string source, string dest)
		{
			string result;
			try
			{
				Utility.CreateFolder(dest);
				File.Copy(source, dest, true);
				File.Delete(source);
				result = "";
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001709C File Offset: 0x0001529C
		public static string FixedFolder(string FolderPath)
		{
			string text = FolderPath;
			if (!text.EndsWith("\\"))
			{
				text += "\\";
			}
			return text;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x000170CC File Offset: 0x000152CC
		public static string Laygiatrithamsohethong(string ParamName, string defaultval, bool fromDB)
		{
			string result;
			try
			{
				fromDB = true;
				string text = defaultval;
				if (fromDB)
				{
					SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo(ParamName);
					SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
					if (sysSystemParameter != null)
					{
						text = sysSystemParameter.SValue;
					}
				}
				else
				{
					DataRow[] array = globalVariables.gv_dtSysparams.Select(SysSystemParameter.SNameColumn.ColumnName + " ='" + ParamName + "'");
					if (array.Length > 0)
					{
						text = Utility.sDbnull(array[0][SysSystemParameter.SValueColumn.ColumnName]);
					}
				}
				result = text;
			}
			catch
			{
				result = defaultval;
			}
			return result;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00017194 File Offset: 0x00015394
		public static void SetDataSourceForDataGridEx(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort, bool AutoColumnRezie)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
					}
					else
					{
						varDataGridView.FilterMode = FilterMode.None;
					}
					if (globalVariables.IsAdmin)
					{
						if (DataSource.Columns.Contains("IP_MAY_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_SUA", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAY_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_SUA", ColumnType.Text);
							}
						}
					}
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					varDataGridView.BackColor = Color.Silver;
					varDataGridView.GroupRowFormatStyle.ForeColor = Color.Black;
					varDataGridView.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
					varDataGridView.MoveFirst();
					if (AutoColumnRezie)
					{
						varDataGridView.AutoSizeColumns();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00017440 File Offset: 0x00015640
		public static void SetDataSourceForDataGridEx_NochangeBackColor(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort, bool AutoColumnRezie)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
					}
					else
					{
						varDataGridView.FilterMode = FilterMode.None;
					}
					if (globalVariables.IsAdmin)
					{
						if (DataSource.Columns.Contains("IP_MAY_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_TAO"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_TAO"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_TAO", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAC_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAC_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAC_SUA", ColumnType.Text);
							}
						}
						if (DataSource.Columns.Contains("IP_MAY_SUA"))
						{
							if (!varDataGridView.RootTable.Columns.Contains("IP_MAY_SUA"))
							{
								varDataGridView.RootTable.Columns.Add("IP_MAY_SUA", ColumnType.Text);
							}
						}
					}
					if (UseDefaultViewAsDataSource)
					{
						if (DefaultViewSort.Trim() != "" && DefaultViewSort.Trim() != string.Empty)
						{
							DataSource.DefaultView.Sort = DefaultViewSort;
						}
						if (RowFilterExpression.Trim() != "" && RowFilterExpression.Trim() != string.Empty)
						{
							DataSource.DefaultView.RowFilter = RowFilterExpression;
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					if (varDataGridView.GetDataRows().Length > 0)
					{
						varDataGridView.MoveFirst();
					}
					if (AutoColumnRezie)
					{
						varDataGridView.AutoSizeColumns();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x000176D4 File Offset: 0x000158D4
		public static string FormatHour(DateTime dt)
		{
			string str = Strings.Right("0" + dt.Hour.ToString(), 2) + " Giờ ";
			str += Strings.Right("0" + dt.Minute.ToString(), 2);
			return str + " Phút ";
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00017744 File Offset: 0x00015944
		public static string FromToDateTime(string FromDate, string Todate)
		{
			string str = "Từ ngày ";
			str += FromDate;
			str += " đến ngày ";
			return str + Todate;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001777C File Offset: 0x0001597C
		public static string GetYear(DateTime dt)
		{
			return dt.Year.ToString();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000177A0 File Offset: 0x000159A0
		public static DataTable ReadXMLtoDatatable(string xmlPath, string DataTableName)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(xmlPath);
			return dataSet.Tables[DataTableName];
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000177CC File Offset: 0x000159CC
		public static byte[] ToByteArray(string str)
		{
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			return asciiencoding.GetBytes(str);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000177EC File Offset: 0x000159EC
		public static decimal ConvertObjectToDecimal(object obj)
		{
			decimal result = 0m;
			try
			{
				result = Convert.ToDecimal(obj);
			}
			catch (Exception ex)
			{
			}
			return result;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00017828 File Offset: 0x00015A28
		public static bool CompareToDate(DateTime dt1, DateTime dt2)
		{
			return DateTime.Compare(dt1, dt2) > 0;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001784C File Offset: 0x00015A4C
		public static bool IsLocalIpAddress(string host)
		{
			try
			{
				IPAddress[] hostAddresses = Dns.GetHostAddresses(host);
				IPAddress[] hostAddresses2 = Dns.GetHostAddresses(Dns.GetHostName());
				foreach (IPAddress ipaddress in hostAddresses)
				{
					if (IPAddress.IsLoopback(ipaddress))
					{
						return true;
					}
					foreach (IPAddress obj in hostAddresses2)
					{
						if (ipaddress.Equals(obj))
						{
							return true;
						}
					}
				}
			}
			catch
			{
				return false;
			}
			return false;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00017904 File Offset: 0x00015B04
		public static byte[] ConvertImageToByteArray(Image imageToConvert, System.Drawing.Imaging.ImageFormat formatOfImage)
		{
			byte[] result;
			if (imageToConvert == null || imageToConvert.Equals(DBNull.Value))
			{
				result = null;
			}
			else
			{
				byte[] array;
				try
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						imageToConvert.Save(memoryStream, formatOfImage);
						array = memoryStream.ToArray();
					}
				}
				catch (Exception)
				{
					throw;
				}
				result = array;
			}
			return result;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00017984 File Offset: 0x00015B84
		public static List<int> FindIndex(object source, List<int> values)
		{
			List<int> list = new List<int>();
			DataTable dataTable = source as DataTable;
			if (dataTable != null)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					foreach (int num in values)
					{
						if (dataTable.Rows[i][0].ToString().Equals(num.ToString()))
						{
							list.Add(i);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00017A50 File Offset: 0x00015C50
		public static List<int> FindIndex(object source, DataTable values)
		{
			List<int> list = new List<int>();
			DataTable dataTable = source as DataTable;
			if (dataTable != null)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					foreach (object obj in values.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataTable.Rows[i][0].ToString().Equals(dataRow.ToString()))
						{
							list.Add(i);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00017B34 File Offset: 0x00015D34
		public static void XMLtoDataTable(string Address, string DataBaseName, string User_ID, string Password, string MutiServiceType, string ConnectLab, string strBranchID)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlDeclaration newChild = xmlDocument.CreateXmlDeclaration("1.0", "utf-8", null);
			XmlElement newChild2 = xmlDocument.CreateElement("NewDataSet");
			xmlDocument.InsertBefore(newChild, xmlDocument.DocumentElement);
			xmlDocument.AppendChild(newChild2);
			XmlElement xmlElement = xmlDocument.CreateElement("Config");
			xmlDocument.DocumentElement.PrependChild(xmlElement);
			XmlElement xmlElement2 = xmlDocument.CreateElement("SERVERADDRESS");
			XmlElement xmlElement3 = xmlDocument.CreateElement("DATABASE_ID");
			XmlElement xmlElement4 = xmlDocument.CreateElement("USERNAME");
			XmlElement xmlElement5 = xmlDocument.CreateElement("PASSWORD");
			XmlElement xmlElement6 = xmlDocument.CreateElement("MUTISERVICETYPE");
			XmlElement xmlElement7 = xmlDocument.CreateElement("CONNECTLAB");
			XmlElement xmlElement8 = xmlDocument.CreateElement("BranchID");
			xmlElement.AppendChild(xmlElement2);
			xmlElement.AppendChild(xmlElement3);
			xmlElement.AppendChild(xmlElement4);
			xmlElement.AppendChild(xmlElement5);
			xmlElement.AppendChild(xmlElement6);
			xmlElement.AppendChild(xmlElement7);
			xmlElement.AppendChild(xmlElement8);
			XmlText newChild3 = xmlDocument.CreateTextNode(Address);
			XmlText newChild4 = xmlDocument.CreateTextNode(DataBaseName);
			XmlText newChild5 = xmlDocument.CreateTextNode(User_ID);
			XmlText newChild6 = xmlDocument.CreateTextNode(Password);
			XmlText newChild7 = xmlDocument.CreateTextNode(MutiServiceType);
			XmlText newChild8 = xmlDocument.CreateTextNode(ConnectLab);
			XmlText newChild9 = xmlDocument.CreateTextNode(strBranchID);
			xmlElement2.AppendChild(newChild3);
			xmlElement3.AppendChild(newChild4);
			xmlElement4.AppendChild(newChild5);
			xmlElement5.AppendChild(newChild6);
			xmlElement6.AppendChild(newChild7);
			xmlElement7.AppendChild(newChild8);
			xmlElement8.AppendChild(newChild9);
			xmlDocument.Save("LABLinkConfig.XML");
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00017CC4 File Offset: 0x00015EC4
		public static bool IsValidEmailAddress(string email)
		{
			bool result;
			try
			{
				MailAddress mailAddress = new MailAddress(email);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00017CF8 File Offset: 0x00015EF8
		public static string Chuanhoa(string str)
		{
			string text = str.Trim().ToLower();
			string text2 = null;
			string result = "";
			if (!string.IsNullOrEmpty(str))
			{
				while (text.Trim().Length != 0)
				{
					text += " ";
					int num = text.IndexOf(" ");
					string text3 = text.Substring(0, num);
					text3 = char.ToUpper(text3[0]) + text3.Substring(1);
					text = text.Substring(num + 1).Trim();
					text2 = text2 + text3.Trim() + " ";
				}
				result = text2.TrimEnd(new char[0]);
			}
			return result;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00017DC0 File Offset: 0x00015FC0
		public static string UpperCharacter(string str)
		{
			return str.Trim().ToUpper();
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00017DE0 File Offset: 0x00015FE0
		public static bool valiEmail(string str)
		{
			Regex regex = new Regex("^[\\w\\-\\.\\+]+\\@[a-zA-Z0-9\\.\\-]+\\.[a-zA-z0-9]{2,4}$");
			return regex.IsMatch(str);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00017E10 File Offset: 0x00016010
		public static string Trim(string value)
		{
			return (value == null) ? null : value.Trim();
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00017E30 File Offset: 0x00016030
		public static bool IsTrimmedNullOrEmpty(string value)
		{
			return string.IsNullOrEmpty(Utility.Trim(value));
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00017E50 File Offset: 0x00016050
		public static bool IsEmpty(string s)
		{
			bool flag = false;
			bool result;
			try
			{
				flag = string.IsNullOrEmpty(s);
				result = flag;
			}
			catch (Exception)
			{
				result = flag;
			}
			return result;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00017E84 File Offset: 0x00016084
		public static void DeleteFetchDataRow(ref DataTable dt_Datatable, string FieldName, string Condition)
		{
			foreach (object obj in dt_Datatable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow[FieldName].ToString().Equals(Condition))
				{
					dataRow.Delete();
					break;
				}
			}
			dt_Datatable.AcceptChanges();
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00017F10 File Offset: 0x00016110
		public static bool IsDigit(object obj)
		{
			bool flag = false;
			bool result;
			try
			{
				Convert.ToDecimal(obj);
				flag = true;
				result = flag;
			}
			catch (Exception)
			{
				result = flag;
			}
			return result;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00017F48 File Offset: 0x00016148
		public static bool ValiNumber(string str)
		{
			Regex regex = new Regex("^\\d*[0-9]?$");
			return regex.IsMatch(str);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00017F78 File Offset: 0x00016178
		public static bool AllowDelete(SqlQuery q)
		{
			int recordCount = q.GetRecordCount();
			return recordCount <= 0;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00017FA4 File Offset: 0x000161A4
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly)
		{
			return Utility.createTextColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00017FC4 File Offset: 0x000161C4
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, int piColumnWidth, bool pbVisible, bool pbReadOnly)
		{
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn
			{
				Name = psName,
				HeaderText = psHeaderText,
				DataPropertyName = psDataPropertyName,
				Visible = pbVisible,
				ReadOnly = pbReadOnly
			};
			try
			{
				if (piColumnWidth != 0)
				{
					dataGridViewTextBoxColumn.Width = piColumnWidth;
				}
			}
			finally
			{
				if (dataGridViewTextBoxColumn2 != null)
				{
					((IDisposable)dataGridViewTextBoxColumn2).Dispose();
				}
			}
			return dataGridViewTextBoxColumn;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00018044 File Offset: 0x00016244
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly, string hidden)
		{
			return Utility.createTextColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly, hidden);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00018064 File Offset: 0x00016264
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, int piColumnWidth, bool pbVisible, bool pbReadOnly, string hidden)
		{
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn = dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn
			{
				Name = psName,
				HeaderText = psHeaderText,
				ToolTipText = hidden,
				DataPropertyName = psDataPropertyName,
				Visible = pbVisible,
				ReadOnly = pbReadOnly
			};
			try
			{
				if (piColumnWidth != 0)
				{
					dataGridViewTextBoxColumn.Width = piColumnWidth;
				}
			}
			finally
			{
				if (dataGridViewTextBoxColumn2 != null)
				{
					((IDisposable)dataGridViewTextBoxColumn2).Dispose();
				}
			}
			return dataGridViewTextBoxColumn;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x000180F0 File Offset: 0x000162F0
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly)
		{
			return Utility.createCheckBoxColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00018110 File Offset: 0x00016310
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, int piColumnWidth, bool pbVisible, bool pbReadOnly)
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn
			{
				Name = psName,
				HeaderText = psHeaderText,
				DataPropertyName = psDataPropertyName,
				Visible = pbVisible,
				ReadOnly = pbReadOnly
			};
			try
			{
				if (piColumnWidth != 0)
				{
					dataGridViewCheckBoxColumn.Width = piColumnWidth;
				}
			}
			finally
			{
				if (dataGridViewCheckBoxColumn2 != null)
				{
					((IDisposable)dataGridViewCheckBoxColumn2).Dispose();
				}
			}
			return dataGridViewCheckBoxColumn;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00018190 File Offset: 0x00016390
		public static string ReplaceStr(string mystring)
		{
			return mystring.Replace(Environment.NewLine, string.Empty);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x000181B4 File Offset: 0x000163B4
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly, string hidden)
		{
			return Utility.createCheckBoxColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly, hidden);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000181D4 File Offset: 0x000163D4
		public static string GenerateInt(SqlQuery q)
		{
			int num = q.ExecuteScalar<int>();
			return (num + 1).ToString();
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000181F8 File Offset: 0x000163F8
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, int piColumnWidth, bool pbVisible, bool pbReadOnly, string hidden)
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn
			{
				Name = psName,
				HeaderText = psHeaderText,
				ToolTipText = hidden,
				DataPropertyName = psDataPropertyName,
				Visible = pbVisible,
				ReadOnly = pbReadOnly
			};
			try
			{
				if (piColumnWidth != 0)
				{
					dataGridViewCheckBoxColumn.Width = piColumnWidth;
				}
			}
			finally
			{
				if (dataGridViewCheckBoxColumn2 != null)
				{
					((IDisposable)dataGridViewCheckBoxColumn2).Dispose();
				}
			}
			return dataGridViewCheckBoxColumn;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00018284 File Offset: 0x00016484
		public static string ReadXMLtoString(string FileName, string FieldName, string ChildName)
		{
			string text = null;
			try
			{
				if (File.Exists(FileName))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(FileName);
					XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName(FieldName);
					foreach (object obj in elementsByTagName)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlElement xmlElement = (XmlElement)xmlNode;
						text = xmlElement.GetElementsByTagName(ChildName)[0].InnerText;
						text = text;
					}
				}
			}
			catch (Exception ex)
			{
				return null;
			}
			return text;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00018354 File Offset: 0x00016554
		public static int Config()
		{
			int result;
			try
			{
				result = Convert.ToInt32(Utility.ReadXMLtoString("LABLinkConfig.XML", "Config", "MUTISERVICETYPE"));
			}
			catch (Exception ex)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00018398 File Offset: 0x00016598
		public static int SysParamenterStatus()
		{
			int result;
			try
			{
				result = Convert.ToInt32(Utility.ReadXMLtoString("LABLinkConfig.XML", "Config", "CONNECTLAB"));
			}
			catch (Exception ex)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000183DC File Offset: 0x000165DC
		public static void CompareToCombox(ComboBox FillCombox, string Value, int ValueToCompare)
		{
			try
			{
				if (FillCombox.Items.Count > 0)
				{
					for (int i = 0; i < FillCombox.Items.Count; i++)
					{
						DataRowView dataRowView = (DataRowView)FillCombox.Items[i];
						if ((int)Convert.ToInt16(dataRowView[Value].ToString()) == ValueToCompare)
						{
							FillCombox.SelectedIndex = i;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				FillCombox.SelectedIndex = -1;
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00018478 File Offset: 0x00016678
		public static decimal TotalToDatatable(DataTable dataTable, string FieldName, string Filter)
		{
			decimal result = 0m;
			try
			{
				result = Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + FieldName + ")", Filter), 0);
			}
			catch (Exception ex)
			{
			}
			return result;
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000184D0 File Offset: 0x000166D0
		public static void CompareToCombox(ComboBox FillCombox, string Value, string ValueToCompare)
		{
			try
			{
				if (FillCombox.Items.Count > 0)
				{
					for (int i = 0; i < FillCombox.Items.Count; i++)
					{
						DataRowView dataRowView = (DataRowView)FillCombox.Items[i];
						if (dataRowView[Value].ToString().Equals(ValueToCompare))
						{
							FillCombox.SelectedIndex = i;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				FillCombox.SelectedIndex = -1;
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001856C File Offset: 0x0001676C
		public static bool ValiFloat(string str)
		{
			Regex regex = new Regex("^\\d*[0-9](|,\\d*[0-9]|.\\d*[0-9])?$");
			return regex.IsMatch(str);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001859B File Offset: 0x0001679B
		public static void SetMsgError(ErrorProvider errorProvider, Control objValidate, string messageError)
		{
			errorProvider.SetError(objValidate, messageError);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000185A7 File Offset: 0x000167A7
		public static void ResetMessageError(ErrorProvider errorProvider)
		{
			errorProvider.Clear();
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000185B4 File Offset: 0x000167B4
		public static string ReplaceString(string yourString)
		{
			return yourString.Replace("\r\n", "\n").Replace("\r", "\n");
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000185E8 File Offset: 0x000167E8
		public static string UnSignedCharacter(string s)
		{
			if (!string.IsNullOrEmpty(s.Trim()))
			{
				for (int i = 1; i <= s.Length; i++)
				{
					string text = Strings.Mid(s, i, 1);
					string text2 = text;
					switch (text2)
					{
					case "â":
					case "ă":
					case "ấ":
					case "ầ":
					case "ậ":
					case "ẫ":
					case "ẩ":
					case "ắ":
					case "ằ":
					case "ẵ":
					case "ẳ":
					case "ặ":
					case "á":
					case "à":
					case "ả":
					case "ã":
					case "ạ":
						s = s.Replace(text, "a");
						break;
					case "Â":
					case "Ă":
					case "Ấ":
					case "Ầ":
					case "Ậ":
					case "Ẫ":
					case "Ẩ":
					case "Ắ":
					case "Ằ":
					case "Ẵ":
					case "Ẳ":
					case "Ặ":
					case "Á":
					case "À":
					case "Ả":
					case "Ã":
					case "Ạ":
						s = s.Replace(text, "A");
						break;
					case "ó":
					case "ò":
					case "ỏ":
					case "õ":
					case "ọ":
					case "ô":
					case "ố":
					case "ồ":
					case "ổ":
					case "ỗ":
					case "ộ":
					case "ơ":
					case "ớ":
					case "ờ":
					case "ợ":
					case "ở":
					case "ỡ":
						s = s.Replace(text, "o");
						break;
					case "Ó":
					case "Ò":
					case "Ỏ":
					case "Õ":
					case "Ọ":
					case "Ô":
					case "Ố":
					case "Ồ":
					case "Ổ":
					case "Ỗ":
					case "Ộ":
					case "Ơ":
					case "Ớ":
					case "Ờ":
					case "Ợ":
					case "Ở":
					case "Ỡ":
						s = s.Replace(text, "O");
						break;
					case "ư":
					case "ứ":
					case "ừ":
					case "ự":
					case "ử":
					case "ữ":
					case "ù":
					case "ú":
					case "ủ":
					case "ũ":
					case "ụ":
						s = s.Replace(text, "u");
						break;
					case "Ư":
					case "Ứ":
					case "Ừ":
					case "Ự":
					case "Ử":
					case "Ữ":
					case "Ù":
					case "Ú":
					case "Ủ":
					case "Ũ":
					case "Ụ":
						s = s.Replace(text, "U");
						break;
					case "ê":
					case "ế":
					case "ề":
					case "ệ":
					case "ể":
					case "ễ":
					case "è":
					case "é":
					case "ẻ":
					case "ẽ":
					case "ẹ":
						s = s.Replace(text, "e");
						break;
					case "Ê":
					case "Ế":
					case "Ề":
					case "Ệ":
					case "Ể":
					case "Ễ":
					case "È":
					case "É":
					case "Ẻ":
					case "Ẽ":
					case "Ẹ":
						s = s.Replace(text, "E");
						break;
					case "í":
					case "ì":
					case "ị":
					case "ỉ":
					case "ĩ":
						s = s.Replace(text, "i");
						break;
					case "Í":
					case "Ì":
					case "Ỉ":
					case "Ĩ":
					case "Ị":
						s = s.Replace(text, "I");
						break;
					case "ý":
					case "ỳ":
					case "ỵ":
					case "ỷ":
					case "ỹ":
						s = s.Replace(text, "y");
						break;
					case "Ý":
					case "Ỳ":
					case "Ỵ":
					case "Ỷ":
					case "Ỹ":
						s = s.Replace(text, "Y");
						break;
					case "đ":
						s = s.Replace(text, "d");
						break;
					case "Đ":
						s = s.Replace(text, "D");
						break;
					}
				}
			}
			return s;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00019068 File Offset: 0x00017268
		public static byte GetPaymentType(string VoteName)
		{
			byte result = 0;
			if (VoteName != null)
			{
				if (!(VoteName == "REG"))
				{
					if (!(VoteName == "ASSIGN"))
					{
						if (!(VoteName == "DRUG"))
						{
							if (!(VoteName == "VT"))
							{
								if (VoteName == "BED")
								{
									result = 4;
								}
							}
							else
							{
								result = 5;
							}
						}
						else
						{
							result = 3;
						}
					}
					else
					{
						result = 2;
					}
				}
				else
				{
					result = 1;
				}
			}
			return result;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000190DC File Offset: 0x000172DC
		public static DataTable LoadExcelDataIntoTable(string fileName, string SheetName)
		{
			DataTable dataTable = new DataTable();
			DataTable result;
			try
			{
				SheetName = SheetName.Replace("[", "").Replace("]", "").Replace("(", "").Replace(")", "").Replace("$", "");
				string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileName + ";Extended Properties=Excel 8.0;";
				OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
				oleDbConnection.Open();
				OleDbCommand selectCommand = new OleDbCommand("SELECT * FROM [" + SheetName + "$]", oleDbConnection);
				new OleDbDataAdapter
				{
					SelectCommand = selectCommand
				}.Fill(dataTable);
				dataTable.TableName = SheetName;
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x040002AD RID: 685
		private static readonly string[] VietnameseSigns = new string[]
		{
			"aAeEoOuUiIdDyY",
			"áàạảãâấầậẩẫăắằặẳẵ",
			"ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
			"éèẹẻẽêếềệểễ",
			"ÉÈẸẺẼÊẾỀỆỂỄ",
			"óòọỏõôốồộổỗơớờợởỡ",
			"ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
			"úùụủũưứừựửữ",
			"ÚÙỤỦŨƯỨỪỰỬỮ",
			"íìịỉĩ",
			"ÍÌỊỈĨ",
			"đ",
			"Đ",
			"ýỳỵỷỹ",
			"ÝỲỴỶỸ"
		};

		// Token: 0x040002AE RID: 686
		private static List<string> lstUnicode = new List<string>
		{
			"â",
			"ă",
			"ấ",
			"ầ",
			"ậ",
			"ẫ",
			"ẩ",
			"ắ",
			"ằ",
			"ẵ",
			"ẳ",
			"ặ",
			"á",
			"à",
			"ả",
			"ã",
			"ạ",
			"Â",
			"Ă",
			"Ấ",
			"Ầ",
			"Ậ",
			"Ẫ",
			"Ẩ",
			"Ắ",
			"Ằ",
			"Ẵ",
			"Ẳ",
			"Ặ",
			"Á",
			"À",
			"Ả",
			"Ã",
			"Ạ",
			"ó",
			"ò",
			"ỏ",
			"õ",
			"ọ",
			"ô",
			"ố",
			"ồ",
			"ổ",
			"ỗ",
			"ộ",
			"ơ",
			"ớ",
			"ờ",
			"ợ",
			"ở",
			"ỡ",
			"Ó",
			"Ò",
			"Ỏ",
			"Õ",
			"Ọ",
			"Ô",
			"Ố",
			"Ồ",
			"Ổ",
			"Ỗ",
			"Ộ",
			"Ơ",
			"Ớ",
			"Ờ",
			"Ợ",
			"Ở",
			"Ỡ",
			"ư",
			"ứ",
			"ừ",
			"ự",
			"ử",
			"ữ",
			"ù",
			"ú",
			"ủ",
			"ũ",
			"ụ",
			"Ư",
			"Ứ",
			"Ừ",
			"Ự",
			"Ử",
			"Ữ",
			"Ù",
			"Ú",
			"Ủ",
			"Ũ",
			"Ụ",
			"ê",
			"ế",
			"ề",
			"ệ",
			"ể",
			"ễ",
			"è",
			"é",
			"ẻ",
			"ẽ",
			"ẹ",
			"Ê",
			"Ế",
			"Ề",
			"Ệ",
			"Ể",
			"Ễ",
			"È",
			"É",
			"Ẻ",
			"Ẽ",
			"Ẹ",
			"í",
			"ì",
			"ị",
			"ỉ",
			"ĩ",
			"Í",
			"Ì",
			"Ỉ",
			"Ĩ",
			"Ị",
			"ý",
			"ỳ",
			"ỵ",
			"ỷ",
			"ỹ",
			"Ý",
			"Ỳ",
			"Ỵ",
			"Ỷ",
			"Ỹ",
			"đ",
			"Đ"
		};

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x0600056A RID: 1386
		private delegate void SetControlPropertyDelegate(Control control, string propertyName, object propertyValue);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x0600056E RID: 1390
		private delegate object MethodInvoker(Control control, string methodName, object[] paramValues);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x06000572 RID: 1394
		private delegate object PropertyGetInvoker(Control control, string propertyName);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x06000576 RID: 1398
		private delegate void PropertySetInvoker(Control control, string propertyName, object value);

		// Token: 0x0200005D RID: 93
		public enum LoadingStatus
		{
			// Token: 0x040002B7 RID: 695
			PreparingSearchCondition,
			// Token: 0x040002B8 RID: 696
			RequestingData,
			// Token: 0x040002B9 RID: 697
			PustDataIntoDataGrid,
			// Token: 0x040002BA RID: 698
			ProcessingDataBeforeUsing,
			// Token: 0x040002BB RID: 699
			PustDataIntoCrystalReport,
			// Token: 0x040002BC RID: 700
			WritetoFile
		}
	}
}
