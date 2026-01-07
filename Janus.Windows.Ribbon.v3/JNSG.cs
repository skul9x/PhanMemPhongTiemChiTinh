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

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000022 RID: 34
	internal class JNSG : NativeWindow, IMessageFilter
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x00022F7C File Offset: 0x0002117C
		internal JNSG(Font font, bool useCompatibleTextRendering, string text, JNSDG office2007Colors)
		{
			this.s();
			this.a(font);
			this.b = !useCompatibleTextRendering;
			this.a = office2007Colors;
			if (office2007Colors == null)
			{
				office2007Colors = new JNSDG(Office2007SchemeInformation.GetSchemeColors());
			}
			this.a = new SuperTipSettings();
			this.a.HeaderText = text;
			this.a = global::a.a("");
			this.c = 0;
			this.a = 1;
			this.c = false;
			this.b = 255;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00023040 File Offset: 0x00021240
		private string a()
		{
			string text = this.a.HeaderText;
			if (text.Length > 0 && this.a.Length > 0)
			{
				text = text + global::a.a("ᒉ") + this.a;
			}
			return text;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00023088 File Offset: 0x00021288
		private int b()
		{
			if (!this.d)
			{
				return 150;
			}
			return this.b;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0002309E File Offset: 0x0002129E
		private void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000230A8 File Offset: 0x000212A8
		private void a(Graphics A_1, Rectangle A_2)
		{
			Pen pen = new Pen(this.a.db);
			A_1.DrawLine(pen, A_2.X + 2, A_2.Y, A_2.Right - 3, A_2.Y);
			A_1.DrawLine(pen, A_2.Right - 1, A_2.Y + 2, A_2.Right - 1, A_2.Bottom - 3);
			A_1.DrawLine(pen, A_2.Right - 3, A_2.Bottom - 1, A_2.X + 2, A_2.Bottom - 1);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 3, A_2.X, A_2.Y + 2);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.DrawArc(pen, A_2.X, A_2.Y, 4, 4, -180, 90);
			A_1.DrawArc(pen, A_2.Right - 5, A_2.Y, 4, 4, -90, 90);
			A_1.DrawArc(pen, A_2.X, A_2.Bottom - 5, 4, 4, 180, -90);
			A_1.DrawArc(pen, A_2.Right - 5, A_2.Bottom - 5, 4, 4, 90, -90);
			A_1.SmoothingMode = smoothingMode;
			pen.Dispose();
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00023200 File Offset: 0x00021400
		private void b(Graphics A_1, Rectangle A_2)
		{
			if (this.a)
			{
				A_2.Width -= 4;
				A_2.Height -= 4;
			}
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			if (this.a)
			{
				this.c(A_1, A_2);
			}
			Brush brush = new LinearGradientBrush(A_2, Color.White, this.a.cZ, LinearGradientMode.Vertical);
			Rectangle rect = A_2;
			rect.Inflate(-1, -1);
			A_1.FillRectangle(brush, rect);
			this.a(A_1, A_2);
			JNSF jnsf = new JNSF(!this.b);
			jnsf.a(StringAlignment.Near);
			jnsf.b(StringAlignment.Center);
			this.a(A_1, jnsf, this.a.HeaderImage, this.a(), this.c(), this.e, this.b);
			jnsf.a(true);
			this.a(A_1, jnsf, this.a.FooterImage, this.a.FooterText, this.c(), this.g, this.d);
			jnsf.b(StringAlignment.Near);
			this.a(A_1, jnsf, this.a.Image, this.a.Text, this.c(), this.f, this.c);
			if (!this.h.IsEmpty)
			{
				this.a(A_1);
			}
			brush.Dispose();
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0002335B File Offset: 0x0002155B
		private void a(Graphics A_1, JNSF A_2, Image A_3, string A_4, Font A_5, Rectangle A_6, Rectangle A_7)
		{
			if (A_3 != null)
			{
				A_1.DrawImageUnscaled(A_3, A_6);
			}
			if (A_4.Length > 0)
			{
				A_2.a(A_1, A_4, A_7, A_5, Color.Black);
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00023388 File Offset: 0x00021588
		private void a(Graphics A_1)
		{
			Pen pen = new Pen(this.a.da);
			A_1.DrawLine(pen, this.h.Left + 3, this.h.Top, this.h.Width - 6, this.h.Top);
			A_1.DrawLine(Pens.White, this.h.Left + 3, this.h.Top + 1, this.h.Width - 6, this.h.Top + 1);
			pen.Dispose();
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00023424 File Offset: 0x00021624
		private void c(Graphics A_1, Rectangle A_2)
		{
			Color color = Color.FromArgb(70, Color.Black);
			Color color2 = Color.FromArgb(0, Color.Black);
			Blend blend = new Blend(3);
			blend.Positions = new float[]
			{
				0f,
				0.6f,
				1f
			};
			blend.Factors = new float[]
			{
				0f,
				0.4f,
				1f
			};
			Rectangle rect;
			if (A_2.Height >= 5)
			{
				rect = new Rectangle(A_2.Right - 1, A_2.Top + 4, 5, 5);
				A_1.DrawImageUnscaled(this.d(), rect);
				if (A_2.Height >= 8)
				{
					rect = new Rectangle(A_2.Right - 1, A_2.Top + 9, 6, A_2.Height - 10);
					LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 0f);
					linearGradientBrush.Blend = blend;
					A_1.FillRectangle(linearGradientBrush, rect);
					linearGradientBrush.Dispose();
				}
			}
			if (A_2.Width >= 5)
			{
				rect = new Rectangle(A_2.Left + 4, A_2.Bottom - 1, 5, 5);
				A_1.DrawImageUnscaled(this.e(), rect);
				rect = new Rectangle(A_2.Left + 9, A_2.Bottom - 1, A_2.Width - 9, 6);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 90f);
				linearGradientBrush.Blend = blend;
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
			rect = new Rectangle(A_2.Right, A_2.Bottom - 1, 5, 5);
			A_1.DrawImageUnscaled(this.f(), rect);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x000235C0 File Offset: 0x000217C0
		private Size a(bool A_1)
		{
			IntPtr intPtr = JNSAU.c(IntPtr.Zero);
			Graphics graphics = JNSDL.a(intPtr);
			JNSF jnsf = new JNSF(!this.b);
			jnsf.a(StringAlignment.Near);
			jnsf.b(StringAlignment.Center);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 1;
			int num6 = 3;
			int num7 = num6;
			if (this.a)
			{
				num5 = 2;
			}
			int num8 = this.a;
			if (this.a.Image != null || this.a.Text.Length > 0)
			{
				num8 += 2;
			}
			if (this.a().Length > 0 || this.a.HeaderImage != null)
			{
				SizeF sizeF = jnsf.a(graphics, this.a(), this.c(), 0, 0);
				num2 = (int)sizeF.Height + num8;
				if (this.a.HeaderImage != null)
				{
					Size size = this.a.HeaderImage.Size;
					sizeF.Width += (float)(size.Width + 9);
					if (num2 < size.Height + 6)
					{
						num2 = size.Height + 6;
					}
					this.e = new Rectangle(num6 + 4, num5 + (num2 - size.Height) / 2, size.Width, size.Height);
					num7 += size.Width + 9;
				}
				num4 = (int)sizeF.Width + 5;
				this.b = new Rectangle(num7, num5, num4 - num7, num2);
				num5 += num2;
			}
			int num9 = 0;
			if (this.a.Image != null)
			{
				int width = this.a.Image.Width;
				if (this.a.Text.Length > 0)
				{
					num9 += width + 12;
				}
			}
			if (num4 < num9 && (this.a.Text.Length > 0 || this.a.Image != null))
			{
				num4 = num9;
			}
			if (this.a.Text.Length > 0 || this.a.Image != null)
			{
				int num10 = num4 - 18;
				num7 = num6 + 9;
				Size size2 = Size.Empty;
				if (this.a.Image != null)
				{
					size2 = this.a.Image.Size;
					num3 = size2.Height + 12;
					num10 -= size2.Width + 11;
				}
				jnsf.a(true);
				SizeF sizeF2 = jnsf.a(graphics, this.a.Text, this.c(), num10, 0);
				if (num3 < (int)sizeF2.Height + 10)
				{
					num3 = (int)sizeF2.Height + 10;
				}
				if (this.a.Image != null)
				{
					this.f = new Rectangle(num6 + 11, num5 + 4, size2.Width, size2.Height);
					num7 += size2.Width + 12;
				}
				this.c = new Rectangle(num7, num5 + 4, num10, num3);
				num5 += num3;
			}
			num7 = num6;
			if (this.a.FooterText.Length > 0 || this.a.FooterImage != null)
			{
				this.h = new Rectangle(num6, num5 - 2, num4, 2);
				num = (int)jnsf.a(graphics, this.a.FooterText, this.c(), 0, 0).Height + 15;
				if (this.a.FooterImage != null)
				{
					Size size3 = this.a.FooterImage.Size;
					if (num < size3.Height + 13)
					{
						num = size3.Height + 13;
					}
					this.g = new Rectangle(num6 + 4, num5 + (num - size3.Height) / 2, size3.Width, size3.Height);
					num7 += size3.Width + 9;
				}
				this.d = new Rectangle(num7, num5, num4 - num7, num);
			}
			Size result = new Size(num4, num2 + num3 + num);
			graphics.Dispose();
			JNSAU.a(IntPtr.Zero, intPtr);
			if (A_1)
			{
				result.Width += 4;
				result.Height += 6;
			}
			return result;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x000239E7 File Offset: 0x00021BE7
		public Font c()
		{
			if (this.a == null)
			{
				return Control.DefaultFont;
			}
			return this.a;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x000239FD File Offset: 0x00021BFD
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00023A06 File Offset: 0x00021C06
		private Image d()
		{
			if (this.c == null)
			{
				this.h();
			}
			return this.c;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00023A1C File Offset: 0x00021C1C
		private Image e()
		{
			if (this.b == null)
			{
				this.g();
			}
			return this.b;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00023A32 File Offset: 0x00021C32
		private Image f()
		{
			if (this.a == null)
			{
				this.i();
			}
			return this.a;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00023A48 File Offset: 0x00021C48
		private void g()
		{
			Bitmap bitmap = new Bitmap(5, 5);
			int num = 70;
			int num2 = 8;
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					int num3 = i * num / 4;
					int num4 = (4 - j) * num / 4;
					int alpha = (num3 + num4) / 2;
					Color color = Color.FromArgb(alpha, Color.Empty);
					bitmap.SetPixel(i, j, color);
				}
				num2 += 24;
			}
			this.b = bitmap;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00023AC0 File Offset: 0x00021CC0
		private void h()
		{
			Bitmap bitmap = new Bitmap(5, 5);
			int num = 8;
			int num2 = 70;
			for (int i = 0; i < 5; i++)
			{
				for (int j = 4; j >= 0; j--)
				{
					int num3 = (4 - j) * num2 / 4;
					int num4 = i * num2 / 4;
					int alpha = (num3 + num4) / 2;
					Color color = Color.FromArgb(alpha, Color.Empty);
					bitmap.SetPixel(j, i, color);
				}
				num += 12;
			}
			this.c = bitmap;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00023B38 File Offset: 0x00021D38
		private void i()
		{
			Bitmap bitmap = new Bitmap(5, 5);
			int num = 96;
			int num2 = 65;
			for (int i = 0; i < 5; i++)
			{
				for (int j = 4; j >= 0; j--)
				{
					int num3 = (4 - j) * num2 / 4;
					int num4 = (4 - i) * num2 / 4;
					int alpha = (num3 + num4) / 2;
					Color color = Color.FromArgb(alpha, Color.Empty);
					bitmap.SetPixel(j, i, color);
				}
				num -= 24;
			}
			this.a = bitmap;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00023BB0 File Offset: 0x00021DB0
		private void a(Point A_1)
		{
			int num = A_1.X;
			int num2 = A_1.Y;
			if (this.a.IsEmpty)
			{
				num2 += 16;
			}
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

		// Token: 0x060005AA RID: 1450 RVA: 0x00023C60 File Offset: 0x00021E60
		private void j()
		{
			bool flag = JNSDL.a();
			this.a = (flag && this.c);
			this.a.Size = this.a(this.a);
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
			if (flag)
			{
				createParams.ExStyle += 524288;
			}
			this.CreateHandle(createParams);
			JNSAU.a(base.Handle, 4);
			this.OnShown(EventArgs.Empty);
			if (this.e && flag)
			{
				if (this.f)
				{
					this.r();
					return;
				}
				this.c.Start();
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00023D86 File Offset: 0x00021F86
		public int k()
		{
			return this.c;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00023D8E File Offset: 0x00021F8E
		public void b(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00023D97 File Offset: 0x00021F97
		public int l()
		{
			return this.d;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00023D9F File Offset: 0x00021F9F
		public void c(int A_1)
		{
			this.d = A_1;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00023DA8 File Offset: 0x00021FA8
		public bool m()
		{
			return this.f;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00023DB0 File Offset: 0x00021FB0
		public void b(bool A_1)
		{
			this.f = A_1;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00023DB9 File Offset: 0x00021FB9
		public void a(Control A_1)
		{
			this.a(A_1, Point.Empty);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00023DC8 File Offset: 0x00021FC8
		public void a(Control A_1, Point A_2)
		{
			this.a = A_2;
			if (this.h)
			{
				this.t();
				return;
			}
			this.h = true;
			this.b.Stop();
			this.a = A_1;
			if (this.c > 0)
			{
				this.b.Interval = this.c;
				this.b.Start();
				return;
			}
			this.t();
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00023E30 File Offset: 0x00022030
		private void n()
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
			this.j();
			JNSAU.e(JNSAU.a(IntPtr.Zero, 32512U));
			this.g = true;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00023E8C File Offset: 0x0002208C
		public void b(Point A_1)
		{
			this.a(255);
			this.e = false;
			this.a.Location = A_1;
			JNSAU.a(base.Handle, IntPtr.Zero, A_1.X, A_1.Y, 0, 0, 529U);
			if (this.a)
			{
				this.r();
			}
			this.e = true;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00023EF4 File Offset: 0x000220F4
		internal void o()
		{
			this.h = false;
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.a(20);
			this.i = false;
			if (this.c != null)
			{
				this.c.Stop();
				if (this.c != null)
				{
					this.c.Dispose();
					this.c = null;
				}
			}
			if (this.g)
			{
				JNSAU.a(base.Handle, 0);
				this.DestroyHandle();
				this.a = new Timer();
				this.a.Tick += this.a;
				this.a.Interval = 10;
				this.a.Start();
				this.g = false;
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00023FD0 File Offset: 0x000221D0
		internal void p()
		{
			this.h = false;
			if (this.b != null)
			{
				this.b.Stop();
				if (this.b != null)
				{
					this.b.Dispose();
					this.b = null;
				}
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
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
			this.a(20);
			this.i = false;
			if (this.g)
			{
				JNSAU.a(base.Handle, 0);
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
				this.g = false;
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000240F4 File Offset: 0x000222F4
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

		// Token: 0x060005B8 RID: 1464 RVA: 0x00024160 File Offset: 0x00022360
		internal bool q()
		{
			return this.g;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00024168 File Offset: 0x00022368
		internal void c(bool A_1)
		{
			if (this.g != A_1)
			{
				if (A_1)
				{
					this.n();
					return;
				}
				this.o();
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00024184 File Offset: 0x00022384
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 1025)
			{
				this.o();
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
					this.o();
					return;
				}
				else
				{
					switch (msg)
					{
					case 32:
						JNSAU.e(JNSAU.a(IntPtr.Zero, 32512U));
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
			this.o();
			return;
			IL_DC:
			base.WndProc(ref m);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00024274 File Offset: 0x00022474
		private void r()
		{
			Bitmap bitmap = new Bitmap(this.a.Width, this.a.Height, PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			Rectangle a_ = new Rectangle(0, 0, this.a.Width, this.a.Height);
			if (!this.b)
			{
				graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			}
			this.b(graphics, a_);
			IntPtr intPtr = JNSAU.c(IntPtr.Zero);
			IntPtr intPtr2 = JNSAU.b(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSAU.a(intPtr2, hbitmap);
			JNSAU.j j;
			j.a = this.a.X;
			j.b = this.a.Y;
			JNSAU.j j2;
			j2.a = 0;
			j2.b = 0;
			JNSAU.e e;
			e.a = this.a.Width;
			e.b = this.a.Height;
			JNSAU.d d = default(JNSAU.d);
			d.a = 0;
			d.c = (byte)this.b();
			d.b = 0;
			d.d = 1;
			JNSAU.a(base.Handle, intPtr, ref j, ref e, intPtr2, ref j2, 0, ref d, 2);
			JNSAU.a(intPtr2, a_2);
			JNSAU.a(IntPtr.Zero, intPtr);
			JNSAU.a(hbitmap);
			JNSAU.a(intPtr2);
			graphics.Dispose();
			bitmap.Dispose();
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000243DC File Offset: 0x000225DC
		protected void a(Message A_1)
		{
			JNSAU.a a = default(JNSAU.a);
			IntPtr a_ = JNSAU.a(A_1.HWnd, ref a);
			JNSAU.f f = default(JNSAU.f);
			JNSAU.a(A_1.HWnd, ref f);
			Rectangle a_2 = new Rectangle(0, 0, f.c - f.a, f.d - f.b);
			Graphics graphics = JNSDL.a(a_);
			Bitmap bitmap = new Bitmap(a_2.Width, a_2.Height);
			Graphics graphics2 = Graphics.FromImage(bitmap);
			if (!this.b)
			{
				graphics2.TextRenderingHint = TextRenderingHint.AntiAlias;
			}
			this.b(graphics2, a_2);
			graphics.DrawImageUnscaled(bitmap, 0, 0);
			graphics2.Dispose();
			bitmap.Dispose();
			graphics.Dispose();
			JNSAU.a(A_1.HWnd, ref a);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x000244AC File Offset: 0x000226AC
		private void s()
		{
			this.d = true;
			this.b = new Timer();
			this.b.Tick += this.c;
			this.c = new Timer();
			this.c.Interval = 70;
			this.c.Tick += this.b;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00024514 File Offset: 0x00022714
		private void b(object A_1, EventArgs A_2)
		{
			if (this.b() + 80 < 255)
			{
				this.a(this.b() + 80);
			}
			else
			{
				this.a(255);
			}
			this.r();
			if (this.b() >= 255)
			{
				this.c.Stop();
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0002456B File Offset: 0x0002276B
		private void c(object A_1, EventArgs A_2)
		{
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.t();
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00024588 File Offset: 0x00022788
		private void t()
		{
			if (!this.i)
			{
				this.n();
				if (!this.m())
				{
					this.b.Interval = this.l();
					this.i = true;
					this.b.Start();
					return;
				}
			}
			else
			{
				this.o();
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x000245D8 File Offset: 0x000227D8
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
							this.o();
						}
					}
					else if (this.a.Handle == m.HWnd)
					{
						this.o();
					}
					return false;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			this.o();
			return false;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x000246D8 File Offset: 0x000228D8
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000246F1 File Offset: 0x000228F1
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0002470A File Offset: 0x0002290A
		protected virtual void OnShown(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x040002D0 RID: 720
		private bool a;

		// Token: 0x040002D1 RID: 721
		private Bitmap a;

		// Token: 0x040002D2 RID: 722
		private Bitmap b;

		// Token: 0x040002D3 RID: 723
		private Bitmap c;

		// Token: 0x040002D4 RID: 724
		private Font a;

		// Token: 0x040002D5 RID: 725
		private SuperTipSettings a;

		// Token: 0x040002D6 RID: 726
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040002D7 RID: 727
		private bool b;

		// Token: 0x040002D8 RID: 728
		private Font b;

		// Token: 0x040002D9 RID: 729
		private Rectangle b;

		// Token: 0x040002DA RID: 730
		private Rectangle c;

		// Token: 0x040002DB RID: 731
		private Rectangle d;

		// Token: 0x040002DC RID: 732
		private Rectangle e;

		// Token: 0x040002DD RID: 733
		private Rectangle f;

		// Token: 0x040002DE RID: 734
		private Rectangle g;

		// Token: 0x040002DF RID: 735
		private Rectangle h;

		// Token: 0x040002E0 RID: 736
		private string a;

		// Token: 0x040002E1 RID: 737
		private bool c;

		// Token: 0x040002E2 RID: 738
		public bool d;

		// Token: 0x040002E3 RID: 739
		public int a;

		// Token: 0x040002E4 RID: 740
		public JNSDG a;

		// Token: 0x040002E5 RID: 741
		private int b = 20;

		// Token: 0x040002E6 RID: 742
		private bool e = true;

		// Token: 0x040002E7 RID: 743
		public Point a = Point.Empty;

		// Token: 0x040002E8 RID: 744
		internal Control a;

		// Token: 0x040002E9 RID: 745
		private int c = 900;

		// Token: 0x040002EA RID: 746
		private int d = 20000;

		// Token: 0x040002EB RID: 747
		private bool f;

		// Token: 0x040002EC RID: 748
		private Timer a;

		// Token: 0x040002ED RID: 749
		private bool g;

		// Token: 0x040002EE RID: 750
		public bool h;

		// Token: 0x040002EF RID: 751
		private Timer b;

		// Token: 0x040002F0 RID: 752
		private Timer c;

		// Token: 0x040002F1 RID: 753
		private bool i;

		// Token: 0x040002F2 RID: 754
		private EventHandler a;
	}
}
