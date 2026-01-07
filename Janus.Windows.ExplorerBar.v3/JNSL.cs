using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.ExplorerBar.Internal;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000004 RID: 4
	internal class JNSL : Control
	{
		// Token: 0x06000170 RID: 368 RVA: 0x0000CBF0 File Offset: 0x0000ADF0
		private void a()
		{
			this.a = new Timer();
			this.a.Tick += this.a;
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this.b = new Timer();
			this.b.Enabled = false;
			this.b.Interval = 50;
			this.b.Tick += this.b;
			this.a = new ControlStyle(this);
			this.a = VisualStyle.Standard;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		internal JNSL(ScrollBarType type)
		{
			this.a = type;
			this.a();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		protected override void OnPaint(PaintEventArgs pe)
		{
			if (this.a == null)
			{
				pe.Graphics.FillRectangle(SystemBrushes.Control, base.ClientRectangle);
				return;
			}
			this.a(pe.Graphics);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000CD1D File Offset: 0x0000AF1D
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000CD1F File Offset: 0x0000AF1F
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000CD28 File Offset: 0x0000AF28
		public ScrollBarType b()
		{
			return this.a;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000CD30 File Offset: 0x0000AF30
		public void a(ScrollBarType A_1)
		{
			if (!Enum.IsDefined(typeof(ScrollBarType), A_1))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.h();
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000CD68 File Offset: 0x0000AF68
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button != MouseButtons.Left)
			{
				return;
			}
			this.h = this.b(e.X, e.Y);
			this.b(this.h, true);
			if (this.h != -1)
			{
				int num = this.h;
				if (num == 2)
				{
					this.b = true;
					this.OnScroll(new ScrollEventArgs(ScrollEventType.ThumbTrack, this.d));
					this.g = this.d;
					if (this.a == ScrollBarType.Vertical)
					{
						this.f = e.Y - this.a[2].a.Top;
						return;
					}
					this.f = e.X - this.a[2].a.Left;
					return;
				}
				else
				{
					this.g(this.h);
					this.a.Interval = 500;
					this.a.Enabled = true;
				}
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000CE64 File Offset: 0x0000B064
		protected void a(object A_1, EventArgs A_2)
		{
			try
			{
				if (this.h != -1)
				{
					Point p = Cursor.Position;
					p = base.PointToClient(p);
					this.OnMouseMove(new MouseEventArgs(MouseButtons.Left, 0, p.X, p.Y, 0));
					if (this.a[this.h].a)
					{
						this.g(this.h);
					}
				}
				if (this.a.Interval != 30)
				{
					this.a.Interval = 30;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000CF00 File Offset: 0x0000B100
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

		// Token: 0x0600017A RID: 378 RVA: 0x0000CF58 File Offset: 0x0000B158
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.a == ScrollBarType.Vertical)
			{
				if (base.Width != SystemInformation.VerticalScrollBarWidth)
				{
					base.Width = SystemInformation.VerticalScrollBarWidth;
					return;
				}
			}
			else if (base.Height != SystemInformation.HorizontalScrollBarHeight)
			{
				base.Height = SystemInformation.HorizontalScrollBarHeight;
				return;
			}
			this.h();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000CFAC File Offset: 0x0000B1AC
		public int c()
		{
			return this.a;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		public void a(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.h();
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000CFD3 File Offset: 0x0000B1D3
		public int d()
		{
			return this.b;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000CFDB File Offset: 0x0000B1DB
		public void b(int A_1)
		{
			if (A_1 != this.b)
			{
				this.b = A_1;
				if (this.d < this.b)
				{
					this.d(this.b);
				}
				this.h();
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000D00D File Offset: 0x0000B20D
		public int e()
		{
			return this.c;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000D015 File Offset: 0x0000B215
		public void c(int A_1)
		{
			if (A_1 != this.c)
			{
				this.c = A_1;
				if (this.d > this.l())
				{
					this.d(this.l());
				}
				this.h();
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000D047 File Offset: 0x0000B247
		public int f()
		{
			return this.d;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000D050 File Offset: 0x0000B250
		public void d(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.l())
			{
				A_1 = this.l();
			}
			if (A_1 != this.d)
			{
				this.d = A_1;
				this.OnValueChanged(new EventArgs());
				this.q();
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000D0A0 File Offset: 0x0000B2A0
		public int g()
		{
			return this.e;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
		public void e(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.e)
			{
				this.e = A_1;
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000D0C4 File Offset: 0x0000B2C4
		private void h()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.a == ScrollBarType.Vertical)
			{
				int width = SystemInformation.VerticalScrollBarWidth;
				int height = clientRectangle.Height;
				int verticalScrollBarArrowHeight = SystemInformation.VerticalScrollBarArrowHeight;
				JNSL.a a = new JNSL.a(JNSL.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, width, verticalScrollBarArrowHeight);
				this.a[0] = a;
				a = new JNSL.a(JNSL.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Bottom - verticalScrollBarArrowHeight, width, verticalScrollBarArrowHeight);
				this.a[4] = a;
				this.i();
			}
			else
			{
				int width = clientRectangle.Width;
				int height = SystemInformation.HorizontalScrollBarHeight;
				int horizontalScrollBarArrowWidth = SystemInformation.HorizontalScrollBarArrowWidth;
				JNSL.a a = new JNSL.a(JNSL.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[0] = a;
				a = new JNSL.a(JNSL.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Right - horizontalScrollBarArrowWidth, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[4] = a;
				this.j();
			}
			base.Invalidate();
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000D20C File Offset: 0x0000B40C
		private void i()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(clientRectangle.Left, this.a[0].a.Bottom, clientRectangle.Width, this.a[4].a.Top - this.a[0].a.Bottom);
			JNSL.a a = new JNSL.a(JNSL.ScrollAreaType.Thumb);
			Rectangle empty;
			if (!base.Enabled || rectangle.Height < 8)
			{
				empty = Rectangle.Empty;
				a.c = false;
			}
			else
			{
				int num2;
				if (this.a > 0)
				{
					float num = (float)this.a / (float)this.k();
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
				if (this.k() <= 0 || this.c <= this.b)
				{
					num2 = rectangle.Height;
				}
				float num3;
				if (this.k() - this.a > 0)
				{
					num3 = (float)(this.d - this.b) / (float)(this.k() - this.a);
					num3 *= (float)(rectangle.Height - num2);
				}
				else
				{
					num2 = rectangle.Height;
					num3 = 0f;
				}
				int num4 = rectangle.Top;
				if (this.d > this.b)
				{
					num4 += (int)num3;
				}
				if (num4 < rectangle.Top)
				{
					num4 = rectangle.Top;
				}
				if (this.d == this.l() || num4 + num2 > rectangle.Bottom)
				{
					num4 = rectangle.Bottom - num2;
				}
				empty = new Rectangle(clientRectangle.Left, num4, clientRectangle.Width, num2);
			}
			a.a = empty;
			if (this.h == 2)
			{
				if (this.a.ButtonAppearance == ScrollBarAppearance.PopUp)
				{
					a.b = true;
				}
				else if (this.a.d())
				{
					a.a = true;
				}
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSL.a(JNSL.ScrollAreaType.Page);
				if (empty.Top > rectangle.Top)
				{
					a.a = new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, empty.Top - rectangle.Top);
				}
				else
				{
					a.a = Rectangle.Empty;
					a.c = false;
				}
				if (1 == this.h)
				{
					a.a = true;
				}
				this.a[1] = a;
				a = new JNSL.a(JNSL.ScrollAreaType.Page);
				if (empty.Bottom < rectangle.Bottom)
				{
					a.a = new Rectangle(rectangle.Left, empty.Bottom, rectangle.Width, rectangle.Bottom - empty.Bottom);
				}
				else
				{
					a.a = Rectangle.Empty;
					a.c = false;
				}
				if (3 == this.h)
				{
					a.a = true;
				}
				this.a[3] = a;
				return;
			}
			a = new JNSL.a(JNSL.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSL.a(JNSL.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000D570 File Offset: 0x0000B770
		private void j()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(this.a[0].a.Right, clientRectangle.Top, this.a[4].a.Left - this.a[0].a.Right, clientRectangle.Height);
			JNSL.a a = new JNSL.a(JNSL.ScrollAreaType.Thumb);
			Rectangle empty;
			if (rectangle.Width < 8 || !base.Enabled)
			{
				empty = Rectangle.Empty;
				a.c = false;
			}
			else
			{
				int num2;
				if (this.a != 0)
				{
					float num = (float)this.a / (float)this.k();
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
				if (this.k() <= 0 || this.c <= this.b)
				{
					num2 = rectangle.Width;
				}
				float num3;
				if (this.k() - this.a > 0)
				{
					num3 = (float)(this.d - this.b) / (float)(this.k() - this.a);
					num3 *= (float)(rectangle.Width - num2);
				}
				else
				{
					num2 = rectangle.Width;
					num3 = 0f;
				}
				int num4 = rectangle.Left;
				if (this.d > this.b)
				{
					num4 += (int)num3;
				}
				if (num4 < rectangle.Left)
				{
					num4 = rectangle.Left;
				}
				if (this.d == this.l() || num4 + num2 > rectangle.Right)
				{
					num4 = rectangle.Right - num2;
				}
				empty = new Rectangle(num4, base.ClientRectangle.Top, num2, base.ClientRectangle.Height);
			}
			a.a = empty;
			if (this.h == 2)
			{
				if (this.a.ButtonAppearance == ScrollBarAppearance.PopUp)
				{
					a.b = true;
				}
				else if (this.a.d())
				{
					a.a = true;
				}
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSL.a(JNSL.ScrollAreaType.Page);
				if (empty.Left > rectangle.Left)
				{
					a.a = new Rectangle(rectangle.Left, rectangle.Top, empty.Left - rectangle.Left, rectangle.Height);
				}
				else
				{
					a.a = Rectangle.Empty;
					a.c = false;
				}
				if (1 == this.h)
				{
					a.a = true;
				}
				this.a[1] = a;
				a = new JNSL.a(JNSL.ScrollAreaType.Page);
				if (empty.Right < rectangle.Right)
				{
					a.a = new Rectangle(empty.Right, rectangle.Top, rectangle.Right - empty.Right, rectangle.Height);
				}
				else
				{
					a.a = Rectangle.Empty;
					a.c = false;
				}
				if (3 == this.h)
				{
					a.a = true;
				}
				this.a[3] = a;
				return;
			}
			a = new JNSL.a(JNSL.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSL.a(JNSL.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000D8E3 File Offset: 0x0000BAE3
		private int k()
		{
			return this.c - this.b + 1;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000D8F4 File Offset: 0x0000BAF4
		private int l()
		{
			return this.c - this.a + 1;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000D905 File Offset: 0x0000BB05
		public bool m()
		{
			return this.a;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000D90D File Offset: 0x0000BB0D
		public void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000D925 File Offset: 0x0000BB25
		internal VisualStyle n()
		{
			return this.a;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000D92D File Offset: 0x0000BB2D
		internal void a(VisualStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000D945 File Offset: 0x0000BB45
		internal Office2007ColorScheme o()
		{
			return this.a;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000D94D File Offset: 0x0000BB4D
		internal void a(Office2007ColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000D965 File Offset: 0x0000BB65
		internal Color p()
		{
			return this.a;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000D96D File Offset: 0x0000BB6D
		internal void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000D98A File Offset: 0x0000BB8A
		internal void q()
		{
			if (!base.Visible)
			{
				return;
			}
			if (this.a == ScrollBarType.Horizontal)
			{
				this.j();
			}
			else
			{
				this.i();
			}
			base.Invalidate();
			base.Update();
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000D9B8 File Offset: 0x0000BBB8
		private void a(Graphics A_1, int A_2)
		{
			JNSL.a a = this.a[A_2];
			if (a.c)
			{
				if (a.a)
				{
					Brush brush = new SolidBrush(Color.Black);
					A_1.FillRectangle(brush, a.a);
					brush.Dispose();
					return;
				}
				A_1.FillRectangle(this.a.c(), a.a);
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000DA23 File Offset: 0x0000BC23
		private void a(Graphics A_1)
		{
			if (this.n() == VisualStyle.Office2007)
			{
				this.c(A_1);
				return;
			}
			if (this.a.c() && JNSD.a(false))
			{
				this.d(A_1);
				return;
			}
			this.b(A_1);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000DA5A File Offset: 0x0000BC5A
		private void b(Graphics A_1)
		{
			this.b(A_1, 0);
			this.b(A_1, 4);
			this.b(A_1, 2);
			this.a(A_1, 1);
			this.a(A_1, 3);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000DA84 File Offset: 0x0000BC84
		private void c(Graphics A_1)
		{
			bool flag = !base.Enabled;
			Office2007ScrollBarRenderer scrollbarRenderer = Office2007SchemeInformation.GetScrollbarRenderer(JNSE.a(this.o()), this.p());
			scrollbarRenderer.DrawScrollBackground(A_1, base.ClientRectangle, this.a == ScrollBarType.Vertical);
			if (this.a == ScrollBarType.Vertical)
			{
				JNSL.a a = this.a[0];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 0);
				}
				a = this.a[4];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 1);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 4);
				}
				a = this.a[1];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 6);
				}
				a = this.a[3];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 7);
					return;
				}
			}
			else
			{
				JNSL.a a = this.a[0];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 2);
				}
				a = this.a[4];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 3);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 5);
				}
				a = this.a[1];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 8);
				}
				a = this.a[3];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.m(), a.b, a.a, base.Enabled, 9);
				}
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000DD88 File Offset: 0x0000BF88
		private void d(Graphics A_1)
		{
			bool flag = !base.Enabled;
			JNSQ jnsq = new JNSQ();
			if (this.a == ScrollBarType.Vertical)
			{
				JNSL.a a = this.a[0];
				if (a.c)
				{
					jnsq.a(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[4];
				if (a.c)
				{
					jnsq.b(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					jnsq.a(A_1, a.a, a.b, a.a);
				}
				a = this.a[1];
				if (a.c)
				{
					jnsq.d(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[3];
				if (a.c)
				{
					jnsq.c(A_1, a.a, a.b, a.a, flag);
					return;
				}
			}
			else
			{
				JNSL.a a = this.a[0];
				if (a.c)
				{
					jnsq.e(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[4];
				if (a.c)
				{
					jnsq.f(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					jnsq.b(A_1, a.a, a.b, a.a);
				}
				a = this.a[1];
				if (a.c)
				{
					jnsq.g(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[3];
				if (a.c)
				{
					jnsq.h(A_1, a.a, a.b, a.a, flag);
				}
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000DFE8 File Offset: 0x0000C1E8
		private void b(Graphics A_1, int A_2)
		{
			JNSL.a a = this.a[A_2];
			this.a.a();
			Pen pen = this.a.a();
			bool flag = false;
			if (!a.c)
			{
				return;
			}
			bool flag2 = a.a;
			if (flag2 && a.a == JNSL.ScrollAreaType.Thumb && this.a.ButtonAppearance == ScrollBarAppearance.PopUp)
			{
				flag2 = false;
			}
			this.a.a(A_1, a.a, a.b, flag2);
			if (A_2 != 0)
			{
				if (A_2 == 4)
				{
					if (this.a == ScrollBarType.Vertical)
					{
						this.a.a(A_1, a.a, 1, a.a, a.b, base.Enabled);
					}
					else
					{
						this.a.b(A_1, a.a, 1, a.a, a.b, base.Enabled);
					}
				}
			}
			else if (this.a == ScrollBarType.Vertical)
			{
				this.a.a(A_1, a.a, -1, a.a, a.b, base.Enabled);
			}
			else
			{
				this.a.b(A_1, a.a, -1, a.a, a.b, base.Enabled);
			}
			if (flag)
			{
				pen.Dispose();
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000E141 File Offset: 0x0000C341
		private int f(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.l())
			{
				A_1 = this.l();
			}
			return A_1;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000E168 File Offset: 0x0000C368
		private void g(int A_1)
		{
			int newValue = this.d;
			ScrollEventArgs scrollEventArgs;
			switch (A_1)
			{
			case 0:
				newValue = this.f(this.d - this.e);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallDecrement, newValue);
				break;
			case 1:
				newValue = this.f(this.d - this.a);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeDecrement, newValue);
				break;
			case 2:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.ThumbTrack, this.d);
				break;
			case 3:
				newValue = this.f(this.d + this.a);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeIncrement, newValue);
				break;
			case 4:
				newValue = this.f(this.d + this.e);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallIncrement, newValue);
				break;
			case 5:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.EndScroll, this.d);
				break;
			default:
				return;
			}
			this.OnScroll(scrollEventArgs);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000E238 File Offset: 0x0000C438
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.b)
			{
				this.a(e.X, e.Y);
				return;
			}
			if (e.Button == MouseButtons.Left && this.h != -1)
			{
				int num = this.b(e.X, e.Y);
				if (num != this.h)
				{
					this.b(this.h, false);
				}
				else
				{
					this.b(this.h, true);
				}
			}
			if (e.Button == MouseButtons.None)
			{
				this.a(false, e.X, e.Y);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000E2D0 File Offset: 0x0000C4D0
		private void a(int A_1, int A_2)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.h == 2)
			{
				if (this.a == ScrollBarType.Vertical)
				{
					if (!Rectangle.Inflate(clientRectangle, clientRectangle.Width * 8, SystemInformation.VerticalScrollBarArrowHeight * 2).Contains(A_1, A_2))
					{
						this.d = this.g;
						this.q();
						this.g(2);
						return;
					}
					int num = this.a[4].a.Top - this.a[0].a.Bottom;
					int num2 = A_2 - this.f - this.a[0].a.Bottom;
					if (num2 < 0)
					{
						num2 = 0;
					}
					if (num2 > num)
					{
						num2 = num;
					}
					float num3 = (float)num2 / (float)num;
					int num4 = this.b + (int)((float)(this.c - this.b) * num3);
					if (num4 < this.b)
					{
						num4 = this.b;
					}
					if (num4 > this.l())
					{
						num4 = this.l();
					}
					if (num4 != this.d)
					{
						this.d = num4;
						this.q();
						this.g(2);
						return;
					}
				}
				else if (Rectangle.Inflate(base.ClientRectangle, SystemInformation.HorizontalScrollBarArrowWidth * 2, base.ClientRectangle.Height * 8).Contains(A_1, A_2))
				{
					int num = this.a[4].a.Left - this.a[0].a.Right;
					int num2 = A_1 - this.f - this.a[0].a.Right;
					if (num2 < 0)
					{
						num2 = 0;
					}
					if (num2 > num)
					{
						num2 = num;
					}
					float num3 = (float)num2 / (float)num;
					int num4 = this.b + (int)((float)(this.c - this.b + 1) * num3);
					if (num4 < this.b)
					{
						num4 = this.b;
					}
					if (num4 > this.l())
					{
						num4 = this.l();
					}
					if (num4 != this.d)
					{
						this.d = num4;
						this.q();
						this.g(2);
						return;
					}
				}
				else
				{
					this.d = this.g;
					this.q();
					this.g(2);
				}
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000E50A File Offset: 0x0000C70A
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.OnMouseLeave(new EventArgs());
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000E51E File Offset: 0x0000C71E
		internal int a(Point A_1)
		{
			A_1 = base.PointToClient(A_1);
			return this.b(A_1.X, A_1.Y);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000E540 File Offset: 0x0000C740
		private int b(int A_1, int A_2)
		{
			int num = 0;
			int num2 = 4;
			for (int i = num; i <= num2; i++)
			{
				JNSL.a a = this.a[i];
				if (a.c && a.a.Contains(A_1, A_2))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000E58C File Offset: 0x0000C78C
		private void a(bool A_1, int A_2, int A_3)
		{
			if (!this.a.d())
			{
				return;
			}
			if (A_1)
			{
				this.a(this.i, false);
				this.i = -1;
				return;
			}
			int num = this.b(A_2, A_3);
			if (num != this.i)
			{
				this.a(this.i, false);
				this.i = num;
				this.a(this.i, true);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000E5F2 File Offset: 0x0000C7F2
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.a(true);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000E604 File Offset: 0x0000C804
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(false);
			if (this.b)
			{
				this.b = false;
				if (this.h == 2 && this.d != this.g)
				{
					this.g(5);
					this.OnValueChanged(new EventArgs());
				}
			}
			this.a(true, 0, 0);
			this.b(this.h, false);
			this.h = -1;
			this.a.Enabled = false;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000E680 File Offset: 0x0000C880
		private void a(int A_1, bool A_2)
		{
			if (A_1 == -1 || !base.Enabled)
			{
				return;
			}
			JNSL.a a = this.a[A_1];
			if (a.b == A_2 || !a.c)
			{
				return;
			}
			this.a[A_1].b = A_2;
			if (this.a != null && this.a.d())
			{
				base.Invalidate(a.a);
				base.Update();
			}
			this.b.Enabled = A_2;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000E708 File Offset: 0x0000C908
		internal void b(int A_1, bool A_2)
		{
			if (A_1 == -1)
			{
				return;
			}
			JNSL.a a = this.a[A_1];
			if (a.a == A_2)
			{
				return;
			}
			if (a.a != JNSL.ScrollAreaType.Thumb || !A_2)
			{
				this.a[A_1].a = A_2;
			}
			if (a.c)
			{
				base.Invalidate(this.a[A_1].a);
				base.Update();
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000E77C File Offset: 0x0000C97C
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000E795 File Offset: 0x0000C995
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000E7AE File Offset: 0x0000C9AE
		protected virtual void OnScroll(ScrollEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
			this.d(e.NewValue);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000E7D1 File Offset: 0x0000C9D1
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000E7EA File Offset: 0x0000C9EA
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000E803 File Offset: 0x0000CA03
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000E81C File Offset: 0x0000CA1C
		internal void a(MouseEventArgs A_1, int A_2, int A_3)
		{
			A_1 = new MouseEventArgs(A_1.Button, A_1.Clicks, A_2, A_3, A_1.Delta);
			this.OnMouseDown(A_1);
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				base.Capture = true;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000E878 File Offset: 0x0000CA78
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.a(this.i, false);
			this.b(this.h, false);
			this.h();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000E8A1 File Offset: 0x0000CAA1
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000E8AA File Offset: 0x0000CAAA
		public ControlStyle r()
		{
			return this.a;
		}

		// Token: 0x04000077 RID: 119
		internal const int _Deleted;

		// Token: 0x04000078 RID: 120
		internal const int $FD$22A;

		// Token: 0x04000079 RID: 121
		internal const int $FD$22B;

		// Token: 0x0400007A RID: 122
		internal const int $FD$22C;

		// Token: 0x0400007B RID: 123
		internal const int $FD$22D;

		// Token: 0x0400007C RID: 124
		internal const int $FD$22E;

		// Token: 0x0400007D RID: 125
		private Timer a;

		// Token: 0x0400007E RID: 126
		private Timer b;

		// Token: 0x0400007F RID: 127
		private VisualStyle a;

		// Token: 0x04000080 RID: 128
		private JNSL.a[] a = new JNSL.a[10];

		// Token: 0x04000081 RID: 129
		private ScrollBarType a;

		// Token: 0x04000082 RID: 130
		private int a = 1;

		// Token: 0x04000083 RID: 131
		private int b;

		// Token: 0x04000084 RID: 132
		private int c = int.MaxValue;

		// Token: 0x04000085 RID: 133
		private int d;

		// Token: 0x04000086 RID: 134
		private int e = 1;

		// Token: 0x04000087 RID: 135
		private bool a;

		// Token: 0x04000088 RID: 136
		private Office2007ColorScheme a;

		// Token: 0x04000089 RID: 137
		private Color a;

		// Token: 0x0400008A RID: 138
		private bool b;

		// Token: 0x0400008B RID: 139
		private int f;

		// Token: 0x0400008C RID: 140
		private int g;

		// Token: 0x0400008D RID: 141
		internal int h = -1;

		// Token: 0x0400008E RID: 142
		private int i = -1;

		// Token: 0x0400008F RID: 143
		private ScrollEventHandler a;

		// Token: 0x04000090 RID: 144
		private EventHandler a;

		// Token: 0x04000091 RID: 145
		private ControlStyle a;

		// Token: 0x02000055 RID: 85
		private enum ScrollAreaType
		{
			// Token: 0x040002D3 RID: 723
			NotSet,
			// Token: 0x040002D4 RID: 724
			Arrow,
			// Token: 0x040002D5 RID: 725
			Thumb,
			// Token: 0x040002D6 RID: 726
			Page
		}

		// Token: 0x02000056 RID: 86
		private struct a
		{
			// Token: 0x0600056E RID: 1390 RVA: 0x00022B1E File Offset: 0x00020D1E
			internal a(JNSL.ScrollAreaType type)
			{
				this.a = false;
				this.b = false;
				this.a = Rectangle.Empty;
				this.a = type;
				this.c = true;
			}

			// Token: 0x040002D7 RID: 727
			internal bool a;

			// Token: 0x040002D8 RID: 728
			internal bool b;

			// Token: 0x040002D9 RID: 729
			internal Rectangle a;

			// Token: 0x040002DA RID: 730
			internal bool c;

			// Token: 0x040002DB RID: 731
			internal JNSL.ScrollAreaType a;
		}
	}
}
