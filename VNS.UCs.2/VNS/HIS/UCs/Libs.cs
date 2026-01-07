using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x02000005 RID: 5
	public class Libs
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00004BE8 File Offset: 0x00002DE8
		public static void AutocompletePhongKham(string madoituongkcb, AutoCompleteTextbox txtAuto)
		{
			DataTable dataTable = THU_VIEN_CHUNG.Get_PHONGKHAM(madoituongkcb);
			try
			{
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucKhoaphong.Columns.TenKhoaphong].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucKhoaphong.Columns.TenKhoaphong].ToString().Trim());
						string text2 = dataRow[DmucKhoaphong.Columns.MaKhoaphong].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p.Field(DmucKhoaphong.Columns.IdKhoaphong).ToString(),
					"#",
					p.Field(DmucKhoaphong.Columns.MaKhoaphong).ToString(),
					"@",
					p.Field(DmucKhoaphong.Columns.TenKhoaphong).ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				txtAuto.AutoCompleteList = autoCompleteList;
				txtAuto.TextAlign = HorizontalAlignment.Center;
				txtAuto.CaseSensitive = false;
				txtAuto.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004F14 File Offset: 0x00003114
		public static void AutocompleteKieuKham(string madoituongkcb, AutoCompleteTextbox txtAuto)
		{
			DataTable dataTable = THU_VIEN_CHUNG.Get_KIEUKHAM(madoituongkcb, -1m);
			try
			{
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucKieukham.Columns.TenKieukham].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucKieukham.Columns.TenKieukham].ToString().Trim());
						string text2 = dataRow[DmucKieukham.Columns.MaKieukham].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p.Field(DmucKieukham.Columns.IdKieukham).ToString(),
					"#",
					p.Field(DmucKieukham.Columns.MaKieukham).ToString(),
					"@",
					p.Field(DmucKieukham.Columns.TenKieukham).ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				txtAuto.AutoCompleteList = autoCompleteList;
				txtAuto.TextAlign = HorizontalAlignment.Center;
				txtAuto.CaseSensitive = false;
				txtAuto.MinTypedCharacters = 1;
			}
		}
	}
}
