using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.ExplorerBar.Design;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200002F RID: 47
	[ToolboxItem(false)]
	[Designer(typeof(ContainerDesigner))]
	[Serializable]
	public class ExplorerBarContainerControl : Panel
	{
		// Token: 0x0600048F RID: 1167 RVA: 0x0001BAD0 File Offset: 0x00019CD0
		public ExplorerBarContainerControl()
		{
			this.d();
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001BB21 File Offset: 0x00019D21
		internal ExplorerBarContainerControl(ExplorerBar owner, ExplorerBarGroup group) : this()
		{
			this.b = owner;
			this.c = group;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001BB37 File Offset: 0x00019D37
		internal ExplorerBarContainerControl(ExplorerBar owner, ExplorerBarItem item) : this()
		{
			this.b = owner;
			this.d = item;
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0001BB4D File Offset: 0x00019D4D
		[Browsable(false)]
		public ExplorerBar ExplorerBar
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0001BB55 File Offset: 0x00019D55
		internal Color a()
		{
			if (this.ExplorerBar != null && this.BackColor == this.ExplorerBar.BackColor)
			{
				return this.ExplorerBar.A();
			}
			return this.BackColor;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0001BB89 File Offset: 0x00019D89
		[Browsable(false)]
		public ExplorerBarGroup Group
		{
			get
			{
				if (this.d != null)
				{
					return this.d.Group;
				}
				return this.c;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0001BBA5 File Offset: 0x00019DA5
		[Browsable(false)]
		public ExplorerBarItem Item
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001BBB0 File Offset: 0x00019DB0
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.e && this.b != null)
			{
				if (this.c != null && this.c.i && this.c.Visible)
				{
					if (!this.b.d(this.c))
					{
						this.c.ContainerHeight = base.Height;
					}
					else
					{
						this.c.ContainerHeight = base.Height + 1;
					}
					this.b.m();
				}
				else if (this.d != null && this.d.Visible && this.d.Group != null && this.d.Group.i)
				{
					this.d.ContainerHeight = base.Height;
					this.b.m();
				}
			}
			base.Invalidate(true);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001BC99 File Offset: 0x00019E99
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001BC9B File Offset: 0x00019E9B
		internal ExplorerBarFormatStyle b()
		{
			return this.f;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001BCA3 File Offset: 0x00019EA3
		internal void c(ExplorerBarFormatStyle A_1)
		{
			this.f = A_1;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001BCAC File Offset: 0x00019EAC
		protected override void OnPaint(PaintEventArgs e)
		{
			bool flag = false;
			if (this.b != null && (this.Group != null || this.Item != null))
			{
				this.b.a(this, this.Group, this.d);
				if (this.c != null)
				{
					if (this.b.a(OwnerDrawnArea.Item))
					{
						DrawExplorerBarAreaEventArgs drawExplorerBarAreaEventArgs = new DrawExplorerBarAreaEventArgs(e.Graphics, this.b, ExplorerBarArea.Items, this.c.d(), this.c);
						this.b.a(drawExplorerBarAreaEventArgs);
						flag = drawExplorerBarAreaEventArgs.Handled;
					}
					if (!flag)
					{
						bool a_ = this.b.Enabled && this.c.Enabled;
						bool flag2 = this.b.a(ThemedArea.Items) && this.f.BackgroundThemeStyle != BackgroundThemeStyle.None;
						if (this.f.BackgroundThemeStyle == BackgroundThemeStyle.Empty)
						{
							this.f.BackgroundThemeStyle = this.b.BackgroundThemeStyle;
						}
						if (flag2 && this.b.b(ExplorerArea.Items) == VisualStyle.VS2005)
						{
							this.b.a(e.Graphics, BackgroundThemeStyle.ControlBackground, base.ClientRectangle, base.ClientRectangle, ExplorerArea.Items, false, false, false, false);
						}
						else if (!flag2)
						{
							this.f.BackColorAlphaMode = AlphaMode.Opaque;
							if (this.f.BackColor.IsEmpty)
							{
								this.f.BackColor = this.a();
							}
							this.b.a(e.Graphics, this.c, base.ClientRectangle, this.f.b(base.ClientRectangle), e.ClipRectangle);
						}
						else
						{
							this.b.a(e.Graphics, this.f.BackgroundThemeStyle, base.ClientRectangle, base.ClientRectangle, ExplorerArea.Items, false, false, a_, false);
						}
						this.c.WatermarkImage.a(e.Graphics, base.ClientRectangle);
					}
				}
				else if (this.d != null)
				{
					if (this.b.a(OwnerDrawnArea.Item))
					{
						DrawExplorerBarAreaEventArgs drawExplorerBarAreaEventArgs2 = new DrawExplorerBarAreaEventArgs(e.Graphics, this.b, ExplorerBarArea.Items, this.Item.c(), this.Group);
						this.b.a(drawExplorerBarAreaEventArgs2);
						flag = drawExplorerBarAreaEventArgs2.Handled;
					}
					if (!flag)
					{
						bool a_2 = this.b.Enabled && this.d.Enabled && this.Group.Enabled;
						Rectangle rectangle = this.Group.d();
						rectangle.Y -= this.d.Bounds.Y;
						rectangle.X = -1;
						if (this.f.BackgroundThemeStyle == BackgroundThemeStyle.Empty)
						{
							this.f.BackgroundThemeStyle = this.b.BackgroundThemeStyle;
						}
						if (!this.b.a(ThemedArea.Items) || this.f.BackgroundThemeStyle == BackgroundThemeStyle.None)
						{
							this.f.BackColorAlphaMode = AlphaMode.Opaque;
							if (this.f.BackColor.IsEmpty)
							{
								this.f.BackColor = this.a();
							}
							this.b.a(e.Graphics, this.Group, rectangle, this.f.b(rectangle), e.ClipRectangle);
						}
						else
						{
							if (this.f.BackgroundThemeStyle == BackgroundThemeStyle.Items && this.b.b(ExplorerArea.Items) == VisualStyle.VS2005)
							{
								this.f.BackgroundThemeStyle = BackgroundThemeStyle.ControlBackground;
							}
							this.b.a(e.Graphics, this.f.BackgroundThemeStyle, rectangle, base.ClientRectangle, ExplorerArea.Items, false, false, a_2, false);
						}
						this.Group.WatermarkImage.a(e.Graphics, rectangle);
					}
				}
				if (this.f != null)
				{
					this.f.d();
				}
				if (this.b.a != null)
				{
					this.b.a.a();
					this.b.a = null;
				}
			}
			base.OnPaint(e);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001C0A8 File Offset: 0x0001A2A8
		protected override void Dispose(bool disposing)
		{
			if (this.c != null && this.c.Container)
			{
				this.c.a = null;
				this.c.Container = false;
				this.b.c(this.c);
				this.b.Update();
				this.c = null;
			}
			if (base.ContainsFocus)
			{
				JNSE.a(this.b);
			}
			this.b = null;
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001C13C File Offset: 0x0001A33C
		private void d()
		{
			this.a = new Container();
		}

		// Token: 0x04000233 RID: 563
		private Container a;

		// Token: 0x04000234 RID: 564
		internal ExplorerBar b;

		// Token: 0x04000235 RID: 565
		internal ExplorerBarGroup c;

		// Token: 0x04000236 RID: 566
		internal ExplorerBarItem d;

		// Token: 0x04000237 RID: 567
		internal bool e = true;

		// Token: 0x04000238 RID: 568
		private ExplorerBarFormatStyle f;
	}
}
