using System;
using System.Drawing;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000221 RID: 545
	internal class LineObjectRender : ReportObjectRender
	{
		// Token: 0x06000CF9 RID: 3321 RVA: 0x00031230 File Offset: 0x00030230
		public LineObjectRender()
		{
			this.Z_Index = 15;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00031244 File Offset: 0x00030244
		public virtual void PreRender(LineObjectInstance lineObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00031248 File Offset: 0x00030248
		public virtual void Render(LineObjectInstance lineObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			BeforeRenderObjectEvent beforeRenderObjectEvent = new BeforeRenderObjectEvent();
			beforeRenderObjectEvent.Object = lineObject;
			topRender.OnBeforeRenderObject(beforeRenderObjectEvent);
			this.PreRender(lineObject, topRender, writer);
			bool flag = false;
			string styleSheetName = lineObject.StyleSheetName;
			bool flag2 = ReportObjectRender.IsValid(styleSheetName);
			int num = lineObject.LineWidth;
			Point point = new Point(lineObject.TopLeft.X + this.ParentOffsetXInTwips, lineObject.TopLeft.Y + this.ParentOffsetYInTwips);
			Point point2 = new Point(lineObject.BottomRight.X + this.ParentOffsetXInTwips, lineObject.BottomRight.Y + this.ParentOffsetYInTwips);
			if (point.X < this.RightClipInTwips && point.Y < this.BottomClipInTwips)
			{
				int num2 = Math.Abs(point2.X - point.X);
				int num3 = Math.Abs(point2.Y - point.Y);
				if (num2 > num3)
				{
					if (point2.X > this.RightClipInTwips)
					{
						point2.X = this.RightClipInTwips;
					}
					num2 = point2.X - point.X;
					num = num3;
				}
				else
				{
					if (point2.Y > this.BottomClipInTwips)
					{
						point2.Y = this.BottomClipInTwips;
					}
					num3 = point2.Y - point.Y;
					flag = true;
					num = num2;
				}
				if (num <= 0)
				{
					num = 5;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Id, lineObject.ObjectName);
				if (this.Z_Index != 25)
				{
					writer.AddStyleAttribute(500, this.Z_Index.ToString());
				}
				ReportObjectRender.writeUserAttribute(beforeRenderObjectEvent, writer);
				writer.writeTwipsPosition(point.Y, point.X);
				if (flag2)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, styleSheetName);
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BorderColor, ColorTranslator.ToHtml(lineObject.LineColor));
					this.addBorderStyleAttribute(lineObject.LineStyle, HtmlTextWriterStyle.BorderStyle, false, writer);
					writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
					if (flag)
					{
						writer.writeStyleInPixels(512, num);
						writer.writeTwipsClipRect(0, 0, num3, num);
					}
					else
					{
						writer.writeStyleInPixels(513, num);
					}
				}
				if (flag)
				{
					writer.writeStyleInPixels(HtmlTextWriterStyle.Height, num3);
				}
				else
				{
					writer.writeStyleInPixels(HtmlTextWriterStyle.Width, num2);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				if (flag)
				{
					int num4 = num3 - 75;
					if (num4 < 0)
					{
						num4 = 0;
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Width, "0px");
					writer.writeAttributeInPixels(HtmlTextWriterAttribute.Height, num4);
					writer.RenderBeginTag(HtmlTextWriterTag.Table);
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
					writer.RenderEndTag();
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
				writer.WriteLine();
				topRender.OnAfterRenderObject(new AfterRenderObjectEvent
				{
					Object = lineObject
				});
			}
		}
	}
}
