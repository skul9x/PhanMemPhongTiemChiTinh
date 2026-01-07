using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Common
{
	// Token: 0x02000035 RID: 53
	internal class JNSL : NativeWindow, IMessageFilter
	{
		// Token: 0x0600026B RID: 619 RVA: 0x0001ABE4 File Offset: 0x00019BE4
		internal JNSL(JanusSuperTip superTip, SuperTipSettings settings)
		{
			this.s();
			this.a = superTip;
			this.d = superTip.AutoPopDelay;
			this.c = superTip.InitialDelay;
			this.f = superTip.ShowAlways;
			this.a = superTip.f();
			this.b = superTip.d();
			this.c = superTip.e();
			this.b = true;
			this.a = 6;
			this.c = true;
			this.a = settings;
			if (settings.ToolTipStyle == ToolTipStyle.Office2007)
			{
				Color[] schemeColors = Office2007SchemeInformation.GetSchemeColors(superTip.Office2007ColorScheme, superTip.Office2007CustomColor);
				this.a = schemeColors[186];
				this.b = schemeColors[188];
				this.c = schemeColors[187];
				return;
			}
			this.b = SystemColors.WindowFrame;
			this.c = SystemColors.ControlDark;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0001AD01 File Offset: 0x00019D01
		private int a()
		{
			if (!this.d)
			{
				return 150;
			}
			return this.b;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0001AD17 File Offset: 0x00019D17
		private void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0001AD20 File Offset: 0x00019D20
		private void a(Graphics A_1, Rectangle A_2)
		{
			Pen pen = new Pen(this.b);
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

		// Token: 0x0600026F RID: 623 RVA: 0x0001AE74 File Offset: 0x00019E74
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
			Brush brush;
			if (this.a.ToolTipStyle == ToolTipStyle.Standard)
			{
				brush = new SolidBrush(this.a.BackColor);
			}
			else
			{
				brush = new LinearGradientBrush(A_2, Color.White, this.a, LinearGradientMode.Vertical);
			}
			A_1.FillRectangle(brush, Rectangle.Inflate(A_2, -1, -1));
			brush.Dispose();
			this.a(A_1, A_2);
			JNSM jnsm = new JNSM(!this.b);
			jnsm.a(StringAlignment.Near);
			jnsm.b(StringAlignment.Center);
			Image a_ = this.a.b(this.a);
			this.a(A_1, jnsm, a_, this.a.HeaderText, this.b, this.e, this.b, this.a.HeaderForeColor);
			jnsm.a(true);
			a_ = this.a.c(this.a);
			this.a(A_1, jnsm, a_, this.a.FooterText, this.c, this.g, this.d, this.a.FooterForeColor);
			if (this.a.WordWrap || !this.b().d())
			{
				jnsm.b(StringAlignment.Near);
				jnsm.a(true);
			}
			else
			{
				jnsm.b(StringAlignment.Center);
				jnsm.a(false);
			}
			a_ = this.a.a(this.a);
			this.a(A_1, jnsm, a_, this.a.Text, this.a, this.f, this.c, this.a.ForeColor);
			if (!this.h.IsEmpty)
			{
				this.a(A_1);
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0001B055 File Offset: 0x0001A055
		private void a(Graphics A_1, JNSM A_2, Image A_3, string A_4, Font A_5, Rectangle A_6, Rectangle A_7, Color A_8)
		{
			if (A_3 != null)
			{
				A_1.DrawImage(A_3, A_6, new Rectangle(0, 0, A_3.Width, A_3.Height), GraphicsUnit.Pixel);
			}
			if (A_4.Length > 0)
			{
				A_2.a(A_1, A_4, A_7, A_5, A_8);
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0001B090 File Offset: 0x0001A090
		private void a(Graphics A_1)
		{
			Pen pen = new Pen(this.c);
			A_1.DrawLine(pen, this.h.Left + 3, this.h.Top, this.h.Width - 6, this.h.Top);
			A_1.DrawLine(Pens.White, this.h.Left + 3, this.h.Top + 1, this.h.Width - 6, this.h.Top + 1);
			pen.Dispose();
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0001B128 File Offset: 0x0001A128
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
				A_1.DrawImageUnscaled(this.c(), rect);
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
				A_1.DrawImageUnscaled(this.d(), rect);
				rect = new Rectangle(A_2.Left + 9, A_2.Bottom - 1, A_2.Width - 9, 6);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color, color2, 90f);
				linearGradientBrush.Blend = blend;
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
			rect = new Rectangle(A_2.Right, A_2.Bottom - 1, 5, 5);
			A_1.DrawImageUnscaled(this.e(), rect);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0001B2C4 File Offset: 0x0001A2C4
		internal static Graphics a(IntPtr A_0)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			Graphics result;
			try
			{
				result = Graphics.FromHdc(A_0);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0001B300 File Offset: 0x0001A300
		private Size a(bool A_1)
		{
			if (this.a.d())
			{
				return this.b(A_1);
			}
			IntPtr intPtr = JNSH.a(IntPtr.Zero);
			Graphics graphics = JNSL.a(intPtr);
			JNSM jnsm = new JNSM(!this.b);
			jnsm.a(StringAlignment.Near);
			jnsm.b(StringAlignment.Center);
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
			Image image = this.a.a(this.a);
			Image image2 = this.a.b(this.a);
			Image image3 = this.a.c(this.a);
			if (image != null || this.a.Text.Length > 0)
			{
				num8 += 2;
			}
			if (this.a.HeaderText.Length > 0 || image2 != null)
			{
				SizeF sizeF = jnsm.a(graphics, this.a.HeaderText, this.b, 0, 0);
				num2 = (int)sizeF.Height + num8;
				if (image2 != null)
				{
					Size size = image2.Size;
					sizeF.Width += (float)(size.Width + 9);
					if (num2 < size.Height + 6)
					{
						num2 = size.Height + 6;
					}
					this.e = new Rectangle(num6 + 4, num5 + (num2 - size.Height) / 2, size.Width, size.Height);
					num7 += size.Width + 9;
				}
				num4 = (int)sizeF.Width + 8;
				this.b = new Rectangle(num7, num5, num4 - num7, num2);
				num5 += num2;
			}
			int num9 = num4 * 3;
			if (this.a.BodyWidth > 0)
			{
				num9 = this.a.BodyWidth;
			}
			if (image != null)
			{
				int width = image.Width;
				if (this.a.Text.Length > 0)
				{
					num9 += width + 12;
				}
			}
			if (num4 > num9)
			{
				num9 = num4;
			}
			if (num4 < num9 && (this.a.Text.Length > 0 || image != null))
			{
				num4 = num9;
			}
			if (this.a.Text.Length > 0 || image != null)
			{
				int num10 = num4 - 18;
				num7 = num6 + 9;
				Size size2 = Size.Empty;
				if (image != null)
				{
					size2 = image.Size;
					num3 = size2.Height + 12;
					num10 -= size2.Width + 11;
				}
				jnsm.a(true);
				SizeF sizeF2 = jnsm.a(graphics, this.a.Text, this.a, num10, 0);
				if (num3 < (int)sizeF2.Height + 10)
				{
					num3 = (int)sizeF2.Height + 10;
				}
				if (image != null)
				{
					this.f = new Rectangle(num6 + 11, num5 + 4, size2.Width, size2.Height);
					num7 += size2.Width + 12;
				}
				this.c = new Rectangle(num7, num5 + 4, num10, num3);
				num5 += num3;
			}
			num7 = num6;
			if (this.a.FooterText.Length > 0 || image3 != null)
			{
				this.h = new Rectangle(num6, num5 - 2, num4, 2);
				num = (int)jnsm.a(graphics, this.a.FooterText, this.c, 0, 0).Height + 15;
				if (image3 != null)
				{
					Size size3 = image3.Size;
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
			JNSH.a(IntPtr.Zero, intPtr);
			if (A_1)
			{
				result.Width += 4;
				result.Height += 6;
			}
			return result;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0001B72C File Offset: 0x0001A72C
		private Size b(bool A_1)
		{
			IntPtr intPtr = JNSH.a(IntPtr.Zero);
			Graphics graphics = JNSL.a(intPtr);
			JNSM jnsm = new JNSM(!this.b);
			jnsm.a(StringAlignment.Near);
			jnsm.b(StringAlignment.Center);
			int num = 0;
			int num2 = 0;
			int num3 = 1;
			int num4 = 3;
			int num5 = num4;
			if (this.a)
			{
				num3 = 2;
			}
			Image image = this.a.a(this.a);
			if (this.a.Text.Length > 0 || image != null)
			{
				SizeF sizeF = jnsm.a(graphics, this.a.Text, this.a, 0, 0);
				num = (int)sizeF.Height + 4;
				if (image != null)
				{
					Size size = image.Size;
					sizeF.Width += (float)(size.Width + 9);
					if (num < size.Height + 6)
					{
						num = size.Height + 6;
					}
					this.f = new Rectangle(num4 + 4, num3 + (num - size.Height) / 2, size.Width, size.Height);
					num5 += size.Width + 9;
				}
				num2 = (int)sizeF.Width + 5;
				this.c = new Rectangle(num5, num3, num2 - num5, num);
				num3 += num;
			}
			Size result = new Size(num2, num);
			graphics.Dispose();
			JNSH.a(IntPtr.Zero, intPtr);
			if (A_1)
			{
				result.Width += 4;
				result.Height += 6;
			}
			return result;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0001B8B6 File Offset: 0x0001A8B6
		public SuperTipSettings b()
		{
			return this.a;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0001B8BE File Offset: 0x0001A8BE
		internal void a(Control A_1)
		{
			if (!A_1.IsHandleCreated)
			{
				A_1.CreateControl();
			}
			JNSH.b(base.Handle, A_1.Handle);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0001B8E0 File Offset: 0x0001A8E0
		private Image c()
		{
			if (this.c == null)
			{
				this.g();
			}
			return this.c;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0001B8F6 File Offset: 0x0001A8F6
		private Image d()
		{
			if (this.b == null)
			{
				this.f();
			}
			return this.b;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0001B90C File Offset: 0x0001A90C
		private Image e()
		{
			if (this.a == null)
			{
				this.h();
			}
			return this.a;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0001B924 File Offset: 0x0001A924
		private void f()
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

		// Token: 0x0600027C RID: 636 RVA: 0x0001B99C File Offset: 0x0001A99C
		private void g()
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

		// Token: 0x0600027D RID: 637 RVA: 0x0001BA14 File Offset: 0x0001AA14
		private void h()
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

		// Token: 0x0600027E RID: 638 RVA: 0x0001BA8C File Offset: 0x0001AA8C
		private static bool i()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			bool result;
			try
			{
				if (!OSFeature.Feature.IsPresent(OSFeature.LayeredWindows))
				{
					result = false;
				}
				else
				{
					IntPtr intPtr = JNSH.a(IntPtr.Zero);
					int num = JNSH.a(intPtr, 12).ToInt32();
					JNSH.a(IntPtr.Zero, intPtr);
					if (num < 16)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			catch
			{
				result = false;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0001BB20 File Offset: 0x0001AB20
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

		// Token: 0x06000280 RID: 640 RVA: 0x0001BBD0 File Offset: 0x0001ABD0
		private void j()
		{
			bool flag = JNSL.i();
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
			JNSH.a(base.Handle, 4);
			this.OnShown(EventArgs.Empty);
			if (this.e && flag)
			{
				if (this.f)
				{
					this.a(255);
					this.r();
					return;
				}
				this.c.Start();
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0001BD01 File Offset: 0x0001AD01
		internal int k()
		{
			return this.c;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0001BD09 File Offset: 0x0001AD09
		internal void b(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0001BD12 File Offset: 0x0001AD12
		internal int l()
		{
			return this.d;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0001BD1A File Offset: 0x0001AD1A
		internal void c(int A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0001BD23 File Offset: 0x0001AD23
		internal bool m()
		{
			return this.f;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0001BD2B File Offset: 0x0001AD2B
		internal void c(bool A_1)
		{
			this.f = A_1;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0001BD34 File Offset: 0x0001AD34
		public void b(Control A_1)
		{
			this.a(A_1, Point.Empty);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0001BD44 File Offset: 0x0001AD44
		internal void b(Point A_1)
		{
			this.a = A_1;
			if (this.h)
			{
				this.t();
				return;
			}
			this.h = true;
			this.b.Stop();
			if (this.c > 0)
			{
				this.b.Interval = this.c;
				this.b.Start();
				return;
			}
			this.t();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0001BDA8 File Offset: 0x0001ADA8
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
			if (this.c > 0 && A_1 != null)
			{
				this.b.Interval = this.c;
				this.b.Start();
				return;
			}
			this.t();
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0001BE14 File Offset: 0x0001AE14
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
			JNSH.c(JNSH.a(IntPtr.Zero, 32512U));
			this.g = true;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0001BE70 File Offset: 0x0001AE70
		public void c(Point A_1)
		{
			this.a(255);
			this.e = false;
			this.a.Location = A_1;
			JNSH.a(base.Handle, IntPtr.Zero, A_1.X, A_1.Y, 0, 0, 529U);
			if (this.a)
			{
				this.r();
			}
			this.e = true;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0001BED8 File Offset: 0x0001AED8
		internal void o()
		{
			this.h = false;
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
				JNSH.a(base.Handle, 0);
				this.DestroyHandle();
				this.a = new Timer();
				this.a.Tick += this.a;
				this.a.Interval = 10;
				this.a.Start();
				this.g = false;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001BF98 File Offset: 0x0001AF98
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
				JNSH.a(base.Handle, 0);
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

		// Token: 0x0600028E RID: 654 RVA: 0x0001C0A0 File Offset: 0x0001B0A0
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

		// Token: 0x0600028F RID: 655 RVA: 0x0001C10C File Offset: 0x0001B10C
		internal bool q()
		{
			return this.g;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0001C114 File Offset: 0x0001B114
		internal void d(bool A_1)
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

		// Token: 0x06000291 RID: 657 RVA: 0x0001C130 File Offset: 0x0001B130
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
						JNSH.c(JNSH.a(IntPtr.Zero, 32512U));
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

		// Token: 0x06000292 RID: 658 RVA: 0x0001C220 File Offset: 0x0001B220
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
			IntPtr intPtr = JNSH.a(IntPtr.Zero);
			IntPtr intPtr2 = JNSH.b(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSH.a(intPtr2, hbitmap);
			JNSH.a a;
			a.a = this.a.X;
			a.b = this.a.Y;
			JNSH.a a2;
			a2.a = 0;
			a2.b = 0;
			JNSH.b b;
			b.a = this.a.Width;
			b.b = this.a.Height;
			JNSH.c c = default(JNSH.c);
			c.a = 0;
			c.c = (byte)this.a();
			c.b = 0;
			c.d = 1;
			JNSH.a(base.Handle, intPtr, ref a, ref b, intPtr2, ref a2, 0, ref c, 2);
			JNSH.a(intPtr2, a_2);
			JNSH.a(IntPtr.Zero, intPtr);
			JNSH.d(hbitmap);
			JNSH.a(intPtr2);
			graphics.Dispose();
			bitmap.Dispose();
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0001C388 File Offset: 0x0001B388
		protected void a(Message A_1)
		{
			JNSH.d d = default(JNSH.d);
			IntPtr a_ = JNSH.a(A_1.HWnd, ref d);
			JNSH.e e = default(JNSH.e);
			JNSH.a(A_1.HWnd, ref e);
			Rectangle a_2 = new Rectangle(0, 0, e.c - e.a, e.d - e.b);
			Graphics graphics = JNSL.a(a_);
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
			JNSH.a(A_1.HWnd, ref d);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0001C458 File Offset: 0x0001B458
		private void s()
		{
			this.d = true;
			this.b = new Timer();
			this.b.Tick += this.c;
			this.c = new Timer();
			this.c.Interval = 70;
			this.c.Tick += this.b;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0001C4C0 File Offset: 0x0001B4C0
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a() + 80 < 255)
			{
				this.a(this.a() + 80);
			}
			else
			{
				this.a(255);
			}
			this.r();
			if (this.a() >= 255)
			{
				this.c.Stop();
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0001C517 File Offset: 0x0001B517
		private void c(object A_1, EventArgs A_2)
		{
			if (this.b != null)
			{
				this.b.Stop();
			}
			this.t();
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0001C534 File Offset: 0x0001B534
		private void t()
		{
			if (!this.i)
			{
				this.n();
				if (!this.f)
				{
					this.b.Interval = this.d;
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

		// Token: 0x06000298 RID: 664 RVA: 0x0001C584 File Offset: 0x0001B584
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

		// Token: 0x06000299 RID: 665 RVA: 0x0001C684 File Offset: 0x0001B684
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0001C69D File Offset: 0x0001B69D
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0001C6B6 File Offset: 0x0001B6B6
		protected virtual void OnShown(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x0400028A RID: 650
		private bool a;

		// Token: 0x0400028B RID: 651
		private Bitmap a;

		// Token: 0x0400028C RID: 652
		private Bitmap b;

		// Token: 0x0400028D RID: 653
		private Bitmap c;

		// Token: 0x0400028E RID: 654
		private Font a;

		// Token: 0x0400028F RID: 655
		private SuperTipSettings a;

		// Token: 0x04000290 RID: 656
		private Rectangle a = Rectangle.Empty;

		// Token: 0x04000291 RID: 657
		private bool b;

		// Token: 0x04000292 RID: 658
		private Rectangle b;

		// Token: 0x04000293 RID: 659
		private Rectangle c;

		// Token: 0x04000294 RID: 660
		private Rectangle d;

		// Token: 0x04000295 RID: 661
		private Rectangle e;

		// Token: 0x04000296 RID: 662
		private Rectangle f;

		// Token: 0x04000297 RID: 663
		private Rectangle g;

		// Token: 0x04000298 RID: 664
		private Rectangle h;

		// Token: 0x04000299 RID: 665
		private bool c;

		// Token: 0x0400029A RID: 666
		public bool d;

		// Token: 0x0400029B RID: 667
		public int a;

		// Token: 0x0400029C RID: 668
		private Color a;

		// Token: 0x0400029D RID: 669
		private Color b;

		// Token: 0x0400029E RID: 670
		private Color c;

		// Token: 0x0400029F RID: 671
		private Font b;

		// Token: 0x040002A0 RID: 672
		private Font c;

		// Token: 0x040002A1 RID: 673
		private JanusSuperTip a;

		// Token: 0x040002A2 RID: 674
		private int b = 20;

		// Token: 0x040002A3 RID: 675
		private bool e = true;

		// Token: 0x040002A4 RID: 676
		public Point a = Point.Empty;

		// Token: 0x040002A5 RID: 677
		internal Control a;

		// Token: 0x040002A6 RID: 678
		private int c;

		// Token: 0x040002A7 RID: 679
		private int d;

		// Token: 0x040002A8 RID: 680
		private bool f;

		// Token: 0x040002A9 RID: 681
		private Timer a;

		// Token: 0x040002AA RID: 682
		private bool g;

		// Token: 0x040002AB RID: 683
		public bool h;

		// Token: 0x040002AC RID: 684
		private Timer b;

		// Token: 0x040002AD RID: 685
		private Timer c;

		// Token: 0x040002AE RID: 686
		private bool i;

		// Token: 0x040002AF RID: 687
		private EventHandler a;
	}
}
