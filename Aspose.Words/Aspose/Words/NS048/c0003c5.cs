using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS048
{
	// Token: 0x02000411 RID: 1041
	internal class c0003c5
	{
		// Token: 0x06002556 RID: 9558 RVA: 0x000CC2EC File Offset: 0x000CA4EC
		private c0003c5()
		{
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x000CC2F4 File Offset: 0x000CA4F4
		static c0003c5()
		{
			c0001b7.m0005ff(new object[]
			{
				"\\bghoriz",
				TextureIndex.TextureHorizontal,
				"\\bgvert",
				TextureIndex.TextureVertical,
				"\\bgfdiag",
				TextureIndex.TextureDiagonalDown,
				"\\bgbdiag",
				TextureIndex.TextureDiagonalUp,
				"\\bgcross",
				TextureIndex.TextureCross,
				"\\bgdcross",
				TextureIndex.TextureDiagonalCross,
				"\\bgdkhoriz",
				TextureIndex.TextureDarkHorizontal,
				"\\bgdkvert",
				TextureIndex.TextureDarkVertical,
				"\\bgdkfdiag",
				TextureIndex.TextureDarkDiagonalDown,
				"\\bgdkbdiag",
				TextureIndex.TextureDarkDiagonalUp,
				"\\bgdkcross",
				TextureIndex.TextureDarkCross,
				"\\bgdkdcross",
				TextureIndex.TextureDarkDiagonalCross
			}, c0003c5.f00145d, c0003c5.f00145e);
			c0001b7.m0005ff(new object[]
			{
				"\\qc",
				ParagraphAlignment.Center,
				"\\qj",
				ParagraphAlignment.Justify,
				"\\ql",
				ParagraphAlignment.Left,
				"\\qr",
				ParagraphAlignment.Right,
				"\\qd",
				ParagraphAlignment.Distributed
			}, c0003c5.f001496, c0003c5.f001497);
			c0001b7.m0005ff(new object[]
			{
				"\\tldot",
				TabLeader.Dots,
				"\\tlmdot",
				TabLeader.MiddleDot,
				"\\tlhyph",
				TabLeader.Dashes,
				"\\tlul",
				TabLeader.Line,
				"\\tlth",
				TabLeader.Heavy
			}, c0003c5.f001498, c0003c5.f001499);
			c0001b7.m0005ff(new object[]
			{
				"\\fahang",
				enum00028c.f000098,
				"\\facenter",
				enum00028c.f000931,
				"\\faroman",
				enum00028c.f0000e8,
				"\\favar",
				enum00028c.f0007d4,
				"\\faauto",
				enum00028c.f00009e
			}, c0003c5.f000709, c0003c5.f00070a);
			c0001b7.m0005ff(new object[]
			{
				"\\phcol",
				RelativeHorizontalPosition.Column,
				"\\phmrg",
				RelativeHorizontalPosition.Margin,
				"\\phpg",
				RelativeHorizontalPosition.Page
			}, c0003c5.f0000b5, c0003c5.f0000b6);
			c0001b7.m0005ff(new object[]
			{
				"\\pvmrg",
				RelativeVerticalPosition.Margin,
				"\\pvpara",
				RelativeVerticalPosition.Paragraph,
				"\\pvpg",
				RelativeVerticalPosition.Page
			}, c0003c5.f0000b7, c0003c5.f0000b8);
			c0001b7.m0005ff(new object[]
			{
				"\\posxc",
				HorizontalAlignment.Center,
				"\\posxi",
				HorizontalAlignment.Inside,
				"\\posxl",
				HorizontalAlignment.Left,
				"\\posxo",
				HorizontalAlignment.Outside,
				"\\posxr",
				HorizontalAlignment.Right
			}, c0003c5.f0000b9, c0003c5.f0000ba);
			c0001b7.m0005ff(new object[]
			{
				"\\posyb",
				VerticalAlignment.Bottom,
				"\\posyc",
				VerticalAlignment.Center,
				"\\posyil",
				VerticalAlignment.Inline,
				"\\posyin",
				VerticalAlignment.Inside,
				"\\posyout",
				VerticalAlignment.Outside,
				"\\posyt",
				VerticalAlignment.Top
			}, c0003c5.f0000bb, c0003c5.f0000bc);
			c0001b7.m0005ff(new object[]
			{
				"\\frmtxlrtb",
				TextOrientation.Horizontal,
				"\\frmtxbtlr",
				TextOrientation.Upward,
				"\\frmtxtbrl",
				TextOrientation.Downward,
				"\\frmtxlrtbv",
				TextOrientation.HorizontalRotatedFarEast,
				"\\frmtxtbrlv",
				TextOrientation.VerticalFarEast
			}, c0003c5.f00149a, c0003c5.f00149b);
			c0001b7.m0005ff(new object[]
			{
				"\\pncard",
				NumberStyle.Number,
				"\\pndec",
				NumberStyle.Arabic,
				"\\pnucltr",
				NumberStyle.UppercaseLetter,
				"\\pnucrm",
				NumberStyle.UppercaseRoman,
				"\\pnlcltr",
				NumberStyle.LowercaseLetter,
				"\\pnlcrm",
				NumberStyle.LowercaseRoman,
				"\\pnord",
				NumberStyle.Ordinal,
				"\\pnbidia",
				NumberStyle.Arabic1,
				"\\pnbidib",
				NumberStyle.Arabic2,
				"\\pnaiu",
				NumberStyle.AiueoHalfWidth,
				"\\pnaiud",
				NumberStyle.Aiueo,
				"\\pnchosung",
				NumberStyle.Chosung,
				"\\pndbnum",
				NumberStyle.Kanji,
				"\\pndbnumd",
				NumberStyle.KanjiDigit,
				"\\pnganada",
				NumberStyle.Ganada
			}, c0003c5.f00149c, c0003c5.f00149d);
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x000CC990 File Offset: 0x000CAB90
		internal static object m000ae3(string p0)
		{
			return c0001b7.m000601(c0003c5.f00145d, p0);
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x000CC9A0 File Offset: 0x000CABA0
		internal static string m000ae4(TextureIndex p0)
		{
			return (string)c0001b7.m000601(c0003c5.f00145e, p0);
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x000CC9B8 File Offset: 0x000CABB8
		internal static object m000b6d(string p0)
		{
			return c0001b7.m000601(c0003c5.f001496, p0);
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x000CC9C8 File Offset: 0x000CABC8
		internal static string m000b6e(ParagraphAlignment p0)
		{
			return (string)c0001b7.m000601(c0003c5.f001497, p0);
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x000CC9E0 File Offset: 0x000CABE0
		internal static object m000b6f(string p0)
		{
			return c0001b7.m000601(c0003c5.f001498, p0);
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x000CC9F0 File Offset: 0x000CABF0
		internal static string m000b70(TabLeader p0)
		{
			return (string)c0001b7.m000601(c0003c5.f001499, p0);
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x000CCA08 File Offset: 0x000CAC08
		internal static object m000b71(string p0)
		{
			return c0001b7.m000601(c0003c5.f000709, p0);
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x000CCA18 File Offset: 0x000CAC18
		internal static string m000b72(enum00028c p0)
		{
			return (string)c0001b7.m000601(c0003c5.f00070a, p0);
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x000CCA30 File Offset: 0x000CAC30
		internal static object m000add(string p0)
		{
			return c0001b7.m000601(c0003c5.f0000b5, p0);
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x000CCA40 File Offset: 0x000CAC40
		internal static string m000ade(RelativeHorizontalPosition p0)
		{
			return (string)c0001b7.m000600(c0003c5.f0000b6, p0, "\\tphcol");
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000CCA5C File Offset: 0x000CAC5C
		internal static object m000adf(string p0)
		{
			return c0001b7.m000601(c0003c5.f0000b7, p0);
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000CCA6C File Offset: 0x000CAC6C
		internal static string m000ae0(RelativeVerticalPosition p0)
		{
			return (string)c0001b7.m000600(c0003c5.f0000b8, p0, "\\tpvmrg");
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x000CCA88 File Offset: 0x000CAC88
		internal static object m000b23(string p0)
		{
			return c0001b7.m000601(c0003c5.f0000b9, p0);
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000CCA98 File Offset: 0x000CAC98
		internal static string m000b24(HorizontalAlignment p0)
		{
			return (string)c0001b7.m000601(c0003c5.f0000ba, p0);
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x000CCAB0 File Offset: 0x000CACB0
		internal static object m000b25(string p0)
		{
			return c0001b7.m000601(c0003c5.f0000bb, p0);
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000CCAC0 File Offset: 0x000CACC0
		internal static string m000b26(VerticalAlignment p0)
		{
			return (string)c0001b7.m000601(c0003c5.f0000bc, p0);
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x000CCAD8 File Offset: 0x000CACD8
		internal static object m000b73(string p0)
		{
			return c0001b7.m000601(c0003c5.f00149a, p0);
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x000CCAE8 File Offset: 0x000CACE8
		internal static string m000b74(TextOrientation p0)
		{
			return (string)c0001b7.m000601(c0003c5.f00149b, p0);
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x000CCB00 File Offset: 0x000CAD00
		internal static object m000b75(string p0)
		{
			return c0001b7.m000601(c0003c5.f00149c, p0);
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x000CCB10 File Offset: 0x000CAD10
		internal static string m000b76(NumberStyle p0)
		{
			return (string)c0001b7.m000601(c0003c5.f00149d, p0);
		}

		// Token: 0x04001F43 RID: 8003
		private static Hashtable f00145d = new Hashtable();

		// Token: 0x04001F44 RID: 8004
		private static Hashtable f00145e = new Hashtable();

		// Token: 0x04001F45 RID: 8005
		private static Hashtable f001496 = new Hashtable();

		// Token: 0x04001F46 RID: 8006
		private static Hashtable f001497 = new Hashtable();

		// Token: 0x04001F47 RID: 8007
		private static Hashtable f001498 = new Hashtable();

		// Token: 0x04001F48 RID: 8008
		private static Hashtable f001499 = new Hashtable();

		// Token: 0x04001F49 RID: 8009
		private static Hashtable f000709 = new Hashtable();

		// Token: 0x04001F4A RID: 8010
		private static Hashtable f00070a = new Hashtable();

		// Token: 0x04001F4B RID: 8011
		private static Hashtable f0000b5 = new Hashtable();

		// Token: 0x04001F4C RID: 8012
		private static Hashtable f0000b6 = new Hashtable();

		// Token: 0x04001F4D RID: 8013
		private static Hashtable f0000b7 = new Hashtable();

		// Token: 0x04001F4E RID: 8014
		private static Hashtable f0000b8 = new Hashtable();

		// Token: 0x04001F4F RID: 8015
		private static Hashtable f0000b9 = new Hashtable();

		// Token: 0x04001F50 RID: 8016
		private static Hashtable f0000ba = new Hashtable();

		// Token: 0x04001F51 RID: 8017
		private static Hashtable f0000bb = new Hashtable();

		// Token: 0x04001F52 RID: 8018
		private static Hashtable f0000bc = new Hashtable();

		// Token: 0x04001F53 RID: 8019
		private static Hashtable f00149a = new Hashtable();

		// Token: 0x04001F54 RID: 8020
		private static Hashtable f00149b = new Hashtable();

		// Token: 0x04001F55 RID: 8021
		private static Hashtable f00149c = new Hashtable();

		// Token: 0x04001F56 RID: 8022
		private static Hashtable f00149d = new Hashtable();
	}
}
