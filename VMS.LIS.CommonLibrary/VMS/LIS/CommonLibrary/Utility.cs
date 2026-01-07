using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Mabry.Windows.Forms.Barcode;
using Microsoft.VisualBasic;
using SubSonic;
using VMS.LIS.Model;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000032 RID: 50
	public class Utility
	{
		// Token: 0x06000079 RID: 121 RVA: 0x000036D8 File Offset: 0x000018D8
		public static void ProcessNormalResult(ref DataTable dt, string testResult, string normalLevel, object lowValue, object hightValue, object normalValue, string flag, bool forVd)
		{
			try
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add("NE");
				arrayList.Add("POS");
				if (!dt.Columns.Contains(flag))
				{
					dt.Columns.Add(flag);
				}
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (forVd)
					{
						string text = dataRow["Test_Name"].ToString().ToUpper();
						if (!text.Contains("HIV") & !text.Contains("HCV") & !text.Contains("HBS"))
						{
							continue;
						}
					}
					string text2 = dataRow[normalLevel].ToString().Trim();
					if (!(text2 == ""))
					{
						text2 = text2.Replace("≤", "<=");
						text2 = text2.Replace("≥", ">=");
						while (text2.IndexOf(" ") > 0)
						{
							text2 = text2.Replace(" ", "");
						}
						while (text2.IndexOf(",") > 0)
						{
							text2 = text2.Replace(",", ".");
						}
						try
						{
							int num = Convert.ToInt32(text2);
							text2 = string.Format("{0}-{0}", text2);
						}
						catch (Exception ex)
						{
						}
						try
						{
							string text3 = dataRow[testResult].ToString();
							if (text3.Contains("-"))
							{
								text3 = text3.Split(new char[]
								{
									'-'
								}).ToString();
							}
							text3 = text3.Replace("≤", "<=");
							text3 = text3.Replace("≥", ">=");
							if (text3 == ">1000")
							{
								text3 = ">1000";
							}
							while (text3.IndexOf(" ") > 0)
							{
								text3 = text3.Replace(" ", "");
							}
							if (string.IsNullOrEmpty(text3) | string.IsNullOrEmpty(text2) | text3.ToString().Trim().ToUpper() == text2.ToUpper())
							{
								dataRow[flag] = "";
							}
							else if (text2.ToUpper().StartsWith("NEG") | text2.ToUpper().StartsWith("Âm") | text2.ToUpper().StartsWith("Am"))
							{
								bool flag2 = text3.StartsWith("ÂM");
								bool flag3 = text3.StartsWith("AM");
								bool flag4 = text3.StartsWith("NEG");
								if (flag2 || flag3 || flag4)
								{
									dataRow[flag] = normalValue;
								}
								else
								{
									dataRow[flag] = hightValue;
								}
							}
							else if (text2.ToUpper().StartsWith("POS") | text2.ToUpper().StartsWith("DƯƠ") | text2.ToUpper().StartsWith("DUO"))
							{
								bool flag2 = text3.StartsWith("POS");
								bool flag3 = text3.StartsWith("DƯƠ");
								bool flag4 = text3.StartsWith("DUO");
								if (flag2 || flag3 || flag4)
								{
									dataRow[flag] = normalValue;
								}
								else
								{
									dataRow[flag] = lowValue;
								}
							}
							else if (Information.IsNumeric(text3))
							{
								dataRow[flag] = normalValue;
								double num2 = Convert.ToDouble(text3);
								if (text2.IndexOf("-") > 0)
								{
									string[] array = text2.Split(new char[]
									{
										'-'
									});
									double num3 = Convert.ToDouble(array[0]);
									double num4 = Convert.ToDouble(array[1]);
									bool flag2 = num2 >= num3;
									bool flag3 = num2 <= num4;
									if (!flag2)
									{
										dataRow[flag] = lowValue;
									}
									if (!flag3)
									{
										dataRow[flag] = hightValue;
									}
								}
								else if (text2.IndexOf("<=") >= 0)
								{
									double num3 = double.MinValue;
									double num4 = Convert.ToDouble(text2.Substring(2));
									bool flag2 = num2 >= num3;
									bool flag3 = num2 <= num4;
									if (!flag2)
									{
										dataRow[flag] = lowValue;
									}
									if (!flag3)
									{
										dataRow[flag] = hightValue;
									}
								}
								else if (text2.IndexOf(">=") >= 0)
								{
									double num4 = double.MaxValue;
									double num3 = Convert.ToDouble(text2.Substring(2));
									bool flag2 = num2 >= num3;
									bool flag3 = num2 <= num4;
									if (!flag2)
									{
										dataRow[flag] = lowValue;
									}
									if (!flag3)
									{
										dataRow[flag] = hightValue;
									}
								}
								else if (text2.IndexOf("<") >= 0)
								{
									double num3 = double.MinValue;
									double num4 = Convert.ToDouble(text2.Substring(1));
									bool flag2 = num2 > num3;
									bool flag3 = num2 < num4;
									if (!flag2)
									{
										dataRow[flag] = lowValue;
									}
									if (!flag3)
									{
										dataRow[flag] = hightValue;
									}
								}
								else if (text2.IndexOf(">") >= 0)
								{
									double num4 = double.MaxValue;
									double num3 = Convert.ToDouble(text2.Substring(1));
									bool flag2 = num2 > num3;
									bool flag3 = num2 < num4;
									if (!flag2)
									{
										dataRow[flag] = lowValue;
									}
									if (!flag3)
									{
										dataRow[flag] = hightValue;
									}
								}
							}
							else if (text3.ToString().IndexOf(">=") >= 0 | text3.ToString().IndexOf("<=") >= 0)
							{
								text3 = text3.Replace(">=", "");
								text3 = text3.Replace("<=", "");
								if (Information.IsNumeric(text3))
								{
									dataRow[flag] = normalValue;
								}
							}
							else if (text3.ToString().IndexOf(">") >= 0 | text3.ToString().IndexOf("<") >= 0)
							{
								text3 = text3.Replace(">", "");
								text3 = text3.Replace("<", "");
								if (Information.IsNumeric(text3))
								{
									dataRow[flag] = normalValue;
								}
							}
							else
							{
								string text4 = text3.ToString().Trim().ToUpper();
								bool flag2 = text4.StartsWith("ÂM");
								bool flag3 = text4.StartsWith("AM");
								bool flag4 = text4.StartsWith("NEG");
								if (flag2 || flag3 || flag4)
								{
									dataRow[flag] = text2;
								}
								else
								{
									dataRow[flag] = hightValue;
								}
								if ((text4 == "-" | text4 == "±" | text4 == "+" | text4 == "+-") & text4 != text2)
								{
									dataRow[flag] = hightValue;
								}
							}
						}
						catch (Exception ex)
						{
							dataRow[flag] = " ";
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003F5C File Offset: 0x0000215C
		public static void CreateXML(DataTable dt)
		{
			try
			{
				if (!dt.Columns.Contains("Logo"))
				{
					dt.Columns.Add(new DataColumn("Logo", typeof(byte[])));
				}
				if (!dt.Columns.Contains("barcode"))
				{
					dt.Columns.Add(new DataColumn("barcode", typeof(byte[])));
				}
				bool flag = Utility.Laygiatrithamsohethong("XML", "0", false) == "1";
				string text = "newXML.xml";
				if (!text.Contains("\\"))
				{
					text = Application.StartupPath + "\\Xml4Reports\\newXML.xml";
				}
				if (flag)
				{
					DataTable dataTable = dt.Copy();
					if (dataTable.DataSet != null)
					{
						dataTable.DataSet.WriteXml(text, XmlWriteMode.WriteSchema);
					}
					else
					{
						new DataSet
						{
							Tables = 
							{
								dataTable
							}
						}.WriteXml(text, XmlWriteMode.WriteSchema);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000409C File Offset: 0x0000229C
		public static void CreateXML(DataSet ds)
		{
			try
			{
				if (!ds.Tables[0].Columns.Contains("Logo"))
				{
					ds.Tables[0].Columns.Add(new DataColumn("Logo", typeof(byte[])));
				}
				if (!ds.Tables[0].Columns.Contains("barcode"))
				{
					ds.Tables[0].Columns.Add(new DataColumn("barcode", typeof(byte[])));
				}
				bool flag = Utility.Laygiatrithamsohethong("XML", "0", false) == "1";
				string text = "newXML.xml";
				if (!text.Contains("\\"))
				{
					text = Application.StartupPath + "\\Xml4Reports\\newXML.xml";
				}
				if (flag)
				{
					ds.WriteXml(text, XmlWriteMode.WriteSchema);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000041B8 File Offset: 0x000023B8
		public static void CreateXML(DataTable dt, string xmlfile)
		{
			try
			{
				if (!dt.Columns.Contains("Logo"))
				{
					dt.Columns.Add(new DataColumn("Logo", typeof(byte[])));
				}
				if (!dt.Columns.Contains("barcode"))
				{
					dt.Columns.Add(new DataColumn("barcode", typeof(byte[])));
				}
				bool flag = Utility.Laygiatrithamsohethong("XML", "0", false) == "1";
				string text = xmlfile;
				if (!text.ToUpper().Contains(".XML"))
				{
					text += ".xml";
				}
				if (!text.Contains("\\"))
				{
					text = Application.StartupPath + "\\Xml4Reports\\" + text;
				}
				Utility.CreateFolder(text);
				if (flag)
				{
					DataTable dataTable = dt.Copy();
					if (dataTable.DataSet != null)
					{
						dataTable.DataSet.WriteXml(text, XmlWriteMode.WriteSchema);
					}
					else
					{
						new DataSet
						{
							Tables = 
							{
								dataTable
							}
						}.WriteXml(text, XmlWriteMode.WriteSchema);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004320 File Offset: 0x00002520
		public static void CreateXML(DataSet ds, string xmlfile)
		{
			try
			{
				if (!ds.Tables[0].Columns.Contains("Logo"))
				{
					ds.Tables[0].Columns.Add(new DataColumn("Logo", typeof(byte[])));
				}
				if (!ds.Tables[0].Columns.Contains("barcode"))
				{
					ds.Tables[0].Columns.Add(new DataColumn("barcode", typeof(byte[])));
				}
				bool flag = Utility.Laygiatrithamsohethong("XML", "0", false) == "1";
				string text = xmlfile;
				if (!text.ToUpper().Contains(".XML"))
				{
					text += ".xml";
				}
				if (!text.Contains("\\"))
				{
					text = Application.StartupPath + "\\Xml4Reports\\" + text;
				}
				Utility.CreateFolder(text);
				if (flag)
				{
					ds.WriteXml(text, XmlWriteMode.WriteSchema);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000446C File Offset: 0x0000266C
		public static string CapitalizeWords(string value)
		{
			string result;
			if (GlobalVariables.CHARACTERCASING == 1)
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

		// Token: 0x0600007F RID: 127 RVA: 0x00004538 File Offset: 0x00002738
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

		// Token: 0x06000080 RID: 128 RVA: 0x00004598 File Offset: 0x00002798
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

		// Token: 0x06000081 RID: 129 RVA: 0x000045E8 File Offset: 0x000027E8
		public static byte Bool2byte(bool obj)
		{
			return obj ? Convert.ToByte(1) : Convert.ToByte(0);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000460C File Offset: 0x0000280C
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

		// Token: 0x06000083 RID: 131 RVA: 0x00004670 File Offset: 0x00002870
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
					text2 = ((text2 == "0") ? (Application.StartupPath + "\\Report\\") : text2);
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

		// Token: 0x06000084 RID: 132 RVA: 0x000048D0 File Offset: 0x00002AD0
		public static string getTrinhky(string reportName, DateTime NgayinphoiBHYT)
		{
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				SqlQuery sqlQuery = new Select().From(SysTrinhky.Schema).Where(SysTrinhky.Columns.ReportName).IsEqualTo(reportName).And(SysTrinhky.Columns.ObjectName).IsEqualTo(Utility.sDbnull(GlobalVariables.UserName, "ADMIN"));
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
				text = text.Replace("&NHANVIEN", GlobalVariables.gv_strTenNhanvien);
				text = text.Replace("&NGAYIN", Utility.GetRtfUnicodeEscapedString(Utility.FormatDateTimeWithLocation(GlobalVariables.SysDate, GlobalVariables.gv_strDiadiem)));
				text = text.Replace("&NGUOIIN", Utility.GetRtfUnicodeEscapedString(GlobalVariables.gv_strTenNhanvien));
				text = text.Replace("&NGAY", Strings.Right("0" + NgayinphoiBHYT.Day, 2)).Replace("&THANG", Strings.Right("0" + NgayinphoiBHYT.Month, 2)).Replace("&NAM", NgayinphoiBHYT.Year.ToString(CultureInfo.InvariantCulture));
				result = text;
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004A84 File Offset: 0x00002C84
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

		// Token: 0x06000086 RID: 134 RVA: 0x00004AC8 File Offset: 0x00002CC8
		public static void GetResizeForm(Form vForm)
		{
			string text = GlobalVariables.sFolderName + vForm.Name + ".txt";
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

		// Token: 0x06000087 RID: 135 RVA: 0x00004B70 File Offset: 0x00002D70
		public static void SetResize(Form vForm)
		{
			if (!Directory.Exists(GlobalVariables.sFolderName))
			{
				Directory.CreateDirectory(GlobalVariables.sFolderName);
			}
			string path = GlobalVariables.sFolderName + vForm.Name + ".txt";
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

		// Token: 0x06000088 RID: 136 RVA: 0x00004C00 File Offset: 0x00002E00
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

		// Token: 0x06000089 RID: 137 RVA: 0x00004C60 File Offset: 0x00002E60
		public static string FormatDateTimeWithLocation(DateTime dt, string location)
		{
			string text = location + ", Ngày ";
			text += Strings.Right("0" + dt.Day.ToString(), 2);
			text += " Tháng ";
			text += Strings.Right("0" + dt.Month.ToString(), 2);
			text += " Năm ";
			return text + dt.Year;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004CF8 File Offset: 0x00002EF8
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

		// Token: 0x0600008B RID: 139 RVA: 0x00004D30 File Offset: 0x00002F30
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

		// Token: 0x0600008C RID: 140 RVA: 0x00004E0C File Offset: 0x0000300C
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

		// Token: 0x0600008D RID: 141 RVA: 0x00004EB4 File Offset: 0x000030B4
		public static string Laygiatrithamsohethong(string paramName, string defaultval, bool fromDB)
		{
			string result;
			try
			{
				string text = defaultval;
				if (fromDB)
				{
					SqlQuery sqlQuery = new Select().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo(paramName);
					SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
					if (sysSystemParameter != null)
					{
						text = sysSystemParameter.SValue;
					}
				}
				else
				{
					DataRow[] array = GlobalVariables.GetDtSysparams.Select(SysSystemParameter.SNameColumn.ColumnName + " ='" + paramName + "'");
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

		// Token: 0x0600008E RID: 142 RVA: 0x00004F78 File Offset: 0x00003178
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

		// Token: 0x0600008F RID: 143 RVA: 0x000059F8 File Offset: 0x00003BF8
		public static bool Byte2Bool(byte obj)
		{
			return obj == 1;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005A10 File Offset: 0x00003C10
		public static bool Byte2Bool(byte? obj)
		{
			byte? b = obj;
			int? num = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
			return num != null && obj.Value == 1;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005A60 File Offset: 0x00003C60
		public static bool Byte2Bool(object obj)
		{
			return obj != null && Utility.Int32Dbnull(obj, 0) == 1;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005A88 File Offset: 0x00003C88
		public static void CatchException(string warning, Exception ex)
		{
			if (GlobalVariables.IsAdmin)
			{
				Utility.ShowMsg(warning + "\n" + ex.ToString());
			}
			else if (Utility.DoTrim(warning) != "")
			{
				Utility.ShowMsg(warning);
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005AE0 File Offset: 0x00003CE0
		public static void CatchException(Exception ex)
		{
			if (GlobalVariables.IsAdmin)
			{
				Utility.ShowMsg(ex.ToString());
			}
			else
			{
				Utility.ShowMsg("Có lỗi trong quá trình thực hiện. Liên hệ bộ phận IT để được trợ giúp");
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005B18 File Offset: 0x00003D18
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

		// Token: 0x06000095 RID: 149 RVA: 0x00005BB0 File Offset: 0x00003DB0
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

		// Token: 0x06000096 RID: 150 RVA: 0x00005BF4 File Offset: 0x00003DF4
		public static string DoTrim(string value)
		{
			return value.TrimStart(new char[0]).TrimEnd(new char[0]);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00005C20 File Offset: 0x00003E20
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

		// Token: 0x06000098 RID: 152 RVA: 0x00005C58 File Offset: 0x00003E58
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

		// Token: 0x06000099 RID: 153 RVA: 0x00005CA8 File Offset: 0x00003EA8
		public static void AddColumToDataTable(ref DataTable dataTable, string FieldName, Type type)
		{
			if (!dataTable.Columns.Contains(FieldName))
			{
				dataTable.Columns.Add(FieldName, type);
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00005CE0 File Offset: 0x00003EE0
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
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005E3C File Offset: 0x0000403C
		public static void ResetProgressBarJanus(UIProgressBar prgb, int Max, bool visi)
		{
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005E60 File Offset: 0x00004060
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

		// Token: 0x0600009D RID: 157 RVA: 0x00005ECC File Offset: 0x000040CC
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

		// Token: 0x0600009E RID: 158 RVA: 0x00005FAC File Offset: 0x000041AC
		public static bool CheckIfFileExists(string fileName, string directory)
		{
			bool flag = false;
			string fileNameToCheck = Path.Combine(directory, fileName);
			if (Directory.Exists(directory))
			{
				flag = Directory.GetFiles(directory).Any((string x) => x.Equals(fileNameToCheck, StringComparison.OrdinalIgnoreCase));
				if (!flag)
				{
					foreach (string directory2 in Directory.GetDirectories(directory))
					{
						flag = Utility.CheckIfFileExists(fileName, directory2);
						if (flag)
						{
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000604F File Offset: 0x0000424F
		public static void SetMessage(Label lblMsg, string Message, bool isErr)
		{
			lblMsg.Text = Message;
			lblMsg.Visible = isErr;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00006230 File Offset: 0x00004430
		public static void GonewRowJanus(GridEX grdList, string ColumnName, string sValue)
		{
			if (grdList.RootTable.Columns.Contains(ColumnName))
			{
				GridEXRow row2 = (from row in grdList.GetDataRows()
				let loz2 = row.Cells[ColumnName].Value
				where loz2 != null && loz2.ToString().Equals(sValue)
				select row).FirstOrDefault<GridEXRow>();
				grdList.MoveTo(row2);
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000062E0 File Offset: 0x000044E0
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

		// Token: 0x060000A2 RID: 162 RVA: 0x0000634C File Offset: 0x0000454C
		public static void loadIconToForm(Form frm)
		{
			string text = "hospital.ico";
			if (File.Exists(text))
			{
				frm.ShowIcon = true;
				Icon icon = new Icon(text);
				frm.Icon = icon;
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00006388 File Offset: 0x00004588
		public static byte GetPaymentType(string VoteName)
		{
			byte result = 0;
			if (VoteName != null)
			{
				if (!(VoteName == "REG"))
				{
					if (!(VoteName == "ASSIGN"))
					{
						if (VoteName == "DRUG")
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

		// Token: 0x060000A4 RID: 164 RVA: 0x000063D8 File Offset: 0x000045D8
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

		// Token: 0x060000A5 RID: 165 RVA: 0x00006424 File Offset: 0x00004624
		public static void SetDataSourceForDataGridEx(GridEX varDataGridView, DataTable DataSource, bool FilterColumn, bool UseDefaultViewAsDataSource, string RowFilterExpression, string DefaultViewSort)
		{
			try
			{
				if (DataSource != null && DataSource.Columns.Count > 0)
				{
					varDataGridView.DataSource = null;
					if (FilterColumn)
					{
						varDataGridView.RemoveFilters();
						varDataGridView.FilterMode = FilterMode.Automatic;
						varDataGridView.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						varDataGridView.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						varDataGridView.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
						varDataGridView.FilterRowFormatStyle.BackColor = Color.MediumTurquoise;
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
							DataSource.AcceptChanges();
						}
						varDataGridView.DataSource = DataSource.DefaultView;
					}
					else
					{
						varDataGridView.DataSource = DataSource;
					}
					varDataGridView.TotalRowFormatStyle.BackColor = Color.MediumTurquoise;
					varDataGridView.BackColor = Color.Silver;
					varDataGridView.GroupRowFormatStyle.ForeColor = Color.Navy;
					varDataGridView.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
					varDataGridView.MoveFirst();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000065BC File Offset: 0x000047BC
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

		// Token: 0x060000A7 RID: 167 RVA: 0x00006654 File Offset: 0x00004854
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

		// Token: 0x060000A8 RID: 168 RVA: 0x000066B0 File Offset: 0x000048B0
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
					dataRow["fp_sbranchID"] = GlobalVariables.BranchId;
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
				if (dt.Columns.Contains("Parent_ID"))
				{
					dataRow["Parent_ID"] = -1;
				}
				if (dt.Columns.Contains("Stock_Code"))
				{
					dataRow["Stock_Code"] = "";
				}
				if (dt.Columns.Contains("Stock_Nature"))
				{
					dataRow["Stock_Nature"] = 0;
				}
				dt.Rows.Add(dataRow);
				dt.AcceptChanges();
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000069D4 File Offset: 0x00004BD4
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

		// Token: 0x060000AA RID: 170 RVA: 0x00006A40 File Offset: 0x00004C40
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

		// Token: 0x060000AB RID: 171 RVA: 0x00006AE4 File Offset: 0x00004CE4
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

		// Token: 0x060000AC RID: 172 RVA: 0x00006B20 File Offset: 0x00004D20
		public static void SetMsg(ToolStripLabel lblMsg, string Message, bool isErr)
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

		// Token: 0x060000AD RID: 173 RVA: 0x00006B5C File Offset: 0x00004D5C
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

		// Token: 0x060000AE RID: 174 RVA: 0x00006B94 File Offset: 0x00004D94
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

		// Token: 0x060000AF RID: 175 RVA: 0x00006BD0 File Offset: 0x00004DD0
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

		// Token: 0x060000B0 RID: 176 RVA: 0x00006C70 File Offset: 0x00004E70
		public static bool NumbersOnly(char pstrChar, TextBox oTextBox)
		{
			return pstrChar.ToString() != "\b" && (!Utility.IsNumeric(pstrChar) && !Utility.IsNumeric(pstrChar.ToString() + oTextBox.Text));
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00006CCC File Offset: 0x00004ECC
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

		// Token: 0x060000B2 RID: 178 RVA: 0x00006D24 File Offset: 0x00004F24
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

		// Token: 0x060000B3 RID: 179 RVA: 0x00006DAC File Offset: 0x00004FAC
		public static string GetOnlyGuardians()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.Guardian);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00006DC8 File Offset: 0x00004FC8
		public static string GetOnlyClerks()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.Clerk);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00006DE4 File Offset: 0x00004FE4
		public static string GetOnlyAssistants()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.Assistant);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006E00 File Offset: 0x00005000
		public static string GetOnlyReceptionists()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.Receptionist);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00006E1C File Offset: 0x0000501C
		public static string GetOnlyDiagnosticDoctors()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.DiagnosticDoctor);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00006E38 File Offset: 0x00005038
		public static string GetOnlyAssignDoctors()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.AssignDoctor);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00006E54 File Offset: 0x00005054
		public static string GetOnlyAccountants()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.Accountant);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00006E70 File Offset: 0x00005070
		public static string GetOnlyDruggists()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.Druggist);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00006E8C File Offset: 0x0000508C
		public static string GetOnlyDoctors()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.Doctors);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00006EA8 File Offset: 0x000050A8
		public static string GetOnlyStoreKeepers()
		{
			return Utility.GetStaffRowFilter(GlobalVariables.StoreKeepers);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006EC4 File Offset: 0x000050C4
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

		// Token: 0x060000BE RID: 190 RVA: 0x00006F18 File Offset: 0x00005118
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

		// Token: 0x060000BF RID: 191 RVA: 0x000070C0 File Offset: 0x000052C0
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

		// Token: 0x060000C0 RID: 192 RVA: 0x00007250 File Offset: 0x00005450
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

		// Token: 0x060000C1 RID: 193 RVA: 0x000073BC File Offset: 0x000055BC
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

		// Token: 0x060000C2 RID: 194 RVA: 0x00007524 File Offset: 0x00005724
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

		// Token: 0x060000C3 RID: 195 RVA: 0x00007568 File Offset: 0x00005768
		public static string GetComputerName()
		{
			return Environment.MachineName;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00007580 File Offset: 0x00005780
		public static string GetAccountName()
		{
			return Environment.UserName;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00007598 File Offset: 0x00005798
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

		// Token: 0x060000C6 RID: 198 RVA: 0x000075C8 File Offset: 0x000057C8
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

		// Token: 0x060000C7 RID: 199 RVA: 0x0000784C File Offset: 0x00005A4C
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

		// Token: 0x060000C8 RID: 200 RVA: 0x00007BD0 File Offset: 0x00005DD0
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

		// Token: 0x060000C9 RID: 201 RVA: 0x00007C0C File Offset: 0x00005E0C
		public static bool IsNumeric(object Value)
		{
			return Information.IsNumeric(Value);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00007C24 File Offset: 0x00005E24
		public static bool NumbersOnly(char newChar, string CurrentString)
		{
			return newChar.ToString() != "\b" && (!Utility.IsNumeric(newChar.ToString()) && !Utility.IsNumeric(newChar.ToString() + CurrentString));
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00007C7C File Offset: 0x00005E7C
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

		// Token: 0x060000CC RID: 204 RVA: 0x00007D80 File Offset: 0x00005F80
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

		// Token: 0x060000CD RID: 205 RVA: 0x00007DC8 File Offset: 0x00005FC8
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

		// Token: 0x060000CE RID: 206 RVA: 0x00007E4C File Offset: 0x0000604C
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

		// Token: 0x060000CF RID: 207 RVA: 0x00007E90 File Offset: 0x00006090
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

		// Token: 0x060000D0 RID: 208 RVA: 0x00007EC8 File Offset: 0x000060C8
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

		// Token: 0x060000D1 RID: 209 RVA: 0x00007F84 File Offset: 0x00006184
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

		// Token: 0x060000D2 RID: 210 RVA: 0x000080A8 File Offset: 0x000062A8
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

		// Token: 0x060000D3 RID: 211 RVA: 0x00008170 File Offset: 0x00006370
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

		// Token: 0x060000D4 RID: 212 RVA: 0x00008244 File Offset: 0x00006444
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

		// Token: 0x060000D5 RID: 213 RVA: 0x000082E4 File Offset: 0x000064E4
		public static Exception NewException(string ExMsg)
		{
			return new Exception(ExMsg);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000082FC File Offset: 0x000064FC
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

		// Token: 0x060000D7 RID: 215 RVA: 0x0000833C File Offset: 0x0000653C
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

		// Token: 0x060000D8 RID: 216 RVA: 0x00008364 File Offset: 0x00006564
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

		// Token: 0x060000D9 RID: 217 RVA: 0x0000838C File Offset: 0x0000658C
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

		// Token: 0x060000DA RID: 218 RVA: 0x000083B8 File Offset: 0x000065B8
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

		// Token: 0x060000DB RID: 219 RVA: 0x000083E4 File Offset: 0x000065E4
		public static string CorrectStringValue(string obj)
		{
			return obj.Replace("'", "''");
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00008408 File Offset: 0x00006608
		public static bool AcceptQuestion(string msg, string title, bool YesNoOrOKCancel)
		{
			return MessageBox.Show(msg, title, YesNoOrOKCancel ? MessageBoxButtons.YesNo : MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == (YesNoOrOKCancel ? DialogResult.Yes : DialogResult.OK);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00008441 File Offset: 0x00006641
		public static void ShowMsg(string Message)
		{
			MessageBox.Show(Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00008453 File Offset: 0x00006653
		public static void ShowMsg(string Message, string Title)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00008461 File Offset: 0x00006661
		public static void ShowMsg(string Message, string Title, MessageBoxIcon Icon)
		{
			MessageBox.Show(Message, Title, MessageBoxButtons.OK, Icon);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00008470 File Offset: 0x00006670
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

		// Token: 0x060000E1 RID: 225 RVA: 0x000084B8 File Offset: 0x000066B8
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

		// Token: 0x060000E2 RID: 226 RVA: 0x000084F4 File Offset: 0x000066F4
		public static string sDbnull(object obj, object DefaultVal)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = DefaultVal.ToString();
			}
			else
			{
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00008530 File Offset: 0x00006730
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

		// Token: 0x060000E4 RID: 228 RVA: 0x00008564 File Offset: 0x00006764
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

		// Token: 0x060000E5 RID: 229 RVA: 0x0000859C File Offset: 0x0000679C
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

		// Token: 0x060000E6 RID: 230 RVA: 0x000085D8 File Offset: 0x000067D8
		public static void FocusAndSelectAll(TextBox txt)
		{
			txt.Focus();
			txt.SelectAll();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000085EC File Offset: 0x000067EC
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

		// Token: 0x060000E8 RID: 232 RVA: 0x000086A0 File Offset: 0x000068A0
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

		// Token: 0x060000E9 RID: 233 RVA: 0x000088DC File Offset: 0x00006ADC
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

		// Token: 0x060000EA RID: 234 RVA: 0x00008998 File Offset: 0x00006B98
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

		// Token: 0x060000EB RID: 235 RVA: 0x00008A84 File Offset: 0x00006C84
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

		// Token: 0x060000EC RID: 236 RVA: 0x00008B5C File Offset: 0x00006D5C
		public static void ResetEntity(ref DataTable Entity)
		{
			if (Entity != null)
			{
				Entity.Rows.Clear();
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00008B84 File Offset: 0x00006D84
		public static void ResetEntity(ref DataSet Entity)
		{
			if (Entity != null)
			{
				Entity.Tables.Clear();
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00008BAC File Offset: 0x00006DAC
		public static string FormatCurrecy()
		{
			return "{0:0,0}";
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00008BC4 File Offset: 0x00006DC4
		public static void FormatCurrencyHIS(TextBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
			}
			txtBox.Select(txtBox.Text.Length, 0);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00008C30 File Offset: 0x00006E30
		public static void FormatCurrencyHIS(EditBox txtBox)
		{
			if (txtBox.Text != null && txtBox.Text.Trim() != "")
			{
				txtBox.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(txtBox.Text));
			}
			txtBox.Select(txtBox.Text.Length, 0);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00008C9C File Offset: 0x00006E9C
		public static void FormatCurrencyHIS(Label lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008CF4 File Offset: 0x00006EF4
		public static void FormatCurrencyHIS(ToolStripStatusLabel lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00008D4C File Offset: 0x00006F4C
		public static void FormatCurrencyHIS(ToolStripLabel lbl)
		{
			if (lbl.Text != null && lbl.Text.Trim() != "")
			{
				lbl.Text = string.Format(Utility.FormatCurrecy(), Convert.ToDouble(lbl.Text));
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00008DA4 File Offset: 0x00006FA4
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

		// Token: 0x060000F5 RID: 245 RVA: 0x00008EA4 File Offset: 0x000070A4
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

		// Token: 0x060000F6 RID: 246 RVA: 0x00008EE4 File Offset: 0x000070E4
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

		// Token: 0x060000F7 RID: 247 RVA: 0x00008F1C File Offset: 0x0000711C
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
				throw new Exception("Could not start MSDTC");
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00008F84 File Offset: 0x00007184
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

		// Token: 0x060000F9 RID: 249 RVA: 0x00008FEC File Offset: 0x000071EC
		public static void DisabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = false;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00008FFF File Offset: 0x000071FF
		public static void EnabledTextBox(TextBox t, Color BackGroundColor)
		{
			t.Enabled = true;
			t.BackColor = BackGroundColor;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00009012 File Offset: 0x00007212
		public static void DisabledTextBox(TextBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00009029 File Offset: 0x00007229
		public static void DisabledTextBox(MaskedEditBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00009040 File Offset: 0x00007240
		public static void EnabledTextBox(TextBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00009057 File Offset: 0x00007257
		public static void EnabledTextBox(MaskedEditBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000906E File Offset: 0x0000726E
		public static void DisabledComboBox(ComboBox t)
		{
			t.Enabled = false;
			t.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00009085 File Offset: 0x00007285
		public static void EnabledComboBox(ComboBox t)
		{
			t.Enabled = true;
			t.BackColor = Color.White;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000909C File Offset: 0x0000729C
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

		// Token: 0x06000102 RID: 258 RVA: 0x000090D8 File Offset: 0x000072D8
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

		// Token: 0x06000103 RID: 259 RVA: 0x00009110 File Offset: 0x00007310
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

		// Token: 0x06000104 RID: 260 RVA: 0x00009148 File Offset: 0x00007348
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

		// Token: 0x06000105 RID: 261 RVA: 0x00009184 File Offset: 0x00007384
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

		// Token: 0x06000106 RID: 262 RVA: 0x000091C0 File Offset: 0x000073C0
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

		// Token: 0x06000107 RID: 263 RVA: 0x000091FC File Offset: 0x000073FC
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

		// Token: 0x06000108 RID: 264 RVA: 0x0000923C File Offset: 0x0000743C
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

		// Token: 0x06000109 RID: 265 RVA: 0x0000927C File Offset: 0x0000747C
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

		// Token: 0x0600010A RID: 266 RVA: 0x000092BC File Offset: 0x000074BC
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

		// Token: 0x0600010B RID: 267 RVA: 0x000092F8 File Offset: 0x000074F8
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

		// Token: 0x0600010C RID: 268 RVA: 0x00009334 File Offset: 0x00007534
		public static int GetMinute(DateTime _time)
		{
			return _time.Hour * 60 + _time.Minute;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00009358 File Offset: 0x00007558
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

		// Token: 0x0600010E RID: 270 RVA: 0x000093EE File Offset: 0x000075EE
		public static void SetValueForGridColumn(DataGridView grdList, string ColumnName, int RowIndex, object objValue)
		{
			grdList[ColumnName, RowIndex].Value = objValue;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00009400 File Offset: 0x00007600
		public static string GetValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return Utility.sDbnull(grdList[ColumnName, RowIndex].Value);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00009424 File Offset: 0x00007624
		public static object GetObjectValueFromGridColumn(DataGridView grdList, string ColumnName, int RowIndex)
		{
			return grdList[ColumnName, RowIndex].Value;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00009444 File Offset: 0x00007644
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

		// Token: 0x06000112 RID: 274 RVA: 0x000094B4 File Offset: 0x000076B4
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

		// Token: 0x06000113 RID: 275 RVA: 0x00009524 File Offset: 0x00007724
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

		// Token: 0x06000114 RID: 276 RVA: 0x000095A4 File Offset: 0x000077A4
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

		// Token: 0x06000115 RID: 277 RVA: 0x00009643 File Offset: 0x00007843
		public static void CreateMessage(Label obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00009658 File Offset: 0x00007858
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

		// Token: 0x06000117 RID: 279 RVA: 0x0000972C File Offset: 0x0000792C
		public static bool CompareDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Parse(pv_sDate2, new CultureInfo("vi-VN")) >= DateTime.Parse(pv_sDate1, new CultureInfo("vi-VN"));
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00009774 File Offset: 0x00007974
		public static bool CompareToDate(string pv_sDate1, string pv_sDate2)
		{
			return DateTime.Compare(Convert.ToDateTime(pv_sDate1), Convert.ToDateTime(pv_sDate2)) > 0;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000097A0 File Offset: 0x000079A0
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

		// Token: 0x0600011A RID: 282 RVA: 0x00009808 File Offset: 0x00007A08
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

		// Token: 0x0600011B RID: 283 RVA: 0x000098D8 File Offset: 0x00007AD8
		public static DateTime ConvertDate(string pv_sDate)
		{
			return DateTime.ParseExact(pv_sDate, "dd/MM/yyyy", new CultureInfo("vi-VN", false));
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00009900 File Offset: 0x00007B00
		public static void WaitNow(Form _me)
		{
			_me.Cursor = Cursors.WaitCursor;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000990F File Offset: 0x00007B0F
		public static void DefaultNow(Form _me)
		{
			_me.Cursor = Cursors.Default;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00009920 File Offset: 0x00007B20
		public static string GetYYYYMMDD(DateTime tDate)
		{
			return tDate.Year.ToString() + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00009984 File Offset: 0x00007B84
		public static string GetYYMMDD(DateTime tDate)
		{
			return Strings.Right(tDate.Year.ToString(), 2) + Strings.Right("0" + tDate.Month.ToString(), 2) + Strings.Right("0" + tDate.Day.ToString(), 2);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000099F0 File Offset: 0x00007BF0
		public static string GetHHMM(DateTime tDate)
		{
			return Strings.Right("0" + tDate.Hour.ToString(), 2) + ":" + Strings.Right("0" + tDate.Minute.ToString(), 2);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00009A4C File Offset: 0x00007C4C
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

		// Token: 0x06000122 RID: 290 RVA: 0x00009AC0 File Offset: 0x00007CC0
		private static void objGetCurrentDataGridView(Control objMain, string pv_sName)
		{
			foreach (object obj in objMain.Controls)
			{
				Control control = (Control)obj;
				if (control.Name == pv_sName)
				{
					GlobalVariables.CurrDtGridView = (DataGridView)control;
				}
				else
				{
					Utility.objGetCurrentDataGridView(control, pv_sName);
				}
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00009B4C File Offset: 0x00007D4C
		public static void ResetProgressBar(ProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00009B77 File Offset: 0x00007D77
		public static void ResetToolTipProgressBar(ToolStripProgressBar prgb, int Max, bool visi)
		{
			prgb.Step = 1;
			prgb.Visible = visi;
			prgb.Maximum = Max;
			prgb.Minimum = 0;
			prgb.Value = 0;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00009BA4 File Offset: 0x00007DA4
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

		// Token: 0x06000126 RID: 294 RVA: 0x00009BDC File Offset: 0x00007DDC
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

		// Token: 0x06000127 RID: 295 RVA: 0x00009C1C File Offset: 0x00007E1C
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

		// Token: 0x06000128 RID: 296 RVA: 0x00009C90 File Offset: 0x00007E90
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

		// Token: 0x06000129 RID: 297 RVA: 0x00009CD8 File Offset: 0x00007ED8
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

		// Token: 0x0600012A RID: 298 RVA: 0x00009D48 File Offset: 0x00007F48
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
						string displayLanguage = GlobalVariables.DisplayLanguage;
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
						Utility.ShowMsg("Không xác định được loại ngôn ngữ hiển thị trên giao diện của bạn. Đề nghị liên hệ với VMS.LIS");
					}
				}
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00009F28 File Offset: 0x00008128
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
						string displayLanguage = GlobalVariables.DisplayLanguage;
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
						Utility.ShowMsg("Không xác định được loại ngôn ngữ hiển thị trên giao diện của bạn. Đề nghị liên hệ với VMS.LIS");
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000A13C File Offset: 0x0000833C
		private static string GetTitle(string MsgType, string Title)
		{
			string result;
			if (Title.Trim() != "")
			{
				result = Title;
			}
			else
			{
				string text = GlobalVariables.DisplayLanguage;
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

		// Token: 0x0600012D RID: 301 RVA: 0x0000A278 File Offset: 0x00008478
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

		// Token: 0x0600012E RID: 302 RVA: 0x0000A2F4 File Offset: 0x000084F4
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

		// Token: 0x0600012F RID: 303 RVA: 0x0000A368 File Offset: 0x00008568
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

		// Token: 0x06000130 RID: 304 RVA: 0x0000A3AC File Offset: 0x000085AC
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

		// Token: 0x06000131 RID: 305 RVA: 0x0000A450 File Offset: 0x00008650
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

		// Token: 0x06000132 RID: 306 RVA: 0x0000A4E0 File Offset: 0x000086E0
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

		// Token: 0x06000133 RID: 307 RVA: 0x0000A53C File Offset: 0x0000873C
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

		// Token: 0x06000134 RID: 308 RVA: 0x0000A5F0 File Offset: 0x000087F0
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
				}), GlobalVariables.SqlConn);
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

		// Token: 0x06000135 RID: 309 RVA: 0x0000A6BC File Offset: 0x000088BC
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

		// Token: 0x06000136 RID: 310 RVA: 0x0000A718 File Offset: 0x00008918
		public static DateTime getSysDate()
		{
			DateTime result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT GETDATE()", GlobalVariables.SqlConn);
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

		// Token: 0x06000137 RID: 311 RVA: 0x0000A788 File Offset: 0x00008988
		public static void CreateMessage(ToolStripStatusLabel obj, string Text, bool Visible)
		{
			obj.Text = Text;
			obj.Visible = Visible;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000A79C File Offset: 0x0000899C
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
				}), GlobalVariables.SqlConn);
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

		// Token: 0x06000139 RID: 313 RVA: 0x0000A854 File Offset: 0x00008A54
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
				}), GlobalVariables.SqlConn);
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

		// Token: 0x0600013A RID: 314 RVA: 0x0000A8FC File Offset: 0x00008AFC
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

		// Token: 0x0600013B RID: 315 RVA: 0x0000A978 File Offset: 0x00008B78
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

		// Token: 0x0600013C RID: 316 RVA: 0x0000A9FC File Offset: 0x00008BFC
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

		// Token: 0x0600013D RID: 317 RVA: 0x0000AAD8 File Offset: 0x00008CD8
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

		// Token: 0x0600013E RID: 318 RVA: 0x0000ABC0 File Offset: 0x00008DC0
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

		// Token: 0x0600013F RID: 319 RVA: 0x0000AC60 File Offset: 0x00008E60
		public static void FillComboBox(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, GlobalVariables.SqlConn);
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

		// Token: 0x06000140 RID: 320 RVA: 0x0000AD00 File Offset: 0x00008F00
		public static void FillComboBoxNoUsingValueMember(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox, string FirstItem)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, GlobalVariables.SqlConn);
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

		// Token: 0x06000141 RID: 321 RVA: 0x0000AE04 File Offset: 0x00009004
		public static void FillComboBoxNoUsingValueMember(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, GlobalVariables.SqlConn);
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

		// Token: 0x06000142 RID: 322 RVA: 0x0000AEFC File Offset: 0x000090FC
		public static void FillComboBox(string pv_sTableName, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName + " ORDER BY intSTT ASC", GlobalVariables.SqlConn);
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

		// Token: 0x06000143 RID: 323 RVA: 0x0000AFA8 File Offset: 0x000091A8
		public static int getNextMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, GlobalVariables.SqlConn);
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

		// Token: 0x06000144 RID: 324 RVA: 0x0000B05C File Offset: 0x0000925C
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
			}), GlobalVariables.SqlConn);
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

		// Token: 0x06000145 RID: 325 RVA: 0x0000B13C File Offset: 0x0000933C
		public static int getCurrentMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, GlobalVariables.SqlConn);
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

		// Token: 0x06000146 RID: 326 RVA: 0x0000B1F0 File Offset: 0x000093F0
		public static double dblgetExchangeRate(int pv_MoneyID, string pv_sMoneyName)
		{
			SqlDataAdapter sqlDataAdapter;
			if (pv_MoneyID != -1)
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT fRate FROM TBL_MONEYUNIT WHERE ID=" + pv_MoneyID, GlobalVariables.SqlConn);
			}
			else
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT fRate FROM TBL_MONEYUNIT WHERE sName=N'" + pv_sMoneyName + "'", GlobalVariables.SqlConn);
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

		// Token: 0x06000147 RID: 327 RVA: 0x0000B2DC File Offset: 0x000094DC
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
				}), GlobalVariables.SqlConn);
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

		// Token: 0x06000148 RID: 328 RVA: 0x0000B38C File Offset: 0x0000958C
		public static bool bIsExisted(string pv_sTableName, string sCondition)
		{
			bool result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT 1 FROM " + pv_sTableName + " WHERE " + sCondition, GlobalVariables.SqlConn);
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

		// Token: 0x06000149 RID: 329 RVA: 0x0000B418 File Offset: 0x00009618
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

		// Token: 0x0600014A RID: 330 RVA: 0x0000B464 File Offset: 0x00009664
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

		// Token: 0x0600014B RID: 331 RVA: 0x0000B4B8 File Offset: 0x000096B8
		public static string GetCheckedID(DataTable dt, string colFilter, string colID)
		{
			string text = "-1";
			foreach (DataRow dataRow in dt.Select(colFilter))
			{
				text = text + "," + dataRow[colID].ToString();
			}
			return text;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000B514 File Offset: 0x00009714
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

		// Token: 0x0600014D RID: 333 RVA: 0x0000B5B8 File Offset: 0x000097B8
		public static string findFirstCharacter(string yymmdd)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select max(Left(RegNo+'0',1)) from TBL_REGSERVICE where RIGHT('000'+REGNO,3)<='999' AND RIGHT(LEFT(REGNO+'0000000',7),6)='" + yymmdd + "'", GlobalVariables.SqlConn);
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

		// Token: 0x0600014E RID: 334 RVA: 0x0000B6DC File Offset: 0x000098DC
		private static string CharacterFound(string C, string CYYMMDD)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select 1 from TBL_REGSERVICE where RIGHT('000'+REGNO,3)='999' AND LEFT(REGNO+'0000000',7)='" + CYYMMDD + "'", GlobalVariables.SqlConn);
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

		// Token: 0x0600014F RID: 335 RVA: 0x0000B7EC File Offset: 0x000099EC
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
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, GlobalVariables.SqlConn);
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

		// Token: 0x06000150 RID: 336 RVA: 0x0000B8B0 File Offset: 0x00009AB0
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

		// Token: 0x06000151 RID: 337 RVA: 0x0000B960 File Offset: 0x00009B60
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

		// Token: 0x06000152 RID: 338 RVA: 0x0000BA0C File Offset: 0x00009C0C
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

		// Token: 0x06000153 RID: 339 RVA: 0x0000BB38 File Offset: 0x00009D38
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

		// Token: 0x06000154 RID: 340 RVA: 0x0000BC5C File Offset: 0x00009E5C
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
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, GlobalVariables.SqlConn);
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

		// Token: 0x06000155 RID: 341 RVA: 0x0000BD18 File Offset: 0x00009F18
		public static void LoadParamsValues(Assembly pvObjAss)
		{
			try
			{
				foreach (Type type in pvObjAss.GetTypes())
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
							Utility.SetField(type2, "Branch_Name", GlobalVariables.BranchName);
							break;
						case "gv_StaffID":
							Utility.SetField(type2, "gv_StaffID", GlobalVariables.GvStaffId);
							break;
						case "Branch_Address":
							Utility.SetField(type2, "Branch_Address", GlobalVariables.BranchAddress);
							break;
						case "IsAdmin":
							Utility.SetField(type2, "IsAdmin", GlobalVariables.IsAdmin);
							break;
						case "gv_sStaffName":
							Utility.SetField(type2, "gv_sStaffName", GlobalVariables.GvSStaffName);
							break;
						case "gv_intServiceType_ID":
							Utility.SetField(type2, "gv_intServiceType_ID", GlobalVariables.GvIntServiceTypeId);
							break;
						case "Branch_Phone":
							Utility.SetField(type2, "Branch_Phone", GlobalVariables.BranchPhone);
							break;
						case "Branch_Email":
							Utility.SetField(type2, "Branch_Email", GlobalVariables.BranchEmail);
							break;
						case "Branch_Website":
							Utility.SetField(type2, "Branch_Website", GlobalVariables.BranchWebsite);
							break;
						case "globalVariables.SqlConn":
							Utility.SetField(type2, "globalVariables.SqlConn", GlobalVariables.SqlConn);
							break;
						case "Branch_ID":
							Utility.SetField(type2, "Branch_ID", GlobalVariables.BranchId);
							break;
						case "gv_intCurrMonth":
							Utility.SetField(type2, "gv_intCurrMonth", GlobalVariables.GvIntCurrMonth);
							break;
						case "gv_intCurrYear":
							Utility.SetField(type2, "gv_intCurrYear", GlobalVariables.GvIntCurrYear);
							break;
						case "UserName":
							Utility.SetField(type2, "UserName", GlobalVariables.UserName);
							break;
						case "ParentBranch_Name":
							Utility.SetField(type2, "ParentBranch_Name", GlobalVariables.ParentBranchName);
							break;
						case "DisplayLanguage":
							Utility.SetField(type2, "DisplayLanguage", GlobalVariables.DisplayLanguage);
							break;
						}
						IL_2EE:
						j++;
						continue;
						goto IL_2EE;
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.ToString(), MsgBoxStyle.Exclamation, "AnhPN");
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000C084 File Offset: 0x0000A284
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

		// Token: 0x06000157 RID: 343 RVA: 0x0000C12C File Offset: 0x0000A32C
		public static void EmptyFolderContents(string folderName)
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

		// Token: 0x06000158 RID: 344 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
		public static string GetDefaultPrinter()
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
			return string.Empty;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000C26C File Offset: 0x0000A46C
		public static void CleanTemporaryFolders()
		{
			string folderName = Environment.ExpandEnvironmentVariables("%TEMP%");
			Utility.EmptyFolderContents(folderName);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000C28C File Offset: 0x0000A48C
		public static void LoadImageLogo()
		{
			byte[] imageLogo = null;
			if (GlobalVariables.ImageLogo == null)
			{
				string text = Application.StartupPath + "\\logo\\logo.jpg";
				if (File.Exists(text))
				{
					imageLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Jpeg);
				}
				else
				{
					text = Application.StartupPath + "\\logo\\logo.bmp";
					if (File.Exists(text))
					{
						imageLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Bmp);
					}
					else
					{
						text = Application.StartupPath + "\\logo\\logo.png";
						if (File.Exists(text))
						{
							imageLogo = Utility.ConvertImageToByteArray(Image.FromFile(text), System.Drawing.Imaging.ImageFormat.Bmp);
						}
					}
				}
				GlobalVariables.ImageLogo = imageLogo;
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000C350 File Offset: 0x0000A550
		public static void UpdateLogotoDatatable(ref DataTable dataTable)
		{
			Utility.LoadImageLogo();
			if (!dataTable.Columns.Contains("LOGO"))
			{
				dataTable.Columns.Add("LOGO", typeof(byte[]));
			}
			byte[] value = Utility.ConvertImageToByteArray(Image.FromFile(Application.StartupPath + "\\logo\\logo.jpg"), System.Drawing.Imaging.ImageFormat.Jpeg);
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["LOGO"] = value;
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000C448 File Offset: 0x0000A648
		public static string SumOfTotal(DataTable dataTable, string FieldName)
		{
			decimal num = (from x in dataTable.AsEnumerable()
			select x.Field(FieldName)).Sum();
			return Utility.sDbnull(num);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000C490 File Offset: 0x0000A690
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
				Utility.ShowMsg("Lỗi:" + ex.Message);
				result = "";
			}
			return result;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000C58C File Offset: 0x0000A78C
		public static string TotaltoDataTable(DataTable dt, string dataField)
		{
			decimal num = 0m;
			if (dt.Rows.Count > 0)
			{
				num = Convert.ToDecimal(dt.Compute("Sum(" + dataField + ")", "1=1"));
			}
			return num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000C5EC File Offset: 0x0000A7EC
		public static string ConvertDate(DateTime dt)
		{
			return dt.ToShortDateString();
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000C608 File Offset: 0x0000A808
		public static byte[] ImageToByteArray(Image imageIn)
		{
			MemoryStream memoryStream = new MemoryStream();
			imageIn.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Gif);
			return memoryStream.ToArray();
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000C634 File Offset: 0x0000A834
		public static Image ByteArrayToImage(byte[] byteArrayIn)
		{
			MemoryStream stream = new MemoryStream(byteArrayIn);
			return Image.FromStream(stream);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000C658 File Offset: 0x0000A858
		public static byte[] GenerateBarCode(Barcode barcode)
		{
			MemoryStream memoryStream = new MemoryStream();
			barcode.Image().Save(memoryStream, System.Drawing.Imaging.ImageFormat.Jpeg);
			byte[] array = new byte[memoryStream.Length];
			memoryStream.Position = 0L;
			memoryStream.Read(array, 0, (int)memoryStream.Length);
			return array;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000C6AC File Offset: 0x0000A8AC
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

		// Token: 0x06000164 RID: 356 RVA: 0x0000C72C File Offset: 0x0000A92C
		public static void OnlyDigit(object sender, KeyPressEventArgs e)
		{
			if (!Regex.IsMatch(e.KeyChar.ToString(), "\\d+"))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000C760 File Offset: 0x0000A960
		public static void OnlyDigitNative(KeyPressEventArgs e)
		{
			if (e.KeyChar < '0' || e.KeyChar > '9')
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000C798 File Offset: 0x0000A998
		public static string FormatDateTime(DateTime dt)
		{
			string text = "Ngày ";
			text += dt.Day.ToString();
			text += " Tháng ";
			text += dt.Month.ToString();
			text += " Năm ";
			return text + dt.Year;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000C808 File Offset: 0x0000AA08
		public static string FromToDateTime(string FromDate, string Todate)
		{
			string str = "Từ ngày ";
			str += FromDate;
			str += " đến ngày ";
			return str + Todate;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000C840 File Offset: 0x0000AA40
		public static string GetYear(DateTime dt)
		{
			return dt.Year.ToString();
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000C864 File Offset: 0x0000AA64
		public static DataTable ReadXMLtoDatatable(string xmlPath, string DataTableName)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(xmlPath);
			return dataSet.Tables[DataTableName];
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000C890 File Offset: 0x0000AA90
		public static byte[] ToByteArray(string str)
		{
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			return asciiencoding.GetBytes(str);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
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

		// Token: 0x0600016C RID: 364 RVA: 0x0000C8EC File Offset: 0x0000AAEC
		public static bool CompareToDate(DateTime dt1, DateTime dt2)
		{
			return DateTime.Compare(dt1, dt2) > 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000C910 File Offset: 0x0000AB10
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

		// Token: 0x0600016E RID: 366 RVA: 0x0000C9C8 File Offset: 0x0000ABC8
		public byte[] ConvertByteToImages(Image images)
		{
			MemoryStream memoryStream = new MemoryStream();
			images.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Bmp);
			byte[] array = new byte[memoryStream.Length + 1L];
			memoryStream.Position = 0L;
			memoryStream.Read(array, 0, Convert.ToInt32(memoryStream.Length));
			return array;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000CA1C File Offset: 0x0000AC1C
		public static byte[] ConvertImageToByteArray(Image imageToConvert, System.Drawing.Imaging.ImageFormat formatOfImage)
		{
			byte[] result;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					imageToConvert.Save(memoryStream, formatOfImage);
					result = memoryStream.ToArray();
				}
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000CA80 File Offset: 0x0000AC80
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

		// Token: 0x06000171 RID: 369 RVA: 0x0000CB4C File Offset: 0x0000AD4C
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

		// Token: 0x06000172 RID: 370 RVA: 0x0000CC30 File Offset: 0x0000AE30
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

		// Token: 0x06000173 RID: 371 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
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

		// Token: 0x06000174 RID: 372 RVA: 0x0000CDF4 File Offset: 0x0000AFF4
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

		// Token: 0x06000175 RID: 373 RVA: 0x0000CEBC File Offset: 0x0000B0BC
		public static string UpperCharacter(string str)
		{
			return str.Trim().ToUpper();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000CEDC File Offset: 0x0000B0DC
		public static bool valiEmail(string str)
		{
			Regex regex = new Regex("^[\\w\\-\\.\\+]+\\@[a-zA-Z0-9\\.\\-]+\\.[a-zA-z0-9]{2,4}$");
			return regex.IsMatch(str);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000CF0C File Offset: 0x0000B10C
		public static string Trim(string value)
		{
			return (value == null) ? null : value.Trim();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000CF2C File Offset: 0x0000B12C
		public static bool IsTrimmedNullOrEmpty(string value)
		{
			return string.IsNullOrEmpty(Utility.Trim(value));
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000CF4C File Offset: 0x0000B14C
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

		// Token: 0x0600017A RID: 378 RVA: 0x0000CF80 File Offset: 0x0000B180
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

		// Token: 0x0600017B RID: 379 RVA: 0x0000D00C File Offset: 0x0000B20C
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

		// Token: 0x0600017C RID: 380 RVA: 0x0000D044 File Offset: 0x0000B244
		public static bool ValiNumber(string str)
		{
			Regex regex = new Regex("^\\d*[0-9]?$");
			return regex.IsMatch(str);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000D074 File Offset: 0x0000B274
		public static bool AllowDelete(SqlQuery q)
		{
			int recordCount = q.GetRecordCount();
			return recordCount <= 0;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000D0A0 File Offset: 0x0000B2A0
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly)
		{
			return Utility.createTextColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000D0C0 File Offset: 0x0000B2C0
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

		// Token: 0x06000180 RID: 384 RVA: 0x0000D140 File Offset: 0x0000B340
		public static DataGridViewTextBoxColumn createTextColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly, string hidden)
		{
			return Utility.createTextColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly, hidden);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000D160 File Offset: 0x0000B360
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

		// Token: 0x06000182 RID: 386 RVA: 0x0000D1EC File Offset: 0x0000B3EC
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly)
		{
			return Utility.createCheckBoxColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000D20C File Offset: 0x0000B40C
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

		// Token: 0x06000184 RID: 388 RVA: 0x0000D28C File Offset: 0x0000B48C
		public static string ReplaceStr(string mystring)
		{
			return mystring.Replace(Environment.NewLine, string.Empty);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000D2B0 File Offset: 0x0000B4B0
		public static DataGridViewCheckBoxColumn createCheckBoxColumn(string psName, string psHeaderText, string psDataPropertyName, bool pbVisible, bool pbReadOnly, string hidden)
		{
			return Utility.createCheckBoxColumn(psName, psHeaderText, psDataPropertyName, 0, pbVisible, pbReadOnly, hidden);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000D2D0 File Offset: 0x0000B4D0
		public static string GenerateInt(SqlQuery q)
		{
			int num = q.ExecuteScalar<int>();
			return (num + 1).ToString();
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000D2F4 File Offset: 0x0000B4F4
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

		// Token: 0x06000188 RID: 392 RVA: 0x0000D380 File Offset: 0x0000B580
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

		// Token: 0x06000189 RID: 393 RVA: 0x0000D450 File Offset: 0x0000B650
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

		// Token: 0x0600018A RID: 394 RVA: 0x0000D494 File Offset: 0x0000B694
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

		// Token: 0x0600018B RID: 395 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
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

		// Token: 0x0600018C RID: 396 RVA: 0x0000D574 File Offset: 0x0000B774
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

		// Token: 0x0600018D RID: 397 RVA: 0x0000D5CC File Offset: 0x0000B7CC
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

		// Token: 0x0600018E RID: 398 RVA: 0x0000D668 File Offset: 0x0000B868
		public static bool ValiFloat(string str)
		{
			Regex regex = new Regex("^\\d*[0-9](|,\\d*[0-9]|.\\d*[0-9])?$");
			return regex.IsMatch(str);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000D697 File Offset: 0x0000B897
		public static void SetMessageError(ErrorProvider errorProvider, Control objValidate, string messageError)
		{
			errorProvider.SetError(objValidate, messageError);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000D6A3 File Offset: 0x0000B8A3
		public static void ResetMessageError(ErrorProvider errorProvider)
		{
			errorProvider.Clear();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000D6B0 File Offset: 0x0000B8B0
		public static string ReplaceString(string yourString)
		{
			return yourString.Replace("\r\n", "\n").Replace("\r", "\n");
		}

		// Token: 0x02000033 RID: 51
		public enum LoadingStatus
		{
			// Token: 0x04000091 RID: 145
			PreparingSearchCondition,
			// Token: 0x04000092 RID: 146
			RequestingData,
			// Token: 0x04000093 RID: 147
			PustDataIntoDataGrid,
			// Token: 0x04000094 RID: 148
			ProcessingDataBeforeUsing,
			// Token: 0x04000095 RID: 149
			PustDataIntoCrystalReport,
			// Token: 0x04000096 RID: 150
			WritetoFile
		}

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000195 RID: 405
		private delegate object PropertyGetInvoker(Control control, string propertyName);
	}
}
