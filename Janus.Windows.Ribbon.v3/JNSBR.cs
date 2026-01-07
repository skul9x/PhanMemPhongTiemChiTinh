using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000D3 RID: 211
	internal class JNSBR : JNSR
	{
		// Token: 0x06000EFA RID: 3834 RVA: 0x000644F8 File Offset: 0x000626F8
		public JNSBR(Form form, OfficeFormAdorner formAdorner) : base(form, null)
		{
			this.c = new JNSC();
			this.e = new JNSC();
			this.d = new JNSC();
			this.f = new JNSC();
			if (!form.ControlBox && form.Text.Length == 0)
			{
				this.b = 0;
			}
			this.a = formAdorner;
			base.a();
			this.SetCaptionBounds(form.ClientRectangle);
			form.Resize += base.b;
			base.b(null, EventArgs.Empty);
			if (!this.a.h())
			{
				int num = SystemInformation.CaptionHeight;
				if (form.FormBorderStyle == FormBorderStyle.FixedToolWindow || form.FormBorderStyle == FormBorderStyle.SizableToolWindow)
				{
					num = SystemInformation.ToolWindowCaptionHeight;
				}
				if (!form.ControlBox && form.Text.Length == 0)
				{
					num = 0;
				}
				int num2 = form.Height - num - SystemInformation.FrameBorderSize.Height * 2;
				int num3 = form.Height - this.b - this.a * 2;
				if (num2 != num3)
				{
					int num4 = num2 - num3;
					form.Height += num4;
				}
			}
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00064615 File Offset: 0x00062815
		internal new void a()
		{
			if (this.a != null)
			{
				this.a.Resize += this.a;
			}
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00064638 File Offset: 0x00062838
		private new void a(object A_1, EventArgs A_2)
		{
			if (!this.b)
			{
				this.b = true;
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
				this.a.Resize -= this.a;
				if (this.a.h())
				{
					if (num < 26)
					{
						num = 26;
					}
					int num3 = this.a.Width - size.Width * 2;
					int num4 = this.a.Width - this.a * 2;
					int num5 = this.a.Height - num2 - size.Height * 2;
					int num6 = this.a.Height - num - this.a * 2;
					if (num5 != num6)
					{
						int num7 = num5 - num6;
						this.a.Height += num7;
					}
					if (num3 != num4)
					{
						int num8 = num3 - num4;
						this.a.Width += num8;
					}
				}
				this.b = false;
			}
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00064798 File Offset: 0x00062998
		internal new void b(object A_1, EventArgs A_2)
		{
			if (this.a.Visible && this.a != null && this.a.h())
			{
				int num = SystemInformation.CaptionHeight;
				if (this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow)
				{
					num = SystemInformation.ToolWindowCaptionHeight;
				}
				Size size = SystemInformation.FrameBorderSize;
				if (this.a.FormBorderStyle == FormBorderStyle.FixedDialog || this.a.FormBorderStyle == FormBorderStyle.FixedSingle || this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.Fixed3D)
				{
					size = SystemInformation.FixedFrameBorderSize;
				}
				if (!this.a.ControlBox && this.a.Text.Length == 0)
				{
					num = 0;
				}
				int num2 = num;
				this.a.VisibleChanged -= this.b;
				if (this.a.h())
				{
					int num3 = this.a.Width - size.Width * 2;
					int num4 = this.a.Width - this.a * 2;
					if (num < 26)
					{
						num = 26;
					}
					if (!this.a.ControlBox)
					{
						if (this.a.Text.Length == 0)
						{
							num = -(size.Height - this.a) * 2;
						}
						else if (size.Height > this.a)
						{
							num += num2 + size.Height - (num + this.a);
						}
						else
						{
							num -= num2 + size.Height - (num + this.a);
						}
						num4 += (size.Height - this.a) * 2;
					}
					int num5 = this.a.Height - num2 - size.Height * 2;
					int num6 = this.a.Height - num - this.a * 2;
					if (num5 != num6)
					{
						int num7 = num5 - num6;
						this.a.Height += num7;
					}
					if (num3 != num4)
					{
						int num8 = num3 - num4;
						this.a.Width += num8;
						return;
					}
				}
				else if (num < 26)
				{
					this.a.Height += 26 - num;
				}
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x000649CC File Offset: 0x00062BCC
		internal override void Dispose()
		{
			base.Dispose();
			this.a.VisibleChanged -= this.b;
			this.a.Resize -= base.b;
			this.a.Resize -= this.a;
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x00064A24 File Offset: 0x00062C24
		public override JNSDG ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a;
				}
				return null;
			}
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00064A3C File Offset: 0x00062C3C
		public new string b()
		{
			string text = global::a.a("");
			if (this.a != null && this.a.Form != null)
			{
				text = this.a.DocumentName;
				if (text.Length > 0 && this.a.ApplicationName.Length > 0)
				{
					text += global::a.a("ᒉᒖᒉ");
				}
			}
			return text;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00064AA4 File Offset: 0x00062CA4
		public new string c()
		{
			string result = global::a.a("");
			if (this.a != null && this.a.Form != null)
			{
				result = this.a.ApplicationName;
			}
			return result;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00064AE0 File Offset: 0x00062CE0
		public new Font d()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != null && this.a.TitleBarFont != null)
			{
				this.a = new Font(this.a.TitleBarFont.FontFamily, SystemFonts.CaptionFont.Size, this.a.TitleBarFont.Style);
				return this.a;
			}
			if (this.a != null && this.a.TitleBarFont != null)
			{
				this.a = new Font(this.a.TitleBarFont.FontFamily, SystemFonts.CaptionFont.Size, this.a.TitleBarFont.Style);
				return this.a;
			}
			return SystemFonts.CaptionFont;
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00064BA4 File Offset: 0x00062DA4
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
				base.q();
				base.r();
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00064C1A File Offset: 0x00062E1A
		private new void e()
		{
			if (this.a != null && this.a.WindowState != FormWindowState.Minimized)
			{
				base.r();
			}
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00064C38 File Offset: 0x00062E38
		private new void b(ref Message A_1)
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

		// Token: 0x06000F06 RID: 3846 RVA: 0x00064C90 File Offset: 0x00062E90
		private new void c(ref Message A_1)
		{
			if (this.a != null && this.a.h())
			{
				base.b(null);
				base.WndProc(ref A_1);
				return;
			}
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point pt = this.PointToClient(screenPt);
			if (this.e.a && this.e.b)
			{
				Rectangle rectangle = this.e.a;
				if (rectangle.Contains(pt))
				{
					base.b(this.e);
					this.a(this.e, A_1.HWnd, (IntPtr)61472L);
					A_1.Result = IntPtr.Zero;
					return;
				}
			}
			if (this.d.a && this.d.b)
			{
				Rectangle rectangle2 = this.d.a;
				if (rectangle2.Contains(pt))
				{
					base.b(this.d);
					if (this.a.WindowState == FormWindowState.Maximized)
					{
						this.a(this.d, A_1.HWnd, (IntPtr)61728L);
					}
					else
					{
						this.a(this.d, A_1.HWnd, (IntPtr)61488L);
					}
					A_1.Result = IntPtr.Zero;
					return;
				}
			}
			if (this.c.a)
			{
				Rectangle rectangle3 = this.c.a;
				if (rectangle3.Contains(pt))
				{
					base.b(this.c);
					this.a(this.c, A_1.HWnd, (IntPtr)61536L);
					A_1.Result = IntPtr.Zero;
					return;
				}
			}
			if (this.f.a)
			{
				Rectangle rectangle4 = this.f.a;
				if (rectangle4.Contains(pt))
				{
					base.b(this.f);
					this.a(this.f, A_1.HWnd, (IntPtr)61824L);
					A_1.Result = IntPtr.Zero;
					return;
				}
			}
			base.b(null);
			base.WndProc(ref A_1);
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00064E9C File Offset: 0x0006309C
		internal override void InvalidateNonClientArea()
		{
			if (this.a != null && !this.a.IsDisposed && !this.a.Disposing)
			{
				try
				{
					base.q();
					JNSAU.a(this.a.Handle, IntPtr.Zero, IntPtr.Zero, 1025);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00064F08 File Offset: 0x00063108
		internal override void Refresh()
		{
			if (this.a != null && !this.a.IsDisposed && !this.a.Disposing)
			{
				try
				{
					base.q();
					JNSAU.a(this.a.Handle, IntPtr.Zero, IntPtr.Zero, 1025);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00064F74 File Offset: 0x00063174
		private new JNSAU.f a(JNSAU.f A_1)
		{
			this.a = SystemInformation.FrameBorderSize.Width;
			if (this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.FixedSingle || this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.Fixed3D)
			{
				this.a = SystemInformation.FixedFrameBorderSize.Width;
			}
			if (this.a != 4)
			{
				this.a = 4;
			}
			if (this.a != null)
			{
				this.a.a(new Size(this.a, this.a));
			}
			int num = this.a;
			int num2 = SystemInformation.CaptionHeight;
			if (this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow)
			{
				num2 = SystemInformation.ToolWindowCaptionHeight;
			}
			if (num2 < 26)
			{
				num2 = 26;
			}
			if (!this.a.ControlBox && this.a.Text.Length == 0)
			{
				num2 = 0;
			}
			this.b = num2;
			JNSAU.f result = default(JNSAU.f);
			result.a = A_1.a + num;
			result.b = A_1.b + num2 + num;
			result.c = A_1.c - num;
			result.d = A_1.d - base.d();
			if (this.a && result.d >= SystemInformation.VirtualScreen.Bottom)
			{
				result.d = SystemInformation.VirtualScreen.Bottom - 1;
			}
			return result;
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x000650FC File Offset: 0x000632FC
		private new void d(ref Message A_1)
		{
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point point = this.PointToClient(screenPt);
			if (this.c.a && this.c.a.Contains(point))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			if (this.d.a && this.d.b && this.d.a.Contains(point))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			if (this.e.a && this.e.b && this.e.a.Contains(point))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			if (this.f.a && this.f.a.Contains(point))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			if (base.l() != null && base.l().a(point))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
			}
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x00065230 File Offset: 0x00063430
		private new void e(ref Message A_1)
		{
			if (this.a != null && this.a.FormBorderStyle == FormBorderStyle.None)
			{
				return;
			}
			if (this.a != this.a.WindowState && this.a.WindowState == FormWindowState.Normal)
			{
				this.a = this.a.WindowState;
				this.AddOffsetHeight();
				return;
			}
			this.a = this.a.WindowState;
			Rectangle captionBounds;
			if (A_1.WParam == IntPtr.Zero)
			{
				JNSAU.f a_ = (JNSAU.f)A_1.GetLParam(typeof(JNSAU.f));
				JNSAU.f f = this.a(a_);
				captionBounds = new Rectangle(0, 0, f.c - f.a, f.d - f.b);
				Marshal.StructureToPtr(f, A_1.LParam, false);
				A_1.Result = IntPtr.Zero;
			}
			else
			{
				JNSAU.i i = (JNSAU.i)A_1.GetLParam(typeof(JNSAU.i));
				JNSAU.f a_2 = i.a;
				JNSAU.f f2 = this.a(a_2);
				captionBounds = new Rectangle(0, 0, f2.c - f2.a, f2.d - f2.b);
				i.a = f2;
				Marshal.StructureToPtr(i, A_1.LParam, false);
				A_1.Result = IntPtr.Zero;
			}
			this.SetCaptionBounds(captionBounds);
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00065390 File Offset: 0x00063590
		private new void f(ref Message A_1)
		{
			if (this.a != null && this.a.h())
			{
				A_1.Result = (IntPtr)2L;
				return;
			}
			Point screenPt = new Point(A_1.LParam.ToInt32());
			Point point = this.PointToClient(screenPt);
			if (this.c.a && this.c.a.Contains(point))
			{
				base.a(this.c);
				A_1.Result = (IntPtr)20L;
				return;
			}
			if (this.d.a && this.d.b && this.d.a.Contains(point))
			{
				base.a(this.d);
				A_1.Result = (IntPtr)9L;
				return;
			}
			if (this.e.a && this.e.b && this.e.a.Contains(point))
			{
				base.a(this.e);
				A_1.Result = (IntPtr)8L;
				return;
			}
			if (this.f.a && this.f.a.Contains(point))
			{
				base.a(this.f);
				A_1.Result = (IntPtr)21L;
				return;
			}
			base.a(null);
			if (base.l() != null && base.l().a(point))
			{
				A_1.Result = (IntPtr)19L;
				return;
			}
			if (this.a.Contains(point))
			{
				A_1.Result = (IntPtr)3L;
				return;
			}
			int num = this.a.ClientRectangle.Height + this.b + base.e();
			int num2 = this.a.ClientRectangle.Width + this.a;
			if (this.a.FormBorderStyle == FormBorderStyle.Sizable || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow)
			{
				if (point.Y <= base.e())
				{
					if (point.X <= 16)
					{
						A_1.Result = (IntPtr)13L;
						return;
					}
					if (point.X >= num2)
					{
						A_1.Result = (IntPtr)14L;
						return;
					}
					A_1.Result = (IntPtr)12L;
					return;
				}
				else if (point.X <= this.a)
				{
					if (point.Y <= 16)
					{
						A_1.Result = (IntPtr)13L;
						return;
					}
					if (point.Y >= num)
					{
						A_1.Result = (IntPtr)16L;
						return;
					}
					A_1.Result = (IntPtr)10L;
					return;
				}
				else if (point.X >= num2)
				{
					if (point.Y <= 16)
					{
						A_1.Result = (IntPtr)14L;
						return;
					}
					if (point.Y >= num)
					{
						A_1.Result = (IntPtr)17L;
						return;
					}
					A_1.Result = (IntPtr)11L;
					return;
				}
				else if (point.Y >= num)
				{
					if (point.X <= 16)
					{
						A_1.Result = (IntPtr)16L;
						return;
					}
					if (point.X >= num2)
					{
						A_1.Result = (IntPtr)17L;
						return;
					}
					A_1.Result = (IntPtr)15L;
					return;
				}
			}
			if (point.Y <= this.b)
			{
				A_1.Result = (IntPtr)2L;
				return;
			}
			if (point.X <= this.a || point.X >= num2 || point.Y >= num)
			{
				A_1.Result = (IntPtr)18L;
				return;
			}
			A_1.Result = (IntPtr)1L;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00065720 File Offset: 0x00063920
		private new void a(Graphics A_1, JNSF A_2)
		{
			if (!this.d.IsEmpty)
			{
				int num = (int)A_2.a(A_1, this.b(), this.d(), 0, 0).Width;
				int num2 = 0;
				if (this.c().Length > 0)
				{
					num2 = (int)A_2.a(A_1, this.c(), this.d(), 0, 0).Width;
				}
				if (num + num2 > this.d.Width)
				{
					int num3 = (int)A_2.a(A_1, global::a.a("ᓀ"), this.d(), 0, 0).Width;
					if (this.d.Width - num <= num3)
					{
						num2 = num3;
						num = this.d.Width - num2;
					}
					else
					{
						num2 = this.d.Width - num;
					}
					this.c = new Rectangle(this.d.X, this.d.Y, num, this.d.Height);
					this.b = new Rectangle(this.c.Right, this.d.Y, num2, this.d.Height);
				}
				else
				{
					this.c = new Rectangle(this.d.X, this.d.Y, num, this.d.Height);
					this.b = new Rectangle(this.c.Right, this.d.Y, num2, this.d.Height);
				}
			}
			this.a = false;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x000658B4 File Offset: 0x00063AB4
		internal override void SetCaptionBounds(Rectangle clientRect)
		{
			if (this.a != null)
			{
				Size size = new Size(SystemInformation.CaptionButtonSize.Width, SystemInformation.CaptionButtonSize.Height);
				if (this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow)
				{
					size = new Size(SystemInformation.ToolWindowCaptionButtonSize.Width, SystemInformation.ToolWindowCaptionButtonSize.Height);
				}
				if (size.Width < 25 || size.Height < 25)
				{
					size = new Size(25, 25);
				}
				int num = clientRect.Right - size.Width + 4;
				int y = this.b - size.Height + 3;
				if (base.h())
				{
					this.c.a = true;
					this.c.a = new Rectangle(num, y, size.Width, size.Height);
					num -= size.Width;
				}
				else
				{
					this.c.a = false;
					this.c.a = Rectangle.Empty;
				}
				if (base.g())
				{
					this.d.a = true;
					this.e.a = true;
					this.d.a = new Rectangle(num, y, size.Width, size.Height);
					num -= size.Width;
					this.e.a = new Rectangle(num, y, size.Width, size.Height);
					num -= size.Width;
				}
				else
				{
					this.d.a = false;
					this.d.a = Rectangle.Empty;
					this.e.a = false;
					this.e.a = Rectangle.Empty;
				}
				this.e.b = this.a.MinimizeBox;
				this.d.b = this.a.MaximizeBox;
				if (base.f())
				{
					this.f.a = true;
					this.f.a = new Rectangle(num, y, size.Width, size.Height);
				}
				else
				{
					this.f.a = false;
					this.f.a = Rectangle.Empty;
				}
				if (this.a != null)
				{
					this.a.a(num);
				}
				num += size.Width;
				if (base.l() != null)
				{
					base.l().a(new Size(this.a, this.a));
					base.l().a(new Rectangle(0, 0, num - this.a, this.b + base.e()));
					this.a = Rectangle.Empty;
					return;
				}
				this.a = true;
				if (this.a.ControlBox && this.a.ShowIcon)
				{
					Size size2 = new Size(this.b - 8, this.b - 8);
					switch (this.a.FormBorderStyle)
					{
					case FormBorderStyle.FixedSingle:
					case FormBorderStyle.Fixed3D:
					case FormBorderStyle.FixedDialog:
						if (this.a.Icon == null)
						{
							this.a = Rectangle.Empty;
							this.d = new Rectangle(clientRect.X + this.a, clientRect.Y + base.e() - 2, num - this.a - clientRect.X, this.b);
							return;
						}
						this.a = new Rectangle(clientRect.X + this.a, clientRect.Y + base.e() + (this.b - size2.Height) / 2, size2.Width, size2.Height);
						this.d = new Rectangle(this.a.Right + 4, clientRect.Y + base.e() - 2, num - this.a - this.a.Right - 4, this.b);
						return;
					case FormBorderStyle.FixedToolWindow:
					case FormBorderStyle.SizableToolWindow:
						this.a = Rectangle.Empty;
						this.d = new Rectangle(clientRect.X + this.a, clientRect.Y + base.e() - 2, num - this.a - clientRect.X, this.b);
						return;
					}
					this.a = new Rectangle(clientRect.X + this.a, clientRect.Y + base.e() + (this.b - size2.Height) / 2, size2.Width, size2.Height);
					this.d = new Rectangle(this.a.Right + 4, clientRect.Y + base.e() - 2, num - this.a - this.a.Right - 4, this.b);
					return;
				}
				this.a = Rectangle.Empty;
				this.d = new Rectangle(clientRect.X + this.a, clientRect.Y + base.e() - 2, num - this.a - clientRect.X, this.b);
			}
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00065DE4 File Offset: 0x00063FE4
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (this.a == null)
			{
				IntPtr value = JNSAU.a(this.a.Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒻᓒᓋᓋᓘᓗ"));
				if (value == new IntPtr(1))
				{
					base.WndProc(ref m);
					return;
				}
			}
			if (this.a != null && this.a.IsMdiChild)
			{
				if (this.a.Parent != null)
				{
					IntPtr value2 = JNSAU.a(this.a.Parent.Handle, global::a.a("ᒳᓊᓗᓞᓜᓈᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ"));
					if (value2 == new IntPtr(1))
					{
						base.WndProc(ref m);
						return;
					}
				}
				if (this.a.WindowState == FormWindowState.Minimized)
				{
					base.WndProc(ref m);
					return;
				}
			}
			int msg = m.Msg;
			if (msg <= 134)
			{
				if (msg <= 12)
				{
					switch (msg)
					{
					case 5:
						base.WndProc(ref m);
						this.InvalidateNonClientArea();
						return;
					case 6:
						base.WndProc(ref m);
						this.InvalidateNonClientArea();
						return;
					default:
						if (msg == 12)
						{
							base.a(ref m);
							return;
						}
						break;
					}
				}
				else if (msg != 32)
				{
					switch (msg)
					{
					case 125:
						base.q();
						base.WndProc(ref m);
						return;
					case 128:
						base.a(ref m);
						return;
					case 131:
						this.e(ref m);
						return;
					case 132:
						this.f(ref m);
						return;
					case 133:
						if (this.a.WindowState == FormWindowState.Minimized || this.a.FormBorderStyle == FormBorderStyle.None)
						{
							base.WndProc(ref m);
							return;
						}
						this.e();
						return;
					case 134:
						if (this.a.WindowState == FormWindowState.Minimized)
						{
							base.WndProc(ref m);
							return;
						}
						if (!this.a.IsMdiChild)
						{
							if (m.WParam == IntPtr.Zero)
							{
								m.Result = (IntPtr)1;
							}
							this.a(ref m);
							return;
						}
						if (m.WParam == IntPtr.Zero)
						{
							m.Result = (IntPtr)1;
						}
						JNSAU.a(this.a.Handle, 11, IntPtr.Zero, IntPtr.Zero);
						base.WndProc(ref m);
						JNSAU.a(this.a.Handle, 11, (IntPtr)1, IntPtr.Zero);
						this.a.Invalidate(true);
						this.a(ref m);
						this.InvalidateNonClientArea();
						this.e = false;
						return;
					}
				}
				else
				{
					base.WndProc(ref m);
					if (!VisualStyleInformation.IsEnabledByUser || !VisualStyleInformation.IsSupportedByOS)
					{
						this.InvalidateNonClientArea();
						return;
					}
					return;
				}
			}
			else if (msg <= 174)
			{
				switch (msg)
				{
				case 160:
					this.d(ref m);
					return;
				case 161:
					this.c(ref m);
					return;
				case 162:
					this.b(ref m);
					return;
				default:
					if (msg == 174)
					{
						return;
					}
					break;
				}
			}
			else
			{
				if (msg == 274)
				{
					int num = (int)m.WParam & 65520;
					if (num != 61472)
					{
						if (num != 61488)
						{
							if (num == 61728)
							{
								this.a = false;
							}
						}
						else
						{
							this.a = true;
						}
					}
					else
					{
						this.a = false;
					}
					base.WndProc(ref m);
					return;
				}
				if (msg == 546)
				{
					base.WndProc(ref m);
					this.InvalidateNonClientArea();
					return;
				}
				if (msg == 674)
				{
					base.p();
					base.a(null);
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0006613C File Offset: 0x0006433C
		internal override void DrawHeader(Graphics g)
		{
			if (!this.a.IsEmpty)
			{
				Rectangle a_ = this.a;
				a_.Inflate(-1, -1);
				JNSDL.a(g, this.a.Icon, a_, true, SystemColors.Window, false);
			}
			JNSF jnsf = new JNSF(false);
			new StringFormat();
			jnsf.a(StringAlignment.Near);
			jnsf.b(StringAlignment.Center);
			jnsf.a(StringTrimming.EllipsisCharacter);
			jnsf.a(false);
			if (this.a)
			{
				this.a(g, jnsf);
			}
			if (this.b().Length > 0 && this.c.Width > 0)
			{
				using (Brush brush = new SolidBrush(this.ColorScheme.dD))
				{
					jnsf.a(g, this.b(), this.c, this.d(), brush);
				}
			}
			if (this.c().Length > 0 && this.b.Width > 0)
			{
				using (Brush brush2 = new SolidBrush(this.ColorScheme.dF))
				{
					jnsf.a(g, this.c(), this.b, this.d(), brush2);
				}
			}
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0006627C File Offset: 0x0006447C
		private new void a(JNSC A_1, IntPtr A_2, IntPtr A_3)
		{
			JNSDL.a(this.a, true);
			A_1.Pushed = true;
			bool flag = false;
			JNSAU.k k = default(JNSAU.k);
			while (!flag)
			{
				JNSAU.a(ref k, A_2, 512U, 525U, 1U);
				switch (k.a)
				{
				case 512:
				{
					Point screenPt = this.a.PointToScreen(new Point(k.c.ToInt32()));
					Point pt = this.PointToClient(screenPt);
					if (A_1.a.Contains(pt))
					{
						base.b(A_1);
					}
					else if (A_1.Pushed)
					{
						base.b(null);
					}
					break;
				}
				case 514:
				{
					JNSDL.a(this.a, false);
					base.b(null);
					this.PaintButtons();
					flag = true;
					Point screenPt = this.a.PointToScreen(new Point(k.c.ToInt32()));
					Point pt = this.PointToClient(screenPt);
					if (A_1.a.Contains(pt))
					{
						JNSAU.a(A_2, 274, A_3, IntPtr.Zero);
					}
					break;
				}
				}
			}
		}

		// Token: 0x040007FE RID: 2046
		private new Rectangle a;

		// Token: 0x040007FF RID: 2047
		private new OfficeFormAdorner a;

		// Token: 0x04000800 RID: 2048
		private new Rectangle b;

		// Token: 0x04000801 RID: 2049
		private new Rectangle c;

		// Token: 0x04000802 RID: 2050
		private new Rectangle d;

		// Token: 0x04000803 RID: 2051
		private new bool a;

		// Token: 0x04000804 RID: 2052
		private new bool b;

		// Token: 0x04000805 RID: 2053
		private new FormWindowState a;
	}
}
