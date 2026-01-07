using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000017 RID: 23
	internal class \u000E\u008F\u0004
	{
		// Token: 0x06000115 RID: 277 RVA: 0x0000B654 File Offset: 0x00007E54
		static \u000E\u008F\u0004()
		{
			DateTimeFormatInfo dateTimeFormat = CultureInfo.CurrentCulture.DateTimeFormat;
			\u000E\u008F\u0004.\u0001 = new Dictionary<short, string>
			{
				{
					0,
					string.Empty
				},
				{
					1,
					"0"
				},
				{
					2,
					"0.00"
				},
				{
					3,
					"#,##0"
				},
				{
					4,
					"#,##0.00"
				},
				{
					5,
					"\"$\"#,##0_);(\"$\"#,##0)"
				},
				{
					6,
					"\"$\"#,##0_);[Red](\"$\"#,##0)"
				},
				{
					7,
					"\"$\"#,##0.00_);(\"$\"#,##0.00)"
				},
				{
					8,
					"\"$\"#,##0.00_);[Red](\"$\"#,##0.00)"
				},
				{
					9,
					"0%"
				},
				{
					10,
					"0.00%"
				},
				{
					11,
					"0.00E+00"
				},
				{
					12,
					"# ?/?"
				},
				{
					13,
					"# ??/??"
				},
				{
					14,
					dateTimeFormat.ShortDatePattern
				},
				{
					15,
					"D-MMM-YY"
				},
				{
					16,
					"D-MMM"
				},
				{
					17,
					"MMM-YY"
				},
				{
					18,
					"h:mm AM/PM"
				},
				{
					19,
					"h:mm:ss AM/PM"
				},
				{
					20,
					"H:mm"
				},
				{
					21,
					"H:mm:ss"
				},
				{
					22,
					"M/D/YY H:mm"
				},
				{
					37,
					"_(#,##0_);(#,##0)"
				},
				{
					38,
					"_(#,##0_);[Red](#,##0)"
				},
				{
					39,
					"_(#,##0.00_);(#,##0.00)"
				},
				{
					40,
					"_(#,##0.00_);[Red](#,##0.00)"
				},
				{
					41,
					"_(\"$\"* #,##0_);_(\"$\"* (#,##0);_(\"$\"* \"-\"_);_(@_)"
				},
				{
					42,
					"_(* #,##0_);_(* (#,##0);_(* \"-\"_);_(@_)"
				},
				{
					43,
					"_(* #,##0.00_);_(* \\(#,##0.00\\);_(* \"-\"??_);_(@_)"
				},
				{
					44,
					"_(\"$\"* #,##0.00_);_(\"$\"* \\(#,##0.00\\);_(\"$\"* \"-\"??_);_(@_)"
				},
				{
					45,
					"mm:ss"
				},
				{
					46,
					"[h]:mm:ss"
				},
				{
					47,
					"mm:ss.0"
				},
				{
					48,
					"##0.0E+0"
				},
				{
					49,
					"@"
				},
				{
					30,
					"M/D/YY"
				},
				{
					31,
					"YYYY\"年\"M\"月\"D\"日\""
				},
				{
					32,
					"hh\"時\"mm\"分\";@"
				},
				{
					33,
					"hh\"時\"mm\"分\"ss\"秒\";@"
				},
				{
					55,
					"YYYY\"年\"M\"月\""
				},
				{
					56,
					"M\"月\"D\"日\";@"
				},
				{
					57,
					"ge.M.D;@"
				},
				{
					58,
					"ggge\"年\"M\"月\"D\"日\";@"
				}
			};
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000B94C File Offset: 0x0000814C
		internal static IDictionary \u0096\u0098\u0004()
		{
			return \u000E\u008F\u0004.\u0001;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000B954 File Offset: 0x00008154
		internal static string \u0097\u0098\u0004(string fmt, DateTime value)
		{
			if (value >= \u000E\u008F\u0004.\u0005)
			{
				if (\u000E\u008F\u0004.\u0006 == null)
				{
					\u000E\u008F\u0004.\u0006 = new JapaneseCalendar();
				}
				int era = \u000E\u008F\u0004.\u0006.GetEra(value);
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "ggg", \u000E\u008F\u0004.\u0002[era - 1]);
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "gg", \u000E\u008F\u0004.\u0003[era - 1]);
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "g", \u000E\u008F\u0004.\u0004[era - 1]);
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "ee", \u000E\u008F\u0004.\u0006.GetYear(value).ToString("00"));
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "e", \u000E\u008F\u0004.\u0006.GetYear(value).ToString());
				return value.ToString(fmt);
			}
			fmt = fmt.Replace("ee", "yyyy");
			fmt = fmt.Replace("e", "yyyy");
			return value.ToString(fmt);
		}

		// Token: 0x040000EA RID: 234
		private static IDictionary \u0001;

		// Token: 0x040000EB RID: 235
		private static string[] \u0002 = new string[]
		{
			"明治",
			"大正",
			"昭和",
			"平成"
		};

		// Token: 0x040000EC RID: 236
		private static string[] \u0003 = new string[]
		{
			"明",
			"大",
			"昭",
			"平"
		};

		// Token: 0x040000ED RID: 237
		private static string[] \u0004 = new string[]
		{
			"'M'",
			"'T'",
			"'S'",
			"'H'"
		};

		// Token: 0x040000EE RID: 238
		private static DateTime \u0005 = new DateTime(1868, 9, 8);

		// Token: 0x040000EF RID: 239
		private static Calendar \u0006;
	}
}
