using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000234 RID: 564
	internal class TextObjectRender : ReportObjectRender
	{
		// Token: 0x06000D87 RID: 3463 RVA: 0x00034C7C File Offset: 0x00033C7C
		protected virtual FontColor GetDefaultFontColor(TextLine textLine, bool isRightToLeftReading)
		{
			FontColor result;
			if (textLine == null)
			{
				result = null;
			}
			else if (textLine.ParagraphElements.Count > 0)
			{
				result = textLine.ParagraphElements[0].FontColor;
			}
			else if (textLine.TabUnits.Count == 0)
			{
				result = null;
			}
			else
			{
				ParagraphElements paragraphElements = textLine.TabUnits[0].ParagraphElements;
				int count = paragraphElements.Count;
				if (count == 0)
				{
					result = null;
				}
				else
				{
					int num = 0;
					for (int i = 0; i < count; i++)
					{
						ParagraphElementKind kind = paragraphElements[i].Kind;
						if (kind != ParagraphElementKind.TabElement)
						{
							break;
						}
						num++;
					}
					short[] visualToLogical = textLine.TabUnits[0].VisualToLogical;
					int runIndex = this.GetRunIndex(0, visualToLogical, num);
					result = paragraphElements[runIndex].FontColor;
				}
			}
			return result;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x00034D84 File Offset: 0x00033D84
		protected virtual int GetRunIndex(int runN, short[] visualToLogical, int startRunIndex)
		{
			int num = (int)visualToLogical[runN];
			return num + startRunIndex;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00034DA0 File Offset: 0x00033DA0
		protected virtual void RenderIEContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (!(reportObject is TextObjectInstance))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
			}
			TextObjectInstance textObjectInstance = (TextObjectInstance)reportObject;
			bool flag = ReportObjectRender.HasSomeBorders(textObjectInstance.Adornment);
			int num = textObjectInstance.Size.Width;
			if (flag)
			{
				num -= 75;
			}
			base.OnBeforeRenderDetailTag(new RenderDetailTagEvent(writer)
			{
				CanSupportAdornment = (textObjectInstance.Paragraphs.Count <= 1)
			});
			int num2 = 1;
			int i = 0;
			int count = textObjectInstance.Paragraphs.Count;
			while (i < count)
			{
				Paragraph paragraph = textObjectInstance.Paragraphs[i];
				int count2 = paragraph.TextLines.Count;
				int endLineN = (int)textObjectInstance.EndLineN;
				if (num2 + count2 < (int)textObjectInstance.StartLineN || num2 > endLineN)
				{
					num2 += count2;
				}
				else
				{
					double num3 = 0.0;
					if (paragraph.SpacingType == LineSpacingType.MultipleSpacing)
					{
						num3 = this.GetLineSpacingInLineMultiples(paragraph);
					}
					if (paragraph.SpacingType == LineSpacingType.ExactSpacing)
					{
						num3 = (double)paragraph.LineSpacing;
					}
					writer.WriteBeginTag("div");
					if (this.NeedsAlignment(paragraph, textObjectInstance))
					{
						this.addHAlignmentAttribute(paragraph.Alignment, writer, false);
					}
					writer.Write(' ');
					writer.Write("style");
					writer.Write("=\"");
					writer.WriteStyleAttribute("position", "relative");
					writer.WriteStyleAttribute("padding-top", "1px");
					writer.WriteStyleAttribute("padding-left", "1px");
					if (paragraph.SpacingType == LineSpacingType.ExactSpacing)
					{
						writer.writeStyleInPixels("line-height", (int)num3, false);
					}
					else
					{
						writer.WriteStyleAttribute("line-height", num3.ToString("0.00", NumberFormatInfo.InvariantInfo));
					}
					writer.Write('"');
					writer.Write('>');
					int num4 = 0;
					int startLineN = (int)textObjectInstance.StartLineN;
					if (startLineN > num2)
					{
						num4 = startLineN - num2;
					}
					int num5 = num4;
					while (num5 < count2 && num5 + num2 <= endLineN)
					{
						TextLine textLine = paragraph.TextLines[num5];
						FontColor defaultFontColor = this.GetDefaultFontColor(textLine, paragraph.RightToLeftReading);
						writer.WriteBeginTag("div");
						writer.Write(' ');
						writer.Write("style");
						writer.Write("=\"");
						int num6 = paragraph.LeftIndent;
						if (num5 == 0)
						{
							num6 += paragraph.FirstLineIndent;
						}
						writer.WriteStyleAttribute("position", "relative");
						if (num6 > 0)
						{
							writer.writeStyleInPixels("padding-left", num6, false);
						}
						writer.Write('"');
						writer.Write('>');
						string hyperLinkUrl = this.GetHyperLinkUrl(topRender, textObjectInstance);
						if (textLine.TabUnits.Count != 0)
						{
							this.RenderTabUnits(textObjectInstance, defaultFontColor, textLine.TabUnits, topRender, writer, paragraph.RightToLeftReading, hyperLinkUrl);
						}
						else
						{
							this.RenderParagraphElements(textObjectInstance, num6, defaultFontColor, textLine.ParagraphElements, topRender, writer, hyperLinkUrl);
						}
						writer.WriteEndTag("div");
						num5++;
					}
					writer.WriteEndTag("div");
					num2 += paragraph.TextLines.Count;
				}
				i++;
			}
			base.OnAfterRenderDetailTag(new RenderDetailTagEvent(writer)
			{
				CanSupportAdornment = (textObjectInstance.Paragraphs.Count <= 1)
			});
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0003517C File Offset: 0x0003417C
		protected override void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (this.IsIE4Up() || topRender.DesignTimeRender)
			{
				this.RenderIEContent(reportObject, topRender, writer);
			}
			else
			{
				if (!(reportObject is TextObjectInstance))
				{
					throw new ArgumentException(SharedSys.GetString("ID_InvalidReportObject"));
				}
				TextObjectInstance textObjectInstance = (TextObjectInstance)reportObject;
				bool flag = ReportObjectRender.HasSomeBorders(textObjectInstance.Adornment);
				int num = textObjectInstance.Size.Width;
				if (flag)
				{
					num -= 75;
				}
				base.OnBeforeRenderDetailTag(new RenderDetailTagEvent(writer)
				{
					CanSupportAdornment = (textObjectInstance.Paragraphs.Count <= 1)
				});
				int num2 = 1;
				int i = 0;
				int count = textObjectInstance.Paragraphs.Count;
				while (i < count)
				{
					Paragraph paragraph = textObjectInstance.Paragraphs[i];
					if (num2 + paragraph.TextLines.Count < (int)textObjectInstance.StartLineN || num2 > (int)textObjectInstance.EndLineN)
					{
						num2 += paragraph.TextLines.Count;
					}
					else
					{
						writer.writeAttributeInPixels(519, num);
						writer.AddAttribute(518, "0");
						writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
						bool flag2 = false;
						int valueInTwips = 0;
						if (paragraph.SpacingType == LineSpacingType.MultipleSpacing && paragraph.LineSpacing != 65536)
						{
							flag2 = true;
							valueInTwips = this.GetLineSpacing(paragraph);
						}
						if (paragraph.SpacingType == LineSpacingType.ExactSpacing)
						{
							valueInTwips = paragraph.LineSpacing;
						}
						writer.writeAttributeInPixels(HtmlTextWriterAttribute.Cellspacing, valueInTwips);
						writer.RenderBeginTag(HtmlTextWriterTag.Table);
						int num3 = 0;
						if ((int)textObjectInstance.StartLineN > num2)
						{
							num3 = (int)textObjectInstance.StartLineN - num2;
						}
						int num4 = num3;
						while (num4 < paragraph.TextLines.Count && num4 + num2 <= (int)textObjectInstance.EndLineN)
						{
							TextLine textLine = paragraph.TextLines[num4];
							FontColor defaultFontColor = this.GetDefaultFontColor(textLine, paragraph.RightToLeftReading);
							int num5 = paragraph.LeftIndent;
							if (num4 == 0)
							{
								num5 += paragraph.FirstLineIndent;
							}
							writer.RenderBeginTag(HtmlTextWriterTag.Tr);
							if (flag2)
							{
								writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
							}
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							base.writeTableAndTr(textObjectInstance.Size.Width, writer);
							if (num5 > 0)
							{
								writer.writeAttributeInPixels(519, num5);
								writer.RenderBeginTag(HtmlTextWriterTag.Td);
								writer.Write("&nbsp;");
								writer.RenderEndTag();
							}
							this.addHAlignmentAttribute(paragraph.Alignment, writer);
							writer.AddStyleAttribute("line-height", "1.0");
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							string hyperLinkUrl = this.GetHyperLinkUrl(topRender, textObjectInstance);
							if (textLine.TabUnits.Count != 0)
							{
								this.RenderTabUnits(textObjectInstance, defaultFontColor, textLine.TabUnits, topRender, writer, paragraph.RightToLeftReading, hyperLinkUrl);
							}
							else
							{
								this.RenderParagraphElements(textObjectInstance, 0, defaultFontColor, textLine.ParagraphElements, topRender, writer, hyperLinkUrl);
							}
							writer.RenderEndTag();
							base.closeTableAndTr(writer);
							writer.RenderEndTag();
							writer.RenderEndTag();
							num4++;
						}
						writer.RenderEndTag();
						num2 += paragraph.TextLines.Count;
					}
					i++;
				}
				base.OnAfterRenderDetailTag(new RenderDetailTagEvent(writer)
				{
					CanSupportAdornment = (textObjectInstance.Paragraphs.Count <= 1)
				});
			}
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00035538 File Offset: 0x00034538
		private static string GetDirectionalMark(bool isRightToLeft)
		{
			string result;
			if (isRightToLeft)
			{
				result = "&#x200F;";
			}
			else
			{
				result = "&#x200E;";
			}
			return result;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x00035560 File Offset: 0x00034560
		private int GetLineSpacing(Paragraph paragraph)
		{
			int result;
			if (paragraph.TextLines.Count > 1)
			{
				result = paragraph.TextLines[1].BaseLine - paragraph.TextLines[0].BaseLine;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x000355B0 File Offset: 0x000345B0
		private bool NeedsAlignment(Paragraph paragraph, TextObjectInstance textObject)
		{
			return paragraph.Alignment != textObject.ObjectFormat.HorizontalAlignment && (paragraph.Alignment != Alignment.LeftAlign || textObject.ObjectFormat.HorizontalAlignment != Alignment.DefaultAlign) && (paragraph.Alignment != Alignment.DefaultAlign || textObject.ObjectFormat.HorizontalAlignment != Alignment.LeftAlign);
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00035630 File Offset: 0x00034630
		private double GetLineSpacingInLineMultiples(Paragraph paragraph)
		{
			int lineSpacing = paragraph.LineSpacing;
			double num = (double)lineSpacing / 65536.0;
			if (num <= 0.0)
			{
				num = 1.0;
			}
			return num;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x00035674 File Offset: 0x00034674
		protected virtual void RenderTabUnits(TextObjectInstance textObject, FontColor defaultFontColor, TabUnits tabUnits, ReportContentRender topRender, CrystalHtmlTextWriter writer, bool ParagraphRightToLeftReading, string Url)
		{
			string styleSheetName = textObject.ObjectFormat.StyleSheetName;
			int count = tabUnits.Count;
			for (int i = 0; i < count; i++)
			{
				TabUnit tabUnit = tabUnits[i];
				ParagraphElements paragraphElements = tabUnit.ParagraphElements;
				if (paragraphElements.Count == 0 || (paragraphElements.Count == 1 && ((TextElement)paragraphElements[0]).Text.Length == 0))
				{
					if (this.lastFontColor != null)
					{
						this.addFontClassAttribute(this.lastFontColor, styleSheetName, topRender.FontColorManager, writer);
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.Write("&nbsp;");
					writer.RenderEndTag();
				}
				else
				{
					int num = 0;
					ParagraphElement paragraphElement = paragraphElements[0];
					while (paragraphElement is TabElement)
					{
						this.lastFontColor = paragraphElement.FontColor;
						this.addFontClassAttribute(paragraphElement.FontColor, styleSheetName, topRender.FontColorManager, writer);
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						writer.Write(this.m_tab);
						writer.RenderEndTag();
						num++;
						paragraphElement = paragraphElements[num];
					}
					int j = 0;
					int runCount = (int)tabUnit.RunCount;
					while (j < runCount)
					{
						int runIndex = this.GetRunIndex(j, tabUnit.VisualToLogical, num);
						TextElement textElement = (TextElement)paragraphElements[runIndex];
						this.lastFontColor = textElement.FontColor;
						if (base.IsPostBackLink(Url) && topRender.PageAdapter != null && topRender.PostBackWriter != null)
						{
							this.addFontClassAttribute(textElement.FontColor, styleSheetName, topRender.FontColorManager, writer);
							writer.RenderBeginTag(HtmlTextWriterTag.Span);
							topRender.PageAdapter.RenderPostBackEvent(topRender.PostBackWriter, topRender.PostBackControlID, Url, "", textElement.Text);
							writer.Write(TextObjectRender.GetDirectionalMark(ParagraphRightToLeftReading));
							writer.RenderEndTag();
						}
						else
						{
							bool flag = this.RenderAnchorLink(textObject, textElement.FontColor, topRender, writer, Url);
							this.addFontClassAttribute(textElement.FontColor, styleSheetName, topRender.FontColorManager, writer);
							writer.RenderBeginTag(HtmlTextWriterTag.Span);
							string text = HttpUtility.HtmlEncode(textElement.Text);
							text = Regex.Replace(text, " ", "&nbsp;");
							writer.Write(text);
							writer.Write(TextObjectRender.GetDirectionalMark(ParagraphRightToLeftReading));
							writer.RenderEndTag();
							if (flag)
							{
								writer.RenderEndTag();
							}
						}
						j++;
					}
				}
			}
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00035934 File Offset: 0x00034934
		protected virtual void RenderParagraphElements(TextObjectInstance textObject, int indent, FontColor defaultFontColor, ParagraphElements paraElements, ReportContentRender topRender, CrystalHtmlTextWriter writer, string Url)
		{
			string styleSheetName = textObject.ObjectFormat.StyleSheetName;
			if (paraElements.Count == 0 || (paraElements.Count == 1 && ((TextElement)paraElements[0]).Text.Length == 0))
			{
				if (this.lastFontColor != null)
				{
					this.addFontClassAttribute(this.lastFontColor, styleSheetName, topRender.FontColorManager, writer);
				}
				else if (defaultFontColor != null)
				{
					this.addFontClassAttribute(defaultFontColor, styleSheetName, topRender.FontColorManager, writer);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write("&nbsp;");
				writer.RenderEndTag();
			}
			else
			{
				for (int i = 0; i < paraElements.Count; i++)
				{
					ParagraphElement paragraphElement = paraElements[i];
					this.lastFontColor = paragraphElement.FontColor;
					this.addFontClassAttribute(paragraphElement.FontColor, styleSheetName, topRender.FontColorManager, writer);
					if (i == 0 && indent > 0)
					{
						writer.writeStyleInPixels(522, indent);
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
					}
					else
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
					}
					if (base.IsPostBackLink(Url) && topRender.PageAdapter != null && topRender.PostBackWriter != null)
					{
						switch (paragraphElement.Kind)
						{
						case ParagraphElementKind.TextElement:
						{
							TextElement textElement = (TextElement)paragraphElement;
							topRender.PageAdapter.RenderPostBackEvent(topRender.PostBackWriter, topRender.PostBackControlID, Url, "", textElement.Text);
							break;
						}
						case ParagraphElementKind.TabElement:
							topRender.PageAdapter.RenderPostBackEvent(topRender.PostBackWriter, topRender.PostBackControlID, Url, "", this.m_tab);
							break;
						}
					}
					else
					{
						bool flag = this.RenderAnchorLink(textObject, paragraphElement.FontColor, topRender, writer, Url);
						switch (paragraphElement.Kind)
						{
						case ParagraphElementKind.TextElement:
						{
							TextElement textElement = (TextElement)paragraphElement;
							string text = HttpUtility.HtmlEncode(textElement.Text);
							text = Regex.Replace(text, " ", "&nbsp;");
							writer.Write(text);
							break;
						}
						case ParagraphElementKind.TabElement:
							writer.Write(this.m_tab);
							break;
						}
						if (flag)
						{
							writer.RenderEndTag();
						}
					}
					writer.RenderEndTag();
				}
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00035BC0 File Offset: 0x00034BC0
		protected virtual bool RenderAnchorLink(TextObjectInstance textObject, FontColor fontColor, ReportContentRender topRender, CrystalHtmlTextWriter writer, string strHyperlink)
		{
			bool result;
			if (strHyperlink == null || strHyperlink.Length == 0)
			{
				result = false;
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Href, strHyperlink);
				this.addFontClassAttribute(fontColor, textObject.ObjectFormat.StyleSheetName, topRender.FontColorManager, writer);
				if (topRender.HyperlinkTarget != null && topRender.HyperlinkTarget.Length > 0 && !textObject.HasReportPartBookmark())
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Target, topRender.HyperlinkTarget);
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Target, "_self");
				}
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				result = true;
			}
			return result;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00035C68 File Offset: 0x00034C68
		protected override void addHAlignmentAttribute(Alignment alignment, CrystalHtmlTextWriter writer, bool bAddAttribute)
		{
			switch (alignment)
			{
			case Alignment.HorizontalCenterAlign:
				if (bAddAttribute)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "center");
				}
				else
				{
					writer.WriteAttribute("align", "center");
				}
				break;
			case Alignment.RightAlign:
				if (bAddAttribute)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "right");
				}
				else
				{
					writer.WriteAttribute("align", "right");
				}
				break;
			case Alignment.Justified:
				if (bAddAttribute)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "justify");
				}
				else
				{
					writer.WriteAttribute("align", "justify");
				}
				break;
			default:
				if (bAddAttribute)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "left");
				}
				else
				{
					writer.WriteAttribute("align", "left");
				}
				break;
			}
		}

		// Token: 0x040012E2 RID: 4834
		private const string LEFT_TO_RIGHT_MARK = "&#x200E;";

		// Token: 0x040012E3 RID: 4835
		private const string RIGHT_TO_LEFT_MARK = "&#x200F;";

		// Token: 0x040012E4 RID: 4836
		internal FontColor lastFontColor = null;

		// Token: 0x040012E5 RID: 4837
		private string m_tab = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
	}
}
