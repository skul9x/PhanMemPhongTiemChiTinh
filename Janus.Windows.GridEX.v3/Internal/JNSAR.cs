using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.GridEX.Data;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000093 RID: 147
	internal class JNSAR : JNSAC
	{
		// Token: 0x06001245 RID: 4677 RVA: 0x00075440 File Offset: 0x00073640
		internal JNSAR(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x0007544A File Offset: 0x0007364A
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0007544C File Offset: 0x0007364C
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			Rectangle rectangle = new Rectangle(0, 0, rect.Height - 4, rect.Height - 4);
			rectangle.X = rect.X + (rect.Width - rectangle.Width) / 2;
			rectangle.Y = rect.Y + (rect.Height - rectangle.Height) / 2;
			Color a_ = style.ForeColor;
			if (this.a.a() == VisualStyle.Standard)
			{
				if (this.a.b)
				{
					this.a(g, rect, selected);
					if (selected)
					{
						if (item.c)
						{
							a_ = this.a.a().a(GridColors.CardCaptionGradient);
						}
						else
						{
							a_ = this.a.a().a(GridColors.SelectedCardCaptionText);
						}
					}
					else if (item.c)
					{
						a_ = Color.FromArgb(124, this.a.a().a(GridColors.CardCaptionText));
					}
					else
					{
						a_ = this.a.a().a(GridColors.CardCaptionText);
					}
				}
				else if (item.c)
				{
					JNSAC.a(g, rectangle, Appearance.RaisedLight, style.i());
					rectangle.Inflate(-1, -1);
				}
			}
			else if (item.c)
			{
				a_ = Color.Black;
				Brush brush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 0, 1), this.a.a().a(GridColors.HotElement), this.a.a().a(GridColors.HotElementGradient), 90f);
				g.FillRectangle(brush, rectangle);
				brush.Dispose();
				if (this.a.a() == null)
				{
					Pen pen = new Pen(this.a.a().a(GridColors.HotElementBorder));
					JNSDI.a(g, pen, rectangle);
					pen.Dispose();
				}
			}
			else if (this.a.b)
			{
				if (selected)
				{
					a_ = this.a.a().a(GridColors.SelectedCardCaptionText);
				}
				else
				{
					a_ = this.a.a().a(GridColors.CardCaptionText);
				}
			}
			if (!JNSEE.a(item.a.GridEXRow.a()).b())
			{
				JNSAC.a(g, JNSDI.a(JNSCD.c(), Color.Magenta), rectangle, a_, false, ImageHorizontalAlignment.Center, this.a.RightToLeft);
				return;
			}
			JNSAC.a(g, JNSDI.a(JNSCD.d(), Color.Magenta), rectangle, a_, false, ImageHorizontalAlignment.Center, this.a.RightToLeft);
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x000756C4 File Offset: 0x000738C4
		private new void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			A_2.Inflate(-2, -2);
			A_2.Height--;
			if (A_2.Width != A_2.Height)
			{
				if (A_2.Width > A_2.Height)
				{
					A_2.Width = A_2.Height;
				}
				else
				{
					A_2.Height = A_2.Width;
				}
			}
			Brush brush;
			Pen pen;
			if (A_3)
			{
				brush = new SolidBrush(Color.FromArgb(192, this.a.a().a(GridColors.SelectedCardCaption)));
				pen = new Pen(Color.FromArgb(124, this.a.a().a(GridColors.CardCaption)));
			}
			else
			{
				brush = new SolidBrush(Color.FromArgb(192, this.a.a().a(GridColors.SelectedCardCaptionText)));
				pen = new Pen(Color.FromArgb(124, this.a.a().a(GridColors.CardCaptionText)));
			}
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.FillEllipse(brush, A_2);
			A_1.DrawEllipse(pen, A_2);
			A_1.SmoothingMode = SmoothingMode.Default;
			pen.Dispose();
			brush.Dispose();
		}
	}
}
