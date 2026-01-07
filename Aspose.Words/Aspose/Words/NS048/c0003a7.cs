using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.Properties;

namespace Aspose.Words.NS048
{
	// Token: 0x02000407 RID: 1031
	internal class c0003a7
	{
		// Token: 0x060024F6 RID: 9462 RVA: 0x000CA218 File Offset: 0x000C8418
		static c0003a7()
		{
			c0001b7.m0005ff(new object[]
			{
				"\\brdrs",
				LineStyle.Single,
				"\\brdrth",
				LineStyle.Thick,
				"\\brdrdb",
				LineStyle.Double,
				"\\brdrdot",
				LineStyle.Dot,
				"\\brdrdash",
				LineStyle.DashLargeGap,
				"\\brdrhair",
				LineStyle.Hairline,
				"\\brdrinset",
				LineStyle.Inset,
				"\\brdrdashsm",
				LineStyle.DashSmallGap,
				"\\brdrdashd",
				LineStyle.DotDash,
				"\\brdrdashdd",
				LineStyle.DotDotDash,
				"\\brdroutset",
				LineStyle.Outset,
				"\\brdrtriple",
				LineStyle.Triple,
				"\\brdrtnthsg",
				LineStyle.ThinThickSmallGap,
				"\\brdrthtnsg",
				LineStyle.ThickThinSmallGap,
				"\\brdrtnthtnsg",
				LineStyle.ThinThickThinSmallGap,
				"\\brdrtnthmg",
				LineStyle.ThinThickMediumGap,
				"\\brdrthtnmg",
				LineStyle.ThickThinMediumGap,
				"\\brdrtnthtnmg",
				LineStyle.ThinThickThinMediumGap,
				"\\brdrtnthlg",
				LineStyle.ThinThickLargeGap,
				"\\brdrthtnlg",
				LineStyle.ThickThinLargeGap,
				"\\brdrtnthtnlg",
				LineStyle.ThinThickThinLargeGap,
				"\\brdrwavy",
				LineStyle.Wave,
				"\\brdrwavydb",
				LineStyle.DoubleWave,
				"\\brdrdashdotstr",
				LineStyle.DashDotStroker,
				"\\brdremboss",
				LineStyle.Emboss3D,
				"\\brdrengrave",
				LineStyle.Engrave3D
			}, c0003a7.f0005ac, c0003a7.f0005ad);
			c0001b7.m0005ff(new object[]
			{
				"3",
				PropertyType.Number,
				"5",
				PropertyType.Double,
				"64",
				PropertyType.DateTime,
				"11",
				PropertyType.Boolean,
				"30",
				PropertyType.String
			}, c0003a7.f00145b, c0003a7.f00145c);
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x000CA4D4 File Offset: 0x000C86D4
		internal static object m000ad1(string p0)
		{
			return c0001b7.m000601(c0003a7.f0005ac, p0);
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x000CA4E4 File Offset: 0x000C86E4
		internal static string m000ad2(LineStyle p0)
		{
			return (string)c0001b7.m000601(c0003a7.f0005ad, p0);
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x000CA4FC File Offset: 0x000C86FC
		internal static object m000ad3(string p0)
		{
			return c0001b7.m000601(c0003a7.f00145b, p0);
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x000CA50C File Offset: 0x000C870C
		internal static string m000ad4(PropertyType p0)
		{
			return (string)c0001b7.m000601(c0003a7.f00145c, p0);
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x000CA524 File Offset: 0x000C8724
		internal static object m000ad5(string p0)
		{
			switch (p0)
			{
			case "\\header":
			case "\\headerl":
				return HeaderFooterType.HeaderPrimary;
			case "\\footer":
			case "\\footerl":
				return HeaderFooterType.FooterPrimary;
			case "\\headerr":
				return HeaderFooterType.HeaderEven;
			case "\\headerf":
				return HeaderFooterType.HeaderFirst;
			case "\\footerr":
				return HeaderFooterType.FooterEven;
			case "\\footerf":
				return HeaderFooterType.FooterFirst;
			}
			return null;
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x000CA614 File Offset: 0x000C8814
		internal static string m000ad6(HeaderFooterType p0, bool p1)
		{
			switch (p0)
			{
			case HeaderFooterType.HeaderEven:
				return "\\headerl";
			case HeaderFooterType.FooterEven:
				return "\\footerl";
			case HeaderFooterType.FooterPrimary:
				if (!p1)
				{
					return "\\footer";
				}
				return "\\footerr";
			case HeaderFooterType.HeaderFirst:
				return "\\headerf";
			case HeaderFooterType.FooterFirst:
				return "\\footerf";
			}
			if (!p1)
			{
				return "\\header";
			}
			return "\\headerr";
		}

		// Token: 0x04001F02 RID: 7938
		private static readonly Hashtable f0005ac = new Hashtable();

		// Token: 0x04001F03 RID: 7939
		private static readonly Hashtable f0005ad = new Hashtable();

		// Token: 0x04001F04 RID: 7940
		private static readonly Hashtable f00145b = new Hashtable();

		// Token: 0x04001F05 RID: 7941
		private static readonly Hashtable f00145c = new Hashtable();
	}
}
