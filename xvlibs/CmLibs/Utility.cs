using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.ServiceProcess;
using System.Windows.Forms;
using AppType;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using SView;

namespace CmLibs
{
	// Token: 0x02000007 RID: 7
	public class Utility
	{
		// Token: 0x06000007 RID: 7 RVA: 0x000021D4 File Offset: 0x000003D4
		public static string ReplacePatientName(string pname)
		{
			return pname;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021E8 File Offset: 0x000003E8
		public static string Dotrim(string val)
		{
			return val.TrimStart(new char[0]).TrimEnd(new char[0]);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002214 File Offset: 0x00000414
		public static void LoadFontList(ComboBox cboFont)
		{
			try
			{
				foreach (FontFamily fontFamily in FontFamily.Families)
				{
					cboFont.Items.Add(fontFamily.Name);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002270 File Offset: 0x00000470
		public static string getAPPName(AppEnum.AppName _AppName)
		{
			string result;
			switch (_AppName)
			{
			case AppEnum.AppName.XFILM:
				result = "XFILM WORKSTATION";
				break;
			case AppEnum.AppName.XVIEW:
				result = "XVIEW WORKSTATION";
				break;
			case AppEnum.AppName.RISLINK:
				result = "RISLINK WORKSTATION";
				break;
			case AppEnum.AppName.DICOMVIEWER:
				result = "DICOMVIEWER WORKSTATION";
				break;
			case AppEnum.AppName.WORKLIST:
				result = "DICOM WORKLIST";
				break;
			default:
				result = "XFILM WORKSTATION";
				break;
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022D0 File Offset: 0x000004D0
		public static void Try2AlterTable(DataTable dt, string fieldName, Type _type)
		{
			try
			{
				if (dt != null && !dt.Columns.Contains(fieldName))
				{
					dt.Columns.Add(new DataColumn(fieldName, _type));
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002324 File Offset: 0x00000524
		public static void Try2CreateDir(string Dir)
		{
			try
			{
				if (!Directory.Exists(Dir))
				{
					Directory.CreateDirectory(Dir);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002360 File Offset: 0x00000560
		public static void Try2CreateFolder(string filePath)
		{
			string directoryName = Path.GetDirectoryName(filePath);
			try
			{
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Error when try to create folder:" + directoryName + "\n" + ex.Message);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023BC File Offset: 0x000005BC
		public static string GetNeededValues(string source, char seperator, int idx)
		{
			string result;
			try
			{
				string[] array = source.Split(new char[]
				{
					seperator
				});
				if (array.Length >= idx)
				{
					result = array[idx];
				}
				else
				{
					result = source;
				}
			}
			catch
			{
				result = source;
			}
			return result;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000240C File Offset: 0x0000060C
		public static string translateYYYYMMDD2DDMMYYYY(string YYYYMMDD)
		{
			string result;
			try
			{
				result = string.Concat(new string[]
				{
					YYYYMMDD.Substring(6, 2),
					"/",
					YYYYMMDD.Substring(4, 2),
					"/",
					YYYYMMDD.Substring(0, 4)
				});
			}
			catch
			{
				result = YYYYMMDD;
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002474 File Offset: 0x00000674
		public static string MergeValues(string desc, char seperator, string value)
		{
			return desc + seperator + value;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002494 File Offset: 0x00000694
		public static void AutoStartWServices(List<string> lstWServiceNames, bool Start, bool WaitForStatus)
		{
			try
			{
				ServiceController[] services = ServiceController.GetServices();
				foreach (ServiceController serviceController in services)
				{
					if (lstWServiceNames.Contains(serviceController.ServiceName) && ((!Start && serviceController.Status == ServiceControllerStatus.Running) || (Start && (serviceController.Status == ServiceControllerStatus.Stopped || serviceController.Status == ServiceControllerStatus.Paused))))
					{
						try
						{
							if (Start)
							{
								serviceController.Start();
								if (WaitForStatus)
								{
									serviceController.WaitForStatus(ServiceControllerStatus.Running);
								}
							}
							else
							{
								serviceController.Stop();
								if (WaitForStatus)
								{
									serviceController.WaitForStatus(ServiceControllerStatus.Stopped);
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002588 File Offset: 0x00000788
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

		// Token: 0x06000013 RID: 19 RVA: 0x00003008 File Offset: 0x00001208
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

		// Token: 0x06000014 RID: 20 RVA: 0x00003050 File Offset: 0x00001250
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

		// Token: 0x06000015 RID: 21 RVA: 0x000030B8 File Offset: 0x000012B8
		public static void SaveValue2File(string fileName, string value, bool append)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(fileName, append))
				{
					streamWriter.WriteLine(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003120 File Offset: 0x00001320
		public static void SaveValue2File(string fileName, List<string> values, bool append)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(fileName, append))
				{
					foreach (string value in values)
					{
						streamWriter.WriteLine(value);
					}
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000031D0 File Offset: 0x000013D0
		public static void SaveValue2File(string fileName, List<string> values)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(fileName))
				{
					string text = "";
					foreach (string str in values)
					{
						text = text + str + ",";
					}
					if (text.Length > 0)
					{
						text = text.Substring(0, text.Length - 1);
					}
					streamWriter.WriteLine(text);
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000032AC File Offset: 0x000014AC
		public static string GetFirstValueFromFile(string fileName)
		{
			string result;
			try
			{
				if (!File.Exists(fileName))
				{
					result = "";
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(fileName))
					{
						object obj = streamReader.ReadLine();
						if (obj == null)
						{
							result = "";
						}
						else
						{
							result = obj.ToString().Trim();
						}
					}
				}
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003338 File Offset: 0x00001538
		public static List<string> GetAllLinesFromFile(string fileName)
		{
			List<string> list = new List<string>();
			List<string> result;
			try
			{
				if (!File.Exists(fileName))
				{
					result = list;
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(fileName))
					{
						while (streamReader.Peek() > -1)
						{
							string text = streamReader.ReadLine();
							if (Utility.sDbnull(text.Trim(), "") != "")
							{
								list.Add(text);
							}
						}
					}
					result = list;
				}
			}
			catch
			{
				result = list;
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000033E8 File Offset: 0x000015E8
		public static void SaveValue2Lines(List<string> values, string file)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(file, false))
				{
					foreach (string value in values)
					{
						streamWriter.WriteLine(value);
					}
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003498 File Offset: 0x00001698
		public static List<string> GetAllValuesFromFile(string fileName)
		{
			List<string> list = new List<string>();
			List<string> result;
			try
			{
				if (!File.Exists(fileName))
				{
					result = list;
				}
				else
				{
					using (StreamReader streamReader = new StreamReader(fileName))
					{
						string text = streamReader.ReadLine();
						if (text.Trim() == "")
						{
							return list;
						}
						list.Add(text);
					}
					result = list;
				}
			}
			catch
			{
				result = list;
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003530 File Offset: 0x00001730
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

		// Token: 0x0600001D RID: 29 RVA: 0x00003628 File Offset: 0x00001828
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

		// Token: 0x0600001E RID: 30 RVA: 0x00003670 File Offset: 0x00001870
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

		// Token: 0x0600001F RID: 31 RVA: 0x00003730 File Offset: 0x00001930
		public static bool IsCheckConnected(string strservers, string DbName, string users, string password)
		{
			string text = "";
			bool result = false;
			text = text + "packet size=4096;workstation id=" + strservers;
			text = text + ";data source=" + strservers;
			text = text + " ;persist security info=False;initial catalog=" + DbName;
			text = text + ";uid=" + users;
			text = text + ";pwd=" + password;
			OleDbConnection oleDbConnection = new OleDbConnection(text);
			try
			{
				oleDbConnection.Open();
				oleDbConnection.Close();
				oleDbConnection.Dispose();
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000037C8 File Offset: 0x000019C8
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

		// Token: 0x06000021 RID: 33 RVA: 0x00003830 File Offset: 0x00001A30
		public static void AddColumnAlltoDataTable(ref DataTable dt, string SelectedValueName, string DisplayValueName, string FirstValueToDisplay)
		{
			if (dt != null)
			{
				DataRow dataRow = dt.NewRow();
				dataRow[SelectedValueName] = -1;
				dataRow[DisplayValueName] = FirstValueToDisplay;
				if (dt.Columns.Contains("Speciality"))
				{
					dataRow["Speciality"] = 1;
				}
				if (dt.Columns.Contains("SpecMoney"))
				{
					dataRow["SpecMoney"] = 1;
				}
				if (dt.Columns.Contains("Room_Fee"))
				{
					dataRow["Room_Fee"] = 1;
				}
				if (dt.Columns.Contains("Room_Code"))
				{
					dataRow["Room_Code"] = "";
				}
				if (dt.Columns.Contains("IntOrder"))
				{
					dataRow["IntOrder"] = 0;
				}
				if (dt.Columns.Contains("Stock_Type"))
				{
					dataRow["Stock_Type"] = Convert.ToByte("0");
				}
				if (dt.Columns.Contains("iParentRole"))
				{
					dataRow["iParentRole"] = 1;
				}
				if (dt.Columns.Contains("iParentRole"))
				{
					dataRow["iParentRole"] = 1;
				}
				if (dt.Columns.Contains("fp_sbranchID"))
				{
					dataRow["fp_sbranchID"] = globalVariables.Branch_ID;
				}
				if (dt.Columns.Contains("StaffType_ID"))
				{
					dataRow["StaffType_ID"] = 1;
				}
				if (dt.Columns.Contains("Department_ID"))
				{
					dataRow["Department_ID"] = -1;
				}
				if (dt.Columns.Contains("Rank_ID"))
				{
					dataRow["Rank_ID"] = 1;
				}
				if (dt.Columns.Contains("Status"))
				{
					dataRow["Status"] = 1;
				}
				if (dt.Columns.Contains("Speciality"))
				{
					dataRow["Speciality"] = 1;
				}
				if (dt.Columns.Contains("Dept_Type"))
				{
					dataRow["Dept_Type"] = 0;
				}
				if (dt.Columns.Contains("Parent_ID"))
				{
					dataRow["Parent_ID"] = 0;
				}
				if (dt.Columns.Contains("Stock_Code"))
				{
					dataRow["Stock_Code"] = "";
				}
				if (dt.Columns.Contains("Stock_Nature"))
				{
					dataRow["Stock_Nature"] = 0;
				}
				if (dt.Columns.Contains("DrugType_Code"))
				{
					dataRow["DrugType_Code"] = "VT";
				}
				if (dt.Columns.Contains("Insurance_Level"))
				{
					dataRow["Insurance_Level"] = 0;
				}
				if (dt.Columns.Contains("View_Type"))
				{
					dataRow["View_Type"] = 0;
				}
				if (dt.Columns.Contains("intOrder"))
				{
					dataRow["intOrder"] = 0;
				}
				if (dt.Columns.Contains("DiscountCorrectLine"))
				{
					dataRow["DiscountCorrectLine"] = 0;
				}
				if (dt.Columns.Contains("ObjectType_Type"))
				{
					dataRow["ObjectType_Type"] = 0;
				}
				dt.Rows.Add(dataRow);
				dt.AcceptChanges();
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003C7C File Offset: 0x00001E7C
		public static void AddColumnAlltoUserDataTable(ref DataTable dt, string SelectedValueName, string FirstValueToDisplay)
		{
			if (dt != null)
			{
				DataRow dataRow = dt.NewRow();
				dataRow[SelectedValueName] = FirstValueToDisplay;
				if (dt.Columns.Contains("FP_sBranchID"))
				{
					dataRow["FP_sBranchID"] = "";
				}
				dt.Rows.Add(dataRow);
				dt.AcceptChanges();
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003CE8 File Offset: 0x00001EE8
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

		// Token: 0x06000024 RID: 36 RVA: 0x00003D8C File Offset: 0x00001F8C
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
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003DC8 File Offset: 0x00001FC8
		public static void SetMessage(Label lblMsg, string Message, bool isErr)
		{
			lblMsg.Text = Message;
			lblMsg.Visible = isErr;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003DDC File Offset: 0x00001FDC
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

		// Token: 0x06000027 RID: 39 RVA: 0x00003E14 File Offset: 0x00002014
		public static byte ByteDbnull(object obj, object defaultval)
		{
			byte result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToByte(defaultval);
			}
			else
			{
				result = Convert.ToByte(obj);
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003E50 File Offset: 0x00002050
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

		// Token: 0x06000029 RID: 41 RVA: 0x00003E8C File Offset: 0x0000208C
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

		// Token: 0x0600002A RID: 42 RVA: 0x00003F2C File Offset: 0x0000212C
		public static bool NumbersOnly(char pstrChar, TextBox oTextBox)
		{
			return pstrChar.ToString() != "\b" && (!Utility.IsNumeric(pstrChar) && !Utility.IsNumeric(pstrChar.ToString() + oTextBox.Text));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003F88 File Offset: 0x00002188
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

		// Token: 0x0600002C RID: 44 RVA: 0x00003FE0 File Offset: 0x000021E0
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

		// Token: 0x0600002D RID: 45 RVA: 0x00004188 File Offset: 0x00002388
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

		// Token: 0x0600002E RID: 46 RVA: 0x00004318 File Offset: 0x00002518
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

		// Token: 0x0600002F RID: 47 RVA: 0x00004484 File Offset: 0x00002684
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

		// Token: 0x06000030 RID: 48 RVA: 0x000045EC File Offset: 0x000027EC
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

		// Token: 0x06000031 RID: 49 RVA: 0x00004630 File Offset: 0x00002830
		public static string GetComputerName()
		{
			return Environment.MachineName;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004648 File Offset: 0x00002848
		public static string GetAccountName()
		{
			return Environment.UserName;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004660 File Offset: 0x00002860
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

		// Token: 0x06000034 RID: 52 RVA: 0x0000469C File Offset: 0x0000289C
		public static bool IsNumeric(object Value)
		{
			return Information.IsNumeric(Value);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000046B4 File Offset: 0x000028B4
		public static bool NumbersOnly(char newChar, string CurrentString)
		{
			return newChar.ToString() != "\b" && (!Utility.IsNumeric(newChar.ToString()) && !Utility.IsNumeric(newChar.ToString() + CurrentString));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000470C File Offset: 0x0000290C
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

		// Token: 0x06000037 RID: 55 RVA: 0x00004810 File Offset: 0x00002A10
		public static void UpdateFieldValue(DataRow dr, string fieldName, object value)
		{
			try
			{
				if (dr != null && dr.Table != null && dr.Table.Columns.Contains(fieldName))
				{
					dr[fieldName] = value;
					dr.Table.AcceptChanges();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004878 File Offset: 0x00002A78
		public static void SetDataSourceForDataGridView(GridEX varDataGridView, DataTable DataSource, bool AutogeneratedColumns, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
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
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004974 File Offset: 0x00002B74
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

		// Token: 0x0600003A RID: 58 RVA: 0x000049BC File Offset: 0x00002BBC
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

		// Token: 0x0600003B RID: 59 RVA: 0x00004A40 File Offset: 0x00002C40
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

		// Token: 0x0600003C RID: 60 RVA: 0x00004A84 File Offset: 0x00002C84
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

		// Token: 0x0600003D RID: 61 RVA: 0x00004ABC File Offset: 0x00002CBC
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

		// Token: 0x0600003E RID: 62 RVA: 0x00004B78 File Offset: 0x00002D78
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

		// Token: 0x0600003F RID: 63 RVA: 0x00004C9C File Offset: 0x00002E9C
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
						if (dataRow.Table.Columns.Contains(dataColumn.ColumnName))
						{
							dataRow[dataColumn.ColumnName] = SourceRow[dataColumn.ColumnName];
						}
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

		// Token: 0x06000040 RID: 64 RVA: 0x00004D84 File Offset: 0x00002F84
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

		// Token: 0x06000041 RID: 65 RVA: 0x00004E58 File Offset: 0x00003058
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

		// Token: 0x06000042 RID: 66 RVA: 0x00004EF8 File Offset: 0x000030F8
		public static Exception NewException(string ExMsg)
		{
			return new Exception(ExMsg);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004F10 File Offset: 0x00003110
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

		// Token: 0x06000044 RID: 68 RVA: 0x00004F50 File Offset: 0x00003150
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

		// Token: 0x06000045 RID: 69 RVA: 0x00004F78 File Offset: 0x00003178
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

		// Token: 0x06000046 RID: 70 RVA: 0x00004FA0 File Offset: 0x000031A0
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

		// Token: 0x06000047 RID: 71 RVA: 0x00004FCC File Offset: 0x000031CC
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

		// Token: 0x06000048 RID: 72 RVA: 0x00004FF8 File Offset: 0x000031F8
		public static string CorrectStringValue(string obj)
		{
			return obj.Replace("'", "''");
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000501C File Offset: 0x0000321C
		public static bool AcceptQuestion(string msg, string title, bool YesNoOrOKCancel)
		{
			return MessageBox.Show(msg, title, YesNoOrOKCancel ? MessageBoxButtons.YesNo : MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == (YesNoOrOKCancel ? DialogResult.Yes : DialogResult.OK);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005055 File Offset: 0x00003255
		public static void ShowMsg(string Message)
		{
			MessageBox.Show(Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00005068 File Offset: 0x00003268
		public static bool Try2copyfile(string sourcefile, string desfile, bool overwritten)
		{
			bool result;
			try
			{
				Utility.Try2CreateFolder(desfile);
				File.Copy(sourcefile, desfile, overwritten);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000050A4 File Offset: 0x000032A4
		public static void ShowMsg(string Message, string Title)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000050B2 File Offset: 0x000032B2
		public static void ShowMsg(string Message, string Title, MessageBoxIcon Icon)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, Icon);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000050C0 File Offset: 0x000032C0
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
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00005108 File Offset: 0x00003308
		public static string sDbnull(object obj, object DefaultVal)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = DefaultVal.ToString();
			}
			else
			{
				result = Utility.Dotrim(obj.ToString());
			}
			return result;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00005148 File Offset: 0x00003348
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

		// Token: 0x06000051 RID: 81 RVA: 0x0000517C File Offset: 0x0000337C
		public static string sDbnull(object obj)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = string.Empty;
			}
			else
			{
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000051B4 File Offset: 0x000033B4
		public static float fDbnull(object obj)
		{
			float result;
			if (obj == null || obj == DBNull.Value)
			{
				result = 0f;
			}
			else
			{
				result = Convert.ToSingle(obj);
			}
			return result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000051EC File Offset: 0x000033EC
		public static void FocusAndSelectAll(TextBox txt)
		{
			txt.Focus();
			txt.SelectAll();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00005200 File Offset: 0x00003400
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

		// Token: 0x06000055 RID: 85 RVA: 0x000052B4 File Offset: 0x000034B4
		public static string GetYYMMDDHHMMSS(DateTime dtp)
		{
			return string.Concat(new string[]
			{
				Strings.Right(dtp.Year.ToString(), 2),
				dtp.Month.ToString().PadLeft(2, '0'),
				dtp.Day.ToString().PadLeft(2, '0'),
				dtp.Hour.ToString().PadLeft(2, '0'),
				dtp.Minute.ToString().PadLeft(2, '0'),
				dtp.Second.ToString().PadLeft(2, '0')
			});
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00005370 File Offset: 0x00003570
		public static void ResetEntity(ref DataTable Entity)
		{
			if (Entity != null)
			{
				Entity.Rows.Clear();
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00005398 File Offset: 0x00003598
		public static void ResetEntity(ref DataSet Entity)
		{
			if (Entity != null)
			{
				Entity.Tables.Clear();
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000053C0 File Offset: 0x000035C0
		public static string FormatCurrecy()
		{
			return "{0:0,0}";
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000053D8 File Offset: 0x000035D8
		public static void FormatCurrencyHIS(TextBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
			}
			txtBox.Select(txtBox.Text.Length, 0);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005444 File Offset: 0x00003644
		public static void FormatCurrencyHIS(Label lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000549C File Offset: 0x0000369C
		public static void FormatCurrencyHIS(ToolStripStatusLabel lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000054F4 File Offset: 0x000036F4
		public static void FormatCurrencyHIS(ToolStripLabel lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000554C File Offset: 0x0000374C
		public static string CorrectParameterNameOfOleDbServer(string ParameterName)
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

		// Token: 0x0600005E RID: 94 RVA: 0x0000558C File Offset: 0x0000378C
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

		// Token: 0x0600005F RID: 95 RVA: 0x000055C4 File Offset: 0x000037C4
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
			catch (System.TimeoutException ex)
			{
				throw new Exception("Could not start MSDTC");
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000562C File Offset: 0x0000382C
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

		// Token: 0x06000061 RID: 97 RVA: 0x00005694 File Offset: 0x00003894
		public static void DisabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = false;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000056A7 File Offset: 0x000038A7
		public static void EnabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = true;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000056BA File Offset: 0x000038BA
		public static void DisabledTextBox(TextBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000056D1 File Offset: 0x000038D1
		public static void EnabledTextBox(TextBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000056E8 File Offset: 0x000038E8
		public static void DisabledComboBox(ComboBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000056FF File Offset: 0x000038FF
		public static void EnabledComboBox(ComboBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00005718 File Offset: 0x00003918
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

		// Token: 0x06000068 RID: 104 RVA: 0x00005754 File Offset: 0x00003954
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

		// Token: 0x06000069 RID: 105 RVA: 0x0000578C File Offset: 0x0000398C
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

		// Token: 0x0600006A RID: 106 RVA: 0x000057C4 File Offset: 0x000039C4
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

		// Token: 0x0600006B RID: 107 RVA: 0x00005828 File Offset: 0x00003A28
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

		// Token: 0x0600006C RID: 108 RVA: 0x00005864 File Offset: 0x00003A64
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

		// Token: 0x0600006D RID: 109 RVA: 0x000058A0 File Offset: 0x00003AA0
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

		// Token: 0x0600006E RID: 110 RVA: 0x000058EC File Offset: 0x00003AEC
		public static int Int32Dbnull(object obj, object DefaultVal)
		{
			int result;
			if (obj == null || obj == DBNull.Value || !Utility.IsNumeric(obj))
			{
				result = Convert.ToInt32(DefaultVal);
			}
			else
			{
				result = Convert.ToInt32(Utility.DecimaltoDbnull(obj));
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00005930 File Offset: 0x00003B30
		public static float fDbnull(object obj, object DefaultVal)
		{
			float result;
			if (obj == null || obj == DBNull.Value)
			{
				result = Convert.ToSingle(DefaultVal);
			}
			else
			{
				result = Convert.ToSingle(obj);
			}
			return result;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000596C File Offset: 0x00003B6C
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

		// Token: 0x06000071 RID: 113 RVA: 0x000059AC File Offset: 0x00003BAC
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

		// Token: 0x06000072 RID: 114 RVA: 0x000059EC File Offset: 0x00003BEC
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

		// Token: 0x06000073 RID: 115 RVA: 0x00005A2C File Offset: 0x00003C2C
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

		// Token: 0x06000074 RID: 116 RVA: 0x00005A68 File Offset: 0x00003C68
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

		// Token: 0x06000075 RID: 117 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public static int GetMinute(DateTime _time)
		{
			return _time.Hour * 60 + _time.Minute;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00005AC8 File Offset: 0x00003CC8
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

		// Token: 0x06000077 RID: 119 RVA: 0x00005B5E File Offset: 0x00003D5E
		public static void SetValueForGridColumn(DataGridView grdList, string ColumnName, int RowIndex, object objValue)
		{
			grdList[ColumnName, RowIndex].Value = objValue;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00005B70 File Offset: 0x00003D70
		public static string GetValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return Utility.sDbnull(grdList[ColumnName, RowIndex].Value);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00005B94 File Offset: 0x00003D94
		public static object GetObjectValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return grdList[ColumnName, RowIndex].Value;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005BB4 File Offset: 0x00003DB4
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
					if (cbo.SelectedValue.ToString() == Value)
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00005C24 File Offset: 0x00003E24
		public static int GetSelectedIndexUseTextCompare(ComboBox cbo, string Value)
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
					if (Utility.Dotrim(cbo.Text).ToUpper() == Utility.Dotrim(Value).ToUpper())
					{
						return i;
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00005CA4 File Offset: 0x00003EA4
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

		// Token: 0x0600007D RID: 125 RVA: 0x00005D24 File Offset: 0x00003F24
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

		// Token: 0x0600007E RID: 126 RVA: 0x00005DC3 File Offset: 0x00003FC3
		public static void CreateMessage(Label obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00005DD8 File Offset: 0x00003FD8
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

		// Token: 0x06000080 RID: 128 RVA: 0x00005EAC File Offset: 0x000040AC
		public static bool CompareDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Parse(pv_sDate2, new CultureInfo("vi-VN")) >= DateTime.Parse(pv_sDate1, new CultureInfo("vi-VN"));
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00005EF4 File Offset: 0x000040F4
		public static bool CompareToDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Compare(Convert.ToDateTime(pv_sDate1), Convert.ToDateTime(pv_sDate2)) > 0;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00005F20 File Offset: 0x00004120
		public static bool CompareEqualToDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Compare(Convert.ToDateTime(pv_sDate1), Convert.ToDateTime(pv_sDate2)) >= 0;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00005F4C File Offset: 0x0000414C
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

		// Token: 0x06000084 RID: 132 RVA: 0x00005FB4 File Offset: 0x000041B4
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

		// Token: 0x06000085 RID: 133 RVA: 0x00006084 File Offset: 0x00004284
		public static DateTime ConvertDate(string pv_sDate)
		{
			return DateTime.ParseExact(pv_sDate, "dd/MM/yyyy", new CultureInfo("vi-VN", false));
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000060AC File Offset: 0x000042AC
		public static void WaitNow(Control _me)
		{
			_me.Cursor = Cursors.WaitCursor;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000060BB File Offset: 0x000042BB
		public static void DefaultNow(Control _me)
		{
			_me.Cursor = Cursors.Default;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000060CC File Offset: 0x000042CC
		public static string GetYYYYMMDD(DateTime tDate)
		{
			return tDate.Year.ToString() + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00006130 File Offset: 0x00004330
		public static string GetYYMMDD(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2) + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000619C File Offset: 0x0000439C
		public static string GetHHMM(DateTime tDate)
		{
			return Strings.Right("0" + tDate.Hour.ToString(), 2) + ":" + Strings.Right("0" + tDate.Minute.ToString(), 2);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000061F8 File Offset: 0x000043F8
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

		// Token: 0x0600008C RID: 140 RVA: 0x0000626C File Offset: 0x0000446C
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

		// Token: 0x0600008D RID: 141 RVA: 0x000062F8 File Offset: 0x000044F8
		public static void ResetProgressBar(ProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00006323 File Offset: 0x00004523
		public static void ResetToolTipProgressBar(ToolStripProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00006350 File Offset: 0x00004550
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

		// Token: 0x06000090 RID: 144 RVA: 0x00006388 File Offset: 0x00004588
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

		// Token: 0x06000091 RID: 145 RVA: 0x000063C8 File Offset: 0x000045C8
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

		// Token: 0x06000092 RID: 146 RVA: 0x0000643C File Offset: 0x0000463C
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

		// Token: 0x06000093 RID: 147 RVA: 0x00006484 File Offset: 0x00004684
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

		// Token: 0x06000094 RID: 148 RVA: 0x000064F4 File Offset: 0x000046F4
		public static void ShowMsgBox(string MsgCode)
		{
			if (!File.Exists(Application.StartupPath + "\\SysMsg.XML"))
			{
				Utility.ShowMsg("File not found:" + Application.StartupPath + "\\SysMsg.XML");
			}
			else
			{
				DataSet dataSet = new DataSet();
				dataSet.ReadXml(Application.StartupPath + "\\SysMsg.XML");
				if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
				{
					Utility.ShowMsg("File is empty or not valid:" + Application.StartupPath + "\\SysMsg.XML");
				}
				else
				{
					DataRow[] array = dataSet.Tables[0].Select("Msg_Code='" + MsgCode + "'");
					if (array.GetLength(0) <= 0)
					{
						Utility.ShowMsg("MsgCode not found: " + MsgCode.ToString());
					}
					else
					{
						string text = Utility.sDbnull(array[0]["VnMsg_Content"], "Message content is empty");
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
						Utility.ShowMsg("UI language is not determined. Pls contact Author for more information");
					}
				}
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000066EC File Offset: 0x000048EC
		public static bool AcceptQuestion(string MsgCode)
		{
			bool result;
			if (!File.Exists(Application.StartupPath + "\\SysMsg.XML"))
			{
				Utility.ShowMsg("File not found:" + Application.StartupPath + "\\SysMsg.XML");
				result = false;
			}
			else
			{
				DataSet dataSet = new DataSet();
				dataSet.ReadXml(Application.StartupPath + "\\SysMsg.XML");
				if (dataSet == null || dataSet.Tables.Count <= 0 || dataSet.Tables[0].Rows.Count <= 0)
				{
					Utility.ShowMsg("File is empty or not valid:" + Application.StartupPath + "\\SysMsg.XML");
					result = false;
				}
				else
				{
					DataRow[] array = dataSet.Tables[0].Select("Msg_Code='" + MsgCode + "'");
					if (array.GetLength(0) <= 0)
					{
						Utility.ShowMsg("MsgCode not found: " + MsgCode.ToString());
						result = false;
					}
					else
					{
						string text = Utility.sDbnull(array[0]["VnMsg_Content"], "Message content is empty");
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
						Utility.ShowMsg("Can not determine UI language. Pls contact with Admin");
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00006918 File Offset: 0x00004B18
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

		// Token: 0x06000097 RID: 151 RVA: 0x00006A54 File Offset: 0x00004C54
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

		// Token: 0x06000098 RID: 152 RVA: 0x00006AD0 File Offset: 0x00004CD0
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

		// Token: 0x06000099 RID: 153 RVA: 0x00006B44 File Offset: 0x00004D44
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

		// Token: 0x0600009A RID: 154 RVA: 0x00006B88 File Offset: 0x00004D88
		public static string sGetConditionFromDelegate(string sDelegateUser)
		{
			string text = "";
			string[] array = sDelegateUser.Split(new char[]
			{
				','
			});
			for (int i = 0; i <= array.Length - 1; i++)
			{
				text = text + " UCASE(CreatedBy)='" + array[i].ToString().ToUpper() + "' OR ";
			}
			if (text != "")
			{
				text = text.Substring(0, text.LastIndexOf("OR "));
				text = " AND ( " + text + " ) ";
			}
			return text;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00006C2C File Offset: 0x00004E2C
		public static string sGetConditionFromDelegate(ArrayList ArrDelegateUser)
		{
			string text = "";
			for (int i = 0; i <= ArrDelegateUser.Count - 1; i++)
			{
				text = text + " UCASE(CreatedBy)='" + ArrDelegateUser[i].ToString().ToUpper() + "' OR ";
			}
			if (text != "")
			{
				text = text.Substring(0, text.LastIndexOf("OR "));
				text = " AND ( " + text + " ) ";
			}
			return text;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00006CBC File Offset: 0x00004EBC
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

		// Token: 0x0600009D RID: 157 RVA: 0x00006D18 File Offset: 0x00004F18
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

		// Token: 0x0600009E RID: 158 RVA: 0x00006DCC File Offset: 0x00004FCC
		public static string sGetName(string pv_sTableName, string FieldToTake, string pv_sFieldName, int pv_ID)
		{
			string result;
			try
			{
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new object[]
				{
					"SELECT ",
					FieldToTake,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sFieldName,
					"=",
					pv_ID
				}), globalVariables.OleDbConnection);
				DataTable dataTable = new DataTable();
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x0600009F RID: 159 RVA: 0x00006E98 File Offset: 0x00005098
		public static string GetHosStatus(byte HosStatus)
		{
			string result = "Ngoại trú";
			if (Convert.ToInt32(HosStatus) == 2)
			{
				result = "Xuất viện";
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

		// Token: 0x060000A0 RID: 160 RVA: 0x00006EF4 File Offset: 0x000050F4
		public static DateTime getSysDate()
		{
			DateTime result;
			try
			{
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT GETDATE()", globalVariables.OleDbConnection);
				DataTable dataTable = new DataTable();
				oleDbDataAdapter.Fill(dataTable);
				result = Convert.ToDateTime(dataTable.Rows[0][0]);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy thời gian của hệ thống");
				result = DateTime.Now;
			}
			return result;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00006F64 File Offset: 0x00005164
		public static void CreateMessage(ToolStripStatusLabel obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00006F78 File Offset: 0x00005178
		public static string sGetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string result;
			try
			{
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new string[]
				{
					"SELECT ",
					pv_sFieldName,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sCondition
				}), globalVariables.OleDbConnection);
				DataTable dataTable = new DataTable();
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000A3 RID: 163 RVA: 0x00007030 File Offset: 0x00005230
		public static DataRow drGetDatarow(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			DataRow result;
			try
			{
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new string[]
				{
					"SELECT ",
					pv_sFieldName,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sCondition
				}), globalVariables.OleDbConnection);
				DataTable dataTable = new DataTable();
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000A4 RID: 164 RVA: 0x000070D8 File Offset: 0x000052D8
		public static int getNextMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.OleDbConnection);
			int result;
			try
			{
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000A5 RID: 165 RVA: 0x0000718C File Offset: 0x0000538C
		public static int getNextMaxID(string pv_sFieldName, string pv_sTableName, short Val)
		{
			DataTable dataTable = new DataTable();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new object[]
			{
				"SELECT MAX(",
				pv_sFieldName,
				") FROM ",
				pv_sTableName,
				" where Parent_ID=",
				Val
			}), globalVariables.OleDbConnection);
			int result;
			try
			{
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000A6 RID: 166 RVA: 0x0000726C File Offset: 0x0000546C
		public static int getCurrentMaxID(string pv_sFieldName, string pv_sTableName, AppEnum.DataBaseType dbType)
		{
			int result;
			try
			{
				DataTable dataTable = new DataTable();
				if (dbType == AppEnum.DataBaseType.OLEDB)
				{
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.OleDbConnection);
					oleDbDataAdapter.Fill(dataTable);
				}
				else if (dbType == AppEnum.DataBaseType.SQLSERVER)
				{
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.SqlConn);
					sqlDataAdapter.Fill(dataTable);
				}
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

		// Token: 0x060000A7 RID: 167 RVA: 0x00007368 File Offset: 0x00005568
		public static int getCurrentMaxID(string pv_sFieldName, string pv_sTableName)
		{
			int result;
			try
			{
				DataTable dataTable = new DataTable();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalVariables.OleDbConnection);
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000A8 RID: 168 RVA: 0x0000741C File Offset: 0x0000561C
		public static bool bIsExisted(string pv_sTableName, string pv_sFieldName, object pv_objValue, bool pv_bIsDigit)
		{
			bool result;
			try
			{
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new string[]
				{
					"SELECT * FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sFieldName,
					Utility.sGetCondition(pv_objValue, pv_bIsDigit)
				}), globalVariables.OleDbConnection);
				DataSet dataSet = new DataSet();
				oleDbDataAdapter.Fill(dataSet, pv_sTableName);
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

		// Token: 0x060000A9 RID: 169 RVA: 0x000074CC File Offset: 0x000056CC
		public static bool bIsExisted(string pv_sTableName, string sCondition)
		{
			bool result;
			try
			{
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT 1 FROM " + pv_sTableName + " WHERE " + sCondition, globalVariables.OleDbConnection);
				DataSet dataSet = new DataSet();
				oleDbDataAdapter.Fill(dataSet, pv_sTableName);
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

		// Token: 0x060000AA RID: 170 RVA: 0x00007558 File Offset: 0x00005758
		public static string sGetCondition(object pv_objValue, bool pv_bIsDigit)
		{
			string result;
			if (pv_bIsDigit)
			{
				result = " =" + Utility.Int32Dbnull(pv_objValue);
			}
			else
			{
				result = " ='" + Utility.sDbnull(pv_objValue) + "'";
			}
			return result;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000075A4 File Offset: 0x000057A4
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

		// Token: 0x060000AC RID: 172 RVA: 0x000075F8 File Offset: 0x000057F8
		public static string GetCheckedID(DataTable dt, string colFilter, string colID)
		{
			string text = "-1";
			foreach (DataRow dataRow in dt.Select(colFilter))
			{
				text = text + "," + dataRow[colID].ToString();
			}
			return text;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00007654 File Offset: 0x00005854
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

		// Token: 0x060000AE RID: 174 RVA: 0x000076F8 File Offset: 0x000058F8
		public static string findFirstCharacter(string yymmdd)
		{
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select max(Left(RegNo+'0',1)) from TBL_REGSERVICE where RIGHT('000'+REGNO,3)<='999' AND RIGHT(LEFT(REGNO+'0000000',7),6)='" + yymmdd + "'", globalVariables.OleDbConnection);
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000AF RID: 175 RVA: 0x0000781C File Offset: 0x00005A1C
		private static string CharacterFound(string C, string CYYMMDD)
		{
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("select 1 from TBL_REGSERVICE where RIGHT('000'+REGNO,3)='999' AND LEFT(REGNO+'0000000',7)='" + CYYMMDD + "'", globalVariables.OleDbConnection);
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000B0 RID: 176 RVA: 0x0000792C File Offset: 0x00005B2C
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
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, globalVariables.OleDbConnection);
			DataTable dataTable = new DataTable();
			object result;
			try
			{
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000B1 RID: 177 RVA: 0x000079F0 File Offset: 0x00005BF0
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

		// Token: 0x060000B2 RID: 178 RVA: 0x00007AA0 File Offset: 0x00005CA0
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

		// Token: 0x060000B3 RID: 179 RVA: 0x00007B4C File Offset: 0x00005D4C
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

		// Token: 0x060000B4 RID: 180 RVA: 0x00007C78 File Offset: 0x00005E78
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

		// Token: 0x060000B5 RID: 181 RVA: 0x00007D9C File Offset: 0x00005F9C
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
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, globalVariables.OleDbConnection);
			DataTable dataTable = new DataTable();
			DataRow[] result;
			try
			{
				oleDbDataAdapter.Fill(dataTable);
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

		// Token: 0x060000B6 RID: 182 RVA: 0x00007E58 File Offset: 0x00006058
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
							Utility.SetField(type2, "gv_StaffID", globalVariables.gv_StaffID);
							break;
						case "Branch_Address":
							Utility.SetField(type2, "Branch_Address", globalVariables.Branch_Address);
							break;
						case "IsAdmin":
							Utility.SetField(type2, "IsAdmin", globalVariables.IsAdminLogin);
							break;
						case "gv_sStaffName":
							Utility.SetField(type2, "gv_sStaffName", globalVariables.gv_sStaffName);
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
						case "globalVariables.OleDbConnection":
							Utility.SetField(type2, "globalVariables.OleDbConnection", globalVariables.OleDbConnection);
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
						IL_2F3:
						j++;
						continue;
						goto IL_2F3;
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.ToString(), MsgBoxStyle.Exclamation, "DVC");
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000081C8 File Offset: 0x000063C8
		public static int GetValueOfField(string pv_sFieldName, string pv_sTableName, string Condition)
		{
			DataTable dataTable = new DataTable();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new string[]
			{
				"SELECT ",
				pv_sFieldName,
				" FROM ",
				pv_sTableName,
				" where ",
				Condition
			}), globalVariables.OleDbConnection);
			int result;
			try
			{
				oleDbDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = Utility.Int32Dbnull(dataTable.Rows[0][0]);
				}
				else
				{
					result = -11;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = -1;
			}
			return result;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00008288 File Offset: 0x00006488
		public static string GetFilePathWithoutExtension(string filename)
		{
			return Path.GetDirectoryName(filename) + "\\" + Path.GetFileNameWithoutExtension(filename);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000082B0 File Offset: 0x000064B0
		public static string GetFileNameWithCustomExtension(string filename, string extension)
		{
			return Path.GetDirectoryName(filename) + "\\" + Path.GetFileNameWithoutExtension(filename) + extension;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000082DC File Offset: 0x000064DC
		public static ActionResult DeleteValueFromTable(string TableName, string Condition)
		{
			ActionResult result;
			try
			{
				string sql = "DELETE FROM " + TableName + " WHERE " + Condition;
				if (DataAccess.ExecuteNonQuery(globalVariables.OleDbConnection, CommandType.Text, sql) > 0)
				{
					result = ActionResult.Success;
				}
				else
				{
					result = ActionResult.Error;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = ActionResult.Exception;
			}
			return result;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00008344 File Offset: 0x00006544
		public static void try2OpenFile(string fileName)
		{
			try
			{
				Process.Start(fileName);
			}
			catch
			{
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00008374 File Offset: 0x00006574
		public static void CatchException(Exception ex)
		{
			if (globalVariables.IsAdmin)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000083A0 File Offset: 0x000065A0
		public static void CatchException(string warning, Exception ex)
		{
			if (globalVariables.IsAdmin)
			{
				Utility.ShowMsg(warning + "\n" + ex.ToString());
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000083D8 File Offset: 0x000065D8
		public static void OpenProcess(string appName)
		{
			try
			{
				Process.Start(appName);
			}
			catch
			{
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00008408 File Offset: 0x00006608
		public static void KillProcess(string appName)
		{
			try
			{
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

		// Token: 0x060000C0 RID: 192 RVA: 0x00008450 File Offset: 0x00006650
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

		// Token: 0x02000008 RID: 8
		public enum LoadingStatus
		{
			// Token: 0x04000021 RID: 33
			PreparingSearchCondition,
			// Token: 0x04000022 RID: 34
			RequestingData,
			// Token: 0x04000023 RID: 35
			PustDataIntoDataGrid,
			// Token: 0x04000024 RID: 36
			ProcessingDataBeforeUsing,
			// Token: 0x04000025 RID: 37
			PustDataIntoCrystalReport,
			// Token: 0x04000026 RID: 38
			WritetoFile
		}
	}
}
