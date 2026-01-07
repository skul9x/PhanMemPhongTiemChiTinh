using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000098 RID: 152
	internal class JNSBC : Control
	{
		// Token: 0x06000D44 RID: 3396 RVA: 0x00056D04 File Offset: 0x00054F04
		private void a()
		{
			this.a = new Timer();
			this.a.Tick += this.a;
			this.b = new Timer();
			this.b.Enabled = false;
			this.b.Interval = 50;
			this.b.Tick += this.b;
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00056D70 File Offset: 0x00054F70
		internal JNSBC(ScrollBarType type)
		{
			this.a = type;
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			this.BackColor = Color.Transparent;
			this.a = new JNSCB();
			this.a();
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x00056E16 File Offset: 0x00055016
		protected override void OnPaint(PaintEventArgs pe)
		{
			this.a(pe.Graphics);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x00056E24 File Offset: 0x00055024
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x00056E2D File Offset: 0x0005502D
		public ScrollBarType b()
		{
			return this.a;
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00056E35 File Offset: 0x00055035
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

		// Token: 0x06000D4A RID: 3402 RVA: 0x00056E6A File Offset: 0x0005506A
		internal bool c()
		{
			return this.a;
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00056E74 File Offset: 0x00055074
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
					this.a = true;
					this.OnScroll(new ScrollEventArgs(ScrollEventType.ThumbTrack, this.f));
					this.b = this.f;
					if (this.a == ScrollBarType.Vertical)
					{
						this.a = e.Y - this.a[2].a.Top;
						return;
					}
					this.a = e.X - this.a[2].a.Left;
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

		// Token: 0x06000D4C RID: 3404 RVA: 0x00056F70 File Offset: 0x00055170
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

		// Token: 0x06000D4D RID: 3405 RVA: 0x0005700C File Offset: 0x0005520C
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

		// Token: 0x06000D4E RID: 3406 RVA: 0x00057064 File Offset: 0x00055264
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
			this.i();
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x000570B8 File Offset: 0x000552B8
		public int d()
		{
			return this.c;
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x000570C0 File Offset: 0x000552C0
		public void a(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.c)
			{
				this.c = A_1;
				this.i();
			}
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x000570DF File Offset: 0x000552DF
		public int e()
		{
			return this.d;
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x000570E7 File Offset: 0x000552E7
		public void b(int A_1)
		{
			if (A_1 != this.d)
			{
				this.d = A_1;
				if (this.f < this.d)
				{
					this.d(this.d);
				}
				this.i();
			}
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00057119 File Offset: 0x00055319
		public int f()
		{
			return this.e;
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00057121 File Offset: 0x00055321
		public void c(int A_1)
		{
			if (A_1 != this.e)
			{
				this.e = A_1;
				if (this.f > this.m())
				{
					this.d(this.m());
				}
				this.i();
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00057153 File Offset: 0x00055353
		public int g()
		{
			return this.f;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0005715C File Offset: 0x0005535C
		public void d(int A_1)
		{
			if (A_1 < this.d)
			{
				A_1 = this.d;
			}
			if (A_1 > this.m())
			{
				A_1 = this.m();
			}
			if (A_1 != this.f)
			{
				this.f = A_1;
				this.OnValueChanged(new EventArgs());
				this.o();
			}
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x000571AC File Offset: 0x000553AC
		public int h()
		{
			return this.g;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x000571B4 File Offset: 0x000553B4
		public void e(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.g)
			{
				this.g = A_1;
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x000571D0 File Offset: 0x000553D0
		private void i()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.a == ScrollBarType.Vertical)
			{
				int width = SystemInformation.VerticalScrollBarWidth;
				int height = clientRectangle.Height;
				int verticalScrollBarArrowHeight = SystemInformation.VerticalScrollBarArrowHeight;
				JNSBC.a a = new JNSBC.a(JNSBC.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, width, verticalScrollBarArrowHeight);
				this.a[0] = a;
				a = new JNSBC.a(JNSBC.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Bottom - verticalScrollBarArrowHeight, width, verticalScrollBarArrowHeight);
				this.a[4] = a;
				this.j();
			}
			else
			{
				int width = clientRectangle.Width;
				int height = SystemInformation.HorizontalScrollBarHeight;
				int horizontalScrollBarArrowWidth = SystemInformation.HorizontalScrollBarArrowWidth;
				JNSBC.a a = new JNSBC.a(JNSBC.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[0] = a;
				a = new JNSBC.a(JNSBC.ScrollAreaType.Arrow);
				a.a = new Rectangle(clientRectangle.Right - horizontalScrollBarArrowWidth, clientRectangle.Top, horizontalScrollBarArrowWidth, height);
				this.a[4] = a;
				this.k();
			}
			base.Invalidate();
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00057318 File Offset: 0x00055518
		private void j()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(clientRectangle.Left, this.a[0].a.Bottom, clientRectangle.Width, this.a[4].a.Top - this.a[0].a.Bottom);
			JNSBC.a a = new JNSBC.a(JNSBC.ScrollAreaType.Thumb);
			Rectangle empty;
			if (!base.Enabled || rectangle.Height < 8)
			{
				empty = Rectangle.Empty;
				a.c = false;
			}
			else
			{
				int num2;
				if (this.c > 0)
				{
					float num = (float)this.c / (float)this.l();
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
				if (this.l() <= 0 || this.e <= this.d)
				{
					num2 = rectangle.Height;
				}
				float num3;
				if (this.l() - this.c > 0)
				{
					num3 = (float)(this.f - this.d) / (float)(this.l() - this.c);
					num3 *= (float)(rectangle.Height - num2);
				}
				else
				{
					num2 = rectangle.Height;
					num3 = 0f;
				}
				int num4 = rectangle.Top;
				if (this.f > this.d)
				{
					num4 += (int)num3;
				}
				if (num4 < rectangle.Top)
				{
					num4 = rectangle.Top;
				}
				if (this.f == this.m() || num4 + num2 > rectangle.Bottom)
				{
					num4 = rectangle.Bottom - num2;
				}
				empty = new Rectangle(clientRectangle.Left, num4, clientRectangle.Width, num2);
			}
			a.a = empty;
			if (this.h == 2)
			{
				a.a = true;
			}
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSBC.a(JNSBC.ScrollAreaType.Page);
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
				a = new JNSBC.a(JNSBC.ScrollAreaType.Page);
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
			a = new JNSBC.a(JNSBC.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSBC.a(JNSBC.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x00057658 File Offset: 0x00055858
		private void k()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = new Rectangle(this.a[0].a.Right, clientRectangle.Top, this.a[4].a.Left - this.a[0].a.Right, clientRectangle.Height);
			JNSBC.a a = new JNSBC.a(JNSBC.ScrollAreaType.Thumb);
			Rectangle empty;
			if (rectangle.Width < 8 || !base.Enabled)
			{
				empty = Rectangle.Empty;
				a.c = false;
			}
			else
			{
				int num2;
				if (this.c != 0)
				{
					float num = (float)this.c / (float)this.l();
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
				if (this.l() <= 0 || this.e <= this.d)
				{
					num2 = rectangle.Width;
				}
				float num3;
				if (this.l() - this.c > 0)
				{
					num3 = (float)(this.f - this.d) / (float)(this.l() - this.c);
					num3 *= (float)(rectangle.Width - num2);
				}
				else
				{
					num2 = rectangle.Width;
					num3 = 0f;
				}
				int num4 = rectangle.Left;
				if (this.f > this.d)
				{
					num4 += (int)num3;
				}
				if (num4 < rectangle.Left)
				{
					num4 = rectangle.Left;
				}
				if (this.f == this.m() || num4 + num2 > rectangle.Right)
				{
					num4 = rectangle.Right - num2;
				}
				empty = new Rectangle(num4, base.ClientRectangle.Top, num2, base.ClientRectangle.Height);
			}
			a.a = empty;
			int num5 = this.h;
			this.a[2] = a;
			if (a.c)
			{
				a = new JNSBC.a(JNSBC.ScrollAreaType.Page);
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
				a = new JNSBC.a(JNSBC.ScrollAreaType.Page);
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
			a = new JNSBC.a(JNSBC.ScrollAreaType.Page);
			a.a = rectangle;
			this.a[1] = a;
			a = new JNSBC.a(JNSBC.ScrollAreaType.Page);
			a.c = false;
			this.a[3] = a;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0005799E File Offset: 0x00055B9E
		private int l()
		{
			return this.e - this.d + 1;
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x000579AF File Offset: 0x00055BAF
		private int m()
		{
			return this.e - this.c + 1;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x000579C0 File Offset: 0x00055BC0
		internal bool n()
		{
			return this.b;
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x000579C8 File Offset: 0x00055BC8
		internal void a(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x000579E0 File Offset: 0x00055BE0
		internal void o()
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
				base.Update();
			}
			catch
			{
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00057A28 File Offset: 0x00055C28
		private void a(Graphics A_1, int A_2)
		{
			JNSBC.a a = this.a[A_2];
			if (a.c && a.a)
			{
				Brush brush = new SolidBrush(Color.FromArgb(140, Color.Black));
				A_1.FillRectangle(brush, a.a);
				brush.Dispose();
			}
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00057A84 File Offset: 0x00055C84
		internal bool p()
		{
			return this.c;
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00057A8C File Offset: 0x00055C8C
		internal void b(bool A_1)
		{
			if (A_1 != this.c)
			{
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00057AA4 File Offset: 0x00055CA4
		private void a(Graphics A_1)
		{
			this.b(A_1, 0);
			this.b(A_1, 4);
			this.b(A_1, 2);
			this.a(A_1, 1);
			this.a(A_1, 3);
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x00057AD0 File Offset: 0x00055CD0
		private void b(Graphics A_1, int A_2)
		{
			JNSBC.a a = this.a[A_2];
			if (!a.c)
			{
				return;
			}
			Pen controlText = SystemPens.ControlText;
			Rectangle a_ = a.a;
			bool flag = this.a == ScrollBarType.Vertical;
			if (flag)
			{
				a_.Inflate(-1, 0);
			}
			else
			{
				a_.Inflate(0, -1);
			}
			if (a.a)
			{
				if (a.b || a.a == JNSBC.ScrollAreaType.Thumb)
				{
					this.c(A_1, a_, flag);
				}
			}
			else if (a.b)
			{
				this.b(A_1, a_, flag);
			}
			else if (a.a == JNSBC.ScrollAreaType.Thumb || this.n())
			{
				this.a(A_1, a_, flag);
			}
			switch (A_2)
			{
			case 0:
				if (flag)
				{
					this.a(A_1, a_, -1, this.a.q, this.a.p);
					return;
				}
				this.b(A_1, a_, -1, this.a.q, this.a.p);
				return;
			case 1:
			case 3:
				break;
			case 2:
				if (flag)
				{
					if (a_.Height > 12)
					{
						int num = a_.X + (a_.Width - 8) / 2 + 1;
						int num2 = a_.Y + (a_.Height - 8) / 2 + 1;
						Pen pen = new Pen(Color.FromArgb(102, Color.Black));
						Pen pen2 = new Pen(Color.FromArgb(76, Color.White));
						for (int i = 0; i < 4; i++)
						{
							int num3 = num2 + i * 2;
							A_1.DrawLine(pen, num, num3, num + 7, num3);
							A_1.DrawLine(pen2, num, num3 + 1, num + 7, num3 + 1);
						}
						return;
					}
				}
				else if (a_.Width > 12)
				{
					int num4 = a_.X + (a_.Width - 8) / 2 + 1;
					int num5 = a_.Y + (a_.Height - 8) / 2 + 1;
					Pen pen3 = new Pen(Color.FromArgb(102, Color.Black));
					Pen pen4 = new Pen(Color.FromArgb(76, Color.White));
					for (int j = 0; j < 4; j++)
					{
						int num6 = num4 + j * 2;
						A_1.DrawLine(pen3, num6, num5, num6, num5 + 7);
						A_1.DrawLine(pen4, num6 + 1, num5, num6 + 1, num5 + 7);
					}
				}
				break;
			case 4:
				if (flag)
				{
					this.a(A_1, a_, 1, this.a.p, this.a.q);
					return;
				}
				this.b(A_1, a_, 1, this.a.p, this.a.q);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00057D6C File Offset: 0x00055F6C
		public void a(Graphics A_1, Rectangle A_2, bool A_3)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientMode linearGradientMode;
			if (A_3)
			{
				int width = A_2.Width;
				linearGradientMode = LinearGradientMode.Horizontal;
			}
			else
			{
				int height = A_2.Height;
				linearGradientMode = LinearGradientMode.Vertical;
			}
			Rectangle rect = A_2;
			rect.Inflate(-1, -1);
			rect.Width--;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.White, Color.Black, linearGradientMode);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.a.b,
					this.a.c,
					this.a.d,
					this.a.e,
					this.a.d
				},
				Positions = new float[]
				{
					0f,
					0.45f,
					0.45f,
					0.75f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, new Rectangle(A_2.X, A_2.Y, A_2.Width - 1, A_2.Height - 1));
			linearGradientBrush.Dispose();
			Pen pen = new Pen(Color.FromArgb(158, Color.White));
			Rectangle rect2 = new Rectangle(A_2.X + 1, A_2.Y + 1, A_2.Width - 3, A_2.Height - 3);
			A_1.DrawRectangle(pen, rect2);
			pen.Dispose();
			pen = new Pen(Color.FromArgb(64, this.a.a), 1f);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Y + 1, A_2.X + 1, A_2.Bottom - 1);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Bottom - 2, A_2.Right - 1, A_2.Bottom - 2);
			pen.Dispose();
			if (A_3)
			{
				this.a(A_1, A_2);
				this.a(A_1, A_2, this.a.a, 5, 64);
			}
			else
			{
				this.a(A_1, A_2, this.a.a);
				this.b(A_1, A_2, this.a.a);
			}
			GraphicsPath graphicsPath = this.a(A_2);
			pen = new Pen(this.a.a);
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
			graphicsPath.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00057FFC File Offset: 0x000561FC
		public void b(Graphics A_1, Rectangle A_2, bool A_3)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientMode linearGradientMode;
			if (A_3)
			{
				linearGradientMode = LinearGradientMode.Horizontal;
			}
			else
			{
				linearGradientMode = LinearGradientMode.Vertical;
			}
			Rectangle rect = A_2;
			rect.Inflate(-1, -1);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.White, Color.Black, linearGradientMode);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.a.g,
					this.a.h,
					this.a.i,
					this.a.i,
					this.a.j
				},
				Positions = new float[]
				{
					0f,
					0.45f,
					0.45f,
					0.65f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, new Rectangle(A_2.X, A_2.Y, A_2.Width - 1, A_2.Height - 1));
			linearGradientBrush.Dispose();
			Pen pen = new Pen(Color.FromArgb(224, Color.White));
			Rectangle rect2 = new Rectangle(A_2.X + 1, A_2.Y + 1, A_2.Width - 3, A_2.Height - 3);
			A_1.DrawRectangle(pen, rect2);
			pen.Dispose();
			if (A_3)
			{
				this.a(A_1, A_2);
				this.a(A_1, A_2, this.a.f, 5, 64);
			}
			else
			{
				this.a(A_1, A_2, this.a.f);
				this.b(A_1, A_2, this.a.f);
			}
			GraphicsPath graphicsPath = this.a(A_2);
			pen = new Pen(this.a.f);
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
			graphicsPath.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x000581F4 File Offset: 0x000563F4
		public void c(Graphics A_1, Rectangle A_2, bool A_3)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			LinearGradientMode linearGradientMode;
			if (A_3)
			{
				linearGradientMode = LinearGradientMode.Horizontal;
			}
			else
			{
				linearGradientMode = LinearGradientMode.Vertical;
			}
			Rectangle rect = A_2;
			rect.Inflate(-1, -1);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.White, Color.Black, linearGradientMode);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.a.l,
					this.a.m,
					this.a.n,
					this.a.n,
					this.a.o
				},
				Positions = new float[]
				{
					0f,
					0.45f,
					0.45f,
					0.65f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, new Rectangle(A_2.X + 1, A_2.Y + 1, A_2.Width - 3, A_2.Height - 3));
			linearGradientBrush.Dispose();
			Pen pen = new Pen(Color.FromArgb(224, Color.White));
			Rectangle rect2 = new Rectangle(A_2.X + 1, A_2.Y + 1, A_2.Width - 3, A_2.Height - 3);
			A_1.DrawRectangle(pen, rect2);
			pen.Dispose();
			pen = new Pen(Color.FromArgb(56, this.a.k), 1f);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Y + 1, A_2.X + 1, A_2.Bottom - 1);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Bottom - 2, A_2.Right - 1, A_2.Bottom - 2);
			pen.Dispose();
			if (A_3)
			{
				this.a(A_1, A_2);
				this.a(A_1, A_2, this.a.k, 5, 128);
			}
			else
			{
				this.a(A_1, A_2, this.a.k);
				this.b(A_1, A_2, this.a.k);
			}
			GraphicsPath graphicsPath = this.a(A_2);
			pen = new Pen(this.a.k);
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
			graphicsPath.Dispose();
			A_1.SmoothingMode = SmoothingMode.Default;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0005846C File Offset: 0x0005666C
		private void a(Graphics A_1, Rectangle A_2)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_2.X, A_2.Y, A_2.Right, A_2.Y);
			A_2.Height = 8;
			A_2.Y -= A_2.Height / 2;
			graphicsPath.AddArc(A_2, 0f, 180f);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterPoint = new PointF((float)(A_2.X + A_2.Width / 2), (float)(A_2.Y + A_2.Height / 2));
			pathGradientBrush.CenterColor = Color.FromArgb(128, Color.White);
			pathGradientBrush.SurroundColors = new Color[]
			{
				Color.FromArgb(16, Color.White)
			};
			A_1.FillPath(pathGradientBrush, graphicsPath);
			pathGradientBrush.Dispose();
			graphicsPath.Dispose();
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0005855C File Offset: 0x0005675C
		private void a(Graphics A_1, Rectangle A_2, Color A_3)
		{
			A_3 = Color.White;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_2.X, A_2.Bottom, A_2.X, A_2.Y);
			A_2.Width = 6;
			A_2.X -= A_2.Width / 2;
			graphicsPath.AddArc(A_2, 270f, 180f);
			A_2.Width++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2, Color.FromArgb(128, A_3), Color.FromArgb(64, A_3), LinearGradientMode.Horizontal);
			A_1.FillPath(linearGradientBrush, graphicsPath);
			linearGradientBrush.Dispose();
			graphicsPath.Dispose();
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0005860C File Offset: 0x0005680C
		private void b(Graphics A_1, Rectangle A_2, Color A_3)
		{
			A_2.Inflate(-1, -1);
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_2.Right - 1, A_2.Y, A_2.Right, A_2.Bottom);
			A_2.X = A_2.Right - 4;
			A_2.Width = 8;
			graphicsPath.AddArc(A_2, 90f, 180f);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2, Color.FromArgb(16, A_3), Color.FromArgb(128, A_3), LinearGradientMode.Horizontal);
			A_1.FillPath(linearGradientBrush, graphicsPath);
			linearGradientBrush.Dispose();
			graphicsPath.Dispose();
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x000586AC File Offset: 0x000568AC
		private void a(Graphics A_1, Rectangle A_2, Color A_3, int A_4, int A_5)
		{
			A_2.Inflate(-1, -1);
			A_2.Width--;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_2.X + A_2.Width / 2, A_2.Bottom, A_2.Right, A_2.Bottom);
			A_2.Y = A_2.Bottom - A_4;
			A_2.Height = A_4 * 2;
			graphicsPath.AddArc(A_2, 0f, -90f);
			graphicsPath.AddLine(A_2.X + A_2.Width / 2, A_2.Top, A_2.X + A_2.Width / 2, A_2.Y + A_2.Height / 2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_2, Color.FromArgb(16, A_3), Color.FromArgb(A_5, A_3), LinearGradientMode.Vertical);
			A_1.FillPath(linearGradientBrush, graphicsPath);
			linearGradientBrush.Dispose();
			graphicsPath.Dispose();
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x000587A4 File Offset: 0x000569A4
		private GraphicsPath a(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_1.X + 1, A_1.Y, A_1.Right - 2, A_1.Y);
			graphicsPath.AddLine(A_1.Right - 1, A_1.Y + 1, A_1.Right - 1, A_1.Bottom - 2);
			graphicsPath.AddLine(A_1.Right - 2, A_1.Bottom - 1, A_1.X + 1, A_1.Bottom - 1);
			graphicsPath.AddLine(A_1.X, A_1.Bottom - 2, A_1.X, A_1.Y + 1);
			return graphicsPath;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00058858 File Offset: 0x00056A58
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, Color A_5)
		{
			int i = A_2.Width / 2 + 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_3 > 0)
			{
				num2 = A_2.Top + (A_2.Height - num) / 2;
			}
			else
			{
				num2 = A_2.Top + (A_2.Height - num) / 2 + num - 1;
			}
			int num3 = A_2.Left + (A_2.Width - i) / 2;
			Rectangle rect;
			if (A_3 > 0)
			{
				rect = new Rectangle(num3, num2 - 1, i, num + 1);
			}
			else
			{
				rect = new Rectangle(num3, num2 - num, i, num);
			}
			Brush brush = new LinearGradientBrush(rect, A_4, A_5, LinearGradientMode.Vertical);
			Pen pen = new Pen(brush);
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(pen, num3, num2 - A_3, num3, num2);
				}
				else
				{
					A_1.DrawLine(pen, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2 += A_3;
			}
			brush.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x00058944 File Offset: 0x00056B44
		public void b(Graphics A_1, Rectangle A_2, int A_3, Color A_4, Color A_5)
		{
			int i = A_2.Height / 2 + 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_3 > 0)
			{
				num2 = A_2.Left + (A_2.Width - num) / 2;
			}
			else
			{
				num2 = A_2.Left + (A_2.Width - num) / 2 + num - 1;
			}
			int num3 = A_2.Top + (A_2.Height - i) / 2;
			Rectangle rect;
			if (A_3 > 0)
			{
				rect = new Rectangle(num2 - 1, num3, num + 1, i);
			}
			else
			{
				rect = new Rectangle(num2 - num, num3, num, i);
			}
			Brush brush = new LinearGradientBrush(rect, A_4, A_5, LinearGradientMode.Horizontal);
			Pen pen = new Pen(brush);
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(pen, num2 - A_3, num3, num2, num3);
				}
				else
				{
					A_1.DrawLine(pen, num2, num3, num2, num3 + i - 1);
				}
				num2 += A_3;
				i -= 2;
				num3++;
			}
			brush.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00058A2F File Offset: 0x00056C2F
		private int f(int A_1)
		{
			if (A_1 < this.d)
			{
				A_1 = this.d;
			}
			if (A_1 > this.m())
			{
				A_1 = this.m();
			}
			return A_1;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00058A54 File Offset: 0x00056C54
		private void g(int A_1)
		{
			int newValue = this.f;
			ScrollEventArgs scrollEventArgs;
			switch (A_1)
			{
			case 0:
				newValue = this.f(this.f - this.g);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallDecrement, newValue);
				break;
			case 1:
				newValue = this.f(this.f - this.c);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeDecrement, newValue);
				break;
			case 2:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.ThumbTrack, this.f);
				break;
			case 3:
				newValue = this.f(this.f + this.c);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.LargeIncrement, newValue);
				break;
			case 4:
				newValue = this.f(this.f + this.g);
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.SmallIncrement, newValue);
				break;
			case 5:
				scrollEventArgs = new ScrollEventArgs(ScrollEventType.EndScroll, this.f);
				break;
			default:
				return;
			}
			this.OnScroll(scrollEventArgs);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00058B24 File Offset: 0x00056D24
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.a)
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

		// Token: 0x06000D73 RID: 3443 RVA: 0x00058BBC File Offset: 0x00056DBC
		private void a(int A_1, int A_2)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.h == 2)
			{
				if (this.a == ScrollBarType.Vertical)
				{
					if (!Rectangle.Inflate(clientRectangle, clientRectangle.Width * 8, SystemInformation.VerticalScrollBarArrowHeight * 2).Contains(A_1, A_2))
					{
						this.f = this.b;
						this.o();
						this.g(2);
						return;
					}
					int num = this.a[4].a.Top - this.a[0].a.Bottom;
					int num2 = A_2 - this.a - this.a[0].a.Bottom;
					if (num2 < 0)
					{
						num2 = 0;
					}
					if (num2 > num)
					{
						num2 = num;
					}
					float num3 = (float)num2 / (float)num;
					int num4 = this.d + (int)((float)(this.e - this.d) * num3);
					if (num4 < this.d)
					{
						num4 = this.d;
					}
					if (num4 > this.m())
					{
						num4 = this.m();
					}
					if (num4 != this.f)
					{
						this.f = num4;
						this.o();
						this.g(2);
						return;
					}
				}
				else if (Rectangle.Inflate(base.ClientRectangle, SystemInformation.HorizontalScrollBarArrowWidth * 2, base.ClientRectangle.Height * 8).Contains(A_1, A_2))
				{
					int num = this.a[4].a.Left - this.a[0].a.Right;
					int num2 = A_1 - this.a - this.a[0].a.Right;
					if (num2 < 0)
					{
						num2 = 0;
					}
					if (num2 > num)
					{
						num2 = num;
					}
					float num3 = (float)num2 / (float)num;
					int num4 = this.d + (int)((float)(this.e - this.d + 1) * num3);
					if (num4 < this.d)
					{
						num4 = this.d;
					}
					if (num4 > this.m())
					{
						num4 = this.m();
					}
					if (num4 != this.f)
					{
						this.f = num4;
						this.o();
						this.g(2);
						return;
					}
				}
				else
				{
					this.f = this.b;
					this.o();
					this.g(2);
				}
			}
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00058DF6 File Offset: 0x00056FF6
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.OnMouseLeave(new EventArgs());
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00058E0C File Offset: 0x0005700C
		private int b(int A_1, int A_2)
		{
			int num = 0;
			int num2 = 4;
			for (int i = num; i <= num2; i++)
			{
				JNSBC.a a = this.a[i];
				if (a.c && a.a.Contains(A_1, A_2))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00058E58 File Offset: 0x00057058
		private void a(bool A_1, int A_2, int A_3)
		{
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

		// Token: 0x06000D77 RID: 3447 RVA: 0x00058EB0 File Offset: 0x000570B0
		protected override void OnMouseLeave(EventArgs e)
		{
			this.q();
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00058EB8 File Offset: 0x000570B8
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.a(true);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00058EC8 File Offset: 0x000570C8
		internal void q()
		{
			base.OnMouseLeave(EventArgs.Empty);
			this.a(false);
			if (this.a)
			{
				this.a = false;
				if (this.h == 2 && this.f != this.b)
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

		// Token: 0x06000D7A RID: 3450 RVA: 0x00058F48 File Offset: 0x00057148
		private void a(int A_1, bool A_2)
		{
			if (A_1 == -1 || !base.Enabled)
			{
				return;
			}
			JNSBC.a a = this.a[A_1];
			if (a.b == A_2 || !a.c)
			{
				return;
			}
			this.a[A_1].b = A_2;
			base.Invalidate(a.a);
			base.Update();
			this.b.Enabled = A_2;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00058FBC File Offset: 0x000571BC
		private void b(int A_1, bool A_2)
		{
			if (A_1 == -1)
			{
				return;
			}
			JNSBC.a a = this.a[A_1];
			if (a.a == A_2)
			{
				return;
			}
			this.a[A_1].a = A_2;
			if (a.c)
			{
				base.Invalidate(this.a[A_1].a);
				base.Update();
			}
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00059023 File Offset: 0x00057223
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0005903C File Offset: 0x0005723C
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(ScrollEventHandler A_1)
		{
			this.a = (ScrollEventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00059055 File Offset: 0x00057255
		protected virtual void OnScroll(ScrollEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
			this.d(e.NewValue);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x00059078 File Offset: 0x00057278
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00059091 File Offset: 0x00057291
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x000590AA File Offset: 0x000572AA
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x000590C1 File Offset: 0x000572C1
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.a(this.i, false);
			this.b(this.h, false);
			this.i();
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x000590EA File Offset: 0x000572EA
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
		}

		// Token: 0x040006C6 RID: 1734
		internal const int _Deleted;

		// Token: 0x040006C7 RID: 1735
		internal const int $FD$4A5;

		// Token: 0x040006C8 RID: 1736
		internal const int $FD$4A6;

		// Token: 0x040006C9 RID: 1737
		internal const int $FD$4A7;

		// Token: 0x040006CA RID: 1738
		internal const int $FD$4A8;

		// Token: 0x040006CB RID: 1739
		internal const int $FD$4A9;

		// Token: 0x040006CC RID: 1740
		private Timer a;

		// Token: 0x040006CD RID: 1741
		private Timer b;

		// Token: 0x040006CE RID: 1742
		private bool a;

		// Token: 0x040006CF RID: 1743
		private int a;

		// Token: 0x040006D0 RID: 1744
		private int b;

		// Token: 0x040006D1 RID: 1745
		private bool b;

		// Token: 0x040006D2 RID: 1746
		private JNSCB a;

		// Token: 0x040006D3 RID: 1747
		private JNSBC.a[] a = new JNSBC.a[10];

		// Token: 0x040006D4 RID: 1748
		private ScrollBarType a;

		// Token: 0x040006D5 RID: 1749
		private int c = 1;

		// Token: 0x040006D6 RID: 1750
		private int d;

		// Token: 0x040006D7 RID: 1751
		private int e = int.MaxValue;

		// Token: 0x040006D8 RID: 1752
		private int f;

		// Token: 0x040006D9 RID: 1753
		private int g = 1;

		// Token: 0x040006DA RID: 1754
		private bool c = true;

		// Token: 0x040006DB RID: 1755
		private int h = -1;

		// Token: 0x040006DC RID: 1756
		private int i = -1;

		// Token: 0x040006DD RID: 1757
		private ScrollEventHandler a;

		// Token: 0x040006DE RID: 1758
		private EventHandler a;

		// Token: 0x020000CB RID: 203
		private enum ScrollAreaType
		{
			// Token: 0x040007D5 RID: 2005
			NotSet,
			// Token: 0x040007D6 RID: 2006
			Arrow,
			// Token: 0x040007D7 RID: 2007
			Thumb,
			// Token: 0x040007D8 RID: 2008
			Page
		}

		// Token: 0x020000CC RID: 204
		private struct a
		{
			// Token: 0x06000EC8 RID: 3784 RVA: 0x00063A59 File Offset: 0x00061C59
			internal a(JNSBC.ScrollAreaType type)
			{
				this.a = false;
				this.b = false;
				this.a = Rectangle.Empty;
				this.a = type;
				this.c = true;
			}

			// Token: 0x040007D9 RID: 2009
			internal bool a;

			// Token: 0x040007DA RID: 2010
			internal bool b;

			// Token: 0x040007DB RID: 2011
			internal Rectangle a;

			// Token: 0x040007DC RID: 2012
			internal bool c;

			// Token: 0x040007DD RID: 2013
			internal JNSBC.ScrollAreaType a;
		}
	}
}
