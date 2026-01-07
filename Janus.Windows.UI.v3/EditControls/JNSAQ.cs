using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000120 RID: 288
	internal class JNSAQ : Control
	{
		// Token: 0x06001C32 RID: 7218 RVA: 0x000B3148 File Offset: 0x000B1348
		private void a()
		{
			this.a = new Timer();
			this.a.Tick += this.a;
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.b = new Timer();
			this.b.Enabled = false;
			this.b.Interval = 50;
			this.b.Tick += this.b;
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x000B31D2 File Offset: 0x000B13D2
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x000B31DA File Offset: 0x000B13DA
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x000B31F2 File Offset: 0x000B13F2
		internal Janus.Windows.UI.VisualStyle c()
		{
			return this.a;
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x000B31FA File Offset: 0x000B13FA
		internal void a(Janus.Windows.UI.VisualStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x000B3212 File Offset: 0x000B1412
		internal Janus.Windows.UI.Office2007ColorScheme d()
		{
			return this.a;
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000B321A File Offset: 0x000B141A
		internal void a(Janus.Windows.UI.Office2007ColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000B3232 File Offset: 0x000B1432
		internal Color e()
		{
			return this.a;
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x000B323A File Offset: 0x000B143A
		internal void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x000B3258 File Offset: 0x000B1458
		internal JNSAQ(ScrollBarType type)
		{
			this.a = type;
			this.a();
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x000B32B3 File Offset: 0x000B14B3
		protected override void OnPaint(PaintEventArgs pe)
		{
			if (this.a == null)
			{
				pe.Graphics.FillRectangle(SystemBrushes.Control, base.ClientRectangle);
				return;
			}
			this.a(pe.Graphics);
			this.a.a();
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x000B32EB File Offset: 0x000B14EB
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x000B32F4 File Offset: 0x000B14F4
		public ScrollBarType f()
		{
			return this.a;
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x000B32FC File Offset: 0x000B14FC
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

		// Token: 0x06001C40 RID: 7232 RVA: 0x000B3334 File Offset: 0x000B1534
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
					this.c = true;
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

		// Token: 0x06001C41 RID: 7233 RVA: 0x000B3430 File Offset: 0x000B1630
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

		// Token: 0x06001C42 RID: 7234 RVA: 0x000B34CC File Offset: 0x000B16CC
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

		// Token: 0x06001C43 RID: 7235 RVA: 0x000B3524 File Offset: 0x000B1724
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

		// Token: 0x06001C44 RID: 7236 RVA: 0x000B3578 File Offset: 0x000B1778
		public int g()
		{
			return this.a;
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x000B3580 File Offset: 0x000B1780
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

		// Token: 0x06001C46 RID: 7238 RVA: 0x000B359F File Offset: 0x000B179F
		public int h()
		{
			return this.b;
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x000B35A7 File Offset: 0x000B17A7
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

		// Token: 0x06001C48 RID: 7240 RVA: 0x000B35D9 File Offset: 0x000B17D9
		public int i()
		{
			return this.c;
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x000B35E1 File Offset: 0x000B17E1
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

		// Token: 0x06001C4A RID: 7242 RVA: 0x000B3613 File Offset: 0x000B1813
		public int j()
		{
			return this.d;
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x000B361C File Offset: 0x000B181C
		public void d(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.p())
			{
				A_1 = this.p();
			}
			if (A_1 != this.d)
			{
				this.d = A_1;
				this.OnValueChanged(new EventArgs());
				this.q();
			}
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x000B366C File Offset: 0x000B186C
		public int k()
		{
			return this.e;
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x000B3674 File Offset: 0x000B1874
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

		// Token: 0x06001C4E RID: 7246 RVA: 0x000B3690 File Offset: 0x000B1890
		private void l()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.a == ScrollBarType.Vertical)
			{
				int width = SystemInformation.VerticalScrollBarWidth;
				int height = clientRectangle.Height;
				int verticalScrollBarArrowHeight = SystemInformation.VerticalScrollBarArrowHeight;
				JNSAQ.a a = new JNSAQ.a(JNSAQ.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, width, verticalScrollBarArrowHeight);
				this.a[0] = a;
				a = new JNSAQ.a(JNSAQ.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Bottom - verticalScrollBarArrowHeight, width, verticalScrollBarArrowHeight);
				this.a[4] = a;
				this.m();
			}
			else
			{
				int width = clientRectangle.Width;
				int height = SystemInformation.HorizontalScrollBarHeight;
				int horizontalScrollBarArrowWidth = SystemInformation.HorizontalScrollBarArrowWidth;
				JNSAQ.a a = new JNSAQ.a(JNSAQ.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[0] = a;
				a = new JNSAQ.a(JNSAQ.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Right - horizontalScrollBarArrowWidth, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[4] = a;
				this.n();
			}
			base.Invalidate();
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x000B37D8 File Offset: 0x000B19D8
		private void m()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(clientRectangle.Left, this.a[0].a.Bottom, clientRectangle.Width, this.a[4].a.Top - this.a[0].a.Bottom);
			JNSAQ.a a = new JNSAQ.a(JNSAQ.ScrollAreaType.Thumb);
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
				if (this.a.ButtonAppearance == ButtonAppearance.PopUp)
				{
					a.b = true;
				}
				else if (this.a.a(this.r() && JNSG.a(false)))
				{
					a.a = true;
				}
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSAQ.a(JNSAQ.ScrollAreaType.Page);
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
				a = new JNSAQ.a(JNSAQ.ScrollAreaType.Page);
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
			a = new JNSAQ.a(JNSAQ.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSAQ.a(JNSAQ.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x000B3B50 File Offset: 0x000B1D50
		private void n()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(this.a[0].a.Right, clientRectangle.Top, this.a[4].a.Left - this.a[0].a.Right, clientRectangle.Height);
			JNSAQ.a a = new JNSAQ.a(JNSAQ.ScrollAreaType.Thumb);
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
				if (this.a.b())
				{
					a.a = true;
				}
				else if (this.a.ButtonAppearance == ButtonAppearance.PopUp)
				{
					a.b = true;
				}
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSAQ.a(JNSAQ.ScrollAreaType.Page);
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
				a = new JNSAQ.a(JNSAQ.ScrollAreaType.Page);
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
			a = new JNSAQ.a(JNSAQ.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSAQ.a(JNSAQ.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x000B3EC3 File Offset: 0x000B20C3
		private int o()
		{
			return this.c - this.b + 1;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x000B3ED4 File Offset: 0x000B20D4
		private int p()
		{
			return this.c - this.a + 1;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000B3EE8 File Offset: 0x000B20E8
		internal void q()
		{
			try
			{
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
			catch
			{
			}
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x000B3F30 File Offset: 0x000B2130
		private void a(Graphics A_1, int A_2)
		{
			JNSAQ.a a = this.a[A_2];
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

		// Token: 0x06001C55 RID: 7253 RVA: 0x000B3F9B File Offset: 0x000B219B
		internal bool r()
		{
			return this.b;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x000B3FA3 File Offset: 0x000B21A3
		internal void b(bool A_1)
		{
			if (A_1 != this.b)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x000B3FBB File Offset: 0x000B21BB
		private void a(Graphics A_1)
		{
			if (this.c() == Janus.Windows.UI.VisualStyle.Office2007)
			{
				this.c(A_1);
				return;
			}
			if (this.r() && JNSG.a(false))
			{
				this.d(A_1);
				return;
			}
			this.b(A_1);
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x000B3FED File Offset: 0x000B21ED
		private void b(Graphics A_1)
		{
			this.b(A_1, 0);
			this.b(A_1, 4);
			this.b(A_1, 2);
			this.a(A_1, 1);
			this.a(A_1, 3);
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x000B4018 File Offset: 0x000B2218
		private void c(Graphics A_1)
		{
			bool flag = !base.Enabled;
			Office2007ScrollBarRenderer scrollbarRenderer = Office2007SchemeInformation.GetScrollbarRenderer(JNSBD.a(this.d()), this.e());
			scrollbarRenderer.DrawScrollBackground(A_1, base.ClientRectangle, this.a == ScrollBarType.Vertical);
			if (this.a == ScrollBarType.Vertical)
			{
				JNSAQ.a a = this.a[0];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 0);
				}
				a = this.a[4];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 1);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 4);
				}
				a = this.a[1];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 6);
				}
				a = this.a[3];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 7);
					return;
				}
			}
			else
			{
				JNSAQ.a a = this.a[0];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 2);
				}
				a = this.a[4];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 3);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 5);
				}
				a = this.a[1];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 8);
				}
				a = this.a[3];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.b(), a.b, a.a, base.Enabled, 9);
				}
			}
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x000B431C File Offset: 0x000B251C
		private void d(Graphics A_1)
		{
			JNSAX jnsax = new JNSAX();
			if (this.a == ScrollBarType.Vertical)
			{
				JNSAQ.a a = this.a[0];
				if (a.c)
				{
					jnsax.h(A_1, a.a, a.b, a.a, base.Enabled);
				}
				a = this.a[4];
				if (a.c)
				{
					jnsax.d(A_1, a.a, a.b, a.a, base.Enabled);
				}
				a = this.a[2];
				if (a.c && base.Enabled)
				{
					jnsax.b(A_1, a.a, a.b, a.a);
				}
				a = this.a[1];
				if (a.c)
				{
					jnsax.j(A_1, a.a, a.b, a.a, base.Enabled);
				}
				a = this.a[3];
				if (a.c)
				{
					jnsax.i(A_1, a.a, a.b, a.a, base.Enabled);
					return;
				}
			}
			else
			{
				JNSAQ.a a = this.a[0];
				if (a.c)
				{
					jnsax.g(A_1, a.a, a.b, a.a, base.Enabled);
				}
				a = this.a[4];
				if (a.c)
				{
					jnsax.e(A_1, a.a, a.b, a.a, base.Enabled);
				}
				a = this.a[2];
				if (a.c && base.Enabled)
				{
					jnsax.a(A_1, a.a, a.b, a.a);
				}
				a = this.a[1];
				if (a.c)
				{
					jnsax.b(A_1, a.a, a.b, a.a, base.Enabled);
				}
				a = this.a[3];
				if (a.c)
				{
					jnsax.c(A_1, a.a, a.b, a.a, base.Enabled);
				}
			}
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000B45A4 File Offset: 0x000B27A4
		private void b(Graphics A_1, int A_2)
		{
			JNSAQ.a a = this.a[A_2];
			this.a.a();
			Pen pen = this.a.a();
			bool flag = false;
			if (!a.c)
			{
				return;
			}
			bool flag2 = a.a;
			if (flag2 && a.a == JNSAQ.ScrollAreaType.Thumb && this.a.ButtonAppearance == ButtonAppearance.PopUp)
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

		// Token: 0x06001C5C RID: 7260 RVA: 0x000B46FD File Offset: 0x000B28FD
		private int f(int A_1)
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

		// Token: 0x06001C5D RID: 7261 RVA: 0x000B4724 File Offset: 0x000B2924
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

		// Token: 0x06001C5E RID: 7262 RVA: 0x000B47F4 File Offset: 0x000B29F4
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.c)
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

		// Token: 0x06001C5F RID: 7263 RVA: 0x000B488C File Offset: 0x000B2A8C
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
					if (num4 > this.p())
					{
						num4 = this.p();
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
					if (num4 > this.p())
					{
						num4 = this.p();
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

		// Token: 0x06001C60 RID: 7264 RVA: 0x000B4AC6 File Offset: 0x000B2CC6
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.OnMouseLeave(new EventArgs());
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000B4ADC File Offset: 0x000B2CDC
		private int b(int A_1, int A_2)
		{
			int num = 0;
			int num2 = 4;
			for (int i = num; i <= num2; i++)
			{
				JNSAQ.a a = this.a[i];
				if (a.c && a.a.Contains(A_1, A_2))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000B4B28 File Offset: 0x000B2D28
		private void a(bool A_1, int A_2, int A_3)
		{
			if (!this.a.a(this.r() && JNSG.a(false)))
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

		// Token: 0x06001C63 RID: 7267 RVA: 0x000B4B9F File Offset: 0x000B2D9F
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.a(true);
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000B4BB0 File Offset: 0x000B2DB0
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(false);
			if (this.c)
			{
				this.c = false;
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

		// Token: 0x06001C65 RID: 7269 RVA: 0x000B4C2C File Offset: 0x000B2E2C
		private void a(int A_1, bool A_2)
		{
			if (A_1 == -1 || !base.Enabled)
			{
				return;
			}
			JNSAQ.a a = this.a[A_1];
			if (a.b == A_2 || !a.c)
			{
				return;
			}
			this.a[A_1].b = A_2;
			if (this.a != null && this.a.a(this.r() && JNSG.a(false)))
			{
				base.Invalidate(a.a);
				base.Update();
			}
			this.b.Enabled = A_2;
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x000B4CC4 File Offset: 0x000B2EC4
		private void b(int A_1, bool A_2)
		{
			if (A_1 == -1)
			{
				return;
			}
			JNSAQ.a a = this.a[A_1];
			if (a.a == A_2)
			{
				return;
			}
			if (a.a != JNSAQ.ScrollAreaType.Thumb || !A_2)
			{
				this.a[A_1].a = A_2;
			}
			if (a.c)
			{
				base.Invalidate(this.a[A_1].a);
				base.Update();
			}
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x000B4D38 File Offset: 0x000B2F38
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x000B4D51 File Offset: 0x000B2F51
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x000B4D6A File Offset: 0x000B2F6A
		protected virtual void OnScroll(ScrollEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
			this.d(e.NewValue);
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x000B4D8D File Offset: 0x000B2F8D
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x000B4DA6 File Offset: 0x000B2FA6
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x000B4DBF File Offset: 0x000B2FBF
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x000B4DD6 File Offset: 0x000B2FD6
		internal void a(MouseEventArgs A_1, int A_2, int A_3)
		{
			A_1 = new MouseEventArgs(A_1.Button, A_1.Clicks, A_2, A_3, A_1.Delta);
			this.OnMouseDown(A_1);
			JNSBD.a(this, true);
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000B4E01 File Offset: 0x000B3001
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.a(this.i, false);
			this.b(this.h, false);
			this.l();
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000B4E2A File Offset: 0x000B302A
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
		}

		// Token: 0x04000B9D RID: 2973
		internal const int _Deleted;

		// Token: 0x04000B9E RID: 2974
		internal const int $FD$37D;

		// Token: 0x04000B9F RID: 2975
		internal const int $FD$37E;

		// Token: 0x04000BA0 RID: 2976
		internal const int $FD$37F;

		// Token: 0x04000BA1 RID: 2977
		internal const int $FD$380;

		// Token: 0x04000BA2 RID: 2978
		internal const int $FD$381;

		// Token: 0x04000BA3 RID: 2979
		private Timer a;

		// Token: 0x04000BA4 RID: 2980
		private Timer b;

		// Token: 0x04000BA5 RID: 2981
		private Janus.Windows.UI.VisualStyle a;

		// Token: 0x04000BA6 RID: 2982
		private Janus.Windows.UI.Office2007ColorScheme a;

		// Token: 0x04000BA7 RID: 2983
		private Color a;

		// Token: 0x04000BA8 RID: 2984
		private bool a;

		// Token: 0x04000BA9 RID: 2985
		private JNSAQ.a[] a = new JNSAQ.a[10];

		// Token: 0x04000BAA RID: 2986
		private ScrollBarType a;

		// Token: 0x04000BAB RID: 2987
		private int a = 1;

		// Token: 0x04000BAC RID: 2988
		private int b;

		// Token: 0x04000BAD RID: 2989
		private int c = int.MaxValue;

		// Token: 0x04000BAE RID: 2990
		private int d;

		// Token: 0x04000BAF RID: 2991
		private int e = 1;

		// Token: 0x04000BB0 RID: 2992
		private bool b = true;

		// Token: 0x04000BB1 RID: 2993
		private bool c;

		// Token: 0x04000BB2 RID: 2994
		private int f;

		// Token: 0x04000BB3 RID: 2995
		private int g;

		// Token: 0x04000BB4 RID: 2996
		private int h = -1;

		// Token: 0x04000BB5 RID: 2997
		private int i = -1;

		// Token: 0x04000BB6 RID: 2998
		private ScrollEventHandler a;

		// Token: 0x04000BB7 RID: 2999
		private EventHandler a;

		// Token: 0x04000BB8 RID: 3000
		internal UIControlAppearance a;

		// Token: 0x02000121 RID: 289
		private enum ScrollAreaType
		{
			// Token: 0x04000BBA RID: 3002
			NotSet,
			// Token: 0x04000BBB RID: 3003
			Arrow,
			// Token: 0x04000BBC RID: 3004
			Thumb,
			// Token: 0x04000BBD RID: 3005
			Page
		}

		// Token: 0x02000122 RID: 290
		private struct a
		{
			// Token: 0x06001C70 RID: 7280 RVA: 0x000B4E33 File Offset: 0x000B3033
			internal a(JNSAQ.ScrollAreaType type)
			{
				this.a = false;
				this.b = false;
				this.a = Rectangle.Empty;
				this.a = type;
				this.c = true;
			}

			// Token: 0x04000BBE RID: 3006
			internal bool a;

			// Token: 0x04000BBF RID: 3007
			internal bool b;

			// Token: 0x04000BC0 RID: 3008
			internal Rectangle a;

			// Token: 0x04000BC1 RID: 3009
			internal bool c;

			// Token: 0x04000BC2 RID: 3010
			internal JNSAQ.ScrollAreaType a;
		}
	}
}
