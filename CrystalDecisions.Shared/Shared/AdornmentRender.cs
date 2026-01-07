using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000002 RID: 2
	[CLSCompliant(true)]
	public class AdornmentRender
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020E4 File Offset: 0x000010E4
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000020FC File Offset: 0x000010FC
		public int TwipsPerPixel
		{
			get
			{
				return this.m_TwipsPerPixel;
			}
			set
			{
				this.m_TwipsPerPixel = value;
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002108 File Offset: 0x00001108
		public void Render(Adornment adornment, TwipRect contentRect, Graphics g)
		{
			adornment.TwipsPerPixel = this.m_TwipsPerPixel;
			Rectangle rect;
			Rectangle rectangle;
			Rectangle rectangle2;
			Size size;
			adornment.calcRects(contentRect, out rect, out rectangle, out rectangle2, out size);
			TwipSize twipSize = new TwipSize(adornment.ThinPenWidth, adornment.ThinPenWidth);
			if (twipSize.Width < this.m_TwipsPerPixel)
			{
				twipSize.Width = this.m_TwipsPerPixel;
			}
			if (twipSize.Height < this.m_TwipsPerPixel)
			{
				twipSize.Height = this.m_TwipsPerPixel;
			}
			Size size2 = new Size(twipSize.Width / this.m_TwipsPerPixel, twipSize.Height / this.m_TwipsPerPixel);
			if (size2.Width < 1)
			{
				size2.Width = 1;
			}
			if (size2.Height < 1)
			{
				size2.Height = 1;
			}
			bool flag = false;
			if (adornment.TopEdgeStyle == adornment.LeftEdgeStyle && adornment.TopEdgeStyle == adornment.RightEdgeStyle && adornment.TopEdgeStyle == adornment.BottomEdgeStyle && adornment.TopEdgeStyle != LineStyle.FirstInvalidLineStyle && adornment.CornerEllipse.Width != 0 && adornment.CornerEllipse.Height != 0 && !adornment.DropShadow)
			{
				flag = true;
			}
			if (adornment.BackColor != Color.Empty && adornment.BackColor != Color.Transparent && adornment.FillStyle != FillStyle.NullFill && !flag)
			{
				Brush brush = null;
				switch (adornment.FillStyle)
				{
				case FillStyle.SolidFill:
					brush = new SolidBrush(adornment.BackColor);
					break;
				case FillStyle.HorizontalFill:
					brush = new HatchBrush(HatchStyle.Horizontal, adornment.BackColor);
					break;
				case FillStyle.VerticalFill:
					brush = new HatchBrush(HatchStyle.Vertical, adornment.BackColor);
					break;
				case FillStyle.CrossFill:
					brush = new HatchBrush(HatchStyle.Cross, adornment.BackColor);
					break;
				case FillStyle.BDiagonalFill:
					brush = new HatchBrush(HatchStyle.BackwardDiagonal, adornment.BackColor);
					break;
				case FillStyle.FDiagonalFill:
					brush = new HatchBrush(HatchStyle.ForwardDiagonal, adornment.BackColor);
					break;
				case FillStyle.DiagCrossFill:
					brush = new HatchBrush(HatchStyle.DiagonalCross, adornment.BackColor);
					break;
				}
				g.FillRectangle(brush, rect);
			}
			if (adornment.DrawingType == AdornmentDrawingType.DrawingBox && (rect.Width < twipSize.Width || rect.Height < twipSize.Height))
			{
				this.drawSingle(rect, adornment.ForeColor, g);
			}
			else if (!flag)
			{
				switch (adornment.TopEdgeStyle)
				{
				case LineStyle.SingleLine:
					this.drawSingle(new Rectangle(rectangle2.X, rectangle2.Y, rectangle2.Width, twipSize.Height), adornment.ForeColor, g);
					goto IL_3B9;
				case LineStyle.DoubleLine:
					this.drawDouble(new Rectangle(rectangle2.X, rectangle2.Y, rectangle2.Width, twipSize.Height), new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, twipSize.Height), adornment.ForeColor, g);
					goto IL_3B9;
				case LineStyle.DashLine:
					break;
				case LineStyle.DotLine:
					break;
				default:
					goto IL_3B9;
				}
				if (adornment.LineWidth > 20)
				{
					this.drawSingle(new Rectangle(rectangle2.X, rectangle2.Y, rectangle2.Width, twipSize.Height), adornment.ForeColor, g);
				}
				else
				{
					this.drawWithPen(adornment.TopEdgeStyle, new Point(rectangle2.X, rectangle2.Y), new Point(rectangle2.Right, rectangle2.Y), adornment.ForeColor, g);
				}
				IL_3B9:
				switch (adornment.BottomEdgeStyle)
				{
				case LineStyle.SingleLine:
					this.drawSingle(new Rectangle(rectangle2.X, rectangle2.Bottom - twipSize.Height, rectangle2.Width, twipSize.Height), adornment.ForeColor, g);
					goto IL_51C;
				case LineStyle.DoubleLine:
					this.drawDouble(new Rectangle(rectangle2.X, rectangle2.Bottom - twipSize.Height, rectangle2.Width, twipSize.Height), new Rectangle(rectangle.X, rectangle.Bottom - twipSize.Height, rectangle.Width, twipSize.Height), adornment.ForeColor, g);
					goto IL_51C;
				case LineStyle.DashLine:
					break;
				case LineStyle.DotLine:
					break;
				default:
					goto IL_51C;
				}
				if (adornment.LineWidth > 20)
				{
					this.drawSingle(new Rectangle(rectangle2.X, rectangle.Bottom - twipSize.Height, rectangle2.Width, twipSize.Height), adornment.ForeColor, g);
				}
				else
				{
					this.drawWithPen(adornment.BottomEdgeStyle, new Point(rectangle2.Right, rectangle2.Bottom - this.m_TwipsPerPixel), new Point(rectangle2.X, rectangle2.Bottom - this.m_TwipsPerPixel), adornment.ForeColor, g);
				}
				IL_51C:
				switch (adornment.RightEdgeStyle)
				{
				case LineStyle.SingleLine:
					this.drawSingle(new Rectangle(rectangle2.Right - twipSize.Width, rectangle2.Y, twipSize.Width, rectangle2.Height), adornment.ForeColor, g);
					goto IL_679;
				case LineStyle.DoubleLine:
					this.drawDouble(new Rectangle(rectangle2.Right - twipSize.Width, rectangle2.Y, twipSize.Width, rectangle2.Height), new Rectangle(rectangle.Right - twipSize.Width, rectangle.Y, twipSize.Width, rectangle.Height), adornment.ForeColor, g);
					goto IL_679;
				case LineStyle.DashLine:
					break;
				case LineStyle.DotLine:
					break;
				default:
					goto IL_679;
				}
				if (adornment.LineWidth > 20)
				{
					this.drawSingle(new Rectangle(rectangle2.Right - twipSize.Width, rectangle2.Y, twipSize.Width, rectangle2.Height), adornment.ForeColor, g);
				}
				else
				{
					this.drawWithPen(adornment.RightEdgeStyle, new Point(rectangle2.Right, rectangle2.Y), new Point(rectangle2.Right, rectangle2.Bottom - twipSize.Height), adornment.ForeColor, g);
				}
				IL_679:
				switch (adornment.LeftEdgeStyle)
				{
				case LineStyle.SingleLine:
					this.drawSingle(new Rectangle(rectangle2.X, rectangle2.Y, twipSize.Width, rectangle2.Height), adornment.ForeColor, g);
					goto IL_7B5;
				case LineStyle.DoubleLine:
					this.drawDouble(new Rectangle(rectangle2.X, rectangle2.Y, twipSize.Width, rectangle2.Height), new Rectangle(rectangle.X, rectangle.Y, twipSize.Width, rectangle.Height), adornment.ForeColor, g);
					goto IL_7B5;
				case LineStyle.DashLine:
					break;
				case LineStyle.DotLine:
					break;
				default:
					goto IL_7B5;
				}
				if (adornment.LineWidth > 20)
				{
					this.drawSingle(new Rectangle(rectangle2.X, rectangle2.Y, twipSize.Width, rectangle2.Height), adornment.ForeColor, g);
				}
				else
				{
					this.drawWithPen(adornment.LeftEdgeStyle, new Point(rectangle2.X, rectangle2.Bottom - this.m_TwipsPerPixel), new Point(rectangle2.X, rectangle2.Y), adornment.ForeColor, g);
				}
				IL_7B5:;
			}
			if (adornment.DropShadow)
			{
				Rectangle rectangle3 = new Rectangle(0, 0, 0, 0);
				Brush brush2 = new SolidBrush(adornment.ForeColor);
				rectangle3.X = rectangle2.Right;
				rectangle3.Width = size.Width;
				if (adornment.TopEdgeStyle == LineStyle.BlankLine)
				{
					rectangle3.Y = rectangle2.Y;
				}
				else
				{
					rectangle3.Y = rectangle2.Y + size.Height;
				}
				if (adornment.BottomEdgeStyle == LineStyle.BlankLine)
				{
					rectangle3.Height = rectangle2.Y + rectangle2.Height - rectangle3.Y;
				}
				else
				{
					rectangle3.Height = rectangle2.Y + rectangle2.Height - rectangle3.Y + size.Height;
				}
				Rectangle rect2 = rectangle3;
				g.FillRectangle(brush2, rect2);
				if (adornment.BottomEdgeStyle != LineStyle.BlankLine)
				{
					rectangle3.X = rectangle2.X + size.Width;
					rectangle3.Y = rectangle2.Y + rectangle2.Height;
					rectangle3.Width = rectangle2.Width;
					rectangle3.Height = size.Height;
					g.FillRectangle(brush2, rectangle3);
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002A24 File Offset: 0x00001A24
		protected void drawSingle(Rectangle rect, Color color, Graphics g)
		{
			SolidBrush solidBrush = new SolidBrush(color);
			g.FillRectangle(solidBrush, rect);
			solidBrush.Dispose();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002A4C File Offset: 0x00001A4C
		protected void drawDouble(Rectangle pRectOuter, Rectangle pRectInner, Color color, Graphics g)
		{
			if (pRectOuter.Width > 0 && pRectOuter.Height > 0)
			{
				this.drawSingle(pRectOuter, color, g);
			}
			this.drawSingle(pRectInner, color, g);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002A90 File Offset: 0x00001A90
		protected void drawWithPen(LineStyle style, Point startPt, Point endPt, Color color, Graphics g)
		{
			Pen pen = new Pen(color, (float)this.m_TwipsPerPixel);
			pen.DashStyle = ((style == LineStyle.DashLine) ? DashStyle.Dash : DashStyle.Dot);
			g.DrawLine(pen, startPt, endPt);
			pen.Dispose();
		}

		// Token: 0x04000001 RID: 1
		private int m_TwipsPerPixel = 15;
	}
}
