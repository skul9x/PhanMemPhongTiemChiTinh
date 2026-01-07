using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200020B RID: 523
	internal class ReportObjectRender
	{
		// Token: 0x06000B74 RID: 2932 RVA: 0x000295A8 File Offset: 0x000285A8
		public static void writeUserAttribute(BeforeRenderObjectEvent ev, CrystalHtmlTextWriter writer)
		{
			if (ev.OnClickHandler != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, ev.OnClickHandler);
			}
			if (ev.OnContextMenuHandler != null)
			{
				writer.AddAttribute(501, ev.OnContextMenuHandler);
			}
			if (ev.OnDBClickHandler != null)
			{
				writer.AddAttribute(500, ev.OnDBClickHandler);
			}
			if (ev.OnMouseDownHandler != null)
			{
				writer.AddAttribute(502, ev.OnMouseDownHandler);
			}
			if (ev.OnMouseEnterHandler != null)
			{
				writer.AddAttribute(503, ev.OnMouseEnterHandler);
			}
			if (ev.OnMouseLeaveHandler != null)
			{
				writer.AddAttribute(504, ev.OnMouseLeaveHandler);
			}
			if (ev.OnMouseMoveHandler != null)
			{
				writer.AddAttribute(505, ev.OnMouseMoveHandler);
			}
			if (ev.OnMouseOutHandler != null)
			{
				writer.AddAttribute(506, ev.OnMouseOutHandler);
			}
			if (ev.OnMouseOverHandler != null)
			{
				writer.AddAttribute(507, ev.OnMouseOverHandler);
			}
			if (ev.OnMouseUpHandler != null)
			{
				writer.AddAttribute(508, ev.OnMouseUpHandler);
			}
			if (ev.OnSelectHandler != null)
			{
				writer.AddAttribute(509, ev.OnSelectHandler);
			}
			if (ev.OnSelectionChangeHandler != null)
			{
				writer.AddAttribute(510, ev.OnSelectionChangeHandler);
			}
			if (ev.OnSelectStartHandler != null)
			{
				writer.AddAttribute(511, ev.OnSelectStartHandler);
			}
			if (ev.OnDragHandler != null)
			{
				writer.AddAttribute(520, ev.OnDragEnterHandler);
			}
			if (ev.OnDragStartHandler != null)
			{
				writer.AddAttribute(521, ev.OnDragStartHandler);
			}
			if (ev.OnDragEndHandler != null)
			{
				writer.AddAttribute(522, ev.OnDragEndHandler);
			}
			if (ev.OnDragEnterHandler != null)
			{
				writer.AddAttribute(523, ev.OnDragEnterHandler);
			}
			if (ev.OnDragLeaveHandler != null)
			{
				writer.AddAttribute(524, ev.OnDragLeaveHandler);
			}
			if (ev.OnDragOverHandler != null)
			{
				writer.AddAttribute(525, ev.OnDragOverHandler);
			}
			if (ev.OnKeyDownHandler != null)
			{
				writer.AddAttribute(530, ev.OnKeyDownHandler);
			}
			if (ev.OnKeyUpHandler != null)
			{
				writer.AddAttribute(531, ev.OnKeyUpHandler);
			}
			if (ev.OnKeyPressHandler != null)
			{
				writer.AddAttribute(532, ev.OnKeyPressHandler);
			}
			if (ev.OnFocusHandler != null)
			{
				writer.AddAttribute(527, ev.OnFocusHandler);
			}
			if (ev.OnFocusInHandler != null)
			{
				writer.AddAttribute(528, ev.OnFocusInHandler);
			}
			if (ev.OnFocusOutHandler != null)
			{
				writer.AddAttribute(529, ev.OnFocusOutHandler);
			}
			if (ev.OnStopHandler != null)
			{
				writer.AddAttribute(533, ev.OnStopHandler);
			}
			if (ev.OnBlurHandler != null)
			{
				writer.AddAttribute(534, ev.OnBlurHandler);
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x00029930 File Offset: 0x00028930
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x00029948 File Offset: 0x00028948
		public virtual int ParentOffsetXInTwips
		{
			get
			{
				return this.m_lParentOffsetXInTwips;
			}
			set
			{
				this.m_lParentOffsetXInTwips = value;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x00029954 File Offset: 0x00028954
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0002996C File Offset: 0x0002896C
		public virtual int ParentOffsetYInTwips
		{
			get
			{
				return this.m_lParentOffsetYInTwips;
			}
			set
			{
				this.m_lParentOffsetYInTwips = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x00029978 File Offset: 0x00028978
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x00029990 File Offset: 0x00028990
		public virtual TwipPoint SectionOffsetInPage
		{
			get
			{
				return this.m_lSectionOffsetInPageInTwips;
			}
			set
			{
				this.m_lSectionOffsetInPageInTwips = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0002999C File Offset: 0x0002899C
		// (set) Token: 0x06000B7C RID: 2940 RVA: 0x000299B4 File Offset: 0x000289B4
		public virtual int RightClipInTwips
		{
			get
			{
				return this.m_lClipXInTwips;
			}
			set
			{
				this.m_lClipXInTwips = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x000299C0 File Offset: 0x000289C0
		// (set) Token: 0x06000B7E RID: 2942 RVA: 0x000299D8 File Offset: 0x000289D8
		public virtual int BottomClipInTwips
		{
			get
			{
				return this.m_lClipYInTwips;
			}
			set
			{
				this.m_lClipYInTwips = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x000299E4 File Offset: 0x000289E4
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x000299FC File Offset: 0x000289FC
		public virtual int Z_Index
		{
			get
			{
				return this.m_lZ_Index;
			}
			set
			{
				this.m_lZ_Index = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00029A08 File Offset: 0x00028A08
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x00029A20 File Offset: 0x00028A20
		public Color SectionBackColor
		{
			get
			{
				return this.m_SectionBackColor;
			}
			set
			{
				this.m_SectionBackColor = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00029A2C File Offset: 0x00028A2C
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00029A44 File Offset: 0x00028A44
		public Color HighlightColor
		{
			get
			{
				return this.m_HighlightColor;
			}
			set
			{
				this.m_HighlightColor = value;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00029A50 File Offset: 0x00028A50
		protected EventHandlerList Events
		{
			get
			{
				if (this._events == null)
				{
					this._events = new EventHandlerList();
				}
				return this._events;
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00029A88 File Offset: 0x00028A88
		private void OnBeforeRenderObjectTag(BeforeRenderObjectTagEvent ev)
		{
			BeforeRenderObjectTagEventHandler beforeRenderObjectTagEventHandler = (BeforeRenderObjectTagEventHandler)this.Events[ReportObjectRender.EventBeforeRenderObjectTag];
			if (beforeRenderObjectTagEventHandler != null)
			{
				beforeRenderObjectTagEventHandler(this, ev);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000B87 RID: 2951 RVA: 0x00029ABF File Offset: 0x00028ABF
		// (remove) Token: 0x06000B88 RID: 2952 RVA: 0x00029AD4 File Offset: 0x00028AD4
		internal event BeforeRenderObjectTagEventHandler BeforeRenderObjectTag
		{
			add
			{
				this.Events.AddHandler(ReportObjectRender.EventBeforeRenderObjectTag, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportObjectRender.EventBeforeRenderObjectTag, value);
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00029AEC File Offset: 0x00028AEC
		protected void OnBeforeRenderDetailTag(RenderDetailTagEvent ev)
		{
			RenderDetailTagEventHandler renderDetailTagEventHandler = (RenderDetailTagEventHandler)this.Events[ReportObjectRender.EventBeforeRenderDetailTag];
			if (renderDetailTagEventHandler != null)
			{
				renderDetailTagEventHandler(this, ev);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000B8A RID: 2954 RVA: 0x00029B23 File Offset: 0x00028B23
		// (remove) Token: 0x06000B8B RID: 2955 RVA: 0x00029B38 File Offset: 0x00028B38
		internal event RenderDetailTagEventHandler BeforeRenderDetailTag
		{
			add
			{
				this.Events.AddHandler(ReportObjectRender.EventBeforeRenderDetailTag, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportObjectRender.EventBeforeRenderDetailTag, value);
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00029B50 File Offset: 0x00028B50
		protected void OnAfterRenderDetailTag(RenderDetailTagEvent ev)
		{
			RenderDetailTagEventHandler renderDetailTagEventHandler = (RenderDetailTagEventHandler)this.Events[ReportObjectRender.EventAfterRenderDetailTag];
			if (renderDetailTagEventHandler != null)
			{
				renderDetailTagEventHandler(this, ev);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000B8D RID: 2957 RVA: 0x00029B87 File Offset: 0x00028B87
		// (remove) Token: 0x06000B8E RID: 2958 RVA: 0x00029B9C File Offset: 0x00028B9C
		internal event RenderDetailTagEventHandler AfterRenderDetailTag
		{
			add
			{
				this.Events.AddHandler(ReportObjectRender.EventAfterRenderDetailTag, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportObjectRender.EventAfterRenderDetailTag, value);
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00029BB4 File Offset: 0x00028BB4
		public static bool HasColor(Color color)
		{
			return color != Color.Transparent && !color.IsEmpty;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00029BE0 File Offset: 0x00028BE0
		public static bool HasSomeBorders(Adornment adornment)
		{
			return ReportObjectRender.HasLine(adornment.LeftEdgeStyle) || ReportObjectRender.HasLine(adornment.TopEdgeStyle) || ReportObjectRender.HasLine(adornment.RightEdgeStyle) || ReportObjectRender.HasLine(adornment.BottomEdgeStyle);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00029C28 File Offset: 0x00028C28
		public static bool HasLine(LineStyle lineStyle)
		{
			return lineStyle != LineStyle.NoLine && lineStyle != LineStyle.BlankLine;
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00029C48 File Offset: 0x00028C48
		public static bool IsInGridObject(ReportObjectInstance reportObject)
		{
			return reportObject is FieldInstanceInGridObject || reportObject is NumericFieldInstanceInGridObject || reportObject is TextFieldInstanceInGridObject || reportObject is TextInstanceInGridObject;
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00029C80 File Offset: 0x00028C80
		public static bool IsMatchFontColor(FontColor srcFontColor, FontColor dstFontColor)
		{
			return srcFontColor.FaceName.Equals(dstFontColor.FaceName) && srcFontColor.FontSize == dstFontColor.FontSize && srcFontColor.ForeColor.Equals(dstFontColor.ForeColor) && srcFontColor.Weight == dstFontColor.Weight && srcFontColor.Italic == dstFontColor.Italic && srcFontColor.StrikeOut == dstFontColor.StrikeOut && srcFontColor.Underlined == dstFontColor.Underlined;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00029D10 File Offset: 0x00028D10
		public static bool IsValid(string strValue)
		{
			return strValue != null && strValue.Length > 0;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00029D34 File Offset: 0x00028D34
		protected static bool isCurrentDataContext(ReportObjectInstance reportObject, ReportContentRender topRenderer)
		{
			if (topRenderer is ReportPageRender)
			{
				string dataContext = reportObject.DataContext;
				string dataContext2 = ((ReportPageRender)topRenderer).DataContext;
				if (dataContext != null && dataContext2 != null)
				{
					return dataContext == dataContext2;
				}
			}
			return false;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00029D8C File Offset: 0x00028D8C
		protected virtual int GetReportObjectTag(ReportObjectInstance reportObject)
		{
			return 500;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00029DA4 File Offset: 0x00028DA4
		protected virtual bool NeedRenderEndTag(ReportObjectInstance reportObject)
		{
			return true;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00029DB7 File Offset: 0x00028DB7
		protected virtual void PreRender(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00029DBC File Offset: 0x00028DBC
		public virtual void Render(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			BeforeRenderObjectEvent beforeRenderObjectEvent = new BeforeRenderObjectEvent();
			beforeRenderObjectEvent.Object = reportObject;
			topRender.OnBeforeRenderObject(beforeRenderObjectEvent);
			this.PreRender(reportObject, topRender, writer);
			BeforeRenderObjectTagEvent beforeRenderObjectTagEvent = new BeforeRenderObjectTagEvent(writer);
			this.OnBeforeRenderObjectTag(beforeRenderObjectTagEvent);
			bool flag = false;
			if (topRender is ReportPageRender)
			{
				flag = ((ReportPageRender)topRender).ShowAllPageIds;
			}
			if (beforeRenderObjectTagEvent.NeedIdAttribute || flag || reportObject.Highlight)
			{
				this.RenderId(reportObject, topRender, writer);
			}
			if (topRender.EnableToolTips && ReportObjectRender.IsValid(reportObject.ToolTip))
			{
				this.RenderToolTip(reportObject, topRender, writer);
			}
			if (beforeRenderObjectTagEvent.NeedStyleAttribute)
			{
				this.RenderStyle(reportObject, topRender, beforeRenderObjectTagEvent.NeedPosSizeAttribute, writer);
			}
			if (beforeRenderObjectTagEvent.AlwaysNeedAlignAttribute || beforeRenderObjectTagEvent.NeedAlignAttributeWhenNoBorders)
			{
				this.RenderAlignment(reportObject, topRender, writer, beforeRenderObjectTagEvent.AlwaysNeedAlignAttribute);
			}
			if (beforeRenderObjectTagEvent.NeedEventAttribute)
			{
				ReportObjectRender.writeUserAttribute(beforeRenderObjectEvent, writer);
			}
			if (topRender is ReportPartsRender)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			else
			{
				writer.RenderBeginTag(this.GetReportObjectTag(reportObject));
			}
			this.RenderContent(reportObject, topRender, writer);
			if (this.NeedRenderEndTag(reportObject))
			{
				writer.RenderEndTag();
			}
			if (beforeRenderObjectTagEvent.NeedStyleAttribute)
			{
				Adornment adornment = reportObject.Adornment;
				if (adornment != null && adornment.DropShadow && beforeRenderObjectTagEvent.NeedPosSizeAttribute && topRender is ReportPageRender)
				{
					this.RenderDropShadow(reportObject, writer);
				}
			}
			writer.WriteLine();
			topRender.OnAfterRenderObject(new AfterRenderObjectEvent
			{
				Object = reportObject
			});
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00029F8C File Offset: 0x00028F8C
		protected virtual void RenderContent(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00029F90 File Offset: 0x00028F90
		protected virtual void RenderId(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			string text;
			if (reportObject.Highlight)
			{
				text = this.m_sHighlightObjectID;
			}
			else
			{
				text = reportObject.ObjectName;
				if (ReportObjectRender.IsValid(reportObject.DataContext))
				{
					text = text + "-" + reportObject.DataContext;
				}
			}
			if (text != null && text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0002A007 File Offset: 0x00029007
		protected virtual void RenderToolTip(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Title, reportObject.ToolTip);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0002A01C File Offset: 0x0002901C
		protected virtual void RenderStyle(ReportObjectInstance reportObject, ReportContentRender topRender, bool bNeedPosSizeAttribute, CrystalHtmlTextWriter writer)
		{
			if (this.Z_Index != 25)
			{
				writer.AddStyleAttribute(500, this.Z_Index.ToString());
			}
			if (bNeedPosSizeAttribute)
			{
				this.RenderPosSizeAttribute(reportObject, topRender, writer);
			}
			this.RenderStyleForContentContainer(reportObject, topRender, writer);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0002A078 File Offset: 0x00029078
		private void RenderDropShadow(ReportObjectInstance reportObject, CrystalHtmlTextWriter writer)
		{
			writer.AddStyleAttribute(500, (this.Z_Index - 20).ToString());
			int num = reportObject.Offset.X + this.ParentOffsetXInTwips;
			int num2 = reportObject.Offset.Y + this.ParentOffsetYInTwips;
			num += 55;
			num2 += 55;
			int width = reportObject.Size.Width;
			int height = reportObject.Size.Height;
			this.AdjustOffsetAndSizeForDoubleLine(reportObject, ref num, ref num2, ref width, ref height);
			writer.writeTwipsPosition(num2, num);
			writer.writeTwipsSize(width, height);
			this.WriteClipRect(num, num2, width, height, writer);
			writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(reportObject.Adornment.ForeColor));
			writer.AddStyleAttribute(519, ColorTranslator.ToHtml(reportObject.Adornment.ForeColor));
			writer.RenderBeginTag(this.GetReportObjectTag(reportObject));
			if (this.NeedRenderEndTag(reportObject))
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0002A178 File Offset: 0x00029178
		private void RenderStyleForContentContainer(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			string styleSheetName = reportObject.ObjectFormat.StyleSheetName;
			if (reportObject.Adornment != null)
			{
				if (!ReportObjectRender.HasColor(reportObject.Adornment.BackColor) && reportObject.Adornment.DropShadow)
				{
					if (ReportObjectRender.HasColor(this.SectionBackColor))
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(this.SectionBackColor));
						writer.AddStyleAttribute(519, ColorTranslator.ToHtml(this.SectionBackColor));
					}
					else
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(SystemColors.Window));
						writer.AddStyleAttribute(519, ColorTranslator.ToHtml(SystemColors.Window));
					}
				}
			}
			if (reportObject.Highlight)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(this.HighlightColor));
				writer.AddStyleAttribute(519, ColorTranslator.ToHtml(this.HighlightColor));
			}
			this.addAdornmentClassAttribute(reportObject.Adornment, styleSheetName, topRender.AdornmentManager, writer);
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0002A288 File Offset: 0x00029288
		private void RenderPosSizeAttribute(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer)
		{
			if (topRender == null)
			{
			}
			int num = reportObject.Offset.X + this.ParentOffsetXInTwips;
			int num2 = reportObject.Offset.Y + this.ParentOffsetYInTwips;
			int width = reportObject.Size.Width;
			int height = reportObject.Size.Height;
			this.AdjustOffsetAndSizeForDoubleLine(reportObject, ref num, ref num2, ref width, ref height);
			writer.writeTwipsPosition(num2, num);
			writer.writeTwipsSize(width, height);
			this.WriteClipRect(num, num2, width, height, writer);
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0002A314 File Offset: 0x00029314
		private void WriteClipRect(int offsetX, int offsetY, int width, int height, CrystalHtmlTextWriter writer)
		{
			if (offsetX + width > this.RightClipInTwips || offsetY + height > this.BottomClipInTwips)
			{
				if (offsetX > this.RightClipInTwips || offsetY > this.BottomClipInTwips)
				{
					writer.writeTwipsClipRect(0, 0, 0, 0);
				}
				else
				{
					writer.writeTwipsClipRect(0, 0, (this.BottomClipInTwips > offsetY + height) ? height : (this.BottomClipInTwips - offsetY), (this.RightClipInTwips > offsetX + width) ? width : (this.RightClipInTwips - offsetX));
				}
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0002A3AC File Offset: 0x000293AC
		private void AdjustOffsetAndSizeForDoubleLine(ReportObjectInstance reportObject, ref int offsetX, ref int offsetY, ref int width, ref int height)
		{
			if (reportObject.Adornment != null)
			{
				int doubleLineBreadth = reportObject.Adornment.DoubleLineBreadth;
				if (reportObject.Adornment.LeftEdgeStyle == LineStyle.DoubleLine)
				{
					offsetX -= doubleLineBreadth;
					width += doubleLineBreadth;
				}
				if (reportObject.Adornment.TopEdgeStyle == LineStyle.DoubleLine)
				{
					offsetY -= doubleLineBreadth;
					height += doubleLineBreadth;
				}
				if (reportObject.Adornment.RightEdgeStyle == LineStyle.DoubleLine)
				{
					width += doubleLineBreadth;
				}
				if (reportObject.Adornment.BottomEdgeStyle == LineStyle.DoubleLine)
				{
					height += doubleLineBreadth;
				}
			}
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0002A45C File Offset: 0x0002945C
		protected virtual void RenderAlignment(ReportObjectInstance reportObject, ReportContentRender topRender, CrystalHtmlTextWriter writer, bool bAlwaysNeeded)
		{
			string styleSheetName = reportObject.ObjectFormat.StyleSheetName;
			bool bHasStyleSheet = ReportObjectRender.IsValid(styleSheetName);
			if (bAlwaysNeeded || !ReportObjectRender.HasSomeBorders(reportObject.Adornment))
			{
				this.addHAlignmentStyleAttribute(reportObject.ObjectFormat, bHasStyleSheet, writer);
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0002A4A4 File Offset: 0x000294A4
		protected virtual Alignment GetDefaultHAlignment()
		{
			return Alignment.LeftAlign;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0002A4B8 File Offset: 0x000294B8
		protected virtual void addHAlignmentStyleAttribute(ObjectFormat objectFormat, bool bHasStyleSheet, CrystalHtmlTextWriter writer)
		{
			if (!bHasStyleSheet || objectFormat.IsOverridden(ObjectFormatProperty.HorizontalAlignment))
			{
				Alignment alignment = objectFormat.HorizontalAlignment;
				if (alignment == Alignment.DefaultAlign)
				{
					alignment = this.GetDefaultHAlignment();
				}
				switch (alignment)
				{
				case Alignment.HorizontalCenterAlign:
					writer.AddStyleAttribute(516, "center");
					break;
				case Alignment.RightAlign:
					writer.AddStyleAttribute(516, "right");
					break;
				case Alignment.Justified:
					writer.AddStyleAttribute(516, "justify");
					break;
				}
			}
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0002A54C File Offset: 0x0002954C
		protected virtual void addHAlignmentAttribute(ObjectFormat objectFormat, bool bHasStyleSheet, CrystalHtmlTextWriter writer)
		{
			if (!bHasStyleSheet || objectFormat.IsOverridden(ObjectFormatProperty.HorizontalAlignment))
			{
				Alignment alignment = objectFormat.HorizontalAlignment;
				if (alignment == Alignment.DefaultAlign)
				{
					alignment = this.GetDefaultHAlignment();
				}
				this.addHAlignmentAttribute(alignment, writer);
			}
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0002A594 File Offset: 0x00029594
		protected virtual void addHAlignmentAttribute(Alignment alignment, CrystalHtmlTextWriter writer)
		{
			this.addHAlignmentAttribute(alignment, writer, true);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0002A5A4 File Offset: 0x000295A4
		protected virtual void addHAlignmentAttribute(Alignment alignment, CrystalHtmlTextWriter writer, bool bAddAttribute)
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
			}
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0002A65C File Offset: 0x0002965C
		protected virtual void addFontClassAttribute(FontColor fontColor, string styleSheetName, FontColorManager fontColorManager, CrystalHtmlTextWriter writer)
		{
			if (fontColor != null)
			{
				if (fontColor.IsOverridden(FontColorProperty.Color) || fontColor.IsOverridden(FontColorProperty.Font) || !ReportObjectRender.IsValid(styleSheetName))
				{
					if (fontColorManager != null)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, fontColorManager.GetCSSClassName(fontColor));
					}
					else
					{
						this.writeFont(fontColor, writer);
					}
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, styleSheetName);
				}
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0002A6D0 File Offset: 0x000296D0
		protected virtual void addAdornmentClassAttribute(Adornment adornment, string styleSheetName, AdornmentManager adornmentManager, CrystalHtmlTextWriter writer)
		{
			if (adornment != null)
			{
				if (ReportObjectRender.IsValid(styleSheetName))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, styleSheetName);
					this.writeAdornment(adornment, true, writer);
				}
				else if (adornmentManager != null)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, adornmentManager.GetCSSClassName(adornment));
				}
				else
				{
					this.writeAdornment(adornment, false, writer);
				}
			}
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0002A740 File Offset: 0x00029740
		protected virtual bool writeOverrideFontAttributes(FontColor fontColor, bool bHasStyleSheet, CrystalHtmlTextWriter writer)
		{
			bool result = false;
			if (bHasStyleSheet)
			{
				if (fontColor.IsOverridden(FontColorProperty.Color))
				{
					writer.AddAttribute(513, ColorTranslator.ToHtml(fontColor.ForeColor));
					result = true;
				}
				if (fontColor.IsOverridden(FontColorProperty.Font))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Size, CrystalHtmlTextWriter.TwipsToHTML32FontSize(fontColor.FontSize).ToString());
					writer.AddAttribute(514, fontColor.FaceName);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0002A7C8 File Offset: 0x000297C8
		protected virtual void addClipRectAttribute(int left, int right, int top, int bottom, int rightBound, int bottomBound, CrystalHtmlTextWriter writer)
		{
			int rightInTwips = 0;
			int bottomInTwips = 0;
			if (rightBound > left && bottomBound > top)
			{
				if (right > rightBound)
				{
					rightInTwips = rightBound - left;
				}
				else
				{
					rightInTwips = right - left;
				}
				if (bottom > bottomBound)
				{
					bottomInTwips = bottomBound - top;
				}
				else
				{
					bottomInTwips = bottom - top;
				}
			}
			writer.writeTwipsClipRect(0, 0, bottomInTwips, rightInTwips);
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0002A82C File Offset: 0x0002982C
		protected virtual void addBackgroundColorAttribute(Adornment adornment, bool bHasStyleSheet, CrystalHtmlTextWriter writer)
		{
			if ((!bHasStyleSheet || adornment.IsOverridden(AdornmentProperty.BackColor)) && ReportObjectRender.HasColor(adornment.BackColor))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(adornment.BackColor));
				writer.AddStyleAttribute(519, ColorTranslator.ToHtml(adornment.BackColor));
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0002A888 File Offset: 0x00029888
		protected virtual void addBorderAttributes(Adornment adornment, bool bHasStyleSheet, CrystalHtmlTextWriter writer)
		{
			if (!bHasStyleSheet || adornment.IsOverridden(AdornmentProperty.ForeColor))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderColor, ColorTranslator.ToHtml(adornment.ForeColor));
			}
			if (ReportObjectRender.HasSomeBorders(adornment) && !bHasStyleSheet)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, "solid");
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
			}
			bool bHasDropShadow = adornment.DropShadow && (!bHasStyleSheet || adornment.IsOverridden(AdornmentProperty.DropShadow));
			if (!bHasStyleSheet || adornment.IsOverridden(AdornmentProperty.LeftEdgeStyle))
			{
				this.addBorderStyleAttribute(adornment.LeftEdgeStyle, 504, bHasDropShadow, writer);
				this.addBorderWidthAttribute(adornment.LeftEdgeStyle, adornment.LineWidth, adornment.DoubleLineBreadth, 512, writer);
			}
			if (!bHasStyleSheet || adornment.IsOverridden(AdornmentProperty.RightEdgeStyle))
			{
				this.addBorderStyleAttribute(adornment.RightEdgeStyle, 506, bHasDropShadow, writer);
				this.addBorderWidthAttribute(adornment.RightEdgeStyle, adornment.LineWidth, adornment.DoubleLineBreadth, 514, writer);
			}
			if (!bHasStyleSheet || adornment.IsOverridden(AdornmentProperty.TopEdgeStyle))
			{
				this.addBorderStyleAttribute(adornment.TopEdgeStyle, 505, bHasDropShadow, writer);
				this.addBorderWidthAttribute(adornment.TopEdgeStyle, adornment.LineWidth, adornment.DoubleLineBreadth, 513, writer);
			}
			if (!bHasStyleSheet || adornment.IsOverridden(AdornmentProperty.BottomEdgeStyle))
			{
				this.addBorderStyleAttribute(adornment.BottomEdgeStyle, 507, bHasDropShadow, writer);
				this.addBorderWidthAttribute(adornment.BottomEdgeStyle, adornment.LineWidth, adornment.DoubleLineBreadth, 515, writer);
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0002AA28 File Offset: 0x00029A28
		protected virtual void addBorderStyleAttribute(LineStyle borderStyle, int key, bool bHasDropShadow, CrystalHtmlTextWriter writer)
		{
			switch (borderStyle)
			{
			case LineStyle.SingleLine:
				writer.AddStyleAttribute(key, "solid");
				break;
			case LineStyle.DoubleLine:
				writer.AddStyleAttribute(key, "double");
				break;
			case LineStyle.DashLine:
				writer.AddStyleAttribute(key, "dashed");
				break;
			case LineStyle.DotLine:
				writer.AddStyleAttribute(key, "dotted");
				break;
			default:
				if (bHasDropShadow)
				{
					writer.AddStyleAttribute(507, "outset");
				}
				break;
			}
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0002AAB0 File Offset: 0x00029AB0
		protected virtual void addBorderStyleAttribute(LineStyle borderStyle, HtmlTextWriterStyle key, bool bHasDropShadow, CrystalHtmlTextWriter writer)
		{
			switch (borderStyle)
			{
			case LineStyle.SingleLine:
				writer.AddStyleAttribute(key, "solid");
				break;
			case LineStyle.DoubleLine:
				writer.AddStyleAttribute(key, "double");
				break;
			case LineStyle.DashLine:
				writer.AddStyleAttribute(key, "dashed");
				break;
			case LineStyle.DotLine:
				writer.AddStyleAttribute(key, "dotted");
				break;
			default:
				if (bHasDropShadow)
				{
					writer.AddStyleAttribute(507, "outset");
				}
				break;
			}
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0002AB38 File Offset: 0x00029B38
		protected virtual void addBorderWidthAttribute(LineStyle borderStyle, int lineWidth, int doubleLineBreadth, int key, CrystalHtmlTextWriter writer)
		{
			int num = lineWidth;
			if (borderStyle != LineStyle.NoLine && lineWidth == 0)
			{
				num = 5;
			}
			if (borderStyle == LineStyle.NoLine)
			{
				num = 0;
			}
			else if (borderStyle == LineStyle.DoubleLine)
			{
				num += doubleLineBreadth;
			}
			writer.writeStyleInPixels(key, num);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0002AB88 File Offset: 0x00029B88
		public virtual void writeAdornment(Adornment adornment, bool bHasStyleSheet, CrystalHtmlTextWriter writer)
		{
			this.addBackgroundColorAttribute(adornment, bHasStyleSheet, writer);
			if (ReportObjectRender.HasSomeBorders(adornment))
			{
				this.addBorderAttributes(adornment, bHasStyleSheet, writer);
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0002ABB8 File Offset: 0x00029BB8
		public virtual void writeFont(FontColor fontColor, CrystalHtmlTextWriter writer)
		{
			writer.writeStyleInPoints(HtmlTextWriterStyle.FontSize, fontColor.FontSize);
			writer.AddStyleAttribute(HtmlTextWriterStyle.Color, ColorTranslator.ToHtml(fontColor.ForeColor));
			if (fontColor.FaceName != null && fontColor.FaceName.Length > 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontFamily, fontColor.FaceName);
			}
			if (fontColor.Weight > 500)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "normal");
			}
			if (fontColor.Italic)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.FontStyle, "italic");
			}
			if (fontColor.Underlined)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.TextDecoration, "underline");
			}
			if (fontColor.StrikeOut)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.TextDecoration, "line-through");
			}
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0002ACA4 File Offset: 0x00029CA4
		private string getReportObjectGroupName(ReportObjectInstance instance)
		{
			if (instance.GroupNamePath != null)
			{
				Match match = Regex.Match(instance.GroupNamePath, ".*\\/.*\\[(.+)\\]\\s*$", RegexOptions.Compiled);
				if (match.Success && match.Groups.Count == 2)
				{
					return match.Groups[1].Value;
				}
			}
			return instance.getObjectText();
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0002AD14 File Offset: 0x00029D14
		protected virtual string BuildDrilldownValue(ReportObjectInstance instance)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["brch"] = instance.DataContext;
			hashtable["name"] = instance.ObjectName;
			hashtable["drillname"] = this.getReportObjectGroupName(instance);
			ReportPartBookmark reportPartBookmark = instance.ReportPartBookmark;
			if (reportPartBookmark != null)
			{
				string objectName = reportPartBookmark.ObjectName;
				if (objectName != null && objectName.Length > 0)
				{
					hashtable["nextpart"] = objectName;
				}
			}
			if (instance.GroupNamePath != null)
			{
				hashtable["gnpath"] = instance.GroupNamePath;
			}
			return SharedUtils.ScriptStringEncode(HttpUtility.UrlEncode(SharedUtils.UrlEncodeDictionary(hashtable)));
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0002ADD8 File Offset: 0x00029DD8
		protected bool HasHyperLink(ReportObjectInstance reportObj)
		{
			return reportObj.HasHyperLink() || reportObj.HasReportPartBookmark();
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0002ADFC File Offset: 0x00029DFC
		protected virtual string GetHyperLinkUrl(ReportContentRender topRenderer, ReportObjectInstance reportObj)
		{
			string result;
			if (reportObj.HasHyperLink())
			{
				result = ReportObjectRender.ConvertToFileUrlIfIsPath(reportObj.HyperLink);
			}
			else if (reportObj.HasReportPartBookmark())
			{
				result = this.GetReportPartBookmarkUrl(topRenderer, reportObj);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0002AE44 File Offset: 0x00029E44
		private static bool IsPath(string hyperlink)
		{
			return hyperlink != null && ((hyperlink.Length >= 3 && char.IsLetter(hyperlink[0]) && hyperlink[1] == ':' && hyperlink[2] == '\\') || (hyperlink.Length >= 2 && hyperlink[0] == '\\' && hyperlink[1] == '\\'));
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0002AED0 File Offset: 0x00029ED0
		private static string ConvertPathToFileUrl(string path)
		{
			string result;
			if (path == null)
			{
				result = path;
			}
			else
			{
				result = "file:///" + path.Replace('\\', '/');
			}
			return result;
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0002AF08 File Offset: 0x00029F08
		private static string ConvertToFileUrlIfIsPath(string hyperlink)
		{
			string result;
			if (ReportObjectRender.IsPath(hyperlink))
			{
				result = ReportObjectRender.ConvertPathToFileUrl(hyperlink);
			}
			else
			{
				result = hyperlink;
			}
			return result;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0002AF34 File Offset: 0x00029F34
		protected string GetReportPartBookmarkUrl(ReportContentRender topRenderer, ReportObjectInstance reportObject)
		{
			ReportPartBookmark reportPartBookmark = reportObject.ReportPartBookmark;
			string result;
			if (reportPartBookmark == null)
			{
				result = null;
			}
			else
			{
				BeforeRenderReportPartBookmarkEvent beforeRenderReportPartBookmarkEvent = new BeforeRenderReportPartBookmarkEvent();
				beforeRenderReportPartBookmarkEvent.ReportPartBookmark = (ReportPartBookmark)reportPartBookmark.Clone();
				topRenderer.OnBeforeRenderReportPartBookmark(beforeRenderReportPartBookmarkEvent);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(topRenderer.DrilldownPrefix);
				Hashtable hashtable = new Hashtable();
				hashtable["navbookmark"] = beforeRenderReportPartBookmarkEvent.ReportPartBookmark.DataContext;
				hashtable["name"] = beforeRenderReportPartBookmarkEvent.ReportPartBookmark.ObjectName;
				hashtable["uri"] = beforeRenderReportPartBookmarkEvent.ReportPartBookmark.ReportUri;
				string str = SharedUtils.UrlEncodeDictionary(hashtable);
				stringBuilder.Append(SharedUtils.ScriptStringEncode(HttpUtility.UrlEncode(str)));
				stringBuilder.Append(topRenderer.DrilldownSuffix);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0002B010 File Offset: 0x0002A010
		protected void writeTableAndTr(int tableWidth, CrystalHtmlTextWriter writer)
		{
			if (tableWidth == 0)
			{
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.AddAttribute(518, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0002B076 File Offset: 0x0002A076
		protected void closeTableAndTr(CrystalHtmlTextWriter writer)
		{
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0002B088 File Offset: 0x0002A088
		protected static bool IsNetscape4
		{
			get
			{
				bool result;
				if (HttpContext.Current != null)
				{
					HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
					result = (browser.Browser == "Netscape" && browser.MajorVersion == 4);
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0002B0DC File Offset: 0x0002A0DC
		protected static bool IsNetscape7
		{
			get
			{
				return HttpContext.Current != null && HttpContext.Current.Request.UserAgent.IndexOf("Netscape/7") > -1;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x0002B11C File Offset: 0x0002A11C
		protected static bool IsNetscape6Up
		{
			get
			{
				bool result;
				if (HttpContext.Current != null)
				{
					HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
					result = (browser.Browsers.IndexOf("gecko") >= 0);
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x0002B168 File Offset: 0x0002A168
		protected static bool IsSafari
		{
			get
			{
				bool result;
				if (HttpContext.Current != null)
				{
					string userAgent = HttpContext.Current.Request.UserAgent;
					result = (userAgent.IndexOf("AppleWebKit", 0) >= 0);
				}
				else
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x0002B1B0 File Offset: 0x0002A1B0
		protected static bool IsIELessThan6
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					HttpBrowserCapabilities browser = httpContext.Request.Browser;
					if (browser.Browser.ToUpper().IndexOf("IE") >= 0 && browser.MajorVersion < 6)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0002B210 File Offset: 0x0002A210
		protected virtual bool IsIE4Up()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				HttpBrowserCapabilities browser = httpContext.Request.Browser;
				if (browser.Browser.ToUpper().IndexOf("IE") >= 0 && browser.MajorVersion >= 4)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0002B26C File Offset: 0x0002A26C
		protected bool IsPostBackLink(string drilldownLink)
		{
			return drilldownLink != null && (drilldownLink.IndexOf("brch") != -1 || drilldownLink.IndexOf("subrpt") != -1 || drilldownLink.IndexOf("navbookmark") != -1);
		}

		// Token: 0x040011CD RID: 4557
		public const int FW_MEDIUM = 500;

		// Token: 0x040011CE RID: 4558
		public const int NS_BORDER_LENGTH = 75;

		// Token: 0x040011CF RID: 4559
		public const int DROP_SHADOW_OFFSET = 55;

		// Token: 0x040011D0 RID: 4560
		internal const int CLICP_MARGIN = 40;

		// Token: 0x040011D1 RID: 4561
		public const int MAX_TWIPS = 2147483647;

		// Token: 0x040011D2 RID: 4562
		public const string DEFAULT_DRILLDOWN_TARGET = "_self";

		// Token: 0x040011D3 RID: 4563
		public const string DEFAULT_HYPERLINK_TARGET = "_self";

		// Token: 0x040011D4 RID: 4564
		public const string BRCH_PREFIX = "brch";

		// Token: 0x040011D5 RID: 4565
		public const string GROUP_PREFIX = "grp";

		// Token: 0x040011D6 RID: 4566
		public const string GROW_PREFIX = "grow";

		// Token: 0x040011D7 RID: 4567
		public const string CHART_PREFIX = "chart";

		// Token: 0x040011D8 RID: 4568
		public const string SUBRPT_PREFIX = "subrpt";

		// Token: 0x040011D9 RID: 4569
		public const string DRILLNAME_PREFIX = "drillname";

		// Token: 0x040011DA RID: 4570
		public const string NAME_PREFIX = "name";

		// Token: 0x040011DB RID: 4571
		public const string COORD_PREFIX = "coord";

		// Token: 0x040011DC RID: 4572
		public const string NAVIGATE_TO_BOOKMARK_PREFIX = "navbookmark";

		// Token: 0x040011DD RID: 4573
		public const string URI_PREFIX = "uri";

		// Token: 0x040011DE RID: 4574
		public const string NEXTPART_PREFIX = "nextpart";

		// Token: 0x040011DF RID: 4575
		public const string GROUPNAMEPATH_PREFIX = "gnpath";

		// Token: 0x040011E0 RID: 4576
		public const string AMPERSAND_SEPARATOR = "&";

		// Token: 0x040011E1 RID: 4577
		public const string DASH_SEPARATOR = "-";

		// Token: 0x040011E2 RID: 4578
		public const string COLON_SEPARATOR = ":";

		// Token: 0x040011E3 RID: 4579
		public const int DEFAULT_Z_INDEX = 25;

		// Token: 0x040011E4 RID: 4580
		private int m_lParentOffsetXInTwips = 0;

		// Token: 0x040011E5 RID: 4581
		private int m_lParentOffsetYInTwips = 0;

		// Token: 0x040011E6 RID: 4582
		private TwipPoint m_lSectionOffsetInPageInTwips;

		// Token: 0x040011E7 RID: 4583
		private int m_lClipXInTwips = 0;

		// Token: 0x040011E8 RID: 4584
		private int m_lClipYInTwips = 0;

		// Token: 0x040011E9 RID: 4585
		private int m_lZ_Index = 25;

		// Token: 0x040011EA RID: 4586
		private Color m_SectionBackColor = Color.Transparent;

		// Token: 0x040011EB RID: 4587
		private Color m_HighlightColor = Color.Orange;

		// Token: 0x040011EC RID: 4588
		private string m_sHighlightObjectID = "CrystalHighLighted";

		// Token: 0x040011ED RID: 4589
		private EventHandlerList _events = null;

		// Token: 0x040011EE RID: 4590
		protected static readonly object EventBeforeRenderObjectTag = new object();

		// Token: 0x040011EF RID: 4591
		protected static readonly object EventBeforeRenderDetailTag = new object();

		// Token: 0x040011F0 RID: 4592
		protected static readonly object EventAfterRenderDetailTag = new object();
	}
}
