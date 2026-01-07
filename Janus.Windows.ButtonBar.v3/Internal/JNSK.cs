using System;
using System.Drawing;
using System.Drawing.Text;
using System.Security;
using System.Security.Permissions;

namespace Janus.Windows.ButtonBar.Internal
{
	// Token: 0x0200002F RID: 47
	internal class JNSK
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x0001AB8F File Offset: 0x00018D8F
		internal JNSK(ButtonBarItem item, int width, int height)
		{
			this.a(item, width, height);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001ABA0 File Offset: 0x00018DA0
		private void a(ButtonBarItem A_1, int A_2, int A_3)
		{
			this.a = A_1;
			this.a = new Rectangle(0, 0, A_2, A_3);
			this.b = new Bitmap(A_2, A_3);
			this.a = new Bitmap(A_2, A_3);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0001ABD4 File Offset: 0x00018DD4
		internal void a(Point A_1)
		{
			this.a.Location = A_1;
			IntPtr intPtr = IntPtr.Zero;
			Graphics graphics = null;
			try
			{
				intPtr = JNSO.a(JNSO.a());
				graphics = Graphics.FromHdc(intPtr);
				this.b = this.a(intPtr, A_1.X, A_1.Y, this.a.Width, this.a.Height);
				graphics.DrawImageUnscaled(this.a, A_1.X, A_1.Y);
			}
			finally
			{
				if (graphics != null)
				{
					graphics.Dispose();
					graphics = null;
				}
				JNSO.a(JNSO.a(), intPtr);
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0001AC7C File Offset: 0x00018E7C
		public Graphics a()
		{
			return Graphics.FromImage(this.a);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001AC8C File Offset: 0x00018E8C
		public void a()
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr a_ = IntPtr.Zero;
			Graphics graphics = null;
			try
			{
				if (this.b != null)
				{
					a_ = JNSO.a();
					intPtr = JNSO.a(a_);
					graphics = Graphics.FromHdc(intPtr);
					graphics.DrawImageUnscaled(this.b, this.a.X, this.a.Y);
				}
			}
			finally
			{
				if (graphics != null)
				{
					graphics.Dispose();
				}
				JNSO.a(a_, intPtr);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001AD0C File Offset: 0x00018F0C
		private Bitmap a(IntPtr A_1, int A_2, int A_3, int A_4, int A_5)
		{
			Graphics graphics = null;
			IntPtr a_ = IntPtr.Zero;
			Bitmap bitmap;
			try
			{
				bitmap = new Bitmap(A_4, A_5);
				graphics = Graphics.FromImage(bitmap);
				graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
				a_ = graphics.GetHdc();
				JNSO.a(a_, 0, 0, A_4, A_5, A_1, A_2, A_3, 13369376);
			}
			finally
			{
				if (graphics != null)
				{
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission.Assert();
					try
					{
						graphics.ReleaseHdc(A_1);
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					graphics.Dispose();
					graphics = null;
				}
			}
			return bitmap;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0001AD9C File Offset: 0x00018F9C
		public void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x040001E0 RID: 480
		internal ButtonBarItem a;

		// Token: 0x040001E1 RID: 481
		private Rectangle a;

		// Token: 0x040001E2 RID: 482
		private Bitmap a;

		// Token: 0x040001E3 RID: 483
		private Bitmap b;
	}
}
