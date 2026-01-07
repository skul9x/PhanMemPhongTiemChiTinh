using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200008F RID: 143
	internal class JNSAT : JNSAS
	{
		// Token: 0x06001236 RID: 4662 RVA: 0x000749F6 File Offset: 0x00072BF6
		internal override void OnDispose()
		{
			if (this.a != null)
			{
				this.a.Dispose();
			}
			if (this.b != null)
			{
				this.b.Dispose();
			}
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00074A20 File Offset: 0x00072C20
		internal JNSAT(JNSAB owner, JNSDD drawingStyle, Color treelineColor, bool treelines) : base(owner, drawingStyle, treelineColor, treelines)
		{
			if (this.a.b || this.a.a())
			{
				this.a = JNSAT.a(this.a.a(), false);
				this.b = JNSAT.a(this.a.a(), true);
			}
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x00074A80 File Offset: 0x00072C80
		internal new static Image a(JNSDC A_0, bool A_1)
		{
			Bitmap bitmap = new Bitmap(14, 14);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			graphics.Clear(Color.Transparent);
			Rectangle rectangle = new Rectangle(1, 1, 11, 11);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, Color.White, A_0.a(GridColors.HeaderBorder), LinearGradientMode.ForwardDiagonal);
			linearGradientBrush.Blend = new Blend(3)
			{
				Positions = new float[]
				{
					0f,
					0.3f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.1f,
					1f
				}
			};
			graphics.FillRectangle(linearGradientBrush, rectangle);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(JNSDI.a(A_0.a(GridColors.Header), Color.White, 0.5f));
			JNSDI.a(graphics, pen, rectangle);
			pen.Dispose();
			pen = new Pen(JNSDI.a(A_0.a(GridColors.ControlBorder), Color.White, 0.75f));
			graphics.DrawLine(pen, rectangle.X, rectangle.Y + 1, rectangle.X, rectangle.Bottom - 2);
			graphics.DrawLine(pen, rectangle.X + 1, rectangle.Y, rectangle.Right - 2, rectangle.Y);
			pen.Dispose();
			pen = new Pen(JNSDI.a(A_0.a(GridColors.ControlBorder), Color.Black, 0.75f));
			graphics.DrawLine(pen, rectangle.Right - 1, rectangle.Y + 1, rectangle.Right - 1, rectangle.Bottom - 2);
			graphics.DrawLine(pen, rectangle.X + 1, rectangle.Bottom - 1, rectangle.Right - 2, rectangle.Bottom - 1);
			rectangle.Inflate(-3, -3);
			rectangle.Width--;
			rectangle.Height--;
			graphics.DrawLine(pen, rectangle.X, rectangle.Y + rectangle.Height / 2, rectangle.Right, rectangle.Y + rectangle.Height / 2);
			if (!A_1)
			{
				graphics.DrawLine(pen, rectangle.X + rectangle.Width / 2, rectangle.Y, rectangle.X + rectangle.Width / 2, rectangle.Bottom);
			}
			pen.Dispose();
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00074CF8 File Offset: 0x00072EF8
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			base.a(g, item, rect, Rectangle.Empty);
			if (this.a.a() || this.a.b)
			{
				Image image;
				if (item.a.GridEXRow.Expanded)
				{
					image = this.b;
				}
				else
				{
					image = this.a;
				}
				if (image != null)
				{
					Rectangle rect2 = new Rectangle(rect.X + (rect.Width - image.Width) / 2, rect.Y + (rect.Height - image.Height) / 2, image.Width, image.Height);
					g.DrawImageUnscaled(image, rect2);
					return;
				}
			}
			else
			{
				if (this.a.b)
				{
					this.a(g, rect, item.a.GridEXRow.Expanded);
					return;
				}
				bool flag = item.a.GridEXRow.Expanded;
				if (this.a.IsPrinting() && this.a.PrintDocument.PrintCollapsedRows)
				{
					flag = true;
				}
				Rectangle rectangle = new Rectangle(0, 0, 9, 9);
				rectangle.X = rect.X + (rect.Width - rectangle.Width) / 2 + 1;
				rectangle.Y = rect.Y + (rect.Height - rectangle.Height) / 2 + 1;
				rect = rectangle;
				g.FillRectangle(SystemBrushes.Window, rect);
				Pen pen = new Pen(this.a);
				JNSDI.a(g, pen, rect);
				pen.Dispose();
				rect.Inflate(-2, -2);
				rect.Width--;
				rect.Height--;
				g.DrawLine(SystemPens.WindowText, rect.X, rect.Y + rect.Height / 2, rect.Right, rect.Y + rect.Height / 2);
				if (!flag)
				{
					g.DrawLine(SystemPens.WindowText, rect.X + rect.Width / 2, rect.Y, rect.X + rect.Width / 2, rect.Bottom);
				}
			}
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00074F2A File Offset: 0x0007312A
		private new void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			if (A_3)
			{
				if (!JNSEF.a(VisualStyleElement.TreeView.Glyph.Opened))
				{
					return;
				}
			}
			else if (!JNSEF.a(VisualStyleElement.TreeView.Glyph.Closed))
			{
				return;
			}
			JNSEF.a.DrawBackground(A_1, A_2);
		}

		// Token: 0x04000657 RID: 1623
		private new Image a;

		// Token: 0x04000658 RID: 1624
		private new Image b;
	}
}
