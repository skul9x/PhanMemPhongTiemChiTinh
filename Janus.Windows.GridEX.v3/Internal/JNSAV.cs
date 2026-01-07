using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200008B RID: 139
	internal class JNSAV : JNSAU
	{
		// Token: 0x06001228 RID: 4648 RVA: 0x000740D1 File Offset: 0x000722D1
		internal JNSAV(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x000740DC File Offset: 0x000722DC
		internal override Rectangle GetForegroundRect(Rectangle rect, JNSN item, GridEXFormatStyle style)
		{
			Rectangle foregroundRect = base.GetForegroundRect(rect, item, style);
			if (item.a != null && item.j)
			{
				SortOrder sortOrder = SortOrder.Unsorted;
				if (item.a != null)
				{
					sortOrder = item.a.SortOrder;
				}
				else if (item.a != null)
				{
					switch (item.a.SortIndicator)
					{
					case SortIndicator.Automatic:
						sortOrder = item.a.SortOrder;
						break;
					case SortIndicator.Ascending:
						sortOrder = SortOrder.Ascending;
						break;
					case SortIndicator.Descending:
						sortOrder = SortOrder.Descending;
						break;
					}
				}
				if (sortOrder != SortOrder.Unsorted)
				{
					if (foregroundRect.Width > 17)
					{
						if (item.a(this.a.RightToLeft))
						{
							foregroundRect.X += 17;
						}
						foregroundRect.Width -= 17;
					}
					else
					{
						foregroundRect.Width = 0;
					}
				}
			}
			return foregroundRect;
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x000741B0 File Offset: 0x000723B0
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
			SortOrder sortOrder = SortOrder.Unsorted;
			if (item.j)
			{
				if (item.a != null)
				{
					sortOrder = item.a.SortOrder;
				}
				else if (item.a != null)
				{
					switch (item.a.SortIndicator)
					{
					case SortIndicator.Automatic:
						sortOrder = item.a.SortOrder;
						break;
					case SortIndicator.Ascending:
						sortOrder = SortOrder.Ascending;
						break;
					case SortIndicator.Descending:
						sortOrder = SortOrder.Descending;
						break;
					}
				}
			}
			Image image = null;
			if (sortOrder == SortOrder.Ascending)
			{
				image = JNSDI.a(JNSCD.G(), Color.Magenta);
			}
			else if (sortOrder == SortOrder.Descending)
			{
				image = JNSDI.a(JNSCD.g(), Color.Magenta);
			}
			if (image != null)
			{
				Rectangle foregroundRect = base.GetForegroundRect(rect, item, style);
				if (item.a(this.a.RightToLeft))
				{
					int num = foregroundRect.X;
					if (item.d < 2)
					{
						num += 2 - item.d;
					}
					foregroundRect.Width = image.Width;
				}
				else
				{
					int num = foregroundRect.Right - image.Width;
					if (item.d < 2)
					{
						num -= 2 - item.d;
					}
					if (num > foregroundRect.X)
					{
						foregroundRect.X = num;
						foregroundRect.Width = image.Width;
					}
				}
				Color a_ = this.a.a().a(GridColors.SortArrow);
				JNSAC.a(g, image, foregroundRect, a_, false, ImageHorizontalAlignment.Center, this.a.RightToLeft);
			}
			base.PaintAddornments(g, item, style, rect);
			if (this.a.a() == VisualStyle.Standard && !this.a.b && item.d)
			{
				Brush brush = new SolidBrush(Color.FromArgb(122, Color.Black));
				g.FillRectangle(brush, rect);
				brush.Dispose();
			}
		}
	}
}
