using System;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004C8 RID: 1224
	internal class c00053f
	{
		// Token: 0x06002C7E RID: 11390 RVA: 0x000FDE24 File Offset: 0x000FC024
		internal c00053f(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f00012d = writer.m000de7("/styles.xml");
			this.f001966 = new c000540(this.f0000c2);
			this.f001967 = new c000541(this.f0000c2);
			this.f001968 = new c000549(this.f0000c2);
			this.f001969 = new c000544(this.f0000c2);
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000FDE94 File Offset: 0x000FC094
		internal void m000006()
		{
			this.f00012d.m000dee();
			this.f001966.m000006();
			this.m000799();
			this.m000e0a();
			this.m000e0d();
			this.f00012d.m000707();
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000FDECC File Offset: 0x000FC0CC
		private void m000799()
		{
			this.f0000c2.p0003c2 = enum00054d.f0019d7;
			this.f00012d.m000708("office:styles");
			this.m000dfc();
			this.m000dfb();
			this.m000e05();
			this.m000e09();
			this.m000e00();
			this.m000dfd();
			this.f00012d.m000709();
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000FDF24 File Offset: 0x000FC124
		private void m000dfb()
		{
			for (int i = 0; i < this.f0000c2.p0003d2.p00009e; i++)
			{
				c000157 c = (c000157)this.f0000c2.p0003d2.m000265(i);
				this.f00012d.m000a37("draw:stroke-dash", new object[]
				{
					"draw:name",
					c.p0000a1,
					"draw:display-name",
					c.p0000a2,
					"draw:style",
					c.p0000ce,
					"draw:dots1",
					c.p0000cf,
					"draw:dots1-length",
					c.p0000d0,
					"draw:dots2",
					c.p0000d1,
					"draw:dots2-length",
					c.p0000d2,
					"draw:distance",
					c.p0000d3
				});
			}
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000FE014 File Offset: 0x000FC214
		private void m000dfc()
		{
			for (int i = 0; i < this.f0000c2.p0003d3.p00009e; i++)
			{
				c000155 c = (c000155)this.f0000c2.p0003d3.m000265(i);
				this.f00012d.m000a37("draw:marker", new object[]
				{
					"draw:name",
					c.p0000a1,
					"draw:display-name",
					c.p0000a2,
					"svg:viewBox",
					c.p0000cc,
					"svg:d",
					c.p0000cd
				});
			}
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x000FE0B4 File Offset: 0x000FC2B4
		private void m000dfd()
		{
			this.m000dfe(false);
			this.m000dfe(true);
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x000FE0C4 File Offset: 0x000FC2C4
		private void m000dfe(bool p0)
		{
			FootnoteOptions footnoteOptions = p0 ? this.f0000c2.p00001f.EndnoteOptions : this.f0000c2.p00001f.FootnoteOptions;
			this.f00012d.m000708("text:notes-configuration");
			this.f00012d.m000a3a("text:note-class", p0 ? "endnote" : "footnote");
			this.f00012d.m000a3a("style:num-format", c000159.m000458(footnoteOptions.NumberStyle));
			this.f00012d.m000a3a("text:start-value", (footnoteOptions.StartNumber - 1).ToString());
			this.f00012d.m000a3a("text:footnotes-position", c000159.m00043d(footnoteOptions.Location));
			this.f00012d.m000a3a("text:start-numbering-at", c000159.m000437(footnoteOptions.RestartRule));
			this.m000dff("text:citation-style-name", p0 ? StyleIdentifier.EndnoteReference : StyleIdentifier.FootnoteReference);
			this.m000dff("text:citation-body-style-name", p0 ? StyleIdentifier.EndnoteText : StyleIdentifier.FootnoteText);
			this.f00012d.m000709();
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x000FE1CC File Offset: 0x000FC3CC
		private void m000dff(string p0, StyleIdentifier p1)
		{
			if (this.f0000c2.p00001f.Styles.m000066(p1))
			{
				this.f00012d.m000a3a(p0, c000159.m00046c(this.f0000c2.p00001f.Styles[p1]));
			}
		}

		// Token: 0x06002C86 RID: 11398 RVA: 0x000FE218 File Offset: 0x000FC418
		private void m000e00()
		{
			foreach (object obj in this.f0000c2.p00001f.Lists)
			{
				List p = (List)obj;
				this.m000e01(p);
				this.m000e02(p);
			}
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x000FE284 File Offset: 0x000FC484
		private void m000e01(List p0)
		{
			foreach (object obj in p0.ListLevels)
			{
				ListLevel listLevel = (ListLevel)obj;
				ListLevel listLevel2 = p0.m000c13(listLevel.p0002fb);
				if (listLevel2.p00017e.p000006 > 0)
				{
					this.f001969.m00079a(listLevel2, p0, string.Format("LLS_{0}_{1}", p0.ListId, listLevel.p0002fb));
				}
			}
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x000FE320 File Offset: 0x000FC520
		private void m000e02(List p0)
		{
			this.f00012d.m000708("text:list-style");
			this.f00012d.m000df9(string.Format("LS{0}", p0.ListId));
			this.m000e03(p0);
			this.f00012d.m000709();
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000FE370 File Offset: 0x000FC570
		private void m000e03(List p0)
		{
			foreach (object obj in p0.ListLevels)
			{
				ListLevel listLevel = (ListLevel)obj;
				this.m000b41(p0.m000c13(listLevel.p0002fb), p0.ListId);
			}
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x000FE3DC File Offset: 0x000FC5DC
		private void m000b41(ListLevel p0, int p1)
		{
			if (!c0001c3.m00064e(p0.NumberFormat) && p0.NumberStyle == NumberStyle.Arabic)
			{
				return;
			}
			int p0002fb = p0.p0002fb;
			if (p0.NumberStyle == NumberStyle.Bullet)
			{
				this.f00012d.m000708("text:list-level-style-bullet");
				this.f00012d.m000a3a("text:bullet-char", p0.NumberFormat);
			}
			else
			{
				this.f00012d.m000708("text:list-level-style-number");
				this.f00012d.m000a3a("style:num-format", c000159.m000458(p0.NumberStyle));
				this.f00012d.m000a3a("text:display-levels", c000159.m000467(p0.NumberFormat, p0002fb));
				if (p0.StartAt != 1)
				{
					this.f00012d.m000a3a("text:start-value", p0.StartAt.ToString());
				}
			}
			this.f00012d.m000a3a("text:style-name", string.Format("LLS_{0}_{1}", p1, p0002fb));
			this.f00012d.m000a3a("text:level", p0002fb + 1);
			this.f00012d.m000a3a("style:num-suffix", c000159.m000466(p0.NumberFormat, p0002fb));
			this.f00012d.m000a3a("style:num-prefix", c000159.m000465(p0.NumberFormat, p0002fb));
			bool flag = this.f001967.m000e15(null, p0.p00017e);
			if (p0.TextPosition != 0.0 || p0.NumberPosition != 0.0 || p0.Alignment != ListLevelAlignment.Left)
			{
				this.m000e04(p0);
			}
			if (flag)
			{
				this.f001967.m000e14(null, p0.p00017e);
			}
			this.f00012d.m000709();
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x000FE57C File Offset: 0x000FC77C
		private void m000e04(ListLevel p0)
		{
			this.f00012d.m000708("style:list-level-properties");
			if (p0.Alignment == ListLevelAlignment.Right)
			{
				this.f00012d.m000a3a("text:min-label-width", c000158.m000407(p0.TextPosition));
				this.f00012d.m000a3a("text:min-label-distance", c000158.m000407(p0.TextPosition - p0.NumberPosition));
			}
			else
			{
				this.f00012d.m000a3a("text:space-before", c000158.m000407(p0.NumberPosition));
				this.f00012d.m000a3a("text:min-label-width", c000158.m000407(p0.TextPosition - p0.NumberPosition));
			}
			this.f00012d.m000a3a("fo:text-align", c000159.m000456(p0.Alignment));
			this.f00012d.m000709();
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x000FE644 File Offset: 0x000FC844
		private void m000e05()
		{
			this.m000e06();
			this.m000e08();
			this.m000e07();
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x000FE658 File Offset: 0x000FC858
		private void m000e06()
		{
			this.f001969.m000e2e("paragraph");
			this.f001968.m000006(this.f0000c2.p00001f.Styles[StyleIdentifier.Normal], this.f0000c2.p00001f.Styles.p000349, true);
			this.f001967.m000006(this.f0000c2.p00001f.Styles[StyleIdentifier.Normal], this.f0000c2.p00001f.Styles.p000348, true);
			this.f00012d.m000709();
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x000FE6F0 File Offset: 0x000FC8F0
		private void m000e07()
		{
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x000FE6F4 File Offset: 0x000FC8F4
		private void m000e08()
		{
			this.f001969.m000e2e("table");
			this.f00012d.m000a37("style:table-properties", new object[]
			{
				"table:border-model",
				"collapsing"
			});
			this.f00012d.m000709();
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x000FE744 File Offset: 0x000FC944
		private void m000e09()
		{
			StyleCollection styles = this.f0000c2.p00001f.Styles;
			for (int i = 0; i < styles.Count; i++)
			{
				this.f001969.m00079a(styles[i]);
			}
		}

		// Token: 0x06002C91 RID: 11409 RVA: 0x000FE788 File Offset: 0x000FC988
		private void m000e0a()
		{
			this.f0000c2.p0003c2 = enum00054d.f0019d8;
			this.f0000c2.m000de9();
			this.f00012d.m000708("office:automatic-styles");
			for (Section section = (Section)this.f0000c2.p00001f.FirstChild; section != null; section = (Section)section.NextSibling)
			{
				this.m000e0b(section);
				this.m0008b4(section.HeadersFooters);
			}
			this.f00012d.m000709();
			this.f0000c2.m000de9();
		}

		// Token: 0x06002C92 RID: 11410 RVA: 0x000FE80C File Offset: 0x000FCA0C
		private void m000e0b(Section p0)
		{
			if (p0.PageSetup.SectionStart != SectionStart.NewPage && !p0.p0002fe)
			{
				return;
			}
			this.f00012d.m000a38("style:page-layout", new object[]
			{
				"style:name",
				this.m000e0f(p0)
			});
			this.m000e10(p0);
			if (p0.HeadersFooters[HeaderFooterType.HeaderPrimary] != null || p0.HeadersFooters[HeaderFooterType.HeaderFirst] != null || p0.HeadersFooters[HeaderFooterType.HeaderEven] != null)
			{
				this.m000e0c(p0, true);
			}
			if (p0.HeadersFooters[HeaderFooterType.FooterPrimary] != null || p0.HeadersFooters[HeaderFooterType.FooterFirst] != null || p0.HeadersFooters[HeaderFooterType.FooterEven] != null)
			{
				this.m000e0c(p0, false);
			}
			this.f00012d.m000709();
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x000FE8D4 File Offset: 0x000FCAD4
		private void m000e0c(Section p0, bool p1)
		{
			this.f00012d.m000708(p1 ? "style:header-style" : "style:footer-style");
			this.f00012d.m000708("style:header-footer-properties");
			if (p1)
			{
				string p2 = c000158.m000407(p0.PageSetup.TopMargin - p0.PageSetup.HeaderDistance);
				this.f00012d.m000a3a("fo:min-height", p2);
				this.f00012d.m000a3a("fo:margin-bottom", p2);
			}
			else
			{
				string p3 = c000158.m000407(p0.PageSetup.BottomMargin - p0.PageSetup.FooterDistance);
				this.f00012d.m000a3a("fo:min-height", p3);
				this.f00012d.m000a3a("fo:margin-top", p3);
			}
			this.f00012d.m000a3a("style:dynamic-spacing", "true");
			this.f00012d.m000709();
			this.f00012d.m000709();
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x000FE9BC File Offset: 0x000FCBBC
		private void m000e0d()
		{
			this.f00012d.m000708("office:master-styles");
			for (Section section = (Section)this.f0000c2.p00001f.FirstChild; section != null; section = (Section)section.NextSibling)
			{
				this.m000e0e(section);
			}
			if (this.f0000c2.p0003d1)
			{
				this.m000e0e(this.f0000c2.p00001f.LastSection, "Endnote");
			}
			this.f00012d.m000709();
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x000FEA3C File Offset: 0x000FCC3C
		private void m000e0e(Section p0, string p1)
		{
			if (p0.PageSetup.SectionStart != SectionStart.NewPage && !p0.p0002fe)
			{
				return;
			}
			this.f0000c2.p0003c2 = enum00054d.f0019d9;
			this.f00012d.m000708("style:master-page");
			this.f00012d.m000df9((p1 == null) ? c000544.m000e2c(this.f0000c2, p0) : p1);
			this.f00012d.m000a3a("style:page-layout-name", this.m000e0f(p0));
			if (p1 != "Endnote")
			{
				this.m0008b4(p0.HeadersFooters);
			}
			this.f00012d.m000709();
		}

		// Token: 0x06002C96 RID: 11414 RVA: 0x000FEAD4 File Offset: 0x000FCCD4
		private void m000e0e(Section p0)
		{
			this.m000e0e(p0, null);
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x000FEAE0 File Offset: 0x000FCCE0
		private void m0008b4(HeaderFooterCollection p0)
		{
			foreach (object obj in p0)
			{
				HeaderFooter headerFooter = (HeaderFooter)obj;
				if (headerFooter.HeaderFooterType == HeaderFooterType.HeaderPrimary || headerFooter.HeaderFooterType == HeaderFooterType.FooterPrimary)
				{
					headerFooter.Accept(this.f0000c2);
				}
			}
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x000FEB4C File Offset: 0x000FCD4C
		private string m000e0f(Section p0)
		{
			return string.Format("pm{0}", this.f0000c2.p00001f.Sections.IndexOf(p0) + 1);
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x000FEB78 File Offset: 0x000FCD78
		internal void m000e10(Section p0)
		{
			this.f00012d.m000708("style:page-layout-properties");
			this.m000e11(p0);
			c00054b c00054b = new c00054b(this.f0000c2);
			c00054c c00054c = c00054b.m000e48(p0.p0000ae);
			Document document = p0.m000c30();
			if (c00054c.f0019d0 > 0 && document.Sections.Count == 1 && !document.p000619.f0009f2.NoColumnBalance)
			{
				c00054b.m000e46();
			}
			this.f00012d.m000709();
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x000FEBF8 File Offset: 0x000FCDF8
		private void m000e11(Section p0)
		{
			c00054e c00054e = c00053f.m000e12(p0);
			this.f00012d.m000a3a("style:print-orientation", c00054e.f0019da);
			this.f00012d.m000a3a("fo:page-width", c00054e.f00112f);
			this.f00012d.m000a3a("fo:page-height", c00054e.f001130);
			c00054e.f00199d.m000006(this.f00012d);
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x000FEC60 File Offset: 0x000FCE60
		private static c00054e m000e12(Section p0)
		{
			c00009f c00009f = (c00009f)p0.p0000ae.Clone();
			c00054e c00054e = new c00054e();
			for (int i = 0; i < c00009f.p000006; i++)
			{
				int num = c00009f.m00006c(i);
				object obj = c00009f.m00006b(i);
				int num2 = num;
				if (num2 <= 2260)
				{
					if (num2 <= 2150)
					{
						if (num2 != 2130)
						{
							if (num2 != 2140)
							{
								if (num2 == 2150)
								{
									c00054e.f00199d.m0001af((Border)obj, (int)c00009f.m0006ed(2310), c00054e.f00199d.f000e71);
								}
							}
							else
							{
								c00054e.f00199d.m0001af((Border)obj, (int)c00009f.m0006ed(2280), c00054e.f00199d.f000e70);
							}
						}
						else
						{
							c00054e.f00199d.m0001af((Border)obj, (int)c00009f.m0006ed(2300), c00054e.f00199d.f000e6f);
						}
					}
					else if (num2 != 2160)
					{
						if (num2 != 2210)
						{
							if (num2 == 2260)
							{
								c00054e.f00112f = c000158.m000403(obj);
							}
						}
						else
						{
							c00054e.f0019da = c000159.m000474((Orientation)obj);
						}
					}
					else
					{
						c00054e.f00199d.m0001af((Border)obj, (int)c00009f.m0006ed(2290), c00054e.f00199d.f000e72);
					}
				}
				else if (num2 <= 2290)
				{
					if (num2 != 2270)
					{
						if (num2 != 2280)
						{
							if (num2 == 2290)
							{
								c00054e.f00199d.f000e72.f000c82 = c000158.m000412((int)obj, (Border)c00009f.m0006ed(2160));
							}
						}
						else
						{
							c00054e.f00199d.f000e70.f000c82 = c000158.m000412((int)obj, (Border)c00009f.m0006ed(2140));
						}
					}
					else
					{
						c00054e.f001130 = c000158.m000403(obj);
					}
				}
				else if (num2 <= 2310)
				{
					if (num2 != 2300)
					{
						if (num2 == 2310)
						{
							c00054e.f00199d.f000e71.f000c82 = c000158.m000412((int)obj, (Border)c00009f.m0006ed(2150));
						}
					}
					else
					{
						c00054e.f00199d.f000e6f.f000c82 = c000158.m000412((int)obj, (Border)c00009f.m0006ed(2130));
					}
				}
				else if (num2 != 2320)
				{
					if (num2 == 2330)
					{
						if (p0.HeadersFooters[HeaderFooterType.FooterPrimary] != null)
						{
							c00054e.f00199d.f000e71.f000c82 = c000158.m000403(obj);
						}
					}
				}
				else if (p0.HeadersFooters[HeaderFooterType.HeaderPrimary] != null)
				{
					c00054e.f00199d.f000e6f.f000c82 = c000158.m000403(obj);
				}
			}
			if (c00054e.f0019da == null)
			{
				c00054e.f0019da = c000159.m000474((Orientation)c0001e0.m0012dd(2210));
			}
			return c00054e;
		}

		// Token: 0x040023FB RID: 9211
		private readonly c00053c f00012d;

		// Token: 0x040023FC RID: 9212
		private readonly c000539 f0000c2;

		// Token: 0x040023FD RID: 9213
		private readonly c000540 f001966;

		// Token: 0x040023FE RID: 9214
		private readonly c000541 f001967;

		// Token: 0x040023FF RID: 9215
		private readonly c000549 f001968;

		// Token: 0x04002400 RID: 9216
		private readonly c000544 f001969;
	}
}
