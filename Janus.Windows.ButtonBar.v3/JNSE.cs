using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000014 RID: 20
	internal class JNSE : NativeWindow, IMessageFilter
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x00016410 File Offset: 0x00014610
		internal JNSE(Font font, bool useCompatibleTextRendering)
		{
			this.a = font;
			this.a = useCompatibleTextRendering;
			this.s();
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

		// Token: 0x060002E3 RID: 739 RVA: 0x000164B4 File Offset: 0x000146B4
		public Color a()
		{
			if (this.a.IsEmpty)
			{
				return SystemColors.InfoText;
			}
			return this.a;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000164CF File Offset: 0x000146CF
		public void a(Color A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000164D8 File Offset: 0x000146D8
		public Color b()
		{
			if (this.b.IsEmpty)
			{
				return SystemColors.Info;
			}
			return this.b;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000164F3 File Offset: 0x000146F3
		public void b(Color A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000164FC File Offset: 0x000146FC
		private Image c()
		{
			if (this.a == null)
			{
				this.g();
			}
			return this.a;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00016512 File Offset: 0x00014712
		private Image d()
		{
			if (this.b == null)
			{
				this.f();
			}
			return this.b;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00016528 File Offset: 0x00014728
		private Image e()
		{
			if (this.c == null)
			{
				this.h();
			}
			return this.c;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00016540 File Offset: 0x00014740
		private void f()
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

		// Token: 0x060002EB RID: 747 RVA: 0x0001659C File Offset: 0x0001479C
		private void g()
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

		// Token: 0x060002EC RID: 748 RVA: 0x000165F8 File Offset: 0x000147F8
		private void h()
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

		// Token: 0x060002ED RID: 749 RVA: 0x00016658 File Offset: 0x00014858
		private void a(Graphics A_1, Rectangle A_2)
		{
			JNSI jnsi = new JNSI(!this.a);
			if (this.c)
			{
				A_2.Width -= 4;
				A_2.Height -= 4;
			}
			Brush brush = new SolidBrush(this.b());
			A_2 = JNSJ.a(A_1, SystemPens.ControlDarkDark, A_2);
			jnsi.a(StringAlignment.Near);
			jnsi.b(StringAlignment.Center);
			jnsi.a(this.b);
			A_1.FillRectangle(brush, A_2);
			jnsi.a(A_1, this.a, A_2, this.j(), this.a());
			brush.Dispose();
			A_2.Inflate(1, 1);
			jnsi.c();
			if (this.c)
			{
				this.b(A_1, A_2);
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00016718 File Offset: 0x00014918
		private void b(Graphics A_1, Rectangle A_2)
		{
			Color color = Color.FromArgb(96, Color.Black);
			Color.FromArgb(16, Color.Black);
			Color color2 = Color.FromArgb(0, Color.Black);
			Rectangle rect;
			if (A_2.Height >= 4)
			{
				rect = new Rectangle(A_2.Right, A_2.Top + 4, 4, 4);
				A_1.DrawImageUnscaled(this.c(), rect);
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
				A_1.DrawImageUnscaled(this.d(), rect);
				rect = new Rectangle(A_2.Left + 8, A_2.Bottom, A_2.Width - 8, 4);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 90f);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
			rect = new Rectangle(A_2.Right, A_2.Bottom, 4, 4);
			A_1.DrawImageUnscaled(this.e(), rect);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00016854 File Offset: 0x00014A54
		private Size i()
		{
			JNSI jnsi = new JNSI(!this.a);
			jnsi.a(true);
			IntPtr intPtr = JNSO.c(IntPtr.Zero);
			Graphics graphics = JNSJ.a(intPtr);
			this.a = jnsi.a(graphics, this.a, this.j(), 10000).ToSize();
			this.a.Height = this.a.Height + 1;
			this.a.Width = this.a.Width + 1;
			graphics.Dispose();
			JNSO.a(IntPtr.Zero, intPtr);
			this.a.Width = this.a.Width + 6;
			this.a.Height = this.a.Height + 8;
			jnsi.c();
			return this.a;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00016919 File Offset: 0x00014B19
		public Font j()
		{
			if (this.a == null)
			{
				return Control.DefaultFont;
			}
			return this.a;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0001692F File Offset: 0x00014B2F
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00016938 File Offset: 0x00014B38
		private void k()
		{
			int num = this.a.X;
			int num2 = this.a.Y;
			Rectangle workingArea = Screen.GetWorkingArea(new Point(num, num2));
			if (num + this.a.Width > workingArea.Right)
			{
				num = workingArea.Right - this.a.Width;
			}
			if (num < workingArea.X)
			{
				num = workingArea.X;
			}
			if (num2 + this.a.Height > workingArea.Bottom)
			{
				num2 -= this.a.Height;
			}
			this.a.X = num;
			this.a.Y = num2;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000169E4 File Offset: 0x00014BE4
		private void l()
		{
			this.c = OSFeature.Feature.IsPresent(OSFeature.LayeredWindows);
			Size size = this.i();
			this.k();
			Point point = this.a;
			CreateParams createParams = new CreateParams();
			createParams.X = point.X;
			createParams.Y = point.Y;
			createParams.Height = size.Height;
			createParams.Width = size.Width;
			createParams.Parent = IntPtr.Zero;
			createParams.Style = int.MinValue;
			createParams.ExStyle = 136;
			if (this.c)
			{
				createParams.ExStyle += 524288;
			}
			this.CreateHandle(createParams);
			JNSO.a(base.Handle, 4);
			if (this.c && this.d && this.c != null)
			{
				this.c.Start();
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00016AC8 File Offset: 0x00014CC8
		public void a(string A_1, Control A_2)
		{
			Point position = Cursor.Position;
			position.Y += 16;
			this.a(A_1, position, A_2);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00016AF4 File Offset: 0x00014CF4
		public int m()
		{
			return this.a;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00016AFC File Offset: 0x00014CFC
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00016B05 File Offset: 0x00014D05
		public int n()
		{
			return this.b;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00016B0D File Offset: 0x00014D0D
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00016B18 File Offset: 0x00014D18
		public void a(string A_1, Point A_2, Control A_3)
		{
			this.f = true;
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
			this.t();
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00016B78 File Offset: 0x00014D78
		private void o()
		{
			this.l();
			JNSO.d(JNSO.a(IntPtr.Zero, 32512U));
			this.e = true;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00016B9C File Offset: 0x00014D9C
		public void p()
		{
			Point position = Cursor.Position;
			position.Y += 16;
			this.a(position);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00016BC8 File Offset: 0x00014DC8
		public void a(Point A_1)
		{
			this.c = 255;
			this.d = false;
			if (base.Handle.Equals(IntPtr.Zero) || !this.e)
			{
				this.b.Stop();
				this.a = A_1;
				this.o();
				return;
			}
			if (A_1.Equals(this.a))
			{
				return;
			}
			this.a = A_1;
			JNSO.a(base.Handle, IntPtr.Zero, A_1.X, A_1.Y, 0, 0, 529);
			if (this.c)
			{
				this.b(this.a);
			}
			this.d = true;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00016C8C File Offset: 0x00014E8C
		internal void q()
		{
			this.f = false;
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.c = 20;
			this.g = false;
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
			if (this.e)
			{
				JNSO.a(base.Handle, 0);
				this.DestroyHandle();
			}
			this.a = new Timer();
			this.a.Tick += this.a;
			this.a.Interval = 10;
			this.a.Start();
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00016D54 File Offset: 0x00014F54
		internal void r()
		{
			this.f = false;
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
			this.g = false;
			if (this.e)
			{
				JNSO.a(base.Handle, 0);
				this.DestroyHandle();
				Application.RemoveMessageFilter(this);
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

		// Token: 0x060002FF RID: 767 RVA: 0x00016E2C File Offset: 0x0001502C
		private void a(object A_1, EventArgs A_2)
		{
			Application.RemoveMessageFilter(this);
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

		// Token: 0x06000300 RID: 768 RVA: 0x00016E7C File Offset: 0x0001507C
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
								this.q();
							}
						}
						else if (this.a.Handle == m.HWnd)
						{
							this.q();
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
			this.q();
			return false;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00016F70 File Offset: 0x00015170
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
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
						JNSO.d(JNSO.a(IntPtr.Zero, 32512U));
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
			this.q();
			return;
			IL_C4:
			base.WndProc(ref m);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00017048 File Offset: 0x00015248
		private void b(Point A_1)
		{
			Bitmap bitmap = new Bitmap(this.a.Width, this.a.Height, PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			if (!this.a)
			{
				graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			}
			Rectangle a_ = new Rectangle(0, 0, this.a.Width, this.a.Height);
			this.a(graphics, a_);
			IntPtr intPtr = JNSO.c(IntPtr.Zero);
			IntPtr intPtr2 = JNSO.e(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSO.b(intPtr2, hbitmap);
			JNSO.a a;
			a.a = A_1.X;
			a.b = A_1.Y;
			JNSO.a a2;
			a2.a = 0;
			a2.b = 0;
			JNSO.b b;
			b.a = this.a.Width;
			b.b = this.a.Height;
			JNSO.e e = default(JNSO.e);
			e.a = 0;
			e.c = (byte)this.c;
			e.b = 0;
			e.d = 1;
			JNSO.a(base.Handle, intPtr, ref a, ref b, intPtr2, ref a2, 0, ref e, 2);
			JNSO.b(intPtr2, a_2);
			JNSO.a(IntPtr.Zero, intPtr);
			JNSO.b(hbitmap);
			JNSO.a(intPtr2);
			graphics.Dispose();
			bitmap.Dispose();
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000171A8 File Offset: 0x000153A8
		protected void a(Message A_1)
		{
			JNSO.d d = default(JNSO.d);
			IntPtr a_ = JNSO.a(A_1.HWnd, ref d);
			JNSO.c c = default(JNSO.c);
			JNSO.a(A_1.HWnd, ref c);
			Rectangle a_2 = new Rectangle(0, 0, c.c - c.a, c.d - c.b);
			Graphics graphics = JNSJ.a(a_);
			Bitmap bitmap = new Bitmap(a_2.Width, a_2.Height);
			Graphics graphics2 = Graphics.FromImage(bitmap);
			if (!this.a)
			{
				graphics2.TextRenderingHint = TextRenderingHint.AntiAlias;
			}
			this.a(graphics2, a_2);
			graphics.DrawImageUnscaled(bitmap, 0, 0);
			graphics2.Dispose();
			bitmap.Dispose();
			graphics.Dispose();
			JNSO.a(A_1.HWnd, ref d);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00017278 File Offset: 0x00015478
		private void s()
		{
			this.b = new Timer();
			this.b.Tick += this.c;
			this.c = new Timer();
			this.c.Interval = 70;
			this.c.Tick += this.b;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000172D8 File Offset: 0x000154D8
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

		// Token: 0x06000306 RID: 774 RVA: 0x00017335 File Offset: 0x00015535
		private void c(object A_1, EventArgs A_2)
		{
			this.b.Stop();
			this.t();
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00017348 File Offset: 0x00015548
		private void t()
		{
			if (!this.g)
			{
				this.o();
				if (this.n() > 0)
				{
					this.b.Interval = this.n();
					this.g = true;
					this.b.Start();
					return;
				}
			}
			else
			{
				this.q();
			}
		}

		// Token: 0x04000125 RID: 293
		private bool a;

		// Token: 0x04000126 RID: 294
		private Color a;

		// Token: 0x04000127 RID: 295
		private Color b;

		// Token: 0x04000128 RID: 296
		private Bitmap a;

		// Token: 0x04000129 RID: 297
		private Bitmap b;

		// Token: 0x0400012A RID: 298
		private Bitmap c;

		// Token: 0x0400012B RID: 299
		public bool b = true;

		// Token: 0x0400012C RID: 300
		private Size a = Size.Empty;

		// Token: 0x0400012D RID: 301
		private Font a;

		// Token: 0x0400012E RID: 302
		public string a = global::a.a("");

		// Token: 0x0400012F RID: 303
		private bool c;

		// Token: 0x04000130 RID: 304
		private bool d = true;

		// Token: 0x04000131 RID: 305
		private Point a = Point.Empty;

		// Token: 0x04000132 RID: 306
		internal Control a;

		// Token: 0x04000133 RID: 307
		private int a = 500;

		// Token: 0x04000134 RID: 308
		private int b = 5000;

		// Token: 0x04000135 RID: 309
		private Timer a;

		// Token: 0x04000136 RID: 310
		private bool e;

		// Token: 0x04000137 RID: 311
		public bool f;

		// Token: 0x04000138 RID: 312
		private int c = 20;

		// Token: 0x04000139 RID: 313
		private Timer b;

		// Token: 0x0400013A RID: 314
		private Timer c;

		// Token: 0x0400013B RID: 315
		private bool g;
	}
}
