using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000A4 RID: 164
	internal class JNSDR : Control
	{
		// Token: 0x060012C1 RID: 4801 RVA: 0x00077D88 File Offset: 0x00075F88
		private void a()
		{
			this.a = new Timer();
			this.a.Tick += this.a;
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.b = new Timer();
			this.b.Enabled = false;
			this.b.Interval = 50;
			this.b.Tick += this.b;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00077DFE File Offset: 0x00075FFE
		internal int b()
		{
			if (this.a == -1)
			{
				return SystemInformation.VerticalScrollBarWidth;
			}
			return this.a;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x00077E15 File Offset: 0x00076015
		internal void a(int A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.c() == ScrollBarType.Horizontal)
				{
					base.Height = this.b();
					return;
				}
				base.Width = this.b();
			}
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00077E4C File Offset: 0x0007604C
		private Rectangle a(Rectangle A_1)
		{
			if (this.a == ScrollBarType.Horizontal && this.RightToLeft == RightToLeft.Yes)
			{
				Rectangle result = new Rectangle(base.ClientRectangle.Right - A_1.Right, A_1.Y, A_1.Width, A_1.Height);
				return result;
			}
			return A_1;
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x00077EA0 File Offset: 0x000760A0
		internal JNSDR(ScrollBarType type)
		{
			this.a = type;
			this.a();
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00077F02 File Offset: 0x00076102
		protected override void OnPaint(PaintEventArgs pe)
		{
			if (this.a == null)
			{
				pe.Graphics.FillRectangle(SystemBrushes.Control, base.ClientRectangle);
			}
			else
			{
				this.b(pe.Graphics);
			}
			base.OnPaint(pe);
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00077F37 File Offset: 0x00076137
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00077F3C File Offset: 0x0007613C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.b != null)
				{
					this.b.Tick -= this.b;
					this.b.Dispose();
					this.b = null;
				}
				if (this.a != null)
				{
					this.a.Tick -= this.a;
					this.a.Dispose();
					this.a = null;
				}
				this.a = null;
				this.a = null;
				base.Events.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00077FCE File Offset: 0x000761CE
		public ScrollBarType c()
		{
			return this.a;
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00077FD6 File Offset: 0x000761D6
		public void a(ScrollBarType A_1)
		{
			if (!Enum.IsDefined(typeof(ScrollBarType), A_1))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.i();
			}
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x0007800C File Offset: 0x0007620C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button != MouseButtons.Left)
			{
				return;
			}
			this.i = this.b(e.X, e.Y);
			this.b(this.i, true);
			if (this.i != -1)
			{
				int num = this.i;
				if (num == 2)
				{
					this.b = true;
					this.OnScroll(new ScrollEventArgs(ScrollEventType.ThumbTrack, this.e));
					this.h = this.e;
					if (this.a == ScrollBarType.Vertical)
					{
						this.g = e.Y - this.a[2].a.Top;
						return;
					}
					if (this.RightToLeft == RightToLeft.No)
					{
						this.g = e.X - this.a[2].a.Left;
						return;
					}
					this.g = this.a(this.a[2].a).Right - e.X;
					return;
				}
				else
				{
					this.h(this.i);
					this.a.Interval = 400;
					this.a.Enabled = true;
				}
			}
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00078140 File Offset: 0x00076340
		protected void a(object A_1, EventArgs A_2)
		{
			try
			{
				if (this.i != -1)
				{
					Point p = Cursor.Position;
					p = base.PointToClient(p);
					this.OnMouseMove(new MouseEventArgs(MouseButtons.Left, 0, p.X, p.Y, 0));
					if (this.a[this.i].a)
					{
						this.h(this.i);
					}
				}
				if (this.a.Interval != 50)
				{
					this.a.Interval = 50;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000781DC File Offset: 0x000763DC
		protected void b(object A_1, EventArgs A_2)
		{
			try
			{
				Point point = Cursor.Position;
				point = base.PointToClient(point);
				if (!base.ClientRectangle.Contains(point))
				{
					this.a(true, 0, 0);
				}
				this.b.Enabled = false;
			}
			catch
			{
			}
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00078234 File Offset: 0x00076434
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.a == ScrollBarType.Vertical)
			{
				if (base.Width != this.b())
				{
					base.Width = this.b();
					return;
				}
			}
			else if (base.Height != this.b())
			{
				base.Height = this.b();
				return;
			}
			this.i();
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0007828C File Offset: 0x0007648C
		public int d()
		{
			return this.b;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00078294 File Offset: 0x00076494
		public void b(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.b)
			{
				this.b = A_1;
				this.i();
			}
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x000782B3 File Offset: 0x000764B3
		public int e()
		{
			return this.c;
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x000782BB File Offset: 0x000764BB
		public void c(int A_1)
		{
			if (A_1 != this.c)
			{
				this.c = A_1;
				if (this.e < this.c)
				{
					this.e(this.c);
				}
				this.i();
			}
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x000782ED File Offset: 0x000764ED
		public int f()
		{
			return this.d;
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x000782F5 File Offset: 0x000764F5
		public void d(int A_1)
		{
			if (A_1 != this.d)
			{
				this.d = A_1;
				if (this.e > this.m())
				{
					this.e(this.m());
				}
				this.i();
			}
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00078327 File Offset: 0x00076527
		public int g()
		{
			return this.e;
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x00078330 File Offset: 0x00076530
		public void e(int A_1)
		{
			if (A_1 < this.c)
			{
				A_1 = this.c;
			}
			if (A_1 > this.m())
			{
				A_1 = this.m();
			}
			if (A_1 != this.e)
			{
				this.e = A_1;
				this.OnValueChanged(new EventArgs());
				this.n();
			}
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x00078380 File Offset: 0x00076580
		public int h()
		{
			return this.f;
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00078388 File Offset: 0x00076588
		public void f(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.f)
			{
				this.f = A_1;
			}
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x000783A4 File Offset: 0x000765A4
		private void i()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.a == ScrollBarType.Vertical)
			{
				int width = this.b();
				int height = clientRectangle.Height;
				int num = this.b();
				JNSDR.a a = new JNSDR.a(JNSDR.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, width, num);
				this.a[0] = a;
				a = new JNSDR.a(JNSDR.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Bottom - num, width, num);
				this.a[4] = a;
				this.j();
			}
			else
			{
				int width = clientRectangle.Width;
				int height = this.b();
				int num2 = this.b();
				JNSDR.a a = new JNSDR.a(JNSDR.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, num2, height);
				this.a[0] = a;
				a = new JNSDR.a(JNSDR.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Right - num2, clientRectangle.Top, num2, height);
				this.a[4] = a;
				this.k();
			}
			base.Invalidate();
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x000784F0 File Offset: 0x000766F0
		private void j()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(clientRectangle.Left, this.a[0].a.Bottom, clientRectangle.Width, this.a[4].a.Top - this.a[0].a.Bottom);
			JNSDR.a a = new JNSDR.a(JNSDR.ScrollAreaType.Thumb);
			Rectangle empty;
			if (!base.Enabled || rectangle.Height < 8)
			{
				empty = Rectangle.Empty;
				a.c = false;
			}
			else
			{
				int num2;
				if (this.b > 0)
				{
					float num = (float)this.b / (float)this.l();
					num2 = (int)((float)rectangle.Height * num);
					if (num2 < 8)
					{
						num2 = 8;
					}
				}
				else
				{
					num2 = SystemInformation.VerticalScrollBarThumbHeight;
				}
				if (this.l() <= 0 || this.d <= this.c)
				{
					num2 = rectangle.Height;
				}
				float num3;
				if (this.l() - this.b > 0)
				{
					num3 = (float)(this.e - this.c) / (float)(this.l() - this.b);
					num3 *= (float)(rectangle.Height - num2);
				}
				else
				{
					num2 = rectangle.Height;
					num3 = 0f;
				}
				int num4 = rectangle.Top;
				if (this.e > this.c)
				{
					num4 += (int)num3;
				}
				if (num4 < rectangle.Top)
				{
					num4 = rectangle.Top;
				}
				if (this.e == this.m() || num4 + num2 > rectangle.Bottom)
				{
					num4 = rectangle.Bottom - num2;
				}
				empty = new Rectangle(clientRectangle.Left, num4, clientRectangle.Width, num2);
			}
			a.a = empty;
			if (this.i == 2)
			{
				if (this.a.ButtonAppearance == ButtonAppearance.PopUp)
				{
					a.b = true;
				}
				else if (this.a.a(this.a && JNSEF.a()))
				{
					a.a = true;
				}
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSDR.a(JNSDR.ScrollAreaType.Page);
				if (empty.Top > rectangle.Top)
				{
					a.a = new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, empty.Top - rectangle.Top);
				}
				else
				{
					a.a = Rectangle.Empty;
					a.c = false;
				}
				if (1 == this.i)
				{
					a.a = true;
				}
				this.a[1] = a;
				a = new JNSDR.a(JNSDR.ScrollAreaType.Page);
				if (empty.Bottom < rectangle.Bottom)
				{
					a.a = new Rectangle(rectangle.Left, empty.Bottom, rectangle.Width, rectangle.Bottom - empty.Bottom);
				}
				else
				{
					a.a = Rectangle.Empty;
					a.c = false;
				}
				if (3 == this.i)
				{
					a.a = true;
				}
				this.a[3] = a;
				return;
			}
			a = new JNSDR.a(JNSDR.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSDR.a(JNSDR.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x00078864 File Offset: 0x00076A64
		private void k()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(this.a[0].a.Right, clientRectangle.Top, this.a[4].a.Left - this.a[0].a.Right, clientRectangle.Height);
			JNSDR.a a = new JNSDR.a(JNSDR.ScrollAreaType.Thumb);
			Rectangle empty;
			if (rectangle.Width < 8 || !base.Enabled)
			{
				empty = Rectangle.Empty;
				a.c = false;
			}
			else
			{
				int num2;
				if (this.b != 0)
				{
					float num = (float)this.b / (float)this.l();
					num2 = (int)((float)rectangle.Width * num);
					if (num2 < 8)
					{
						num2 = 8;
					}
				}
				else
				{
					num2 = SystemInformation.HorizontalScrollBarThumbWidth;
				}
				if (this.l() <= 0 || this.d <= this.c)
				{
					num2 = rectangle.Width;
				}
				float num3;
				if (this.l() - this.b > 0)
				{
					num3 = (float)(this.e - this.c) / (float)(this.l() - this.b);
					num3 *= (float)(rectangle.Width - num2);
				}
				else
				{
					num2 = rectangle.Width;
					num3 = 0f;
				}
				int num4 = rectangle.Left;
				if (this.e > this.c)
				{
					num4 += (int)num3;
				}
				if (num4 < rectangle.Left)
				{
					num4 = rectangle.Left;
				}
				if (this.e == this.m() || num4 + num2 > rectangle.Right)
				{
					num4 = rectangle.Right - num2;
				}
				empty = new Rectangle(num4, base.ClientRectangle.Top, num2, base.ClientRectangle.Height);
			}
			a.a = empty;
			if (this.i == 2)
			{
				if (this.a.ButtonAppearance == ButtonAppearance.PopUp)
				{
					a.b = true;
				}
				else if (this.a.a(this.a && JNSEF.a()))
				{
					a.a = true;
				}
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSDR.a(JNSDR.ScrollAreaType.Page);
				if (empty.Left > rectangle.Left)
				{
					a.a = new Rectangle(rectangle.Left, rectangle.Top, empty.Left - rectangle.Left, rectangle.Height);
				}
				else
				{
					a.a = Rectangle.Empty;
					a.c = false;
				}
				if (1 == this.i)
				{
					a.a = true;
				}
				this.a[1] = a;
				a = new JNSDR.a(JNSDR.ScrollAreaType.Page);
				if (empty.Right < rectangle.Right)
				{
					a.a = new Rectangle(empty.Right, rectangle.Top, rectangle.Right - empty.Right, rectangle.Height);
				}
				else
				{
					a.a = Rectangle.Empty;
					a.c = false;
				}
				if (3 == this.i)
				{
					a.a = true;
				}
				this.a[3] = a;
				return;
			}
			a = new JNSDR.a(JNSDR.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSDR.a(JNSDR.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00078BE7 File Offset: 0x00076DE7
		private int l()
		{
			return this.d - this.c + 1;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x00078BF8 File Offset: 0x00076DF8
		internal int m()
		{
			return this.d - this.b + 1;
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x00078C0C File Offset: 0x00076E0C
		internal void n()
		{
			try
			{
				if (this.a == ScrollBarType.Horizontal)
				{
					this.k();
				}
				else
				{
					this.j();
				}
				base.Invalidate();
			}
			catch
			{
			}
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00078C4C File Offset: 0x00076E4C
		private void a(Graphics A_1, int A_2)
		{
			JNSDR.a a = this.a[A_2];
			Rectangle rect = this.a(a.a);
			if (a.c)
			{
				if (a.a)
				{
					Brush brush = new SolidBrush(Color.Black);
					A_1.FillRectangle(brush, rect);
					brush.Dispose();
					return;
				}
				A_1.FillRectangle(this.a.c(), rect);
			}
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00078CB9 File Offset: 0x00076EB9
		internal bool o()
		{
			return this.a;
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00078CC1 File Offset: 0x00076EC1
		internal void a(bool A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00078CDC File Offset: 0x00076EDC
		private void a(Graphics A_1)
		{
			Office2007ScrollBarRenderer scrollbarRenderer = Office2007SchemeInformation.GetScrollbarRenderer(JNSDI.a(this.a.a()), this.a.c());
			scrollbarRenderer.DrawScrollBackground(A_1, base.ClientRectangle, this.a == ScrollBarType.Vertical);
			this.a(A_1, scrollbarRenderer, 0);
			this.a(A_1, scrollbarRenderer, 4);
			this.a(A_1, scrollbarRenderer, 2);
			this.a(A_1, scrollbarRenderer, 1);
			this.a(A_1, scrollbarRenderer, 3);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00078D4D File Offset: 0x00076F4D
		private void b(Graphics A_1)
		{
			if (this.a.a() == VisualStyle.Office2007)
			{
				this.a(A_1);
				return;
			}
			if (this.a && JNSEF.a())
			{
				if (!this.d(A_1))
				{
					this.c(A_1);
					return;
				}
			}
			else
			{
				this.c(A_1);
			}
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00078D8C File Offset: 0x00076F8C
		private void c(Graphics A_1)
		{
			this.b(A_1, 0);
			this.b(A_1, 4);
			this.b(A_1, 2);
			this.a(A_1, 1);
			this.a(A_1, 3);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00078DB8 File Offset: 0x00076FB8
		private bool d(Graphics A_1)
		{
			bool flag = !base.Enabled;
			if (this.a == ScrollBarType.Vertical)
			{
				JNSDR.a a = this.a[0];
				if (a.c && !JNSEF.c(A_1, a.a, a.b, a.a, flag))
				{
					return false;
				}
				a = this.a[4];
				if (a.c && !JNSEF.d(A_1, a.a, a.b, a.a, flag))
				{
					return false;
				}
				a = this.a[2];
				if (a.c && !flag && !JNSEF.a(A_1, a.a, a.b, a.a))
				{
					return false;
				}
				a = this.a[1];
				if (a.c && !JNSEF.f(A_1, a.a, a.b, a.a, flag))
				{
					return false;
				}
				a = this.a[3];
				if (a.c && !JNSEF.e(A_1, a.a, a.b, a.a, flag))
				{
					return false;
				}
			}
			else
			{
				JNSDR.a a = this.a[0];
				Rectangle a_ = this.a(a.a);
				if (a.c)
				{
					if (this.RightToLeft == RightToLeft.No)
					{
						if (!JNSEF.g(A_1, a_, a.b, a.a, flag))
						{
							return false;
						}
					}
					else if (!JNSEF.h(A_1, a_, a.b, a.a, flag))
					{
						return false;
					}
				}
				a = this.a[4];
				a_ = this.a(a.a);
				if (a.c)
				{
					if (this.RightToLeft == RightToLeft.No)
					{
						if (!JNSEF.h(A_1, a_, a.b, a.a, flag))
						{
							return false;
						}
					}
					else if (!JNSEF.g(A_1, a_, a.b, a.a, flag))
					{
						return false;
					}
				}
				a = this.a[2];
				a_ = this.a(a.a);
				if (a.c && !flag && !JNSEF.b(A_1, a_, a.b, a.a))
				{
					return false;
				}
				a = this.a[1];
				a_ = this.a(a.a);
				if (a.c && !JNSEF.j(A_1, a_, a.b, a.a, flag))
				{
					return false;
				}
				a = this.a[3];
				a_ = this.a(a.a);
				if (a.c && !JNSEF.i(A_1, a_, a.b, a.a, flag))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x000790A0 File Offset: 0x000772A0
		private void b(Graphics A_1, int A_2)
		{
			JNSDR.a a = this.a[A_2];
			this.a.a();
			Pen pen = this.a.b();
			bool flag = false;
			if (!a.c)
			{
				return;
			}
			Rectangle a_ = this.a(a.a);
			bool flag2 = a.a;
			if (flag2 && a.a == JNSDR.ScrollAreaType.Thumb && this.a.ButtonAppearance == ButtonAppearance.PopUp)
			{
				flag2 = false;
			}
			this.a.a(A_1, a_, a.b, flag2);
			if (A_2 != 0)
			{
				if (A_2 == 4)
				{
					if (this.a == ScrollBarType.Vertical)
					{
						this.a.a(A_1, a.a, 1, a.a, base.Enabled);
					}
					else if (this.RightToLeft == RightToLeft.No)
					{
						this.a.b(A_1, a_, 1, a.a, base.Enabled);
					}
					else
					{
						this.a.b(A_1, a_, -1, a.a, base.Enabled);
					}
				}
			}
			else if (this.a == ScrollBarType.Vertical)
			{
				this.a.a(A_1, a.a, -1, a.a, base.Enabled);
			}
			else if (this.RightToLeft == RightToLeft.No)
			{
				this.a.b(A_1, a_, -1, a.a, base.Enabled);
			}
			else
			{
				this.a.b(A_1, a_, 1, a.a, base.Enabled);
			}
			if (flag)
			{
				pen.Dispose();
			}
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x0007922C File Offset: 0x0007742C
		private void a(Graphics A_1, Office2007ScrollBarRenderer A_2, int A_3)
		{
			JNSDR.a a = this.a[A_3];
			if (!a.c)
			{
				return;
			}
			Rectangle r = this.a(a.a);
			switch (A_3)
			{
			case 0:
				if (this.a == ScrollBarType.Vertical)
				{
					A_2.DrawScrollButton(A_1, r, this.p(), a.b, a.a, base.Enabled, 0);
					return;
				}
				if (this.RightToLeft == RightToLeft.No)
				{
					A_2.DrawScrollButton(A_1, r, this.p(), a.b, a.a, base.Enabled, 2);
					return;
				}
				A_2.DrawScrollButton(A_1, r, this.p(), a.b, a.a, base.Enabled, 3);
				return;
			case 1:
				if (this.a == ScrollBarType.Vertical)
				{
					A_2.DrawScrollButton(A_1, r, false, a.b, a.a, base.Enabled, 6);
					return;
				}
				A_2.DrawScrollButton(A_1, r, false, a.b, a.a, base.Enabled, 8);
				return;
			case 2:
				if (this.a == ScrollBarType.Vertical)
				{
					A_2.DrawScrollButton(A_1, r, false, a.b, a.a, base.Enabled, 4);
					return;
				}
				A_2.DrawScrollButton(A_1, r, false, a.b, a.a, base.Enabled, 5);
				return;
			case 3:
				if (this.a == ScrollBarType.Vertical)
				{
					A_2.DrawScrollButton(A_1, r, false, a.b, a.a, base.Enabled, 7);
					return;
				}
				A_2.DrawScrollButton(A_1, r, false, a.b, a.a, base.Enabled, 9);
				return;
			case 4:
				if (this.a == ScrollBarType.Vertical)
				{
					A_2.DrawScrollButton(A_1, r, this.p(), a.b, a.a, base.Enabled, 1);
					return;
				}
				if (this.RightToLeft == RightToLeft.No)
				{
					A_2.DrawScrollButton(A_1, r, this.p(), a.b, a.a, base.Enabled, 3);
					return;
				}
				A_2.DrawScrollButton(A_1, r, this.p(), a.b, a.a, base.Enabled, 2);
				return;
			default:
				return;
			}
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0007944A File Offset: 0x0007764A
		private int g(int A_1)
		{
			if (A_1 < this.c)
			{
				A_1 = this.c;
			}
			if (A_1 > this.m())
			{
				A_1 = this.m();
			}
			return A_1;
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x00079470 File Offset: 0x00077670
		private void h(int A_1)
		{
			int newValue = this.e;
			ScrollEventArgs scrollEventArgs;
			switch (A_1)
			{
			case 0:
				newValue = this.g(this.e - this.f);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallDecrement, newValue);
				break;
			case 1:
				newValue = this.g(this.e - this.b);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeDecrement, newValue);
				break;
			case 2:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.ThumbTrack, this.e);
				break;
			case 3:
				newValue = this.g(this.e + this.b);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeIncrement, newValue);
				break;
			case 4:
				newValue = this.g(this.e + this.f);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallIncrement, newValue);
				break;
			case 5:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.EndScroll, this.e);
				break;
			default:
				return;
			}
			this.OnScroll(scrollEventArgs);
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x00079540 File Offset: 0x00077740
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.b)
			{
				this.a(e.X, e.Y);
				return;
			}
			this.b(true);
			if (e.Button == MouseButtons.Left && this.i != -1)
			{
				int num = this.b(e.X, e.Y);
				if (num != this.i)
				{
					this.b(this.i, false);
				}
				else
				{
					this.b(this.i, true);
				}
			}
			if (e.Button == MouseButtons.None)
			{
				this.a(false, e.X, e.Y);
			}
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x000795E0 File Offset: 0x000777E0
		private void a(int A_1, int A_2)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.i == 2)
			{
				if (this.a == ScrollBarType.Vertical)
				{
					if (!Rectangle.Inflate(clientRectangle, clientRectangle.Width * 8, SystemInformation.VerticalScrollBarArrowHeight * 2).Contains(A_1, A_2))
					{
						this.e = this.h;
						this.n();
						this.h(2);
						return;
					}
					int num = this.a[4].a.Top - this.a[0].a.Bottom;
					int num2 = A_2 - this.g - this.a[0].a.Bottom;
					if (num2 < 0)
					{
						num2 = 0;
					}
					if (num2 > num)
					{
						num2 = num;
					}
					float num3 = (float)num2 / (float)num;
					int num4 = this.c + (int)Math.Ceiling((double)(this.d - this.c) * (double)num3);
					if (num4 < this.c)
					{
						num4 = this.c;
					}
					if (num4 > this.m())
					{
						num4 = this.m();
					}
					if (num4 != this.e)
					{
						this.e = num4;
						this.n();
						this.h(2);
						return;
					}
				}
				else if (Rectangle.Inflate(base.ClientRectangle, SystemInformation.HorizontalScrollBarArrowWidth * 2, base.ClientRectangle.Height * 8).Contains(A_1, A_2))
				{
					int num = this.a[4].a.Left - this.a[0].a.Right;
					if (this.RightToLeft == RightToLeft.Yes)
					{
						A_1 = base.ClientRectangle.Right - A_1;
					}
					int num2 = A_1 - this.g - this.a[0].a.Right;
					if (num2 < 0)
					{
						num2 = 0;
					}
					if (num2 > num)
					{
						num2 = num;
					}
					float num3 = (float)num2 / (float)num;
					int num4 = this.c + (int)Math.Ceiling((double)(this.d - this.c) * (double)num3);
					if (num4 < this.c)
					{
						num4 = this.c;
					}
					if (num4 > this.m())
					{
						num4 = this.m();
					}
					if (num4 != this.e)
					{
						this.e = num4;
						this.n();
						this.h(2);
						return;
					}
				}
				else
				{
					this.e = this.h;
					this.n();
					this.h(2);
				}
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x00079840 File Offset: 0x00077A40
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.q();
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x00079850 File Offset: 0x00077A50
		private int b(int A_1, int A_2)
		{
			int num = 0;
			int num2 = 4;
			for (int i = num; i <= num2; i++)
			{
				JNSDR.a a = this.a[i];
				Rectangle rectangle = this.a(a.a);
				if (a.c && rectangle.Contains(A_1, A_2))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x000798A8 File Offset: 0x00077AA8
		private void a(bool A_1, int A_2, int A_3)
		{
			if (!this.a.a(this.o() && JNSEF.a()))
			{
				return;
			}
			if (A_1)
			{
				this.a(this.j, false);
				this.j = -1;
				return;
			}
			int num = this.b(A_2, A_3);
			if (num != this.j)
			{
				this.a(this.j, false);
				this.j = num;
				this.a(this.j, true);
			}
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0007991E File Offset: 0x00077B1E
		internal bool p()
		{
			return this.c;
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00079926 File Offset: 0x00077B26
		internal void b(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				if (this.a.a() == VisualStyle.Office2007)
				{
					base.Invalidate();
				}
			}
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0007994C File Offset: 0x00077B4C
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.b(false);
			this.q();
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x00079964 File Offset: 0x00077B64
		private void q()
		{
			if (this.b)
			{
				this.b = false;
				if (this.i == 2 && this.e != this.h)
				{
					this.h(5);
					this.OnValueChanged(new EventArgs());
				}
			}
			this.a(true, 0, 0);
			this.b(this.i, false);
			this.i = -1;
			this.a.Enabled = false;
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x000799D4 File Offset: 0x00077BD4
		private void a(int A_1, bool A_2)
		{
			if (A_1 == -1 || !base.Enabled)
			{
				return;
			}
			JNSDR.a a = this.a[A_1];
			if (a.b == A_2 || !a.c)
			{
				return;
			}
			this.a[A_1].b = A_2;
			if (this.a != null && this.a.a(this.a && JNSEF.a()))
			{
				base.Invalidate(this.a(a.a));
				base.Update();
			}
			this.b.Enabled = A_2;
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00079A70 File Offset: 0x00077C70
		private void b(int A_1, bool A_2)
		{
			if (A_1 == -1)
			{
				return;
			}
			JNSDR.a a = this.a[A_1];
			if (a.a == A_2)
			{
				return;
			}
			if (a.a != JNSDR.ScrollAreaType.Thumb || !A_2 || this.a.a() == VisualStyle.Office2007)
			{
				this.a[A_1].a = A_2;
			}
			if (a.c)
			{
				base.Invalidate(this.a(this.a[A_1].a));
				base.Update();
			}
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x00079AF8 File Offset: 0x00077CF8
		public void a(ScrollEventHandler A_1)
		{
			base.Events.AddHandler(JNSDR.a, A_1);
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x00079B0B File Offset: 0x00077D0B
		public void b(ScrollEventHandler A_1)
		{
			base.Events.RemoveHandler(JNSDR.a, A_1);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00079B20 File Offset: 0x00077D20
		protected virtual void OnScroll(ScrollEventArgs e)
		{
			ScrollEventHandler scrollEventHandler = base.Events[JNSDR.a] as ScrollEventHandler;
			if (scrollEventHandler != null)
			{
				scrollEventHandler(this, e);
			}
			this.e(e.NewValue);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x00079B5A File Offset: 0x00077D5A
		public void a(EventHandler A_1)
		{
			base.Events.AddHandler(JNSDR.b, A_1);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00079B6D File Offset: 0x00077D6D
		public void b(EventHandler A_1)
		{
			base.Events.RemoveHandler(JNSDR.b, A_1);
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x00079B80 File Offset: 0x00077D80
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[JNSDR.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x00079BAE File Offset: 0x00077DAE
		internal void a(MouseEventArgs A_1, int A_2, int A_3)
		{
			A_1 = new MouseEventArgs(A_1.Button, A_1.Clicks, A_2, A_3, A_1.Delta);
			this.OnMouseDown(A_1);
			JNSDI.a(this, true);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x00079BD9 File Offset: 0x00077DD9
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.a(this.j, false);
			this.b(this.i, false);
			this.i();
			base.Update();
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x00079C08 File Offset: 0x00077E08
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
		}

		// Token: 0x040006AD RID: 1709
		internal const int _Deleted;

		// Token: 0x040006AE RID: 1710
		internal const int $FD$B40;

		// Token: 0x040006AF RID: 1711
		internal const int $FD$B41;

		// Token: 0x040006B0 RID: 1712
		internal const int $FD$B42;

		// Token: 0x040006B1 RID: 1713
		internal const int $FD$B43;

		// Token: 0x040006B2 RID: 1714
		internal const int $FD$B44;

		// Token: 0x040006B3 RID: 1715
		private int a = -1;

		// Token: 0x040006B4 RID: 1716
		private Timer a;

		// Token: 0x040006B5 RID: 1717
		private Timer b;

		// Token: 0x040006B6 RID: 1718
		private JNSDR.a[] a = new JNSDR.a[10];

		// Token: 0x040006B7 RID: 1719
		private ScrollBarType a;

		// Token: 0x040006B8 RID: 1720
		private int b = 1;

		// Token: 0x040006B9 RID: 1721
		private int c;

		// Token: 0x040006BA RID: 1722
		private int d = int.MaxValue;

		// Token: 0x040006BB RID: 1723
		private int e;

		// Token: 0x040006BC RID: 1724
		private int f = 1;

		// Token: 0x040006BD RID: 1725
		private bool a = true;

		// Token: 0x040006BE RID: 1726
		private bool b;

		// Token: 0x040006BF RID: 1727
		private int g;

		// Token: 0x040006C0 RID: 1728
		private int h;

		// Token: 0x040006C1 RID: 1729
		private int i = -1;

		// Token: 0x040006C2 RID: 1730
		private int j = -1;

		// Token: 0x040006C3 RID: 1731
		private bool c;

		// Token: 0x040006C4 RID: 1732
		private static object a = new object();

		// Token: 0x040006C5 RID: 1733
		private static object b = new object();

		// Token: 0x040006C6 RID: 1734
		internal ControlStyle a;

		// Token: 0x020001C3 RID: 451
		private enum ScrollAreaType
		{
			// Token: 0x04000C77 RID: 3191
			NotSet,
			// Token: 0x04000C78 RID: 3192
			Arrow,
			// Token: 0x04000C79 RID: 3193
			Thumb,
			// Token: 0x04000C7A RID: 3194
			Page
		}

		// Token: 0x020001C4 RID: 452
		private struct a
		{
			// Token: 0x06001C91 RID: 7313 RVA: 0x000AAB86 File Offset: 0x000A8D86
			internal a(JNSDR.ScrollAreaType type)
			{
				this.a = false;
				this.b = false;
				this.a = Rectangle.Empty;
				this.a = type;
				this.c = true;
			}

			// Token: 0x04000C7B RID: 3195
			internal bool a;

			// Token: 0x04000C7C RID: 3196
			internal bool b;

			// Token: 0x04000C7D RID: 3197
			internal Rectangle a;

			// Token: 0x04000C7E RID: 3198
			internal bool c;

			// Token: 0x04000C7F RID: 3199
			internal JNSDR.ScrollAreaType a;
		}
	}
}
