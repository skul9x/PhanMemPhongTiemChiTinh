using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using Microsoft.VisualBasic;
using NLog;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x0200000F RID: 15
	public class RocheCommunication
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002F70 File Offset: 0x00001170
		public static DataTable ReadOrders(string filePath)
		{
			DataTable dataTable = new DataTable("Order");
			dataTable.Columns.AddRange(new DataColumn[]
			{
				new DataColumn("Header", typeof(string)),
				new DataColumn("P", typeof(string)),
				new DataColumn("O", typeof(string)),
				new DataColumn("MA", typeof(string)),
				new DataColumn("KQ", typeof(string))
			});
			List<string> list = new List<string>();
			DataTable result;
			try
			{
				string directoryName = Path.GetDirectoryName(filePath);
				if (Utility.Laygiatrithamsohethong("ASTM_SECURITY", "0", false) == "1")
				{
					NetworkCredential cred = new NetworkCredential(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false));
					CredentialCache credentialCache = new CredentialCache();
					if (directoryName != null)
					{
						credentialCache.Add(new Uri(directoryName), "Basic", cred);
					}
				}
				using (StreamReader streamReader = new StreamReader(filePath))
				{
					while (streamReader.Peek() > -1)
					{
						list.Add(streamReader.ReadLine());
					}
					streamReader.BaseStream.Flush();
					streamReader.Close();
				}
				IEnumerable<string> source = from p in list.AsEnumerable<string>()
				where p.StartsWith("P")
				select p;
				IEnumerable<string> source2 = from p in list.AsEnumerable<string>()
				where p.StartsWith("H")
				select p;
				List<string> list2 = (from p in list.AsEnumerable<string>()
				where p.StartsWith("O")
				select p).ToList<string>();
				foreach (string text in list2)
				{
					string[] array = text.Split(new char[]
					{
						'|'
					});
					string text2 = array[2];
					string text3 = array[6];
					string[] array2 = array[4].Replace("^", "").Split(new char[]
					{
						'\\'
					});
					foreach (string value in array2)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Header"] = source2.FirstOrDefault<string>();
						dataRow["P"] = source.FirstOrDefault<string>();
						dataRow["O"] = string.Concat(new string[]
						{
							"O|1|",
							text2,
							"|ALL|||",
							text3,
							"|||||||||||||||||||F|"
						});
						dataRow["MA"] = value;
						dataRow["KQ"] = "";
						dataTable.Rows.Add(dataRow);
					}
				}
				dataTable.AcceptChanges();
				result = dataTable;
			}
			catch (Exception ex)
			{
				RocheCommunication.MyLog.Trace(ex.Message);
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003378 File Offset: 0x00001578
		public static int WriteResultMessage(string resultFolderPath, DataTable dtData)
		{
			int result;
			if (!Directory.Exists(resultFolderPath))
			{
				result = -1;
			}
			else if (dtData == null || dtData.Rows.Count <= 0)
			{
				result = -2;
			}
			else
			{
				string value = dtData.Rows[0]["Header"].ToString();
				string value2 = dtData.Rows[0]["P"].ToString();
				List<string> list = (from p in dtData.AsEnumerable()
				select p["O"].ToString()).Distinct<string>().ToList<string>();
				string value3 = "L|1|N";
				string value4 = "C|1||Test 11150 comment|";
				string path = Utility.FixedFolder(resultFolderPath) + "Result_Message.txt";
				if (Utility.Laygiatrithamsohethong("ASTM_SECURITY", "0", false) == "1")
				{
					NetworkCredential cred = new NetworkCredential(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false));
					CredentialCache credentialCache = new CredentialCache();
					credentialCache.Add(new Uri(resultFolderPath), "Basic", cred);
				}
				using (StreamWriter streamWriter = new StreamWriter(path, false))
				{
					streamWriter.WriteLine(value);
					streamWriter.WriteLine(value2);
					foreach (string text in list)
					{
						streamWriter.WriteLine(text);
						DataRow[] array = dtData.Select("O='" + text + "'");
						int num = 1;
						foreach (DataRow dataRow in array)
						{
							string value5 = string.Concat(new object[]
							{
								"R|",
								num,
								"|^^^",
								dataRow["MA"],
								"^^^^|",
								dataRow["KQ"],
								"|mmol/L||||F||||20121031115507||"
							});
							streamWriter.WriteLine(value5);
							streamWriter.WriteLine(value4);
							num++;
						}
					}
					streamWriter.WriteLine(value3);
					streamWriter.Flush();
					streamWriter.Close();
				}
				result = 0;
			}
			return result;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000366C File Offset: 0x0000186C
		public static int WriteOrderMessage(string orderFolderPath, DataTable dtData)
		{
			RocheCommunication.MyLog.Trace(string.Format("---Begin sent order to Rocher----", new object[0]));
			string uriString = orderFolderPath;
			int result;
			if (!Directory.Exists(orderFolderPath))
			{
				RocheCommunication.MyLog.Trace(string.Format("--- Path does not exist  ----", new object[0]));
				result = -1;
			}
			else if (dtData == null || dtData.Rows.Count <= 0)
			{
				RocheCommunication.MyLog.Trace(string.Format("--- Object does not exist  ----", new object[0]));
				result = -2;
			}
			else
			{
				string value = "H|\\^&|||VMS-HIS|||||PSM||P||" + Utility.GetYYYYMMDDHHMMSS(globalVariables.SysDate);
				string value2 = "";
				List<string> list = new List<string>();
				string value3 = "L|1|F";
				string text = Utility.sDbnull(dtData.Rows[0][KcbLuotkham.Columns.MaLuotkham], "");
				RocheCommunication.MyLog.Trace(string.Format("---Begin sent order to Rocher of maluotkham: {0}  ----", text));
				string text2 = Utility.DoTrim(Utility.sDbnull(dtData.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan], ""));
				string text3 = Utility.DoTrim(Utility.sDbnull(dtData.Rows[0][KcbDanhsachBenhnhan.Columns.DiaChi], ""));
				string text4 = Utility.DoTrim(Utility.sDbnull(dtData.Rows[0][KcbDanhsachBenhnhan.Columns.DienThoai], ""));
				string text5 = Utility.DoTrim(Utility.sDbnull(dtData.Rows[0][KcbLuotkham.Columns.MatheBhyt], ""));
				string[] array = text2.Split(new char[]
				{
					' '
				});
				string str = array[0];
				string str2 = text2.Substring(text2.IndexOf(' ') + 1);
				text2 = str + "^" + str2;
				string[] array2 = text3.Split(new char[]
				{
					','
				});
				string str3 = array2[0];
				string str4 = text3.Substring(text3.IndexOf(',') + 1);
				text3 = str3 + "^" + str4;
				value2 = string.Concat(new string[]
				{
					"P|1||",
					text,
					"||",
					text2,
					"||",
					Utility.sDbnull(dtData.Rows[0]["sngay_sinh"]),
					"|",
					Utility.sDbnull(dtData.Rows[0]["sgioi_tinh"]),
					"|",
					text3,
					"|",
					text4,
					"|",
					text5,
					"|"
				});
				List<string> list2 = (from p in dtData.AsEnumerable()
				select Utility.sDbnull(p["ma_chidinh"])).Distinct<string>().ToList<string>();
				int num = 1;
				foreach (string text6 in list2)
				{
					RocheCommunication.MyLog.Trace(string.Format("---Sent order to Rocher of machidinh: {0}  ----", text6));
					DataRow[] array3 = dtData.Select("ma_chidinh='" + text6 + "'");
					string text7 = string.Concat(new object[]
					{
						"O|",
						num,
						"|",
						text6,
						"||"
					});
					string text8 = "";
					string a = "";
					string text9 = "";
					string text10 = "";
					foreach (DataRow dataRow in array3)
					{
						if (text8 == "")
						{
							DateTime dtp = (DateTime)dataRow["ngay_chidinh"];
							text8 = Utility.GetYYYYMMDDHHMMSS(dtp);
						}
						if (a == "")
						{
							a = Utility.sDbnull(dataRow["ma_khoa_chidinh"], "KKB");
						}
						if (text9 == "")
						{
							text9 = Utility.sDbnull(dataRow["ten_nhanvien"], "");
						}
						if (text10 == "")
						{
							text10 = Utility.sDbnull(dataRow["id_phong_chidinh"], "");
						}
						string str5 = "^^^" + Utility.sDbnull(dataRow["ma_xetnghiem"]) + "\\";
						text7 += str5;
					}
					text7 = text7.Substring(0, text7.Length - 1);
					string text11 = text7;
					text7 = string.Concat(new string[]
					{
						text11,
						"|R|",
						text8,
						"|||||A|||||",
						text9,
						"||",
						text10,
						"||||||||O"
					});
					list.Add(text7);
					RocheCommunication.MyLog.Trace(string.Format("---End order to Rocher of machidinh: {0}  ----", text6));
				}
				if (!orderFolderPath.EndsWith("\\"))
				{
					orderFolderPath += "\\";
				}
				string text12 = Utility.GetSequence().ToString(CultureInfo.InvariantCulture);
				if (text12 == "-1")
				{
					text12 = Strings.Right("000000" + dtData.Rows[0][KcbChidinhcl.Columns.IdChidinh], 6);
				}
				else
				{
					text12 = Strings.Right("000000" + text12, 6);
				}
				string path = orderFolderPath + "Order" + text12 + ".txt";
				if (Utility.Laygiatrithamsohethong("ASTM_SECURITY", "0", false) == "1")
				{
					NetworkCredential cred = new NetworkCredential(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false));
					CredentialCache credentialCache = new CredentialCache();
					credentialCache.Add(new Uri(uriString), "Basic", cred);
				}
				using (StreamWriter streamWriter = new StreamWriter(path, false))
				{
					streamWriter.WriteLine(value);
					streamWriter.WriteLine(value2);
					foreach (string value4 in list)
					{
						streamWriter.WriteLine(value4);
					}
					streamWriter.WriteLine(value3);
					streamWriter.Flush();
					streamWriter.Close();
				}
				RocheCommunication.MyLog.Trace(string.Format("---End sent order to Rocher of maluotkham: {0}  ----", text));
				result = 0;
			}
			return result;
		}

		// Token: 0x04000031 RID: 49
		public static Logger MyLog = LogManager.GetLogger("ASTM_AnalysisService");
	}
}
