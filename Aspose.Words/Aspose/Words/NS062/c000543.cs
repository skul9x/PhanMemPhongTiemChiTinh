using System;
using Aspose.Words.NS013;
using Aspose.Words.NS034;
using Aspose.Words.Tables;

namespace Aspose.Words.NS062
{
	// Token: 0x020004CC RID: 1228
	internal class c000543
	{
		// Token: 0x06002CA9 RID: 11433 RVA: 0x0010018C File Offset: 0x000FE38C
		internal c000543(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f001969 = new c000544(this.f0000c2);
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x001001AC File Offset: 0x000FE3AC
		internal void m000e18(Paragraph p0)
		{
			c00053c p = this.f0000c2.p000277;
			if (this.f0000c2.p0003c0)
			{
				this.f001969.m00079a(p0);
				return;
			}
			if ((p0 != null && p0.p00064f) || !this.f0000c2.p0003bf)
			{
				p.m000df5("draw:frame");
				p.m000df7("draw:style-name", this.f001969.m000e3a());
				if (p0 != null)
				{
					p.m000df7("svg:x", c000158.m000407(p0.ParagraphFormat.p00031f));
					p.m000df7("svg:y", c000158.m000407(p0.ParagraphFormat.p000320));
					p.m000df7("svg:width", c000158.m000407(p0.ParagraphFormat.p00031d));
					p.m000df8("svg:height", c000158.m000407(p0.ParagraphFormat.p00031e));
				}
				p.m00070b("<draw:text-box>");
			}
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x00100298 File Offset: 0x000FE498
		internal void m000e19(Paragraph p0)
		{
			c00053c p = this.f0000c2.p000277;
			if (((p0 != null && p0.p00064f) || !this.f0000c2.p0003bf) && !this.f0000c2.p0003c0)
			{
				p.m000df6("draw:text-box");
				p.m000df6("draw:frame");
			}
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x001002EC File Offset: 0x000FE4EC
		internal VisitorAction m000af1(Paragraph p0, bool p1)
		{
			if (this.m000e1c(p0, this.f0000c2.p0002a8))
			{
				return VisitorAction.Continue;
			}
			c00053c p2 = this.f0000c2.p000277;
			char c = c000543.m000e28(p0);
			char c2 = c000543.m000e29(this.f0000c2.p0002a8);
			bool flag = c == '\f' || c2 == '\f';
			bool flag2 = c == '\u000e' || c2 == '\u000e';
			if (this.f0000c2.p0003c0)
			{
				if ((flag || flag2) && this.f0000c2.p0002a8 == null)
				{
					this.f001969.m00079a(p0, false, false);
				}
				this.f001969.m00079a(p0, flag, flag2);
			}
			else if (this.f0000c2.p0003c2 != enum00054d.f0019d6 || p1)
			{
				this.f0000c2.p000025 = 0;
				this.f0000c2.p0003c7 = 0;
				if (this.m000e1b(p0))
				{
					this.m000e1e(p0);
				}
				string p3 = p0.ParagraphFormat.IsHeading ? "text:h" : "text:p";
				if ((flag || flag2) && this.f0000c2.p0002a8 == null)
				{
					p2.m000a37(p3, new object[]
					{
						"text:style-name",
						this.f001969.m000e3c()
					});
				}
				p2.m000a38(p3, new object[]
				{
					"text:style-name",
					this.f001969.m000e3c()
				});
				if (p0.ParagraphFormat.IsHeading && p0.ParagraphFormat.OutlineLevel != OutlineLevel.BodyText)
				{
					p2.m000a3a("text:outline-level", (int)(p0.ParagraphFormat.OutlineLevel + 1));
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x00100488 File Offset: 0x000FE688
		internal VisitorAction m000af1(Paragraph p0)
		{
			return this.m000af1(p0, false);
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x00100494 File Offset: 0x000FE694
		internal VisitorAction m000e1a(Paragraph p0, bool p1)
		{
			if (!this.m000e1c(p0, p0) && !this.f0000c2.p0003c0 && (this.f0000c2.p0003c2 != enum00054d.f0019d6 || p1))
			{
				this.f0000c2.p000277.m000709();
				if (this.m000e1b(p0))
				{
					this.m000e1f(p0);
				}
			}
			this.f0000c2.p0003d4 = p0;
			this.f0000c2.m000deb(p0, p0.ParentSection);
			return VisitorAction.Continue;
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x00100508 File Offset: 0x000FE708
		internal VisitorAction m000e1a(Paragraph p0)
		{
			return this.m000e1a(p0, false);
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x00100514 File Offset: 0x000FE714
		private bool m000e1b(Paragraph p0)
		{
			return p0.IsListItem && !(p0.ParentNode is Comment);
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x00100534 File Offset: 0x000FE734
		private bool m000e1c(Paragraph p0, Node p1)
		{
			return this.f0000c2.p0002da || (p0.p00064e == null && this.f0000c2.p0002a8 is Table && ((Table)this.f0000c2.p0002a8).p000572) || (!p0.p00064f && this.f0000c2.p0003bf) || c000543.m000e1d(p0) || c000543.m000e2a(p1);
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x001005B0 File Offset: 0x000FE7B0
		private static bool m000e1d(Paragraph p0)
		{
			return !p0.HasChildNodes && p0.IsEndOfSection && !p0.IsEndOfDocument && !p0.ParentStory.p0001f7;
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x001005DC File Offset: 0x000FE7DC
		private void m000e1e(Paragraph p0)
		{
			c00053c p = this.f0000c2.p000277;
			int i = p0.ListFormat.ListLevelNumber;
			Paragraph p0003d = this.f0000c2.p0003d4;
			Paragraph paragraph = this.m000e25();
			int num = (paragraph == null || (p0003d != null && !p0003d.IsListItem)) ? 0 : paragraph.ListFormat.ListLevelNumber;
			if (this.m000e20(p0))
			{
				p.m000a38("text:list", new object[]
				{
					"text:style-name",
					string.Format("LS{0}", p0.ListFormat.List.ListId)
				});
				if (this.m000e24(p0))
				{
					p.m000a3a("text:continue-numbering", "true");
				}
				p.m000708("text:list-item");
			}
			if (this.m000e21(p0))
			{
				p.m000708("text:list-item");
			}
			while (i > num)
			{
				p.m000708("text:list");
				p.m000708("text:list-item");
				i--;
			}
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x001006D8 File Offset: 0x000FE8D8
		private void m000e1f(Paragraph p0)
		{
			c00053c p = this.f0000c2.p000277;
			int i = p0.ListFormat.ListLevelNumber;
			Paragraph paragraph = p0.NextSibling as Paragraph;
			Paragraph paragraph2 = c000543.m000e26(p0);
			int num = (paragraph2 == null || (paragraph != null && !paragraph.IsListItem)) ? 0 : paragraph2.ListFormat.ListLevelNumber;
			if (this.m000e22(p0))
			{
				p.m000709();
				p.m000709();
			}
			if (c000543.m000e23(p0))
			{
				p.m000709();
			}
			while (i > num)
			{
				p.m000709();
				p.m000709();
				i--;
			}
			this.f0000c2.p0003d5.m000063(p0);
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x0010077C File Offset: 0x000FE97C
		private bool m000e20(Paragraph p0)
		{
			int p0002f = p0.ListFormat.p0002f2;
			Paragraph paragraph = this.f0000c2.p0002a8 as Paragraph;
			Paragraph paragraph2 = this.m000e25();
			int num = (paragraph2 == null) ? -1 : paragraph2.ListFormat.p0002f2;
			return paragraph == null || !paragraph.IsListItem || num != p0002f || this.f0000c2.p0002a8 is Table || (p0.IsInCell && p0.p0002fe);
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x001007F4 File Offset: 0x000FE9F4
		private bool m000e21(Paragraph p0)
		{
			int p0002f = p0.ListFormat.p0002f2;
			int listLevelNumber = p0.ListFormat.ListLevelNumber;
			Paragraph paragraph = this.f0000c2.p0002a8 as Paragraph;
			Paragraph paragraph2 = this.m000e25();
			int num = (paragraph2 == null) ? -1 : paragraph2.ListFormat.p0002f2;
			int num2 = (paragraph2 == null || (paragraph != null && !paragraph.IsListItem)) ? 0 : paragraph2.ListFormat.ListLevelNumber;
			return paragraph != null && paragraph.IsListItem && num == p0002f && listLevelNumber <= num2 && (!p0.IsInCell || !p0.p0002fe);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x0010088C File Offset: 0x000FEA8C
		private bool m000e22(Paragraph p0)
		{
			int p0002f = p0.ListFormat.p0002f2;
			Paragraph paragraph = p0.NextSibling as Paragraph;
			Paragraph paragraph2 = c000543.m000e26(p0);
			int num = (paragraph2 == null) ? -1 : paragraph2.ListFormat.p0002f2;
			return paragraph == null || !paragraph.IsListItem || num != p0002f || p0.p0002ff is Table || (p0.IsInCell && p0.p0002fd) || ((c000543.m000e1d(paragraph) || p0.IsEndOfSection) && this.f0000c2.p0000e5.NextSibling != null);
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x00100920 File Offset: 0x000FEB20
		private static bool m000e23(Paragraph p0)
		{
			int p0002f = p0.ListFormat.p0002f2;
			int listLevelNumber = p0.ListFormat.ListLevelNumber;
			Paragraph paragraph = p0.NextSibling as Paragraph;
			Paragraph paragraph2 = c000543.m000e26(p0);
			int num = (paragraph2 == null) ? -1 : paragraph2.ListFormat.p0002f2;
			int num2 = (paragraph2 == null || (paragraph != null && !paragraph.IsListItem)) ? 0 : paragraph2.ListFormat.ListLevelNumber;
			return paragraph != null && paragraph.IsListItem && num == p0002f && listLevelNumber >= num2 && (!p0.IsInCell || !p0.p0002fd);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x001009B4 File Offset: 0x000FEBB4
		private bool m000e24(Paragraph p0)
		{
			if (p0.ListFormat.ListLevel.NumberStyle == NumberStyle.Bullet)
			{
				return false;
			}
			if (this.f0000c2.p0003d5.Count > 0)
			{
				for (int i = this.f0000c2.p0003d5.Count - 1; i >= 0; i--)
				{
					Paragraph paragraph = this.f0000c2.p0003d5.get_p000013(i);
					if (paragraph.IsListItem && p0.ListFormat.p0002f2 == paragraph.ListFormat.p0002f2)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x00100A3C File Offset: 0x000FEC3C
		private Paragraph m000e25()
		{
			if (this.f0000c2.p0003d5.Count <= 0)
			{
				return null;
			}
			return this.f0000c2.p0003d5.get_p000013(this.f0000c2.p0003d5.Count - 1);
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x00100A78 File Offset: 0x000FEC78
		private static Paragraph m000e26(Paragraph p0)
		{
			Node node2;
			for (Node node = p0.p0002ff; node != null; node = (node2.p0002ff as Paragraph))
			{
				if (node is Paragraph)
				{
					Paragraph paragraph = node as Paragraph;
					if (paragraph.IsListItem)
					{
						return paragraph;
					}
				}
				node2 = node;
			}
			return null;
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x00100ABC File Offset: 0x000FECBC
		internal void m000e27(Paragraph p0)
		{
			this.m000e1a(p0);
			this.m000af1(p0);
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x00100AD0 File Offset: 0x000FECD0
		internal static char m000e28(Paragraph p0)
		{
			if (p0 != null && p0.p00064e != null)
			{
				string text = p0.p00064e.Text;
				if (c0001c3.m00064e(text))
				{
					return text[0];
				}
			}
			return '\0';
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x00100B08 File Offset: 0x000FED08
		internal static char m000e29(Node p0)
		{
			if (p0 != null && p0 is Paragraph)
			{
				Paragraph paragraph = p0 as Paragraph;
				if (paragraph.Runs.Count > 0)
				{
					Run run = paragraph.m001396();
					if (run != null)
					{
						string text = run.Text;
						if (c0001c3.m00064e(text) && text.Length > 1)
						{
							return text[text.Length - 1];
						}
					}
				}
			}
			return '\0';
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x00100B68 File Offset: 0x000FED68
		internal static bool m000e2a(Node p0)
		{
			return p0 != null && p0 is Paragraph && ((Paragraph)p0).p00017d.m000066(1440) && !((Paragraph)p0).IsInCell;
		}

		// Token: 0x04002436 RID: 9270
		private readonly c000539 f0000c2;

		// Token: 0x04002437 RID: 9271
		private readonly c000544 f001969;
	}
}
