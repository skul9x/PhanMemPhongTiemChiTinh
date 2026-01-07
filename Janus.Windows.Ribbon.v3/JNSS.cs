using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000054 RID: 84
	internal class JNSS : JNSR
	{
		// Token: 0x06000903 RID: 2307 RVA: 0x0003D7D4 File Offset: 0x0003B9D4
		public JNSS(Form form, Ribbon ribbon) : base(form, ribbon)
		{
			this.b = 30;
			this.a = 8;
			if (this.a.p())
			{
				this.a.Height -= this.b + base.e() + this.b;
				return;
			}
			this.AddOffsetHeight();
			this.a.Width++;
			if (this.a.WindowState == FormWindowState.Maximized)
			{
				JNSAU.a(this.a.Handle, IntPtr.Zero, 0, 0, 0, 0, 51U);
				this.a.ResumeLayout();
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0003D87A File Offset: 0x0003BA7A
		public override JNSDG ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a;
				}
				return base.ColorScheme;
			}
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0003D896 File Offset: 0x0003BA96
		internal override void InvalidateNonClientArea()
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0003D898 File Offset: 0x0003BA98
		internal override void Refresh()
		{
			Rectangle rect = new Rectangle(0, 0, this.a.Width, this.a.Height);
			if (rect.Width <= 0 || rect.Height <= 0)
			{
				return;
			}
			rect.Height = this.b;
			IntPtr intPtr = JNSAU.a(this.a.Handle, IntPtr.Zero, 19U);
			if (intPtr == IntPtr.Zero)
			{
				return;
			}
			IntPtr intPtr2 = JNSAU.b(intPtr);
			IntPtr intPtr3 = JNSAU.a(intPtr, rect.Width, rect.Height);
			try
			{
				JNSAU.a(intPtr2, intPtr3);
				JNSAU.a(intPtr2, 0, 0, rect.Width, rect.Height, intPtr, 0, 0, 13369376);
				Graphics graphics = Graphics.FromHdc(intPtr2);
				graphics.FillRectangle(Brushes.Black, rect);
				if (base.l() != null)
				{
					base.l().a(graphics, base.b());
				}
				JNSAU.a(intPtr, 0, 0, rect.Width, rect.Height, intPtr2, 0, 0, 13369376);
				graphics.Dispose();
			}
			finally
			{
				JNSAU.a(intPtr3);
				JNSAU.a(intPtr2);
				JNSAU.a(this.a.Handle, intPtr);
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0003D9D8 File Offset: 0x0003BBD8
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (!this.a.k() || this.a.m() == null || this.a.m().Disposing)
			{
				base.WndProc(ref m);
				return;
			}
			int msg = m.Msg;
			if (msg <= 20)
			{
				if (msg == 12)
				{
					base.a(ref m);
					return;
				}
				if (msg == 15)
				{
					this.h(ref m);
					return;
				}
				if (msg == 20)
				{
					if (this.a != null && this.a != null && this.a.Modal)
					{
						this.a.Region = null;
						base.WndProc(ref m);
						this.a.N();
						return;
					}
					base.WndProc(ref m);
					return;
				}
			}
			else if (msg <= 165)
			{
				switch (msg)
				{
				case 131:
					this.j(ref m);
					return;
				case 132:
					this.b(ref m);
					return;
				case 133:
					break;
				case 134:
					if (this.a.WindowState == FormWindowState.Minimized)
					{
						base.WndProc(ref m);
						return;
					}
					if (this.a.IsMdiContainer)
					{
						base.WndProc(ref m);
						this.a.Invalidate();
						this.Refresh();
						return;
					}
					base.WndProc(ref m);
					return;
				default:
					switch (msg)
					{
					case 161:
						this.c(ref m);
						this.a++;
						return;
					case 162:
						this.e(ref m);
						return;
					case 163:
						this.i(ref m);
						return;
					case 164:
						this.g(ref m);
						return;
					case 165:
						this.f(ref m);
						return;
					}
					break;
				}
			}
			else
			{
				if (msg == 174)
				{
					return;
				}
				if (msg == 274)
				{
					int num = (int)m.WParam & 65520;
					if (num != 61472)
					{
						if (num != 61488)
						{
							if (num == 61728)
							{
								this.a.e(false);
								this.a();
								this.a = false;
								base.WndProc(ref m);
								if (!this.a && this.a.WindowState != FormWindowState.Maximized)
								{
									this.AddOffsetHeight();
								}
								this.a = false;
								this.a.Refresh();
								return;
							}
						}
						else
						{
							this.a.e(true);
							this.a();
							this.a = true;
							this.a = false;
							this.a.Refresh();
						}
					}
					else
					{
						if (this.a)
						{
							this.a = true;
						}
						this.a = false;
					}
					base.WndProc(ref m);
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0003DC54 File Offset: 0x0003BE54
		internal new void a(ref Message A_1)
		{
			IntPtr zero = IntPtr.Zero;
			if (this.a != null && this.a.WindowState != FormWindowState.Minimized)
			{
				foreach (Form form in this.a.MdiChildren)
				{
					if (form.IsHandleCreated)
					{
						JNSAU.a(form.Handle, IntPtr.Zero, IntPtr.Zero, 1025);
					}
				}
				this.a.Invalidate();
				this.Refresh();
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0003DCD0 File Offset: 0x0003BED0
		private new void b(ref Message A_1)
		{
			IntPtr intPtr = IntPtr.Zero;
			JNSAU.a(A_1.HWnd, A_1.Msg, A_1.WParam, A_1.LParam, ref intPtr);
			if (intPtr == (IntPtr)0L)
			{
				Point screenPt = new Point(A_1.LParam.ToInt32());
				Point point = this.PointToClient(screenPt);
				if (this.a.FormBorderStyle == FormBorderStyle.Sizable || (this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow && this.a.WindowState != FormWindowState.Maximized))
				{
					int num = this.a.ClientRectangle.Width + this.a;
					if (point.Y <= base.e())
					{
						if (point.X <= 16)
						{
							A_1.Result = (IntPtr)13L;
							return;
						}
						if (point.X >= num)
						{
							A_1.Result = (IntPtr)14L;
							return;
						}
						A_1.Result = (IntPtr)12L;
						return;
					}
				}
				if (base.l() == null || !base.l().a().Contains(point))
				{
					A_1.Result = intPtr;
					base.WndProc(ref A_1);
					return;
				}
				if (base.l().a(point))
				{
					intPtr = (IntPtr)19L;
				}
				else
				{
					intPtr = (IntPtr)2L;
				}
			}
			A_1.Result = intPtr;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0003DE24 File Offset: 0x0003C024
		private new void c(ref Message A_1)
		{
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point a_ = this.PointToClient(screenPt);
			if (base.l() != null && base.l().d(a_))
			{
				A_1.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref A_1);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0003DE78 File Offset: 0x0003C078
		private new void d(ref Message A_1)
		{
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point a_ = this.PointToClient(screenPt);
			if (base.l() != null && base.l().a(a_))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref A_1);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0003DED4 File Offset: 0x0003C0D4
		private new void e(ref Message A_1)
		{
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point a_ = this.PointToClient(screenPt);
			if (base.l() != null && base.l().a(a_, MouseButtons.Left))
			{
				A_1.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref A_1);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0003DF2C File Offset: 0x0003C12C
		private new void f(ref Message A_1)
		{
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point a_ = this.PointToClient(screenPt);
			if (base.l() != null && base.l().a(a_, MouseButtons.Right))
			{
				A_1.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref A_1);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0003DF84 File Offset: 0x0003C184
		private void g(ref Message A_1)
		{
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point a_ = this.PointToClient(screenPt);
			if (base.l() != null && base.l().b(a_))
			{
				A_1.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref A_1);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0003DFD7 File Offset: 0x0003C1D7
		internal override void DrawHeader(Graphics g)
		{
			if (base.l() != null && this.a != null)
			{
				base.l().a(g, base.b());
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0003DFFC File Offset: 0x0003C1FC
		private void h(ref Message A_1)
		{
			base.WndProc(ref A_1);
			if (this.a != null && this.a.WindowState != FormWindowState.Minimized)
			{
				Rectangle rect = new Rectangle(0, 0, this.a.Width, this.a.Height);
				if (rect.Width <= 0 || rect.Height <= 0)
				{
					return;
				}
				rect.Height = this.b;
				IntPtr intPtr = JNSAU.a(A_1.HWnd, A_1.WParam, 19U);
				if (intPtr == IntPtr.Zero)
				{
					return;
				}
				IntPtr intPtr2 = JNSAU.b(intPtr);
				IntPtr intPtr3 = JNSAU.a(intPtr, rect.Width, rect.Height);
				try
				{
					JNSAU.a(intPtr2, intPtr3);
					JNSAU.a(intPtr2, 0, 0, rect.Width, rect.Height, intPtr, 0, 0, 13369376);
					Graphics graphics = Graphics.FromHdc(intPtr2);
					graphics.FillRectangle(Brushes.Black, rect);
					if (base.l() != null)
					{
						base.l().a(graphics, base.b());
					}
					JNSAU.a(intPtr, 0, 0, rect.Width, rect.Height, intPtr2, 0, 0, 13369376);
					graphics.Dispose();
				}
				finally
				{
					JNSAU.a(intPtr3);
					JNSAU.a(intPtr2);
					JNSAU.a(A_1.HWnd, intPtr);
				}
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0003E158 File Offset: 0x0003C358
		private void i(ref Message A_1)
		{
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point a_ = this.PointToClient(screenPt);
			if (base.l() != null && base.l().c(a_))
			{
				A_1.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref A_1);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0003E1AC File Offset: 0x0003C3AC
		internal override void AddOffsetHeight()
		{
			int num = SystemInformation.CaptionHeight;
			if (this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow)
			{
				num = SystemInformation.ToolWindowCaptionHeight;
			}
			Size size = SystemInformation.FrameBorderSize;
			if (this.a.FormBorderStyle == FormBorderStyle.FixedDialog || this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.FixedSingle || this.a.FormBorderStyle == FormBorderStyle.Fixed3D)
			{
				size = SystemInformation.FixedFrameBorderSize;
			}
			int num2 = num;
			if (num < 26)
			{
			}
			int num3 = this.a.Height - num2 - size.Height * 2;
			int num4 = this.a.Height - base.d();
			int num5 = this.a.Width - size.Width * 2;
			int num6 = this.a.Width - this.a * 2;
			if (num3 != num4)
			{
				int num7 = num3 - num4;
				this.a.Height += num7;
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0003E2B0 File Offset: 0x0003C4B0
		private void j(ref Message A_1)
		{
			if (this.a != null && this.a.FormBorderStyle == FormBorderStyle.None)
			{
				return;
			}
			Rectangle captionBounds;
			if (A_1.WParam == IntPtr.Zero)
			{
				JNSAU.f a_ = (JNSAU.f)A_1.GetLParam(typeof(JNSAU.f));
				JNSAU.f f = this.a(a_);
				captionBounds = new Rectangle(0, 0, f.c - f.a, f.d - f.b - this.b);
				Marshal.StructureToPtr(f, A_1.LParam, false);
				A_1.Result = IntPtr.Zero;
			}
			else
			{
				JNSAU.i i = (JNSAU.i)A_1.GetLParam(typeof(JNSAU.i));
				JNSAU.f a_2 = i.a;
				JNSAU.f f = this.a(a_2);
				captionBounds = new Rectangle(0, 0, f.c - f.a, f.d - f.b);
				i.a = f;
				Marshal.StructureToPtr(i, A_1.LParam, false);
				A_1.Result = IntPtr.Zero;
			}
			this.a();
			this.SetCaptionBounds(captionBounds);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0003E3D4 File Offset: 0x0003C5D4
		private new JNSAU.f a(JNSAU.f A_1)
		{
			this.a = SystemInformation.FrameBorderSize.Width;
			if (this.a.FormBorderStyle == FormBorderStyle.FixedDialog || this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.FixedSingle || this.a.FormBorderStyle == FormBorderStyle.Fixed3D)
			{
				this.a = SystemInformation.FixedFrameBorderSize.Width;
			}
			else if (this.a < 8)
			{
				this.a = 8;
			}
			this.a.a(new Size(this.a, 8));
			JNSAU.f result = default(JNSAU.f);
			result.a = A_1.a + this.a;
			result.b = A_1.b;
			result.c = A_1.c - this.a;
			result.d = A_1.d - this.a;
			if (this.a && result.d >= SystemInformation.VirtualScreen.Bottom)
			{
				result.d = SystemInformation.VirtualScreen.Bottom - 1;
			}
			return result;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0003E4F4 File Offset: 0x0003C6F4
		private new void a()
		{
			this.b = this.a.j;
			int width = SystemInformation.BorderSize.Width;
			JNSAU.b b;
			b.c = this.b;
			b.a = 0;
			b.b = 0;
			b.d = 0;
			JNSAU.a(this.a.Handle, ref b);
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0003E558 File Offset: 0x0003C758
		internal override void SetCaptionBounds(Rectangle clientRect)
		{
			if (this.a != null)
			{
				Size size = new Size(SystemInformation.CaptionButtonSize.Width, SystemInformation.CaptionButtonSize.Height);
				if (this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow)
				{
					size = new Size(SystemInformation.ToolWindowCaptionButtonSize.Width, SystemInformation.ToolWindowCaptionButtonSize.Height);
				}
				int b = this.b;
				int height = size.Height;
				int num = clientRect.Right;
				if (base.h())
				{
					num -= 43;
				}
				if (base.g())
				{
					num -= 26;
					num -= 26;
				}
				if (base.f())
				{
					num -= 26;
				}
				this.a.a(num);
				if (base.l() != null)
				{
					base.l().a(new Size(this.a, this.a));
					if (!this.a.n())
					{
						bool flag = this.a;
						base.l().a(new Rectangle(0, 0, num - this.a, this.b));
					}
					else
					{
						base.l().a(new Rectangle(0, 4, num - this.a, this.b - 4));
					}
					base.l().d();
				}
			}
		}

		// Token: 0x0400053F RID: 1343
		private new const int _Deleted;

		// Token: 0x04000540 RID: 1344
		private const int $FD$D8;

		// Token: 0x04000541 RID: 1345
		private const int $FD$D9;

		// Token: 0x04000542 RID: 1346
		private new bool a;

		// Token: 0x04000543 RID: 1347
		private new int a;
	}
}
