using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000094 RID: 148
	internal class JNSAQ : JNSAC
	{
		// Token: 0x06001249 RID: 4681 RVA: 0x000757DA File Offset: 0x000739DA
		internal JNSAQ(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x000757E4 File Offset: 0x000739E4
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			rect.Width--;
			if (this.a.a() != null)
			{
				base.PaintBackground(g, item, style, rect, selected, focused);
				Rectangle a_ = new Rectangle(rect.X - 1, rect.Y - 1, rect.Width + 2, rect.Height + 1);
				if (!item.a.GridEXRow.Expanded)
				{
					a_.Height++;
				}
				Pen pen = new Pen(this.a.a().BorderColor);
				JNSDI.a(g, pen, a_);
				pen.Dispose();
				return;
			}
			if (!this.a.b)
			{
				base.PaintBackground(g, item, style, rect, selected, focused);
				return;
			}
			Brush backBrush = this.GetBackBrush(rect, item, style, selected, focused);
			rect.Height--;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddPolygon(new Point[]
			{
				new Point(rect.Left, rect.Bottom),
				new Point(rect.Left, rect.Top + 2),
				new Point(rect.Left + 2, rect.Top),
				new Point(rect.Right - 2, rect.Top),
				new Point(rect.Right, rect.Top + 2),
				new Point(rect.Right, rect.Bottom),
				new Point(rect.Left, rect.Bottom)
			});
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.FillPath(backBrush, graphicsPath);
			Pen pen2 = new Pen(this.a.a().a(GridColors.Gridline));
			g.DrawPath(pen2, graphicsPath);
			pen2.Dispose();
			g.SmoothingMode = SmoothingMode.Default;
			backBrush.Dispose();
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00075A10 File Offset: 0x00073C10
		internal override Brush GetBackBrush(Rectangle rect, JNSN item, GridEXFormatStyle style, bool selected, bool focused)
		{
			Color color = Color.Empty;
			Color color2 = Color.Empty;
			if (this.a.a())
			{
				if (this.a.a() != null)
				{
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rect, 0, 1), Color.Transparent, Color.Transparent, 90f);
					ColorBlend colorBlend;
					if (selected && focused)
					{
						colorBlend = new ColorBlend();
						colorBlend.Colors = new Color[]
						{
							this.a.a().a(Office2007Colors.CardCaptionSelected1),
							this.a.a().a(Office2007Colors.CardCaptionSelected2),
							this.a.a().a(Office2007Colors.CardCaptionSelected3),
							this.a.a().a(Office2007Colors.CardCaptionSelected4)
						};
						colorBlend.Positions = new float[]
						{
							0f,
							0.35f,
							0.35f,
							1f
						};
					}
					else
					{
						colorBlend = new ColorBlend();
						colorBlend.Colors = new Color[]
						{
							this.a.a().a(Office2007Colors.CardCaption1),
							this.a.a().a(Office2007Colors.CardCaption2),
							this.a.a().a(Office2007Colors.CardCaption3),
							this.a.a().a(Office2007Colors.CardCaption4)
						};
						colorBlend.Positions = new float[]
						{
							0f,
							0.35f,
							0.35f,
							1f
						};
					}
					linearGradientBrush.InterpolationColors = colorBlend;
					return linearGradientBrush;
				}
				if (this.a.b)
				{
					if (selected)
					{
						color = this.a.a().a(GridColors.SelectedCardCaption);
						color2 = this.a.a().a(GridColors.SelectedCardCaptionGradient);
					}
					else
					{
						color = this.a.a().a(GridColors.CardCaption);
						color2 = this.a.a().a(GridColors.CardCaptionGradient);
					}
				}
				else
				{
					if (selected && focused)
					{
						return base.GetBackBrush(rect, item, style, selected, focused);
					}
					color = style.BackColor;
					color2 = style.BackColorGradient;
					if (color2.IsEmpty)
					{
						color2 = JNSDI.a(color, Color.Black, 0.25f);
					}
				}
				rect.Inflate(1, 1);
				return new LinearGradientBrush(rect, color, color2, LinearGradientMode.Horizontal);
			}
			else
			{
				if (this.a.b)
				{
					rect.Inflate(1, 1);
					if (selected)
					{
						color = this.a.a().a(GridColors.SelectedCardCaption);
						color2 = this.a.a().a(GridColors.SelectedCardCaptionGradient);
					}
					else
					{
						color = this.a.a().a(GridColors.CardCaption);
						color2 = this.a.a().a(GridColors.CardCaptionGradient);
					}
					return new LinearGradientBrush(rect, color, color2, 0f);
				}
				return base.GetBackBrush(rect, item, style, selected, focused);
			}
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x00075D08 File Offset: 0x00073F08
		internal override Brush GetForeBrush(GridEXFormatStyle style, bool selected, bool focused)
		{
			if (!this.a.b)
			{
				return base.GetForeBrush(style, selected, focused);
			}
			if (selected)
			{
				return new SolidBrush(this.a.a().a(GridColors.SelectedCardCaptionText));
			}
			return new SolidBrush(this.a.a().a(GridColors.CardCaptionText));
		}
	}
}
