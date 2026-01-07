using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000086 RID: 134
	internal class JNSAI : JNSAC
	{
		// Token: 0x06001213 RID: 4627 RVA: 0x000725EA File Offset: 0x000707EA
		internal JNSAI(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x000725F4 File Offset: 0x000707F4
		internal override void PaintGridlines(Graphics g, JNSN item, Rectangle rect)
		{
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x000725F8 File Offset: 0x000707F8
		internal override Brush GetBackBrush(Rectangle rect, JNSN item, GridEXFormatStyle style, bool selected, bool focused)
		{
			if (this.a.a())
			{
				rect.Inflate(1, 1);
				return new LinearGradientBrush(rect, this.a.a().a(GridColors.GroupByBoxInfo), this.a.a().a(GridColors.GroupByBoxInfoGradient), 90f);
			}
			if (this.a.b)
			{
				rect.Inflate(1, 1);
				return new LinearGradientBrush(rect, this.a.a().a(GridColors.GroupByBoxInfo), this.a.a().a(GridColors.GroupByBoxInfoGradient), 0f);
			}
			return base.GetBackBrush(rect, item, style, selected, focused);
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x000726A0 File Offset: 0x000708A0
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			if (this.a.a() != null)
			{
				Brush backBrush = this.GetBackBrush(rect, item, style, selected, focused);
				if (backBrush != null)
				{
					GraphicsPath graphicsPath = new GraphicsPath();
					graphicsPath.AddArc(rect.X, rect.Y, 8, 8, 180f, 90f);
					graphicsPath.AddLine(rect.X + 4, rect.Y, rect.Right - 4, rect.Y);
					graphicsPath.AddArc(rect.Right - 8, rect.Y, 8, 8, 270f, 90f);
					graphicsPath.AddLine(rect.Right, rect.Y + 4, rect.Right, rect.Bottom - 4);
					graphicsPath.AddArc(rect.Right - 8, rect.Bottom - 8, 8, 8, 0f, 90f);
					graphicsPath.AddLine(rect.Right - 4, rect.Bottom, rect.X + 4, rect.Bottom);
					graphicsPath.AddArc(rect.X, rect.Bottom - 8, 8, 8, 90f, 90f);
					graphicsPath.AddLine(rect.X, rect.Bottom - 4, rect.X, rect.Y + 4);
					g.SmoothingMode = SmoothingMode.AntiAlias;
					g.FillPath(backBrush, graphicsPath);
					backBrush.Dispose();
					Pen pen = new Pen(this.a.a().a(GridColors.HeaderBorder));
					pen.Dispose();
					g.SmoothingMode = SmoothingMode.Default;
					graphicsPath.Dispose();
					return;
				}
			}
			else if (this.a.a())
			{
				Brush backBrush2 = this.GetBackBrush(rect, item, style, selected, focused);
				if (backBrush2 != null)
				{
					g.FillRectangle(backBrush2, rect);
					backBrush2.Dispose();
					return;
				}
			}
			else
			{
				base.PaintBackground(g, item, style, rect, selected, focused);
			}
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x00072883 File Offset: 0x00070A83
		internal override void PaintBackgroundImage(Graphics g, Rectangle rect, GridEXFormatStyle style)
		{
			if (this.a.b)
			{
				return;
			}
			base.PaintBackgroundImage(g, rect, style);
		}
	}
}
