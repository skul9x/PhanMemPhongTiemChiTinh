using System;
using System.Drawing;
using Janus.Windows.GridEX.Data;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200008D RID: 141
	internal class JNSAY : JNSAU
	{
		// Token: 0x0600122D RID: 4653 RVA: 0x000743C1 File Offset: 0x000725C1
		internal JNSAY(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x000743CC File Offset: 0x000725CC
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect) || item == null || item.a() == null)
			{
				return;
			}
			if (this.a.RightToLeft)
			{
				rect.X += 16;
			}
			rect.Width -= 16;
			if (rect.Width < 0)
			{
				return;
			}
			base.PaintForeground(g, item, style, rect, false, false);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00074434 File Offset: 0x00072634
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
			base.PaintAddornments(g, item, style, rect);
			if (item.a != null && item.a.GridEXRow != null)
			{
				GridEX gridEX = item.a.GridEXRow.GridEX;
				if (gridEX == null)
				{
					return;
				}
				bool flag = gridEX.Row == item.a.GridEXRow.Position;
				if (item.a.GridEXRow.a() is JNSCZ)
				{
					flag = false;
				}
				bool flag2 = item.a.GridEXRow.RowType == RowType.FilterRow;
				bool flag3 = item.a.GridEXRow.RowType == RowType.NewRecord;
				bool flag4 = item.a.GridEXRow.RowType == RowType.TotalRow;
				bool flag5 = false;
				if (flag && !flag2 && item.a.GridEXRow.a())
				{
					flag5 = true;
				}
				Color a_ = this.a.a().a(GridColors.HeaderBorder);
				if (this.a.a() == VisualStyle.Standard && !this.a.b && style != null && !style.ForeColor.IsEmpty)
				{
					a_ = style.ForeColor;
				}
				if (flag5)
				{
					if (!this.a.IsPrinting())
					{
						JNSAC.a(g, JNSDI.a(JNSCD.h(), Color.Magenta), rect, a_, this.a.RightToLeft, ImageHorizontalAlignment.Far, this.a.RightToLeft);
					}
				}
				else if (flag2)
				{
					JNSAC.a(g, JNSDI.a(JNSCD.j(), Color.Magenta), rect, a_, this.a.RightToLeft, ImageHorizontalAlignment.Far, this.a.RightToLeft);
				}
				else if (flag4)
				{
					JNSAC.a(g, JNSDI.a(JNSCD.F(), Color.Magenta), rect, a_, false, ImageHorizontalAlignment.Far, this.a.RightToLeft);
				}
				else if (flag)
				{
					if (!this.a.IsPrinting())
					{
						JNSAC.a(g, JNSDI.a(JNSCD.e(), Color.Magenta), rect, a_, this.a.RightToLeft, ImageHorizontalAlignment.Far, this.a.RightToLeft);
					}
				}
				else if (flag3)
				{
					JNSAC.a(g, JNSDI.a(JNSCD.t(), Color.Magenta), rect, a_, this.a.RightToLeft, ImageHorizontalAlignment.Far, this.a.RightToLeft);
				}
				if (gridEX.ShowErrors && item.a.GridEXRow.b().Length > 0)
				{
					Image image = gridEX.bt();
					if (image != null)
					{
						Rectangle a_2 = rect;
						a_2.Inflate(-2, -2);
						JNSDI.a(g, null, global::a.a(""), image, a_2, ImageHorizontalAlignment.Far, ImageVerticalAlignment.Center, null, null, item.a(this.a.RightToLeft), -1, null, this.a.IsPrinting());
					}
				}
			}
		}
	}
}
