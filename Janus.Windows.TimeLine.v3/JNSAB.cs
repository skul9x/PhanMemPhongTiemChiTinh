using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000061 RID: 97
	internal class JNSAB : Control
	{
		// Token: 0x060008C0 RID: 2240 RVA: 0x00032628 File Offset: 0x00030828
		private void a()
		{
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSAB));
			this.a = new Timer(this.a);
			this.b = new Timer(this.a);
			this.a = new ImageList(this.a);
			this.a.Tick += this.a;
			this.b.Interval = 50;
			this.b.Tick += this.b;
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(15, 15);
			this.a.ImageStream = (ImageListStreamer)resourceManager.GetObject(global::a.a("ᓒᓖᓐᒼᓌᓛᓘᓕᓕᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Magenta;
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00032730 File Offset: 0x00030930
		internal JNSAB(ScrollBarType type)
		{
			this.a = type;
			this.a();
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00032792 File Offset: 0x00030992
		internal VisualStyle b()
		{
			return this.a;
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0003279A File Offset: 0x0003099A
		internal void a(VisualStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x000327B2 File Offset: 0x000309B2
		internal Office2007ColorScheme c()
		{
			return this.a;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x000327BA File Offset: 0x000309BA
		internal void a(Office2007ColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x000327D2 File Offset: 0x000309D2
		internal Color d()
		{
			return this.a;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x000327DA File Offset: 0x000309DA
		internal void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x000327F7 File Offset: 0x000309F7
		protected override void OnPaint(PaintEventArgs pe)
		{
			if (this.a == null)
			{
				pe.Graphics.FillRectangle(SystemBrushes.Control, base.ClientRectangle);
				return;
			}
			this.a(pe.Graphics);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00032824 File Offset: 0x00030A24
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00032826 File Offset: 0x00030A26
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0003282F File Offset: 0x00030A2F
		public ScrollBarType e()
		{
			return this.a;
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00032837 File Offset: 0x00030A37
		public void a(ScrollBarType A_1)
		{
			if (!Enum.IsDefined(typeof(ScrollBarType), A_1))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.m();
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0003286C File Offset: 0x00030A6C
		public bool f()
		{
			return this.b;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00032874 File Offset: 0x00030A74
		public void a(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0003288C File Offset: 0x00030A8C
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
					this.c = true;
					this.OnScroll(new ScrollEventArgs(ScrollEventType.ThumbTrack, this.e));
					this.h = this.e;
					if (this.a == ScrollBarType.Vertical)
					{
						this.g = e.Y - this.a[2].a.Top;
						return;
					}
					this.g = e.X - this.a[2].a.Left;
					return;
				}
				else
				{
					this.i(this.i);
					this.a.Interval = 500;
					this.a.Enabled = true;
				}
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00032988 File Offset: 0x00030B88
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
						this.i(this.i);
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

		// Token: 0x060008D1 RID: 2257 RVA: 0x00032A24 File Offset: 0x00030C24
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

		// Token: 0x060008D2 RID: 2258 RVA: 0x00032A7C File Offset: 0x00030C7C
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.a == ScrollBarType.Vertical)
			{
				if (base.Width != SystemInformation.VerticalScrollBarWidth && base.Visible)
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
			this.m();
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00032AD8 File Offset: 0x00030CD8
		public int g()
		{
			return this.a;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00032AE0 File Offset: 0x00030CE0
		public void a(int A_1)
		{
			A_1 *= this.c;
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.m();
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00032B09 File Offset: 0x00030D09
		public int h()
		{
			return this.b;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00032B11 File Offset: 0x00030D11
		public void b(int A_1)
		{
			A_1 *= this.c;
			if (A_1 != this.b)
			{
				this.b = A_1;
				if (this.e < this.b)
				{
					this.e(this.b);
				}
				this.m();
			}
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00032B4D File Offset: 0x00030D4D
		public int i()
		{
			return this.c;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00032B55 File Offset: 0x00030D55
		public void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00032B5E File Offset: 0x00030D5E
		public int j()
		{
			return this.d;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00032B66 File Offset: 0x00030D66
		public void d(int A_1)
		{
			A_1 *= this.c;
			if (A_1 != this.d)
			{
				this.d = A_1;
				if (this.e > this.q())
				{
					this.e(this.q());
				}
				this.m();
			}
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00032BA2 File Offset: 0x00030DA2
		public int k()
		{
			return this.e;
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00032BAC File Offset: 0x00030DAC
		public void e(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.q())
			{
				A_1 = this.q();
			}
			if (A_1 != this.e)
			{
				this.e = A_1;
				this.OnValueChanged(new EventArgs());
				this.r();
			}
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00032BFC File Offset: 0x00030DFC
		internal void f(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.q())
			{
				A_1 = this.q();
			}
			if (this.e != A_1)
			{
				this.e = A_1;
				this.r();
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00032C36 File Offset: 0x00030E36
		public int l()
		{
			return this.f;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00032C3E File Offset: 0x00030E3E
		public void g(int A_1)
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

		// Token: 0x060008E0 RID: 2272 RVA: 0x00032C58 File Offset: 0x00030E58
		private void m()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.a == ScrollBarType.Vertical)
			{
				int width = SystemInformation.VerticalScrollBarWidth;
				int height = clientRectangle.Height;
				int verticalScrollBarArrowHeight = SystemInformation.VerticalScrollBarArrowHeight;
				JNSAB.a a = new JNSAB.a(JNSAB.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, width, verticalScrollBarArrowHeight);
				this.a[0] = a;
				a = new JNSAB.a(JNSAB.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Bottom - verticalScrollBarArrowHeight, width, verticalScrollBarArrowHeight);
				this.a[4] = a;
				this.n();
			}
			else
			{
				int width = clientRectangle.Width;
				int height = SystemInformation.HorizontalScrollBarHeight;
				int horizontalScrollBarArrowWidth = SystemInformation.HorizontalScrollBarArrowWidth;
				int left = clientRectangle.Left;
				int x = clientRectangle.Right - horizontalScrollBarArrowWidth;
				JNSAB.a a = new JNSAB.a(JNSAB.ScrollAreaType.MoveFirst);
				a.a = Rectangle.Empty;
				this.a[6] = a;
				a = new JNSAB.a(JNSAB.ScrollAreaType.MoveLast);
				a.a = Rectangle.Empty;
				this.a[7] = a;
				a = new JNSAB.a(JNSAB.ScrollAreaType.Arrow);
				a.a = new Rectangle(left, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[0] = a;
				a = new JNSAB.a(JNSAB.ScrollAreaType.Arrow);
				a.a = new Rectangle(x, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[4] = a;
				this.o();
			}
			base.Invalidate();
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00032DF4 File Offset: 0x00030FF4
		private void n()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(clientRectangle.Left, this.a[0].a.Bottom, clientRectangle.Width, this.a[4].a.Top - this.a[0].a.Bottom);
			JNSAB.a a = new JNSAB.a(JNSAB.ScrollAreaType.Thumb);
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
					float num = (float)this.a / (float)this.p();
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
				if (this.p() <= 0 || this.d <= this.b)
				{
					num2 = rectangle.Height;
				}
				float num3;
				if (this.p() - this.a > 0)
				{
					num3 = (float)(this.e - this.b) / (float)(this.p() - this.a);
					num3 *= (float)(rectangle.Height - num2);
				}
				else
				{
					num2 = rectangle.Height;
					num3 = 0f;
				}
				int num4 = rectangle.Top;
				if (this.e > this.b)
				{
					num4 += (int)num3;
				}
				if (num4 < rectangle.Top)
				{
					num4 = rectangle.Top;
				}
				if (this.e == this.q() || num4 + num2 > rectangle.Bottom)
				{
					num4 = rectangle.Bottom - num2;
				}
				empty = new Rectangle(clientRectangle.Left, num4, clientRectangle.Width, num2);
			}
			a.a = empty;
			if (this.i == 2)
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
				a = new JNSAB.a(JNSAB.ScrollAreaType.Page);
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
				a = new JNSAB.a(JNSAB.ScrollAreaType.Page);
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
			a = new JNSAB.a(JNSAB.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSAB.a(JNSAB.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00033158 File Offset: 0x00031358
		private void o()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(this.a[0].a.Right, clientRectangle.Top, this.a[4].a.Left - this.a[0].a.Right, clientRectangle.Height);
			JNSAB.a a = new JNSAB.a(JNSAB.ScrollAreaType.Thumb);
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
					float num = (float)this.a / (float)this.p();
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
				if (this.p() <= 0 || this.d <= this.b)
				{
					num2 = rectangle.Width;
				}
				float num3;
				if (this.p() - this.a > 0)
				{
					num3 = (float)(this.e - this.b) / (float)(this.p() - this.a);
					num3 *= (float)(rectangle.Width - num2);
				}
				else
				{
					num2 = rectangle.Width;
					num3 = 0f;
				}
				int num4 = rectangle.Left;
				if (this.e > this.b)
				{
					num4 += (int)num3;
				}
				if (num4 < rectangle.Left)
				{
					num4 = rectangle.Left;
				}
				if (this.e == this.q() || num4 + num2 > rectangle.Right)
				{
					num4 = rectangle.Right - num2;
				}
				empty = new Rectangle(num4, base.ClientRectangle.Top, num2, base.ClientRectangle.Height);
			}
			a.a = empty;
			if (this.i == 2)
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
				a = new JNSAB.a(JNSAB.ScrollAreaType.Page);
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
				a = new JNSAB.a(JNSAB.ScrollAreaType.Page);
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
			a = new JNSAB.a(JNSAB.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSAB.a(JNSAB.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x000334CB File Offset: 0x000316CB
		private int p()
		{
			return this.d - this.b + 1;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x000334DC File Offset: 0x000316DC
		internal int q()
		{
			int num = this.d - this.a + 1;
			if (num < 0)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00033500 File Offset: 0x00031700
		internal void r()
		{
			if (!base.Visible)
			{
				return;
			}
			if (this.a == ScrollBarType.Horizontal)
			{
				this.o();
			}
			else
			{
				this.n();
			}
			base.Invalidate();
			base.Update();
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00033530 File Offset: 0x00031730
		private void a(Graphics A_1, int A_2)
		{
			JNSAB.a a = this.a[A_2];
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

		// Token: 0x060008E7 RID: 2279 RVA: 0x0003359B File Offset: 0x0003179B
		private void a(Graphics A_1)
		{
			if (this.b() == VisualStyle.Office2007)
			{
				this.b(A_1);
				return;
			}
			if (this.a.c() && JNSX.a(false))
			{
				this.d(A_1);
				return;
			}
			this.c(A_1);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x000335D4 File Offset: 0x000317D4
		private void b(Graphics A_1)
		{
			bool flag = !base.Enabled;
			Office2007ScrollBarRenderer scrollbarRenderer = Office2007SchemeInformation.GetScrollbarRenderer(JNSAP.a(this.c()), this.d());
			scrollbarRenderer.DrawScrollBackground(A_1, base.ClientRectangle, this.a == ScrollBarType.Vertical);
			if (this.a == ScrollBarType.Vertical)
			{
				JNSAB.a a = this.a[0];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 0);
				}
				a = this.a[4];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 1);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 4);
				}
				a = this.a[1];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 6);
				}
				a = this.a[3];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 7);
					return;
				}
			}
			else
			{
				JNSAB.a a = this.a[0];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 2);
				}
				a = this.a[4];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 3);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 5);
				}
				a = this.a[1];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 8);
				}
				a = this.a[3];
				if (a.c)
				{
					scrollbarRenderer.DrawScrollButton(A_1, a.a, this.f(), a.b, a.a, base.Enabled, 9);
				}
			}
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x000338D6 File Offset: 0x00031AD6
		private void c(Graphics A_1)
		{
			this.b(A_1, 0);
			this.b(A_1, 4);
			this.b(A_1, 2);
			this.a(A_1, 1);
			this.a(A_1, 3);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00033900 File Offset: 0x00031B00
		private bool d(Graphics A_1)
		{
			bool flag = !base.Enabled;
			JNSX jnsx = new JNSX();
			if (this.a == ScrollBarType.Vertical)
			{
				JNSAB.a a = this.a[0];
				if (a.c)
				{
					jnsx.a(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[4];
				if (a.c)
				{
					jnsx.b(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					jnsx.a(A_1, a.a, a.b, a.a);
				}
				a = this.a[1];
				if (a.c)
				{
					jnsx.d(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[3];
				if (a.c)
				{
					jnsx.c(A_1, a.a, a.b, a.a, flag);
				}
			}
			else
			{
				JNSAB.a a = this.a[0];
				if (a.c)
				{
					jnsx.e(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[4];
				if (a.c)
				{
					jnsx.f(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[2];
				if (a.c && !flag)
				{
					jnsx.b(A_1, a.a, a.b, a.a);
				}
				a = this.a[1];
				if (a.c)
				{
					jnsx.g(A_1, a.a, a.b, a.a, flag);
				}
				a = this.a[3];
				if (a.c)
				{
					jnsx.h(A_1, a.a, a.b, a.a, flag);
				}
			}
			return true;
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00033B68 File Offset: 0x00031D68
		private void b(Graphics A_1, int A_2)
		{
			JNSAB.a a = this.a[A_2];
			this.a.a();
			Pen pen = this.a.a();
			bool flag = false;
			bool flag2 = a.a;
			if (flag2 && a.a == JNSAB.ScrollAreaType.Thumb && this.a.ButtonAppearance == Appearance.PopUp)
			{
				flag2 = false;
			}
			this.a.a(A_1, a.a, a.b, flag2);
			if (A_2 != 0)
			{
				switch (A_2)
				{
				case 4:
					if (this.a == ScrollBarType.Vertical)
					{
						this.a.b(A_1, a.a, 1, a.a, a.b, base.Enabled);
					}
					else
					{
						this.a.c(A_1, a.a, 1, a.a, a.b, base.Enabled);
					}
					break;
				case 6:
					this.a.a(A_1, a.a, -1, a.a, a.b, base.Enabled);
					break;
				case 7:
					this.a.a(A_1, a.a, 1, a.a, a.b, base.Enabled);
					break;
				}
			}
			else if (this.a == ScrollBarType.Vertical)
			{
				this.a.b(A_1, a.a, -1, a.a, a.b, base.Enabled);
			}
			else
			{
				this.a.c(A_1, a.a, -1, a.a, a.b, base.Enabled);
			}
			if (flag)
			{
				pen.Dispose();
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00033D23 File Offset: 0x00031F23
		private int h(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.q())
			{
				A_1 = this.q();
			}
			return A_1;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00033D48 File Offset: 0x00031F48
		private void i(int A_1)
		{
			int newValue = this.e;
			ScrollEventArgs scrollEventArgs;
			switch (A_1)
			{
			case 0:
				newValue = this.h(this.e - this.f);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallDecrement, newValue);
				break;
			case 1:
				newValue = this.h(this.e - this.a);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeDecrement, newValue);
				break;
			case 2:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.ThumbTrack, this.e);
				break;
			case 3:
				newValue = this.h(this.e + this.a);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeIncrement, newValue);
				break;
			case 4:
				newValue = this.h(this.e + this.f);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallIncrement, newValue);
				break;
			case 5:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.EndScroll, this.e);
				break;
			case 6:
				this.OnScrollFindPrevious(EventArgs.Empty);
				return;
			case 7:
				this.OnScrollFindNext(EventArgs.Empty);
				return;
			default:
				return;
			}
			this.OnScroll(scrollEventArgs);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00033E40 File Offset: 0x00032040
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.c)
			{
				this.a(e.X, e.Y);
				return;
			}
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

		// Token: 0x060008EF RID: 2287 RVA: 0x00033ED8 File Offset: 0x000320D8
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
						this.r();
						this.i(2);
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
					int num4 = this.b + (int)Math.Ceiling((double)((float)(this.d - this.b) * num3));
					if (num4 < this.b)
					{
						num4 = this.b;
					}
					if (num4 > this.q())
					{
						num4 = this.q();
					}
					if (num4 != this.e)
					{
						this.e = num4;
						this.r();
						this.i(2);
						return;
					}
				}
				else if (Rectangle.Inflate(base.ClientRectangle, SystemInformation.HorizontalScrollBarArrowWidth * 2, base.ClientRectangle.Height * 8).Contains(A_1, A_2))
				{
					int num = this.a[4].a.Left - this.a[0].a.Right;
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
					int num4 = this.b + (int)Math.Ceiling((double)((float)(this.d - this.b) * num3));
					if (num4 < this.b)
					{
						num4 = this.b;
					}
					if (num4 > this.q())
					{
						num4 = this.q();
					}
					if (num4 != this.e)
					{
						this.e = num4;
						this.r();
						this.i(2);
						return;
					}
				}
				else
				{
					this.e = this.h;
					this.r();
					this.i(2);
				}
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0003411C File Offset: 0x0003231C
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.OnMouseLeave(new EventArgs());
			this.s();
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00034138 File Offset: 0x00032338
		internal void s()
		{
			if (this.d && this.a)
			{
				if (this.e < this.b + this.a)
				{
					this.e = this.b + this.a;
					this.OnUpdatePosition(EventArgs.Empty);
					this.r();
				}
				if (this.e > this.q() - this.a)
				{
					this.e = this.q() - this.a;
					this.OnUpdatePosition(EventArgs.Empty);
					this.r();
				}
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x000341C8 File Offset: 0x000323C8
		private int b(int A_1, int A_2)
		{
			int num = 0;
			int num2 = 4;
			for (int i = num; i <= num2; i++)
			{
				JNSAB.a a = this.a[i];
				if (a.c && a.a.Contains(A_1, A_2))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00034214 File Offset: 0x00032414
		private void a(bool A_1, int A_2, int A_3)
		{
			if (!this.a.a())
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

		// Token: 0x060008F4 RID: 2292 RVA: 0x0003427A File Offset: 0x0003247A
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.a(true);
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0003428C File Offset: 0x0003248C
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(false);
			if (this.c)
			{
				this.c = false;
				if (this.i == 2 && this.e != this.h)
				{
					this.i(5);
					this.OnValueChanged(new EventArgs());
				}
			}
			this.a(true, 0, 0);
			this.b(this.i, false);
			this.i = -1;
			this.a.Enabled = false;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00034308 File Offset: 0x00032508
		private void a(int A_1, bool A_2)
		{
			if (A_1 == -1 || !base.Enabled)
			{
				return;
			}
			JNSAB.a a = this.a[A_1];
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

		// Token: 0x060008F7 RID: 2295 RVA: 0x00034390 File Offset: 0x00032590
		private void b(int A_1, bool A_2)
		{
			if (A_1 == -1)
			{
				return;
			}
			JNSAB.a a = this.a[A_1];
			if (a.a == A_2)
			{
				return;
			}
			if (a.a != JNSAB.ScrollAreaType.Thumb || !A_2)
			{
				this.a[A_1].a = A_2;
			}
			if (a.c)
			{
				base.Invalidate(this.a[A_1].a);
				base.Update();
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00034404 File Offset: 0x00032604
		internal void a(EventHandler A_1)
		{
			base.Events.AddHandler(JNSAB.a, A_1);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00034417 File Offset: 0x00032617
		internal void b(EventHandler A_1)
		{
			base.Events.RemoveHandler(JNSAB.a, A_1);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0003442C File Offset: 0x0003262C
		protected internal virtual void OnUpdatePosition(EventArgs e)
		{
			EventHandler eventHandler = base.Events[JNSAB.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0003445A File Offset: 0x0003265A
		public void c(EventHandler A_1)
		{
			base.Events.AddHandler(JNSAB.b, A_1);
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0003446D File Offset: 0x0003266D
		public void d(EventHandler A_1)
		{
			base.Events.RemoveHandler(JNSAB.b, A_1);
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00034480 File Offset: 0x00032680
		protected virtual void OnScrollFindNext(EventArgs e)
		{
			EventHandler eventHandler = base.Events[JNSAB.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x000344AE File Offset: 0x000326AE
		public void e(EventHandler A_1)
		{
			base.Events.AddHandler(JNSAB.c, A_1);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x000344C1 File Offset: 0x000326C1
		public void f(EventHandler A_1)
		{
			base.Events.RemoveHandler(JNSAB.c, A_1);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x000344D4 File Offset: 0x000326D4
		protected virtual void OnScrollFindPrevious(EventArgs e)
		{
			EventHandler eventHandler = base.Events[JNSAB.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00034502 File Offset: 0x00032702
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0003451B File Offset: 0x0003271B
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00034534 File Offset: 0x00032734
		protected virtual void OnScroll(ScrollEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
			this.e(e.NewValue);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00034557 File Offset: 0x00032757
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void g(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00034570 File Offset: 0x00032770
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void h(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00034589 File Offset: 0x00032789
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x000345A0 File Offset: 0x000327A0
		internal void a(MouseEventArgs A_1, int A_2, int A_3)
		{
			A_1 = new MouseEventArgs(A_1.Button, A_1.Clicks, A_2, A_3, A_1.Delta);
			this.OnMouseDown(A_1);
			JNSAP.b(this, true);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x000345CB File Offset: 0x000327CB
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.a(this.j, false);
			this.b(this.i, false);
			this.m();
		}

		// Token: 0x0400039C RID: 924
		internal const int _Deleted;

		// Token: 0x0400039D RID: 925
		internal const int $FD$25F;

		// Token: 0x0400039E RID: 926
		internal const int $FD$260;

		// Token: 0x0400039F RID: 927
		internal const int $FD$261;

		// Token: 0x040003A0 RID: 928
		internal const int $FD$262;

		// Token: 0x040003A1 RID: 929
		internal const int $FD$263;

		// Token: 0x040003A2 RID: 930
		internal const int $FD$264;

		// Token: 0x040003A3 RID: 931
		internal const int $FD$265;

		// Token: 0x040003A4 RID: 932
		private Timer a;

		// Token: 0x040003A5 RID: 933
		private ImageList a;

		// Token: 0x040003A6 RID: 934
		private IContainer a;

		// Token: 0x040003A7 RID: 935
		private Timer b;

		// Token: 0x040003A8 RID: 936
		internal bool a = true;

		// Token: 0x040003A9 RID: 937
		private VisualStyle a;

		// Token: 0x040003AA RID: 938
		private Office2007ColorScheme a;

		// Token: 0x040003AB RID: 939
		private Color a;

		// Token: 0x040003AC RID: 940
		private JNSAB.a[] a = new JNSAB.a[10];

		// Token: 0x040003AD RID: 941
		private ScrollBarType a;

		// Token: 0x040003AE RID: 942
		private bool b;

		// Token: 0x040003AF RID: 943
		private int a = 1;

		// Token: 0x040003B0 RID: 944
		private int b;

		// Token: 0x040003B1 RID: 945
		private int c = 1;

		// Token: 0x040003B2 RID: 946
		private int d = int.MaxValue;

		// Token: 0x040003B3 RID: 947
		internal int e;

		// Token: 0x040003B4 RID: 948
		private int f = 1;

		// Token: 0x040003B5 RID: 949
		private bool c;

		// Token: 0x040003B6 RID: 950
		private int g;

		// Token: 0x040003B7 RID: 951
		private int h;

		// Token: 0x040003B8 RID: 952
		private int i = -1;

		// Token: 0x040003B9 RID: 953
		private int j = -1;

		// Token: 0x040003BA RID: 954
		private static readonly object a = new object();

		// Token: 0x040003BB RID: 955
		private static readonly object b = new object();

		// Token: 0x040003BC RID: 956
		private static readonly object c = new object();

		// Token: 0x040003BD RID: 957
		private ScrollEventHandler a;

		// Token: 0x040003BE RID: 958
		public bool d;

		// Token: 0x040003BF RID: 959
		private EventHandler a;

		// Token: 0x040003C0 RID: 960
		internal ScrollBarStyle a;

		// Token: 0x0200009A RID: 154
		private enum ScrollAreaType
		{
			// Token: 0x04000535 RID: 1333
			NotSet,
			// Token: 0x04000536 RID: 1334
			Arrow,
			// Token: 0x04000537 RID: 1335
			Thumb,
			// Token: 0x04000538 RID: 1336
			Page,
			// Token: 0x04000539 RID: 1337
			MoveFirst,
			// Token: 0x0400053A RID: 1338
			MoveLast
		}

		// Token: 0x0200009B RID: 155
		private struct a
		{
			// Token: 0x06000B27 RID: 2855 RVA: 0x000450F8 File Offset: 0x000432F8
			internal a(JNSAB.ScrollAreaType type)
			{
				this.a = false;
				this.b = false;
				this.a = Rectangle.Empty;
				this.a = type;
				this.c = true;
			}

			// Token: 0x0400053B RID: 1339
			internal bool a;

			// Token: 0x0400053C RID: 1340
			internal bool b;

			// Token: 0x0400053D RID: 1341
			internal Rectangle a;

			// Token: 0x0400053E RID: 1342
			internal bool c;

			// Token: 0x0400053F RID: 1343
			internal JNSAB.ScrollAreaType a;
		}
	}
}
