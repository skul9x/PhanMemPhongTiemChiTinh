using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200008E RID: 142
	internal class JNSAS : JNSAC
	{
		// Token: 0x06001230 RID: 4656 RVA: 0x000746E7 File Offset: 0x000728E7
		internal JNSAS(JNSAB owner, JNSDD drawingStyle, Color treelineColor, bool treelines) : base(owner, drawingStyle)
		{
			if (drawingStyle.b)
			{
				this.a = this.a.a().a(GridColors.Gridline);
			}
			else
			{
				this.a = treelineColor;
			}
			this.a = treelines;
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x00074722 File Offset: 0x00072922
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00074724 File Offset: 0x00072924
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00074728 File Offset: 0x00072928
		internal new Pen a()
		{
			if (this.a == null)
			{
				Brush brush = new HatchBrush(HatchStyle.Percent50, this.a, Color.Transparent);
				this.a = new Pen(brush);
				brush.Dispose();
			}
			return this.a;
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x00074768 File Offset: 0x00072968
		internal new void a(Graphics A_1, JNSN A_2, Rectangle A_3, Rectangle A_4)
		{
			if (A_2.a != LayoutItemType.SelfReferencingExpandBox)
			{
				if (A_4.IsEmpty)
				{
					A_4 = new Rectangle(0, 0, 8, 8);
					A_4.X = A_3.X + (A_3.Width - A_4.Width) / 2;
					A_4.Y = A_3.Y + (A_3.Height - A_4.Height) / 2;
					A_4.X += A_4.Width / 2;
					A_4.Y += A_4.Height / 2;
					A_4.Width = 0;
					A_4.Height = 0;
				}
				if (this.a)
				{
					Pen pen = this.a();
					if ((A_2.a & BorderFlags.ConnectorLeft) != BorderFlags.None)
					{
						if (!A_2.a(this.a.RightToLeft))
						{
							A_1.DrawLine(pen, A_3.Left, A_4.Top + A_4.Height / 2, A_4.Left - 1, A_4.Top + A_4.Height / 2);
						}
						else
						{
							A_1.DrawLine(pen, A_4.Right, A_4.Top + A_4.Height / 2, A_3.Right, A_4.Top + A_4.Height / 2);
						}
					}
					if ((A_2.a & BorderFlags.ConnectorTop) != BorderFlags.None)
					{
						A_1.DrawLine(pen, A_4.Left + A_4.Width / 2, A_3.Top, A_4.Left + A_4.Width / 2, A_4.Top - 1);
					}
					if ((A_2.a & BorderFlags.ConnectorRight) != BorderFlags.None)
					{
						if (!A_2.a(this.a.RightToLeft))
						{
							A_1.DrawLine(pen, A_4.Right, A_4.Top + A_4.Height / 2, A_3.Right, A_4.Top + A_4.Height / 2);
						}
						else
						{
							A_1.DrawLine(pen, A_3.Left, A_4.Top + A_4.Height / 2, A_4.Left - 1, A_4.Top + A_4.Height / 2);
						}
					}
					if ((A_2.a & BorderFlags.ConnectorBottom) != BorderFlags.None)
					{
						A_1.DrawLine(pen, A_4.Left + A_4.Width / 2, A_4.Bottom, A_4.Left + A_4.Width / 2, A_3.Bottom);
					}
				}
			}
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x000749DA File Offset: 0x00072BDA
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			this.a(g, item, rect, Rectangle.Empty);
		}

		// Token: 0x04000654 RID: 1620
		internal new Color a;

		// Token: 0x04000655 RID: 1621
		internal new bool a;

		// Token: 0x04000656 RID: 1622
		private new Pen a;
	}
}
