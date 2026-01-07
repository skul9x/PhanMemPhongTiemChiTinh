using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200009A RID: 154
	internal class JNSDI : NativeWindow
	{
		// Token: 0x06000D84 RID: 3460 RVA: 0x000590F3 File Offset: 0x000572F3
		public JNSDI(Color shadowColor)
		{
			this.a = shadowColor;
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x00059118 File Offset: 0x00057318
		public void a(Rectangle A_1)
		{
			CreateParams createParams = new CreateParams();
			this.b = A_1;
			createParams.X = A_1.X;
			createParams.Y = A_1.Y;
			createParams.Height = A_1.Height;
			createParams.Width = A_1.Width;
			createParams.Parent = IntPtr.Zero;
			createParams.Style = int.MinValue;
			createParams.ExStyle = 136;
			createParams.ExStyle += 524288;
			this.CreateHandle(createParams);
			JNSAU.a(base.Handle, 4);
			this.a();
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000591B4 File Offset: 0x000573B4
		private void a()
		{
			Bitmap bitmap = new Bitmap(this.b.Width, this.b.Height, PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.Clear(Color.Transparent);
			Rectangle a_ = new Rectangle(0, 0, this.b.Width, this.b.Height);
			if (!this.a.IsEmpty)
			{
				graphics.ExcludeClip(this.a);
			}
			this.a(graphics, a_);
			IntPtr intPtr = JNSAU.c(IntPtr.Zero);
			IntPtr intPtr2 = JNSAU.b(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSAU.a(intPtr2, hbitmap);
			JNSAU.e e;
			e.a = this.b.Width;
			e.b = this.b.Height;
			JNSAU.j j;
			j.a = this.b.X;
			j.b = this.b.Y;
			JNSAU.j j2;
			j2.a = 0;
			j2.b = 0;
			JNSAU.d d = default(JNSAU.d);
			d.a = 0;
			d.c = byte.MaxValue;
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

		// Token: 0x06000D87 RID: 3463 RVA: 0x00059334 File Offset: 0x00057534
		protected void a(ref Message A_1)
		{
			JNSAU.a a = default(JNSAU.a);
			IntPtr a_ = JNSAU.a(A_1.HWnd, ref a);
			JNSAU.f f = default(JNSAU.f);
			JNSAU.a(A_1.HWnd, ref f);
			Rectangle a_2 = new Rectangle(0, 0, f.c - f.a, f.d - f.b);
			using (Graphics graphics = JNSDL.a(a_))
			{
				Bitmap bitmap = new Bitmap(this.b.Width, this.b.Height);
				using (Graphics graphics2 = Graphics.FromImage(bitmap))
				{
					this.a(graphics2, a_2);
				}
				graphics.DrawImageUnscaled(bitmap, 0, 0);
				bitmap.Dispose();
				bitmap = null;
			}
			JNSAU.a(A_1.HWnd, ref a);
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x00059428 File Offset: 0x00057628
		private void a(Graphics A_1, Rectangle A_2)
		{
			A_2.Width -= 4;
			A_2.Height -= 4;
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
			Pen pen = new Pen(Color.FromArgb(63, this.a));
			Pen pen2 = new Pen(Color.FromArgb(47, this.a));
			Pen pen3 = new Pen(Color.FromArgb(19, this.a));
			Rectangle rect;
			if (A_2.Height >= 5)
			{
				rect = new Rectangle(A_2.Right, A_2.Top + 4, 4, 4);
				A_1.DrawImageUnscaled(this.b(), rect);
				if (A_2.Height >= 8)
				{
					rect = new Rectangle(A_2.Right - 1, A_2.Top + 8, 6, A_2.Height - 9);
					int num = A_2.Right;
					for (int i = 0; i < 4; i++)
					{
						Pen pen4;
						switch (i)
						{
						case 2:
							pen4 = pen2;
							break;
						case 3:
							pen4 = pen3;
							break;
						default:
							pen4 = pen;
							break;
						}
						A_1.DrawLine(pen4, num, A_2.Y + 8, num, A_2.Bottom - 1);
						num++;
					}
				}
			}
			if (A_2.Width >= 5)
			{
				rect = new Rectangle(A_2.Left + 4, A_2.Bottom, 4, 4);
				A_1.DrawImageUnscaled(this.c(), rect);
				int num2 = A_2.Bottom;
				for (int j = 0; j < 4; j++)
				{
					Pen pen4;
					switch (j)
					{
					case 2:
						pen4 = pen2;
						break;
					case 3:
						pen4 = pen3;
						break;
					default:
						pen4 = pen;
						break;
					}
					A_1.DrawLine(pen4, A_2.X + 8, num2, A_2.Right - 1, num2);
					num2++;
				}
			}
			pen2.Dispose();
			pen.Dispose();
			pen3.Dispose();
			rect = new Rectangle(A_2.Right, A_2.Bottom, 5, 5);
			A_1.DrawImageUnscaled(this.d(), rect);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0005966A File Offset: 0x0005786A
		private Image b()
		{
			if (this.c == null)
			{
				this.f();
			}
			return this.c;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00059680 File Offset: 0x00057880
		private Image c()
		{
			if (this.b == null)
			{
				this.e();
			}
			return this.b;
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00059696 File Offset: 0x00057896
		private Image d()
		{
			if (this.a == null)
			{
				this.g();
			}
			return this.a;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x000596AC File Offset: 0x000578AC
		private void e()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			int num = 63;
			for (int i = 0; i < 4; i++)
			{
				int num2 = i * num / 3;
				for (int j = 0; j < 4; j++)
				{
					int num3 = (4 - j) * num2 / 4;
					int alpha = num3;
					Color color = Color.FromArgb(alpha, this.a);
					bitmap.SetPixel(i, j, color);
				}
			}
			this.b = bitmap;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x00059718 File Offset: 0x00057918
		private void f()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			int num = 63;
			for (int i = 0; i < 4; i++)
			{
				int num2 = i * num / 3;
				for (int j = 3; j >= 0; j--)
				{
					int num3 = (4 - j) * num2 / 4;
					int alpha = num3;
					Color color = Color.FromArgb(alpha, this.a);
					bitmap.SetPixel(j, i, color);
				}
			}
			this.c = bitmap;
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00059784 File Offset: 0x00057984
		private void g()
		{
			Bitmap bitmap = new Bitmap(4, 4);
			for (int i = 0; i < 4; i++)
			{
				int num;
				switch (i)
				{
				case 1:
					num = 72;
					break;
				case 2:
					num = 47;
					break;
				case 3:
					num = 19;
					break;
				default:
					num = 72;
					break;
				}
				for (int j = 3; j >= 0; j--)
				{
					int num2 = (4 - j) * num / 4;
					int num3 = num2;
					if (num3 > 63)
					{
						num3 = 63;
					}
					Color color = Color.FromArgb(num3, this.a);
					bitmap.SetPixel(j, i, color);
				}
			}
			this.a = bitmap;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x00059817 File Offset: 0x00057A17
		internal void b(Rectangle A_1)
		{
			this.b = A_1;
			this.a();
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00059828 File Offset: 0x00057A28
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 15)
			{
				this.a(ref m);
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x040006E3 RID: 1763
		private Color a;

		// Token: 0x040006E4 RID: 1764
		private Bitmap a;

		// Token: 0x040006E5 RID: 1765
		private Bitmap b;

		// Token: 0x040006E6 RID: 1766
		private Bitmap c;

		// Token: 0x040006E7 RID: 1767
		internal Rectangle a = Rectangle.Empty;

		// Token: 0x040006E8 RID: 1768
		internal Rectangle b = Rectangle.Empty;
	}
}
