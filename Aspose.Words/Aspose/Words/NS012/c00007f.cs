using System;
using System.Collections;
using System.Drawing;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS055;

namespace Aspose.Words.NS012
{
	// Token: 0x02000149 RID: 329
	internal class c00007f
	{
		// Token: 0x06000C05 RID: 3077 RVA: 0x000324EC File Offset: 0x000306EC
		private c00007f()
		{
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x000324F4 File Offset: 0x000306F4
		static c00007f()
		{
			c00007f.f0001b2 = new Hashtable();
			c00007f.f0001b2.Add(PaperSize.A3, c00007f.m00014a(297.0, 420.0));
			c00007f.f0001b2.Add(PaperSize.A4, c00007f.m00014a(210.0, 297.0));
			c00007f.f0001b2.Add(PaperSize.A5, c00007f.m00014a(148.0, 210.0));
			c00007f.f0001b2.Add(PaperSize.B4, c00007f.m00014a(250.0, 353.0));
			c00007f.f0001b2.Add(PaperSize.B5, c00007f.m00014a(176.0, 250.0));
			c00007f.f0001b2.Add(PaperSize.Executive, c00007f.m00014b(7.25, 10.5));
			c00007f.f0001b2.Add(PaperSize.Folio, c00007f.m00014b(8.0, 13.0));
			c00007f.f0001b2.Add(PaperSize.Ledger, c00007f.m00014b(11.0, 17.0));
			c00007f.f0001b2.Add(PaperSize.Legal, c00007f.m00014b(8.5, 14.0));
			c00007f.f0001b2.Add(PaperSize.Letter, c00007f.m00014b(8.5, 11.0));
			c00007f.f0001b2.Add(PaperSize.EnvelopeDL, c00007f.m00014a(110.0, 220.0));
			c00007f.f0001b2.Add(PaperSize.Quarto, c00007f.m00014b(8.0, 10.0));
			c00007f.f0001b2.Add(PaperSize.Statement, c00007f.m00014b(5.5, 8.5));
			c00007f.f0001b2.Add(PaperSize.Tabloid, c00007f.m00014b(11.0, 17.0));
			c00007f.f0001b2.Add(PaperSize.Paper10x14, c00007f.m00014b(10.0, 14.0));
			c00007f.f0001b2.Add(PaperSize.Paper11x17, c00007f.m00014b(11.0, 17.0));
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x000327E8 File Offset: 0x000309E8
		internal static void m000136(CompositeNode p0)
		{
			if (p0.LastChild == null || p0.LastChild.NodeType != NodeType.Paragraph)
			{
				p0.AppendChild(new Paragraph(p0.Document));
			}
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00032814 File Offset: 0x00030A14
		internal static enum0001bd m000137(char p0)
		{
			if (p0 >= '\0' && p0 <= '\u007f')
			{
				return enum0001bd.f000930;
			}
			if (p0 >= '⺀' && p0 <= '힯')
			{
				return enum0001bd.f00092e;
			}
			if (p0 >= '豈' && p0 <= '﫿')
			{
				return enum0001bd.f00092e;
			}
			if (p0 >= '＀' && p0 <= '￯')
			{
				return enum0001bd.f00092e;
			}
			if (p0 >= '֐' && p0 <= '෿')
			{
				return enum0001bd.f00092f;
			}
			return enum0001bd.f00092d;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00032878 File Offset: 0x00030A78
		internal static string m000138(string p0)
		{
			return p0.Trim(new char[]
			{
				'"'
			});
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00032898 File Offset: 0x00030A98
		internal static string m000139(string p0)
		{
			return string.Format("\"{0}\"", p0);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x000328A8 File Offset: 0x00030AA8
		internal static string m00013a(string p0)
		{
			p0 = c00007f.m000138(p0);
			p0 = p0.Replace("\\\\", "\\");
			return p0;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000328C8 File Offset: 0x00030AC8
		internal static string m00013b(string p0)
		{
			p0 = p0.Replace("\\", "\\\\");
			p0 = c00007f.m000139(p0);
			return p0;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000328E8 File Offset: 0x00030AE8
		internal static string m00013c(string p0)
		{
			StringBuilder stringBuilder = new StringBuilder(p0);
			stringBuilder.Replace(ControlChar.CrLf, ControlChar.Cr);
			stringBuilder.Replace(ControlChar.Lf, ControlChar.Cr);
			return stringBuilder.ToString();
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00032924 File Offset: 0x00030B24
		internal static string m00013d(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("s");
			}
			StringBuilder stringBuilder = new StringBuilder(p0);
			for (int i = 0; i < stringBuilder.Length; i++)
			{
				if (!char.IsWhiteSpace(stringBuilder[i]))
				{
					stringBuilder[i] = char.ToUpper(stringBuilder[i]);
					break;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00032980 File Offset: 0x00030B80
		internal static string m00013e(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("s");
			}
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder(p0);
			for (int i = 0; i < stringBuilder.Length; i++)
			{
				if (char.IsWhiteSpace(stringBuilder[i]))
				{
					flag = false;
				}
				else if (!flag)
				{
					stringBuilder[i] = char.ToUpper(stringBuilder[i]);
					flag = true;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x000329E8 File Offset: 0x00030BE8
		internal static string m00013f(string p0, enum0004cd p1)
		{
			switch (p1)
			{
			case enum0004cd.f00059c:
				return p0;
			case enum0004cd.f00172d:
				return p0.ToUpper();
			case enum0004cd.f00172e:
				return p0.ToLower();
			case enum0004cd.f00172f:
				return c00007f.m00013e(p0);
			case enum0004cd.f001730:
				return c00007f.m00013d(p0);
			default:
				throw new InvalidOperationException(string.Intern("Unknown char case specified."));
			}
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00032A44 File Offset: 0x00030C44
		internal static string m000140(DateTime p0, string p1)
		{
			p1 = p1.Replace("am/pm", "tt");
			return p0.ToString(p1);
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00032A60 File Offset: 0x00030C60
		internal static string m000141(IFormattable p0, string p1)
		{
			return p0.ToString(p1, null);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00032A6C File Offset: 0x00030C6C
		internal static StoryType m000142(HeaderFooterType p0)
		{
			switch (p0)
			{
			case HeaderFooterType.HeaderEven:
				return StoryType.EvenPagesHeader;
			case HeaderFooterType.HeaderPrimary:
				return StoryType.PrimaryHeader;
			case HeaderFooterType.FooterEven:
				return StoryType.EvenPagesFooter;
			case HeaderFooterType.FooterPrimary:
				return StoryType.PrimaryFooter;
			case HeaderFooterType.HeaderFirst:
				return StoryType.FirstPageHeader;
			case HeaderFooterType.FooterFirst:
				return StoryType.FirstPageFooter;
			default:
				throw new InvalidOperationException(string.Intern("Unknown header type."));
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00032ABC File Offset: 0x00030CBC
		internal static HeaderFooterType m000143(StoryType p0)
		{
			switch (p0)
			{
			case StoryType.EvenPagesHeader:
				return HeaderFooterType.HeaderEven;
			case StoryType.PrimaryHeader:
				return HeaderFooterType.HeaderPrimary;
			case StoryType.EvenPagesFooter:
				return HeaderFooterType.FooterEven;
			case StoryType.PrimaryFooter:
				return HeaderFooterType.FooterPrimary;
			case StoryType.FirstPageHeader:
				return HeaderFooterType.HeaderFirst;
			case StoryType.FirstPageFooter:
				return HeaderFooterType.FooterFirst;
			default:
				throw new InvalidOperationException(string.Intern("This story is not a header story."));
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00032B0C File Offset: 0x00030D0C
		internal static Size m000144(PaperSize p0)
		{
			return (Size)c00007f.f0001b2[p0];
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00032B24 File Offset: 0x00030D24
		internal static PaperSize m000145(int p0, int p1)
		{
			foreach (object obj in c00007f.f0001b2)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Size size = (Size)dictionaryEntry.Value;
				if (Math.Abs(size.Width - p0) <= c00007f.f0001b3 && Math.Abs(size.Height - p1) <= c00007f.f0001b3)
				{
					return (PaperSize)dictionaryEntry.Key;
				}
				if (Math.Abs(size.Width - p1) <= c00007f.f0001b3 && Math.Abs(size.Height - p0) <= c00007f.f0001b3)
				{
					return (PaperSize)dictionaryEntry.Key;
				}
			}
			return PaperSize.Custom;
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00032C04 File Offset: 0x00030E04
		internal static void m000146(Document p0)
		{
			if (c000077.m00011f() == enum000078.f000170)
			{
				return;
			}
			p0.EnsureMinimum();
			if (p0.FirstChild == p0.LastChild && p0.FirstSection.Body.p0001f7)
			{
				return;
			}
			Run p00064e = p0.FirstSection.Body.FirstParagraph.p00064e;
			if (p00064e != null && p00064e.Text == string.Intern("Evaluation Only. Created with Aspose.Words. Copyright 2003-2008 Aspose Pty Ltd."))
			{
				return;
			}
			Run run = new Run(p0, string.Intern("Evaluation Only. Created with Aspose.Words. Copyright 2003-2008 Aspose Pty Ltd."), new c0001fe());
			run.p00017e.SetAttr(160, Color.Red);
			run.p00017e.SetAttr(60, enum000165.f000724);
			run.p00017e.SetAttr(190, 24);
			Paragraph paragraph = new Paragraph(p0, new c00028a(), new c0001fe());
			paragraph.AppendChild(run);
			p0.FirstSection.Body.PrependChild(paragraph);
			c00007f.m000147(p0);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00032D04 File Offset: 0x00030F04
		private static void m000147(Document p0)
		{
			NodeCollection childNodes = p0.GetChildNodes(NodeType.Paragraph, true, false);
			int num = 0;
			int num2 = 0;
			Paragraph paragraph = null;
			foreach (object obj in childNodes)
			{
				Paragraph paragraph2 = (Paragraph)obj;
				if (paragraph2.ParentNode.NodeType == NodeType.Body)
				{
					paragraph = paragraph2;
					foreach (object obj2 in paragraph2)
					{
						Node node = (Node)obj2;
						switch (node.NodeType)
						{
						case NodeType.FieldStart:
							num2++;
							break;
						case NodeType.FieldEnd:
							num2--;
							break;
						}
					}
				}
				num++;
				if (num > 200 && paragraph != null && num2 == 0)
				{
					CompositeNode.m00136c(paragraph.ParentSection.NextSibling, null);
					CompositeNode.m00136c(paragraph.NextSibling, null);
					Run run = new Run(p0, string.Intern("This document was truncated here because it was created using Aspose.Words in Evaluation Mode."), new c0001fe());
					run.p00017e.SetAttr(160, Color.Red);
					run.p00017e.SetAttr(60, enum000165.f000724);
					run.p00017e.SetAttr(190, 24);
					Paragraph paragraph3 = new Paragraph(p0, new c00028a(), new c0001fe());
					paragraph3.AppendChild(run);
					p0.LastSection.Body.AppendChild(paragraph3);
					break;
				}
			}
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00032ED4 File Offset: 0x000310D4
		internal static double m000148(TextureIndex p0)
		{
			switch (p0)
			{
			case TextureIndex.Texture5Percent:
				return 0.05;
			case TextureIndex.f0016c8:
				return 0.10000000149011612;
			case TextureIndex.f0016cc:
				return 0.2;
			case TextureIndex.f0016ce:
				return 0.25;
			case TextureIndex.f0016d1:
				return 0.3;
			case TextureIndex.f0016d5:
				return 0.4;
			case TextureIndex.f0016d9:
				return 0.5;
			case TextureIndex.f0016dd:
				return 0.6;
			case TextureIndex.f0016e1:
				return 0.7;
			case TextureIndex.f0016e3:
				return 0.75;
			case TextureIndex.f0016e6:
				return 0.8;
			case TextureIndex.f0016ea:
				return 0.9;
			case TextureIndex.f0016d0:
				return 0.025;
			case TextureIndex.f0016e5:
				return 0.075;
			case TextureIndex.f0016c9:
				return 0.125;
			case TextureIndex.f0016ca:
				return 0.15;
			case TextureIndex.f0016cb:
				return 0.175;
			case TextureIndex.f0016cd:
				return 0.225;
			case TextureIndex.f0016cf:
				return 0.275;
			case TextureIndex.f0016d2:
				return 0.325;
			case TextureIndex.f0016d3:
				return 0.35;
			case TextureIndex.f0016d4:
				return 0.375;
			case TextureIndex.f0016d6:
				return 0.425;
			case TextureIndex.f0016d7:
				return 0.45;
			case TextureIndex.f0016d8:
				return 0.475;
			case TextureIndex.f0016da:
				return 0.525;
			case TextureIndex.f0016db:
				return 0.55;
			case TextureIndex.f0016dc:
				return 0.575;
			case TextureIndex.f0016de:
				return 0.625;
			case TextureIndex.f0016df:
				return 0.65;
			case TextureIndex.f0016e0:
				return 0.675;
			case TextureIndex.f0016e2:
				return 0.725;
			case TextureIndex.f0016e4:
				return 0.775;
			case TextureIndex.f0016e7:
				return 0.825;
			case TextureIndex.f0016e8:
				return 0.85;
			case TextureIndex.f0016e9:
				return 0.875;
			case TextureIndex.f0016eb:
				return 0.925;
			case TextureIndex.f0016ec:
				return 0.95;
			case TextureIndex.f0016ed:
				return 0.975;
			}
			return 1.0;
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00033170 File Offset: 0x00031370
		internal static TextureIndex m000149(double p0)
		{
			if (p0 < 0.025)
			{
				return TextureIndex.TextureNone;
			}
			if (p0 < 0.05)
			{
				return TextureIndex.f0016d0;
			}
			if (p0 < 0.075)
			{
				return TextureIndex.Texture5Percent;
			}
			if (p0 < 0.1)
			{
				return TextureIndex.f0016e5;
			}
			if (p0 < 0.125)
			{
				return TextureIndex.f0016c8;
			}
			if (p0 < 0.15)
			{
				return TextureIndex.f0016c9;
			}
			if (p0 < 0.175)
			{
				return TextureIndex.f0016ca;
			}
			if (p0 < 0.2)
			{
				return TextureIndex.f0016cb;
			}
			if (p0 < 0.225)
			{
				return TextureIndex.f0016cc;
			}
			if (p0 < 0.25)
			{
				return TextureIndex.f0016cd;
			}
			if (p0 < 0.275)
			{
				return TextureIndex.f0016ce;
			}
			if (p0 < 0.3)
			{
				return TextureIndex.f0016cf;
			}
			if (p0 < 0.325)
			{
				return TextureIndex.f0016d1;
			}
			if (p0 < 0.35)
			{
				return TextureIndex.f0016d2;
			}
			if (p0 < 0.375)
			{
				return TextureIndex.f0016d3;
			}
			if (p0 < 0.4)
			{
				return TextureIndex.f0016d4;
			}
			if (p0 < 0.425)
			{
				return TextureIndex.f0016d5;
			}
			if (p0 < 0.45)
			{
				return TextureIndex.f0016d6;
			}
			if (p0 < 0.475)
			{
				return TextureIndex.f0016d7;
			}
			if (p0 < 0.5)
			{
				return TextureIndex.f0016d8;
			}
			if (p0 < 0.525)
			{
				return TextureIndex.f0016d9;
			}
			if (p0 < 0.55)
			{
				return TextureIndex.f0016da;
			}
			if (p0 < 0.575)
			{
				return TextureIndex.f0016db;
			}
			if (p0 < 0.6)
			{
				return TextureIndex.f0016dc;
			}
			if (p0 < 0.625)
			{
				return TextureIndex.f0016dd;
			}
			if (p0 < 0.65)
			{
				return TextureIndex.f0016de;
			}
			if (p0 < 0.675)
			{
				return TextureIndex.f0016df;
			}
			if (p0 < 0.7)
			{
				return TextureIndex.f0016e0;
			}
			if (p0 < 0.725)
			{
				return TextureIndex.f0016e1;
			}
			if (p0 < 0.75)
			{
				return TextureIndex.f0016e2;
			}
			if (p0 < 0.775)
			{
				return TextureIndex.f0016e3;
			}
			if (p0 < 0.8)
			{
				return TextureIndex.f0016e4;
			}
			if (p0 < 0.825)
			{
				return TextureIndex.f0016e6;
			}
			if (p0 < 0.85)
			{
				return TextureIndex.f0016e7;
			}
			if (p0 < 0.875)
			{
				return TextureIndex.f0016e8;
			}
			if (p0 < 0.9)
			{
				return TextureIndex.f0016e9;
			}
			if (p0 < 0.925)
			{
				return TextureIndex.f0016ea;
			}
			if (p0 < 0.95)
			{
				return TextureIndex.f0016eb;
			}
			if (p0 < 0.975)
			{
				return TextureIndex.f0016ec;
			}
			if (p0 < 1.0)
			{
				return TextureIndex.f0016ed;
			}
			return TextureIndex.TextureSolid;
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x000333D0 File Offset: 0x000315D0
		private static Size m00014a(double p0, double p1)
		{
			return new Size(c00026e.m00014a(p0), c00026e.m00014a(p1));
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000333E4 File Offset: 0x000315E4
		private static Size m00014b(double p0, double p1)
		{
			return new Size(c00026e.m00014b(p0), c00026e.m00014b(p1));
		}

		// Token: 0x04000A4C RID: 2636
		private static readonly Hashtable f0001b2;

		// Token: 0x04000A4D RID: 2637
		private static readonly int f0001b3 = c00026e.m00014a(2.0);
	}
}
