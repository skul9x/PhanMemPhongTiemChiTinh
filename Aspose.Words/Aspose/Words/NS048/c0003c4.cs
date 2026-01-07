using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS048
{
	// Token: 0x02000410 RID: 1040
	internal class c0003c4
	{
		// Token: 0x06002540 RID: 9536 RVA: 0x000CBA14 File Offset: 0x000C9C14
		static c0003c4()
		{
			c0001b7.m0005ff(new object[]
			{
				"\\sbknone",
				SectionStart.Continuous,
				"\\sbkcol",
				SectionStart.NewColumn,
				"\\sbkpage",
				SectionStart.NewPage,
				"\\sbkeven",
				SectionStart.EvenPage,
				"\\sbkodd",
				SectionStart.OddPage
			}, c0003c4.f000573, c0003c4.f000574);
			c0001b7.m0005ff(new object[]
			{
				"\\linerestart",
				LineNumberRestartMode.RestartSection,
				"\\lineppage",
				LineNumberRestartMode.RestartPage,
				"\\linecont",
				LineNumberRestartMode.Continuous
			}, c0003c4.f00056b, c0003c4.f00056c);
			c0001b7.m0005ff(new object[]
			{
				"\\pgndec",
				NumberStyle.Arabic,
				"\\pgnucrm",
				NumberStyle.UppercaseRoman,
				"\\pgnlcrm",
				NumberStyle.LowercaseRoman,
				"\\pgnucltr",
				NumberStyle.UppercaseLetter,
				"\\pgnlcltr",
				NumberStyle.LowercaseLetter
			}, c0003c4.f001494, c0003c4.f001495);
			c0001b7.m0005ff(new object[]
			{
				"\\vertalt",
				PageVerticalAlignment.Top,
				"\\vertalb",
				PageVerticalAlignment.Bottom,
				"\\vertalc",
				PageVerticalAlignment.Center,
				"\\vertalj",
				PageVerticalAlignment.Justify
			}, c0003c4.f000567, c0003c4.f000568);
			c0001b7.m0005ff(new object[]
			{
				"\\pgnhnsh",
				enum0001d6.f000a12,
				"\\pgnhnsp",
				enum0001d6.f000a13,
				"\\pgnhnsc",
				enum0001d6.f000a14,
				"\\pgnhnsm",
				enum0001d6.f000a15,
				"\\pgnhnsn",
				enum0001d6.f000a16
			}, c0003c4.f000569, c0003c4.f00056a);
			c0001b7.m0005ff(new object[]
			{
				"\\sftnbj",
				FootnoteLocation.BottomOfPage,
				"\\sftntj",
				FootnoteLocation.BeneathText
			}, c0003c4.f001488, c0003c4.f001489);
			c0001b7.m0005ff(new object[]
			{
				"\\sftnrstpg",
				FootnoteNumberingRule.RestartPage,
				"\\sftnrestart",
				FootnoteNumberingRule.RestartSection,
				"\\sftnrstcont",
				FootnoteNumberingRule.Continuous
			}, c0003c4.f00148c, c0003c4.f00148d);
			c0001b7.m0005ff(new object[]
			{
				"\\saftnrestart",
				FootnoteNumberingRule.RestartSection,
				"\\saftnrstcont",
				FootnoteNumberingRule.Continuous
			}, c0003c4.f00148e, c0003c4.f00148f);
			c0001b7.m0005ff(new object[]
			{
				"\\sftnnar",
				NumberStyle.Arabic,
				"\\sftnnruc",
				NumberStyle.UppercaseRoman,
				"\\sftnnrlc",
				NumberStyle.LowercaseRoman,
				"\\sftnnauc",
				NumberStyle.UppercaseLetter,
				"\\sftnnalc",
				NumberStyle.LowercaseLetter,
				"\\sftnnchi",
				NumberStyle.ChicagoManual,
				"\\sftnnchosung",
				NumberStyle.Chosung,
				"\\sftnncnum",
				NumberStyle.NumberInCircle,
				"\\sftnndbnum",
				NumberStyle.Kanji,
				"\\sftnndbnumd",
				NumberStyle.KanjiDigit,
				"\\sftnndbnumt",
				NumberStyle.KanjiTraditional,
				"\\sftnndbnumk",
				NumberStyle.f0015f6,
				"\\sftnndbar",
				NumberStyle.ArabicFullWidth,
				"\\sftnnganada",
				NumberStyle.Ganada,
				"\\sftnngbnum",
				NumberStyle.GB1,
				"\\sftnngbnumd",
				NumberStyle.GB2,
				"\\sftnngbnuml",
				NumberStyle.GB3,
				"\\sftnngbnumk",
				NumberStyle.GB4,
				"\\sftnnzodiac",
				NumberStyle.Zodiac1,
				"\\sftnnzodiacd",
				NumberStyle.Zodiac2,
				"\\sftnnzodiacl",
				NumberStyle.Zodiac3
			}, c0003c4.f001490, c0003c4.f001491);
			c0001b7.m0005ff(new object[]
			{
				"\\saftnnar",
				NumberStyle.Arabic,
				"\\saftnnruc",
				NumberStyle.UppercaseRoman,
				"\\saftnnrlc",
				NumberStyle.LowercaseRoman,
				"\\saftnnauc",
				NumberStyle.UppercaseLetter,
				"\\saftnnalc",
				NumberStyle.LowercaseLetter,
				"\\saftnnchi",
				NumberStyle.ChicagoManual,
				"\\saftnnchosung",
				NumberStyle.Chosung,
				"\\saftnncnum",
				NumberStyle.NumberInCircle,
				"\\saftnndbnum",
				NumberStyle.Kanji,
				"\\saftnndbnumd",
				NumberStyle.KanjiDigit,
				"\\saftnndbnumt",
				NumberStyle.KanjiTraditional,
				"\\saftnndbnumk",
				NumberStyle.f0015f6,
				"\\saftnndbar",
				NumberStyle.ArabicFullWidth,
				"\\saftnnganada",
				NumberStyle.Ganada,
				"\\saftnngbnum",
				NumberStyle.GB1,
				"\\saftnngbnumd",
				NumberStyle.GB2,
				"\\saftnngbnuml",
				NumberStyle.GB3,
				"\\saftnngbnumk",
				NumberStyle.GB4,
				"\\saftnnzodiac",
				NumberStyle.Zodiac1,
				"\\saftnnzodiacd",
				NumberStyle.Zodiac2,
				"\\saftnnzodiacl",
				NumberStyle.Zodiac3
			}, c0003c4.f001492, c0003c4.f001493);
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x000CC170 File Offset: 0x000CA370
		internal static object m000b63(string p0)
		{
			return c0001b7.m000601(c0003c4.f000573, p0);
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x000CC180 File Offset: 0x000CA380
		internal static string m000b64(SectionStart p0)
		{
			return (string)c0001b7.m000601(c0003c4.f000574, p0);
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x000CC198 File Offset: 0x000CA398
		internal static object m000b65(string p0)
		{
			return c0001b7.m000601(c0003c4.f00056b, p0);
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x000CC1A8 File Offset: 0x000CA3A8
		internal static string m000b66(LineNumberRestartMode p0)
		{
			return (string)c0001b7.m000601(c0003c4.f00056c, p0);
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x000CC1C0 File Offset: 0x000CA3C0
		internal static object m000b67(string p0)
		{
			return c0001b7.m000601(c0003c4.f001494, p0);
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x000CC1D0 File Offset: 0x000CA3D0
		internal static string m000b68(NumberStyle p0)
		{
			return (string)c0001b7.m000601(c0003c4.f001495, p0);
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x000CC1E8 File Offset: 0x000CA3E8
		internal static object m000b69(string p0)
		{
			return c0001b7.m000601(c0003c4.f000567, p0);
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x000CC1F8 File Offset: 0x000CA3F8
		internal static string m000b6a(PageVerticalAlignment p0)
		{
			return (string)c0001b7.m000601(c0003c4.f000568, p0);
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x000CC210 File Offset: 0x000CA410
		internal static object m000b6b(string p0)
		{
			return c0001b7.m000601(c0003c4.f000569, p0);
		}

		// Token: 0x0600254B RID: 9547 RVA: 0x000CC220 File Offset: 0x000CA420
		internal static string m000b6c(enum0001d6 p0)
		{
			return (string)c0001b7.m000601(c0003c4.f00056a, p0);
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x000CC238 File Offset: 0x000CA438
		internal static object m000b55(string p0)
		{
			return c0001b7.m000601(c0003c4.f001488, p0);
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x000CC248 File Offset: 0x000CA448
		internal static string m000b56(object p0)
		{
			return (string)c0001b7.m000601(c0003c4.f001489, p0);
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x000CC25C File Offset: 0x000CA45C
		internal static object m000b59(string p0)
		{
			return c0001b7.m000601(c0003c4.f00148c, p0);
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x000CC26C File Offset: 0x000CA46C
		internal static string m000b5a(object p0)
		{
			return (string)c0001b7.m000601(c0003c4.f00148d, p0);
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x000CC280 File Offset: 0x000CA480
		internal static object m000b5b(string p0)
		{
			return c0001b7.m000601(c0003c4.f00148e, p0);
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x000CC290 File Offset: 0x000CA490
		internal static string m000b5c(object p0)
		{
			return (string)c0001b7.m000601(c0003c4.f00148f, p0);
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x000CC2A4 File Offset: 0x000CA4A4
		internal static object m000b5d(string p0)
		{
			return c0001b7.m000601(c0003c4.f001490, p0);
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x000CC2B4 File Offset: 0x000CA4B4
		internal static string m000b5e(object p0)
		{
			return (string)c0001b7.m000601(c0003c4.f001491, p0);
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x000CC2C8 File Offset: 0x000CA4C8
		internal static object m000b5f(string p0)
		{
			return c0001b7.m000601(c0003c4.f001492, p0);
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x000CC2D8 File Offset: 0x000CA4D8
		internal static string m000b60(object p0)
		{
			return (string)c0001b7.m000601(c0003c4.f001493, p0);
		}

		// Token: 0x04001F2F RID: 7983
		private static Hashtable f000573 = new Hashtable();

		// Token: 0x04001F30 RID: 7984
		private static Hashtable f000574 = new Hashtable();

		// Token: 0x04001F31 RID: 7985
		private static Hashtable f00056b = new Hashtable();

		// Token: 0x04001F32 RID: 7986
		private static Hashtable f00056c = new Hashtable();

		// Token: 0x04001F33 RID: 7987
		private static Hashtable f001494 = new Hashtable();

		// Token: 0x04001F34 RID: 7988
		private static Hashtable f001495 = new Hashtable();

		// Token: 0x04001F35 RID: 7989
		private static Hashtable f000567 = new Hashtable();

		// Token: 0x04001F36 RID: 7990
		private static Hashtable f000568 = new Hashtable();

		// Token: 0x04001F37 RID: 7991
		private static Hashtable f000569 = new Hashtable();

		// Token: 0x04001F38 RID: 7992
		private static Hashtable f00056a = new Hashtable();

		// Token: 0x04001F39 RID: 7993
		private static Hashtable f001488 = new Hashtable();

		// Token: 0x04001F3A RID: 7994
		private static Hashtable f001489 = new Hashtable();

		// Token: 0x04001F3B RID: 7995
		private static Hashtable f00148c = new Hashtable();

		// Token: 0x04001F3C RID: 7996
		private static Hashtable f00148d = new Hashtable();

		// Token: 0x04001F3D RID: 7997
		private static Hashtable f00148e = new Hashtable();

		// Token: 0x04001F3E RID: 7998
		private static Hashtable f00148f = new Hashtable();

		// Token: 0x04001F3F RID: 7999
		private static Hashtable f001490 = new Hashtable();

		// Token: 0x04001F40 RID: 8000
		private static Hashtable f001491 = new Hashtable();

		// Token: 0x04001F41 RID: 8001
		private static Hashtable f001492 = new Hashtable();

		// Token: 0x04001F42 RID: 8002
		private static Hashtable f001493 = new Hashtable();
	}
}
