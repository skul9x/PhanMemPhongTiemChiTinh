using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000099 RID: 153
	internal class JNSAN : JNSAC
	{
		// Token: 0x06001257 RID: 4695 RVA: 0x000765B6 File Offset: 0x000747B6
		internal JNSAN(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x000765C0 File Offset: 0x000747C0
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x000765C2 File Offset: 0x000747C2
		internal override void PaintGridlines(Graphics g, JNSN item, Rectangle rect)
		{
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x000765C4 File Offset: 0x000747C4
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			if (this.a.a() == VisualStyle.Office2007)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), this.a.a().a(GridColors.GroupByBox), this.a.a().a(GridColors.GroupByBoxGradient), 90f);
				linearGradientBrush.Blend = new Blend
				{
					Factors = new float[]
					{
						0f,
						1f,
						1f
					},
					Positions = new float[]
					{
						0f,
						0.5f,
						1f
					}
				};
				g.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
				return;
			}
			if (this.a.b)
			{
				Brush brush = new LinearGradientBrush(Rectangle.Inflate(rect, 1, 1), this.a.a().a(GridColors.GroupByBox), this.a.a().a(GridColors.GroupByBoxGradient), 90f);
				g.FillRectangle(brush, rect);
				brush.Dispose();
				return;
			}
			base.PaintBackground(g, item, style, rect, false, false);
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x000766E0 File Offset: 0x000748E0
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
		}
	}
}
