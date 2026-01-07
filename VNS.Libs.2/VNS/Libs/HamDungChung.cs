using System;
using System.Drawing;
using C1.C1Excel;

namespace VNS.Libs
{
	// Token: 0x0200002F RID: 47
	public class HamDungChung
	{
		// Token: 0x060003A9 RID: 937 RVA: 0x00009B68 File Offset: 0x00007D68
		public static XLStyle styleAllBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				AlignHorz = XLAlignHorzEnum.Right,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00009BB4 File Offset: 0x00007DB4
		public static XLStyle styleStringAllBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Format = "",
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true,
				Locked = true
			};
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00009C2C File Offset: 0x00007E2C
		public static XLStyle styleNumber_UnStyle(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00009CA4 File Offset: 0x00007EA4
		public static XLStyle styleNumber(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "#,##0.00",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00009D1C File Offset: 0x00007F1C
		public static XLStyle styleNumber_Bold(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00009D94 File Offset: 0x00007F94
		public static XLStyle styleNumber_Right(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00009E0C File Offset: 0x0000800C
		public static XLStyle styleStringCenter_Rotate(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Center,
				Rotation = 90,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00009E8C File Offset: 0x0000808C
		public static XLStyle styleStringCenter_Bold(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00009F04 File Offset: 0x00008104
		public static XLStyle styleStringCenter(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00009F7C File Offset: 0x0000817C
		public static XLStyle styleStringLeft(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Left,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				WordWrap = true,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00009FFC File Offset: 0x000081FC
		public static XLStyle styleStringRight(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				WordWrap = true,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0000A07C File Offset: 0x0000827C
		public static XLStyle styleStringLeft_Bold(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Left,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0000A0F4 File Offset: 0x000082F4
		public static XLStyle styleDecimalAllBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "### ### ### ### ##0.00",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000A16C File Offset: 0x0000836C
		public static XLStyle StyleTiTle(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 12f, FontStyle.Bold),
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Double,
				WordWrap = true
			};
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0000A1C8 File Offset: 0x000083C8
		public static XLStyle StyleTiTleCenter(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 12f, FontStyle.Italic),
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				WordWrap = true
			};
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000A214 File Offset: 0x00008414
		public static XLStyle StyleTiTleKy(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 12f, FontStyle.Bold),
				AlignVert = XLAlignVertEnum.Center,
				WordWrap = false
			};
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000A258 File Offset: 0x00008458
		public static XLStyle styleLevel_1(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 14f, FontStyle.Bold),
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true
			};
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000A2BC File Offset: 0x000084BC
		public static XLStyle styleLevel_2(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true
			};
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000A320 File Offset: 0x00008520
		public static XLStyle styleLevel_3(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold | FontStyle.Italic),
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true
			};
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000A384 File Offset: 0x00008584
		public static XLStyle styleLevel_4(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Italic),
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true
			};
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000A3E8 File Offset: 0x000085E8
		public static XLStyle styleDecimalBoldAllBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "### ### ### ### ### ### ##0.00",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Hair,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000A460 File Offset: 0x00008660
		public static XLStyle styleNumberDecimalBoldAllBorder_Null(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Format = "### ### ### ### ### ### ##0.00",
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000A4D8 File Offset: 0x000086D8
		public static XLStyle styleDecimalBoldAllBorder_Null(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Format = "#,##0.00",
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000A550 File Offset: 0x00008750
		public static XLStyle styleStringCenter_UnBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "### ### ### ### ###",
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.None,
				BorderTop = XLLineStyleEnum.None,
				BorderRight = XLLineStyleEnum.None,
				BorderLeft = XLLineStyleEnum.None,
				Locked = false
			};
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000A5C8 File Offset: 0x000087C8
		public static XLStyle styleDecimalBoldAllBorder_Money(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Format = "#,##0.00",
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000A640 File Offset: 0x00008840
		public static XLStyle styleDecimalBoldAllBorder_Null_TimKiem(C1XLBook book)
		{
			return new XLStyle(book)
			{
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000A694 File Offset: 0x00008894
		public static XLStyle styleNumberDecimalBoldAllBorder_So0(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "### ### ### ### ### ### ##0.00",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000A70C File Offset: 0x0000890C
		public static XLStyle styleDecimalBoldAllBorder_So0(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "#,##0.00",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000A784 File Offset: 0x00008984
		public static XLStyle To_o(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "#,##0.00",
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				WordWrap = true,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000A804 File Offset: 0x00008A04
		public static XLStyle styleStringItalicAllBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold | FontStyle.Italic),
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Hair,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true
			};
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000A868 File Offset: 0x00008A68
		public static XLStyle styleDecimalItalicAllBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold | FontStyle.Italic),
				Format = "### ### ### ### ### ### ##0.00",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Hair,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000A8E0 File Offset: 0x00008AE0
		public static XLStyle styleRightMediumBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				AlignHorz = XLAlignHorzEnum.Right,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Hair,
				BorderRight = XLLineStyleEnum.Medium,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000A92C File Offset: 0x00008B2C
		public static XLStyle styleTopMediumBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Medium,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true,
				Locked = false
			};
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000A988 File Offset: 0x00008B88
		public static XLStyle styleAllThinBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Thin,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true,
				Locked = false
			};
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000A9E4 File Offset: 0x00008BE4
		public static XLStyle styleTopThinBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				AlignHorz = XLAlignHorzEnum.Right,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Thin,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true,
				Locked = false
			};
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000AA38 File Offset: 0x00008C38
		public static XLStyle styleStringCenterAllBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Hair,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true,
				Locked = false
			};
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000AAAC File Offset: 0x00008CAC
		public static XLStyle styleStringBoldCenterAllBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				AlignHorz = XLAlignHorzEnum.Center,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Hair,
				BorderRight = XLLineStyleEnum.Thin,
				BorderLeft = XLLineStyleEnum.Thin,
				WordWrap = true,
				Locked = false
			};
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000AB20 File Offset: 0x00008D20
		public static XLStyle styleDecimalRightMediumBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Regular),
				Format = "### ### ### ### ###.0",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Hair,
				BorderRight = XLLineStyleEnum.Medium,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000AB98 File Offset: 0x00008D98
		public static XLStyle styleDecimalBoldRightMediumBorder(C1XLBook book)
		{
			return new XLStyle(book)
			{
				Font = new Font("Times New Roman", 11f, FontStyle.Bold),
				Format = "### ### ### ### ###.0",
				AlignHorz = XLAlignHorzEnum.Right,
				AlignVert = XLAlignVertEnum.Center,
				BorderBottom = XLLineStyleEnum.Hair,
				BorderTop = XLLineStyleEnum.Hair,
				BorderRight = XLLineStyleEnum.Medium,
				BorderLeft = XLLineStyleEnum.Thin,
				Locked = false
			};
		}
	}
}
