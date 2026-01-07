using System;
using System.Text.RegularExpressions;
using Aspose.Words.Fields;
using Aspose.Words.NS013;

namespace Aspose.Words.NS062
{
	// Token: 0x020004D9 RID: 1241
	internal class c000551
	{
		// Token: 0x06002D1F RID: 11551 RVA: 0x00105210 File Offset: 0x00103410
		internal c000551(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f001969 = new c000544(this.f0000c2);
			this.f00195c = new c000543(this.f0000c2);
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x00105360 File Offset: 0x00103560
		internal void m000006(Inline p0)
		{
			if (this.f0000c2.p0003cf)
			{
				return;
			}
			bool p0005e = p0.ParentParagraph.p00017d.p0005e2;
			if (!p0005e)
			{
				this.m000e5c();
			}
			string p = c000551.m000e66(this.m000e63(p0));
			this.m000e62(p);
			if (!p0005e)
			{
				this.m000e5d();
			}
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x001053B4 File Offset: 0x001035B4
		internal void m000e5c()
		{
			c00053c p = this.f0000c2.p000277;
			p.m000df5("text:span");
			p.m000df8("text:style-name", this.f001969.m000e3b());
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x001053F0 File Offset: 0x001035F0
		internal void m000e5d()
		{
			this.f0000c2.p000277.m000df6("text:span");
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x00105408 File Offset: 0x00103608
		internal VisitorAction m000e5e(Inline p0)
		{
			string text = p0.GetText();
			if (text == ControlChar.f00159d || text == ControlChar.f00159c)
			{
				return VisitorAction.Continue;
			}
			Paragraph parentParagraph = p0.ParentParagraph;
			if (!parentParagraph.p00064f && this.f0000c2.p0003bf)
			{
				return VisitorAction.Continue;
			}
			bool flag = text.IndexOf(ControlChar.PageBreak) != -1 || text.IndexOf(ControlChar.ColumnBreak) != -1 || text.IndexOf(ControlChar.ParagraphBreak) != -1;
			switch (this.f0000c2.p0003c2)
			{
			case enum00054d.f0019d4:
			case enum00054d.f0019d8:
				if (!this.f0000c2.p0003cf && !parentParagraph.p00017d.p0005e2)
				{
					if (flag)
					{
						this.m000e5f(p0);
					}
					else
					{
						this.f001969.m00079a(p0);
					}
				}
				break;
			case enum00054d.f0019d5:
			case enum00054d.f0019d9:
				if (flag)
				{
					this.m000e60(p0);
				}
				else
				{
					this.m000006(p0);
				}
				break;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x001054FC File Offset: 0x001036FC
		private void m000e5f(Inline p0)
		{
			Paragraph parentParagraph = p0.ParentParagraph;
			MatchCollection matchCollection = c000551.f0019db.Matches(p0.GetText());
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				if (!this.m000e61(p0, match.Index))
				{
					if (c0001c3.m00064e(match.Groups["breakColumn"].Value))
					{
						this.f001969.m00079a(parentParagraph, false, true);
					}
					if (c0001c3.m00064e(match.Groups["breakPage"].Value))
					{
						this.f001969.m00079a(parentParagraph, true, false);
					}
				}
				if (c0001c3.m00064e(match.Groups["text"].Value))
				{
					this.f001969.m00079a(p0);
				}
			}
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x001055F8 File Offset: 0x001037F8
		private void m000e60(Inline p0)
		{
			Paragraph parentParagraph = p0.ParentParagraph;
			Section section = (Section)parentParagraph.ParentSection.Clone(true);
			Paragraph paragraph = (Paragraph)parentParagraph.Clone(true);
			section.Body.Paragraphs.Add(paragraph);
			MatchCollection matchCollection = c000551.f0019db.Matches(p0.GetText());
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string value = match.Groups["text"].Value;
				bool flag = c0001c3.m00064e(match.Groups["breakColumn"].Value) || c0001c3.m00064e(match.Groups["breakPage"].Value) || c0001c3.m00064e(match.Groups["breakParagraph"].Value);
				if (flag && !this.m000e61(p0, match.Index))
				{
					this.f00195c.m000e27(paragraph);
				}
				if (c0001c3.m00064e(value))
				{
					Run run = (Run)p0.Clone(true);
					paragraph.Runs.Add(run);
					run.Text = value;
					this.m000006(run);
				}
			}
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x00105764 File Offset: 0x00103964
		private bool m000e61(Inline p0, int p1)
		{
			return (p1 == 0 && p0.p0002fe) || this.f0000c2.p0002a8 is FieldStart || p0.NextSibling is FieldEnd || (p1 == p0.GetText().Length - 1 && p0.NextSibling == null);
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x001057B8 File Offset: 0x001039B8
		private void m000e62(string p0)
		{
			c00053c p = this.f0000c2.p000277;
			MatchCollection matchCollection = c000551.f0019dc.Matches(p0);
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string value = match.Groups["text"].Value;
				if (c0001c3.m00064e(value))
				{
					p.m00070f(value);
				}
				if (c0001c3.m00064e(match.Groups["oneSpace"].Value))
				{
					p.m00070b("<text:s/>");
				}
				if (c0001c3.m00064e(match.Groups["twoSpace"].Value))
				{
					this.m000e65();
				}
				string value2 = match.Groups["multiSpace"].Value;
				if (c0001c3.m00064e(value2))
				{
					this.m000e64(value2.Length, false);
				}
				if (c0001c3.m00064e(match.Groups["tab"].Value))
				{
					this.m0000da();
				}
				if (c0001c3.m00064e(match.Groups["br"].Value))
				{
					p.m00070b("<text:line-break/>");
				}
			}
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x0010591C File Offset: 0x00103B1C
		private string m000e63(Inline p0)
		{
			string text = p0.GetText();
			if (p0.p0002fe && text.Length > 0 && text[0] == ' ')
			{
				string text2 = text.TrimStart(new char[]
				{
					' '
				});
				int num = text.Length - text2.Length;
				if (num > 1)
				{
					this.m000e64(num, true);
				}
				else
				{
					this.f0000c2.p000277.m00070b("<text:s/>");
				}
				return text2;
			}
			return text;
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x00105994 File Offset: 0x00103B94
		private void m0000da()
		{
			this.f0000c2.p000277.m00070b("<text:tab/>");
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x001059AC File Offset: 0x00103BAC
		private void m000e64(int p0, bool p1)
		{
			this.f0000c2.p000277.m00070b(p1 ? string.Format("<text:s text:c=\"{0}\"/>", p0) : string.Format(" <text:s text:c=\"{0}\"/>", p0 - 1));
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x001059E8 File Offset: 0x00103BE8
		private void m000e65()
		{
			this.f0000c2.p000277.m00070b(" <text:s/>");
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x00105A00 File Offset: 0x00103C00
		internal static string m000e66(string p0)
		{
			if (p0 != null)
			{
				p0 = p0.Replace('\u001e', '‑');
				p0 = p0.Replace('\u001f', '­');
			}
			return p0;
		}

		// Token: 0x040024A4 RID: 9380
		private readonly c000539 f0000c2;

		// Token: 0x040024A5 RID: 9381
		private readonly c000544 f001969;

		// Token: 0x040024A6 RID: 9382
		private readonly c000543 f00195c;

		// Token: 0x040024A7 RID: 9383
		private static readonly Regex f0019db = new Regex(string.Concat(new string[]
		{
			"(?<breakPage>",
			ControlChar.PageBreak,
			")|(?<breakColumn>",
			ControlChar.ColumnBreak,
			")|(?<breakParagraph>",
			ControlChar.ParagraphBreak,
			")|(?<text>[^",
			ControlChar.PageBreak,
			ControlChar.ColumnBreak,
			ControlChar.ParagraphBreak,
			"]*)"
		}), RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x040024A8 RID: 9384
		private static readonly Regex f0019dc = new Regex(string.Concat(new string[]
		{
			"(?<tab>",
			ControlChar.Tab,
			")|(?<br>",
			ControlChar.LineBreak,
			")|(?<multiSpace>(",
			ControlChar.f0015a1,
			"){3,})|(?<twoSpace>(",
			ControlChar.f0015a1,
			"){2})|(?<oneSpace>(",
			ControlChar.f0015a1,
			"){1})|(?<text>[^",
			ControlChar.Tab,
			ControlChar.f0015a1,
			ControlChar.LineBreak,
			"]*)"
		}), RegexOptions.Compiled | RegexOptions.Singleline);
	}
}
