using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000003 RID: 3
	internal class JNSEG : NativeWindow
	{
		// Token: 0x06000003 RID: 3 RVA: 0x0000220C File Offset: 0x0000040C
		internal JNSEG(Control control, bool useCompatibleTextRendering)
		{
			this.a = useCompatibleTextRendering;
			this.a = control;
			this.s();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002294 File Offset: 0x00000494
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000229C File Offset: 0x0000049C
		internal void a(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000022A5 File Offset: 0x000004A5
		internal bool b()
		{
			return this.c;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022AD File Offset: 0x000004AD
		internal void b(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022B6 File Offset: 0x000004B6
		internal string c()
		{
			return this.a;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022BE File Offset: 0x000004BE
		internal void a(string A_1)
		{
			if (this.a != A_1)
			{
				this.r();
				this.a = A_1;
				if (this.a != null && this.a.Length > 0)
				{
					this.l();
				}
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022F7 File Offset: 0x000004F7
		public Size d()
		{
			return this.a;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022FF File Offset: 0x000004FF
		public void a(Size A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002316 File Offset: 0x00000516
		private void e()
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002318 File Offset: 0x00000518
		internal JanusColorScheme f()
		{
			return this.a;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002320 File Offset: 0x00000520
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000232C File Offset: 0x0000052C
		private void a(Graphics A_1, Rectangle A_2)
		{
			JNSCC jnscc = new JNSCC(false);
			if (this.d)
			{
				A_2.Width -= 4;
				A_2.Height -= 4;
			}
			A_2 = JNSDI.a(A_1, SystemPens.ControlDarkDark, A_2);
			jnscc.a(StringAlignment.Near);
			jnscc.b(StringAlignment.Center);
			jnscc.b(this.b);
			if (this.a == null)
			{
				A_1.FillRectangle(SystemBrushes.Info, A_2);
			}
			else
			{
				Brush brush = new SolidBrush(this.a.InfoColor);
				A_1.FillRectangle(brush, A_2);
				brush.Dispose();
			}
			Brush brush2;
			if (this.a == null)
			{
				brush2 = new SolidBrush(SystemColors.InfoText);
			}
			else
			{
				brush2 = new SolidBrush(this.a.InfoTextColor);
			}
			if (!JNSDI.b(this.a))
			{
				jnscc.a(A_1, JNSDI.a(this.a), A_2, this.h(), brush2);
			}
			else
			{
				jnscc.a(A_1, this.a, A_2, this.h(), brush2);
			}
			brush2.Dispose();
			jnscc.c();
			A_2.Inflate(1, 1);
			if (this.d)
			{
				this.b(A_1, A_2);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000244C File Offset: 0x0000064C
		private Size g()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				JNSCC jnscc = new JNSCC(false);
				jnscc.b(this.b);
				this.b = this.a;
				if (this.b.Width == 0)
				{
					IntPtr intPtr = JNSDB.c(IntPtr.Zero);
					Graphics graphics = Graphics.FromHdc(intPtr);
					if (!JNSDI.b(this.a))
					{
						this.b = jnscc.a(graphics, JNSDI.a(this.a), this.a, 0).ToSize();
					}
					else
					{
						this.b = jnscc.a(graphics, this.a, this.h(), 0).ToSize();
					}
					this.b.Height = this.b.Height + 1;
					this.b.Width = this.b.Width + 1;
					graphics.Dispose();
					JNSDB.a(IntPtr.Zero, intPtr);
				}
				else if (this.b.Height == 0)
				{
					IntPtr intPtr2 = JNSDB.c(IntPtr.Zero);
					Graphics graphics2 = Graphics.FromHdc(intPtr2);
					this.b.Height = (int)jnscc.a(graphics2, this.a, this.h(), this.b.Width).Height + 1;
					graphics2.Dispose();
					JNSDB.a(IntPtr.Zero, intPtr2);
				}
				this.b.Width = this.b.Width + 6;
				this.b.Height = this.b.Height + 8;
				Rectangle virtualScreen = SystemInformation.VirtualScreen;
				if (this.b.Width > virtualScreen.Width)
				{
					this.b.Width = virtualScreen.Width;
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return this.b;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002624 File Offset: 0x00000824
		public Font h()
		{
			if (this.a == null)
			{
				return this.a.Font;
			}
			return this.a;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002640 File Offset: 0x00000840
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000264C File Offset: 0x0000084C
		private void i()
		{
			int num = this.a.X;
			int num2 = this.a.Y;
			Rectangle virtualScreen = SystemInformation.VirtualScreen;
			if (num + this.b.Width > virtualScreen.Right)
			{
				num = virtualScreen.Right - this.b.Width;
			}
			if (num < virtualScreen.X)
			{
				num = virtualScreen.X;
			}
			if (num2 + this.b.Height > virtualScreen.Bottom)
			{
				num2 -= this.b.Height;
			}
			this.a.X = num;
			this.a.Y = num2;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026F0 File Offset: 0x000008F0
		private void j()
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (!this.b.IsEmpty)
				{
					this.a = this.b;
				}
				else if (this.c || this.a.IsEmpty)
				{
					this.a = Cursor.Position;
					this.a.Y = this.a.Y + 20;
				}
				this.d = OSFeature.Feature.IsPresent(OSFeature.LayeredWindows);
				Size size = this.g();
				this.i();
				Point point = this.a;
				CreateParams createParams = new CreateParams();
				createParams.X = point.X;
				createParams.Y = point.Y;
				createParams.Height = size.Height;
				createParams.Width = size.Width;
				createParams.Parent = IntPtr.Zero;
				createParams.Style = int.MinValue;
				createParams.ExStyle = 136;
				if (this.d)
				{
					createParams.ExStyle |= 524288;
				}
				this.CreateHandle(createParams);
				JNSDB.b(base.Handle, 4);
				if (this.d && this.e)
				{
					this.t();
					this.c.Start();
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002850 File Offset: 0x00000A50
		internal bool k()
		{
			return this.f;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002858 File Offset: 0x00000A58
		internal void c(bool A_1)
		{
			if (this.f != A_1)
			{
				if (A_1)
				{
					this.o();
					return;
				}
				this.q();
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002873 File Offset: 0x00000A73
		public void l()
		{
			this.b(this.a);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002881 File Offset: 0x00000A81
		public void b(string A_1)
		{
			this.a(A_1, Point.Empty);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000288F File Offset: 0x00000A8F
		public int m()
		{
			return this.a;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002897 File Offset: 0x00000A97
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000028A0 File Offset: 0x00000AA0
		public int n()
		{
			return this.b;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000028A8 File Offset: 0x00000AA8
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000028B4 File Offset: 0x00000AB4
		public void a(string A_1, Point A_2)
		{
			this.b.Stop();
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

		// Token: 0x0600001E RID: 30 RVA: 0x00002908 File Offset: 0x00000B08
		private void o()
		{
			if (this.a == null || this.a.Length == 0)
			{
				return;
			}
			if (this.a != null)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				Control control = null;
				try
				{
					control = this.a.TopLevelControl;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (control != null && !control.ContainsFocus)
				{
					return;
				}
			}
			this.a = new JNSA(this);
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.AddMessageFilter(this.a);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			this.j();
			JNSDB.e(JNSDB.a(IntPtr.Zero, 32512U));
			this.f = true;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000029CC File Offset: 0x00000BCC
		public void p()
		{
			Point position = Cursor.Position;
			position.Y += 16;
			this.a(position);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000029F8 File Offset: 0x00000BF8
		public void a(Point A_1)
		{
			this.c = 255;
			this.e = false;
			if (base.Handle.Equals(IntPtr.Zero) || !this.f)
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
			JNSDB.a(base.Handle, IntPtr.Zero, A_1.X, A_1.Y, 0, 0, 529);
			if (this.d)
			{
				this.b(this.a);
			}
			this.e = true;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002ABC File Offset: 0x00000CBC
		internal void q()
		{
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.c = 20;
			this.g = false;
			if (this.c != null)
			{
				this.c.Stop();
				this.c.Dispose();
				this.c = null;
			}
			if (this.f)
			{
				JNSDB.b(base.Handle, 0);
				this.DestroyHandle();
				this.a = new Timer();
				this.a.Tick += this.a;
				this.a.Interval = 10;
				this.a.Start();
				this.f = false;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B6C File Offset: 0x00000D6C
		internal void r()
		{
			if (this.c != null)
			{
				this.c.Stop();
				this.c.Dispose();
				this.c = null;
			}
			this.c = 20;
			this.g = false;
			if (this.f)
			{
				JNSDB.b(base.Handle, 0);
				this.DestroyHandle();
				Application.RemoveMessageFilter(this.a);
				this.a = null;
				if (this.a != null)
				{
					this.a.Stop();
					this.a.Dispose();
					this.a = null;
				}
				this.f = false;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002C06 File Offset: 0x00000E06
		private void a(object A_1, EventArgs A_2)
		{
			Application.RemoveMessageFilter(this.a);
			this.a = null;
			this.a.Stop();
			this.a.Dispose();
			this.a = null;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002C38 File Offset: 0x00000E38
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
						goto IL_C8;
					}
					this.r();
					return;
				}
				else
				{
					switch (msg)
					{
					case 32:
						JNSDB.e(JNSDB.a(IntPtr.Zero, 32512U));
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
							goto IL_C8;
						}
						break;
					}
				}
			}
			else if (msg <= 167)
			{
				if (msg != 164 && msg != 167)
				{
					goto IL_C8;
				}
			}
			else if (msg != 513 && msg != 516 && msg != 519)
			{
				goto IL_C8;
			}
			this.q();
			return;
			IL_C8:
			base.WndProc(ref m);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002D14 File Offset: 0x00000F14
		private void b(Point A_1)
		{
			Bitmap bitmap = new Bitmap(this.b.Width, this.b.Height, PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			bool flag = this.a;
			Rectangle a_ = new Rectangle(0, 0, this.b.Width, this.b.Height);
			this.a(graphics, a_);
			IntPtr intPtr = JNSDB.c(IntPtr.Zero);
			IntPtr intPtr2 = JNSDB.d(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSDB.b(intPtr2, hbitmap);
			JNSDB.c c;
			c.a = this.b.Width;
			c.b = this.b.Height;
			JNSDB.d d;
			d.a = A_1.X;
			d.b = A_1.Y;
			JNSDB.d d2;
			d2.a = 0;
			d2.b = 0;
			JNSDB.b b = default(JNSDB.b);
			b.a = 0;
			b.b = 0;
			b.c = (byte)this.c;
			b.d = 1;
			JNSDB.a(base.Handle, intPtr, ref d, ref c, intPtr2, ref d2, 0, ref b, 2);
			JNSDB.b(intPtr2, a_2);
			JNSDB.a(IntPtr.Zero, intPtr);
			JNSDB.b(hbitmap);
			JNSDB.a(intPtr2);
			graphics.Dispose();
			bitmap.Dispose();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002E6C File Offset: 0x0000106C
		private void a(Message A_1)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				JNSDB.f f = default(JNSDB.f);
				IntPtr hdc = JNSDB.a(A_1.HWnd, ref f);
				JNSDB.e e = default(JNSDB.e);
				JNSDB.b(A_1.HWnd, ref e);
				Rectangle a_ = new Rectangle(0, 0, e.c - e.a, e.d - e.b);
				Graphics graphics = Graphics.FromHdc(hdc);
				Bitmap bitmap = new Bitmap(a_.Width, a_.Height);
				Graphics graphics2 = Graphics.FromImage(bitmap);
				graphics2.TextRenderingHint = TextRenderingHint.AntiAlias;
				this.a(graphics2, a_);
				graphics.DrawImageUnscaled(bitmap, 0, 0);
				graphics2.Dispose();
				bitmap.Dispose();
				graphics.Dispose();
				JNSDB.a(A_1.HWnd, ref f);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002F5C File Offset: 0x0000115C
		private void s()
		{
			this.b = new Timer();
			this.b.Tick += this.c;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002F80 File Offset: 0x00001180
		private void t()
		{
			if (this.c == null)
			{
				this.c = new Timer();
				this.c.Interval = 70;
				this.c.Tick += this.b;
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002FBC File Offset: 0x000011BC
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

		// Token: 0x0600002A RID: 42 RVA: 0x00003019 File Offset: 0x00001219
		private void c(object A_1, EventArgs A_2)
		{
			this.b.Stop();
			if (!this.a.IsEmpty && !this.a.Contains(Cursor.Position))
			{
				return;
			}
			this.u();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000304C File Offset: 0x0000124C
		private void u()
		{
			try
			{
				if (!this.g)
				{
					this.o();
					this.b.Interval = this.n();
					this.g = true;
					this.b.Start();
				}
				else
				{
					this.q();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000030A8 File Offset: 0x000012A8
		private Image v()
		{
			if (this.a == null)
			{
				this.y();
			}
			return this.a;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000030BE File Offset: 0x000012BE
		private Image w()
		{
			if (this.b == null)
			{
				this.z();
			}
			return this.b;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000030D4 File Offset: 0x000012D4
		private Image x()
		{
			if (this.c == null)
			{
				this.A();
			}
			return this.c;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000030EC File Offset: 0x000012EC
		private void y()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			int num = 16;
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					int alpha = num - num / 4 * j;
					Color color = Color.FromArgb(alpha, Color.Black);
					bitmap.SetPixel(i, j, color);
				}
				num += 32;
			}
			this.a = bitmap;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000314C File Offset: 0x0000134C
		private void z()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			int num = 16;
			for (int i = 0; i < 4; i++)
			{
				for (int j = 3; j >= 0; j--)
				{
					int alpha = num - num / 4 * j;
					Color color = Color.FromArgb(alpha, Color.Black);
					bitmap.SetPixel(j, i, color);
				}
				num += 32;
			}
			this.b = bitmap;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000031AC File Offset: 0x000013AC
		private void A()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			int num = 112;
			for (int i = 0; i < 4; i++)
			{
				for (int j = 3; j >= 0; j--)
				{
					int alpha = num - num / 4 * j;
					Color color = Color.FromArgb(alpha, Color.Black);
					bitmap.SetPixel(j, i, color);
				}
				num -= 32;
			}
			this.c = bitmap;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000320C File Offset: 0x0000140C
		private void b(Graphics A_1, Rectangle A_2)
		{
			Color color = Color.FromArgb(128, Color.Black);
			Color.FromArgb(24, Color.Black);
			Color color2 = Color.FromArgb(0, Color.Black);
			Rectangle rect;
			if (A_2.Height >= 4)
			{
				rect = new Rectangle(A_2.Right, A_2.Top + 4, 4, 4);
				A_1.DrawImageUnscaled(this.w(), rect);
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
				A_1.DrawImageUnscaled(this.v(), rect);
				rect = new Rectangle(A_2.Left + 8, A_2.Bottom, A_2.Width - 8, 4);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 90f);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
			rect = new Rectangle(A_2.Right, A_2.Bottom, 4, 4);
			A_1.DrawImageUnscaled(this.x(), rect);
		}

		// Token: 0x04000002 RID: 2
		internal Rectangle a;

		// Token: 0x04000003 RID: 3
		private Control a;

		// Token: 0x04000004 RID: 4
		private bool a;

		// Token: 0x04000005 RID: 5
		private bool b;

		// Token: 0x04000006 RID: 6
		private bool c;

		// Token: 0x04000007 RID: 7
		private string a = global::a.a("");

		// Token: 0x04000008 RID: 8
		private Size a = Size.Empty;

		// Token: 0x04000009 RID: 9
		private JanusColorScheme a;

		// Token: 0x0400000A RID: 10
		private Size b = Size.Empty;

		// Token: 0x0400000B RID: 11
		private Font a;

		// Token: 0x0400000C RID: 12
		private bool d;

		// Token: 0x0400000D RID: 13
		private bool e = true;

		// Token: 0x0400000E RID: 14
		private bool f;

		// Token: 0x0400000F RID: 15
		private JNSA a;

		// Token: 0x04000010 RID: 16
		private Point a = Point.Empty;

		// Token: 0x04000011 RID: 17
		private int a = 500;

		// Token: 0x04000012 RID: 18
		private int b = 5000;

		// Token: 0x04000013 RID: 19
		private Timer a;

		// Token: 0x04000014 RID: 20
		internal Point b = Point.Empty;

		// Token: 0x04000015 RID: 21
		private int c = 20;

		// Token: 0x04000016 RID: 22
		private Timer b;

		// Token: 0x04000017 RID: 23
		private Timer c;

		// Token: 0x04000018 RID: 24
		private bool g;

		// Token: 0x04000019 RID: 25
		private Bitmap a;

		// Token: 0x0400001A RID: 26
		private Bitmap b;

		// Token: 0x0400001B RID: 27
		private Bitmap c;
	}
}
