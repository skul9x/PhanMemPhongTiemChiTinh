using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS028
{
	// Token: 0x020002EF RID: 751
	internal class c0000e4
	{
		// Token: 0x06001AB5 RID: 6837 RVA: 0x0007E894 File Offset: 0x0007CA94
		static c0000e4()
		{
			c0001b7.m0005ff(new object[]
			{
				"continuous",
				SectionStart.Continuous,
				"even-page",
				SectionStart.EvenPage,
				"next-column",
				SectionStart.NewColumn,
				"next-page",
				SectionStart.NewPage,
				"odd-page",
				SectionStart.OddPage
			}, c0000e4.f000573, c0000e4.f000574);
			c0001b7.m0005ff(new object[]
			{
				"landscape",
				Orientation.Landscape,
				"portrait",
				Orientation.Portrait
			}, c0000e4.f000571, c0000e4.f000572);
			c0001b7.m0005ff(new object[]
			{
				"all-pages",
				PageBorderAppliesTo.AllPages,
				"first-page",
				PageBorderAppliesTo.FirstPage,
				"not-first-page",
				PageBorderAppliesTo.OtherPages
			}, c0000e4.f00056f, c0000e4.f000570);
			c0001b7.m0005ff(new object[]
			{
				"page",
				PageBorderDistanceFrom.PageEdge,
				"text",
				PageBorderDistanceFrom.Text
			}, c0000e4.f00056d, c0000e4.f00056e);
			c0001b7.m0005ff(new object[]
			{
				"continuous",
				LineNumberRestartMode.Continuous,
				"new-page",
				LineNumberRestartMode.RestartPage,
				"new-section",
				LineNumberRestartMode.RestartSection
			}, c0000e4.f00056b, c0000e4.f00056c);
			c0001b7.m0005ff(new object[]
			{
				"hyphen",
				enum0001d6.f000a12,
				"period",
				enum0001d6.f000a13,
				"colon",
				enum0001d6.f000a14,
				"em-dash",
				enum0001d6.f000a15,
				"en-dash",
				enum0001d6.f000a16
			}, c0000e4.f000569, c0000e4.f00056a);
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
			}, c0000e4.f000567, c0000e4.f000568);
			c0001b7.m0005ff(new object[]
			{
				"sect-end",
				FootnoteLocation.EndOfSection,
				"page-bottom",
				FootnoteLocation.BottomOfPage,
				"beneath-text",
				FootnoteLocation.BeneathText,
				"doc-end",
				FootnoteLocation.EndOfDocument
			}, c0000e4.f000565, c0000e4.f000566);
			c0001b7.m0005ff(new object[]
			{
				"continuous",
				FootnoteNumberingRule.Continuous,
				"each-sect",
				FootnoteNumberingRule.RestartSection,
				"each-page",
				FootnoteNumberingRule.RestartPage
			}, c0000e4.f000563, c0000e4.f000564);
			c0001b7.m0005ff(new object[]
			{
				"",
				enum0001dd.f00059c,
				"lines-and-chars",
				enum0001dd.f000a4e,
				"lines",
				enum0001dd.f000a4f,
				"snap-to-chars",
				enum0001dd.f000a50
			}, c0000e4.f000561, c0000e4.f000562);
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x0007ECE8 File Offset: 0x0007CEE8
		internal static enum0001dd m00028c(string p0)
		{
			return (enum0001dd)c0001b7.m000600(c0000e4.f000561, p0, enum0001dd.f00059c);
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x0007ED00 File Offset: 0x0007CF00
		internal static string m00028d(enum0001dd p0)
		{
			return (string)c0001b7.m000600(c0000e4.f000562, p0, "");
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x0007ED1C File Offset: 0x0007CF1C
		internal static HeaderFooterType m00028e(string p0, bool p1)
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

		// Token: 0x06001ABA RID: 6842 RVA: 0x0007ED60 File Offset: 0x0007CF60
		internal static string m00028f(HeaderFooterType p0)
		{
			switch (p0)
			{
			case HeaderFooterType.HeaderEven:
			case HeaderFooterType.FooterEven:
				return "even";
			case HeaderFooterType.HeaderPrimary:
			case HeaderFooterType.FooterPrimary:
				return "odd";
			case HeaderFooterType.HeaderFirst:
			case HeaderFooterType.FooterFirst:
				return "first";
			default:
				throw new InvalidOperationException(string.Intern("Unknown header footer type."));
			}
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x0007EDB4 File Offset: 0x0007CFB4
		internal static FootnoteNumberingRule m000290(string p0)
		{
			return (FootnoteNumberingRule)c0001b7.m000600(c0000e4.f000563, p0, FootnoteNumberingRule.Continuous);
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x0007EDCC File Offset: 0x0007CFCC
		internal static string m000291(object p0)
		{
			return (string)c0001b7.m000600(c0000e4.f000564, p0, "");
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x0007EDE4 File Offset: 0x0007CFE4
		internal static FootnoteLocation m000292(string p0)
		{
			return (FootnoteLocation)c0001b7.m000600(c0000e4.f000565, p0, FootnoteLocation.EndOfSection);
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x0007EDFC File Offset: 0x0007CFFC
		internal static string m000293(object p0)
		{
			return (string)c0001b7.m000600(c0000e4.f000566, p0, "");
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x0007EE14 File Offset: 0x0007D014
		internal static PageVerticalAlignment m000294(string p0)
		{
			return (PageVerticalAlignment)c0001b7.m000600(c0000e4.f000567, p0, PageVerticalAlignment.Top);
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x0007EE2C File Offset: 0x0007D02C
		internal static string m000295(PageVerticalAlignment p0)
		{
			return (string)c0001b7.m000600(c0000e4.f000568, p0, "");
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x0007EE48 File Offset: 0x0007D048
		internal static enum0001d6 m000296(string p0)
		{
			return (enum0001d6)c0001b7.m000600(c0000e4.f000569, p0, enum0001d6.f000a12);
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x0007EE60 File Offset: 0x0007D060
		internal static string m000297(enum0001d6 p0)
		{
			return (string)c0001b7.m000600(c0000e4.f00056a, p0, "");
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x0007EE7C File Offset: 0x0007D07C
		internal static LineNumberRestartMode m000298(string p0)
		{
			return (LineNumberRestartMode)c0001b7.m000600(c0000e4.f00056b, p0, LineNumberRestartMode.RestartPage);
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0007EE94 File Offset: 0x0007D094
		internal static string m000299(LineNumberRestartMode p0)
		{
			return (string)c0001b7.m000600(c0000e4.f00056c, p0, "");
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x0007EEB0 File Offset: 0x0007D0B0
		internal static PageBorderDistanceFrom m00029a(string p0)
		{
			return (PageBorderDistanceFrom)c0001b7.m000600(c0000e4.f00056d, p0, PageBorderDistanceFrom.PageEdge);
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x0007EEC8 File Offset: 0x0007D0C8
		internal static string m00029b(PageBorderDistanceFrom p0)
		{
			return (string)c0001b7.m000600(c0000e4.f00056e, p0, "");
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x0007EEE4 File Offset: 0x0007D0E4
		internal static PageBorderAppliesTo m00029c(string p0)
		{
			return (PageBorderAppliesTo)c0001b7.m000600(c0000e4.f00056f, p0, PageBorderAppliesTo.AllPages);
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0007EEFC File Offset: 0x0007D0FC
		internal static string m00029d(PageBorderAppliesTo p0)
		{
			return (string)c0001b7.m000600(c0000e4.f000570, p0, "");
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x0007EF18 File Offset: 0x0007D118
		internal static Orientation m00029e(string p0)
		{
			return (Orientation)c0001b7.m000600(c0000e4.f000571, p0, Orientation.Portrait);
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x0007EF30 File Offset: 0x0007D130
		internal static string m00029f(Orientation p0)
		{
			return (string)c0001b7.m000600(c0000e4.f000572, p0, "");
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x0007EF4C File Offset: 0x0007D14C
		internal static SectionStart m0002a0(string p0)
		{
			return (SectionStart)c0001b7.m000600(c0000e4.f000573, p0, SectionStart.NewPage);
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x0007EF64 File Offset: 0x0007D164
		internal static string m0002a1(SectionStart p0)
		{
			return (string)c0001b7.m000600(c0000e4.f000574, p0, "");
		}

		// Token: 0x04001841 RID: 6209
		private static Hashtable f000561 = new Hashtable();

		// Token: 0x04001842 RID: 6210
		private static Hashtable f000562 = new Hashtable();

		// Token: 0x04001843 RID: 6211
		private static Hashtable f000563 = new Hashtable();

		// Token: 0x04001844 RID: 6212
		private static Hashtable f000564 = new Hashtable();

		// Token: 0x04001845 RID: 6213
		private static Hashtable f000565 = new Hashtable();

		// Token: 0x04001846 RID: 6214
		private static Hashtable f000566 = new Hashtable();

		// Token: 0x04001847 RID: 6215
		private static Hashtable f000567 = new Hashtable();

		// Token: 0x04001848 RID: 6216
		private static Hashtable f000568 = new Hashtable();

		// Token: 0x04001849 RID: 6217
		private static Hashtable f000569 = new Hashtable();

		// Token: 0x0400184A RID: 6218
		private static Hashtable f00056a = new Hashtable();

		// Token: 0x0400184B RID: 6219
		private static Hashtable f00056b = new Hashtable();

		// Token: 0x0400184C RID: 6220
		private static Hashtable f00056c = new Hashtable();

		// Token: 0x0400184D RID: 6221
		private static Hashtable f00056d = new Hashtable();

		// Token: 0x0400184E RID: 6222
		private static Hashtable f00056e = new Hashtable();

		// Token: 0x0400184F RID: 6223
		private static Hashtable f00056f = new Hashtable();

		// Token: 0x04001850 RID: 6224
		private static Hashtable f000570 = new Hashtable();

		// Token: 0x04001851 RID: 6225
		private static Hashtable f000571 = new Hashtable();

		// Token: 0x04001852 RID: 6226
		private static Hashtable f000572 = new Hashtable();

		// Token: 0x04001853 RID: 6227
		private static Hashtable f000573 = new Hashtable();

		// Token: 0x04001854 RID: 6228
		private static Hashtable f000574 = new Hashtable();
	}
}
