using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200005F RID: 95
	internal class JNSAZ : Control
	{
		// Token: 0x060009F8 RID: 2552 RVA: 0x0004D500 File Offset: 0x0004B700
		private void a()
		{
			this.a = new Timer();
			this.a.Tick += this.a;
			this.b = new Timer();
			this.b.Enabled = false;
			this.b.Interval = 50;
			this.b.Tick += this.b;
			this.a = VisualStyle.Standard;
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0004D574 File Offset: 0x0004B774
		internal JNSAZ(ScrollBarType type)
		{
			this.a = type;
			this.a();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0004D5E8 File Offset: 0x0004B7E8
		protected override void OnPaint(PaintEventArgs pe)
		{
			if (this.a == null)
			{
				pe.Graphics.FillRectangle(SystemBrushes.Control, base.ClientRectangle);
			}
			else
			{
				this.a(pe.Graphics);
			}
			base.OnPaint(pe);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0004D61D File Offset: 0x0004B81D
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0004D626 File Offset: 0x0004B826
		public ScrollBarType b()
		{
			return this.a;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0004D62E File Offset: 0x0004B82E
		public void a(ScrollBarType A_1)
		{
			if (!Enum.IsDefined(typeof(ScrollBarType), A_1))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.l();
			}
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0004D663 File Offset: 0x0004B863
		public bool c()
		{
			return this.a;
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0004D66B File Offset: 0x0004B86B
		public void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0004D683 File Offset: 0x0004B883
		internal VisualStyle d()
		{
			return this.a;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0004D68B File Offset: 0x0004B88B
		internal void a(VisualStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0004D6A3 File Offset: 0x0004B8A3
		internal Office2007ColorScheme e()
		{
			return this.a;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0004D6AB File Offset: 0x0004B8AB
		internal void a(Office2007ColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0004D6C3 File Offset: 0x0004B8C3
		internal Color f()
		{
			return this.a;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0004D6CB File Offset: 0x0004B8CB
		internal void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0004D6E8 File Offset: 0x0004B8E8
		internal void a(int A_1, int A_2)
		{
			this.h = this.c(A_1, A_2);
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
						this.f = A_2 - this.a[2].a.Top;
						return;
					}
					this.f = A_1 - this.a[2].a.Left;
					return;
				}
				else
				{
					this.h(this.h);
					this.a.Interval = 500;
					this.a.Enabled = true;
				}
			}
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0004D7BC File Offset: 0x0004B9BC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			JNSW.a(this);
			if (e.Button != MouseButtons.Left)
			{
				return;
			}
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			this.OnScrolling(cancelEventArgs);
			if (!cancelEventArgs.Cancel)
			{
				this.a(e.X, e.Y);
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0004D80C File Offset: 0x0004BA0C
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
						this.h(this.h);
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

		// Token: 0x06000A09 RID: 2569 RVA: 0x0004D8A8 File Offset: 0x0004BAA8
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

		// Token: 0x06000A0A RID: 2570 RVA: 0x0004D900 File Offset: 0x0004BB00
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
			this.l();
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0004D954 File Offset: 0x0004BB54
		public int g()
		{
			return this.a;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0004D95C File Offset: 0x0004BB5C
		public void a(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.l();
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0004D97B File Offset: 0x0004BB7B
		public int h()
		{
			return this.b;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0004D983 File Offset: 0x0004BB83
		public void b(int A_1)
		{
			if (A_1 != this.b)
			{
				this.b = A_1;
				if (this.d < this.b)
				{
					this.d(this.b);
				}
				this.l();
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0004D9B5 File Offset: 0x0004BBB5
		public int i()
		{
			return this.c;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0004D9BD File Offset: 0x0004BBBD
		public void c(int A_1)
		{
			if (A_1 != this.c)
			{
				this.c = A_1;
				if (this.d > this.p())
				{
					this.d(this.p());
				}
				this.l();
			}
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0004D9EF File Offset: 0x0004BBEF
		public int j()
		{
			return this.d;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0004D9F8 File Offset: 0x0004BBF8
		public void d(int A_1)
		{
			if (A_1 > this.p())
			{
				A_1 = this.p();
			}
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 != this.d)
			{
				this.d = A_1;
				this.OnValueChanged(new EventArgs());
				this.q();
			}
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0004DA48 File Offset: 0x0004BC48
		internal void e(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.p())
			{
				A_1 = this.p();
			}
			if (this.d != A_1)
			{
				this.d = A_1;
				this.q();
			}
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0004DA82 File Offset: 0x0004BC82
		public int k()
		{
			return this.e;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0004DA8A File Offset: 0x0004BC8A
		public void f(int A_1)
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

		// Token: 0x06000A16 RID: 2582 RVA: 0x0004DAA4 File Offset: 0x0004BCA4
		private void l()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.a == ScrollBarType.Vertical)
			{
				int width = SystemInformation.VerticalScrollBarWidth;
				int height = clientRectangle.Height;
				int verticalScrollBarArrowHeight = SystemInformation.VerticalScrollBarArrowHeight;
				JNSAZ.a a = new JNSAZ.a(JNSAZ.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, width, verticalScrollBarArrowHeight);
				this.a[0] = a;
				a = new JNSAZ.a(JNSAZ.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Bottom - verticalScrollBarArrowHeight, width, verticalScrollBarArrowHeight);
				this.a[4] = a;
				this.m();
			}
			else
			{
				int width = clientRectangle.Width;
				int height = SystemInformation.HorizontalScrollBarHeight;
				int horizontalScrollBarArrowWidth = SystemInformation.HorizontalScrollBarArrowWidth;
				JNSAZ.a a = new JNSAZ.a(JNSAZ.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[0] = a;
				a = new JNSAZ.a(JNSAZ.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Right - horizontalScrollBarArrowWidth, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[4] = a;
				this.n();
			}
			base.Invalidate();
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0004DBEC File Offset: 0x0004BDEC
		private void m()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(clientRectangle.Left, this.a[0].a.Bottom, clientRectangle.Width, this.a[4].a.Top - this.a[0].a.Bottom);
			JNSAZ.a a = new JNSAZ.a(JNSAZ.ScrollAreaType.Thumb);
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
					float num = (float)this.a / (float)this.o();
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
				if (this.o() <= 0 || this.c <= this.b)
				{
					num2 = rectangle.Height;
				}
				float num3;
				if (this.o() - this.a > 0)
				{
					num3 = (float)(this.d - this.b) / (float)(this.o() - this.a);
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
				if (this.d == this.p() || num4 + num2 > rectangle.Bottom)
				{
					num4 = rectangle.Bottom - num2;
				}
				empty = new Rectangle(clientRectangle.Left, num4, clientRectangle.Width, num2);
			}
			a.a = empty;
			if (this.h == 2)
			{
				if (this.a.ButtonAppearance == Appearance.PopUp)
				{
					a.b = true;
				}
				else if (this.a.a())
				{
					a.a = true;
				}
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSAZ.a(JNSAZ.ScrollAreaType.Page);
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
				a = new JNSAZ.a(JNSAZ.ScrollAreaType.Page);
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
			a = new JNSAZ.a(JNSAZ.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSAZ.a(JNSAZ.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0004DF50 File Offset: 0x0004C150
		private void n()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(this.a[0].a.Right, clientRectangle.Top, this.a[4].a.Left - this.a[0].a.Right, clientRectangle.Height);
			JNSAZ.a a = new JNSAZ.a(JNSAZ.ScrollAreaType.Thumb);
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
					float num = (float)this.a / (float)this.o();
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
				if (this.o() <= 0 || this.c <= this.b)
				{
					num2 = rectangle.Width;
				}
				float num3;
				if (this.o() - this.a > 0)
				{
					num3 = (float)(this.d - this.b) / (float)(this.o() - this.a);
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
				if (this.d == this.p() || num4 + num2 > rectangle.Right)
				{
					num4 = rectangle.Right - num2;
				}
				empty = new Rectangle(num4, base.ClientRectangle.Top, num2, base.ClientRectangle.Height);
			}
			a.a = empty;
			if (this.h == 2)
			{
				if (this.a.ButtonAppearance == Appearance.PopUp)
				{
					a.b = true;
				}
				else if (this.a.a())
				{
					a.a = true;
				}
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSAZ.a(JNSAZ.ScrollAreaType.Page);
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
				a = new JNSAZ.a(JNSAZ.ScrollAreaType.Page);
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
			a = new JNSAZ.a(JNSAZ.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSAZ.a(JNSAZ.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0004E2C3 File Offset: 0x0004C4C3
		private int o()
		{
			return this.c - this.b + 1;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0004E2D4 File Offset: 0x0004C4D4
		private int p()
		{
			return this.c - this.a + 1;
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0004E2E5 File Offset: 0x0004C4E5
		internal void q()
		{
			if (!base.Visible)
			{
				return;
			}
			if (this.a == ScrollBarType.Horizontal)
			{
				this.n();
			}
			else
			{
				this.m();
			}
			base.Invalidate();
			base.Update();
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0004E314 File Offset: 0x0004C514
		private void a(Graphics A_1, int A_2)
		{
			JNSAZ.a a = this.a[A_2];
			if (a.c)
			{
				if (a.a)
				{
					Brush brush = new SolidBrush(Color.Black);
					A_1.FillRectangle(brush, a.a);
					brush.Dispose();
					return;
				}
				A_1.FillRectangle(this.a.b(), a.a);
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0004E37F File Offset: 0x0004C57F
		private void a(Graphics A_1)
		{
			if (this.d() == VisualStyle.Office2007)
			{
				this.c(A_1);
				return;
			}
			if (this.a.c() && JNSAV.a(false))
			{
				this.d(A_1);
				return;
			}
			this.b(A_1);
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0004E3B6 File Offset: 0x0004C5B6
		private void b(Graphics A_1)
		{
			this.b(A_1, 0);
			this.b(A_1, 4);
			this.b(A_1, 2);
			this.a(A_1, 1);
			this.a(A_1, 3);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0004E3E0 File Offset: 0x0004C5E0
		private void c(Graphics A_1)
		{
			bool flag = !base.Enabled;
			Office2007ScrollBarRenderer scrollbarRenderer = Office2007SchemeInformation.GetScrollbarRenderer(JNSW.a(this.e()), this.f());
			scrollbarRenderer.DrawScrollBackground(A_1, base.ClientRectangle, this.a == ScrollBarType.Vertical);
			if (this.a == ScrollBarType.Vertical)
			{
				JNSAZ.a a = this.a[0];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 0);
				}
				a = this.a[4];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 1);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 4);
				}
				a = this.a[1];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 6);
				}
				a = this.a[3];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 7);
					return;
				}
			}
			else
			{
				JNSAZ.a a = this.a[0];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 2);
				}
				a = this.a[4];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 3);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 5);
				}
				a = this.a[1];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 8);
				}
				a = this.a[3];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.c(), a.b, a.a, base.Enabled, 9);
				}
			}
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0004E6E4 File Offset: 0x0004C8E4
		private void d(Graphics A_1)
		{
			bool flag = !base.Enabled;
			JNSAV jnsav = new JNSAV();
			if (this.a == ScrollBarType.Vertical)
			{
				JNSAZ.a a = this.a[0];
				if (a.c)
				{
					jnsav.a(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[4];
				if (a.c)
				{
					jnsav.b(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					jnsav.a(A_1, a.a, a.b, a.a);
				}
				a = this.a[1];
				if (a.c)
				{
					jnsav.d(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[3];
				if (a.c)
				{
					jnsav.c(A_1, a.a, a.b, a.a, flag);
					return;
				}
			}
			else
			{
				JNSAZ.a a = this.a[0];
				if (a.c)
				{
					jnsav.e(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[4];
				if (a.c)
				{
					jnsav.f(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					jnsav.b(A_1, a.a, a.b, a.a);
				}
				a = this.a[1];
				if (a.c)
				{
					jnsav.g(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[3];
				if (a.c)
				{
					jnsav.h(A_1, a.a, a.b, a.a, flag);
				}
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0004E944 File Offset: 0x0004CB44
		private void b(Graphics A_1, int A_2)
		{
			JNSAZ.a a = this.a[A_2];
			this.a.a();
			Pen pen = this.a.a();
			bool flag = false;
			if (!a.c)
			{
				return;
			}
			bool flag2 = a.a;
			if (flag2 && a.a == JNSAZ.ScrollAreaType.Thumb && this.a.ButtonAppearance == Appearance.PopUp)
			{
				flag2 = false;
			}
			this.a.b(A_1, a.a, a.b, flag2);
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

		// Token: 0x06000A22 RID: 2594 RVA: 0x0004EA9D File Offset: 0x0004CC9D
		private int g(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.p())
			{
				A_1 = this.p();
			}
			return A_1;
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0004EAC4 File Offset: 0x0004CCC4
		private void h(int A_1)
		{
			int newValue = this.d;
			ScrollEventArgs scrollEventArgs;
			switch (A_1)
			{
			case 0:
				newValue = this.g(this.d - this.e);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallDecrement, newValue);
				break;
			case 1:
				newValue = this.g(this.d - this.a);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeDecrement, newValue);
				break;
			case 2:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.ThumbTrack, this.d);
				break;
			case 3:
				newValue = this.g(this.d + this.a);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeIncrement, newValue);
				break;
			case 4:
				newValue = this.g(this.d + this.e);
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

		// Token: 0x06000A24 RID: 2596 RVA: 0x0004EB94 File Offset: 0x0004CD94
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.b)
			{
				this.b(e.X, e.Y);
				return;
			}
			if (e.Button == MouseButtons.Left && this.h != -1)
			{
				int num = this.c(e.X, e.Y);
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

		// Token: 0x06000A25 RID: 2597 RVA: 0x0004EC2C File Offset: 0x0004CE2C
		private void b(int A_1, int A_2)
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
						this.h(2);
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
					int num4 = this.b + (int)Math.Ceiling((double)((float)(this.c - this.b) * num3));
					if (num4 < this.b)
					{
						num4 = this.b;
					}
					if (num4 > this.p())
					{
						num4 = this.p();
					}
					if (num4 != this.d)
					{
						this.d = num4;
						this.q();
						this.h(2);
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
					int num4 = this.b + (int)Math.Ceiling((double)((float)(this.c - this.b) * num3));
					if (num4 < this.b)
					{
						num4 = this.b;
					}
					if (num4 > this.p())
					{
						num4 = this.p();
					}
					if (num4 != this.d)
					{
						this.d = num4;
						this.q();
						this.h(2);
						return;
					}
				}
				else
				{
					this.d = this.g;
					this.q();
					this.h(2);
				}
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0004EE70 File Offset: 0x0004D070
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.OnMouseLeave(new EventArgs());
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0004EE84 File Offset: 0x0004D084
		internal int c(int A_1, int A_2)
		{
			int num = 0;
			int num2 = 4;
			for (int i = num; i <= num2; i++)
			{
				JNSAZ.a a = this.a[i];
				if (a.c && a.a.Contains(A_1, A_2))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0004EED0 File Offset: 0x0004D0D0
		private void a(bool A_1, int A_2, int A_3)
		{
			if (this.a == null)
			{
				return;
			}
			if (!this.a.a())
			{
				return;
			}
			if (A_1)
			{
				this.a(this.i, false);
				this.i = -1;
				return;
			}
			int num = this.c(A_2, A_3);
			if (num != this.i)
			{
				this.a(this.i, false);
				this.i = num;
				this.a(this.i, true);
			}
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0004EF3F File Offset: 0x0004D13F
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.a(true);
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0004EF50 File Offset: 0x0004D150
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(false);
			if (this.b)
			{
				this.b = false;
				if (this.h == 2 && this.d != this.g)
				{
					this.h(5);
					this.OnValueChanged(new EventArgs());
				}
			}
			this.a(true, 0, 0);
			this.b(this.h, false);
			this.h = -1;
			this.a.Enabled = false;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0004EFCC File Offset: 0x0004D1CC
		private void a(int A_1, bool A_2)
		{
			if (A_1 == -1 || !base.Enabled)
			{
				return;
			}
			JNSAZ.a a = this.a[A_1];
			if (a.b == A_2 || !a.c)
			{
				return;
			}
			this.a[A_1].b = A_2;
			if (this.a != null && this.a.a())
			{
				base.Invalidate(a.a);
				base.Update();
			}
			this.b.Enabled = A_2;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0004F054 File Offset: 0x0004D254
		private void b(int A_1, bool A_2)
		{
			if (A_1 == -1)
			{
				return;
			}
			JNSAZ.a a = this.a[A_1];
			if (a.a == A_2)
			{
				return;
			}
			if (a.a != JNSAZ.ScrollAreaType.Thumb || !A_2)
			{
				this.a[A_1].a = A_2;
			}
			if (a.c)
			{
				base.Invalidate(this.a[A_1].a);
				base.Update();
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0004F0C8 File Offset: 0x0004D2C8
		public void a(CancelEventHandler A_1)
		{
			base.Events.AddHandler(JNSAZ.a, A_1);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0004F0DB File Offset: 0x0004D2DB
		public void b(CancelEventHandler A_1)
		{
			base.Events.RemoveHandler(JNSAZ.a, A_1);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0004F0F0 File Offset: 0x0004D2F0
		protected virtual void OnScrolling(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[JNSAZ.a] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0004F11E File Offset: 0x0004D31E
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0004F137 File Offset: 0x0004D337
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0004F150 File Offset: 0x0004D350
		protected virtual void OnScroll(ScrollEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
			this.d(e.NewValue);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0004F173 File Offset: 0x0004D373
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0004F18C File Offset: 0x0004D38C
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0004F1A5 File Offset: 0x0004D3A5
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0004F1BC File Offset: 0x0004D3BC
		internal void a(MouseEventArgs A_1, int A_2, int A_3)
		{
			A_1 = new MouseEventArgs(A_1.Button, A_1.Clicks, A_2, A_3, A_1.Delta);
			this.OnMouseDown(A_1);
			JNSW.b(this, true);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0004F1E7 File Offset: 0x0004D3E7
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.a(this.i, false);
			this.b(this.h, false);
			this.l();
		}

		// Token: 0x0400048D RID: 1165
		internal const int _Deleted;

		// Token: 0x0400048E RID: 1166
		internal const int $FD$6CE;

		// Token: 0x0400048F RID: 1167
		internal const int $FD$6CF;

		// Token: 0x04000490 RID: 1168
		internal const int $FD$6D0;

		// Token: 0x04000491 RID: 1169
		internal const int $FD$6D1;

		// Token: 0x04000492 RID: 1170
		internal const int $FD$6D2;

		// Token: 0x04000493 RID: 1171
		private Timer a;

		// Token: 0x04000494 RID: 1172
		private Timer b;

		// Token: 0x04000495 RID: 1173
		private VisualStyle a;

		// Token: 0x04000496 RID: 1174
		private JNSAZ.a[] a = new JNSAZ.a[10];

		// Token: 0x04000497 RID: 1175
		private ScrollBarType a;

		// Token: 0x04000498 RID: 1176
		private bool a;

		// Token: 0x04000499 RID: 1177
		private Office2007ColorScheme a;

		// Token: 0x0400049A RID: 1178
		private Color a;

		// Token: 0x0400049B RID: 1179
		private int a = 1;

		// Token: 0x0400049C RID: 1180
		private int b;

		// Token: 0x0400049D RID: 1181
		private int c = int.MaxValue;

		// Token: 0x0400049E RID: 1182
		private int d;

		// Token: 0x0400049F RID: 1183
		private int e = 1;

		// Token: 0x040004A0 RID: 1184
		private bool b;

		// Token: 0x040004A1 RID: 1185
		private int f;

		// Token: 0x040004A2 RID: 1186
		private int g;

		// Token: 0x040004A3 RID: 1187
		private int h = -1;

		// Token: 0x040004A4 RID: 1188
		private int i = -1;

		// Token: 0x040004A5 RID: 1189
		private static readonly object a = new object();

		// Token: 0x040004A6 RID: 1190
		private ScrollEventHandler a;

		// Token: 0x040004A7 RID: 1191
		private EventHandler a;

		// Token: 0x040004A8 RID: 1192
		internal ScrollBarStyle a;

		// Token: 0x020000E8 RID: 232
		private enum ScrollAreaType
		{
			// Token: 0x0400074F RID: 1871
			NotSet,
			// Token: 0x04000750 RID: 1872
			Arrow,
			// Token: 0x04000751 RID: 1873
			Thumb,
			// Token: 0x04000752 RID: 1874
			Page
		}

		// Token: 0x020000E9 RID: 233
		private struct a
		{
			// Token: 0x06000F15 RID: 3861 RVA: 0x0006FF0E File Offset: 0x0006E10E
			internal a(JNSAZ.ScrollAreaType type)
			{
				this.a = false;
				this.b = false;
				this.a = Rectangle.Empty;
				this.a = type;
				this.c = true;
			}

			// Token: 0x04000753 RID: 1875
			internal bool a;

			// Token: 0x04000754 RID: 1876
			internal bool b;

			// Token: 0x04000755 RID: 1877
			internal Rectangle a;

			// Token: 0x04000756 RID: 1878
			internal bool c;

			// Token: 0x04000757 RID: 1879
			internal JNSAZ.ScrollAreaType a;
		}
	}
}
