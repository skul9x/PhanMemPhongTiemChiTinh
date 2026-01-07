using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Excel.Core
{
	// Token: 0x0200002F RID: 47
	internal static class Helpers
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00003EB6 File Offset: 0x000020B6
		public static bool IsSingleByteEncoding(Encoding encoding)
		{
			return encoding.IsSingleByte;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003EBE File Offset: 0x000020BE
		public static double Int64BitsToDouble(long value)
		{
			return BitConverter.ToDouble(BitConverter.GetBytes(value), 0);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003EFD File Offset: 0x000020FD
		public static string ConvertEscapeChars(string input)
		{
			return Helpers.re.Replace(input, (Match m) => ((char)uint.Parse(m.Groups[1].Value, NumberStyles.HexNumber)).ToString());
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003F27 File Offset: 0x00002127
		public static object ConvertFromOATime(double value)
		{
			if (value >= 0.0 && value < 60.0)
			{
				value += 1.0;
			}
			return DateTime.FromOADate(value);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003F5C File Offset: 0x0000215C
		internal static void FixDataTypes(DataSet dataset)
		{
			List<DataTable> list = new List<DataTable>(dataset.Tables.Count);
			bool flag = false;
			foreach (object obj in dataset.Tables)
			{
				DataTable dataTable = (DataTable)obj;
				if (dataTable.Rows.Count == 0)
				{
					list.Add(dataTable);
				}
				else
				{
					DataTable dataTable2 = null;
					for (int i = 0; i < dataTable.Columns.Count; i++)
					{
						Type type = null;
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							if (!dataRow.IsNull(i))
							{
								Type type2 = dataRow[i].GetType();
								if (type2 != type)
								{
									if (type != null)
									{
										type = null;
										break;
									}
									type = type2;
								}
							}
						}
						if (type != null)
						{
							flag = true;
							if (dataTable2 == null)
							{
								dataTable2 = dataTable.Clone();
							}
							dataTable2.Columns[i].DataType = type;
						}
					}
					if (dataTable2 != null)
					{
						dataTable2.BeginLoadData();
						foreach (object obj3 in dataTable.Rows)
						{
							DataRow row = (DataRow)obj3;
							dataTable2.ImportRow(row);
						}
						dataTable2.EndLoadData();
						list.Add(dataTable2);
					}
					else
					{
						list.Add(dataTable);
					}
				}
			}
			if (flag)
			{
				dataset.Tables.Clear();
				dataset.Tables.AddRange(list.ToArray());
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000415C File Offset: 0x0000235C
		public static void AddColumnHandleDuplicate(DataTable table, string columnName)
		{
			string text = columnName;
			DataColumn dataColumn = table.Columns[columnName];
			int num = 1;
			while (dataColumn != null)
			{
				text = string.Format("{0}_{1}", columnName, num);
				dataColumn = table.Columns[text];
				num++;
			}
			table.Columns.Add(text, typeof(object));
		}

		// Token: 0x040000F1 RID: 241
		private static Regex re = new Regex("_x([0-9A-F]{4,4})_");
	}
}
