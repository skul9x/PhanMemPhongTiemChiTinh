using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000035 RID: 53
	internal class JNSBK : JNSR
	{
		// Token: 0x06000726 RID: 1830 RVA: 0x0002EE84 File Offset: 0x0002D084
		public JNSBK(Form form, Ribbon ribbon) : base(form, ribbon)
		{
			this.c = new JNSC();
			this.e = new JNSC();
			this.d = new JNSC();
			this.f = new JNSC();
			base.a();
			this.SetCaptionBounds(form.ClientRectangle);
			this.a.Resize += base.b;
			base.b(null, EventArgs.Empty);
			this.a();
			if (!this.a.p())
			{
				this.AddOffsetHeight();
			}
			if (form.WindowState == FormWindowState.Maximized)
			{
				if (!VisualStyleInformation.IsEnabledByUser || !VisualStyleInformation.IsSupportedByOS)
				{
					Rectangle bounds = form.Bounds;
					bounds.X = 0;
					bounds.Y = 0;
					GraphicsPath path = base.a(bounds);
					form.Region = new Region(path);
					form.Region = null;
				}
				else if (Environment.OSVersion.Version.Major >= 6)
				{
					JNSAU.a(this.a.Handle, IntPtr.Zero, 0, 0, 0, 0, 51U);
					this.a.ResumeLayout();
				}
			}
			else
			{
				form.Width++;
				form.Width--;
			}
			this.InvalidateNonClientArea();
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0002EFBB File Offset: 0x0002D1BB
		internal new void a()
		{
			if (this.a != null)
			{
				this.a.Resize += this.b;
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0002EFDC File Offset: 0x0002D1DC
		internal new void a(object A_1, EventArgs A_2)
		{
			if (this.a != null && this.a.p())
			{
				this.a.VisibleChanged -= this.a;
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
				if (num5 != num6)
				{
					int num8 = num5 - num6;
					this.a.Width += num8;
				}
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0002F12C File Offset: 0x0002D32C
		private new void b(object A_1, EventArgs A_2)
		{
			if (!this.a)
			{
				this.a = true;
				int num = SystemInformation.CaptionHeight;
				if (this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow)
				{
					num = SystemInformation.ToolWindowCaptionHeight;
				}
				int num2 = num;
				Size size = SystemInformation.FrameBorderSize;
				if (this.a.FormBorderStyle == FormBorderStyle.FixedDialog || this.a.FormBorderStyle == FormBorderStyle.FixedToolWindow || this.a.FormBorderStyle == FormBorderStyle.FixedSingle || this.a.FormBorderStyle == FormBorderStyle.Fixed3D)
				{
					size = SystemInformation.FixedFrameBorderSize;
				}
				this.a.Resize -= this.b;
				if (this.a.p())
				{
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
					if (num5 != num6)
					{
						int num8 = num5 - num6;
						this.a.Width += num8;
					}
				}
				this.a = false;
			}
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0002F288 File Offset: 0x0002D488
		internal override void Dispose()
		{
			base.Dispose();
			this.a.VisibleChanged -= this.a;
			this.a.Resize -= base.b;
			this.a.LocationChanged -= base.a;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0002F2E0 File Offset: 0x0002D4E0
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

		// Token: 0x0600072C RID: 1836 RVA: 0x0002F2FC File Offset: 0x0002D4FC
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

		// Token: 0x0600072D RID: 1837 RVA: 0x0002F374 File Offset: 0x0002D574
		internal override void DrawHeader(Graphics g)
		{
			if (base.l() != null && this.a != null && (!this.a.h() || !this.a.Visible || !this.a.I))
			{
				base.l().a(g, base.b());
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0002F3CC File Offset: 0x0002D5CC
		internal override void CreateBuffers(IntPtr dc)
		{
			if (dc != IntPtr.Zero && !this.d && this.a.WindowState != FormWindowState.Minimized)
			{
				if (!this.a.Visible)
				{
					base.CreateBuffers(dc);
					return;
				}
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					if (this.a != null)
					{
						base.a(((JNSAG)this.a).IsInDesignMode || this.a == Form.ActiveForm);
					}
					else
					{
						base.a(this.a == Form.ActiveForm);
					}
					if (!base.b() && Form.ActiveForm != null && Form.ActiveForm.ActiveMdiChild == this.a && this.a.MdiParent == Form.ActiveForm)
					{
						base.a(true);
					}
				}
				catch
				{
					base.a(true);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				JNSAU.f f = default(JNSAU.f);
				JNSAU.a(base.Handle, ref f);
				Rectangle rectangle = Rectangle.FromLTRB(f.a, f.b, f.c, f.d);
				rectangle.X = 0;
				rectangle.Y = 0;
				if (rectangle.Width == 0 || rectangle.Height == 0)
				{
					return;
				}
				Rectangle targetRectangle = new Rectangle(rectangle.X, rectangle.Bottom - base.d(), rectangle.Width, base.d());
				if (targetRectangle.Width > 0 && targetRectangle.Height > 0)
				{
					this.d = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle);
					if (base.k())
					{
						base.c(this.d.Graphics, rectangle);
					}
					else
					{
						this.PaintFormBorder(this.d.Graphics, false, rectangle);
					}
					base.d(this.d.Graphics, rectangle);
				}
				if (this.a == null || !this.a.Visible)
				{
					Rectangle targetRectangle2 = new Rectangle(rectangle.X, rectangle.Y, this.a, rectangle.Height - targetRectangle.Height);
					if (targetRectangle2.Width > 0 && targetRectangle2.Height > 0)
					{
						this.b = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle2);
						if (base.b())
						{
							base.a(this.b.Graphics, new Rectangle(rectangle.X, rectangle.Y, this.a, this.b + base.e()));
						}
						else
						{
							base.b(this.b.Graphics, new Rectangle(rectangle.X, rectangle.Y, this.a, this.b + base.e()));
						}
						this.PaintFormBorder(this.b.Graphics, false, rectangle);
					}
					Rectangle targetRectangle3 = new Rectangle(rectangle.Right - this.a, rectangle.Y, this.a, targetRectangle2.Height);
					if (targetRectangle3.Width > 0 && targetRectangle3.Height > 0)
					{
						this.c = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle3);
						if (base.b())
						{
							base.a(this.c.Graphics, new Rectangle(targetRectangle3.X, rectangle.Y, this.a, this.b + base.e()));
						}
						else
						{
							base.b(this.c.Graphics, new Rectangle(targetRectangle3.X, rectangle.Y, this.a, this.b + base.e()));
						}
						this.PaintFormBorder(this.c.Graphics, false, rectangle);
					}
				}
				else
				{
					int height = this.a.Height;
					Rectangle targetRectangle4 = new Rectangle(rectangle.X, rectangle.Y, this.a, rectangle.Height - targetRectangle.Height);
					if (targetRectangle4.Width > 0 && targetRectangle4.Height > 0)
					{
						this.b = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle4);
						if (base.b())
						{
							base.a(this.b.Graphics, new Rectangle(rectangle.X, rectangle.Y, this.a, this.b + base.e()));
						}
						else
						{
							base.b(this.b.Graphics, new Rectangle(rectangle.X, rectangle.Y, this.a, this.b + base.e()));
						}
						this.PaintFormBorder(this.b.Graphics, false, rectangle);
						Rectangle a_ = new Rectangle(rectangle.X + 1, targetRectangle4.Bottom - height, this.a - 1, height);
						if (a_.Width > 0 && a_.Height > 0)
						{
							this.a.a(this.b.Graphics, a_, base.b());
						}
					}
					Rectangle targetRectangle5 = new Rectangle(rectangle.Right - this.a, rectangle.Y, this.a, targetRectangle4.Height);
					if (targetRectangle5.Width > 0 && targetRectangle5.Height > 0)
					{
						this.c = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle5);
						if (base.b())
						{
							base.a(this.c.Graphics, new Rectangle(targetRectangle5.X, rectangle.Y, this.a, this.b + base.e()));
						}
						else
						{
							base.b(this.c.Graphics, new Rectangle(targetRectangle5.X, rectangle.Y, this.a, this.b + base.e()));
						}
						this.PaintFormBorder(this.c.Graphics, false, rectangle);
						Rectangle a_2 = new Rectangle(rectangle.Right - this.a, targetRectangle5.Bottom - height, this.a - 1, height);
						if (a_2.Width > 0 && a_2.Height > 0)
						{
							this.a.b(this.c.Graphics, a_2);
						}
					}
				}
				if (rectangle.Width > 0 && rectangle.Height > 0)
				{
					if (this.b != null)
					{
						base.d(this.b.Graphics, rectangle);
					}
					if (this.c != null)
					{
						base.d(this.c.Graphics, rectangle);
					}
				}
				this.d = true;
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0002FA68 File Offset: 0x0002DC68
		private new void b()
		{
			if (this.a != null && this.a.WindowState != FormWindowState.Minimized)
			{
				base.r();
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0002FA86 File Offset: 0x0002DC86
		internal override void PaintButtons()
		{
			if (this.a != null && this.a.a != null)
			{
				this.a.a.h();
				return;
			}
			base.PaintButtons();
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0002FAB4 File Offset: 0x0002DCB4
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

		// Token: 0x06000732 RID: 1842 RVA: 0x0002FB0C File Offset: 0x0002DD0C
		private new void c(ref Message A_1)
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

		// Token: 0x06000733 RID: 1843 RVA: 0x0002FB64 File Offset: 0x0002DD64
		private new void d(ref Message A_1)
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

		// Token: 0x06000734 RID: 1844 RVA: 0x0002FBB8 File Offset: 0x0002DDB8
		private new void e(ref Message A_1)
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

		// Token: 0x06000735 RID: 1845 RVA: 0x0002FC0C File Offset: 0x0002DE0C
		private new void f(ref Message A_1)
		{
			Point point = new Point(A_1.LParam.ToInt32());
			Point point2 = this.PointToClient(point);
			if (this.a == null || !this.a.p())
			{
				if (this.e.a && this.e.b)
				{
					Rectangle rectangle = this.e.a;
					if (rectangle.Contains(point2))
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
					if (rectangle2.Contains(point2))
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
					if (rectangle3.Contains(point2))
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
					if (rectangle4.Contains(point2))
					{
						base.b(this.f);
						this.a(this.f, A_1.HWnd, (IntPtr)61824L);
					}
				}
			}
			base.b(null);
			point2 = this.a.PointToClient(point);
			if (base.l() != null && base.l().d(point2))
			{
				A_1.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref A_1);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0002FE2C File Offset: 0x0002E02C
		private new JNSAU.f a(JNSAU.f A_1)
		{
			this.a = SystemInformation.FrameBorderSize.Width;
			if (this.a != 4)
			{
				this.a = 4;
			}
			if (this.a != null && this.a.WindowState == FormWindowState.Maximized && this.a != SystemInformation.FrameBorderSize.Width)
			{
				if (A_1.b < -this.a)
				{
					A_1.d -= this.a;
					A_1.b += this.a;
				}
				if (A_1.a < -this.a)
				{
					A_1.c -= this.a;
					A_1.a += this.a;
				}
			}
			this.a.a(new Size(this.a, this.a));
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
			this.b = num2;
			JNSAU.f result = default(JNSAU.f);
			result.a = A_1.a + num;
			if (this.a != null && (this.a.Visible || !this.a.Visible))
			{
				result.b = A_1.b;
			}
			else
			{
				result.b = A_1.b + this.b + base.e();
			}
			result.c = A_1.c - num;
			result.d = A_1.d - base.d();
			if (this.a || this.a.WindowState == FormWindowState.Maximized)
			{
				if (result.d >= SystemInformation.VirtualScreen.Bottom)
				{
					result.d = SystemInformation.VirtualScreen.Bottom - 1;
				}
				if (result.a < SystemInformation.VirtualScreen.Left)
				{
					result.a = SystemInformation.VirtualScreen.Left;
				}
				if (result.c > SystemInformation.VirtualScreen.Right)
				{
					result.c = SystemInformation.VirtualScreen.Right;
				}
			}
			return result;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00030084 File Offset: 0x0002E284
		private void g(ref Message A_1)
		{
			Point point = new Point(A_1.LParam.ToInt32());
			Point point2 = this.PointToClient(point);
			if (this.c.a && this.c.a.Contains(point2))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			if (this.d.a && this.d.b && this.d.a.Contains(point2))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			if (this.e.a && this.e.b && this.e.a.Contains(point2))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			if (this.f.a && this.f.b && this.f.a.Contains(point2))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
				return;
			}
			point2 = this.a.PointToClient(point);
			if (base.l() != null && base.l().a(point2))
			{
				base.o();
				A_1.Result = IntPtr.Zero;
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x000301D4 File Offset: 0x0002E3D4
		private void h(ref Message A_1)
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

		// Token: 0x06000739 RID: 1849 RVA: 0x00030334 File Offset: 0x0002E534
		private void i(ref Message A_1)
		{
			Point point = new Point(A_1.LParam.ToInt32());
			Point pt = this.PointToClient(point);
			if (this.c.a && this.c.a.Contains(pt))
			{
				base.a(this.c);
				A_1.Result = (IntPtr)20L;
				return;
			}
			if (this.d.a && this.d.b && this.d.a.Contains(pt))
			{
				base.a(this.d);
				A_1.Result = (IntPtr)9L;
				return;
			}
			if (this.e.a && this.e.b && this.e.a.Contains(pt))
			{
				base.a(this.e);
				A_1.Result = (IntPtr)8L;
				return;
			}
			if (this.f.a && this.f.b && this.f.a.Contains(pt))
			{
				base.a(this.f);
				A_1.Result = (IntPtr)21L;
			}
			base.a(null);
			Point point2 = this.a.PointToClient(point);
			if (base.l() != null && base.l().a(point2))
			{
				if (base.l().d.Contains(point2))
				{
					A_1.Result = (IntPtr)3L;
					return;
				}
				A_1.Result = (IntPtr)19L;
				return;
			}
			else
			{
				int num = this.a.ClientRectangle.Height + base.e();
				int num2 = this.a.ClientRectangle.Width + this.a;
				if (this.a.FormBorderStyle == FormBorderStyle.Sizable || this.a.FormBorderStyle == FormBorderStyle.SizableToolWindow)
				{
					if (pt.Y <= base.e())
					{
						if (pt.X <= 16)
						{
							A_1.Result = (IntPtr)13L;
							return;
						}
						if (pt.X >= num2)
						{
							A_1.Result = (IntPtr)14L;
							return;
						}
						A_1.Result = (IntPtr)12L;
						return;
					}
					else if (pt.X <= this.a)
					{
						if (pt.Y <= 16)
						{
							A_1.Result = (IntPtr)13L;
							return;
						}
						if (pt.Y >= num)
						{
							A_1.Result = (IntPtr)16L;
							return;
						}
						A_1.Result = (IntPtr)10L;
						return;
					}
					else if (pt.X >= num2)
					{
						if (pt.Y <= 16)
						{
							A_1.Result = (IntPtr)14L;
							return;
						}
						if (pt.Y >= num)
						{
							A_1.Result = (IntPtr)17L;
							return;
						}
						A_1.Result = (IntPtr)11L;
						return;
					}
					else if (pt.Y >= num)
					{
						if (pt.X <= 16)
						{
							A_1.Result = (IntPtr)16L;
							return;
						}
						if (pt.X >= num2)
						{
							A_1.Result = (IntPtr)17L;
							return;
						}
						A_1.Result = (IntPtr)15L;
						return;
					}
				}
				if (pt.Y <= this.b)
				{
					A_1.Result = (IntPtr)2L;
					return;
				}
				if (pt.X <= this.a || pt.X >= num2 || pt.Y >= num)
				{
					A_1.Result = (IntPtr)18L;
					return;
				}
				base.WndProc(ref A_1);
				return;
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x000306B8 File Offset: 0x0002E8B8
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
				}
				else
				{
					this.d.a = false;
					this.d.a = Rectangle.Empty;
					this.e.a = false;
					this.e.a = Rectangle.Empty;
				}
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
				this.e.b = this.a.MinimizeBox;
				this.d.b = this.a.MaximizeBox;
				this.a.a(num);
				if (base.l() != null)
				{
					base.l().a(new Size(this.a, this.a));
					base.l().a(new Rectangle(0, 0, clientRect.Right, this.b + base.e()));
					base.l().d();
				}
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00030954 File Offset: 0x0002EB54
		internal override void InvalidateNonClientArea()
		{
			if (this.a != null && !this.a.IsDisposed && !this.a.Disposing)
			{
				try
				{
					base.q();
					JNSAU.a(this.a.Handle, IntPtr.Zero, IntPtr.Zero, 1088);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000309C0 File Offset: 0x0002EBC0
		internal override void Refresh()
		{
			try
			{
				base.q();
				if (this.a.IsHandleCreated && !this.a.IsDisposed && !this.a.Disposing)
				{
					JNSAU.a(this.a.Handle, IntPtr.Zero, IntPtr.Zero, 1025);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00030A30 File Offset: 0x0002EC30
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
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
						this.h(ref m);
						return;
					case 132:
						this.i(ref m);
						return;
					case 133:
						if (this.a.WindowState == FormWindowState.Minimized || this.a.FormBorderStyle == FormBorderStyle.None)
						{
							base.WndProc(ref m);
							return;
						}
						this.b();
						return;
					case 134:
						if (this.a.WindowState == FormWindowState.Minimized)
						{
							base.WndProc(ref m);
							return;
						}
						if (!this.a.IsMdiChild || this.a.FormBorderStyle == FormBorderStyle.None)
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
						return;
					}
				}
				else
				{
					base.WndProc(ref m);
					if ((!VisualStyleInformation.IsEnabledByUser || !VisualStyleInformation.IsSupportedByOS) && this.a != null)
					{
						this.a.Invalidate();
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
					this.g(ref m);
					return;
				case 161:
					this.f(ref m);
					return;
				case 162:
					this.b(ref m);
					return;
				case 163:
					this.e(ref m);
					return;
				case 164:
					this.d(ref m);
					return;
				case 165:
					this.c(ref m);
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
					if (base.l() != null)
					{
						base.l().e();
					}
					base.a(null);
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00030D28 File Offset: 0x0002EF28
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

		// Token: 0x04000474 RID: 1140
		private new bool a;

		// Token: 0x04000475 RID: 1141
		private new FormWindowState a;
	}
}
