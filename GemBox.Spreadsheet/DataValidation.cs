using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000163 RID: 355
	public sealed class DataValidation
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x000447C3 File Offset: 0x000437C3
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x000447CB File Offset: 0x000437CB
		public DataValidationType Type { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x000447D4 File Offset: 0x000437D4
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x000447DC File Offset: 0x000437DC
		public DataValidationOperator Operator { get; set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x000447E5 File Offset: 0x000437E5
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x000447ED File Offset: 0x000437ED
		public bool IgnoreBlank { get; set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x000447F6 File Offset: 0x000437F6
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x000447FE File Offset: 0x000437FE
		public bool InCellDropdown { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00044807 File Offset: 0x00043807
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x0004480F File Offset: 0x0004380F
		public object Formula1 { get; set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x00044818 File Offset: 0x00043818
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x00044820 File Offset: 0x00043820
		public object Formula2 { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x00044829 File Offset: 0x00043829
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x00044831 File Offset: 0x00043831
		public bool ShowInputMessage { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0004483A File Offset: 0x0004383A
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x00044842 File Offset: 0x00043842
		public string InputMessageTitle { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0004484B File Offset: 0x0004384B
		// (set) Token: 0x06000B7F RID: 2943 RVA: 0x00044853 File Offset: 0x00043853
		public string InputMessage { get; set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x0004485C File Offset: 0x0004385C
		// (set) Token: 0x06000B81 RID: 2945 RVA: 0x00044864 File Offset: 0x00043864
		public bool ShowErrorAlert { get; set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x0004486D File Offset: 0x0004386D
		// (set) Token: 0x06000B83 RID: 2947 RVA: 0x00044875 File Offset: 0x00043875
		public DataValidationErrorStyle ErrorStyle { get; set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x0004487E File Offset: 0x0004387E
		// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00044886 File Offset: 0x00043886
		public string ErrorTitle { get; set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x0004488F File Offset: 0x0004388F
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x00044897 File Offset: 0x00043897
		public string ErrorMessage { get; set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x000448A0 File Offset: 0x000438A0
		// (set) Token: 0x06000B89 RID: 2953 RVA: 0x000448A8 File Offset: 0x000438A8
		public CellRangeCollection CellRanges { get; private set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x000448B1 File Offset: 0x000438B1
		// (set) Token: 0x06000B8B RID: 2955 RVA: 0x000448B9 File Offset: 0x000438B9
		private bk ImeMode { get; set; }

		// Token: 0x06000B8C RID: 2956 RVA: 0x000448C2 File Offset: 0x000438C2
		private DataValidation(CellRangeCollection A_0)
		{
			this.IgnoreBlank = true;
			this.InCellDropdown = true;
			this.ShowInputMessage = true;
			this.ShowErrorAlert = true;
			this.CellRanges = A_0;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000448ED File Offset: 0x000438ED
		public DataValidation() : this(new CellRangeCollection())
		{
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x000448FC File Offset: 0x000438FC
		public DataValidation(ExcelWorksheet worksheet, IEnumerable<string> cellReferences) : this()
		{
			if (worksheet == null)
			{
				throw new ArgumentNullException("worksheet");
			}
			if (cellReferences == null)
			{
				throw new ArgumentNullException("cellReferences");
			}
			foreach (string text in cellReferences)
			{
				if (!string.IsNullOrEmpty(text))
				{
					this.CellRanges.Add(DataValidation.a.b(text, worksheet));
				}
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0004497C File Offset: 0x0004397C
		public DataValidation(ExcelWorksheet worksheet, params string[] cellReferences) : this(worksheet, (IEnumerable<string>)cellReferences)
		{
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0004498C File Offset: 0x0004398C
		public DataValidation(IEnumerable<CellRange> cellRanges) : this()
		{
			if (cellRanges == null)
			{
				throw new ArgumentNullException("cellRanges");
			}
			foreach (CellRange cellRange in cellRanges)
			{
				if (cellRange != null)
				{
					this.CellRanges.Add(cellRange);
				}
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000449F0 File Offset: 0x000439F0
		public DataValidation(params CellRange[] cellRanges) : this((IEnumerable<CellRange>)cellRanges)
		{
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00044A00 File Offset: 0x00043A00
		internal DataValidation(DataValidation A_0, ExcelWorksheet A_1)
		{
			this.Type = A_0.Type;
			this.Operator = A_0.Operator;
			this.IgnoreBlank = A_0.IgnoreBlank;
			this.InCellDropdown = A_0.InCellDropdown;
			this.ShowInputMessage = A_0.ShowInputMessage;
			this.InputMessageTitle = A_0.InputMessageTitle;
			this.InputMessage = A_0.InputMessage;
			this.ShowErrorAlert = A_0.ShowErrorAlert;
			this.ErrorStyle = A_0.ErrorStyle;
			this.ErrorTitle = A_0.ErrorTitle;
			this.ErrorMessage = A_0.ErrorMessage;
			this.ImeMode = A_0.ImeMode;
			this.Formula1 = DataValidation.a(A_0.Formula1);
			this.Formula2 = DataValidation.a(A_0.Formula2);
			this.CellRanges = new CellRangeCollection(A_0.CellRanges, A_1);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00044AD8 File Offset: 0x00043AD8
		private static object a(object A_0)
		{
			if (A_0 == null)
			{
				return null;
			}
			Type type = A_0.GetType();
			if (type.IsValueType || A_0 is string)
			{
				return A_0;
			}
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>))
			{
				return Activator.CreateInstance(typeof(List<>).MakeGenericType(new Type[]
				{
					type.GetGenericArguments()[0]
				}), new object[]
				{
					A_0
				});
			}
			IEnumerable enumerable = A_0 as IEnumerable;
			if (enumerable != null)
			{
				List<object> list = new List<object>();
				foreach (object item in enumerable)
				{
					list.Add(item);
				}
				return list;
			}
			ICloneable cloneable = A_0 as ICloneable;
			if (cloneable != null)
			{
				return cloneable.Clone();
			}
			return A_0;
		}

		// Token: 0x040007D1 RID: 2001
		[CompilerGenerated]
		private DataValidationType a;

		// Token: 0x040007D2 RID: 2002
		[CompilerGenerated]
		private DataValidationOperator b;

		// Token: 0x040007D3 RID: 2003
		[CompilerGenerated]
		private bool c;

		// Token: 0x040007D4 RID: 2004
		[CompilerGenerated]
		private bool d;

		// Token: 0x040007D5 RID: 2005
		[CompilerGenerated]
		private object e;

		// Token: 0x040007D6 RID: 2006
		[CompilerGenerated]
		private object f;

		// Token: 0x040007D7 RID: 2007
		[CompilerGenerated]
		private bool g;

		// Token: 0x040007D8 RID: 2008
		[CompilerGenerated]
		private string h;

		// Token: 0x040007D9 RID: 2009
		[CompilerGenerated]
		private string i;

		// Token: 0x040007DA RID: 2010
		[CompilerGenerated]
		private bool j;

		// Token: 0x040007DB RID: 2011
		[CompilerGenerated]
		private DataValidationErrorStyle k;

		// Token: 0x040007DC RID: 2012
		[CompilerGenerated]
		private string l;

		// Token: 0x040007DD RID: 2013
		[CompilerGenerated]
		private string m;

		// Token: 0x040007DE RID: 2014
		[CompilerGenerated]
		private CellRangeCollection n;

		// Token: 0x040007DF RID: 2015
		[CompilerGenerated]
		private bk o;

		// Token: 0x02000165 RID: 357
		internal static class a
		{
			// Token: 0x06000B96 RID: 2966 RVA: 0x00044D9C File Offset: 0x00043D9C
			public static DataValidation a(XmlReader A_0, ExcelWorksheet A_1, bool A_2)
			{
				DataValidation dataValidation = new DataValidation(DataValidation.a.a(cj.f(A_0, "sqref"), A_1))
				{
					Type = DataValidation.a.a.a(cj.a(A_0, "type", "none")),
					Operator = DataValidation.a.b.a(cj.a(A_0, "operator", "between")),
					IgnoreBlank = cj.a(A_0, "allowBlank", false),
					InCellDropdown = !cj.a(A_0, "showDropDown", false),
					ShowInputMessage = cj.a(A_0, "showInputMessage", false),
					InputMessageTitle = fm.b(cj.a(A_0, "promptTitle", null)),
					InputMessage = fm.b(cj.a(A_0, "prompt", null)),
					ShowErrorAlert = cj.a(A_0, "showErrorMessage", false),
					ErrorStyle = DataValidation.a.c.a(cj.a(A_0, "errorStyle", "stop")),
					ErrorTitle = fm.b(cj.a(A_0, "errorTitle", null)),
					ErrorMessage = fm.b(cj.a(A_0, "error", null)),
					ImeMode = DataValidation.a.d.a(cj.a(A_0, "imeMode", "noControl"))
				};
				if (!A_0.IsEmptyElement)
				{
					bool flag = true;
					while ((!flag || A_0.Read()) && (!(A_0.LocalName == "dataValidation") || A_0.NodeType != XmlNodeType.EndElement))
					{
						flag = true;
						string localName;
						if (A_0.NodeType == XmlNodeType.Element && (localName = A_0.LocalName) != null)
						{
							if (!(localName == "formula1"))
							{
								if (localName == "formula2")
								{
									dataValidation.Formula2 = DataValidation.a.a(fm.b(A_0.ReadElementString()), dataValidation.Type, A_2);
									flag = false;
								}
							}
							else
							{
								dataValidation.Formula1 = DataValidation.a.a(fm.b(A_0.ReadElementString()), dataValidation.Type, A_2);
								flag = false;
							}
						}
					}
				}
				return dataValidation;
			}

			// Token: 0x06000B97 RID: 2967 RVA: 0x00044F84 File Offset: 0x00043F84
			public static void a(XmlWriter A_0, DataValidation A_1, bool A_2)
			{
				A_0.WriteStartElement("dataValidation");
				if (A_1.Type != DataValidationType.None)
				{
					A_0.WriteAttributeString("type", DataValidation.a.a.a(A_1.Type));
				}
				if (A_1.ErrorStyle != DataValidationErrorStyle.Stop)
				{
					A_0.WriteAttributeString("errorStyle", DataValidation.a.c.a(A_1.ErrorStyle));
				}
				if (A_1.Operator != DataValidationOperator.Between && A_1.Type != DataValidationType.None && A_1.Type != DataValidationType.List && A_1.Type != DataValidationType.Custom)
				{
					A_0.WriteAttributeString("operator", DataValidation.a.b.a(A_1.Operator));
				}
				if (A_1.ImeMode != bk.a)
				{
					A_0.WriteAttributeString("imeMode", DataValidation.a.d.a(A_1.ImeMode));
				}
				if (A_1.IgnoreBlank && A_1.Type != DataValidationType.None)
				{
					A_0.WriteAttributeString("allowBlank", cj.a(A_1.IgnoreBlank));
				}
				if (!A_1.InCellDropdown && A_1.Type == DataValidationType.List)
				{
					A_0.WriteAttributeString("showDropDown", cj.a(!A_1.InCellDropdown));
				}
				if (A_1.ShowInputMessage)
				{
					A_0.WriteAttributeString("showInputMessage", cj.a(A_1.ShowInputMessage));
				}
				if (A_1.ShowErrorAlert)
				{
					A_0.WriteAttributeString("showErrorMessage", cj.a(A_1.ShowErrorAlert));
				}
				if (!string.IsNullOrEmpty(A_1.ErrorTitle))
				{
					A_0.WriteAttributeString("errorTitle", global::o.b(A_1.ErrorTitle));
				}
				if (!string.IsNullOrEmpty(A_1.ErrorMessage))
				{
					A_0.WriteAttributeString("error", global::o.b(A_1.ErrorMessage));
				}
				if (!string.IsNullOrEmpty(A_1.InputMessageTitle))
				{
					A_0.WriteAttributeString("promptTitle", global::o.b(A_1.InputMessageTitle));
				}
				if (!string.IsNullOrEmpty(A_1.InputMessage))
				{
					A_0.WriteAttributeString("prompt", global::o.b(A_1.InputMessage));
				}
				A_0.WriteAttributeString("sqref", DataValidation.a.a(A_1.CellRanges));
				if (A_1.Formula1 != null && A_1.Type != DataValidationType.None)
				{
					A_0.WriteStartElement("formula1");
					A_0.WriteString(global::o.b(DataValidation.a.a(A_1.Formula1, A_1.Type, A_2)));
					A_0.WriteEndElement();
				}
				if (A_1.Formula2 != null && A_1.Type != DataValidationType.None && A_1.Type != DataValidationType.List && A_1.Type != DataValidationType.Custom && (A_1.Operator == DataValidationOperator.Between || A_1.Operator == DataValidationOperator.NotBetween))
				{
					A_0.WriteStartElement("formula2");
					A_0.WriteString(global::o.b(DataValidation.a.a(A_1.Formula2, A_1.Type, A_2)));
					A_0.WriteEndElement();
				}
				A_0.WriteEndElement();
			}

			// Token: 0x06000B98 RID: 2968 RVA: 0x00045204 File Offset: 0x00044204
			private static bool e(string A_0)
			{
				if (A_0 == null)
				{
					return false;
				}
				foreach (char c in A_0)
				{
					if (!char.IsLetter(c))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06000B99 RID: 2969 RVA: 0x00045240 File Offset: 0x00044240
			private static bool d(string A_0)
			{
				if (A_0 == null)
				{
					return false;
				}
				foreach (char c in A_0)
				{
					if (!char.IsDigit(c))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06000B9A RID: 2970 RVA: 0x0004527C File Offset: 0x0004427C
			private static string a(CellRangeCollection A_0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (CellRange a_ in A_0)
				{
					stringBuilder.Append(DataValidation.a.a(a_));
					stringBuilder.Append(' ');
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Length--;
				}
				return stringBuilder.ToString();
			}

			// Token: 0x06000B9B RID: 2971 RVA: 0x000452F8 File Offset: 0x000442F8
			private static string a(CellRange A_0)
			{
				if (A_0.Height == 1 && A_0.Width == 1)
				{
					return A_0.StartPosition;
				}
				if (A_0.Width == 1 && A_0.Height == 1048576)
				{
					string text = ExcelColumnCollection.ColumnIndexToName(A_0.FirstColumnIndex);
					return text + ":" + text;
				}
				if (A_0.Height == 1 && A_0.Width == 16384)
				{
					string text2 = ExcelRowCollection.RowIndexToName(A_0.FirstRowIndex);
					return text2 + ":" + text2;
				}
				return A_0.StartPosition + ":" + A_0.EndPosition;
			}

			// Token: 0x06000B9C RID: 2972 RVA: 0x00045394 File Offset: 0x00044394
			internal static CellRange b(string A_0, ExcelWorksheet A_1)
			{
				if (!A_0.Contains(":"))
				{
					return A_1.Cells.GetSubrange(A_0, A_0);
				}
				string[] array = A_0.Split(new char[]
				{
					':'
				});
				if (DataValidation.a.e(array[0]) && array[1] == array[0])
				{
					return A_1.Columns[array[0]].Cells;
				}
				if (DataValidation.a.d(array[0]) && array[1] == array[0])
				{
					return A_1.Rows[array[0]].Cells;
				}
				return A_1.Cells.GetSubrange(array[0], array[1]);
			}

			// Token: 0x06000B9D RID: 2973 RVA: 0x00045438 File Offset: 0x00044438
			private static CellRangeCollection a(string A_0, ExcelWorksheet A_1)
			{
				CellRangeCollection cellRangeCollection = new CellRangeCollection();
				foreach (string a_ in A_0.Trim().Split(new char[]
				{
					' '
				}))
				{
					cellRangeCollection.Add(DataValidation.a.b(a_, A_1));
				}
				return cellRangeCollection;
			}

			// Token: 0x06000B9E RID: 2974 RVA: 0x0004548C File Offset: 0x0004448C
			private static string c(string A_0)
			{
				if (A_0.StartsWith("=") && A_0.Length > 1)
				{
					return A_0.Substring(1, A_0.Length - 1);
				}
				return "\"" + A_0.Replace("\"", "\"\"") + "\"";
			}

			// Token: 0x06000B9F RID: 2975 RVA: 0x000454E0 File Offset: 0x000444E0
			private static string a(object A_0, DataValidationType A_1, bool A_2)
			{
				switch (Convert.GetTypeCode(A_0))
				{
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
				case TypeCode.Single:
					A_0 = Convert.ToDouble(A_0);
					break;
				}
				switch (A_1)
				{
				case DataValidationType.WholeNumber:
				case DataValidationType.Decimal:
				case DataValidationType.TextLength:
				{
					double? num = A_0 as double?;
					if (num != null)
					{
						return num.Value.ToString(CultureInfo.InvariantCulture);
					}
					decimal? num2 = A_0 as decimal?;
					if (num2 != null)
					{
						return num2.Value.ToString(CultureInfo.InvariantCulture);
					}
					return DataValidation.a.c(A_0.ToString());
				}
				case DataValidationType.List:
				{
					IEnumerable enumerable = A_0 as IEnumerable;
					if (!(enumerable is string))
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("\"");
						foreach (object obj in enumerable)
						{
							if (obj != null)
							{
								stringBuilder.Append(obj.ToString().Replace("\"", "\"\""));
								stringBuilder.Append(", ");
							}
						}
						if (stringBuilder.Length > 1)
						{
							stringBuilder.Length -= 2;
						}
						stringBuilder.Append("\"");
						return stringBuilder.ToString();
					}
					return DataValidation.a.c(A_0.ToString());
				}
				case DataValidationType.Date:
				{
					DateTime? dateTime = A_0 as DateTime?;
					if (dateTime != null)
					{
						return bd.a(dateTime.Value, A_2).ToString(CultureInfo.InvariantCulture);
					}
					return DataValidation.a.c(A_0.ToString());
				}
				case DataValidationType.Time:
				{
					TimeSpan? timeSpan = A_0 as TimeSpan?;
					if (timeSpan != null)
					{
						return bd.a(ExcelFile.a(A_2) + timeSpan.Value, A_2).ToString(CultureInfo.InvariantCulture);
					}
					return DataValidation.a.c(A_0.ToString());
				}
				default:
					return DataValidation.a.c(A_0.ToString());
				}
			}

			// Token: 0x06000BA0 RID: 2976 RVA: 0x00045724 File Offset: 0x00044724
			private static string b(string A_0)
			{
				if (string.IsNullOrEmpty(A_0))
				{
					return null;
				}
				if (!A_0.StartsWith("\"") || !A_0.EndsWith("\""))
				{
					return "=" + A_0;
				}
				if (A_0.Length <= 2)
				{
					return A_0;
				}
				return A_0.Substring(1, A_0.Length - 2).Replace("\"\"", "\"");
			}

			// Token: 0x06000BA1 RID: 2977 RVA: 0x0004578C File Offset: 0x0004478C
			private static object a(string A_0, DataValidationType A_1, bool A_2)
			{
				switch (A_1)
				{
				case DataValidationType.WholeNumber:
				case DataValidationType.TextLength:
				{
					int num;
					if (int.TryParse(A_0, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
					{
						return num;
					}
					long num2;
					if (long.TryParse(A_0, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
					{
						return num2;
					}
					return DataValidation.a.b(A_0);
				}
				case DataValidationType.Decimal:
				{
					double num3;
					if (double.TryParse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture, out num3))
					{
						return num3;
					}
					decimal num4;
					if (decimal.TryParse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture, out num4))
					{
						return num4;
					}
					return DataValidation.a.b(A_0);
				}
				case DataValidationType.List:
					if (A_0 != null && A_0.StartsWith("\"") && A_0.EndsWith("\"") && A_0.Length > 2)
					{
						List<string> list = new List<string>(A_0.Substring(1, A_0.Length - 2).Replace("\"\"", "\"").Split(new char[]
						{
							','
						}));
						if (DataValidation.a.a == null)
						{
							DataValidation.a.a = new Converter<string, string>(DataValidation.a.a);
						}
						return list.ConvertAll<string>(DataValidation.a.a);
					}
					return DataValidation.a.b(A_0);
				case DataValidationType.Date:
				{
					double num5;
					if (double.TryParse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture, out num5))
					{
						return ExcelCell.ConvertExcelNumberToDateTime(num5, A_2);
					}
					return DataValidation.a.b(A_0);
				}
				case DataValidationType.Time:
				{
					double num6;
					if (double.TryParse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture, out num6))
					{
						return ExcelCell.ConvertExcelNumberToDateTime(num6, A_2) - ExcelFile.a(A_2);
					}
					return DataValidation.a.b(A_0);
				}
				default:
					return DataValidation.a.b(A_0);
				}
			}

			// Token: 0x06000BA2 RID: 2978 RVA: 0x0004591F File Offset: 0x0004491F
			[CompilerGenerated]
			private static string a(string A_0)
			{
				return A_0.Trim();
			}

			// Token: 0x040007E0 RID: 2016
			[CompilerGenerated]
			private static Converter<string, string> a;

			// Token: 0x02000166 RID: 358
			private static class a
			{
				// Token: 0x06000BA3 RID: 2979 RVA: 0x00045928 File Offset: 0x00044928
				public static DataValidationType a(string A_0)
				{
					switch (A_0)
					{
					case "none":
						return DataValidationType.None;
					case "whole":
						return DataValidationType.WholeNumber;
					case "decimal":
						return DataValidationType.Decimal;
					case "list":
						return DataValidationType.List;
					case "date":
						return DataValidationType.Date;
					case "time":
						return DataValidationType.Time;
					case "textLength":
						return DataValidationType.TextLength;
					case "custom":
						return DataValidationType.Custom;
					}
					throw new SpreadsheetException("Invalid data validation type.");
				}

				// Token: 0x06000BA4 RID: 2980 RVA: 0x00045A08 File Offset: 0x00044A08
				public static string a(DataValidationType A_0)
				{
					switch (A_0)
					{
					case DataValidationType.None:
						return "none";
					case DataValidationType.WholeNumber:
						return "whole";
					case DataValidationType.Decimal:
						return "decimal";
					case DataValidationType.List:
						return "list";
					case DataValidationType.Date:
						return "date";
					case DataValidationType.Time:
						return "time";
					case DataValidationType.TextLength:
						return "textLength";
					case DataValidationType.Custom:
						return "custom";
					default:
						throw new SpreadsheetException("Not supported data validation type.");
					}
				}

				// Token: 0x040007E1 RID: 2017
				private const string a = "none";

				// Token: 0x040007E2 RID: 2018
				private const string b = "whole";

				// Token: 0x040007E3 RID: 2019
				private const string c = "decimal";

				// Token: 0x040007E4 RID: 2020
				private const string d = "list";

				// Token: 0x040007E5 RID: 2021
				private const string e = "date";

				// Token: 0x040007E6 RID: 2022
				private const string f = "time";

				// Token: 0x040007E7 RID: 2023
				private const string g = "textLength";

				// Token: 0x040007E8 RID: 2024
				private const string h = "custom";
			}

			// Token: 0x02000167 RID: 359
			private static class b
			{
				// Token: 0x06000BA5 RID: 2981 RVA: 0x00045A7C File Offset: 0x00044A7C
				public static DataValidationOperator a(string A_0)
				{
					switch (A_0)
					{
					case "between":
						return DataValidationOperator.Between;
					case "notBetween":
						return DataValidationOperator.NotBetween;
					case "equal":
						return DataValidationOperator.Equal;
					case "notEqual":
						return DataValidationOperator.NotEqual;
					case "lessThan":
						return DataValidationOperator.LessThan;
					case "lessThanOrEqual":
						return DataValidationOperator.LessThanOrEqual;
					case "greaterThan":
						return DataValidationOperator.GreaterThan;
					case "greaterThanOrEqual":
						return DataValidationOperator.GreaterThanOrEqual;
					}
					throw new SpreadsheetException("Invalid data validation operator.");
				}

				// Token: 0x06000BA6 RID: 2982 RVA: 0x00045B5C File Offset: 0x00044B5C
				public static string a(DataValidationOperator A_0)
				{
					switch (A_0)
					{
					case DataValidationOperator.Between:
						return "between";
					case DataValidationOperator.NotBetween:
						return "notBetween";
					case DataValidationOperator.Equal:
						return "equal";
					case DataValidationOperator.NotEqual:
						return "notEqual";
					case DataValidationOperator.LessThan:
						return "lessThan";
					case DataValidationOperator.LessThanOrEqual:
						return "lessThanOrEqual";
					case DataValidationOperator.GreaterThan:
						return "greaterThan";
					case DataValidationOperator.GreaterThanOrEqual:
						return "greaterThanOrEqual";
					default:
						throw new SpreadsheetException("Not supported data validation operator.");
					}
				}

				// Token: 0x040007E9 RID: 2025
				private const string a = "between";

				// Token: 0x040007EA RID: 2026
				private const string b = "notBetween";

				// Token: 0x040007EB RID: 2027
				private const string c = "equal";

				// Token: 0x040007EC RID: 2028
				private const string d = "notEqual";

				// Token: 0x040007ED RID: 2029
				private const string e = "lessThan";

				// Token: 0x040007EE RID: 2030
				private const string f = "lessThanOrEqual";

				// Token: 0x040007EF RID: 2031
				private const string g = "greaterThan";

				// Token: 0x040007F0 RID: 2032
				private const string h = "greaterThanOrEqual";
			}

			// Token: 0x02000168 RID: 360
			private static class c
			{
				// Token: 0x06000BA7 RID: 2983 RVA: 0x00045BD0 File Offset: 0x00044BD0
				public static DataValidationErrorStyle a(string A_0)
				{
					if (A_0 != null)
					{
						if (A_0 == "stop")
						{
							return DataValidationErrorStyle.Stop;
						}
						if (A_0 == "warning")
						{
							return DataValidationErrorStyle.Warning;
						}
						if (A_0 == "information")
						{
							return DataValidationErrorStyle.Information;
						}
					}
					throw new SpreadsheetException("Invalid data validation error style.");
				}

				// Token: 0x06000BA8 RID: 2984 RVA: 0x00045C1C File Offset: 0x00044C1C
				public static string a(DataValidationErrorStyle A_0)
				{
					switch (A_0)
					{
					case DataValidationErrorStyle.Stop:
						return "stop";
					case DataValidationErrorStyle.Warning:
						return "warning";
					case DataValidationErrorStyle.Information:
						return "information";
					default:
						throw new SpreadsheetException("Not supported data validation error style.");
					}
				}

				// Token: 0x040007F1 RID: 2033
				private const string a = "stop";

				// Token: 0x040007F2 RID: 2034
				private const string b = "warning";

				// Token: 0x040007F3 RID: 2035
				private const string c = "information";
			}

			// Token: 0x02000169 RID: 361
			private static class d
			{
				// Token: 0x06000BA9 RID: 2985 RVA: 0x00045C5C File Offset: 0x00044C5C
				public static bk a(string A_0)
				{
					switch (A_0)
					{
					case "noControl":
						return bk.a;
					case "off":
						return bk.b;
					case "on":
						return bk.c;
					case "disabled":
						return bk.d;
					case "hiragana":
						return bk.e;
					case "fullKatakana":
						return bk.f;
					case "halfKatakana":
						return bk.g;
					case "fullAlpha":
						return bk.h;
					case "halfAlpha":
						return bk.i;
					case "fullHangul":
						return bk.j;
					case "halfHangul":
						return bk.k;
					}
					throw new SpreadsheetException("Invalid data validation IME mode.");
				}

				// Token: 0x06000BAA RID: 2986 RVA: 0x00045D78 File Offset: 0x00044D78
				public static string a(bk A_0)
				{
					switch (A_0)
					{
					case bk.a:
						return "noControl";
					case bk.b:
						return "off";
					case bk.c:
						return "on";
					case bk.d:
						return "disabled";
					case bk.e:
						return "hiragana";
					case bk.f:
						return "fullKatakana";
					case bk.g:
						return "halfKatakana";
					case bk.h:
						return "fullAlpha";
					case bk.i:
						return "halfAlpha";
					case bk.j:
						return "fullHangul";
					case bk.k:
						return "halfHangul";
					default:
						throw new SpreadsheetException("Not supported data validation IME mode.");
					}
				}

				// Token: 0x040007F4 RID: 2036
				private const string a = "noControl";

				// Token: 0x040007F5 RID: 2037
				private const string b = "off";

				// Token: 0x040007F6 RID: 2038
				private const string c = "on";

				// Token: 0x040007F7 RID: 2039
				private const string d = "disabled";

				// Token: 0x040007F8 RID: 2040
				private const string e = "hiragana";

				// Token: 0x040007F9 RID: 2041
				private const string f = "fullKatakana";

				// Token: 0x040007FA RID: 2042
				private const string g = "halfKatakana";

				// Token: 0x040007FB RID: 2043
				private const string h = "fullAlpha";

				// Token: 0x040007FC RID: 2044
				private const string i = "halfAlpha";

				// Token: 0x040007FD RID: 2045
				private const string j = "fullHangul";

				// Token: 0x040007FE RID: 2046
				private const string k = "halfHangul";
			}
		}
	}
}
