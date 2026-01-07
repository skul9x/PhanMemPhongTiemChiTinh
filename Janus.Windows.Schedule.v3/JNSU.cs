using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200009A RID: 154
	internal class JNSU : NativeWindow, IMessageFilter
	{
		// Token: 0x06000D83 RID: 3459 RVA: 0x000660E8 File Offset: 0x000642E8
		internal JNSU()
		{
			this.t();
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.AddMessageFilter(this);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0006618C File Offset: 0x0006438C
		public Color a()
		{
			if (this.a.IsEmpty)
			{
				return SystemColors.InfoText;
			}
			return this.a;
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x000661A7 File Offset: 0x000643A7
		public void a(Color A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000661B0 File Offset: 0x000643B0
		public Color b()
		{
			if (this.b.IsEmpty)
			{
				return SystemColors.Info;
			}
			return this.b;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x000661CB File Offset: 0x000643CB
		public void b(Color A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x000661D4 File Offset: 0x000643D4
		public Size c()
		{
			return this.a;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000661DC File Offset: 0x000643DC
		public void a(Size A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x000661F3 File Offset: 0x000643F3
		private Image d()
		{
			if (this.a == null)
			{
				this.h();
			}
			return this.a;
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00066209 File Offset: 0x00064409
		private Image e()
		{
			if (this.b == null)
			{
				this.g();
			}
			return this.b;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0006621F File Offset: 0x0006441F
		private Image f()
		{
			if (this.c == null)
			{
				this.i();
			}
			return this.c;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x00066238 File Offset: 0x00064438
		private void g()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			int num = 8;
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					int alpha = num - num / 4 * j;
					Color color = Color.FromArgb(alpha, Color.Black);
					bitmap.SetPixel(i, j, color);
				}
				num += 24;
			}
			this.b = bitmap;
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00066294 File Offset: 0x00064494
		private void h()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			int num = 8;
			for (int i = 0; i < 4; i++)
			{
				for (int j = 3; j >= 0; j--)
				{
					int alpha = num - num / 4 * j;
					Color color = Color.FromArgb(alpha, Color.Black);
					bitmap.SetPixel(j, i, color);
				}
				num += 24;
			}
			this.a = bitmap;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x000662F0 File Offset: 0x000644F0
		private void i()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			int num = 96;
			for (int i = 0; i < 4; i++)
			{
				for (int j = 3; j >= 0; j--)
				{
					int alpha = num - num / 4 * j;
					Color color = Color.FromArgb(alpha, Color.Black);
					bitmap.SetPixel(j, i, color);
				}
				num -= 24;
			}
			this.c = bitmap;
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00066350 File Offset: 0x00064550
		private void a(Graphics A_1, Rectangle A_2)
		{
			JNSA jnsa = new JNSA(true);
			if (this.b)
			{
				A_2.Width -= 4;
				A_2.Height -= 4;
			}
			Brush brush = new SolidBrush(this.b());
			A_2 = JNSW.a(A_1, SystemPens.ControlDarkDark, A_2);
			jnsa.a(StringAlignment.Near);
			jnsa.b(StringAlignment.Center);
			jnsa.a(this.a);
			A_1.FillRectangle(brush, A_2);
			jnsa.a(A_1, this.a, A_2, this.k(), this.a());
			brush.Dispose();
			A_2.Inflate(1, 1);
			if (this.b)
			{
				this.b(A_1, A_2);
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00066400 File Offset: 0x00064600
		private void b(Graphics A_1, Rectangle A_2)
		{
			Color color = Color.FromArgb(96, Color.Black);
			Color.FromArgb(16, Color.Black);
			Color color2 = Color.FromArgb(0, Color.Black);
			Rectangle rect;
			if (A_2.Height >= 4)
			{
				rect = new Rectangle(A_2.Right, A_2.Top + 4, 4, 4);
				A_1.DrawImageUnscaled(this.d(), rect);
				if (A_2.Height >= 8)
				{
					rect = new Rectangle(A_2.Right, A_2.Top + 8, 4, A_2.Height - 8);
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 0f);
					A_1.FillRectangle(linearGradientBrush, rect);
					linearGradientBrush.Dispose();
				}
			}
			if (A_2.Width >= 4)
			{
				rect = new Rectangle(A_2.Left + 4, A_2.Bottom, 4, 4);
				A_1.DrawImageUnscaled(this.e(), rect);
				rect = new Rectangle(A_2.Left + 8, A_2.Bottom, A_2.Width - 8, 4);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 90f);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
			rect = new Rectangle(A_2.Right, A_2.Bottom, 4, 4);
			A_1.DrawImageUnscaled(this.f(), rect);
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0006653C File Offset: 0x0006473C
		private Size j()
		{
			this.b = this.a;
			if (this.b.Width == 0)
			{
				IntPtr intPtr = JNSC.a(IntPtr.Zero);
				Graphics graphics = JNSW.a(intPtr);
				this.b = TextRenderer.MeasureText(graphics, this.a, this.k());
				this.b.Height = this.b.Height + 1;
				this.b.Width = this.b.Width + 1;
				graphics.Dispose();
				JNSC.a(IntPtr.Zero, intPtr);
			}
			else if (this.b.Height == 0)
			{
				IntPtr intPtr2 = JNSC.a(IntPtr.Zero);
				Graphics graphics2 = JNSW.a(intPtr2);
				TextFormatFlags flags = TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak;
				this.b.Height = TextRenderer.MeasureText(graphics2, this.a, this.k(), new Size(this.b.Width, 0), flags).Height + 1;
				graphics2.Dispose();
				JNSC.a(IntPtr.Zero, intPtr2);
			}
			this.b.Width = this.b.Width + 6;
			this.b.Height = this.b.Height + 8;
			return this.b;
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x00066665 File Offset: 0x00064865
		public Font k()
		{
			if (this.a == null)
			{
				return Control.DefaultFont;
			}
			return this.a;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0006667B File Offset: 0x0006487B
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x00066684 File Offset: 0x00064884
		private void l()
		{
			int num = this.a.X;
			int num2 = this.a.Y;
			Rectangle workingArea = Screen.GetWorkingArea(new Point(num, num2));
			if (num + this.b.Width > workingArea.Right)
			{
				num = workingArea.Right - this.b.Width;
			}
			if (num < workingArea.X)
			{
				num = workingArea.X;
			}
			if (num2 + this.b.Height > workingArea.Bottom)
			{
				num2 -= this.b.Height;
			}
			this.a.X = num;
			this.a.Y = num2;
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00066730 File Offset: 0x00064930
		private void m()
		{
			this.b = JNSAV.a();
			Size size = this.j();
			this.l();
			Point point = this.a;
			CreateParams createParams = new CreateParams();
			createParams.X = point.X;
			createParams.Y = point.Y;
			createParams.Style = int.MinValue;
			createParams.Height = size.Height;
			createParams.Width = size.Width;
			createParams.Parent = IntPtr.Zero;
			createParams.ExStyle = 136;
			if (this.b)
			{
				createParams.ExStyle += 524288;
			}
			this.CreateHandle(createParams);
			JNSC.a(base.Handle, 4);
			if (this.b && this.c && this.c != null)
			{
				this.c.Start();
			}
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x00066808 File Offset: 0x00064A08
		public void a(string A_1, Control A_2)
		{
			Point position = Cursor.Position;
			position.Y += 16;
			this.a(A_1, position, A_2);
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00066834 File Offset: 0x00064A34
		public int n()
		{
			return this.a;
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x0006683C File Offset: 0x00064A3C
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00066845 File Offset: 0x00064A45
		public int o()
		{
			return this.b;
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x0006684D File Offset: 0x00064A4D
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00066858 File Offset: 0x00064A58
		public void a(string A_1, Point A_2, Control A_3)
		{
			this.e = true;
			this.b.Stop();
			this.a = A_3;
			this.a = A_1;
			this.a = A_2;
			if (this.a > 0)
			{
				this.b.Interval = this.a;
				this.b.Start();
				return;
			}
			this.u();
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x000668B8 File Offset: 0x00064AB8
		private void p()
		{
			this.m();
			JNSC.c(JNSC.a(IntPtr.Zero, 32512U));
			this.d = true;
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x000668DC File Offset: 0x00064ADC
		public void q()
		{
			Point position = Cursor.Position;
			position.Y += 16;
			this.a(position);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00066908 File Offset: 0x00064B08
		public void a(Point A_1)
		{
			this.c = 255;
			this.c = false;
			if (base.Handle.Equals(IntPtr.Zero) || !this.d)
			{
				this.b.Stop();
				this.a = A_1;
				this.p();
				return;
			}
			if (A_1.Equals(this.a))
			{
				return;
			}
			this.a = A_1;
			JNSC.a(base.Handle, IntPtr.Zero, A_1.X, A_1.Y, 0, 0, 529);
			if (this.b)
			{
				this.b(this.a);
			}
			this.c = true;
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x000669CC File Offset: 0x00064BCC
		internal void r()
		{
			this.e = false;
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.c = 20;
			this.f = false;
			if (this.c != null)
			{
				try
				{
					this.c.Stop();
					this.c.Dispose();
					this.c = null;
				}
				catch
				{
				}
			}
			if (this.d)
			{
				JNSC.a(base.Handle, 0);
				this.DestroyHandle();
			}
			this.a = new Timer();
			this.a.Tick += this.a;
			this.a.Interval = 10;
			this.a.Start();
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00066A94 File Offset: 0x00064C94
		internal void s()
		{
			this.e = false;
			if (this.b != null)
			{
				this.b.Stop();
				if (this.b != null)
				{
					this.b.Dispose();
					this.b = null;
				}
			}
			if (this.c != null)
			{
				this.c.Stop();
				if (this.c != null)
				{
					this.c.Dispose();
					this.c = null;
				}
			}
			this.c = 20;
			this.f = false;
			Application.RemoveMessageFilter(this);
			if (this.d)
			{
				JNSC.a(base.Handle, 0);
				this.DestroyHandle();
				if (this.a != null)
				{
					try
					{
						this.a.Stop();
						this.a.Dispose();
						this.a = null;
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00066B6C File Offset: 0x00064D6C
		private void a(object A_1, EventArgs A_2)
		{
			Application.RemoveMessageFilter(this);
			if (this.a != null)
			{
				try
				{
					Timer timer = this.a;
					this.a = null;
					timer.Stop();
					timer.Dispose();
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x00066BB8 File Offset: 0x00064DB8
		bool IMessageFilter.PreFilterMessage(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 164)
			{
				if (msg != 6)
				{
					if (msg != 161 && msg != 164)
					{
						return false;
					}
				}
				else
				{
					if (this.a == null)
					{
						return false;
					}
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						if (this.a.TopLevelControl != null)
						{
							if (m.HWnd == this.a.TopLevelControl.Handle)
							{
								this.r();
							}
						}
						else if (this.a.Handle == m.HWnd)
						{
							this.r();
						}
						return false;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			else if (msg <= 513)
			{
				if (msg != 167 && msg != 513)
				{
					return false;
				}
			}
			else if (msg != 516 && msg != 519)
			{
				return false;
			}
			this.r();
			return false;
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x00066CAC File Offset: 0x00064EAC
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 161)
			{
				if (msg <= 28)
				{
					if (msg == 15)
					{
						this.a(m);
						return;
					}
					if (msg != 28)
					{
						goto IL_C4;
					}
				}
				else
				{
					switch (msg)
					{
					case 32:
						JNSC.c(JNSC.a(IntPtr.Zero, 32512U));
						return;
					case 33:
						m.Result = (IntPtr)3;
						return;
					default:
						if (msg == 132)
						{
							m.Result = new IntPtr(-1);
							return;
						}
						if (msg != 161)
						{
							goto IL_C4;
						}
						break;
					}
				}
			}
			else if (msg <= 513)
			{
				if (msg != 164 && msg != 167 && msg != 513)
				{
					goto IL_C4;
				}
			}
			else if (msg != 516 && msg != 519 && msg != 1025)
			{
				goto IL_C4;
			}
			this.r();
			return;
			IL_C4:
			base.WndProc(ref m);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00066D84 File Offset: 0x00064F84
		private void b(Point A_1)
		{
			Bitmap bitmap = new Bitmap(this.b.Width, this.b.Height, PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			Rectangle a_ = new Rectangle(0, 0, this.b.Width, this.b.Height);
			this.a(graphics, a_);
			IntPtr intPtr = JNSC.a(IntPtr.Zero);
			IntPtr intPtr2 = JNSC.b(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSC.b(intPtr2, hbitmap);
			JNSC.d d;
			d.a = A_1.X;
			d.b = A_1.Y;
			JNSC.d d2;
			d2.a = 0;
			d2.b = 0;
			JNSC.c c;
			c.a = this.b.Width;
			c.b = this.b.Height;
			JNSC.a a = default(JNSC.a);
			a.a = 0;
			a.c = (byte)this.c;
			a.b = 0;
			a.d = 1;
			JNSC.a(base.Handle, intPtr, ref d, ref c, intPtr2, ref d2, 0, ref a, 2);
			JNSC.b(intPtr2, a_2);
			JNSC.a(IntPtr.Zero, intPtr);
			JNSC.d(hbitmap);
			JNSC.a(intPtr2);
			graphics.Dispose();
			bitmap.Dispose();
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00066EDC File Offset: 0x000650DC
		protected void a(Message A_1)
		{
			JNSC.f f = default(JNSC.f);
			IntPtr a_ = JNSC.a(A_1.HWnd, ref f);
			JNSC.e e = default(JNSC.e);
			JNSC.a(A_1.HWnd, ref e);
			Rectangle a_2 = new Rectangle(0, 0, e.c - e.a, e.d - e.b);
			Graphics graphics = JNSW.a(a_);
			Bitmap bitmap = new Bitmap(a_2.Width, a_2.Height);
			Graphics graphics2 = Graphics.FromImage(bitmap);
			graphics2.TextRenderingHint = TextRenderingHint.AntiAlias;
			this.a(graphics2, a_2);
			graphics.DrawImageUnscaled(bitmap, 0, 0);
			graphics2.Dispose();
			bitmap.Dispose();
			graphics.Dispose();
			JNSC.a(A_1.HWnd, ref f);
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00066FA4 File Offset: 0x000651A4
		private void t()
		{
			this.b = new Timer();
			this.b.Tick += this.c;
			this.c = new Timer();
			this.c.Interval = 70;
			this.c.Tick += this.b;
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00067004 File Offset: 0x00065204
		private void b(object A_1, EventArgs A_2)
		{
			if (this.c + 80 < 255)
			{
				this.c += 80;
			}
			else
			{
				this.c = 255;
			}
			this.b(this.a);
			if (this.c >= 255)
			{
				this.c.Stop();
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00067061 File Offset: 0x00065261
		private void c(object A_1, EventArgs A_2)
		{
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.u();
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0006707C File Offset: 0x0006527C
		private void u()
		{
			if (!this.f)
			{
				this.p();
				if (this.o() > 0)
				{
					this.b.Interval = this.o();
					this.f = true;
					this.b.Start();
					return;
				}
			}
			else
			{
				this.r();
			}
		}

		// Token: 0x04000665 RID: 1637
		private Color a;

		// Token: 0x04000666 RID: 1638
		private Color b;

		// Token: 0x04000667 RID: 1639
		private Size a = Size.Empty;

		// Token: 0x04000668 RID: 1640
		private Bitmap a;

		// Token: 0x04000669 RID: 1641
		private Bitmap b;

		// Token: 0x0400066A RID: 1642
		private Bitmap c;

		// Token: 0x0400066B RID: 1643
		public bool a = true;

		// Token: 0x0400066C RID: 1644
		private Size b = Size.Empty;

		// Token: 0x0400066D RID: 1645
		private Font a;

		// Token: 0x0400066E RID: 1646
		public string a = global::a.a("");

		// Token: 0x0400066F RID: 1647
		private bool b;

		// Token: 0x04000670 RID: 1648
		private bool c = true;

		// Token: 0x04000671 RID: 1649
		private Point a = Point.Empty;

		// Token: 0x04000672 RID: 1650
		internal Control a;

		// Token: 0x04000673 RID: 1651
		private int a = 500;

		// Token: 0x04000674 RID: 1652
		private int b = 5000;

		// Token: 0x04000675 RID: 1653
		private Timer a;

		// Token: 0x04000676 RID: 1654
		private bool d;

		// Token: 0x04000677 RID: 1655
		public bool e;

		// Token: 0x04000678 RID: 1656
		private int c = 20;

		// Token: 0x04000679 RID: 1657
		private Timer b;

		// Token: 0x0400067A RID: 1658
		private Timer c;

		// Token: 0x0400067B RID: 1659
		private bool f;
	}
}
