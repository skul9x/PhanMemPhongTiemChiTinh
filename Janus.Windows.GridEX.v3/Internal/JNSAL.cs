using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000089 RID: 137
	internal class JNSAL : JNSAK
	{
		// Token: 0x0600121D RID: 4637 RVA: 0x00072FF6 File Offset: 0x000711F6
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

		// Token: 0x0600121E RID: 4638 RVA: 0x00073020 File Offset: 0x00071220
		internal JNSAL(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
			if (this.a.a() && !this.a.IsPrinting())
			{
				this.a = JNSAT.a(this.a.a(), false);
				this.b = JNSAT.a(this.a.a(), true);
				return;
			}
			if (this.a.b)
			{
				this.a = new JNSAU(owner, drawingStyle);
			}
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x00073098 File Offset: 0x00071298
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			GridEXRow gridEXRow = item.a.GridEXRow;
			if (gridEXRow.GridEX != null && gridEXRow.GridEX.GroupRowVisualStyle == GroupRowVisualStyle.Outlook2003)
			{
				int num = (int)((float)(rect.Height - 1) * 0.33f);
				rect.Y += num;
				rect.Height -= num;
			}
			rect.Width++;
			if (gridEXRow.Children > 0)
			{
				if (this.a.a() && !this.a.IsPrinting())
				{
					if (item.a().Expanded)
					{
						if (this.b != null)
						{
							g.DrawImageUnscaled(this.b, rect.X + (rect.Width - this.b.Width) / 2, rect.Y + (rect.Height - this.b.Height) / 2);
							return;
						}
					}
					else if (this.a != null)
					{
						g.DrawImageUnscaled(this.a, rect.X + (rect.Width - this.a.Width) / 2, rect.Y + (rect.Height - this.a.Height) / 2);
						return;
					}
				}
				else
				{
					bool flag = item.a().Expanded;
					Rectangle rectangle = new Rectangle(0, 0, 14, 14);
					rectangle.X = rect.X + (rect.Width - rectangle.Width) / 2;
					rectangle.Y = rect.Y + (rect.Height - rectangle.Height) / 2;
					rect = rectangle;
					if (this.a.b)
					{
						this.a.PaintBackground(g, item, style, rect, false, false);
						this.a.PaintAddornments(g, item, style, rect);
					}
					else
					{
						Color color = Color.Empty;
						if (this.a != null)
						{
							color = this.a.i();
						}
						if (color.IsEmpty)
						{
							color = SystemColors.Control;
						}
						Brush brush = new SolidBrush(color);
						g.FillRectangle(brush, rect);
						brush.Dispose();
						if (this.a.IsPrinting())
						{
							Pen pen = new Pen(JNSDI.a(style.i(), Color.Black, 0.5f));
							JNSDI.a(g, pen, rect);
							pen.Dispose();
							if (this.a.PrintDocument.PrintCollapsedRows)
							{
								flag = true;
							}
						}
						else
						{
							JNSAC.a(g, rect, Appearance.RaisedLight, color);
						}
					}
					rect.Inflate(-4, -4);
					rect.Width -= 2;
					rect.Height -= 2;
					g.DrawLine(Pens.Black, rect.X, rect.Y + rect.Height / 2, rect.Right, rect.Y + rect.Height / 2);
					if (!flag)
					{
						g.DrawLine(Pens.Black, rect.X + rect.Width / 2, rect.Y, rect.X + rect.Width / 2, rect.Bottom);
					}
				}
			}
		}

		// Token: 0x0400064D RID: 1613
		private new Image a;

		// Token: 0x0400064E RID: 1614
		private new Image b;

		// Token: 0x0400064F RID: 1615
		private new JNSAU a;

		// Token: 0x04000650 RID: 1616
		internal new GridEXFormatStyle a;

		// Token: 0x04000651 RID: 1617
		internal new GridEXTable a;
	}
}
