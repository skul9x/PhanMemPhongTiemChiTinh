using System;

namespace Aspose.Words.NS012
{
	// Token: 0x02000166 RID: 358
	internal class c000238
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x00038140 File Offset: 0x00036340
		internal c000238 m0000f3()
		{
			c000238 c = (c000238)base.MemberwiseClone();
			c.f000b5c = this.f000b5c.m0000f3();
			return c;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0003816C File Offset: 0x0003636C
		internal bool m000764(c000291 p0)
		{
			return p0.p0001d1 == this.p0001a3 && p0.p0001d2 == this.p0001a4 && p0.p0001d3 == this.p0001a5 && p0.p0001d4 == this.p0001a6 && p0.p0001d5 == this.p0001a7;
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x000381C4 File Offset: 0x000363C4
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x000381CC File Offset: 0x000363CC
		internal bool p0001a3
		{
			get
			{
				return this.f000b56;
			}
			set
			{
				this.f000b56 = value;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x000381D8 File Offset: 0x000363D8
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x000381E0 File Offset: 0x000363E0
		internal bool p0001a4
		{
			get
			{
				return this.f000b57;
			}
			set
			{
				this.f000b57 = value;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x000381EC File Offset: 0x000363EC
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x000381F4 File Offset: 0x000363F4
		internal bool p0001a5
		{
			get
			{
				return this.f000b58;
			}
			set
			{
				this.f000b58 = value;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00038200 File Offset: 0x00036400
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x00038208 File Offset: 0x00036408
		internal int p0001a6
		{
			get
			{
				return this.f000b59;
			}
			set
			{
				this.f000b59 = value;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00038214 File Offset: 0x00036414
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0003821C File Offset: 0x0003641C
		internal bool p0001a7
		{
			get
			{
				return this.f000b5a;
			}
			set
			{
				this.f000b5a = value;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00038228 File Offset: 0x00036428
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x00038230 File Offset: 0x00036430
		internal int p0001a8
		{
			get
			{
				return this.f000b5b;
			}
			set
			{
				this.f000b5b = value;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0003823C File Offset: 0x0003643C
		internal c000290 p0001a9
		{
			get
			{
				return this.f000b5c;
			}
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00038244 File Offset: 0x00036444
		internal void m000765()
		{
			this.f000b59 = 0;
			this.f000b58 = false;
			this.f000b5a = false;
			this.f000b5c.m000064();
			this.m000768(StyleIdentifier.Normal, 0, false, false, true);
			this.m000768(StyleIdentifier.Heading1, 0, false, false, true);
			this.m000768(StyleIdentifier.Heading2, 0, true, true, true);
			this.m000768(StyleIdentifier.Heading3, 0, true, true, true);
			this.m000768(StyleIdentifier.Heading4, 0, true, true, true);
			this.m000768(StyleIdentifier.Heading5, 0, true, true, true);
			this.m000768(StyleIdentifier.Heading6, 0, true, true, true);
			this.m000768(StyleIdentifier.Heading7, 0, true, true, true);
			this.m000768(StyleIdentifier.Heading8, 0, true, true, true);
			this.m000768(StyleIdentifier.Heading9, 0, true, true, true);
			this.m000768(StyleIdentifier.Caption, 0, true, true, true);
			this.m000768(StyleIdentifier.Title, 0, false, false, true);
			this.m000768(StyleIdentifier.Subtitle, 0, false, false, true);
			this.m000768(StyleIdentifier.Strong, 0, false, false, true);
			this.m000768(StyleIdentifier.Emphasis, 0, false, false, true);
			this.m000767();
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00038324 File Offset: 0x00036524
		internal void m000766()
		{
			this.f000b5c.m000064();
			this.m000768(StyleIdentifier.Normal, 0, false, false, true);
			this.m000768(StyleIdentifier.Heading1, 9, false, false, true);
			this.m000768(StyleIdentifier.Heading2, 9, true, true, true);
			this.m000768(StyleIdentifier.Heading3, 9, true, true, true);
			this.m000768(StyleIdentifier.Heading4, 9, true, true, true);
			this.m000768(StyleIdentifier.Heading5, 9, true, true, true);
			this.m000768(StyleIdentifier.Heading6, 9, true, true, true);
			this.m000768(StyleIdentifier.Heading7, 9, true, true, true);
			this.m000768(StyleIdentifier.Heading8, 9, true, true, true);
			this.m000768(StyleIdentifier.Heading9, 9, true, true, true);
			this.m000768(StyleIdentifier.Toc1, 39, true, true, false);
			this.m000768(StyleIdentifier.Toc2, 39, true, true, false);
			this.m000768(StyleIdentifier.Toc3, 39, true, true, false);
			this.m000768(StyleIdentifier.Toc4, 39, true, true, false);
			this.m000768(StyleIdentifier.Toc5, 39, true, true, false);
			this.m000768(StyleIdentifier.Toc6, 39, true, true, false);
			this.m000768(StyleIdentifier.Toc7, 39, true, true, false);
			this.m000768(StyleIdentifier.Toc8, 39, true, true, false);
			this.m000768(StyleIdentifier.Toc9, 39, true, true, false);
			this.m000768(StyleIdentifier.Caption, 35, true, true, true);
			this.m000768(StyleIdentifier.Title, 10, false, false, true);
			this.m000768(StyleIdentifier.DefaultParagraphFont, 1, true, true, false);
			this.m000768(StyleIdentifier.Subtitle, 11, false, false, true);
			this.m000768(StyleIdentifier.Strong, 22, false, false, true);
			this.m000768(StyleIdentifier.Emphasis, 20, false, false, true);
			this.m000768(StyleIdentifier.TableGrid, 59, false, false, false);
			this.m000767();
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0003848C File Offset: 0x0003668C
		private void m000767()
		{
			this.m000768(StyleIdentifier.PlaceholderText, 99, true, false, false);
			this.m000768(StyleIdentifier.NoSpacing, 1, false, false, true);
			this.m000768(StyleIdentifier.LightShading, 60, false, false, false);
			this.m000768(StyleIdentifier.LightList, 61, false, false, false);
			this.m000768(StyleIdentifier.LightGrid, 62, false, false, false);
			this.m000768(StyleIdentifier.MediumShading1, 63, false, false, false);
			this.m000768(StyleIdentifier.MediumShading2, 64, false, false, false);
			this.m000768(StyleIdentifier.MediumList1, 65, false, false, false);
			this.m000768(StyleIdentifier.MediumList2, 66, false, false, false);
			this.m000768(StyleIdentifier.MediumGrid1, 67, false, false, false);
			this.m000768(StyleIdentifier.MediumGrid2, 68, false, false, false);
			this.m000768(StyleIdentifier.MediumGrid3, 69, false, false, false);
			this.m000768(StyleIdentifier.DarkList, 70, false, false, false);
			this.m000768(StyleIdentifier.ColorfulShading, 71, false, false, false);
			this.m000768(StyleIdentifier.ColorfulList, 72, false, false, false);
			this.m000768(StyleIdentifier.ColorfulGrid, 73, false, false, false);
			this.m000768(StyleIdentifier.f001693, 60, false, false, false);
			this.m000768(StyleIdentifier.f00168d, 61, false, false, false);
			this.m000768(StyleIdentifier.f001687, 62, false, false, false);
			this.m000768(StyleIdentifier.f0016b7, 63, false, false, false);
			this.m000768(StyleIdentifier.f0016bd, 64, false, false, false);
			this.m000768(StyleIdentifier.f0016ab, 65, false, false, false);
			this.m000768(StyleIdentifier.Revision, 99, true, false, false);
			this.m000768(StyleIdentifier.ListParagraph, 34, false, false, true);
			this.m000768(StyleIdentifier.Quote, 29, false, false, true);
			this.m000768(StyleIdentifier.IntenseQuote, 30, false, false, true);
			this.m000768(StyleIdentifier.f0016b1, 66, false, false, false);
			this.m000768(StyleIdentifier.f001699, 67, false, false, false);
			this.m000768(StyleIdentifier.f00169f, 68, false, false, false);
			this.m000768(StyleIdentifier.f0016a5, 69, false, false, false);
			this.m000768(StyleIdentifier.DarkListAccent1, 70, false, false, false);
			this.m000768(StyleIdentifier.f001681, 71, false, false, false);
			this.m000768(StyleIdentifier.f00167b, 72, false, false, false);
			this.m000768(StyleIdentifier.f001675, 73, false, false, false);
			this.m000768(StyleIdentifier.f001694, 60, false, false, false);
			this.m000768(StyleIdentifier.f00168e, 61, false, false, false);
			this.m000768(StyleIdentifier.f001688, 62, false, false, false);
			this.m000768(StyleIdentifier.f0016b8, 63, false, false, false);
			this.m000768(StyleIdentifier.f0016be, 64, false, false, false);
			this.m000768(StyleIdentifier.f0016ac, 65, false, false, false);
			this.m000768(StyleIdentifier.f0016b2, 66, false, false, false);
			this.m000768(StyleIdentifier.f00169a, 67, false, false, false);
			this.m000768(StyleIdentifier.f0016a0, 68, false, false, false);
			this.m000768(StyleIdentifier.f0016a6, 69, false, false, false);
			this.m000768(StyleIdentifier.DarkListAccent2, 70, false, false, false);
			this.m000768(StyleIdentifier.f001682, 71, false, false, false);
			this.m000768(StyleIdentifier.f00167c, 72, false, false, false);
			this.m000768(StyleIdentifier.f001676, 73, false, false, false);
			this.m000768(StyleIdentifier.f001695, 60, false, false, false);
			this.m000768(StyleIdentifier.f00168f, 61, false, false, false);
			this.m000768(StyleIdentifier.f001689, 62, false, false, false);
			this.m000768(StyleIdentifier.f0016b9, 63, false, false, false);
			this.m000768(StyleIdentifier.f0016bf, 64, false, false, false);
			this.m000768(StyleIdentifier.f0016ad, 65, false, false, false);
			this.m000768(StyleIdentifier.f0016b3, 66, false, false, false);
			this.m000768(StyleIdentifier.f00169b, 67, false, false, false);
			this.m000768(StyleIdentifier.f0016a1, 68, false, false, false);
			this.m000768(StyleIdentifier.f0016a7, 69, false, false, false);
			this.m000768(StyleIdentifier.DarkListAccent3, 70, false, false, false);
			this.m000768(StyleIdentifier.f001683, 71, false, false, false);
			this.m000768(StyleIdentifier.f00167d, 72, false, false, false);
			this.m000768(StyleIdentifier.f001677, 73, false, false, false);
			this.m000768(StyleIdentifier.f001696, 60, false, false, false);
			this.m000768(StyleIdentifier.f001690, 61, false, false, false);
			this.m000768(StyleIdentifier.f00168a, 62, false, false, false);
			this.m000768(StyleIdentifier.f0016ba, 63, false, false, false);
			this.m000768(StyleIdentifier.f0016c0, 64, false, false, false);
			this.m000768(StyleIdentifier.f0016ae, 65, false, false, false);
			this.m000768(StyleIdentifier.f0016b4, 66, false, false, false);
			this.m000768(StyleIdentifier.f00169c, 67, false, false, false);
			this.m000768(StyleIdentifier.f0016a2, 68, false, false, false);
			this.m000768(StyleIdentifier.f0016a8, 69, false, false, false);
			this.m000768(StyleIdentifier.DarkListAccent4, 70, false, false, false);
			this.m000768(StyleIdentifier.f001684, 71, false, false, false);
			this.m000768(StyleIdentifier.f00167e, 72, false, false, false);
			this.m000768(StyleIdentifier.f001678, 73, false, false, false);
			this.m000768(StyleIdentifier.f001697, 60, false, false, false);
			this.m000768(StyleIdentifier.f001691, 61, false, false, false);
			this.m000768(StyleIdentifier.f00168b, 62, false, false, false);
			this.m000768(StyleIdentifier.f0016bb, 63, false, false, false);
			this.m000768(StyleIdentifier.f0016c1, 64, false, false, false);
			this.m000768(StyleIdentifier.f0016af, 65, false, false, false);
			this.m000768(StyleIdentifier.f0016b5, 66, false, false, false);
			this.m000768(StyleIdentifier.f00169d, 67, false, false, false);
			this.m000768(StyleIdentifier.f0016a3, 68, false, false, false);
			this.m000768(StyleIdentifier.f0016a9, 69, false, false, false);
			this.m000768(StyleIdentifier.DarkListAccent5, 70, false, false, false);
			this.m000768(StyleIdentifier.f001685, 71, false, false, false);
			this.m000768(StyleIdentifier.f00167f, 72, false, false, false);
			this.m000768(StyleIdentifier.f001679, 73, false, false, false);
			this.m000768(StyleIdentifier.f001698, 60, false, false, false);
			this.m000768(StyleIdentifier.f001692, 61, false, false, false);
			this.m000768(StyleIdentifier.f00168c, 62, false, false, false);
			this.m000768(StyleIdentifier.f0016bc, 63, false, false, false);
			this.m000768(StyleIdentifier.f0016c2, 64, false, false, false);
			this.m000768(StyleIdentifier.f0016b0, 65, false, false, false);
			this.m000768(StyleIdentifier.f0016b6, 66, false, false, false);
			this.m000768(StyleIdentifier.f00169e, 67, false, false, false);
			this.m000768(StyleIdentifier.f0016a4, 68, false, false, false);
			this.m000768(StyleIdentifier.f0016aa, 69, false, false, false);
			this.m000768(StyleIdentifier.DarkListAccent6, 70, false, false, false);
			this.m000768(StyleIdentifier.f001686, 71, false, false, false);
			this.m000768(StyleIdentifier.f001680, 72, false, false, false);
			this.m000768(StyleIdentifier.f00167a, 73, false, false, false);
			this.m000768(StyleIdentifier.SubtleEmphasis, 19, false, false, true);
			this.m000768(StyleIdentifier.IntenseEmphasis, 21, false, false, true);
			this.m000768(StyleIdentifier.SubtleReference, 31, false, false, true);
			this.m000768(StyleIdentifier.IntenseReference, 32, false, false, true);
			this.m000768(StyleIdentifier.BookTitle, 33, false, false, true);
			this.m000768(StyleIdentifier.Bibliography, 37, true, true, false);
			this.m000768(StyleIdentifier.TocHeading, 39, true, true, true);
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x00038B88 File Offset: 0x00036D88
		private void m000768(StyleIdentifier p0, int p1, bool p2, bool p3, bool p4)
		{
			this.f000b5c.m000063(new c000291(p0, false, p4, p2, p1, p3));
		}

		// Token: 0x04000B24 RID: 2852
		private bool f000b56;

		// Token: 0x04000B25 RID: 2853
		private bool f000b57;

		// Token: 0x04000B26 RID: 2854
		private bool f000b58 = true;

		// Token: 0x04000B27 RID: 2855
		private int f000b59 = 99;

		// Token: 0x04000B28 RID: 2856
		private bool f000b5a = true;

		// Token: 0x04000B29 RID: 2857
		private int f000b5b = 267;

		// Token: 0x04000B2A RID: 2858
		private c000290 f000b5c = new c000290();
	}
}
