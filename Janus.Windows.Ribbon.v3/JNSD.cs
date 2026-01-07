using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000014 RID: 20
	internal class JNSD : JNSC
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x00011C70 File Offset: 0x0000FE70
		public JNSD(CommandBase command, JNSAG owner, JNSD layoutItemOwner)
		{
			this.a = command;
			this.b = true;
			this.a = true;
			this.a = layoutItemOwner;
			this.a = owner;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00011C9B File Offset: 0x0000FE9B
		public JNSD()
		{
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x00011CA3 File Offset: 0x0000FEA3
		public virtual CommandType CommandType
		{
			get
			{
				return CommandType.SmallButton;
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00011CA6 File Offset: 0x0000FEA6
		public new CommandBase a()
		{
			return this.a;
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00011CAE File Offset: 0x0000FEAE
		public virtual bool HasChildren
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00011CB1 File Offset: 0x0000FEB1
		public new JNSAG a()
		{
			return this.a;
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00011CB9 File Offset: 0x0000FEB9
		public new void a(JNSAG A_1)
		{
			this.a = A_1;
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00011CC2 File Offset: 0x0000FEC2
		// (set) Token: 0x060003DE RID: 990 RVA: 0x00011CCA File Offset: 0x0000FECA
		public virtual bool Active
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.Invalidate();
				}
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00011CE2 File Offset: 0x0000FEE2
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00011CEA File Offset: 0x0000FEEA
		public override bool Hot
		{
			get
			{
				return base.Hot;
			}
			set
			{
				if (this.Hot != value)
				{
					base.Hot = value;
					if (this.b)
					{
						this.Invalidate();
					}
				}
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00011D0A File Offset: 0x0000FF0A
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x00011D12 File Offset: 0x0000FF12
		public override bool Pushed
		{
			get
			{
				return base.Pushed;
			}
			set
			{
				if (this.Pushed != value)
				{
					base.Pushed = value;
					this.Invalidate();
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00011D2A File Offset: 0x0000FF2A
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00011D32 File Offset: 0x0000FF32
		public override bool Selected
		{
			get
			{
				return base.Selected;
			}
			set
			{
				if (base.Selected != value)
				{
					base.Selected = value;
					this.Invalidate();
				}
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00011D4A File Offset: 0x0000FF4A
		public virtual bool Focusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00011D50 File Offset: 0x0000FF50
		public virtual void MoveY(int y)
		{
			int num = this.a.Y - y;
			this.a.Y = y;
			if (!this.b.IsEmpty)
			{
				this.b.Y = this.b.Y - num;
			}
			if (!this.c.IsEmpty)
			{
				this.c.Y = this.c.Y - num;
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00011DB8 File Offset: 0x0000FFB8
		public new void a(int A_1)
		{
			int num = this.a.X - A_1;
			this.a.X = A_1;
			if (!this.b.IsEmpty)
			{
				this.b.X = this.b.X - num;
			}
			if (!this.c.IsEmpty)
			{
				this.c.X = this.c.X - num;
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00011E1F File Offset: 0x0001001F
		public virtual void Invalidate()
		{
			if (this.a != null && this.a.ParentControl != null)
			{
				this.a.ParentControl.Invalidate();
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00011E46 File Offset: 0x00010046
		public new void a()
		{
			this.c = 255;
			this.c = false;
			this.d = false;
			this.c();
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00011E68 File Offset: 0x00010068
		public new void b()
		{
			if (this.a == null)
			{
				this.c = 200;
				this.a = new Timer();
				this.a.Interval = 70;
				this.a.Tick += this.a;
				this.a.Start();
			}
			this.c = this.Hot;
			this.d = this.Pushed;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00011EDA File Offset: 0x000100DA
		public virtual void Dispose()
		{
			this.c();
			this.a = null;
			this.a = null;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00011EF0 File Offset: 0x000100F0
		public new void c()
		{
			if (this.a != null)
			{
				this.a.Stop();
				this.a.Tick -= this.a;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00011F2E File Offset: 0x0001012E
		private new void a(object A_1, EventArgs A_2)
		{
			this.c -= 100;
			if (this.c < 55)
			{
				this.a();
			}
			this.Invalidate();
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00011F55 File Offset: 0x00010155
		public virtual Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			return new Point(this.a.Left + this.a.Width / 2, this.a.Top + this.a.Height / 2);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00011F8E File Offset: 0x0001018E
		public virtual void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00011F90 File Offset: 0x00010190
		public virtual void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00011F92 File Offset: 0x00010192
		public virtual void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00011F94 File Offset: 0x00010194
		public virtual void OnMouseDown(MouseEventArgs e)
		{
			if (this.a() is JNSP && this.a().Enabled)
			{
				((JNSP)this.a()).InvokeMouseDown(e);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00011FC1 File Offset: 0x000101C1
		public virtual void OnMouseMove(MouseEventArgs e)
		{
			if (this.a() is JNSP)
			{
				((JNSP)this.a()).InvokeMouseMove(e);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00011FE4 File Offset: 0x000101E4
		public virtual void OnMouseUp(MouseEventArgs e)
		{
			if (this.a() is JNSP && this.a().IsEnabled)
			{
				if (e.Button == MouseButtons.Left)
				{
					if (this.Pushed)
					{
						if (this.a.Ribbon != null && this.a.Ribbon.d() != null)
						{
							this.a.Ribbon.d().b(CommandCloseReason.CommandClicked);
						}
						this.a().InvokeOnClick();
					}
				}
				else if (this.a() != null && this.a().MouseDownItem == this && e.Button == MouseButtons.Right)
				{
					this.a().ShowQuickCustomizeMenu(this.a());
				}
				((JNSP)this.a()).InvokeMouseUp(e);
				return;
			}
			if (e.Button == MouseButtons.Right && this.a().MouseDownItem == this && this.a() != null && this.a().CommandType != CommandType.Separator)
			{
				this.a().ShowQuickCustomizeMenu(this.a());
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000120F4 File Offset: 0x000102F4
		internal virtual void DrawButtonBackground(Graphics g, JNSDG colorScheme, CommandSizeStyle sizeStyle, bool hot, bool selected, bool pushed)
		{
			if (this.a is JNSDF)
			{
				this.DrawButtonGroupBackground(g, colorScheme, sizeStyle, hot, selected, pushed);
				return;
			}
			if (pushed && hot)
			{
				JNSBL.a(g, this.a, colorScheme, sizeStyle != CommandSizeStyle.Large);
				return;
			}
			if (!selected)
			{
				if (hot)
				{
					JNSBL.e(g, this.a, colorScheme, sizeStyle != CommandSizeStyle.Large);
				}
				return;
			}
			if (hot)
			{
				JNSBL.c(g, this.a, colorScheme, sizeStyle != CommandSizeStyle.Large);
				return;
			}
			Rectangle a_ = this.a;
			JNSBL.d(g, a_, colorScheme, sizeStyle != CommandSizeStyle.Large);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00012188 File Offset: 0x00010388
		internal virtual void DrawButtonGroupBackground(Graphics g, JNSDG colorScheme, CommandSizeStyle sizeStyle, bool hot, bool selected, bool pushed)
		{
			if (pushed && hot)
			{
				Rectangle rectangle = Rectangle.Inflate(this.a, 1, 0);
				rectangle.Height--;
				rectangle.Width--;
				JNSBL.a(g, this.a, colorScheme, false, true);
			}
			else if (selected)
			{
				Rectangle rectangle2 = Rectangle.Inflate(this.a, 1, 0);
				rectangle2.Height--;
				rectangle2.Width--;
				if (hot)
				{
					JNSBL.a(g, this.a, colorScheme, true, false);
				}
				else
				{
					JNSBL.a(g, this.a, colorScheme, false, false);
				}
			}
			else if (hot)
			{
				Rectangle rectangle3 = new Rectangle(this.a.X - 1, this.a.Y + 1, this.a.Width + 1, this.a.Height - 2);
				if (rectangle3.Right >= this.a.a.Right - 2)
				{
					rectangle3.Width++;
				}
				int num = (int)((float)rectangle3.Height * 0.4f);
				Rectangle rect = new Rectangle(rectangle3.X, rectangle3.Y, rectangle3.Width, num);
				Rectangle rect2 = new Rectangle(rectangle3.X, rect.Bottom, rectangle3.Width, rectangle3.Height - num);
				using (Brush brush = new LinearGradientBrush(rect, colorScheme.aH, colorScheme.aI, LinearGradientMode.Vertical))
				{
					g.FillRectangle(brush, rect);
				}
				rect2.Y--;
				using (Brush brush2 = new LinearGradientBrush(rect2, colorScheme.aJ, colorScheme.aK, LinearGradientMode.Vertical))
				{
					rect2.Y++;
					g.FillRectangle(brush2, rect2);
				}
				Rectangle rectangle4 = new Rectangle(rectangle3.X, rectangle3.Y, rectangle3.Width, rectangle3.Height);
				Brush brush3 = new LinearGradientBrush(rectangle4, Color.FromArgb(80, Color.White), Color.FromArgb(125, Color.White), LinearGradientMode.Vertical);
				Pen pen = new Pen(brush3);
				JNSDL.a(g, pen, rectangle4);
				brush3.Dispose();
				pen.Dispose();
			}
			if (this.a.Right < this.a.a.Right - 2)
			{
				using (Pen pen2 = new Pen(JNSDL.a(colorScheme.D, Color.White, 0.7f)))
				{
					g.DrawLine(pen2, this.a.Right, this.a.Y + 1, this.a.Right, this.a.Bottom - 2);
				}
			}
		}

		// Token: 0x04000135 RID: 309
		public new int a;

		// Token: 0x04000136 RID: 310
		public new bool a;

		// Token: 0x04000137 RID: 311
		public new bool b;

		// Token: 0x04000138 RID: 312
		public new int b;

		// Token: 0x04000139 RID: 313
		public new bool c;

		// Token: 0x0400013A RID: 314
		public bool d;

		// Token: 0x0400013B RID: 315
		public new CommandBase a;

		// Token: 0x0400013C RID: 316
		public new int c;

		// Token: 0x0400013D RID: 317
		private new Timer a;

		// Token: 0x0400013E RID: 318
		internal int d;

		// Token: 0x0400013F RID: 319
		internal int e;

		// Token: 0x04000140 RID: 320
		public int f;

		// Token: 0x04000141 RID: 321
		public new JNSD a;

		// Token: 0x04000142 RID: 322
		private bool e;

		// Token: 0x04000143 RID: 323
		private new JNSAG a;
	}
}
