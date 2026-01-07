using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000127 RID: 295
	internal class JNSAR : NativeWindow
	{
		// Token: 0x06001C75 RID: 7285 RVA: 0x000B4EDC File Offset: 0x000B30DC
		public void a(Rectangle A_1, bool A_2, VisualStyle A_3, JanusColorScheme A_4)
		{
			CreateParams createParams = new CreateParams();
			this.d = A_2;
			this.a = A_3;
			this.a = A_4;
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
			JNSBI.a(base.Handle, 4);
			this.a();
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000B4F90 File Offset: 0x000B3190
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
			if (this.b)
			{
				this.b(graphics, a_);
			}
			if (this.c)
			{
				this.a(graphics, a_);
			}
			IntPtr intPtr = JNSBI.b(IntPtr.Zero);
			IntPtr intPtr2 = JNSBI.c(intPtr);
			IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			IntPtr a_2 = JNSBI.a(intPtr2, hbitmap);
			JNSBI.a a;
			a.a = this.b.Width;
			a.b = this.b.Height;
			JNSBI.j j;
			j.a = this.b.X;
			j.b = this.b.Y;
			JNSBI.j j2;
			j2.a = 0;
			j2.b = 0;
			JNSBI.f f = default(JNSBI.f);
			f.a = 0;
			f.c = byte.MaxValue;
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

		// Token: 0x06001C77 RID: 7287 RVA: 0x000B5128 File Offset: 0x000B3328
		protected void a(ref Message A_1)
		{
			JNSBI.g g = default(JNSBI.g);
			IntPtr a_ = JNSBI.a(A_1.HWnd, ref g);
			JNSBI.h h = default(JNSBI.h);
			JNSBI.a(A_1.HWnd, ref h);
			Rectangle a_2 = new Rectangle(0, 0, h.c - h.a, h.d - h.b);
			using (Graphics graphics = JNSBD.a(a_))
			{
				Bitmap bitmap = new Bitmap(this.b.Width, this.b.Height);
				using (Graphics.FromImage(bitmap))
				{
					if (this.b)
					{
						this.b(graphics, a_2);
					}
					if (this.c)
					{
						this.a(graphics, a_2);
					}
				}
				graphics.DrawImageUnscaled(bitmap, 0, 0);
				bitmap.Dispose();
				bitmap = null;
			}
			JNSBI.a(A_1.HWnd, ref g);
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x000B5234 File Offset: 0x000B3434
		private void a(Graphics A_1, Rectangle A_2)
		{
			A_2.Height -= 4;
			A_2.Width -= 4;
			Color color = Color.FromArgb(0, 0, 0, 0);
			Color color2;
			if (this.d && this.a != VisualStyle.Office2003 && this.a != VisualStyle.VS2005)
			{
				color2 = Color.FromArgb(113, 0, 0, 0);
				if (this.e)
				{
					JNSBD.b(A_1, new Point(A_2.Right, A_2.Y + 4), 24, 24, Color.Empty);
				}
			}
			else
			{
				Color color3 = Color.Empty;
				if (this.d && (this.a == VisualStyle.Office2003 || this.a == VisualStyle.Office2007))
				{
					color3 = JNSBD.a(ColorName.Highlight, this.a);
				}
				color2 = Color.FromArgb(75, color3);
				if (this.e)
				{
					JNSBD.b(A_1, new Point(A_2.Right, A_2.Y + 4), 12, 12, color3);
				}
			}
			int num = 8;
			if (!this.e)
			{
				num = 0;
			}
			Rectangle rect = new Rectangle(A_2.Right - 1, A_2.Y + num, 5, A_2.Height - num);
			if (rect.Width > 0 && rect.Height > 0)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color2, color, 0f);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000B5384 File Offset: 0x000B3584
		internal void a(Rectangle A_1)
		{
			this.b = A_1;
			this.a();
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000B5394 File Offset: 0x000B3594
		private void b(Graphics A_1, Rectangle A_2)
		{
			A_2.Height -= 4;
			A_2.Width -= 4;
			Color color = Color.FromArgb(0, 0, 0, 0);
			Color color2;
			if (this.d && this.a != VisualStyle.Office2003 && this.a != VisualStyle.VS2005)
			{
				color2 = Color.FromArgb(113, 0, 0, 0);
				if (this.f || !this.a)
				{
					JNSBD.a(A_1, new Point(A_2.X + 4, A_2.Bottom), 24, 24, Color.Empty);
				}
				if (this.f || this.a)
				{
					JNSBD.b(A_1, new Point(A_2.Right, A_2.Bottom), 92, -24, Color.Empty);
				}
			}
			else
			{
				Color color3 = Color.Empty;
				if (this.d && (this.a == VisualStyle.Office2003 || this.a == VisualStyle.Office2007))
				{
					color3 = JNSBD.a(ColorName.Highlight, this.a);
				}
				color2 = Color.FromArgb(75, color3);
				if (this.f || !this.a)
				{
					JNSBD.a(A_1, new Point(A_2.X + 4, A_2.Bottom), 12, 12, color3);
				}
				if (this.f || this.a)
				{
					JNSBD.b(A_1, new Point(A_2.Right, A_2.Bottom), 48, -12, color3);
				}
			}
			Rectangle rect;
			if (this.f || !this.a)
			{
				rect = new Rectangle(A_2.X + 8, A_2.Bottom - 1, A_2.Width - 8, 5);
			}
			else
			{
				rect = new Rectangle(A_2.X, A_2.Bottom - 1, A_2.Width, 5);
			}
			if (rect.Width > 0 && rect.Height > 0)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, color2, color, 90f);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
			}
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x000B5580 File Offset: 0x000B3780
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

		// Token: 0x04000BD0 RID: 3024
		internal bool a;

		// Token: 0x04000BD1 RID: 3025
		internal bool b = true;

		// Token: 0x04000BD2 RID: 3026
		internal bool c = true;

		// Token: 0x04000BD3 RID: 3027
		private bool d;

		// Token: 0x04000BD4 RID: 3028
		private VisualStyle a = VisualStyle.OfficeXP;

		// Token: 0x04000BD5 RID: 3029
		private JanusColorScheme a;

		// Token: 0x04000BD6 RID: 3030
		internal bool e = true;

		// Token: 0x04000BD7 RID: 3031
		internal bool f = true;

		// Token: 0x04000BD8 RID: 3032
		internal Rectangle a = Rectangle.Empty;

		// Token: 0x04000BD9 RID: 3033
		internal Rectangle b = Rectangle.Empty;
	}
}
