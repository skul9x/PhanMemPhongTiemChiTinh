using System;
using System.Drawing;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000232 RID: 562
	internal class SectionRender
	{
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x000344C8 File Offset: 0x000334C8
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x000344E0 File Offset: 0x000334E0
		public virtual int OffsetAdjustY
		{
			get
			{
				return this.m_lOffsetAdjustY;
			}
			set
			{
				this.m_lOffsetAdjustY = value;
			}
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x000344FC File Offset: 0x000334FC
		protected virtual void PreRender(SectionInstance section, ReportContentRender topRender)
		{
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00034500 File Offset: 0x00033500
		public virtual void Render(SectionInstance section, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			this.PreRender(section, topRender);
			BeforeRenderObjectEvent beforeRenderObjectEvent = new BeforeRenderObjectEvent();
			beforeRenderObjectEvent.Object = section;
			topRender.OnBeforeRenderObject(beforeRenderObjectEvent);
			SectionOptionsInstance optionsInstance = section.OptionsInstance;
			string text = null;
			if (optionsInstance != null)
			{
				text = optionsInstance.StyleSheetName;
			}
			bool flag = ReportObjectRender.IsValid(text);
			bool flag2 = ReportObjectRender.HasColor(section.BackColor);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, section.SectionName);
			writer.AddStyleAttribute(500, "3");
			if (flag)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
			}
			ReportObjectRender.writeUserAttribute(beforeRenderObjectEvent, writer);
			TwipPoint offsetInPage = section.OffsetInPage;
			if (topRender is ReportPageRender)
			{
				offsetInPage.X += ((ReportPageRender)topRender).PageXOffset;
				offsetInPage.Y += ((ReportPageRender)topRender).PageYOffset;
			}
			offsetInPage.Y -= this.OffsetAdjustY;
			writer.writeTwipsClipRect(0, 0, section.Size.Height, section.Size.Width);
			writer.writeTwipsPosition(offsetInPage.Y, offsetInPage.X);
			writer.writeTwipsSize(section.Size.Width, section.Size.Height);
			bool flag3 = false;
			if (optionsInstance != null)
			{
				flag3 = optionsInstance.IsOverridden(SectionOptionsProperty.BackColor);
			}
			if ((!flag || flag3) && flag2)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(section.BackColor));
				writer.AddStyleAttribute(519, ColorTranslator.ToHtml(section.BackColor));
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
			writer.WriteLine();
			this.RenderContent(section, topRender, writer);
			topRender.OnAfterRenderObject(new AfterRenderObjectEvent
			{
				Object = section
			});
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x000346E4 File Offset: 0x000336E4
		protected virtual void RenderContent(SectionInstance section, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			ReportObjectInstances reportObjectInstances = section.ReportObjectInstances;
			int i = 0;
			int count = reportObjectInstances.Count;
			while (i < count)
			{
				ReportObjectInstance reportObjectInstance = reportObjectInstances[i];
				bool visible = reportObjectInstance.Visible;
				if (reportObjectInstance.ObjectFormat != null)
				{
					visible = reportObjectInstance.ObjectFormat.Visible;
				}
				if (visible)
				{
					ReportObjectRender reportObjectRender = ReportContentRender.CreateObjectRender(reportObjectInstance, topRender);
					TwipPoint offsetInPage = section.OffsetInPage;
					if (topRender is ReportPageRender)
					{
						offsetInPage.X += ((ReportPageRender)topRender).PageXOffset;
						offsetInPage.Y += ((ReportPageRender)topRender).PageYOffset;
					}
					offsetInPage.Y -= this.OffsetAdjustY;
					reportObjectRender.ParentOffsetXInTwips = offsetInPage.X;
					reportObjectRender.ParentOffsetYInTwips = offsetInPage.Y;
					reportObjectRender.SectionOffsetInPage = section.OffsetInPage;
					reportObjectRender.SectionBackColor = section.BackColor;
					reportObjectRender.RightClipInTwips = offsetInPage.X + section.Size.Width;
					reportObjectRender.BottomClipInTwips = offsetInPage.Y + section.Size.Height;
					reportObjectRender.Render(reportObjectInstance, topRender, writer);
				}
				i++;
			}
		}

		// Token: 0x040012E1 RID: 4833
		private int m_lOffsetAdjustY = 0;
	}
}
