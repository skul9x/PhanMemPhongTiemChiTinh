using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Text;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS042;
using Aspose.Words.NS047;
using Aspose.Words.NS051;

namespace Aspose.Words.NS043
{
	// Token: 0x020003B6 RID: 950
	internal class c00033c : i00033b
	{
		// Token: 0x0600219C RID: 8604 RVA: 0x000B1E58 File Offset: 0x000B0058
		internal void m00001a(Stream p0, Encoding p1, Document p2)
		{
			if (p1 == null)
			{
				c00015f c00015f = new c00015f();
				if (!c00015f.m000481(p0))
				{
					throw new InvalidOperationException("The stream does not seem to contain HTML.");
				}
				p1 = c00015f.p0000dd;
			}
			c0003d4 c0003d = this.m0001af(new DocumentBuilder(p2));
			c0003d.m0006be(p0, p1);
			this.m0009e5(c0003d.p0002b8);
			c00007f.m000146(this.f00012d.Document);
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000B1EBC File Offset: 0x000B00BC
		internal void m00001a(string p0, DocumentBuilder p1)
		{
			c0003d4 c0003d = this.m0001af(p1);
			c0003d.m000b96(p0);
			this.m0009e5(c0003d.p0002b8);
			this.m0009f1();
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x000B1EEC File Offset: 0x000B00EC
		private c0003d4 m0001af(DocumentBuilder p0)
		{
			this.f00012d = p0;
			this.f00124f = p0.Document.p0006c2;
			return new c0003d4
			{
				f00150a = true
			};
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x000B1F20 File Offset: 0x000B0120
		void i00033b.m0009e0(c0003d3 p0)
		{
			this.m0009e5(p0);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x000B1F2C File Offset: 0x000B012C
		private void m0009e5(c0003d3 p0)
		{
			this.m0009e6(p0);
			this.m0009eb();
			this.m0009ec(p0);
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x000B1F44 File Offset: 0x000B0144
		private void m0009e6(c0003d3 p0)
		{
			this.m0009e7(p0);
			for (int i = 0; i < p0.p0002ae.p000006; i++)
			{
				this.m0009e6(p0.p0002ae.get_p000013(i));
			}
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x000B1F80 File Offset: 0x000B0180
		private void m0009e7(c0003d3 p0)
		{
			if (p0.p0002ab == enum0003d1.f000a4b)
			{
				string p0000a = p0.p0000a1;
				string a;
				if ((a = p0000a) != null)
				{
					if (a == "style")
					{
						this.m0009e8(p0);
						return;
					}
					if (a == "link")
					{
						this.m0009e9(p0);
						return;
					}
					if (!(a == "base"))
					{
						return;
					}
					this.f00124f = p0.m000b8f("href", "");
				}
			}
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x000B1FF0 File Offset: 0x000B01F0
		private void m0009e8(c0003d3 p0)
		{
			if (c0001c3.m000666(p0.m000b8f("type", "text/css"), "text/css"))
			{
				this.m0009ea(p0.p0002a4, null, this.f00124f);
			}
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x000B2024 File Offset: 0x000B0224
		private void m0009e9(c0003d3 p0)
		{
			if (c0001c3.m000666(p0.m000b8f("type", "text/css"), "text/css") && c0001c3.m000666(p0.m000b8f("rel", ""), "stylesheet"))
			{
				string text = p0.m000b8f("href", "");
				if (text.Length > 0)
				{
					string text2 = this.m000a05(text);
					byte[] array = (byte[])this.f001255[text];
					string p = string.Empty;
					try
					{
						using (Stream stream = (array != null) ? new MemoryStream(array) : c0001c4.m000676(text2))
						{
							using (StreamReader streamReader = new StreamReader(stream))
							{
								p = streamReader.ReadToEnd();
							}
						}
					}
					catch (Exception ex)
					{
					}
					this.m0009ea(p, text2, c0001c4.m000674(text2));
				}
			}
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x000B2128 File Offset: 0x000B0328
		private void m0009ea(string p0, string p1, string p2)
		{
			if (p0.Length != 0)
			{
				if (this.f001256 == null)
				{
					this.f001256 = new c000340(this.f00012d.Document, this.f001255);
				}
				this.f001256.m0009ea(p0, p1, p2);
			}
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x000B2164 File Offset: 0x000B0364
		private void m0009eb()
		{
			if (this.f001256 != null)
			{
				this.f001256.m0009eb();
			}
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x000B217C File Offset: 0x000B037C
		private void m0009ec(c0003d3 p0)
		{
			if (this.m0009e1(p0, true))
			{
				for (int i = 0; i < p0.p0002ae.p000006; i++)
				{
					this.m0009ec(p0.p0002ae.get_p000013(i));
				}
				this.m0009e1(p0, false);
			}
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x000B21C4 File Offset: 0x000B03C4
		private bool m0009e1(c0003d3 p0, bool p1)
		{
			switch (p0.p0002ab)
			{
			case enum0003d1.f000a4b:
				return this.m0009ed(p0, p1);
			case enum0003d1.f000aba:
				if (p1)
				{
					this.m0009f0(p0 as c0003db);
				}
				return true;
			}
			return true;
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x000B220C File Offset: 0x000B040C
		private bool m0009ed(c0003d3 p0, bool p1)
		{
			bool result = this.m0009ee(p0, p1);
			if (p1 && this.f001256 != null)
			{
				Style style = this.f001256.m000a16(p0.p0000a1, p0.m000b8f("class", string.Empty));
				if (style != null)
				{
					if (style.Type == StyleType.Character)
					{
						this.f00012d.Font.Style = style;
					}
					else if (style.Type == StyleType.Paragraph)
					{
						this.f00012d.ParagraphFormat.Style = style;
					}
				}
			}
			return result;
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x000B228C File Offset: 0x000B048C
		private bool m0009ee(c0003d3 p0, bool p1)
		{
			string p0000a = p0.p0000a1;
			string key;
			switch (key = p0000a)
			{
			case "b":
			case "big":
			case "em":
			case "i":
			case "s":
			case "small":
			case "strike":
			case "strong":
			case "sub":
			case "sup":
			case "tt":
			case "u":
			case "span":
			case "font":
				this.m000a02(p0, p1);
				return true;
			case "a":
				this.m0009fe(p0, p1);
				return true;
			case "br":
				if (p1)
				{
					this.m000a00(p0);
				}
				return true;
			case "ul":
			case "ol":
				this.m000a01(p0, p1);
				return true;
			case "img":
				if (p1)
				{
					this.m000a04(p0);
				}
				return true;
			case "body":
				if (p1)
				{
					this.m0009ef(p0);
				}
				return true;
			case "p":
			case "h1":
			case "h2":
			case "h3":
			case "h4":
			case "h5":
			case "h6":
				this.m0009f9(p0, p1);
				return true;
			case "center":
				this.m0009fa(p0, p1);
				return true;
			case "div":
				this.m0009f7(p0, p1);
				return true;
			case "li":
				this.m0009f8(p0, p1);
				return true;
			case "pre":
				this.m0009fb(p0, p1);
				return true;
			case "hr":
				if (p1)
				{
					this.m000a08(p0);
				}
				return true;
			case "table":
			{
				bool isCentered = this.f001253.Count > 0 && (ParagraphAlignment)this.f001253.Peek() == ParagraphAlignment.Center;
				c000338 c = new c000338(this.f00012d, isCentered, this);
				bool p2 = this.f001251.Count == 0;
				this.f001251.Push(c);
				c.m0009db(p0, p2);
				this.f001251.Pop();
				return false;
			}
			case "th":
				this.m0009fd(p0, p1, true);
				return true;
			case "td":
				this.m0009fd(p0, p1, false);
				return true;
			case "head":
				return true;
			case "title":
				if (p1)
				{
					this.f00012d.Document.BuiltInDocumentProperties["Title"].Value = p0.p0002a4;
				}
				return false;
			case "meta":
				if (p1)
				{
					this.m0009ff(p0);
				}
				return false;
			case "base":
				if (p1)
				{
					this.f00124f = p0.m000b8f("href", "");
				}
				return false;
			case "script":
			case "style":
			case "link":
				return false;
			}
			return true;
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x000B26F8 File Offset: 0x000B08F8
		private void m0009ef(c0003d3 p0)
		{
			Color fillColor = Color.Empty;
			string text = c00033c.m000a09(p0);
			if (text.Length != 0)
			{
				Shading shading = new Shading();
				c0002a7 c0002a = new c0002a7(text);
				c0002c3 c0002c = c0002a.get_p000013("background-color");
				if (c0002c != null)
				{
					c0003b2.m000af2("background-color", c0002c, shading);
					fillColor = shading.ForegroundPatternColor;
				}
				else
				{
					c0002c3 c0002c2 = c0002a.get_p000013("background");
					if (c0002c2 != null)
					{
						c0003b2.m000af2("background", c0002c2, shading);
						fillColor = shading.ForegroundPatternColor;
					}
				}
			}
			if (fillColor.IsEmpty)
			{
				string text2 = p0.m000b8f("bgcolor", "");
				if (text2.Length != 0)
				{
					fillColor = c0003bf.m000b31(text2);
				}
			}
			if (!fillColor.IsEmpty)
			{
				Shape shape = new Shape(this.f00012d.Document, ShapeType.Rectangle);
				shape.Width = 0.0;
				shape.Height = 0.0;
				shape.FillColor = fillColor;
				shape.Filled = true;
				shape.StrokeWeight = 0.0;
				shape.Stroked = false;
				this.f00012d.Document.p00001e = shape;
				this.f00012d.Document.ViewOptions.DisplayBackgroundShape = true;
			}
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x000B2830 File Offset: 0x000B0A30
		private void m0009f0(c0003db p0)
		{
			if (!this.f001254)
			{
				bool p = this.f001250 || this.f00012d.IsAtStartOfParagraph || this.m0009f2();
				string p2 = c0003bf.m000b2f(p0.p00007c, p);
				if (c0001c3.m00064e(p2))
				{
					this.m0009f1();
					string text = c0003d5.m000bb3(p2);
					this.f00012d.Write(text);
					return;
				}
			}
			else
			{
				this.f00012d.Write(c0003d5.m000bb3(p0.p00007c));
			}
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x000B28AC File Offset: 0x000B0AAC
		private void m0009f1()
		{
			if (this.f001250)
			{
				this.m0009f3(null);
			}
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x000B28C0 File Offset: 0x000B0AC0
		private bool m0009f2()
		{
			Node currentNode = this.f00012d.CurrentNode;
			Paragraph currentParagraph = this.f00012d.CurrentParagraph;
			Run run = null;
			for (Node node = currentParagraph.FirstChild; node != currentNode; node = node.NextSibling)
			{
				if (node.NodeType == NodeType.Run)
				{
					run = (Run)node;
				}
			}
			bool result = false;
			if (run != null)
			{
				string text = run.GetText();
				if (c0001c3.m00064e(text))
				{
					char c = text[text.Length - 1];
					result = (c == ' ' || c == '\v' || c == '\f');
				}
			}
			return result;
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x000B2950 File Offset: 0x000B0B50
		private void m0009f3(c0003d3 p0)
		{
			this.f001250 = false;
			if (!this.f00012d.IsAtStartOfParagraph)
			{
				this.f00012d.InsertParagraph();
			}
			ParagraphAlignment paragraphAlignment = (this.f001253.Count > 0) ? ((ParagraphAlignment)this.f001253.Pop()) : ParagraphAlignment.Left;
			if (paragraphAlignment != ParagraphAlignment.Left || this.f00012d.ParagraphFormat.m000c47(1020))
			{
				this.f00012d.ParagraphFormat.Alignment = paragraphAlignment;
			}
			this.f001253.Push(paragraphAlignment);
			ParagraphAlignment alignment = this.f00012d.ParagraphFormat.Alignment;
			this.f00012d.ParagraphFormat.ClearFormatting();
			this.f00012d.ParagraphFormat.Alignment = alignment;
			string p = (p0 != null) ? p0.m000b8f("align", "") : "";
			if (c0001c3.m00064e(p))
			{
				this.f00012d.ParagraphFormat.Alignment = c0003bf.m000b33(p);
			}
			this.m0009f5();
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x000B2A4C File Offset: 0x000B0C4C
		private void m0009f4(c0003d3 p0)
		{
			if (p0.p0002b1)
			{
				this.f001250 = true;
			}
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x000B2A60 File Offset: 0x000B0C60
		private void m0009f5()
		{
			this.f00012d.ParagraphFormat.SpaceAfterAuto = true;
			this.f00012d.ParagraphFormat.SpaceAfter = 14.0;
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000B2A8C File Offset: 0x000B0C8C
		private void m0009f6()
		{
			this.f00012d.ParagraphFormat.SpaceAfterAuto = false;
			this.f00012d.ParagraphFormat.SpaceAfter = 0.0;
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x000B2AB8 File Offset: 0x000B0CB8
		private void m0009f7(c0003d3 p0, bool p1)
		{
			if (p1)
			{
				if (this.f001256 != null)
				{
					this.f001256.m000a17(p0.m000b8f("class", string.Empty), this.f00012d.CurrentSection.PageSetup);
				}
				this.m0009f3(p0);
				return;
			}
			this.m0009f4(p0);
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x000B2B0C File Offset: 0x000B0D0C
		private void m0009f8(c0003d3 p0, bool p1)
		{
			if (p1)
			{
				this.m0009f3(p0);
				if (this.p00026b != null)
				{
					this.p00026b.m000a0a(p0);
				}
				this.m0009fc(p0);
				return;
			}
			this.m0009f6();
			this.m0009f4(p0);
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x000B2B44 File Offset: 0x000B0D44
		private void m0009f9(c0003d3 p0, bool p1)
		{
			if (p1)
			{
				this.m0009f3(p0);
				this.f00012d.PushFont();
				string p0000a = p0.p0000a1;
				string key;
				switch (key = p0000a)
				{
				case "h1":
					this.f00012d.ParagraphFormat.StyleIdentifier = StyleIdentifier.Heading1;
					break;
				case "h2":
					this.f00012d.ParagraphFormat.StyleIdentifier = StyleIdentifier.Heading2;
					break;
				case "h3":
					this.f00012d.ParagraphFormat.StyleIdentifier = StyleIdentifier.Heading3;
					break;
				case "h4":
					this.f00012d.ParagraphFormat.StyleIdentifier = StyleIdentifier.Heading4;
					break;
				case "h5":
					this.f00012d.ParagraphFormat.StyleIdentifier = StyleIdentifier.Heading5;
					break;
				case "h6":
					this.f00012d.ParagraphFormat.StyleIdentifier = StyleIdentifier.Heading6;
					break;
				}
				this.m0009fc(p0);
				return;
			}
			this.f00012d.PopFont();
			this.m0009f4(p0);
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x000B2CA4 File Offset: 0x000B0EA4
		private void m0009fa(c0003d3 p0, bool p1)
		{
			if (p1)
			{
				this.f001253.Push(ParagraphAlignment.Center);
				this.m0009f3(p0);
				return;
			}
			this.m0009f4(p0);
			this.f001253.Pop();
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x000B2CD8 File Offset: 0x000B0ED8
		private void m0009fb(c0003d3 p0, bool p1)
		{
			if (p1)
			{
				this.f001254 = true;
				this.f00012d.PushFont();
				this.f00012d.Font.Name = "Courier New";
				this.m0009fc(p0);
				return;
			}
			this.f00012d.PopFont();
			this.f001254 = false;
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x000B2D2C File Offset: 0x000B0F2C
		private void m0009fc(c0003d3 p0)
		{
			c0003a6.m000ace(c00033c.m000a09(p0), this.f00012d.ParagraphFormat);
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x000B2D44 File Offset: 0x000B0F44
		private void m0009fd(c0003d3 p0, bool p1, bool p2)
		{
			if (this.f001251.Count > 0)
			{
				if (p1)
				{
					ParagraphAlignment paragraphAlignment = ParagraphAlignment.Left;
					if (p2)
					{
						this.f00012d.PushFont();
						this.f00012d.Bold = true;
						paragraphAlignment = ParagraphAlignment.Center;
					}
					if (!c0003bf.m000b3a(p0, ref paragraphAlignment))
					{
						c0003bf.m000b3a(p0.p0002ac, ref paragraphAlignment);
					}
					this.f001253.Push(paragraphAlignment);
					this.m0009f3(p0);
					return;
				}
				this.m0009f4(p0);
				this.f001253.Pop();
				if (p2)
				{
					this.f00012d.PopFont();
				}
				this.m0009f6();
			}
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x000B2DDC File Offset: 0x000B0FDC
		private void m0009fe(c0003d3 p0, bool p1)
		{
			string p2 = p0.m000b8f("href", "");
			string text = p0.m000b8f("name", "");
			if (!c0001c3.m00064e(text))
			{
				text = p0.m000b8f("id", "");
			}
			if (p1)
			{
				if (c0001c3.m00064e(p2))
				{
					string p3 = p0.m000b8f("target", "");
					this.f00012d.m000be7(p2, p3);
					this.f00012d.PushFont();
					this.f00012d.Font.Color = Color.Blue;
					this.f00012d.Font.Underline = Underline.Single;
				}
				if (c0001c3.m00064e(text))
				{
					this.f00012d.StartBookmark(text);
					return;
				}
			}
			else
			{
				if (c0001c3.m00064e(p2))
				{
					this.f00012d.PopFont();
					this.f00012d.m000be8();
				}
				if (c0001c3.m00064e(text))
				{
					this.f00012d.EndBookmark(text);
				}
			}
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x000B2ECC File Offset: 0x000B10CC
		private void m0009ff(c0003d3 p0)
		{
			string p = p0.m000b8f("name", "");
			string value = p0.m000b8f("content", "");
			if (c0001c3.m000666(p, "description"))
			{
				this.f00012d.Document.BuiltInDocumentProperties["Subject"].Value = value;
				return;
			}
			if (c0001c3.m000666(p, "keywords"))
			{
				this.f00012d.Document.BuiltInDocumentProperties["Keywords"].Value = value;
			}
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000B2F58 File Offset: 0x000B1158
		private void m000a00(c0003d3 p0)
		{
			c0002a7 c0002a = new c0002a7(c00033c.m000a09(p0));
			string text = c0002a.m000129("page-break-before").ToLower();
			BreakType breakType;
			if (c0001c3.m000666(c0002a.m000129("mso-break-type"), "section-break"))
			{
				string a;
				if ((a = text) != null)
				{
					if (a == "always")
					{
						breakType = BreakType.SectionBreakNewPage;
						goto IL_B8;
					}
					if (a == "left")
					{
						breakType = BreakType.SectionBreakEvenPage;
						goto IL_B8;
					}
					if (a == "right")
					{
						breakType = BreakType.SectionBreakOddPage;
						goto IL_B8;
					}
				}
				breakType = (c0001c3.m000666(c0002a.m000129("mso-column-break-before"), "always") ? BreakType.SectionBreakNewColumn : BreakType.SectionBreakContinuous);
			}
			else
			{
				breakType = ((text == "always") ? BreakType.PageBreak : (c0001c3.m000666(c0002a.m000129("mso-column-break-before"), "always") ? BreakType.ColumnBreak : BreakType.LineBreak));
			}
			IL_B8:
			this.f00012d.InsertBreak(breakType);
			this.f001250 = false;
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000B3030 File Offset: 0x000B1230
		private void m000a01(c0003d3 p0, bool p1)
		{
			if (p1)
			{
				this.f001252.Push(new c00033f(this.f00012d, p0, this.f001252.Count));
				return;
			}
			this.f001252.Pop();
			if (this.f001252.Count == 0)
			{
				this.m0009f5();
			}
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x000B3084 File Offset: 0x000B1284
		private void m000a02(c0003d3 p0, bool p1)
		{
			if (p1)
			{
				this.f00012d.PushFont();
				string p0000a = p0.p0000a1;
				string key;
				switch (key = p0000a)
				{
				case "b":
				case "strong":
					this.f00012d.Bold = true;
					break;
				case "em":
				case "i":
					this.f00012d.Italic = true;
					break;
				case "s":
				case "strike":
					this.f00012d.Font.StrikeThrough = true;
					break;
				case "sub":
					this.f00012d.Font.Subscript = true;
					break;
				case "sup":
					this.f00012d.Font.Superscript = true;
					break;
				case "tt":
					this.f00012d.Font.Name = "Courier New";
					break;
				case "u":
					this.f00012d.Underline = Underline.Single;
					break;
				case "big":
					this.f00012d.Font.Size = this.f00012d.Font.Size * 1.15;
					break;
				case "small":
					this.f00012d.Font.Size = this.f00012d.Font.Size * 0.85;
					break;
				case "font":
					this.m000a03(p0);
					break;
				}
				c0003b4.m000b01(c00033c.m000a09(p0), this.f00012d.Font);
				return;
			}
			this.f00012d.PopFont();
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x000B32DC File Offset: 0x000B14DC
		private void m000a03(c0003d3 p0)
		{
			string text = p0.m000b8f("size", "");
			int num;
			if (c0001c3.m000657(text, out num))
			{
				if (text.IndexOfAny(c00033c.f001257) >= 0)
				{
					num += 3;
				}
				this.f00012d.Font.Size = c0003bf.m000b30(num);
			}
			string text2 = p0.m000b8f("face", "");
			if (c0001c3.m00064e(text2))
			{
				this.f00012d.Font.Name = text2;
			}
			string p = p0.m000b8f("color", "");
			if (c0001c3.m00064e(p))
			{
				this.f00012d.Font.Color = c0003bf.m000b31(p);
			}
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x000B3388 File Offset: 0x000B1588
		private void m000a04(c0003d3 p0)
		{
			string text = p0.m000b8f("src", "");
			byte[] array = (byte[])this.f001255[text];
			Shape shape;
			if (array != null)
			{
				shape = this.f00012d.InsertImage(array);
			}
			else
			{
				try
				{
					string fileName = this.m000a05(text);
					shape = this.f00012d.InsertImage(fileName);
					this.m000a06(text, shape.ImageData.ImageBytes);
				}
				catch (Exception)
				{
					using (Stream stream = c0001c3.m000649())
					{
						shape = this.f00012d.InsertImage(stream);
						this.m000a06(text, shape.ImageData.ImageBytes);
					}
				}
			}
			int num;
			if (c00033c.m000a07(p0.m000b8f("width", ""), out num))
			{
				shape.m001379(ConvertUtil.PixelToPoint((double)num));
			}
			int num2;
			if (c00033c.m000a07(p0.m000b8f("height", ""), out num2))
			{
				shape.m00137b(ConvertUtil.PixelToPoint((double)num2));
			}
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x000B3498 File Offset: 0x000B1698
		private string m000a05(string p0)
		{
			p0 = c0001c4.m000679(p0);
			if (!c0001c4.m00066c(p0))
			{
				return c0001c4.m000673(this.f00124f, p0);
			}
			return p0;
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000B34B8 File Offset: 0x000B16B8
		internal void m000a06(string p0, byte[] p1)
		{
			this.f001255[p0] = p1;
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x000B34C8 File Offset: 0x000B16C8
		private static bool m000a07(string p0, out int p1)
		{
			p1 = 0;
			c0001b8 c0001b = c0003bf.m000b3d(p0);
			if (c0001b == null)
			{
				return false;
			}
			switch (c0001b.p00000a)
			{
			case enum0001bb.f0000e3:
				return false;
			case enum0001bb.f000922:
				return false;
			case enum0001bb.f000923:
				p1 = c00026e.m0007f7(c0001b.p0004a2);
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x000B3518 File Offset: 0x000B1718
		private void m000a08(c0003d3 p0)
		{
			Shape shape = Shape.m00140c(this.f00012d.Document);
			c0002a7 c0002a = new c0002a7(c00033c.m000a09(p0));
			c0002c3 c0002c = c0002a.get_p000013("width");
			if (c0002c == null)
			{
				string text = p0.m000b8f("width", string.Empty);
				if (text.Length != 0)
				{
					c0002c = c0002c3.m000171("width", text);
				}
			}
			if (c0002c != null)
			{
				if (c0002c.p0001e8 == enum0002bf.f000ecb)
				{
					shape.p0006cc.m00069d(c0002c.m00071d());
					shape.m001379((double)this.f00012d.CurrentSection.PageSetup.p000239 * shape.p0006cc.p00014d / 100.0);
				}
				else
				{
					double num = c0002c.m000031(enum0002be.f000ec5);
					if (num >= 0.0)
					{
						shape.m001379(num);
						shape.p0006cc.p00014d = 0.0;
					}
				}
			}
			c0002c3 c0002c2 = c0002a.get_p000013("height");
			if (c0002c2 == null)
			{
				string text2 = p0.m000b8f("size", string.Empty);
				if (text2.Length != 0)
				{
					c0002c2 = c0002c3.m000171("height", text2);
				}
			}
			if (c0002c2 != null && c0002c2.p0001e8 != enum0002bf.f000ecb)
			{
				double num2 = c0002c2.m000031(enum0002be.f000ec5);
				if (num2 >= 0.0)
				{
					shape.m00137b(num2);
				}
			}
			string text3 = c0002a.m000129("text-align");
			if (text3.Length == 0)
			{
				text3 = p0.m000b8f("align", string.Empty);
			}
			shape.p0006cc.p00014c = c0003bf.m000b37(text3);
			c0002c3 c0002c3 = c0002a.get_p000013("border");
			if (c0002c3 != null)
			{
				c0002c2 c0002c4 = c0002c3.m0008dc();
				shape.p0006cc.p00014a = (c0002c4 != null && c0002c4.Count == 1 && c0001c3.m000666(c0002c4.get_p000013(0).m000017(), "none"));
			}
			else
			{
				shape.p0006cc.p00014a = (p0.p0002b2.get_p000013("noshade") != null);
			}
			c0002c3 c0002c5 = c0002a.get_p000013("color");
			if (c0002c5 != null)
			{
				if (c0002c5.p0001e8 == enum0002bf.f0008dd)
				{
					shape.FillColor = c0002c5.m0008de();
				}
			}
			else
			{
				Color empty = Color.Empty;
				if (c0003bf.m000b10(p0, "color", ref empty))
				{
					shape.FillColor = empty;
				}
			}
			this.m0009f1();
			this.f00012d.InsertNode(shape);
			this.m0009f6();
			this.f001250 = true;
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060021C5 RID: 8645 RVA: 0x000B3774 File Offset: 0x000B1974
		private c000338 p00026a
		{
			get
			{
				if (this.f001251.Count <= 0)
				{
					return null;
				}
				return this.f001251.Peek() as c000338;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060021C6 RID: 8646 RVA: 0x000B3798 File Offset: 0x000B1998
		private c00033f p00026b
		{
			get
			{
				if (this.f001252.Count <= 0)
				{
					return null;
				}
				return this.f001252.Peek() as c00033f;
			}
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000B37BC File Offset: 0x000B19BC
		internal static string m000a09(c0003d3 p0)
		{
			return c000340.m000a1c(p0.m000b8f("style", string.Empty));
		}

		// Token: 0x04001D36 RID: 7478
		private const int f00124e = 3;

		// Token: 0x04001D37 RID: 7479
		private DocumentBuilder f00012d;

		// Token: 0x04001D38 RID: 7480
		private string f00124f;

		// Token: 0x04001D39 RID: 7481
		private bool f001250;

		// Token: 0x04001D3A RID: 7482
		private readonly Stack f001251 = new Stack();

		// Token: 0x04001D3B RID: 7483
		private readonly Stack f001252 = new Stack();

		// Token: 0x04001D3C RID: 7484
		private readonly Stack f001253 = new Stack();

		// Token: 0x04001D3D RID: 7485
		private bool f001254;

		// Token: 0x04001D3E RID: 7486
		private readonly Hashtable f001255 = new Hashtable();

		// Token: 0x04001D3F RID: 7487
		private c000340 f001256;

		// Token: 0x04001D40 RID: 7488
		private static readonly char[] f001257 = new char[]
		{
			'+',
			'-'
		};
	}
}
