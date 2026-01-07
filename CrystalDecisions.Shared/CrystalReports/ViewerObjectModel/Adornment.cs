using System;
using System.Collections;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200019C RID: 412
	public class Adornment
	{
		// Token: 0x060007F6 RID: 2038 RVA: 0x0001D344 File Offset: 0x0001C344
		public Adornment()
		{
			this.m_CornerEllipse.Width = 0;
			this.m_CornerEllipse.Height = 0;
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0001D3F8 File Offset: 0x0001C3F8
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x0001D410 File Offset: 0x0001C410
		public LineStyle LeftEdgeStyle
		{
			get
			{
				return this.m_LeftEdgeStyle;
			}
			set
			{
				this.m_LeftEdgeStyle = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0001D41C File Offset: 0x0001C41C
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x0001D434 File Offset: 0x0001C434
		public LineStyle RightEdgeStyle
		{
			get
			{
				return this.m_RightEdgeStyle;
			}
			set
			{
				this.m_RightEdgeStyle = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0001D440 File Offset: 0x0001C440
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x0001D458 File Offset: 0x0001C458
		public LineStyle TopEdgeStyle
		{
			get
			{
				return this.m_TopEdgeStyle;
			}
			set
			{
				this.m_TopEdgeStyle = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0001D464 File Offset: 0x0001C464
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x0001D47C File Offset: 0x0001C47C
		public LineStyle BottomEdgeStyle
		{
			get
			{
				return this.m_BottomEdgeStyle;
			}
			set
			{
				this.m_BottomEdgeStyle = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0001D488 File Offset: 0x0001C488
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0001D4A0 File Offset: 0x0001C4A0
		public bool TightHorizontal
		{
			get
			{
				return this.m_TightHorizontal;
			}
			set
			{
				this.m_TightHorizontal = value;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0001D4AC File Offset: 0x0001C4AC
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x0001D4C4 File Offset: 0x0001C4C4
		public bool TightVertical
		{
			get
			{
				return this.m_TightVertical;
			}
			set
			{
				this.m_TightVertical = value;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0001D4D0 File Offset: 0x0001C4D0
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x0001D4E8 File Offset: 0x0001C4E8
		public bool PadContentRect
		{
			get
			{
				return this.m_PadContentRect;
			}
			set
			{
				this.m_PadContentRect = value;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x0001D4F4 File Offset: 0x0001C4F4
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x0001D50C File Offset: 0x0001C50C
		public Color ForeColor
		{
			get
			{
				return this.m_ForeColor;
			}
			set
			{
				this.m_ForeColor = value;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x0001D518 File Offset: 0x0001C518
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x0001D530 File Offset: 0x0001C530
		public Color BackColor
		{
			get
			{
				return this.m_BackColor;
			}
			set
			{
				this.m_BackColor = value;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0001D53C File Offset: 0x0001C53C
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x0001D554 File Offset: 0x0001C554
		public FillStyle FillStyle
		{
			get
			{
				return this.m_FillStyle;
			}
			set
			{
				this.m_FillStyle = value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0001D560 File Offset: 0x0001C560
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x0001D578 File Offset: 0x0001C578
		public AdornmentDrawingType DrawingType
		{
			get
			{
				return this.m_DrawingType;
			}
			set
			{
				this.m_DrawingType = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0001D584 File Offset: 0x0001C584
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x0001D59C File Offset: 0x0001C59C
		public int LineGap
		{
			get
			{
				return this.m_LineGap;
			}
			set
			{
				this.m_LineGap = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0001D5A8 File Offset: 0x0001C5A8
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x0001D5C0 File Offset: 0x0001C5C0
		public int ThinPenWidth
		{
			get
			{
				return this.m_ThinPenWidth;
			}
			set
			{
				this.m_ThinPenWidth = value;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x0001D5CC File Offset: 0x0001C5CC
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x0001D5E4 File Offset: 0x0001C5E4
		public int SingleLineBreadth
		{
			get
			{
				return this.m_SingleLineBreadth;
			}
			set
			{
				this.m_SingleLineBreadth = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x0001D5F0 File Offset: 0x0001C5F0
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x0001D608 File Offset: 0x0001C608
		public int DoubleLineBreadth
		{
			get
			{
				return this.m_DoubleLineBreadth;
			}
			set
			{
				this.m_DoubleLineBreadth = value;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x0001D614 File Offset: 0x0001C614
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x0001D62C File Offset: 0x0001C62C
		public int DoubleLineSpacing
		{
			get
			{
				return this.m_DoubleLineSpacing;
			}
			set
			{
				this.m_DoubleLineSpacing = value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x0001D638 File Offset: 0x0001C638
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x0001D650 File Offset: 0x0001C650
		public int LineWidth
		{
			get
			{
				return this.m_LineWidth;
			}
			set
			{
				this.m_LineWidth = value;
				this.calcLineBreadths(this.m_LineWidth);
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x0001D668 File Offset: 0x0001C668
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x0001D680 File Offset: 0x0001C680
		public TwipSize CornerEllipse
		{
			get
			{
				return this.m_CornerEllipse;
			}
			set
			{
				this.m_CornerEllipse = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x0001D68C File Offset: 0x0001C68C
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x0001D6A4 File Offset: 0x0001C6A4
		public bool DropShadow
		{
			get
			{
				return this.m_DropShadow;
			}
			set
			{
				this.m_DropShadow = value;
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0001D6B0 File Offset: 0x0001C6B0
		public bool isBlankLine(LineStyle style)
		{
			return style == LineStyle.BlankLine || style == LineStyle.NoLine;
		}

		// Token: 0x170001E4 RID: 484
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x0001D6CD File Offset: 0x0001C6CD
		public int TwipsPerPixel
		{
			set
			{
				this.m_TwipsPerPixel = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x0001D6D8 File Offset: 0x0001C6D8
		internal uint DefaultVector
		{
			set
			{
				PropertyMapItem propertyMapItem;
				propertyMapItem.Key = 1;
				propertyMapItem.KeyValue = ((value & 1U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 2;
				propertyMapItem.KeyValue = ((value & 2U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 3;
				propertyMapItem.KeyValue = ((value & 4U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 4;
				propertyMapItem.KeyValue = ((value & 8U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 5;
				propertyMapItem.KeyValue = ((value & 16U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 6;
				propertyMapItem.KeyValue = ((value & 32U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 7;
				propertyMapItem.KeyValue = ((value & 64U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 8;
				propertyMapItem.KeyValue = ((value & 128U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 9;
				propertyMapItem.KeyValue = ((value & 256U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 10;
				propertyMapItem.KeyValue = ((value & 512U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 11;
				propertyMapItem.KeyValue = ((value & 1024U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0001D8CC File Offset: 0x0001C8CC
		public bool IsOverridden(AdornmentProperty property)
		{
			for (int i = 0; i < this.m_PropertyMap.Count; i++)
			{
				PropertyMapItem propertyMapItem = (PropertyMapItem)this.m_PropertyMap[i];
				if (propertyMapItem.Key == (int)property)
				{
					return propertyMapItem.KeyValue;
				}
			}
			return false;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0001D92C File Offset: 0x0001C92C
		public TwipRect calcFullRect(TwipRect contentRect)
		{
			TwipRect result = contentRect;
			switch (this.m_DrawingType)
			{
			case AdornmentDrawingType.DrawingObject:
				result = this.calcPaddedRect(contentRect);
				result.left -= this.widthOfSide(this.m_LeftEdgeStyle);
				result.top -= this.widthOfSide(this.m_TopEdgeStyle);
				result.right += this.widthOfSide(this.m_RightEdgeStyle);
				result.bottom += this.widthOfSide(this.m_BottomEdgeStyle);
				break;
			case AdornmentDrawingType.DrawingBox:
				result = contentRect;
				break;
			case AdornmentDrawingType.DrawingLine:
				result = this.calcPaddedRect(contentRect);
				result.left -= this.widthOfSide(this.m_RightEdgeStyle);
				result.top -= this.widthOfSide(this.m_BottomEdgeStyle);
				result.right += this.widthOfSide(this.m_LeftEdgeStyle);
				result.bottom += this.widthOfSide(this.m_TopEdgeStyle);
				break;
			}
			if (this.m_DropShadow)
			{
				result.right += 60;
				result.bottom += 60;
			}
			return result;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0001DA78 File Offset: 0x0001CA78
		public Rectangle calcViewRect(TwipRect contentRect)
		{
			Rectangle rectangle = new Rectangle(0, 0, 0, 0);
			Rectangle rectangle2 = new Rectangle(0, 0, 0, 0);
			Rectangle rectangle3 = new Rectangle(0, 0, 0, 0);
			Size size = new Size(0, 0);
			Rectangle result = new Rectangle(0, 0, 0, 0);
			switch (this.m_DrawingType)
			{
			case AdornmentDrawingType.DrawingObject:
				this.calcRects(contentRect, out rectangle, out rectangle2, out result, out size);
				break;
			case AdornmentDrawingType.DrawingBox:
				this.calcRects(contentRect, out result, out rectangle2, out rectangle3, out size);
				break;
			case AdornmentDrawingType.DrawingLine:
				this.calcRects(contentRect, out rectangle, out rectangle2, out result, out size);
				break;
			}
			if (this.m_DropShadow)
			{
				result.Width += size.Width;
				result.Height += size.Height;
			}
			return result;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0001DB6C File Offset: 0x0001CB6C
		public int widthOfSide(LineStyle style)
		{
			switch (style)
			{
			case LineStyle.SingleLine:
				goto IL_33;
			case LineStyle.DoubleLine:
				return this.m_DoubleLineBreadth;
			case LineStyle.DashLine:
				goto IL_33;
			case LineStyle.DotLine:
				goto IL_33;
			}
			return 0;
			IL_33:
			return this.m_SingleLineBreadth;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0001DBC0 File Offset: 0x0001CBC0
		public TwipRect calcPaddedRect(TwipRect contentRect)
		{
			TwipRect result = contentRect;
			if (this.m_PadContentRect)
			{
				switch (this.m_DrawingType)
				{
				case AdornmentDrawingType.DrawingObject:
					if (!this.isBlankLine(this.m_LeftEdgeStyle))
					{
						result.left -= this.m_LineGap;
					}
					if (!this.isBlankLine(this.m_TopEdgeStyle))
					{
						result.top -= this.m_LineGap;
					}
					if (!this.isBlankLine(this.m_RightEdgeStyle))
					{
						result.right += this.m_LineGap;
					}
					if (!this.isBlankLine(this.m_BottomEdgeStyle))
					{
						result.bottom += this.m_LineGap;
					}
					break;
				case AdornmentDrawingType.DrawingBox:
					if (!this.isBlankLine(this.m_LeftEdgeStyle))
					{
						result.left += this.m_LineGap;
					}
					if (!this.isBlankLine(this.m_TopEdgeStyle))
					{
						result.top += this.m_LineGap;
					}
					if (!this.isBlankLine(this.m_RightEdgeStyle) || this.m_DropShadow)
					{
						result.right -= this.m_LineGap;
					}
					if (!this.isBlankLine(this.m_BottomEdgeStyle) || this.m_DropShadow)
					{
						result.bottom -= this.m_LineGap;
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0001DD4C File Offset: 0x0001CD4C
		private Size adjustSize(Size sz)
		{
			Size result = sz;
			result.Width = ((result.Width >= 1) ? result.Width : 1);
			result.Height = ((result.Height >= 1) ? result.Height : 1);
			return result;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0001DD9C File Offset: 0x0001CD9C
		private Size adjustSizeEx(Size sz)
		{
			Size result = sz;
			result.Width = ((result.Width >= this.m_TwipsPerPixel) ? result.Width : this.m_TwipsPerPixel);
			result.Height = ((result.Height >= this.m_TwipsPerPixel) ? result.Height : this.m_TwipsPerPixel);
			return result;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001DE00 File Offset: 0x0001CE00
		private int innerWidth(LineStyle style, Size sz)
		{
			int result;
			if (this.isBlankLine(style))
			{
				result = 0;
			}
			else
			{
				result = sz.Width;
			}
			return result;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001DE2C File Offset: 0x0001CE2C
		private int innerHeight(LineStyle style, Size sz)
		{
			int result;
			if (this.isBlankLine(style))
			{
				result = 0;
			}
			else
			{
				result = sz.Height;
			}
			return result;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0001DE58 File Offset: 0x0001CE58
		private int outerWidth(LineStyle style, Size inner, Size outer)
		{
			int result;
			if (this.isBlankLine(style))
			{
				result = 0;
			}
			else if (style == LineStyle.DoubleLine)
			{
				result = outer.Width;
			}
			else
			{
				result = inner.Width;
			}
			return result;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0001DE98 File Offset: 0x0001CE98
		private int outerHeight(LineStyle style, Size inner, Size outer)
		{
			int result;
			if (this.isBlankLine(style))
			{
				result = 0;
			}
			else if (style == LineStyle.DoubleLine)
			{
				result = outer.Height;
			}
			else
			{
				result = inner.Height;
			}
			return result;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0001DED8 File Offset: 0x0001CED8
		public void calcRects(TwipRect contentRect, out Rectangle rcContent, out Rectangle rcInner, out Rectangle rcOuter, out Size szDropShadow)
		{
			szDropShadow = new Size(0, 0);
			rcContent = new Rectangle(0, 0, 0, 0);
			rcInner = new Rectangle(0, 0, 0, 0);
			rcOuter = new Rectangle(0, 0, 0, 0);
			Size size = new Size(this.m_SingleLineBreadth, this.m_SingleLineBreadth);
			Size size2 = new Size(this.m_DoubleLineBreadth, this.m_DoubleLineBreadth);
			size = this.adjustSizeEx(size);
			size2 = this.adjustSizeEx(size2);
			TwipRect twipRect = this.calcPaddedRect(contentRect);
			if (this.m_DrawingType == AdornmentDrawingType.DrawingBox && this.m_BottomEdgeStyle == LineStyle.SingleLine)
			{
				twipRect.bottom -= this.m_LineWidth;
				rcContent.X = twipRect.left;
				rcContent.Y = twipRect.top;
				rcContent.Width = twipRect.getWidth();
				rcContent.Height = twipRect.getHeight() + size.Height;
			}
			else
			{
				rcContent.X = twipRect.left;
				rcContent.Y = twipRect.top;
				rcContent.Width = twipRect.getWidth();
				rcContent.Height = twipRect.getHeight();
			}
			int num = this.innerWidth(this.m_LeftEdgeStyle, size);
			int num2 = this.innerWidth(this.m_RightEdgeStyle, size);
			int num3 = this.innerHeight(this.m_TopEdgeStyle, size);
			int num4 = this.innerHeight(this.m_BottomEdgeStyle, size);
			int num5 = this.innerWidth(this.m_TopEdgeStyle, size);
			int num6 = this.innerWidth(this.m_BottomEdgeStyle, size);
			int num7 = this.outerWidth(this.m_LeftEdgeStyle, size, size2);
			int num8 = this.outerWidth(this.m_RightEdgeStyle, size, size2);
			int num9 = this.outerHeight(this.m_TopEdgeStyle, size, size2);
			int num10 = this.outerHeight(this.m_BottomEdgeStyle, size, size2);
			switch (this.m_DrawingType)
			{
			case AdornmentDrawingType.DrawingObject:
				rcInner.X = rcContent.X - num;
				rcInner.Width = rcContent.Width + num + num2;
				rcInner.Y = rcContent.Y - num3;
				rcInner.Height = rcContent.Height + num3 + num4;
				rcOuter.X = rcContent.X - num7;
				rcOuter.Width = rcContent.Width + num7 + num8;
				rcOuter.Y = rcContent.Y - num9;
				rcOuter.Height = rcContent.Height + num9 + num10;
				break;
			case AdornmentDrawingType.DrawingBox:
				rcInner = rcContent;
				rcOuter.X = rcContent.X + (num7 - num);
				rcOuter.Width = rcContent.Width - (num7 - num) - (num8 - num2);
				rcOuter.Y = rcContent.Y + (num9 - num5);
				rcOuter.Height = rcContent.Height - (num9 - num5) - (num10 - num6);
				break;
			case AdornmentDrawingType.DrawingLine:
				rcInner = rcContent;
				rcOuter.X = rcContent.X - num8;
				rcOuter.Width = rcContent.Width + num8 + num7;
				rcOuter.Y = rcContent.Y - num10;
				rcOuter.Height = rcContent.Height + num10 + num9;
				break;
			}
			szDropShadow.Width = 60;
			szDropShadow.Height = 60;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0001E234 File Offset: 0x0001D234
		public void calcLineBreadths(int width)
		{
			this.m_ThinPenWidth = width;
			this.m_LineGap = ((this.m_ThinPenWidth > 0) ? this.m_ThinPenWidth : this.m_TwipsPerPixel);
			this.m_SingleLineBreadth = this.m_ThinPenWidth;
			this.m_DoubleLineSpacing = this.m_LineGap + this.m_ThinPenWidth;
			this.m_DoubleLineBreadth = this.m_SingleLineBreadth + this.m_DoubleLineSpacing;
		}

		// Token: 0x04001004 RID: 4100
		public const int TwipsPerPoint = 20;

		// Token: 0x04001005 RID: 4101
		public const int DashLineBreadth = 1;

		// Token: 0x04001006 RID: 4102
		public const int DotLineBreadth = 1;

		// Token: 0x04001007 RID: 4103
		public const int DropShadowBreadth = 60;

		// Token: 0x04001008 RID: 4104
		private LineStyle m_LeftEdgeStyle = LineStyle.NoLine;

		// Token: 0x04001009 RID: 4105
		private LineStyle m_RightEdgeStyle = LineStyle.NoLine;

		// Token: 0x0400100A RID: 4106
		private LineStyle m_TopEdgeStyle = LineStyle.NoLine;

		// Token: 0x0400100B RID: 4107
		private LineStyle m_BottomEdgeStyle = LineStyle.NoLine;

		// Token: 0x0400100C RID: 4108
		private bool m_TightHorizontal = false;

		// Token: 0x0400100D RID: 4109
		private bool m_TightVertical = false;

		// Token: 0x0400100E RID: 4110
		private bool m_DropShadow = false;

		// Token: 0x0400100F RID: 4111
		private bool m_PadContentRect = false;

		// Token: 0x04001010 RID: 4112
		private Color m_ForeColor;

		// Token: 0x04001011 RID: 4113
		private Color m_BackColor;

		// Token: 0x04001012 RID: 4114
		private FillStyle m_FillStyle = FillStyle.NullFill;

		// Token: 0x04001013 RID: 4115
		private AdornmentDrawingType m_DrawingType = AdornmentDrawingType.DrawingObject;

		// Token: 0x04001014 RID: 4116
		private int m_LineGap = 0;

		// Token: 0x04001015 RID: 4117
		private int m_ThinPenWidth = 0;

		// Token: 0x04001016 RID: 4118
		private int m_SingleLineBreadth = 0;

		// Token: 0x04001017 RID: 4119
		private int m_DoubleLineBreadth = 0;

		// Token: 0x04001018 RID: 4120
		private int m_DoubleLineSpacing = 0;

		// Token: 0x04001019 RID: 4121
		private int m_LineWidth = 0;

		// Token: 0x0400101A RID: 4122
		private TwipSize m_CornerEllipse;

		// Token: 0x0400101B RID: 4123
		private ArrayList m_PropertyMap = new ArrayList();

		// Token: 0x0400101C RID: 4124
		private int m_TwipsPerPixel = 15;
	}
}
