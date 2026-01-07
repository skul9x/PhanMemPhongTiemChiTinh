using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS030
{
	// Token: 0x02000311 RID: 785
	internal class c000108
	{
		// Token: 0x06001BBC RID: 7100 RVA: 0x0008B3A4 File Offset: 0x000895A4
		static c000108()
		{
			c0001b7.m0005ff(new object[]
			{
				"continuous",
				SectionStart.Continuous,
				"evenPage",
				SectionStart.EvenPage,
				"nextColumn",
				SectionStart.NewColumn,
				"nextPage",
				SectionStart.NewPage,
				"oddPage",
				SectionStart.OddPage
			}, c000108.f000573, c000108.f000574);
			c0001b7.m0005ff(new object[]
			{
				"landscape",
				Orientation.Landscape,
				"portrait",
				Orientation.Portrait
			}, c000108.f000571, c000108.f000572);
			c0001b7.m0005ff(new object[]
			{
				"allPages",
				PageBorderAppliesTo.AllPages,
				"firstPage",
				PageBorderAppliesTo.FirstPage,
				"notFirstPage",
				PageBorderAppliesTo.OtherPages
			}, c000108.f00056f, c000108.f000570);
			c0001b7.m0005ff(new object[]
			{
				"page",
				PageBorderDistanceFrom.PageEdge,
				"text",
				PageBorderDistanceFrom.Text
			}, c000108.f00056d, c000108.f00056e);
			c0001b7.m0005ff(new object[]
			{
				"continuous",
				LineNumberRestartMode.Continuous,
				"newPage",
				LineNumberRestartMode.RestartPage,
				"newSection",
				LineNumberRestartMode.RestartSection
			}, c000108.f00056b, c000108.f00056c);
			c0001b7.m0005ff(new object[]
			{
				"hyphen",
				enum0001d6.f000a12,
				"period",
				enum0001d6.f000a13,
				"colon",
				enum0001d6.f000a14,
				"emDash",
				enum0001d6.f000a15,
				"enDash",
				enum0001d6.f000a16
			}, c000108.f000569, c000108.f00056a);
			c0001b7.m0005ff(new object[]
			{
				"top",
				PageVerticalAlignment.Top,
				"center",
				PageVerticalAlignment.Center,
				"both",
				PageVerticalAlignment.Justify,
				"bottom",
				PageVerticalAlignment.Bottom
			}, c000108.f000567, c000108.f000568);
			c0001b7.m0005ff(new object[]
			{
				"sectEnd",
				FootnoteLocation.EndOfSection,
				"pageBottom",
				FootnoteLocation.BottomOfPage,
				"beneathText",
				FootnoteLocation.BeneathText,
				"docEnd",
				FootnoteLocation.EndOfDocument
			}, c000108.f000565, c000108.f000566);
			c0001b7.m0005ff(new object[]
			{
				"continuous",
				FootnoteNumberingRule.Continuous,
				"eachSect",
				FootnoteNumberingRule.RestartSection,
				"eachPage",
				FootnoteNumberingRule.RestartPage
			}, c000108.f000563, c000108.f000564);
			c0001b7.m0005ff(new object[]
			{
				"default",
				enum0001dd.f00059c,
				"linesAndChars",
				enum0001dd.f000a4e,
				"lines",
				enum0001dd.f000a4f,
				"snapToChars",
				enum0001dd.f000a50
			}, c000108.f000561, c000108.f000562);
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x0008B7F8 File Offset: 0x000899F8
		internal static enum0001dd m00034e(string p0)
		{
			return (enum0001dd)c0001b7.m000600(c000108.f000561, p0, enum0001dd.f00059c);
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x0008B810 File Offset: 0x00089A10
		internal static string m00034f(enum0001dd p0)
		{
			return (string)c0001b7.m000600(c000108.f000562, p0, "");
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x0008B82C File Offset: 0x00089A2C
		internal static HeaderFooterType m000350(string p0, bool p1)
		{
			if (p0 != null)
			{
				if (!(p0 == "even"))
				{
					if (p0 == "first")
					{
						if (p1)
						{
							return HeaderFooterType.HeaderFirst;
						}
						return HeaderFooterType.FooterFirst;
					}
				}
				else
				{
					if (p1)
					{
						return HeaderFooterType.HeaderEven;
					}
					return HeaderFooterType.FooterEven;
				}
			}
			if (p1)
			{
				return HeaderFooterType.HeaderPrimary;
			}
			return HeaderFooterType.FooterPrimary;
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x0008B870 File Offset: 0x00089A70
		internal static string m000351(HeaderFooterType p0)
		{
			switch (p0)
			{
			case HeaderFooterType.HeaderEven:
			case HeaderFooterType.FooterEven:
				return "even";
			case HeaderFooterType.HeaderPrimary:
			case HeaderFooterType.FooterPrimary:
				return "default";
			case HeaderFooterType.HeaderFirst:
			case HeaderFooterType.FooterFirst:
				return "first";
			default:
				throw new InvalidOperationException(string.Intern("Unknown header footer type."));
			}
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x0008B8C4 File Offset: 0x00089AC4
		internal static FootnoteNumberingRule m000352(string p0)
		{
			return (FootnoteNumberingRule)c0001b7.m000600(c000108.f000563, p0, FootnoteNumberingRule.Continuous);
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x0008B8DC File Offset: 0x00089ADC
		internal static string m000353(object p0)
		{
			return (string)c0001b7.m000600(c000108.f000564, p0, "");
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x0008B8F4 File Offset: 0x00089AF4
		internal static FootnoteLocation m000354(string p0)
		{
			return (FootnoteLocation)c0001b7.m000600(c000108.f000565, p0, FootnoteLocation.EndOfSection);
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x0008B90C File Offset: 0x00089B0C
		internal static string m000355(object p0)
		{
			return (string)c0001b7.m000600(c000108.f000566, p0, "");
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x0008B924 File Offset: 0x00089B24
		internal static PageVerticalAlignment m000356(string p0)
		{
			return (PageVerticalAlignment)c0001b7.m000600(c000108.f000567, p0, PageVerticalAlignment.Top);
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x0008B93C File Offset: 0x00089B3C
		internal static string m000357(PageVerticalAlignment p0)
		{
			return (string)c0001b7.m000600(c000108.f000568, p0, "");
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x0008B958 File Offset: 0x00089B58
		internal static enum0001d6 m000358(string p0)
		{
			return (enum0001d6)c0001b7.m000600(c000108.f000569, p0, enum0001d6.f000a12);
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x0008B970 File Offset: 0x00089B70
		internal static string m000359(enum0001d6 p0)
		{
			return (string)c0001b7.m000600(c000108.f00056a, p0, "");
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x0008B98C File Offset: 0x00089B8C
		internal static LineNumberRestartMode m00035a(string p0)
		{
			return (LineNumberRestartMode)c0001b7.m000600(c000108.f00056b, p0, LineNumberRestartMode.RestartPage);
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x0008B9A4 File Offset: 0x00089BA4
		internal static string m00035b(LineNumberRestartMode p0)
		{
			return (string)c0001b7.m000600(c000108.f00056c, p0, "");
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x0008B9C0 File Offset: 0x00089BC0
		internal static PageBorderDistanceFrom m00035c(string p0)
		{
			return (PageBorderDistanceFrom)c0001b7.m000600(c000108.f00056d, p0, PageBorderDistanceFrom.PageEdge);
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x0008B9D8 File Offset: 0x00089BD8
		internal static string m00035d(PageBorderDistanceFrom p0)
		{
			return (string)c0001b7.m000600(c000108.f00056e, p0, "");
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x0008B9F4 File Offset: 0x00089BF4
		internal static PageBorderAppliesTo m00035e(string p0)
		{
			return (PageBorderAppliesTo)c0001b7.m000600(c000108.f00056f, p0, PageBorderAppliesTo.AllPages);
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x0008BA0C File Offset: 0x00089C0C
		internal static string m00035f(PageBorderAppliesTo p0)
		{
			return (string)c0001b7.m000600(c000108.f000570, p0, "");
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x0008BA28 File Offset: 0x00089C28
		internal static Orientation m000360(string p0)
		{
			return (Orientation)c0001b7.m000600(c000108.f000571, p0, Orientation.Portrait);
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x0008BA40 File Offset: 0x00089C40
		internal static string m000361(Orientation p0)
		{
			return (string)c0001b7.m000600(c000108.f000572, p0, "");
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x0008BA5C File Offset: 0x00089C5C
		internal static SectionStart m000362(string p0)
		{
			return (SectionStart)c0001b7.m000600(c000108.f000573, p0, SectionStart.NewPage);
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x0008BA74 File Offset: 0x00089C74
		internal static string m000363(SectionStart p0)
		{
			return (string)c0001b7.m000600(c000108.f000574, p0, "");
		}

		// Token: 0x040018A7 RID: 6311
		private static readonly Hashtable f000561 = new Hashtable();

		// Token: 0x040018A8 RID: 6312
		private static readonly Hashtable f000562 = new Hashtable();

		// Token: 0x040018A9 RID: 6313
		private static readonly Hashtable f000563 = new Hashtable();

		// Token: 0x040018AA RID: 6314
		private static readonly Hashtable f000564 = new Hashtable();

		// Token: 0x040018AB RID: 6315
		private static readonly Hashtable f000565 = new Hashtable();

		// Token: 0x040018AC RID: 6316
		private static readonly Hashtable f000566 = new Hashtable();

		// Token: 0x040018AD RID: 6317
		private static readonly Hashtable f000567 = new Hashtable();

		// Token: 0x040018AE RID: 6318
		private static readonly Hashtable f000568 = new Hashtable();

		// Token: 0x040018AF RID: 6319
		private static readonly Hashtable f000569 = new Hashtable();

		// Token: 0x040018B0 RID: 6320
		private static readonly Hashtable f00056a = new Hashtable();

		// Token: 0x040018B1 RID: 6321
		private static readonly Hashtable f00056b = new Hashtable();

		// Token: 0x040018B2 RID: 6322
		private static readonly Hashtable f00056c = new Hashtable();

		// Token: 0x040018B3 RID: 6323
		private static readonly Hashtable f00056d = new Hashtable();

		// Token: 0x040018B4 RID: 6324
		private static readonly Hashtable f00056e = new Hashtable();

		// Token: 0x040018B5 RID: 6325
		private static readonly Hashtable f00056f = new Hashtable();

		// Token: 0x040018B6 RID: 6326
		private static readonly Hashtable f000570 = new Hashtable();

		// Token: 0x040018B7 RID: 6327
		private static readonly Hashtable f000571 = new Hashtable();

		// Token: 0x040018B8 RID: 6328
		private static readonly Hashtable f000572 = new Hashtable();

		// Token: 0x040018B9 RID: 6329
		private static readonly Hashtable f000573 = new Hashtable();

		// Token: 0x040018BA RID: 6330
		private static readonly Hashtable f000574 = new Hashtable();
	}
}
