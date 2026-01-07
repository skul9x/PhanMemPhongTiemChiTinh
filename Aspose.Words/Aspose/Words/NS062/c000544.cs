using System;
using System.Text.RegularExpressions;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004CD RID: 1229
	internal class c000544
	{
		// Token: 0x06002CC0 RID: 11456 RVA: 0x00100B9C File Offset: 0x000FED9C
		internal c000544(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f001999 = new c000545(this.f0000c2);
			this.f001968 = new c000549(this.f0000c2);
			this.f001967 = new c000541(this.f0000c2);
			this.f00199a = new c00054b(this.f0000c2);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x00100C10 File Offset: 0x000FEE10
		internal void m000006()
		{
			c00053c p = this.f0000c2.p000277;
			this.f0000c2.m000de9();
			this.f0000c2.p0003c2 = enum00054d.f0019d4;
			p.m000708("office:automatic-styles");
			for (Section section = (Section)this.f0000c2.p00001f.FirstChild; section != null; section = (Section)section.NextSibling)
			{
				this.f0000c2.p0000e5 = section;
				this.f0000c2.p0000e5.Accept(this.f0000c2);
			}
			p.m000709();
			this.f0000c2.m000de9();
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x00100CA8 File Offset: 0x000FEEA8
		internal void m00079a(Shape p0)
		{
			this.m000e2d(this.m000e3a(), "graphic", c000544.m000e30(p0));
			this.f001999.m000006(this.f0000c2, p0);
			this.f0000c2.p000277.m000709();
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x00100CE4 File Offset: 0x000FEEE4
		internal void m00079a(ShapeBase p0)
		{
			this.m000e2d(this.m000e3b(), "text", c000544.m000e30(p0));
			this.f001967.m000006(p0, p0.p00017e);
			this.f0000c2.p000277.m000709();
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x00100D20 File Offset: 0x000FEF20
		internal void m00079a(Inline p0)
		{
			this.m000e2d(this.m000e3b(), "text", c000544.m000e30(p0));
			this.f001967.m000006(p0, p0.p00017e);
			this.f0000c2.p000277.m000709();
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x00100D5C File Offset: 0x000FEF5C
		internal void m00079a(Footnote p0)
		{
			this.m000e2d(this.m000e3b(), "text", c000544.m000e30(p0));
			this.f001967.m000006(p0, p0.p00017e);
			this.f0000c2.p000277.m000709();
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x00100D98 File Offset: 0x000FEF98
		internal void m00079a(Style p0)
		{
			this.m000e2d(c000159.m00046c(p0), c000159.m00046a(p0.Type), c000544.m000e30(p0));
			if (p0.p00017d.p0005db != OutlineLevel.BodyText)
			{
				this.f0000c2.p000277.m000a3a("style:default-outline-level", (int)(p0.p00017d.p0005db + 1));
			}
			this.f001968.m000006(p0, p0.p00017d);
			this.f001967.m000006(p0, p0.p00017e);
			this.f0000c2.p000277.m000709();
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x00100E28 File Offset: 0x000FF028
		internal void m00079a(Paragraph p0)
		{
			this.f0000c2.p000025 = 0;
			this.f0000c2.p0003c7 = 0;
			string p = this.m000e3c();
			this.m000e2d(p, "paragraph", c000544.m000e30(p0));
			this.m000e2b();
			this.f001968.m000006(p0, p0.p00017d);
			this.f001967.m000006(p0, p0.p000642);
			this.f0000c2.p000277.m000709();
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x00100EA0 File Offset: 0x000FF0A0
		internal void m000e2b()
		{
			if (this.f0000c2.p0003d0)
			{
				this.f0000c2.p000277.m000a3a("style:master-page-name", c000544.m000e2c(this.f0000c2, this.f0000c2.p0000e5));
				this.f0000c2.p0003d0 = false;
			}
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x00100EF4 File Offset: 0x000FF0F4
		internal static string m000e2c(c000539 p0, Section p1)
		{
			int num = p0.p00001f.Sections.IndexOf(p1);
			if (num != 0)
			{
				return string.Format("MasterPage{0}", num);
			}
			if (p0.p0003c2 == enum00054d.f0019d4 || p0.p0003c2 == enum00054d.f0019d8)
			{
				return null;
			}
			return "Standard";
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x00100F40 File Offset: 0x000FF140
		internal void m00079a(Paragraph p0, bool p1, bool p2)
		{
			this.f001968.p0003d8 = p1;
			this.f001968.p0003d7 = p2;
			this.m00079a(p0);
			this.f001968.p0003d8 = false;
			this.f001968.p0003d7 = false;
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x00100F7C File Offset: 0x000FF17C
		internal void m00079a(Section p0)
		{
			this.m000e2d(this.m000e3d(), "section", null);
			this.f00199a.m000006(p0);
			this.f0000c2.p000277.m000709();
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x00100FAC File Offset: 0x000FF1AC
		internal void m00079a(ListLevel p0, List p1, string p2)
		{
			if (!this.f001967.m000e15(null, p0.p00017e))
			{
				return;
			}
			Style p0000ce = p1.p0002f4.p0000ce;
			string p3 = (p0000ce != null) ? c000159.m00046c(p0000ce) : "";
			this.m000e2d(p2, "text", p3);
			this.f001967.m000e14(null, p0.p00017e);
			this.f0000c2.p000277.m000709();
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x0010101C File Offset: 0x000FF21C
		internal void m000e2d(string p0, string p1, string p2)
		{
			c00053c p3 = this.f0000c2.p000277;
			p3.m000708("style:style");
			p3.m000df9(p0);
			p3.m000a3a("style:family", p1);
			p3.m000a3a("style:parent-style-name", c000158.m00042a(p2));
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x00101064 File Offset: 0x000FF264
		internal void m000e2d(string p0, string p1)
		{
			this.m000e2d(p0, p1, null);
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x00101070 File Offset: 0x000FF270
		internal void m000e2e(string p0)
		{
			this.f0000c2.p000277.m000a38("style:default-style", new object[]
			{
				"style:family",
				p0
			});
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x001010A8 File Offset: 0x000FF2A8
		internal static Style m000e2f(i0001ff p0)
		{
			if (p0 is Style)
			{
				return (Style)p0;
			}
			if (p0 is Paragraph)
			{
				return ((Paragraph)p0).p000640;
			}
			if (p0 is Footnote)
			{
				return ((Footnote)p0).ParentParagraph.p000640;
			}
			if (!(p0 is Shape))
			{
				return ((Inline)p0).p000636;
			}
			if (((Shape)p0).ParentParagraph == null)
			{
				return null;
			}
			return ((Shape)p0).ParentParagraph.p000640;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x00101124 File Offset: 0x000FF324
		internal static string m000e30(i0001ff p0)
		{
			Style style = c000544.m000e2f(p0);
			if (style == null)
			{
				return null;
			}
			if (!(p0 is Style))
			{
				return c000159.m00046c(style);
			}
			Style style2 = style.Styles.m000c6b(style.p00033c, false);
			if (style2 != null)
			{
				return c000159.m00046c(style2);
			}
			if (style.StyleIdentifier != StyleIdentifier.Normal && style.StyleIdentifier != StyleIdentifier.NoList && style.StyleIdentifier != StyleIdentifier.TableNormal && !style.IsHeading && style.Type == StyleType.Paragraph)
			{
				return c000159.m00046c(style.Styles[StyleIdentifier.Normal]);
			}
			return null;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x001011AC File Offset: 0x000FF3AC
		internal void m000e31(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			c00053c p = this.f0000c2.p000277;
			p.m000708("number:date-style");
			p.m000df9(this.m000e3e());
			MatchCollection matchCollection = c000544.f00199b.Matches(p0);
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				this.m000e32(match);
				this.m000e33(match);
				this.m000e34(match);
				this.m000e36(match);
				this.m000e37(match);
				this.m000e38(match);
				this.m000e35(match);
				if (c0001c3.m00064e(match.Groups["ampm"].Value))
				{
					p.m00070c("number:am-pm");
				}
				if (c0001c3.m00064e(match.Groups["text"].Value))
				{
					p.m00070d("number:text", match.Groups["text"].Value);
				}
			}
			p.m000709();
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x001012D4 File Offset: 0x000FF4D4
		internal void m000e32(Match p0)
		{
			this.m000e39("number:year", c0001c3.m00064e(p0.Groups["y2"].Value), c0001c3.m00064e(p0.Groups["y4"].Value));
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x00101320 File Offset: 0x000FF520
		internal void m000e33(Match p0)
		{
			this.m000e39("number:month", c0001c3.m00064e(p0.Groups["month1"].Value) || c0001c3.m00064e(p0.Groups["month3"].Value), c0001c3.m00064e(p0.Groups["month2"].Value) || c0001c3.m00064e(p0.Groups["month4"].Value), c0001c3.m00064e(p0.Groups["month3"].Value) || c0001c3.m00064e(p0.Groups["month4"].Value));
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x001013E4 File Offset: 0x000FF5E4
		internal void m000e34(Match p0)
		{
			this.m000e39("number:day", c0001c3.m00064e(p0.Groups["d1"].Value), c0001c3.m00064e(p0.Groups["d2"].Value));
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x00101430 File Offset: 0x000FF630
		internal void m000e35(Match p0)
		{
			this.m000e39("number:day-of-week", c0001c3.m00064e(p0.Groups["d3"].Value), c0001c3.m00064e(p0.Groups["d4"].Value));
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x0010147C File Offset: 0x000FF67C
		internal void m000e36(Match p0)
		{
			this.m000e39("number:hours", c0001c3.m00064e(p0.Groups["h1_12"].Value) || c0001c3.m00064e(p0.Groups["h1_24"].Value), c0001c3.m00064e(p0.Groups["h2_12"].Value) || c0001c3.m00064e(p0.Groups["h2_24"].Value));
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x00101508 File Offset: 0x000FF708
		internal void m000e37(Match p0)
		{
			this.m000e39("number:minutes", c0001c3.m00064e(p0.Groups["min1"].Value), c0001c3.m00064e(p0.Groups["min2"].Value));
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x00101554 File Offset: 0x000FF754
		internal void m000e38(Match p0)
		{
			this.m000e39("number:seconds", c0001c3.m00064e(p0.Groups["s1"].Value), c0001c3.m00064e(p0.Groups["s2"].Value));
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x001015A0 File Offset: 0x000FF7A0
		internal void m000e39(string p0, bool p1, bool p2)
		{
			this.m000e39(p0, p1, p2, false);
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x001015AC File Offset: 0x000FF7AC
		internal void m000e39(string p0, bool p1, bool p2, bool p3)
		{
			if (!p1 && !p2)
			{
				return;
			}
			c00053c p4 = this.f0000c2.p000277;
			p4.m000708(p0);
			if (p2)
			{
				p4.m000a3a("number:style", "long");
			}
			if (p3)
			{
				p4.m000a3a("number:textual", "true");
			}
			p4.m000709();
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x00101600 File Offset: 0x000FF800
		internal string m000e3a()
		{
			return string.Format("FR{0}", ++this.f0000c2.p0003c4);
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x00101634 File Offset: 0x000FF834
		internal string m000e3b()
		{
			return string.Format("T{0}_{1}", this.f0000c2.p0003c6, ++this.f0000c2.p000025);
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x00101678 File Offset: 0x000FF878
		internal string m000e3c()
		{
			return string.Format("P{0}", ++this.f0000c2.p0003c6);
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x001016AC File Offset: 0x000FF8AC
		internal string m000e3d()
		{
			return string.Format("S{0}", this.f0000c2.p00001f.Sections.IndexOf(this.f0000c2.p0000e5) + 1);
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x001016E0 File Offset: 0x000FF8E0
		internal string m000e3e()
		{
			return string.Format("DT{0}", ++this.f0000c2.p0003cc);
		}

		// Token: 0x04002438 RID: 9272
		private readonly c000539 f0000c2;

		// Token: 0x04002439 RID: 9273
		private readonly c000545 f001999;

		// Token: 0x0400243A RID: 9274
		private readonly c000549 f001968;

		// Token: 0x0400243B RID: 9275
		private readonly c000541 f001967;

		// Token: 0x0400243C RID: 9276
		private readonly c00054b f00199a;

		// Token: 0x0400243D RID: 9277
		private static readonly Regex f00199b = new Regex("(?<ampm>am/pm)|(?<y4>yyyy)|(?<y2>yy)|(?<month4>MMMM)|(?<month3>MMM)|(?<month2>MM)|(?<month1>M)|(?<d4>dddd)|(?<d3>ddd)|(?<d2>dd)|(?<d1>d)|(?<h2_12>hh)|(?<h1_12>h)|(?<h2_24>HH)|(?<h1_24>H)|(?<min2>mm)|(?<min1>m)|(?<s2>ss|SS)|(?<s1>s|S)|(?<text>[^yMdHhmsSap]*)", RegexOptions.Compiled | RegexOptions.Singleline);
	}
}
