using System;
using System.Collections;
using System.Drawing;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS042;
using Aspose.Words.NS044;
using Aspose.Words.NS047;
using Aspose.Words.NS055;
using Aspose.Words.Tables;

namespace Aspose.Words.NS049
{
	// Token: 0x0200041E RID: 1054
	internal class c0003c0 : DocumentVisitor, i000218, i000219, i00021a
	{
		// Token: 0x060025B1 RID: 9649 RVA: 0x000CF044 File Offset: 0x000CD244
		void i000218.m0006fa(c000216 p0)
		{
			this.m0006fa(p0.f000ade, p0.f000a71, p0.f000adf, false);
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x000CF060 File Offset: 0x000CD260
		internal void m0006fa(Document p0, Stream p1, string p2, bool p3)
		{
			this.f0004d9 = p0;
			this.f001ce1 = p2;
			this.f001ef4 = p3;
			c00007f.m000146(p0);
			SaveOptions saveOptions = p0.SaveOptions;
			this.f00012d = new c0003bd(p1, saveOptions.HtmlExportEncoding, saveOptions.ExportPrettyFormat);
			this.f0019de = new Stack();
			this.f0019e8 = c0004dc.m000caa(p0);
			this.f001eef = new c0003ac(this);
			this.f001ef0 = new c0003ae(this);
			this.f0017ac = new c000222(this);
			this.f001ef2 = new c0003ab();
			switch (saveOptions.HtmlExportCssStyleSheetType)
			{
			case CssStyleSheetType.Inline:
				this.f001ef3 = new c0003b1(this);
				break;
			case CssStyleSheetType.Embedded:
				this.f001ef3 = new c0003b6(this);
				break;
			case CssStyleSheetType.External:
				this.f001ef3 = new c0003b9(this);
				break;
			default:
				throw new InvalidOperationException("Unknown CSS style sheet type.");
			}
			this.f0019dd = new c000153(p2, this.f001ef4 ? this : null, saveOptions.HtmlExportImagesFolder, saveOptions.HtmlExportImagesFolderAlias, saveOptions.p000337, "Image file cannot be written to disk. When saving the document to a stream either HtmlExportImagesFolder should be specified or custom streams should be provided via HtmlExportImageSaving event handler. Please see documentation for details.");
			if (saveOptions.HtmlExportXhtmlTransitional)
			{
				this.f00012d.p000185.WriteStartDocument(false);
				this.f00012d.p000185.WriteDocType("html", saveOptions.p000337 ? "-//W3C//DTD XHTML 1.1//EN" : "-//W3C//DTD XHTML 1.0 Transitional//EN", saveOptions.p000337 ? "http://www.w3.org/TR/xhtml11/DTD/xhtml11.dtd" : "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd", null);
				this.f00012d.m000708("html");
				this.f00012d.m000710("xmlns", "http://www.w3.org/1999/xhtml");
			}
			else
			{
				this.f00012d.m000708("html");
			}
			if (saveOptions.HtmlExportDocumentProperties)
			{
				this.f00012d.m000710("xmlns:o", "urn:schemas-microsoft-com:office:office");
			}
			this.m001359();
			this.m00135a();
			this.f00012d.m00070a();
			if (saveOptions.HtmlExportXhtmlTransitional)
			{
				this.f00012d.p000185.WriteEndDocument();
			}
			this.f00012d.p000185.Flush();
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x000CF25C File Offset: 0x000CD45C
		private void m001359()
		{
			this.f00012d.m000708("head");
			this.f00012d.m000708("meta");
			this.f00012d.m000710("http-equiv", "Content-Type");
			SaveOptions saveOptions = this.f0004d9.SaveOptions;
			string arg = c0001c3.m00064e(saveOptions.p000335) ? saveOptions.p000335 : "text/html";
			this.f00012d.m000710("content", string.Format("{0}; charset={1}", arg, saveOptions.HtmlExportEncoding.HeaderName));
			this.f00012d.m000709();
			this.f00012d.m000708("meta");
			this.f00012d.m000710("http-equiv", "Content-Style-Type");
			this.f00012d.m000710("content", "text/css");
			this.f00012d.m000709();
			this.f00012d.m000b2e("description", this.f0004d9.BuiltInDocumentProperties.Subject);
			this.f00012d.m000b2e("keywords", this.f0004d9.BuiltInDocumentProperties.Keywords);
			if (saveOptions.p000333)
			{
				this.f00012d.m000b2e("generator", "Aspose.Words for .NET 6.5.0.0");
			}
			this.f00012d.m000708("title");
			this.f00012d.m00070f(this.f0004d9.BuiltInDocumentProperties.Title);
			this.f00012d.m00070a();
			this.f001ef3.m000799();
			if (saveOptions.HtmlExportDocumentProperties)
			{
				this.f00012d.m00070b("\r\n<!--[if gte mso 9]><xml>\r\n");
				c00015c.m000476(this.f0004d9, this.f00012d, true);
				this.f00012d.m00070b("\r\n</xml><![endif]-->\r\n");
			}
			this.f00012d.m00070a();
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x000CF420 File Offset: 0x000CD620
		private void m00135a()
		{
			this.f00012d.m000708("body");
			this.m00135b();
			for (Node node = this.f0004d9.FirstChild; node != null; node = node.NextSibling)
			{
				this.m000daf((Section)node);
			}
			this.f001ef0.m000aed();
			this.f00012d.m00070a();
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x000CF480 File Offset: 0x000CD680
		private void m00135b()
		{
			if (this.f0004d9.ViewOptions.DisplayBackgroundShape)
			{
				Shape p00001e = this.f0004d9.p00001e;
				if (p00001e != null && p00001e.Filled)
				{
					c0002a7 c0002a = new c0002a7();
					c0002a.m0008a8("background", p00001e.FillColor);
					this.f00012d.m000710("style", c0002a.m0008a9(this.f0004d9.SaveOptions.ExportPrettyFormat));
				}
			}
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x000CF4F4 File Offset: 0x000CD6F4
		private void m000daf(Section p0)
		{
			if (!p0.p0002fe && !this.f0004d9.SaveOptions.p000337)
			{
				this.f00012d.m000708("br");
				c0002a7 c0002a = new c0002a7();
				c0003c2.m000b4e(p0.PageSetup.SectionStart, c0002a);
				this.f00012d.m000710("style", c0002a.m0008a9(this.f0004d9.SaveOptions.ExportPrettyFormat));
				this.f00012d.m000709();
			}
			this.f00012d.m000708("div");
			this.f001ef3.m000b3e(p0);
			bool htmlExportHeadersFooters = this.f0004d9.SaveOptions.HtmlExportHeadersFooters;
			if (htmlExportHeadersFooters)
			{
				this.m0008b5(p0, HeaderFooterType.HeaderPrimary);
			}
			if (p0.Body != null)
			{
				this.m000de6(p0.Body);
			}
			if (htmlExportHeadersFooters)
			{
				this.m0008b5(p0, HeaderFooterType.FooterPrimary);
			}
			this.f00012d.m00070a();
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x000CF5D8 File Offset: 0x000CD7D8
		private void m0008b5(Section p0, HeaderFooterType p1)
		{
			HeaderFooter headerFooter = p0.HeadersFooters[p1];
			if (headerFooter != null)
			{
				this.m000de6(headerFooter);
			}
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x000CF5FC File Offset: 0x000CD7FC
		private void m000de6(Story p0)
		{
			p0.Accept(this);
			this.f001eef.m000aea();
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x000CF614 File Offset: 0x000CD814
		public override VisitorAction VisitParagraphStart(Paragraph para)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (!para.HasChildNodes && para.IsEndOfSection && !para.IsEndOfDocument && !para.ParentStory.p0001f7)
			{
				return VisitorAction.SkipThisNode;
			}
			if (para.p000616)
			{
				Shape shape = para.FirstChild as Shape;
				if (shape != null && shape.IsHorizontalRule)
				{
					shape.Accept(this);
					return VisitorAction.SkipThisNode;
				}
				Run run = para.LastChild as Run;
				if (run != null)
				{
					string text = run.Text;
					int length = text.Length;
					if (length != 0 && c0001c3.m000662(text))
					{
						Paragraph paragraph = (Paragraph)para.Clone(true);
						string text2 = ControlChar.NonBreakingSpace;
						if (length > 1)
						{
							text2 += new string(' ', length - 1);
						}
						((Run)paragraph.FirstChild).Text = text2;
						paragraph.Accept(this);
						return VisitorAction.SkipThisNode;
					}
				}
			}
			c00028a c00028a = para.m000c26(true);
			bool flag = this.f001eef.m000ae7(para);
			if (flag)
			{
				this.f001eef.m000ae9(para, c00028a);
			}
			else
			{
				this.f001eef.m000aea();
				this.f00012d.m000708(c0003c0.m001364(c00028a.p0002ee));
				this.m001366(false, para);
				this.f001ef3.m000b3f(para, false);
			}
			this.f001ef0.m000af1();
			return VisitorAction.Continue;
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x000CF760 File Offset: 0x000CD960
		public override VisitorAction VisitParagraphEnd(Paragraph para)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			this.f0017ac.m000725(para);
			this.f00012d.m00070a();
			return VisitorAction.Continue;
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x000CF784 File Offset: 0x000CD984
		public override VisitorAction VisitRun(Run run)
		{
			if (!base.p0002da)
			{
				this.f0017ac.m00071f(run);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x000CF79C File Offset: 0x000CD99C
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			string text = specialChar.GetText();
			if (text != ControlChar.f00159c && text != ControlChar.f00159d)
			{
				this.f0017ac.m00071f(specialChar);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x000CF7E4 File Offset: 0x000CD9E4
		public override VisitorAction VisitCommentStart(Comment comment)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			Paragraph parentParagraph = comment.ParentParagraph;
			if (parentParagraph != null)
			{
				this.VisitParagraphEnd(parentParagraph);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x000CF810 File Offset: 0x000CDA10
		public override VisitorAction VisitCommentEnd(Comment comment)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			Paragraph parentParagraph = comment.ParentParagraph;
			if (parentParagraph != null)
			{
				this.VisitParagraphStart(parentParagraph);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x000CF83C File Offset: 0x000CDA3C
		void i000219.m0006fb(Font p0, string p1, enum0001bd p2)
		{
			this.m00135c(p0, p1, p2, true, true);
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x000CF84C File Offset: 0x000CDA4C
		void i000219.m0006fc(Font p0)
		{
			this.m000701(p0);
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x000CF858 File Offset: 0x000CDA58
		void i000219.m0006fd(Font p0)
		{
			this.f00012d.m00070b("<br/>");
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x000CF86C File Offset: 0x000CDA6C
		void i000219.m0006fe(Font p0)
		{
			if (this.f0019de.Count == 0)
			{
				this.f00012d.m00070b("<br style=\"page-break-before:always; clear:both\"/>");
			}
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x000CF88C File Offset: 0x000CDA8C
		void i000219.m0006ff(Font p0)
		{
			if (this.f0019de.Count == 0)
			{
				this.f00012d.m00070b("<br style=\"mso-column-break-before:always; clear:both\"/>");
			}
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x000CF8AC File Offset: 0x000CDAAC
		void i000219.m000700(Font p0)
		{
			this.m00135c(p0, "\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0 ", enum0001bd.f000930, false, true);
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000CF8C0 File Offset: 0x000CDAC0
		public void m000701(Font p0)
		{
			this.m00135c(p0, "&#xa0;", enum0001bd.f000930, false, false);
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000CF8D4 File Offset: 0x000CDAD4
		void i000219.m000702(Font p0)
		{
			this.m00135c(p0, "&#x2011;", enum0001bd.f000930, false, false);
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x000CF8E8 File Offset: 0x000CDAE8
		void i000219.m000703(Font p0)
		{
			this.m00135c(p0, "&#xad;", enum0001bd.f000930, false, false);
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000CF8FC File Offset: 0x000CDAFC
		private void m00135c(Font p0, string p1, enum0001bd p2, bool p3, bool p4)
		{
			this.f00012d.m00070b("<span");
			this.f001ef3.m000b40(p0, p2, p4);
			this.f00012d.m00070b(">");
			p1 = this.f001ef2.m000ae5(p1);
			if (p3)
			{
				this.f00012d.m00070f(p1);
			}
			else
			{
				this.f00012d.m00070b(p1);
			}
			this.f00012d.m00070b("</span>");
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x000CF974 File Offset: 0x000CDB74
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			if (!base.p0002da)
			{
				Field field = (Field)this.f0019e8[fieldStart];
				if (field != null)
				{
					FieldType fieldType = fieldStart.FieldType;
					if (fieldType != FieldType.FieldMacroButton)
					{
						if (fieldType != FieldType.FieldSymbol)
						{
							if (fieldType == FieldType.FieldHyperlink)
							{
								c0004d1 c0004d = (c0004d1)field;
								this.m000db9(c0004d.p000364, c0004d.p000138, false);
							}
						}
						else
						{
							this.f0017ac.m000724(field);
						}
					}
					else
					{
						this.f0017ac.m000723(field);
					}
				}
			}
			base.m000bf7();
			return VisitorAction.Continue;
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x000CF9F4 File Offset: 0x000CDBF4
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			if (!this.m000eb3(fieldSeparator.FieldType))
			{
				base.m000bf8();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x000CFA0C File Offset: 0x000CDC0C
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			if (fieldEnd.HasSeparator)
			{
				if (this.m000eb3(fieldEnd.FieldType))
				{
					base.m000bf8();
				}
			}
			else
			{
				base.m000bf8();
			}
			if (!base.p0002da)
			{
				FieldType fieldType = fieldEnd.FieldType;
				if (fieldType == FieldType.FieldHyperlink)
				{
					this.m000dba();
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x000CFA58 File Offset: 0x000CDC58
		public override VisitorAction VisitFormField(FormField formField)
		{
			FieldType type = formField.Type;
			switch (type)
			{
			case FieldType.FieldFormTextInput:
				if (!this.f0004d9.SaveOptions.HtmlExportTextInputFormFieldAsText)
				{
					this.f00012d.m000708("input");
					this.f00012d.m000710("type", "text");
					this.f00012d.m000710("name", formField.Name);
					if (formField.MaxLength != 0)
					{
						this.f00012d.m000b2c("maxlength", formField.MaxLength);
					}
					this.f00012d.m000710("value", formField.Result);
					this.f00012d.m000709();
				}
				break;
			case FieldType.FieldFormCheckBox:
				if (this.f0004d9.SaveOptions.p000337)
				{
					string arg = formField.Checked ? "&#xfd;" : "&#x6f;";
					this.f00012d.m00070b(string.Format("<span style=\"font:{0}pt Wingdings\">{1}</span>", formField.Font.Size, arg));
				}
				else
				{
					this.f00012d.m000708("input");
					this.f00012d.m000710("type", "checkbox");
					this.f00012d.m000710("name", formField.Name);
					if (formField.Checked)
					{
						this.f00012d.m000710("checked", "checked");
					}
					this.f00012d.m000709();
				}
				break;
			default:
				if (type != FieldType.FieldFormDropDown)
				{
					throw new InvalidOperationException(string.Intern("Unknown form field type."));
				}
				if (this.f0004d9.SaveOptions.p000337)
				{
					string p0006d = formField.p0006d8;
					if (p0006d.Length != 0)
					{
						this.m00135c(formField.Font, p0006d, enum0001bd.f000930, false, true);
					}
				}
				else
				{
					this.f00012d.m000708("select");
					this.f00012d.m000710("name", formField.Name);
					for (int i = 0; i < formField.DropDownItems.Count; i++)
					{
						this.f00012d.m000708("option");
						if (i == formField.DropDownSelectedIndex)
						{
							this.f00012d.m000710("selected", "selected");
						}
						this.f00012d.m00070f(formField.DropDownItems[i]);
						this.f00012d.m00070a();
					}
					this.f00012d.m00070a();
				}
				break;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x000CFCC0 File Offset: 0x000CDEC0
		public override VisitorAction VisitBookmarkStart(BookmarkStart bookmarkStart)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			this.m001365(bookmarkStart.Name);
			return VisitorAction.Continue;
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x000CFCDC File Offset: 0x000CDEDC
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			return this.f001ef0.m000aef(footnote);
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x000CFCEC File Offset: 0x000CDEEC
		public override VisitorAction VisitFootnoteEnd(Footnote footnote)
		{
			return this.f001ef0.m000af0(footnote);
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x000CFCFC File Offset: 0x000CDEFC
		public override VisitorAction VisitGroupShapeStart(GroupShape group)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (group.IsTopLevel && group.HasChildNodes)
			{
				Paragraph parentParagraph = group.ParentParagraph;
				if (parentParagraph != null)
				{
					this.VisitParagraphEnd(parentParagraph);
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x000CFD38 File Offset: 0x000CDF38
		public override VisitorAction VisitGroupShapeEnd(GroupShape group)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (group.IsTopLevel && group.HasChildNodes)
			{
				Paragraph parentParagraph = group.ParentParagraph;
				if (parentParagraph != null)
				{
					this.VisitParagraphStart(parentParagraph);
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000CFD74 File Offset: 0x000CDF74
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			bool flag = false;
			if (shape.IsTopLevel && shape.HasChildNodes)
			{
				Paragraph parentParagraph = shape.ParentParagraph;
				if (parentParagraph != null)
				{
					flag = true;
					this.VisitParagraphEnd(parentParagraph);
				}
			}
			if (shape.HasImage)
			{
				if (!flag && !shape.IsInline)
				{
					this.f00012d.m00070b("<br/>");
				}
				this.m0007c5(shape);
			}
			else if (shape.IsHorizontalRule)
			{
				this.f001eef.m000aea();
				this.m00135e(shape);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000CFDF8 File Offset: 0x000CDFF8
		public override VisitorAction VisitShapeEnd(Shape shape)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			bool flag = false;
			if (shape.IsTopLevel && shape.HasChildNodes)
			{
				Paragraph parentParagraph = shape.ParentParagraph;
				if (parentParagraph != null)
				{
					flag = true;
					this.VisitParagraphStart(parentParagraph);
				}
			}
			if (!flag && shape.CanHaveImage && !shape.IsInline)
			{
				this.f00012d.m00070b("<br/>");
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x000CFE5C File Offset: 0x000CE05C
		private void m0007c5(Shape p0)
		{
			if (p0.p00062d)
			{
				this.m000db9(p0.HRef, p0.Target, false);
			}
			this.f00012d.m000708("img");
			if (this.f001a05 == null)
			{
				this.f001a05 = new c000152();
				SaveOptions saveOptions = this.f0004d9.SaveOptions;
				this.f001a05.f0006e2 = saveOptions.HtmlExportMetafileAsRaster;
				this.f001a05.f0006e3 = saveOptions.HtmlExportScaleImageToShapeSize;
				this.f001a05.f0006e4 = saveOptions.HtmlExportImageResolution;
				if (!this.f001ef4)
				{
					this.f001a05.f0006e5 = saveOptions.m000c54();
				}
			}
			SizeF sizeInPoints = p0.SizeInPoints;
			string p = this.f0019dd.m0003ec(p0, this.f001a05, sizeInPoints, Color.Empty);
			this.f00012d.m000710("src", this.f0019dd.m0003f3(p));
			this.f00012d.m000b2c("width", c00026e.m0007f7((double)sizeInPoints.Width));
			this.f00012d.m000b2c("height", c00026e.m0007f7((double)sizeInPoints.Height));
			this.f00012d.m000710("alt", p0.AlternativeText);
			this.f001ef3.m000b42(p0.ImageData.Borders);
			this.f00012d.m000709();
			if (p0.p00062d)
			{
				this.m000dba();
			}
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x000CFFBC File Offset: 0x000CE1BC
		internal string m00135d(Shape p0, double p1)
		{
			float num = (float)p1;
			SizeF sizeInPoints = p0.SizeInPoints;
			float num2 = num / sizeInPoints.Height;
			float width = sizeInPoints.Width * num2;
			SizeF p2 = new SizeF(width, num);
			if (this.f001a06 == null)
			{
				this.f001a06 = new c000152();
				SaveOptions saveOptions = this.f0004d9.SaveOptions;
				this.f001a06.f0006e2 = saveOptions.HtmlExportMetafileAsRaster;
				this.f001a06.f0006e3 = true;
				this.f001a06.f0006e4 = saveOptions.HtmlExportImageResolution;
				if (!this.f001ef4)
				{
					this.f001a06.f0006e5 = saveOptions.m000c54();
				}
			}
			string p3 = this.f0019dd.m0003ec(p0, this.f001a06, p2, Color.Empty);
			return this.f0019dd.m0003f3(p3);
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000D0084 File Offset: 0x000CE284
		private void m00135e(Shape p0)
		{
			c0002a7 c0002a = new c0002a7();
			if (p0.p0006cc.p00014d != 0.0)
			{
				c0002a.m0008a6("width", p0.p0006cc.p00014d);
			}
			else
			{
				c0002a.m0008a7("width", (double)c00026e.m0007f7(p0.Width), enum0002be.f000ec7);
			}
			c0002a.m0008a7("height", (double)c00026e.m0007f7(p0.Height), enum0002be.f000ec7);
			c0002a.m0008a2("text-align", c0003bf.m000b38(p0.p0006cc.p00014c));
			if (p0.p0006cc.p00014a)
			{
				c0002a.m0008a2("border", "none");
				c0002a.m0008a8("color", p0.FillColor);
			}
			this.m001360(c0002a.m0008a9(this.f0004d9.SaveOptions.ExportPrettyFormat));
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x000D015C File Offset: 0x000CE35C
		internal void m00135f()
		{
			this.m001360("width:33%; height:1px; text-align:left");
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x000D016C File Offset: 0x000CE36C
		private void m001360(string p0)
		{
			this.f00012d.m000708("hr");
			this.f00012d.m000710("style", p0);
			this.f00012d.m000709();
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x000D019C File Offset: 0x000CE39C
		public override VisitorAction VisitTableStart(Table table)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (table.FirstRow == null)
			{
				return VisitorAction.SkipThisNode;
			}
			this.f001eef.m000aea();
			this.f0019de.Push(new c000363(table, true, false));
			this.p0003d9.m000a1d();
			this.m001361(table);
			return VisitorAction.Continue;
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x000D01F0 File Offset: 0x000CE3F0
		public override VisitorAction VisitTableEnd(Table table)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			this.m001362();
			this.f00012d.m00070a();
			this.f0019de.Pop();
			return VisitorAction.Continue;
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x000D021C File Offset: 0x000CE41C
		private void m001361(Table p0)
		{
			this.f00012d.m000708("table");
			this.f00012d.m000b2c("cellspacing", 0);
			this.f00012d.m000b2c("cellpadding", 0);
			double p = c00026e.m000806(Math.Max(this.p0003d9.m000a23(0), 0));
			this.f001ef3.m000b43(p0, p);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x000D0280 File Offset: 0x000CE480
		private void m001362()
		{
			if (!this.p0003d9.p000270)
			{
				return;
			}
			this.f00012d.m00070b("<!--[if !supportMisalignedColumns]>");
			this.f00012d.m000708("tr");
			this.f00012d.m000710("style", "height:0pt");
			for (int i = 0; i < this.p0003d9.p0000b9; i++)
			{
				this.f00012d.m000708("td");
				this.f00012d.m000710("style", string.Format("width:{0}pt; border:none", c00026e.m000806(this.p0003d9.m000a21(i))));
				this.f00012d.m00070a();
			}
			this.f00012d.m00070a();
			this.f00012d.m00070b("<![endif]-->");
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x000D034C File Offset: 0x000CE54C
		public override VisitorAction VisitRowStart(Row row)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			bool p0006aa = row.p0000ba.p0006aa;
			Row row2 = row.PreviousSibling as Row;
			if (p0006aa)
			{
				if (row2 == null)
				{
					this.f00012d.m000708("thead");
				}
				else if (!row2.p0000ba.p0006aa)
				{
					this.m001362();
					if (this.p0003d9.p000271)
					{
						this.f00012d.m00070a();
					}
					this.f00012d.m00070a();
					this.m001361(row.ParentTable);
					this.f00012d.m000708("thead");
				}
				this.p0003d9.p000271 = true;
			}
			else if (this.p0003d9.p000271 && row2 != null && row2.p0000ba.p0006aa)
			{
				this.f00012d.m000708("tbody");
			}
			this.f00012d.m000708("tr");
			this.f001ef3.m000b44(row);
			this.p0003d9.m000a1f();
			while (this.p0003d9.p00026f != null && this.p0003d9.p00026f.p000274)
			{
				this.m0003c2(this.p0003d9.p00026f, p0006aa);
				this.m0003c3();
				this.p0003d9.m000a20();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x000D0490 File Offset: 0x000CE690
		public override VisitorAction VisitRowEnd(Row row)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			bool p0006aa = row.p0000ba.p0006aa;
			while (this.p0003d9.p00026f != null)
			{
				if (!this.p0003d9.p00026f.p000274)
				{
					throw new InvalidOperationException(string.Intern("Expected pad cells only."));
				}
				this.m0003c2(this.p0003d9.p00026f, p0006aa);
				this.m0003c3();
				this.p0003d9.m000a20();
			}
			this.f00012d.m00070a();
			Row row2 = row.NextSibling as Row;
			if (p0006aa)
			{
				if (row2 == null || !row2.p0000ba.p0006aa)
				{
					this.f00012d.m00070a();
				}
			}
			else if (row2 == null && this.p0003d9.p000271)
			{
				this.f00012d.m00070a();
			}
			this.p0003d9.m000a1e();
			return VisitorAction.Continue;
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x000D0568 File Offset: 0x000CE768
		public override VisitorAction VisitCellStart(Cell cell)
		{
			if (cell.p000180.p0006b2)
			{
				return VisitorAction.SkipThisNode;
			}
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (cell.p000180.p0000e9 == 0)
			{
				return VisitorAction.SkipThisNode;
			}
			this.m0003c2(this.p0003d9.p00026f, cell.ParentRow.p0000ba.p0006aa);
			return VisitorAction.Continue;
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x000D05C0 File Offset: 0x000CE7C0
		public override VisitorAction VisitCellEnd(Cell cell)
		{
			if (base.p0002da)
			{
				return VisitorAction.Continue;
			}
			this.f001eef.m000aea();
			this.m0003c3();
			this.p0003d9.m000a20();
			return VisitorAction.Continue;
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x000D05EC File Offset: 0x000CE7EC
		private void m0003c2(c000366 p0, bool p1)
		{
			this.f00012d.m000708(p1 ? "th" : "td");
			this.m001363("colspan", p0.p0000b5);
			this.m001363("rowspan", p0.p0000b6);
			this.f001ef3.m000b45(p0);
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x000D0644 File Offset: 0x000CE844
		private void m001363(string p0, int p1)
		{
			if (p1 > 1)
			{
				this.f00012d.m000b2c(p0, p1);
			}
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x000D0658 File Offset: 0x000CE858
		private void m0003c3()
		{
			this.f00012d.m00070a();
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x000D0668 File Offset: 0x000CE868
		internal static string m001364(int p0)
		{
			switch (p0)
			{
			case 1:
				return "h1";
			case 2:
				return "h2";
			case 3:
				return "h3";
			case 4:
				return "h4";
			case 5:
				return "h5";
			case 6:
				return "h6";
			default:
				return "p";
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x060025E5 RID: 9701 RVA: 0x000D06C4 File Offset: 0x000CE8C4
		private c000363 p0003d9
		{
			get
			{
				return this.f0019de.Peek() as c000363;
			}
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x000D06D8 File Offset: 0x000CE8D8
		internal void m001365(string p0)
		{
			if (this.f001ef1)
			{
				return;
			}
			this.f00012d.m00070b(this.f0004d9.SaveOptions.p000336 ? "<a id=\"" : "<a name=\"");
			this.f00012d.m00070f(p0);
			this.f00012d.m00070b("\"></a>");
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x000D0734 File Offset: 0x000CE934
		private void m000db9(string p0, string p1, bool p2)
		{
			if (this.f001ef1)
			{
				return;
			}
			if (!c0001c3.m00064e(p0))
			{
				return;
			}
			if (!p2 && this.f0004d9.SaveOptions.p000337 && p0.StartsWith("#"))
			{
				string p3 = p0.Substring(1);
				if (c000137.m0012b7(this.f0004d9, p3) == null)
				{
					return;
				}
			}
			this.f00012d.m00070b("<a");
			this.f00012d.m00070f(string.Format(" href=\"{0}\"", p0));
			if (c0001c3.m00064e(p1))
			{
				this.f00012d.m00070f(string.Format(" target=\"{0}\"", p1));
			}
			this.f00012d.m00070b(">");
			this.f001ef1 = true;
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x000D07EC File Offset: 0x000CE9EC
		private void m000dba()
		{
			if (!this.f001ef1)
			{
				return;
			}
			this.f00012d.m00070b("</a>");
			this.f001ef1 = false;
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x000D0810 File Offset: 0x000CEA10
		internal void m0005b0(string p0, string p1, bool p2)
		{
			this.m000db9(p1, "", p2);
			this.f00012d.m00070f(p0);
			this.m000dba();
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x000D0834 File Offset: 0x000CEA34
		private bool m000eb3(FieldType p0)
		{
			return p0 == FieldType.FieldSymbol || p0 == FieldType.FieldSet || (p0 == FieldType.FieldFormTextInput && !this.f0004d9.SaveOptions.HtmlExportTextInputFormFieldAsText);
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x000D085C File Offset: 0x000CEA5C
		internal bool p00060e
		{
			get
			{
				return this.f001ef4;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x000D0864 File Offset: 0x000CEA64
		internal ArrayList p00060f
		{
			get
			{
				return this.f001ef5;
			}
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x000D086C File Offset: 0x000CEA6C
		public void m000704(c00021b p0)
		{
			if (this.f001ef5 == null)
			{
				this.f001ef5 = new ArrayList();
			}
			this.f001ef5.Add(p0);
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x000D0890 File Offset: 0x000CEA90
		internal c0003bd p00029a
		{
			get
			{
				return this.f00012d;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x060025EF RID: 9711 RVA: 0x000D0898 File Offset: 0x000CEA98
		internal c0003c1 p000610
		{
			get
			{
				return this.f001ef3;
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x000D08A0 File Offset: 0x000CEAA0
		internal Document p00001f
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x060025F1 RID: 9713 RVA: 0x000D08A8 File Offset: 0x000CEAA8
		internal string p00052f
		{
			get
			{
				return this.f001ce1;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x000D08B0 File Offset: 0x000CEAB0
		// (set) Token: 0x060025F3 RID: 9715 RVA: 0x000D08B8 File Offset: 0x000CEAB8
		internal int p000611
		{
			get
			{
				return this.f001ef6;
			}
			set
			{
				this.f001ef6 = value;
				if (this.f001ef6 != 0 && this.f0019e2 == null)
				{
					this.f0019e2 = new ArrayList();
				}
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x000D08DC File Offset: 0x000CEADC
		internal ArrayList p000612
		{
			get
			{
				return this.f0019e2;
			}
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000D08E4 File Offset: 0x000CEAE4
		internal void m001366(bool p0, Paragraph p1)
		{
			if (this.f001ef6 > 0 && p1.p00064f)
			{
				StyleIdentifier styleIdentifier = p1.p000640.StyleIdentifier;
				if (styleIdentifier >= StyleIdentifier.Heading1 && styleIdentifier <= StyleIdentifier.Heading9)
				{
					int num = styleIdentifier - StyleIdentifier.Heading1 + 1;
					if (num <= this.f001ef6)
					{
						string text = p1.m00136f().Trim();
						if (text.Length != 0)
						{
							c0003ad c0003ad = new c0003ad();
							c0003ad.f001464 = "navPoint_" + ++this.f001ef7;
							c0003ad.f001465 = num;
							c0003ad.f001466 = p1.m00136f();
							if (p0)
							{
								string p2 = this.f001eef.p000298;
								if (p2.Length != 0 && p2 != "*")
								{
									c0003ad.f001466 = string.Format("{0} {1}", p2, c0003ad.f001466);
								}
							}
							this.f0019e2.Add(c0003ad);
							this.f00012d.m000710("id", c0003ad.f001464);
						}
					}
				}
			}
		}

		// Token: 0x04001F74 RID: 8052
		private const string f001eee = "\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0\u00a0 ";

		// Token: 0x04001F75 RID: 8053
		private Document f0004d9;

		// Token: 0x04001F76 RID: 8054
		private string f001ce1;

		// Token: 0x04001F77 RID: 8055
		private c0003bd f00012d;

		// Token: 0x04001F78 RID: 8056
		private Stack f0019de;

		// Token: 0x04001F79 RID: 8057
		private Hashtable f0019e8;

		// Token: 0x04001F7A RID: 8058
		private c0003ac f001eef;

		// Token: 0x04001F7B RID: 8059
		private c0003ae f001ef0;

		// Token: 0x04001F7C RID: 8060
		private bool f001ef1;

		// Token: 0x04001F7D RID: 8061
		private c000222 f0017ac;

		// Token: 0x04001F7E RID: 8062
		private c0003ab f001ef2;

		// Token: 0x04001F7F RID: 8063
		private c0003c1 f001ef3;

		// Token: 0x04001F80 RID: 8064
		private c000153 f0019dd;

		// Token: 0x04001F81 RID: 8065
		private bool f001ef4;

		// Token: 0x04001F82 RID: 8066
		private ArrayList f001ef5;

		// Token: 0x04001F83 RID: 8067
		private c000152 f001a05;

		// Token: 0x04001F84 RID: 8068
		private c000152 f001a06;

		// Token: 0x04001F85 RID: 8069
		private int f001ef6;

		// Token: 0x04001F86 RID: 8070
		private ArrayList f0019e2;

		// Token: 0x04001F87 RID: 8071
		private int f001ef7;
	}
}
