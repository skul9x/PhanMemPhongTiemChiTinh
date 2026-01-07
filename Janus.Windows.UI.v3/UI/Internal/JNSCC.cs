using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x0200008A RID: 138
	internal class JNSCC : NativeWindow, IMessageFilter
	{
		// Token: 0x06001114 RID: 4372 RVA: 0x00065278 File Offset: 0x00063478
		internal JNSCC(Font font, JanusColorScheme colorScheme, bool useCompatibleTextRendering)
		{
			this.a(font);
			this.b(JNSBD.a(ColorName.Info, colorScheme));
			this.a(JNSBD.a(ColorName.InfoText, colorScheme));
			this.a = useCompatibleTextRendering;
			this.t();
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00065312 File Offset: 0x00063512
		public Color a()
		{
			if (this.a.IsEmpty)
			{
				return SystemColors.InfoText;
			}
			return this.a;
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0006532D File Offset: 0x0006352D
		public void a(Color A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x00065336 File Offset: 0x00063536
		public Color b()
		{
			if (this.b.IsEmpty)
			{
				return SystemColors.Info;
			}
			return this.b;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00065351 File Offset: 0x00063551
		public void b(Color A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0006535C File Offset: 0x0006355C
		private void a(Graphics A_1, Rectangle A_2)
		{
			if (this.c)
			{
				A_2.Width -= 4;
				A_2.Height -= 4;
			}
			A_2 = JNSBD.a(A_1, SystemPens.ControlDarkDark, A_2);
			Brush brush = new SolidBrush(this.b());
			A_1.FillRectangle(SystemBrushes.Info, A_2);
			JNSBW jnsbw = new JNSBW(!this.a);
			jnsbw.a(StringAlignment.Near);
			jnsbw.b(StringAlignment.Center);
			jnsbw.a(this.b);
			jnsbw.a(A_1, this.a, A_2, this.d(), this.a());
			brush.Dispose();
			A_2.Inflate(1, 1);
			if (this.c)
			{
				this.b(A_1, A_2);
			}
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x00065418 File Offset: 0x00063618
		private void b(Graphics A_1, Rectangle A_2)
		{
			Color color = Color.FromArgb(96, Color.Black);
			Color.FromArgb(16, Color.Black);
			Color color2 = Color.FromArgb(0, Color.Black);
			Rectangle rect;
			if (A_2.Height >= 4)
			{
				rect = new Rectangle(A_2.Right, A_2.Top + 4, 4, 4);
				A_1.DrawImageUnscaled(this.e(), rect);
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
				A_1.DrawImageUnscaled(this.f(), rect);
				rect = new Rectangle(A_2.Left + 8, A_2.Bottom, A_2.Width - 8, 4);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 90f);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
			rect = new Rectangle(A_2.Right, A_2.Bottom, 4, 4);
			A_1.DrawImageUnscaled(this.g(), rect);
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x00065554 File Offset: 0x00063754
		private Size c()
		{
			IntPtr intPtr = JNSBI.b(IntPtr.Zero);
			Graphics graphics = JNSBD.a(intPtr);
			JNSBW jnsbw = new JNSBW(!this.a);
			jnsbw.a(StringAlignment.Near);
			jnsbw.b(StringAlignment.Center);
			jnsbw.a(this.b);
			SizeF sizeF = jnsbw.a(graphics, this.a, this.d(), 100000);
			if ((double)sizeF.Width > (double)((float)((int)sizeF.Width)) + 0.5)
			{
				sizeF.Width = (float)((int)sizeF.Width + 1);
			}
			Size result = sizeF.ToSize();
			result.Height++;
			result.Width++;
			graphics.Dispose();
			JNSBI.b(IntPtr.Zero, intPtr);
			result.Width += 6;
			result.Height += 8;
			return result;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0006563D File Offset: 0x0006383D
		public Font d()
		{
			if (this.a == null)
			{
				return Control.DefaultFont;
			}
			return this.a;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00065653 File Offset: 0x00063853
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0006565C File Offset: 0x0006385C
		private Image e()
		{
			if (this.a == null)
			{
				this.i();
			}
			return this.a;
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00065672 File Offset: 0x00063872
		private Image f()
		{
			if (this.b == null)
			{
				this.h();
			}
			return this.b;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00065688 File Offset: 0x00063888
		private Image g()
		{
			if (this.c == null)
			{
				this.j();
			}
			return this.c;
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x000656A0 File Offset: 0x000638A0
		private void h()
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

		// Token: 0x06001122 RID: 4386 RVA: 0x000656FC File Offset: 0x000638FC
		private void i()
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

		// Token: 0x06001123 RID: 4387 RVA: 0x00065758 File Offset: 0x00063958
		private void j()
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

		// Token: 0x06001124 RID: 4388 RVA: 0x000657B8 File Offset: 0x000639B8
		private void a(Point A_1)
		{
			int num = A_1.X;
			int num2 = A_1.Y + 16;
			Rectangle workingArea = Screen.GetWorkingArea(A_1);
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

		// Token: 0x06001125 RID: 4389 RVA: 0x00065858 File Offset: 0x00063A58
		private void k()
		{
			this.c = JNSG.b();
			this.a.Size = this.c();
			if (this.a.IsEmpty)
			{
				this.a(Cursor.Position);
			}
			else
			{
				this.a(this.a);
			}
			CreateParams createParams = new CreateParams();
			createParams.X = this.a.X;
			createParams.Y = this.a.Y;
			createParams.Style = int.MinValue;
			createParams.Height = this.a.Height;
			createParams.Width = this.a.Width;
			createParams.Parent = IntPtr.Zero;
			createParams.ExStyle = 136;
			if (this.c)
			{
				createParams.ExStyle += 524288;
			}
			this.CreateHandle(createParams);
			JNSBI.a(base.Handle, 4);
			this.OnShown(EventArgs.Empty);
			if (this.c && this.d && this.c != null)
			{
				this.c.Start();
			}
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0006596E File Offset: 0x00063B6E
		public int l()
		{
			return this.a;
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x00065976 File Offset: 0x00063B76
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0006597F File Offset: 0x00063B7F
		public int m()
		{
			return this.b;
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x00065987 File Offset: 0x00063B87
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x00065990 File Offset: 0x00063B90
		public bool n()
		{
			return this.e;
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00065998 File Offset: 0x00063B98
		public void a(bool A_1)
		{
			this.e = A_1;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x000659A4 File Offset: 0x00063BA4
		public void a(string A_1, Control A_2)
		{
			if (this.g)
			{
				this.a = A_1;
				this.u();
				return;
			}
			this.g = true;
			this.b.Stop();
			this.a = A_2;
			this.a = A_1;
			if (this.a > 0)
			{
				this.b.Interval = this.a;
				this.b.Start();
				return;
			}
			this.u();
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x00065A14 File Offset: 0x00063C14
		private void o()
		{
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
			this.k();
			JNSBI.d(JNSBI.a(IntPtr.Zero, 32512U));
			this.f = true;
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x00065A70 File Offset: 0x00063C70
		public void a(string A_1)
		{
			this.a = A_1;
			this.a.Size = this.c();
			if (this.a.IsEmpty)
			{
				this.a(Cursor.Position);
			}
			else
			{
				this.a(this.a);
			}
			this.b(this.a.Location);
			this.OnShown(EventArgs.Empty);
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x00065AD8 File Offset: 0x00063CD8
		public void b(Point A_1)
		{
			this.c = 255;
			this.d = false;
			this.a.Location = A_1;
			JNSBI.a(base.Handle, IntPtr.Zero, A_1.X, A_1.Y, 0, 0, 529U);
			if (this.c)
			{
				this.s();
			}
			this.d = true;
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x00065B40 File Offset: 0x00063D40
		internal void p()
		{
			this.g = false;
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.c = 20;
			this.h = false;
			if (this.c != null)
			{
				this.c.Stop();
				if (this.c != null)
				{
					this.c.Dispose();
					this.c = null;
				}
			}
			if (this.f)
			{
				JNSBI.a(base.Handle, 0);
				this.DestroyHandle();
				this.a = new Timer();
				this.a.Tick += this.a;
				this.a.Interval = 10;
				this.a.Start();
				this.f = false;
			}
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x00065C00 File Offset: 0x00063E00
		internal void q()
		{
			this.g = false;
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
			this.h = false;
			if (this.f)
			{
				JNSBI.a(base.Handle, 0);
				this.DestroyHandle();
				SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
				securityPermission.Assert();
				try
				{
					Application.RemoveMessageFilter(this);
				}
				catch
				{
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (this.a != null)
				{
					this.a.Stop();
					if (this.a != null)
					{
						this.a.Dispose();
						this.a = null;
					}
				}
				this.f = false;
			}
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x00065D08 File Offset: 0x00063F08
		private void a(object A_1, EventArgs A_2)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.RemoveMessageFilter(this);
			}
			catch
			{
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (this.a != null)
			{
				Timer timer = this.a;
				this.a = null;
				timer.Stop();
				timer.Dispose();
			}
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x00065D74 File Offset: 0x00063F74
		internal bool r()
		{
			return this.f;
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x00065D7C File Offset: 0x00063F7C
		internal void b(bool A_1)
		{
			if (this.f != A_1)
			{
				if (A_1)
				{
					this.o();
					return;
				}
				this.p();
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x00065D98 File Offset: 0x00063F98
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 1025)
			{
				this.p();
				return;
			}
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
						goto IL_DC;
					}
					this.p();
					return;
				}
				else
				{
					switch (msg)
					{
					case 32:
						JNSBI.d(JNSBI.a(IntPtr.Zero, 32512U));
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
							goto IL_DC;
						}
						break;
					}
				}
			}
			else if (msg <= 167)
			{
				if (msg != 164 && msg != 167)
				{
					goto IL_DC;
				}
			}
			else if (msg != 513 && msg != 516 && msg != 519)
			{
				goto IL_DC;
			}
			this.p();
			return;
			IL_DC:
			base.WndProc(ref m);
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x00065E88 File Offset: 0x00064088
		private void s()
		{
			Bitmap bitmap = new Bitmap(this.a.Width, this.a.Height, PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			Rectangle a_ = new Rectangle(0, 0, this.a.Width, this.a.Height);
			if (!this.a)
			{
				graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			}
			this.a(graphics, a_);
			IntPtr intPtr = JNSBI.b(IntPtr.Zero);
			IntPtr intPtr2 = JNSBI.c(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSBI.a(intPtr2, hbitmap);
			JNSBI.j j;
			j.a = this.a.X;
			j.b = this.a.Y;
			JNSBI.j j2;
			j2.a = 0;
			j2.b = 0;
			JNSBI.a a;
			a.a = this.a.Width;
			a.b = this.a.Height;
			JNSBI.f f = default(JNSBI.f);
			f.a = 0;
			f.c = (byte)this.c;
			f.b = 0;
			f.d = 1;
			JNSBI.a(base.Handle, intPtr, ref j, ref a, intPtr2, ref j2, 0, ref f, 2);
			JNSBI.a(intPtr2, a_2);
			JNSBI.b(IntPtr.Zero, intPtr);
			JNSBI.a(hbitmap);
			JNSBI.b(intPtr2);
			graphics.Dispose();
			bitmap.Dispose();
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00065FF0 File Offset: 0x000641F0
		protected void a(Message A_1)
		{
			JNSBI.g g = default(JNSBI.g);
			IntPtr a_ = JNSBI.a(A_1.HWnd, ref g);
			JNSBI.h h = default(JNSBI.h);
			JNSBI.a(A_1.HWnd, ref h);
			Rectangle a_2 = new Rectangle(0, 0, h.c - h.a, h.d - h.b);
			Graphics graphics = JNSBD.a(a_);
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
			JNSBI.a(A_1.HWnd, ref g);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x000660C0 File Offset: 0x000642C0
		private void t()
		{
			this.b = new Timer();
			this.b.Tick += this.c;
			this.c = new Timer();
			this.c.Interval = 70;
			this.c.Tick += this.b;
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00066120 File Offset: 0x00064320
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
			this.s();
			if (this.c >= 255)
			{
				this.c.Stop();
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00066177 File Offset: 0x00064377
		private void c(object A_1, EventArgs A_2)
		{
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.u();
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x00066194 File Offset: 0x00064394
		private void u()
		{
			if (!this.h)
			{
				this.o();
				if (!this.n())
				{
					this.b.Interval = this.m();
					this.h = true;
					this.b.Start();
					return;
				}
			}
			else
			{
				this.p();
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x000661E4 File Offset: 0x000643E4
		bool IMessageFilter.PreFilterMessage(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 6)
			{
				switch (msg)
				{
				case 161:
				case 163:
				case 164:
				case 166:
				case 167:
				case 169:
					break;
				case 162:
				case 165:
				case 168:
					return false;
				default:
					switch (msg)
					{
					case 513:
					case 515:
					case 516:
					case 518:
					case 519:
					case 521:
						break;
					case 514:
					case 517:
					case 520:
						return false;
					default:
						return false;
					}
					break;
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
							this.p();
						}
					}
					else if (this.a.Handle == m.HWnd)
					{
						this.p();
					}
					return false;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			this.p();
			return false;
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x000662E4 File Offset: 0x000644E4
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x000662FD File Offset: 0x000644FD
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00066316 File Offset: 0x00064516
		protected virtual void OnShown(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x04000648 RID: 1608
		private bool a;

		// Token: 0x04000649 RID: 1609
		public bool b = true;

		// Token: 0x0400064A RID: 1610
		private Color a;

		// Token: 0x0400064B RID: 1611
		private Color b;

		// Token: 0x0400064C RID: 1612
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400064D RID: 1613
		private Font a;

		// Token: 0x0400064E RID: 1614
		private Bitmap a;

		// Token: 0x0400064F RID: 1615
		private Bitmap b;

		// Token: 0x04000650 RID: 1616
		private Bitmap c;

		// Token: 0x04000651 RID: 1617
		public string a = global::a.a("");

		// Token: 0x04000652 RID: 1618
		private bool c;

		// Token: 0x04000653 RID: 1619
		private bool d = true;

		// Token: 0x04000654 RID: 1620
		public Point a = Point.Empty;

		// Token: 0x04000655 RID: 1621
		internal Control a;

		// Token: 0x04000656 RID: 1622
		private int a = 500;

		// Token: 0x04000657 RID: 1623
		private int b = 5000;

		// Token: 0x04000658 RID: 1624
		private bool e = true;

		// Token: 0x04000659 RID: 1625
		private Timer a;

		// Token: 0x0400065A RID: 1626
		private bool f;

		// Token: 0x0400065B RID: 1627
		public bool g;

		// Token: 0x0400065C RID: 1628
		private int c = 20;

		// Token: 0x0400065D RID: 1629
		private Timer b;

		// Token: 0x0400065E RID: 1630
		private Timer c;

		// Token: 0x0400065F RID: 1631
		private bool h;

		// Token: 0x04000660 RID: 1632
		private EventHandler a;
	}
}
