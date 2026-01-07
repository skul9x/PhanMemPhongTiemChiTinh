using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000083 RID: 131
	internal class JNSAZ
	{
		// Token: 0x060011B8 RID: 4536 RVA: 0x00070012 File Offset: 0x0006E212
		internal JNSAZ(Color color, JNSAB owner)
		{
			this.a = owner;
			this.a = color;
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x00070028 File Offset: 0x0006E228
		private Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.a);
			}
			return this.a;
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0007004C File Offset: 0x0006E24C
		internal virtual void PaintGridlines(Graphics g, JNSN item, Rectangle rect, bool rightToLeft)
		{
			Pen pen;
			if (!this.a.IsPrinting() && item.a() != null)
			{
				pen = item.a().a();
			}
			else
			{
				pen = this.a();
			}
			bool flag = false;
			if ((item.a == LayoutItemType.GroupHeaderRow || item.a == LayoutItemType.GroupExpandBox) && item.a != null && item.a.GridEXRow != null)
			{
				GridEX gridEX = item.a.GridEXRow.GridEX;
				if (gridEX != null)
				{
					flag = (gridEX.GroupRowVisualStyle == GroupRowVisualStyle.Outlook2003);
				}
			}
			if (flag)
			{
				Brush brush = new SolidBrush(this.a);
				Rectangle rect2 = new Rectangle(rect.X, rect.Bottom - 2, rect.Width, 2);
				g.FillRectangle(brush, rect2);
				brush.Dispose();
			}
			else if (item.g())
			{
				g.DrawLine(pen, rect.X, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
			}
			bool flag2 = item.h() && this.a.IsPrinting();
			bool flag3 = item.h();
			if (item.a() != null && this.a.IsPrinting())
			{
				bool flag4 = false;
				if (item.a == LayoutItemType.Cell || item.a == LayoutItemType.EmptyCell)
				{
					flag4 = true;
				}
				if (flag4 && item.a().a() == GridLines.RowOutline)
				{
					JNSM jnsm = item.a as JNSM;
					if (jnsm != null)
					{
						Rectangle rectangle = item.a();
						Rectangle rectangle2 = jnsm.a();
						flag3 = (rectangle.Right == rectangle2.Right);
						flag2 = (rectangle.Left == rectangle2.Left);
					}
				}
			}
			if (rightToLeft)
			{
				if (flag2 && item.a != LayoutItemType.Connector && item.a != LayoutItemType.ExpandBox)
				{
					g.DrawLine(pen, rect.Right + 1, rect.Top, rect.Right + 1, rect.Bottom - 1);
				}
				if (flag3)
				{
					g.DrawLine(pen, rect.X, rect.Top, rect.X, rect.Bottom - 1);
					return;
				}
			}
			else
			{
				if (flag2 && item.a != LayoutItemType.Connector && item.a != LayoutItemType.ExpandBox)
				{
					g.DrawLine(pen, rect.X - 1, rect.Top, rect.X - 1, rect.Bottom - 1);
				}
				if (flag3)
				{
					g.DrawLine(pen, rect.Right - 1, rect.Top, rect.Right - 1, rect.Bottom - 1);
				}
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x000702C0 File Offset: 0x0006E4C0
		internal void a(Graphics A_1, JNSN A_2, Rectangle A_3)
		{
			if (A_2.f())
			{
				Pen pen;
				if (!this.a.IsPrinting() && A_2.a() != null)
				{
					pen = A_2.a().a();
				}
				else
				{
					pen = this.a();
				}
				if (A_2.a == LayoutItemType.CardCell)
				{
					A_1.DrawLine(pen, A_3.X - 1, A_3.Y - 1, A_3.Right - 1, A_3.Y - 1);
				}
				else
				{
					A_1.DrawLine(pen, A_3.X, A_3.Y - 1, A_3.Right - 1, A_3.Y - 1);
				}
			}
			if (A_2.e())
			{
				Pen pen2;
				if (!this.a.IsPrinting() && A_2.a() != null)
				{
					pen2 = A_2.a().a();
				}
				else
				{
					pen2 = this.a();
				}
				A_1.DrawLine(pen2, A_3.X - 1, A_3.Y - 1, A_3.X - 1, A_3.Bottom - 1);
			}
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x000703BF File Offset: 0x0006E5BF
		internal void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x0400062C RID: 1580
		private Color a;

		// Token: 0x0400062D RID: 1581
		private JNSAB a;

		// Token: 0x0400062E RID: 1582
		private Pen a;
	}
}
