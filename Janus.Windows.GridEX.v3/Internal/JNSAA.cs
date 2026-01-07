using System;
using System.Drawing;
using System.Drawing.Text;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000C4 RID: 196
	internal class JNSAA : JNSP
	{
		// Token: 0x06001504 RID: 5380 RVA: 0x0008275E File Offset: 0x0008095E
		public JNSAA(Graphics g, JNSN item, int width, int height)
		{
			this.a(g, item, width, height);
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x00082774 File Offset: 0x00080974
		private new void a(Graphics A_1, JNSN A_2, int A_3, int A_4)
		{
			this.a = A_2;
			this.a = new Rectangle(0, 0, A_3, A_4);
			this.a = new Bitmap(A_3, A_4, A_1);
			IntPtr intPtr = JNSDB.a(IntPtr.Zero);
			this.a = new Bitmap(A_3, A_4);
			this.a = JNSDB.a(intPtr, A_3, A_4);
			JNSDB.a(IntPtr.Zero, intPtr);
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x000827DC File Offset: 0x000809DC
		internal override void Move()
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			IntPtr intPtr3 = IntPtr.Zero;
			IntPtr a_ = IntPtr.Zero;
			IntPtr intPtr4 = IntPtr.Zero;
			IntPtr hbitmap = this.a.GetHbitmap();
			try
			{
				int x = Cursor.Position.X;
				int y = Cursor.Position.Y;
				intPtr = JNSDB.a(IntPtr.Zero);
				Point point = new Point(x - this.b.X, y - this.b.Y);
				intPtr2 = JNSDB.d(intPtr);
				a_ = JNSDB.b(intPtr2, this.a);
				int num;
				int num2;
				if (this.a)
				{
					num = this.a.X - point.X;
					num2 = this.a.Y - point.Y;
				}
				else
				{
					num = 0;
					num2 = 0;
					JNSDB.a(intPtr2, 0, 0, this.a.Width, this.a.Height, intPtr, point.X, point.Y, 13369376);
				}
				intPtr4 = this.a(intPtr, point.X, point.Y, this.a.Width, this.a.Height);
				intPtr3 = JNSDB.d(intPtr);
				JNSDB.b(intPtr3, intPtr4);
				JNSDB.a(intPtr3, num, num2, this.a.Width, this.a.Height, intPtr2, 0, 0, 13369376);
				this.a(intPtr, hbitmap, point.X, point.Y, this.a.Width, this.a.Height);
				this.a(intPtr2, hbitmap, -num, -num2, this.a.Width, this.a.Height);
				if (this.a)
				{
					JNSDB.a(intPtr, this.a.X, this.a.Y, this.a.Width, this.a.Height, intPtr2, 0, 0, 13369376);
				}
				JNSDB.a(intPtr2, 0, 0, this.a.Width, this.a.Height, intPtr3, 0, 0, 13369376);
				this.a = point;
				this.a = true;
			}
			finally
			{
				if (intPtr2 != IntPtr.Zero)
				{
					JNSDB.b(intPtr2, a_);
					JNSDB.a(intPtr2);
				}
				if (zero != IntPtr.Zero)
				{
					JNSDB.b(zero);
				}
				if (intPtr4 != IntPtr.Zero)
				{
					JNSDB.b(intPtr4);
				}
				if (intPtr3 != IntPtr.Zero)
				{
					JNSDB.a(intPtr3);
				}
				if (hbitmap != IntPtr.Zero)
				{
					JNSDB.b(hbitmap);
				}
				JNSDB.a(JNSDB.a(), intPtr);
			}
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x00082ACC File Offset: 0x00080CCC
		private new void a(IntPtr A_1, IntPtr A_2, int A_3, int A_4, int A_5, int A_6)
		{
			IntPtr intPtr = JNSDB.d(A_1);
			IntPtr a_ = JNSDB.b(intPtr, A_2);
			JNSDB.a(A_1, A_3, A_4, A_5, A_6, intPtr, 0, 0, 13369376);
			JNSDB.b(intPtr, a_);
			JNSDB.a(intPtr);
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x00082B10 File Offset: 0x00080D10
		public override Graphics GetGraphics()
		{
			Graphics graphics = Graphics.FromImage(this.a);
			graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			return graphics;
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x00082B34 File Offset: 0x00080D34
		public override void EraseHeader()
		{
			IntPtr a_ = IntPtr.Zero;
			IntPtr a_2 = IntPtr.Zero;
			Graphics graphics = null;
			try
			{
				if (this.a && this.a != IntPtr.Zero)
				{
					a_2 = JNSDB.a();
					a_ = JNSDB.a(a_2);
					this.a(a_, this.a, this.a.X, this.a.Y, this.a.Width, this.a.Height);
				}
				this.a = false;
			}
			finally
			{
				if (graphics != null)
				{
					graphics.Dispose();
				}
				JNSDB.a(a_2, a_);
			}
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x00082BDC File Offset: 0x00080DDC
		public override void EraseArrows()
		{
			if (this.b == IntPtr.Zero)
			{
				return;
			}
			IntPtr intPtr = IntPtr.Zero;
			IntPtr a_ = IntPtr.Zero;
			Graphics graphics = null;
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				this.EraseHeader();
				a_ = JNSDB.a();
				intPtr = JNSDB.a(a_);
				graphics = Graphics.FromHdc(intPtr);
				this.a(intPtr, this.b, this.b.X, this.b.Y, this.b.Width, this.b.Height);
				this.Move();
			}
			finally
			{
				this.b = Rectangle.Empty;
				if (this.b != IntPtr.Zero)
				{
					JNSDB.b(this.b);
					this.b = IntPtr.Zero;
				}
				if (graphics != null)
				{
					graphics.Dispose();
					graphics = null;
				}
				JNSDB.a(a_, intPtr);
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x00082CD0 File Offset: 0x00080ED0
		private new void a(Graphics A_1, Rectangle A_2)
		{
			Pen pen = new Pen(Color.Red);
			for (int i = 0; i < 4; i++)
			{
				A_1.DrawLine(pen, 3, i, 6, i);
			}
			A_1.DrawLine(pen, 0, 4, 9, 4);
			A_1.DrawLine(pen, 1, 5, 8, 5);
			A_1.DrawLine(pen, 2, 6, 7, 6);
			A_1.DrawLine(pen, 3, 7, 6, 7);
			A_1.DrawLine(pen, 4, 8, 5, 8);
			for (int i = 1; i < 5; i++)
			{
				A_1.DrawLine(pen, 3, A_2.Height - i, 6, A_2.Height - i);
			}
			A_1.DrawLine(pen, 0, A_2.Height - 5, 9, A_2.Height - 5);
			A_1.DrawLine(pen, 1, A_2.Height - 6, 8, A_2.Height - 6);
			A_1.DrawLine(pen, 2, A_2.Height - 7, 7, A_2.Height - 7);
			A_1.DrawLine(pen, 3, A_2.Height - 8, 6, A_2.Height - 8);
			A_1.DrawLine(pen, 4, A_2.Height - 9, 5, A_2.Height - 9);
			pen.Dispose();
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x00082DF0 File Offset: 0x00080FF0
		public override void DrawArrows(Rectangle rect)
		{
			rect.Width = 0;
			rect.Inflate(5, 10);
			if (this.b != IntPtr.Zero && this.b == rect)
			{
				return;
			}
			this.EraseArrows();
			this.b = rect;
			IntPtr a_ = IntPtr.Zero;
			IntPtr a_2 = IntPtr.Zero;
			IntPtr intPtr = IntPtr.Zero;
			Graphics graphics = null;
			Bitmap bitmap = null;
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				this.EraseHeader();
				a_ = JNSDB.a();
				a_2 = JNSDB.a(a_);
				if (this.b != IntPtr.Zero)
				{
					JNSDB.b(this.b);
					this.b = IntPtr.Zero;
				}
				this.b = this.a(a_2, rect.Left, rect.Top, rect.Width, rect.Height);
				intPtr = this.a(a_2, rect.Left, rect.Top, rect.Width, rect.Height);
				bitmap = new Bitmap(rect.Width, rect.Height);
				graphics = Graphics.FromImage(bitmap);
				graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
				IntPtr hdc = graphics.GetHdc();
				this.a(hdc, intPtr, 0, 0, rect.Width, rect.Height);
				graphics.ReleaseHdc(hdc);
				this.a(graphics, this.b);
				JNSDB.b(intPtr);
				intPtr = bitmap.GetHbitmap();
				this.a(a_2, intPtr, rect.X, rect.Y, rect.Width, rect.Height);
				JNSDB.b(intPtr);
				this.Move();
			}
			catch
			{
			}
			finally
			{
				JNSDB.a(a_, a_2);
				if (graphics != null)
				{
					graphics.Dispose();
					graphics = null;
				}
				if (bitmap != null)
				{
					bitmap.Dispose();
					bitmap = null;
				}
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x00082FE8 File Offset: 0x000811E8
		private new IntPtr a(IntPtr A_1, int A_2, int A_3, int A_4, int A_5)
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			intPtr = JNSDB.a(A_1, A_4, A_5);
			IntPtr a_ = JNSDB.d(A_1);
			IntPtr a_2 = JNSDB.b(a_, intPtr);
			JNSDB.a(a_, 0, 0, A_4, A_5, A_1, A_2, A_3, 13369376);
			JNSDB.b(a_, a_2);
			JNSDB.a(a_);
			return intPtr;
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x00083040 File Offset: 0x00081240
		public override void Dispose()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != IntPtr.Zero)
			{
				JNSDB.b(this.a);
				this.a = IntPtr.Zero;
			}
			if (this.b != IntPtr.Zero)
			{
				JNSDB.b(this.b);
				this.b = IntPtr.Zero;
			}
		}

		// Token: 0x04000785 RID: 1925
		private const int _Deleted;

		// Token: 0x04000786 RID: 1926
		private new bool a;

		// Token: 0x04000787 RID: 1927
		private new Rectangle a;

		// Token: 0x04000788 RID: 1928
		private new Rectangle b;

		// Token: 0x04000789 RID: 1929
		private new Bitmap a;

		// Token: 0x0400078A RID: 1930
		private new IntPtr a;

		// Token: 0x0400078B RID: 1931
		private new Point a;

		// Token: 0x0400078C RID: 1932
		private new IntPtr b;
	}
}
