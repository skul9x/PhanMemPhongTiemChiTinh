using System;
using System.Drawing;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200020C RID: 524
	internal class BoxObjectRender : ReportObjectRender
	{
		// Token: 0x06000BC7 RID: 3015 RVA: 0x0002B33C File Offset: 0x0002A33C
		public BoxObjectRender()
		{
			this.Z_Index = 10;
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0002B350 File Offset: 0x0002A350
		public virtual void PreRender(BoxObjectInstance boxObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0002B354 File Offset: 0x0002A354
		public virtual void Render(BoxObjectInstance boxObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			BeforeRenderObjectEvent beforeRenderObjectEvent = new BeforeRenderObjectEvent();
			beforeRenderObjectEvent.Object = boxObject;
			topRender.OnBeforeRenderObject(beforeRenderObjectEvent);
			this.PreRender(boxObject, topRender, writer);
			string styleSheetName = boxObject.StyleSheetName;
			bool flag = ReportObjectRender.IsValid(styleSheetName);
			Size size = new Size(boxObject.BottomRight.X - boxObject.TopLeft.X, boxObject.BottomRight.Y - boxObject.TopLeft.Y);
			if (boxObject.DropShadowWidth > 0)
			{
				if (this.Z_Index != 25)
				{
					writer.AddStyleAttribute(500, this.Z_Index.ToString());
				}
				writer.writeTwipsPosition(boxObject.TopLeft.Y + this.ParentOffsetYInTwips + boxObject.DropShadowWidth, boxObject.TopLeft.X + this.ParentOffsetXInTwips + size.Width);
				writer.writeTwipsSize(boxObject.DropShadowWidth, size.Height);
				if (ReportObjectRender.HasColor(boxObject.LineColor))
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(boxObject.LineColor));
					writer.AddStyleAttribute(519, ColorTranslator.ToHtml(boxObject.LineColor));
				}
				this.addClipRectAttribute(this.ParentOffsetXInTwips + size.Width, this.ParentOffsetXInTwips + size.Width + boxObject.DropShadowWidth, this.ParentOffsetYInTwips + boxObject.DropShadowWidth, this.ParentOffsetYInTwips + size.Height + boxObject.DropShadowWidth, this.RightClipInTwips - boxObject.DropShadowWidth, int.MaxValue, writer);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				if (this.Z_Index != 25)
				{
					writer.AddStyleAttribute(500, this.Z_Index.ToString());
				}
				writer.writeTwipsPosition(boxObject.TopLeft.Y + this.ParentOffsetYInTwips + size.Height, boxObject.TopLeft.X + this.ParentOffsetXInTwips + boxObject.DropShadowWidth);
				writer.writeTwipsSize(size.Width, boxObject.DropShadowWidth);
				if (ReportObjectRender.HasColor(boxObject.LineColor))
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(boxObject.LineColor));
					writer.AddStyleAttribute(519, ColorTranslator.ToHtml(boxObject.LineColor));
				}
				this.addClipRectAttribute(this.ParentOffsetXInTwips + boxObject.DropShadowWidth, this.ParentOffsetXInTwips + size.Width + boxObject.DropShadowWidth, this.ParentOffsetYInTwips + size.Height, this.ParentOffsetYInTwips + size.Height + boxObject.DropShadowWidth, this.RightClipInTwips - boxObject.DropShadowWidth, int.MaxValue, writer);
				writer.AddStyleAttribute("overflow", "hidden");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Id, boxObject.ObjectName);
			if (this.Z_Index != 25)
			{
				writer.AddStyleAttribute(500, this.Z_Index.ToString());
			}
			writer.writeTwipsPosition(boxObject.TopLeft.Y + this.ParentOffsetYInTwips, boxObject.TopLeft.X + this.ParentOffsetXInTwips);
			writer.writeTwipsSize(size.Width, size.Height);
			if (this.RightClipInTwips < this.ParentOffsetXInTwips + size.Width)
			{
				writer.writeTwipsClipRect(0, 0, size.Height, size.Width);
			}
			if (flag)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, styleSheetName);
			}
			else
			{
				if (ReportObjectRender.HasLine(boxObject.LineStyle))
				{
					this.AddBorderAttributes(boxObject, writer);
				}
				if (ReportObjectRender.HasColor(boxObject.FillColor))
				{
					Color fillColor = boxObject.FillColor;
					writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(fillColor));
					writer.AddStyleAttribute(519, ColorTranslator.ToHtml(fillColor));
				}
			}
			ReportObjectRender.writeUserAttribute(beforeRenderObjectEvent, writer);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			int num = boxObject.LineWidth;
			if (ReportObjectRender.HasLine(boxObject.LineStyle) && num == 0)
			{
				num = 5;
			}
			int num2 = size.Height;
			int num3 = size.Width;
			if (ReportObjectRender.HasLine(boxObject.LineStyle))
			{
				num3 -= 75 + num * 2;
				num2 -= 75 + num * 2;
			}
			writer.writeAttributeInPixels(HtmlTextWriterAttribute.Width, num3);
			writer.writeAttributeInPixels(HtmlTextWriterAttribute.Height, num2);
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.WriteLine();
			topRender.OnAfterRenderObject(new AfterRenderObjectEvent
			{
				Object = boxObject
			});
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0002B858 File Offset: 0x0002A858
		protected virtual void AddBorderAttributes(BoxObjectInstance boxObject, CrystalHtmlTextWriter writer)
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.BorderColor, ColorTranslator.ToHtml(boxObject.LineColor));
			this.addBorderStyleAttribute(boxObject.LineStyle, HtmlTextWriterStyle.BorderStyle, boxObject.DropShadowWidth > 0, writer);
			int num = boxObject.LineWidth;
			if (ReportObjectRender.HasLine(boxObject.LineStyle) && num == 0)
			{
				num = 5;
			}
			if (boxObject.TopClosed && boxObject.BottomClosed)
			{
				writer.writeStyleInPixels(HtmlTextWriterStyle.BorderWidth, num);
			}
			else
			{
				writer.writeStyleInPixels(512, num);
				writer.writeStyleInPixels(514, num);
				if (boxObject.TopClosed)
				{
					writer.writeStyleInPixels(513, num);
				}
				else
				{
					writer.writeStyleInPixels(513, 0);
				}
				if (boxObject.BottomClosed)
				{
					writer.writeStyleInPixels(515, num);
				}
				else
				{
					writer.writeStyleInPixels(515, 0);
				}
			}
		}
	}
}
