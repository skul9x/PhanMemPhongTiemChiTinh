using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000E8 RID: 232
	internal class JNSBH
	{
		// Token: 0x060016DC RID: 5852 RVA: 0x0008C8C1 File Offset: 0x0008AAC1
		internal JNSBH()
		{
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x0008C8CC File Offset: 0x0008AACC
		internal void a(Graphics A_1, Rectangle A_2)
		{
			Color.FromArgb(128, Color.Black);
			Color.FromArgb(24, Color.Black);
			Color.FromArgb(0, Color.Black);
			Rectangle rect = new Rectangle(A_2.Right, A_2.Top, 5, 5);
			A_1.DrawImageUnscaled(this.b(), rect);
			int num = 80;
			for (int i = 0; i < 5; i++)
			{
				Brush brush = new SolidBrush(Color.FromArgb(num, Color.Black));
				if (A_2.Height > 5)
				{
					A_1.FillRectangle(brush, A_2.Right + i, A_2.Y + 5, 1, A_2.Height - 5);
				}
				if (A_2.Width > 5)
				{
					A_1.FillRectangle(brush, A_2.X + 5, A_2.Bottom + i, A_2.Width - 5, 1);
				}
				brush.Dispose();
				num -= 12;
			}
			rect = new Rectangle(A_2.Left, A_2.Bottom, 5, 5);
			A_1.DrawImageUnscaled(this.a(), rect);
			rect = new Rectangle(A_2.Right, A_2.Bottom, 5, 5);
			A_1.DrawImageUnscaled(this.c(), rect);
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x0008C9F3 File Offset: 0x0008ABF3
		internal void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
			}
			if (this.c != null)
			{
				this.c.Dispose();
			}
			if (this.b != null)
			{
				this.b.Dispose();
			}
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x0008CA2E File Offset: 0x0008AC2E
		private Image a()
		{
			if (this.a == null)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x0008CA44 File Offset: 0x0008AC44
		private Image b()
		{
			if (this.b == null)
			{
				this.c();
			}
			return this.b;
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x0008CA5A File Offset: 0x0008AC5A
		private Image c()
		{
			if (this.c == null)
			{
				this.d();
			}
			return this.c;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x0008CA70 File Offset: 0x0008AC70
		private void b()
		{
			Bitmap bitmap = new Bitmap(5, 5);
			int num = 77;
			int num2 = 12;
			for (int i = 4; i >= 0; i--)
			{
				int num3 = num;
				for (int j = 0; j < 5; j++)
				{
					Color color = Color.FromArgb(num3, Color.Black);
					bitmap.SetPixel(i, j, color);
					num3 -= num2;
				}
				num -= 12;
				num2 -= 2;
			}
			this.a = bitmap;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x0008CADC File Offset: 0x0008ACDC
		private void c()
		{
			Bitmap bitmap = new Bitmap(5, 5);
			int num = 77;
			int num2 = 12;
			for (int i = 4; i >= 0; i--)
			{
				int num3 = num;
				for (int j = 0; j < 5; j++)
				{
					Color color = Color.FromArgb(num3, Color.Black);
					bitmap.SetPixel(j, i, color);
					num3 -= num2;
				}
				num -= 12;
				num2 -= 2;
			}
			this.b = bitmap;
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x0008CB48 File Offset: 0x0008AD48
		private void d()
		{
			Bitmap bitmap = new Bitmap(5, 5);
			int num = 77;
			int num2 = 12;
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					int alpha = num - num2 * j;
					Color color = Color.FromArgb(alpha, Color.Black);
					bitmap.SetPixel(j, i, color);
				}
				num -= 12;
				num2 -= 2;
			}
			this.c = bitmap;
		}

		// Token: 0x0400087D RID: 2173
		private const int _Deleted;

		// Token: 0x0400087E RID: 2174
		private const int $FD$287;

		// Token: 0x0400087F RID: 2175
		private const int $FD$288;

		// Token: 0x04000880 RID: 2176
		private Bitmap a;

		// Token: 0x04000881 RID: 2177
		private Bitmap b;

		// Token: 0x04000882 RID: 2178
		private Bitmap c;
	}
}
