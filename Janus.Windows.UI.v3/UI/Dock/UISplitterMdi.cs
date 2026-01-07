using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200008C RID: 140
	[ToolboxItem(false)]
	public class UISplitterMdi : Control
	{
		// Token: 0x0600115C RID: 4444 RVA: 0x000668DA File Offset: 0x00064ADA
		internal UISplitterMdi(UIMdiTabGroup tabGroup)
		{
			this.a = tabGroup;
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x00066901 File Offset: 0x00064B01
		private MdiGroupOrientation a()
		{
			return this.a.PanelManager.TabbedMdiSettings.GroupOrientation;
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00066918 File Offset: 0x00064B18
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a.PanelManager.j().DrawBackground(e.Graphics, this, base.ClientRectangle);
			Pen pen = new Pen(this.a.PanelManager.TabbedMdiSettings.BorderColor);
			if (this.a() == MdiGroupOrientation.Horizontal)
			{
				e.Graphics.DrawLine(pen, base.ClientRectangle.X, base.ClientRectangle.Top, base.ClientRectangle.Right, base.ClientRectangle.Top);
				e.Graphics.DrawLine(pen, base.ClientRectangle.X, base.ClientRectangle.Bottom - 1, base.ClientRectangle.Right, base.ClientRectangle.Bottom - 1);
			}
			else
			{
				e.Graphics.DrawLine(pen, base.ClientRectangle.X, base.ClientRectangle.Y, base.ClientRectangle.X, base.ClientRectangle.Bottom);
				e.Graphics.DrawLine(pen, base.ClientRectangle.Right - 1, base.ClientRectangle.Y, base.ClientRectangle.Right - 1, base.ClientRectangle.Bottom);
			}
			pen.Dispose();
			base.OnPaint(e);
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x00066AA4 File Offset: 0x00064CA4
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			base.Invalidate();
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00066AB4 File Offset: 0x00064CB4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.a = true;
				Rectangle clientRectangle = base.ClientRectangle;
				if (this.a() == MdiGroupOrientation.Horizontal)
				{
					this.a = new Point(0, this.a.Height + 4);
					this.a = this.a.PointToScreen(this.a);
					UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)this.a.b().a()[this.a.GroupIndex + 1];
					this.b = new Point(0, uimdiTabGroup.c().Bottom - (uimdiTabGroup.Height + 4 + base.Height));
					this.b = uimdiTabGroup.b().a().PointToScreen(this.b);
					clientRectangle.Inflate(0, -1);
				}
				else
				{
					this.a = new Point(this.a.Height + 4, 0);
					this.a = this.a.PointToScreen(this.a);
					UIMdiTabGroup uimdiTabGroup2 = (UIMdiTabGroup)this.a.b().a()[this.a.GroupIndex + 1];
					this.b = new Point(uimdiTabGroup2.c().Right - (uimdiTabGroup2.Height + 4 + base.Width));
					this.b = uimdiTabGroup2.b().a().PointToScreen(this.b);
					clientRectangle.Inflate(-1, 0);
				}
				clientRectangle.Location = base.PointToScreen(clientRectangle.Location);
				this.a(clientRectangle);
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00066C5F File Offset: 0x00064E5F
		private Rectangle b()
		{
			return this.a;
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00066C68 File Offset: 0x00064E68
		private void a(Rectangle A_1)
		{
			if (this.a != A_1)
			{
				if (!this.a.IsEmpty)
				{
					JNSBD.a(new Rectangle[]
					{
						this.a
					});
				}
				this.a = A_1;
				if (!this.a.IsEmpty)
				{
					JNSBD.a(new Rectangle[]
					{
						this.a
					});
				}
			}
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x00066CE4 File Offset: 0x00064EE4
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.a)
			{
				if (this.a() == MdiGroupOrientation.Horizontal)
				{
					int num = Cursor.Position.Y;
					if (num < this.a.Y)
					{
						num = this.a.Y;
					}
					else if (num > this.b.Y)
					{
						num = this.b.Y;
					}
					num -= (base.ClientRectangle.Height - 2) / 2;
					Rectangle clientRectangle = base.ClientRectangle;
					clientRectangle.Inflate(0, -1);
					clientRectangle.Location = base.PointToScreen(clientRectangle.Location);
					clientRectangle.Y = num;
					this.a(clientRectangle);
				}
				else
				{
					int num2 = Cursor.Position.X;
					if (num2 < this.a.X)
					{
						num2 = this.a.X;
					}
					else if (num2 > this.b.X)
					{
						num2 = this.b.X;
					}
					num2 -= (base.ClientRectangle.Width - 2) / 2;
					Rectangle clientRectangle2 = base.ClientRectangle;
					clientRectangle2.Inflate(-1, 0);
					clientRectangle2.Location = base.PointToScreen(clientRectangle2.Location);
					clientRectangle2.X = num2;
					this.a(clientRectangle2);
				}
			}
			base.OnMouseMove(e);
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00066E30 File Offset: 0x00065030
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this.a)
			{
				UIMdiTabGroup uimdiTabGroup = (UIMdiTabGroup)this.a.b().a()[this.a.GroupIndex + 1];
				Point p = this.a.Location;
				p = JNSBD.b(this).PointToScreen(p);
				if (this.a() == MdiGroupOrientation.Horizontal)
				{
					int num = this.a.Y - p.Y;
					float num2 = this.a.a * ((float)num / (float)this.a.c().Height);
					float num3 = uimdiTabGroup.a + (this.a.a - num2);
					this.a.a = num2;
					uimdiTabGroup.a = num3;
				}
				else
				{
					int num4 = this.a.X - p.X;
					float num5 = this.a.a * ((float)num4 / (float)this.a.c().Width);
					float num6 = uimdiTabGroup.a + (this.a.a - num5);
					this.a.a = num5;
					uimdiTabGroup.a = num6;
				}
				this.a(Rectangle.Empty);
				this.a = false;
				this.a.b().d();
			}
			base.OnMouseUp(e);
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x00066F87 File Offset: 0x00065187
		// (set) Token: 0x06001166 RID: 4454 RVA: 0x00066FAB File Offset: 0x000651AB
		public override Cursor Cursor
		{
			get
			{
				if (this.a.PanelManager.TabbedMdiSettings.GroupOrientation == MdiGroupOrientation.Horizontal)
				{
					return Cursors.HSplit;
				}
				return Cursors.VSplit;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x0400066F RID: 1647
		private UIMdiTabGroup a;

		// Token: 0x04000670 RID: 1648
		private bool a;

		// Token: 0x04000671 RID: 1649
		private Point a;

		// Token: 0x04000672 RID: 1650
		private Point b;

		// Token: 0x04000673 RID: 1651
		private Rectangle a;
	}
}
