using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200009C RID: 156
	internal class JNSAC : NativeWindow, IMessageFilter
	{
		// Token: 0x06000B28 RID: 2856 RVA: 0x00045124 File Offset: 0x00043324
		internal JNSAC(bool useCompatibleTextRendering)
		{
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

		// Token: 0x06000B29 RID: 2857 RVA: 0x000451C4 File Offset: 0x000433C4
		public Color a()
		{
			if (this.a.IsEmpty)
			{
				return SystemColors.InfoText;
			}
			return this.a;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x000451DF File Offset: 0x000433DF
		public void a(Color A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000451E8 File Offset: 0x000433E8
		public Color b()
		{
			if (this.b.IsEmpty)
			{
				return SystemColors.Info;
			}
			return this.b;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00045203 File Offset: 0x00043403
		public void b(Color A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0004520C File Offset: 0x0004340C
		private Image c()
		{
			if (this.a == null)
			{
				this.g();
			}
			return this.a;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00045222 File Offset: 0x00043422
		private Image d()
		{
			if (this.b == null)
			{
				this.f();
			}
			return this.b;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00045238 File Offset: 0x00043438
		private Image e()
		{
			if (this.c == null)
			{
				this.h();
			}
			return this.c;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00045250 File Offset: 0x00043450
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

		// Token: 0x06000B31 RID: 2865 RVA: 0x000452AC File Offset: 0x000434AC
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

		// Token: 0x06000B32 RID: 2866 RVA: 0x00045308 File Offset: 0x00043508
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

		// Token: 0x06000B33 RID: 2867 RVA: 0x00045368 File Offset: 0x00043568
		private void a(Graphics A_1, Rectangle A_2)
		{
			JNSE jnse = new JNSE(!this.a);
			if (this.c)
			{
				A_2.Width -= 4;
				A_2.Height -= 4;
			}
			Brush brush = new SolidBrush(this.b());
			A_2 = JNSAP.a(A_1, SystemPens.ControlDarkDark, A_2);
			jnse.a(StringAlignment.Near);
			jnse.b(StringAlignment.Center);
			jnse.a(this.b);
			A_1.FillRectangle(brush, A_2);
			jnse.a(A_1, this.a, A_2, this.j(), this.a());
			brush.Dispose();
			A_2.Inflate(1, 1);
			jnse.c();
			if (this.c)
			{
				this.b(A_1, A_2);
			}
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00045428 File Offset: 0x00043628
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

		// Token: 0x06000B35 RID: 2869 RVA: 0x00045564 File Offset: 0x00043764
		private Size i()
		{
			JNSE jnse = new JNSE(!this.a);
			jnse.a(true);
			IntPtr intPtr = JNSO.b(IntPtr.Zero);
			Graphics graphics = JNSAP.a(intPtr);
			this.a = jnse.a(graphics, this.a, this.j(), 10000).ToSize();
			this.a.Height = this.a.Height + 1;
			this.a.Width = this.a.Width + 1;
			graphics.Dispose();
			JNSO.a(IntPtr.Zero, intPtr);
			this.a.Width = this.a.Width + 6;
			this.a.Height = this.a.Height + 8;
			jnse.c();
			return this.a;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00045629 File Offset: 0x00043829
		public Font j()
		{
			if (this.a == null)
			{
				return Control.DefaultFont;
			}
			return this.a;
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0004563F File Offset: 0x0004383F
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x00045648 File Offset: 0x00043848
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

		// Token: 0x06000B39 RID: 2873 RVA: 0x000456F4 File Offset: 0x000438F4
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

		// Token: 0x06000B3A RID: 2874 RVA: 0x000457D8 File Offset: 0x000439D8
		public void a(string A_1, Control A_2)
		{
			Point position = Cursor.Position;
			position.Y += 16;
			this.a(A_1, position, A_2);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00045804 File Offset: 0x00043A04
		public int m()
		{
			return this.a;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0004580C File Offset: 0x00043A0C
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00045815 File Offset: 0x00043A15
		public int n()
		{
			return this.b;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0004581D File Offset: 0x00043A1D
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00045828 File Offset: 0x00043A28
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

		// Token: 0x06000B40 RID: 2880 RVA: 0x00045888 File Offset: 0x00043A88
		private void o()
		{
			this.l();
			JNSO.d(JNSO.a(IntPtr.Zero, 32512U));
			this.e = true;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x000458AC File Offset: 0x00043AAC
		public void p()
		{
			Point position = Cursor.Position;
			position.Y += 16;
			this.a(position);
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x000458D8 File Offset: 0x00043AD8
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

		// Token: 0x06000B43 RID: 2883 RVA: 0x0004599C File Offset: 0x00043B9C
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

		// Token: 0x06000B44 RID: 2884 RVA: 0x00045A64 File Offset: 0x00043C64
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

		// Token: 0x06000B45 RID: 2885 RVA: 0x00045B3C File Offset: 0x00043D3C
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

		// Token: 0x06000B46 RID: 2886 RVA: 0x00045B8C File Offset: 0x00043D8C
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

		// Token: 0x06000B47 RID: 2887 RVA: 0x00045C80 File Offset: 0x00043E80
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

		// Token: 0x06000B48 RID: 2888 RVA: 0x00045D58 File Offset: 0x00043F58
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
			IntPtr intPtr = JNSO.b(IntPtr.Zero);
			IntPtr intPtr2 = JNSO.c(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSO.b(intPtr2, hbitmap);
			JNSO.g g;
			g.a = A_1.X;
			g.b = A_1.Y;
			JNSO.g g2;
			g2.a = 0;
			g2.b = 0;
			JNSO.f f;
			f.a = this.a.Width;
			f.b = this.a.Height;
			JNSO.b b = default(JNSO.b);
			b.a = 0;
			b.c = (byte)this.c;
			b.b = 0;
			b.d = 1;
			JNSO.a(base.Handle, intPtr, ref g, ref f, intPtr2, ref g2, 0, ref b, 2);
			JNSO.b(intPtr2, a_2);
			JNSO.a(IntPtr.Zero, intPtr);
			JNSO.e(hbitmap);
			JNSO.a(intPtr2);
			graphics.Dispose();
			bitmap.Dispose();
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00045EB8 File Offset: 0x000440B8
		protected void a(Message A_1)
		{
			JNSO.a a = default(JNSO.a);
			IntPtr a_ = JNSO.a(A_1.HWnd, ref a);
			JNSO.c c = default(JNSO.c);
			JNSO.a(A_1.HWnd, ref c);
			Rectangle a_2 = new Rectangle(0, 0, c.c - c.a, c.d - c.b);
			Graphics graphics = JNSAP.a(a_);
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
			JNSO.a(A_1.HWnd, ref a);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00045F88 File Offset: 0x00044188
		private void s()
		{
			this.b = new Timer();
			this.b.Tick += this.c;
			this.c = new Timer();
			this.c.Interval = 70;
			this.c.Tick += this.b;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00045FE8 File Offset: 0x000441E8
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

		// Token: 0x06000B4C RID: 2892 RVA: 0x00046045 File Offset: 0x00044245
		private void c(object A_1, EventArgs A_2)
		{
			this.b.Stop();
			this.t();
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00046058 File Offset: 0x00044258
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

		// Token: 0x04000540 RID: 1344
		private bool a;

		// Token: 0x04000541 RID: 1345
		private Color a;

		// Token: 0x04000542 RID: 1346
		private Color b;

		// Token: 0x04000543 RID: 1347
		private Bitmap a;

		// Token: 0x04000544 RID: 1348
		private Bitmap b;

		// Token: 0x04000545 RID: 1349
		private Bitmap c;

		// Token: 0x04000546 RID: 1350
		public bool b = true;

		// Token: 0x04000547 RID: 1351
		private Size a = Size.Empty;

		// Token: 0x04000548 RID: 1352
		private Font a;

		// Token: 0x04000549 RID: 1353
		public string a = global::a.a("");

		// Token: 0x0400054A RID: 1354
		private bool c;

		// Token: 0x0400054B RID: 1355
		private bool d = true;

		// Token: 0x0400054C RID: 1356
		private Point a = Point.Empty;

		// Token: 0x0400054D RID: 1357
		internal Control a;

		// Token: 0x0400054E RID: 1358
		private int a = 500;

		// Token: 0x0400054F RID: 1359
		private int b = 5000;

		// Token: 0x04000550 RID: 1360
		private Timer a;

		// Token: 0x04000551 RID: 1361
		private bool e;

		// Token: 0x04000552 RID: 1362
		public bool f;

		// Token: 0x04000553 RID: 1363
		private int c = 20;

		// Token: 0x04000554 RID: 1364
		private Timer b;

		// Token: 0x04000555 RID: 1365
		private Timer c;

		// Token: 0x04000556 RID: 1366
		private bool g;
	}
}
