using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000088 RID: 136
	internal class JNSAJ : JNSAC
	{
		// Token: 0x0600121A RID: 4634 RVA: 0x00072E10 File Offset: 0x00071010
		internal JNSAJ(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
			this.a = new Rectangle(0, 0, 200, 200);
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x00072E34 File Offset: 0x00071034
		internal override Brush GetBackBrush(Rectangle rect, JNSN item, GridEXFormatStyle style, bool selected, bool focused)
		{
			if (selected && focused)
			{
				return base.GetBackBrush(rect, item, style, selected, focused);
			}
			Rectangle rect2 = rect;
			GridEX gridEX = null;
			if (item != null && item.a != null && item.a.GridEXRow != null)
			{
				gridEX = item.a.GridEXRow.GridEX;
			}
			if (gridEX != null && gridEX.GroupRowVisualStyle == GroupRowVisualStyle.UseRowStyle)
			{
				return base.GetBackBrush(rect, item, style, selected, focused);
			}
			if (gridEX != null && gridEX.GroupRowVisualStyle == GroupRowVisualStyle.Outlook2003 && (item.a == LayoutItemType.GroupHeaderRow || item.a == LayoutItemType.GroupExpandBox))
			{
				GridEXFormatStyle gridEXFormatStyle = gridEX.e(item.a.GridEXRow.Table);
				GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(item.a.GridEXRow.RowStyle);
				return gridEXFormatStyle2.a(rect);
			}
			if (this.a.a() || this.a.b)
			{
				Color color;
				Color color2;
				if (this.a.b)
				{
					color = this.a.a().a(GridColors.GroupRow);
					color2 = this.a.a().a(GridColors.GroupRowGradient);
				}
				else
				{
					color = style.BackColor;
					if (style.BackColorGradient.IsEmpty)
					{
						color2 = style.BackColor;
						color = JNSDI.a(Color.White, color2, 0.75f);
					}
					else
					{
						color2 = style.BackColorGradient;
					}
				}
				rect = Rectangle.Inflate(this.a, 1, 1);
				Brush result;
				if (this.a.a() == VisualStyle.Office2007)
				{
					if (item.a == LayoutItemType.GroupIndent)
					{
						result = new SolidBrush(color2);
					}
					else
					{
						rect2.Inflate(0, 1);
						result = new LinearGradientBrush(rect2, color, color2, 90f);
					}
				}
				else
				{
					result = new LinearGradientBrush(rect, color, color2, 0f);
				}
				return result;
			}
			return base.GetBackBrush(rect, item, style, selected, focused);
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00072FF4 File Offset: 0x000711F4
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
		}

		// Token: 0x0400064C RID: 1612
		internal new Rectangle a;
	}
}
