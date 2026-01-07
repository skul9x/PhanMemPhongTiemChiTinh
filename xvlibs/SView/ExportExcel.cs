using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace SView
{
	// Token: 0x02000038 RID: 56
	public class ExportExcel
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000137 RID: 311 RVA: 0x0000A274 File Offset: 0x00008474
		// (remove) Token: 0x06000138 RID: 312 RVA: 0x0000A2B0 File Offset: 0x000084B0
		public event ExportExcel.OnProgress _OnProgress;

		// Token: 0x0600013A RID: 314 RVA: 0x0000A2F8 File Offset: 0x000084F8
		public void exportToExcel(DataTable dtData, string fileName, string SheetName)
		{
			try
			{
				StreamWriter streamWriter = new StreamWriter(fileName);
				int num = 0;
				int num2 = 1;
				streamWriter.Write("<xml version>\r\n<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"\r\n xmlns:o=\"urn:schemas-microsoft-com:office:office\"\r\n xmlns:x=\"urn:schemas-    microsoft-com:office:excel\"\r\n xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">\r\n <Styles>\r\n <Style ss:ID=\"Default\" ss:Name=\"Normal\">\r\n <Alignment ss:Vertical=\"Bottom\"/>\r\n <Borders/>\r\n <Font/>\r\n <Interior/>\r\n <NumberFormat/>\r\n <Protection/>\r\n </Style>\r\n <Style ss:ID=\"BoldColumn\">\r\n <Font x:Family=\"Swiss\" ss:Bold=\"1\"/>\r\n </Style>\r\n <Style     ss:ID=\"StringLiteral\">\r\n <NumberFormat ss:Format=\"@\"/>\r\n </Style>\r\n <Style ss:ID=\"Decimal\">\r\n <NumberFormat ss:Format=\"0.0000\"/>\r\n </Style>\r\n <Style ss:ID=\"Integer\">\r\n <NumberFormat ss:Format=\"0\"/>\r\n </Style>\r\n <Style ss:ID=\"DateLiteral\">\r\n <NumberFormat ss:Format=\"mm/dd/yyyy;@\"/>\r\n </Style>\r\n </Styles>\r\n ");
				streamWriter.Write("<Worksheet ss:Name=\"Sheet" + SheetName + "\">");
				streamWriter.Write("<Table>");
				streamWriter.Write("<Row>");
				for (int i = 0; i < dtData.Columns.Count; i++)
				{
					streamWriter.Write("<Cell ss:StyleID=\"BoldColumn\"><Data ss:Type=\"String\">");
					streamWriter.Write(dtData.Columns[i].ColumnName);
					streamWriter.Write("</Data></Cell>");
				}
				streamWriter.Write("</Row>");
				int count = dtData.Rows.Count;
				foreach (object obj in dtData.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					this._OnProgress(num, count);
					if (num == 64000)
					{
						num = 0;
						num2++;
						streamWriter.Write("</Table>");
						streamWriter.Write(" </Worksheet>");
						streamWriter.Write("<Worksheet ss:Name=\"Sheet" + num2 + "\">");
						streamWriter.Write("<Table>");
					}
					streamWriter.Write("<Row>");
					int j = 0;
					while (j < dtData.Columns.Count)
					{
						Type type = dataRow[j].GetType();
						string text = type.ToString();
						if (text != null)
						{
							if (<PrivateImplementationDetails>{2CDBAF0B-E779-49B3-A79E-F9F78BD15CB8}.$$method0x6000138-1 == null)
							{
								<PrivateImplementationDetails>{2CDBAF0B-E779-49B3-A79E-F9F78BD15CB8}.$$method0x6000138-1 = new Dictionary<string, int>(10)
								{
									{
										"System.String",
										0
									},
									{
										"System.DateTime",
										1
									},
									{
										"System.Boolean",
										2
									},
									{
										"System.Int16",
										3
									},
									{
										"System.Int32",
										4
									},
									{
										"System.Int64",
										5
									},
									{
										"System.Byte",
										6
									},
									{
										"System.Decimal",
										7
									},
									{
										"System.Double",
										8
									},
									{
										"System.DBNull",
										9
									}
								};
							}
							int num3;
							if (<PrivateImplementationDetails>{2CDBAF0B-E779-49B3-A79E-F9F78BD15CB8}.$$method0x6000138-1.TryGetValue(text, out num3))
							{
								switch (num3)
								{
								case 0:
								{
									string text2 = dataRow[j].ToString();
									text2 = text2.Trim();
									text2 = text2.Replace("&", "&");
									text2 = text2.Replace(">", ">");
									text2 = text2.Replace("<", "<");
									streamWriter.Write("<Cell ss:StyleID=\"StringLiteral\"><Data ss:Type=\"String\">");
									streamWriter.Write(text2);
									streamWriter.Write("</Data></Cell>");
									break;
								}
								case 1:
								{
									DateTime dateTime = (DateTime)dataRow[j];
									string[] array = new string[12];
									string[] array2 = array;
									int num4 = 0;
									num3 = dateTime.Year;
									array2[num4] = num3.ToString();
									array[1] = "-";
									string[] array3 = array;
									int num5 = 2;
									string text3;
									if (dateTime.Month >= 10)
									{
										num3 = dateTime.Month;
										text3 = num3.ToString();
									}
									else
									{
										string str = "0";
										num3 = dateTime.Month;
										text3 = str + num3.ToString();
									}
									array3[num5] = text3;
									array[3] = "-";
									string[] array4 = array;
									int num6 = 4;
									string text4;
									if (dateTime.Day >= 10)
									{
										num3 = dateTime.Day;
										text4 = num3.ToString();
									}
									else
									{
										string str2 = "0";
										num3 = dateTime.Day;
										text4 = str2 + num3.ToString();
									}
									array4[num6] = text4;
									array[5] = "T";
									string[] array5 = array;
									int num7 = 6;
									string text5;
									if (dateTime.Hour >= 10)
									{
										num3 = dateTime.Hour;
										text5 = num3.ToString();
									}
									else
									{
										string str3 = "0";
										num3 = dateTime.Hour;
										text5 = str3 + num3.ToString();
									}
									array5[num7] = text5;
									array[7] = ":";
									string[] array6 = array;
									int num8 = 8;
									string text6;
									if (dateTime.Minute >= 10)
									{
										num3 = dateTime.Minute;
										text6 = num3.ToString();
									}
									else
									{
										string str4 = "0";
										num3 = dateTime.Minute;
										text6 = str4 + num3.ToString();
									}
									array6[num8] = text6;
									array[9] = ":";
									string[] array7 = array;
									int num9 = 10;
									string text7;
									if (dateTime.Second >= 10)
									{
										num3 = dateTime.Second;
										text7 = num3.ToString();
									}
									else
									{
										string str5 = "0";
										num3 = dateTime.Second;
										text7 = str5 + num3.ToString();
									}
									array7[num9] = text7;
									array[11] = ".000";
									string value = string.Concat(array);
									streamWriter.Write("<Cell ss:StyleID=\"DateLiteral\"><Data ss:Type=\"DateTime\">");
									streamWriter.Write(value);
									streamWriter.Write("</Data></Cell>");
									break;
								}
								case 2:
									streamWriter.Write("<Cell ss:StyleID=\"StringLiteral\"><Data ss:Type=\"String\">");
									streamWriter.Write(dataRow[j].ToString());
									streamWriter.Write("</Data></Cell>");
									break;
								case 3:
								case 4:
								case 5:
								case 6:
									streamWriter.Write("<Cell ss:StyleID=\"Integer\"><Data ss:Type=\"Number\">");
									streamWriter.Write(dataRow[j].ToString());
									streamWriter.Write("</Data></Cell>");
									break;
								case 7:
								case 8:
								{
									string text8 = dataRow[j].ToString();
									if (text8.Contains(".") || text8.Contains(","))
									{
									}
									streamWriter.Write("<Cell ss:StyleID=\"Decimal\"><Data ss:Type=\"Number\">");
									streamWriter.Write(text8);
									streamWriter.Write("</Data></Cell>");
									break;
								}
								case 9:
									streamWriter.Write("<Cell ss:StyleID=\"StringLiteral\"><Data ss:Type=\"String\">");
									streamWriter.Write("");
									streamWriter.Write("</Data></Cell>");
									break;
								default:
									goto IL_578;
								}
								j++;
								continue;
							}
						}
						IL_578:
						throw new Exception(type.ToString() + " not handled.");
					}
					streamWriter.Write("</Row>");
				}
				streamWriter.Write("</Table>");
				streamWriter.Write(" </Worksheet>");
				streamWriter.Write("</Workbook>");
				streamWriter.Close();
			}
			catch
			{
			}
		}

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x0600013C RID: 316
		public delegate void OnProgress(int currentRowIdx, int TotalRows);
	}
}
