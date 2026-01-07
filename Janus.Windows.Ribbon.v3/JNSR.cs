using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000034 RID: 52
	internal class JNSR : NativeWindow
	{
		// Token: 0x060006F0 RID: 1776 RVA: 0x0002CF24 File Offset: 0x0002B124
		public JNSR(Form form, Ribbon ribbon)
		{
			this.a = form;
			this.a = ribbon;
			this.a = (form.WindowState == FormWindowState.Maximized);
			this.a.ControlAdded += this.b;
			this.a.ControlRemoved += this.a;
			this.a.LocationChanged += this.a;
			if (this.a != null)
			{
				this.a = this.a.a;
			}
			this.a = SystemInformation.FrameBorderSize.Width;
			if (this.a < 4)
			{
				this.a = 4;
			}
			this.b = SystemInformation.CaptionHeight;
			if (form.FormBorderStyle == FormBorderStyle.FixedToolWindow || form.FormBorderStyle == FormBorderStyle.SizableToolWindow)
			{
				this.b = SystemInformation.ToolWindowCaptionHeight;
			}
			if (this.b < 26)
			{
				this.b = 26;
			}
			base.AssignHandle(form.Handle);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0002D01B File Offset: 0x0002B21B
		internal void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0002D020 File Offset: 0x0002B220
		internal void b(object A_1, EventArgs A_2)
		{
			if ((this.a == null || !this.a.j()) && this.a.FormBorderStyle != FormBorderStyle.None)
			{
				if (this.a.WindowState != FormWindowState.Maximized)
				{
					if (this.a.WindowState != FormWindowState.Minimized)
					{
						Rectangle bounds = this.a.Bounds;
						bounds.X = 0;
						bounds.Y = 0;
						GraphicsPath graphicsPath = this.a(bounds);
						this.a.Region = new Region(graphicsPath);
						graphicsPath.Dispose();
						return;
					}
				}
				else
				{
					this.a.Region = null;
				}
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0002D0B4 File Offset: 0x0002B2B4
		internal virtual void AddOffsetHeight()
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
			int num4 = this.a.Height - this.d();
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

		// Token: 0x060006F4 RID: 1780 RVA: 0x0002D1D0 File Offset: 0x0002B3D0
		private void a(object A_1, ControlEventArgs A_2)
		{
			this.a();
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0002D1D8 File Offset: 0x0002B3D8
		private void b(object A_1, ControlEventArgs A_2)
		{
			this.a();
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0002D1E0 File Offset: 0x0002B3E0
		internal void a()
		{
			if (this.a != null)
			{
				this.a.VisibleChanged -= this.c;
			}
			this.a = null;
			if (this.a != null)
			{
				foreach (object obj in this.a.Controls)
				{
					Control control = (Control)obj;
					if (control.Dock == DockStyle.Bottom && control is RibbonStatusBar && control.Bottom >= this.a.ClientRectangle.Bottom)
					{
						this.a = (RibbonStatusBar)control;
						break;
					}
				}
			}
			if (this.a != null)
			{
				this.a.VisibleChanged += this.c;
			}
			this.b(this.a != null && this.a.Visible);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0002D2DC File Offset: 0x0002B4DC
		private void c(object A_1, EventArgs A_2)
		{
			this.a();
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0002D2E4 File Offset: 0x0002B4E4
		internal bool b()
		{
			return this.c;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0002D2EC File Offset: 0x0002B4EC
		internal void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				if (this.a != null)
				{
					this.a.Invalidate();
				}
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0002D311 File Offset: 0x0002B511
		internal RibbonStatusBar c()
		{
			return this.a;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0002D319 File Offset: 0x0002B519
		internal int d()
		{
			if (this.f)
			{
				return 2;
			}
			return this.a;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0002D32B File Offset: 0x0002B52B
		internal int e()
		{
			if (this.a > 4 && this.a.WindowState != FormWindowState.Maximized)
			{
				return 4;
			}
			return this.a;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x0002D34C File Offset: 0x0002B54C
		public virtual JNSDG ColorScheme
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0002D34F File Offset: 0x0002B54F
		internal bool f()
		{
			return this.a != null && this.a.HelpButton && !this.a.MinimizeBox && !this.a.MaximizeBox;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0002D388 File Offset: 0x0002B588
		internal bool g()
		{
			if (this.a == null)
			{
				return true;
			}
			if (!this.a.ControlBox)
			{
				return false;
			}
			if (!this.a.MinimizeBox && !this.a.MaximizeBox)
			{
				return false;
			}
			FormBorderStyle formBorderStyle = this.a.FormBorderStyle;
			if (formBorderStyle != FormBorderStyle.None)
			{
				switch (formBorderStyle)
				{
				case FormBorderStyle.FixedToolWindow:
				case FormBorderStyle.SizableToolWindow:
					break;
				default:
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0002D3EF File Offset: 0x0002B5EF
		internal bool h()
		{
			return this.a.ControlBox;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0002D3FC File Offset: 0x0002B5FC
		internal virtual void InitializeDefaults()
		{
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0002D3FE File Offset: 0x0002B5FE
		internal JNSC i()
		{
			return this.a;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0002D406 File Offset: 0x0002B606
		internal void a(JNSC A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Hot = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Hot = true;
				}
				this.PaintButtons();
			}
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0002D446 File Offset: 0x0002B646
		internal JNSC j()
		{
			return this.b;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0002D450 File Offset: 0x0002B650
		internal void b(JNSC A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.Pushed = false;
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.a(null);
					this.b.Pushed = true;
				}
				this.PaintButtons();
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0002D4A2 File Offset: 0x0002B6A2
		internal bool k()
		{
			return this.f;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0002D4AA File Offset: 0x0002B6AA
		internal void b(bool A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.b(null, EventArgs.Empty);
				this.m();
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0002D4CE File Offset: 0x0002B6CE
		protected JNSCP l()
		{
			if (this.a != null && this.a.a.a() != IntPtr.Zero)
			{
				return this.a.a;
			}
			return null;
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0002D501 File Offset: 0x0002B701
		private void d(object A_1, EventArgs A_2)
		{
			this.ReleaseHandle();
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0002D509 File Offset: 0x0002B709
		private void e(object A_1, EventArgs A_2)
		{
			base.AssignHandle(this.a.Handle);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0002D51C File Offset: 0x0002B71C
		internal virtual void Dispose()
		{
			if (!this.a.IsDisposed && !this.a.Disposing && !this.a.InvokeRequired)
			{
				this.a.Region = null;
			}
			this.a.ControlAdded -= this.b;
			this.a.ControlRemoved -= this.a;
			this.ReleaseHandle();
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0002D590 File Offset: 0x0002B790
		internal virtual void SetCaptionBounds(Rectangle clientRect)
		{
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0002D592 File Offset: 0x0002B792
		internal void a(ref Message A_1)
		{
			base.WndProc(ref A_1);
			this.m();
			if (this.l() != null)
			{
				this.l().d();
				this.a.Invalidate();
			}
			this.Refresh();
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0002D5C5 File Offset: 0x0002B7C5
		internal void m()
		{
			this.SetCaptionBounds(this.a.ClientRectangle);
			this.q();
			this.InvalidateNonClientArea();
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0002D5E4 File Offset: 0x0002B7E4
		internal virtual void InvalidateNonClientArea()
		{
			if (this.a != null && !this.a.IsDisposed && !this.a.Disposing)
			{
				try
				{
					JNSAU.a(this.a.Handle, IntPtr.Zero, IntPtr.Zero, 1025);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0002D648 File Offset: 0x0002B848
		internal void n()
		{
			if (this.a != null && !this.a.IsDisposed && !this.a.Disposing)
			{
				try
				{
					JNSAU.a(this.a.Handle, IntPtr.Zero, IntPtr.Zero, 65);
					JNSAU.a(this.a.Handle, IntPtr.Zero, 0, 0, 0, 0, 51U);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0002D6C8 File Offset: 0x0002B8C8
		internal virtual void Refresh()
		{
			if (this.a != null && !this.a.IsDisposed && !this.a.Disposing)
			{
				try
				{
					JNSAU.a(this.a.Handle, IntPtr.Zero, IntPtr.Zero, 1089);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0002D72C File Offset: 0x0002B92C
		public virtual Point PointToClient(Point screenPt)
		{
			int x = this.a.Location.X;
			int y = this.a.Location.Y;
			if (this.a.Parent != null)
			{
				Point point = this.a.Parent.PointToScreen(this.a.Location);
				x = point.X;
				y = point.Y;
			}
			return new Point(screenPt.X - x, screenPt.Y - y);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0002D7B4 File Offset: 0x0002B9B4
		internal void o()
		{
			if (!this.b)
			{
				this.a = default(JNSAU.c);
				this.a.b = 19;
				this.a.a = 12 + IntPtr.Size;
				this.a.a = this.a.Handle;
				this.b = JNSAU.a(ref this.a);
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0002D81C File Offset: 0x0002BA1C
		internal void p()
		{
			this.b = false;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0002D825 File Offset: 0x0002BA25
		internal virtual void PaintButtons()
		{
			if (this.a != null)
			{
				this.q();
				this.r();
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0002D83C File Offset: 0x0002BA3C
		internal void a(Graphics A_1)
		{
			long num = DateTime.Now.Ticks;
			if (this.c != null && this.c.a)
			{
				this.e(A_1);
			}
			if (this.d != null && this.d.a)
			{
				this.c(A_1);
			}
			if (this.e != null && this.e.a)
			{
				this.d(A_1);
			}
			if (this.f != null && this.f.a)
			{
				this.b(A_1);
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0002D8D8 File Offset: 0x0002BAD8
		private void b(Graphics A_1)
		{
			if (this.f.a.Width <= 0 || this.f.a.Height <= 0)
			{
				return;
			}
			JNSBL.b(A_1, this.f.a, this.ColorScheme, this.f.Hot, this.f.Pushed);
			JNSBL.b(A_1, this.f.a, this.ColorScheme, this.b(), this.c.Hot, this.c.Pushed);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0002D96C File Offset: 0x0002BB6C
		private void c(Graphics A_1)
		{
			if (this.d.a.Width <= 0 || this.d.a.Height <= 0)
			{
				return;
			}
			JNSBL.b(A_1, this.d.a, this.ColorScheme, this.d.Hot, this.d.Pushed);
			if (this.a.WindowState == FormWindowState.Maximized)
			{
				JNSBL.a(A_1, this.d.a, this.ColorScheme, this.b(), this.d.Hot, this.d.Pushed);
				return;
			}
			JNSBL.b(A_1, this.d.a, this.ColorScheme, this.b(), this.d.Hot, this.d.Pushed, this.d.b);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0002DA50 File Offset: 0x0002BC50
		private void d(Graphics A_1)
		{
			if (this.e.a.Width <= 0 || this.e.a.Height <= 0)
			{
				return;
			}
			JNSBL.b(A_1, this.e.a, this.ColorScheme, this.e.Hot, this.e.Pushed);
			JNSBL.a(A_1, this.e.a, this.ColorScheme, this.b(), this.e.Hot, this.e.Pushed, this.e.b);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0002DAF0 File Offset: 0x0002BCF0
		private void e(Graphics A_1)
		{
			if (this.c.a.Width <= 0 || this.c.a.Height <= 0)
			{
				return;
			}
			JNSBL.b(A_1, this.c.a, this.ColorScheme, this.c.Hot, this.c.Pushed);
			JNSBL.c(A_1, this.c.a, this.ColorScheme, this.b(), this.c.Hot, this.c.Pushed);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0002DB84 File Offset: 0x0002BD84
		internal virtual void DrawHeader(Graphics g)
		{
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0002DB88 File Offset: 0x0002BD88
		internal void q()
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
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			this.d = false;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0002DC04 File Offset: 0x0002BE04
		internal virtual void CreateBuffers(IntPtr dc)
		{
			if (dc != IntPtr.Zero && !this.d && this.a.WindowState != FormWindowState.Minimized)
			{
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					if (this.a != null)
					{
						this.a(((JNSAG)this.a).IsInDesignMode || this.a == Form.ActiveForm);
					}
					else
					{
						this.a(this.a == Form.ActiveForm);
					}
					if (!this.b() && !this.e && Form.ActiveForm != null && Form.ActiveForm.ActiveMdiChild == this.a && this.a.MdiParent == Form.ActiveForm)
					{
						this.a(this.a.ContainsFocus);
					}
				}
				catch
				{
					this.a(true);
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
				Rectangle targetRectangle = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, this.b + this.e());
				if (targetRectangle.Width > 0 && targetRectangle.Height > 0)
				{
					this.a = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle);
					this.PaintFormBorder(this.a.Graphics, true, rectangle);
					this.DrawHeader(this.a.Graphics);
				}
				Rectangle targetRectangle2 = new Rectangle(rectangle.X, rectangle.Bottom - this.d(), rectangle.Width, this.d());
				if (targetRectangle2.Width > 0 && targetRectangle2.Height > 0)
				{
					this.d = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle2);
					if (this.k())
					{
						this.c(this.d.Graphics, rectangle);
					}
					else
					{
						this.PaintFormBorder(this.d.Graphics, false, rectangle);
					}
					this.d(this.d.Graphics, rectangle);
				}
				if (this.a == null || !this.a.Visible)
				{
					Rectangle targetRectangle3 = new Rectangle(rectangle.X, targetRectangle.Bottom, this.a, rectangle.Height - targetRectangle.Height - targetRectangle2.Height);
					if (targetRectangle3.Width > 0 && targetRectangle3.Height > 0)
					{
						this.b = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle3);
						this.PaintFormBorder(this.b.Graphics, false, rectangle);
					}
					Rectangle targetRectangle4 = new Rectangle(rectangle.Right - this.a, targetRectangle.Bottom, this.a, targetRectangle3.Height);
					if (targetRectangle4.Width > 0 && targetRectangle4.Height > 0)
					{
						this.c = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle4);
						this.PaintFormBorder(this.c.Graphics, false, rectangle);
					}
				}
				else
				{
					int height = this.a.Height;
					Rectangle targetRectangle5 = new Rectangle(rectangle.X, targetRectangle.Bottom, this.a, rectangle.Height - targetRectangle.Height - targetRectangle2.Height);
					if (targetRectangle5.Width > 0 && targetRectangle5.Height > 0)
					{
						this.b = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle5);
						this.PaintFormBorder(this.b.Graphics, false, rectangle);
						Rectangle a_ = new Rectangle(rectangle.X + 1, targetRectangle5.Bottom - height, this.a - 1, height);
						if (a_.Width > 0 && a_.Height > 0)
						{
							this.a.a(this.b.Graphics, a_, this.b());
						}
					}
					Rectangle targetRectangle6 = new Rectangle(rectangle.Right - this.a, targetRectangle.Bottom, this.a, targetRectangle5.Height);
					if (targetRectangle6.Width > 0 && targetRectangle6.Height > 0)
					{
						this.c = BufferedGraphicsManager.Current.Allocate(dc, targetRectangle6);
						this.PaintFormBorder(this.c.Graphics, false, rectangle);
						Rectangle a_2 = new Rectangle(rectangle.Right - this.a, targetRectangle6.Bottom - height, this.a - 1, height);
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
						this.d(this.b.Graphics, rectangle);
					}
					if (this.c != null)
					{
						this.d(this.c.Graphics, rectangle);
					}
				}
				this.d = true;
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0002E134 File Offset: 0x0002C334
		internal void r()
		{
			if (this.a != null && this.a.FormBorderStyle == FormBorderStyle.None)
			{
				return;
			}
			if (base.Handle != IntPtr.Zero)
			{
				IntPtr intPtr = JNSAU.d(base.Handle);
				try
				{
					this.CreateBuffers(intPtr);
					if (this.d)
					{
						if (this.a != null)
						{
							this.a.Render(intPtr);
						}
						if (this.b != null)
						{
							this.b.Render(intPtr);
						}
						if (this.c != null)
						{
							this.c.Render(intPtr);
						}
						if (this.d != null)
						{
							this.d.Render(intPtr);
						}
					}
				}
				finally
				{
					JNSAU.a(base.Handle, intPtr);
				}
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0002E1F4 File Offset: 0x0002C3F4
		internal void a(Graphics A_1, Rectangle A_2)
		{
			A_1.FillRectangle(Brushes.White, A_2);
			Color aw = this.ColorScheme.aw;
			Color cO = this.ColorScheme.cO;
			Rectangle rect = new Rectangle(A_2.X, A_2.Y + 1, A_2.Width, A_2.Height - 2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.Empty, Color.Empty, LinearGradientMode.Vertical);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.ColorScheme.cP,
					this.ColorScheme.cQ,
					this.ColorScheme.cR,
					this.ColorScheme.cS,
					this.ColorScheme.cT,
					this.ColorScheme.cU
				},
				Positions = new float[]
				{
					0f,
					0.11111111f,
					0.11111111f,
					0.2962963f,
					0.2962963f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(cO);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			pen.Dispose();
			pen = new Pen(aw);
			A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
			pen.Dispose();
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0002E3A0 File Offset: 0x0002C5A0
		internal void b(Graphics A_1, Rectangle A_2)
		{
			A_1.FillRectangle(Brushes.White, A_2);
			Color aA = this.ColorScheme.aA;
			Color cY = this.ColorScheme.cY;
			Rectangle rect = new Rectangle(A_2.X, A_2.Y + 1, A_2.Width, A_2.Height - 2);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.Empty, Color.Empty, LinearGradientMode.Vertical);
			linearGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = new Color[]
				{
					this.ColorScheme.cV,
					this.ColorScheme.cW,
					this.ColorScheme.cX,
					this.ColorScheme.cY
				},
				Positions = new float[]
				{
					0f,
					0.2962963f,
					0.2962963f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(cY);
			A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			pen.Dispose();
			pen = new Pen(aA);
			A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
			pen.Dispose();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0002E51C File Offset: 0x0002C71C
		internal void c(Graphics A_1, Rectangle A_2)
		{
			if (this.a != null && this.a.Visible)
			{
				this.a.a(A_1, A_2, this.a);
			}
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (this.a != null)
				{
					this.a(((JNSAG)this.a).IsInDesignMode || this.a == Form.ActiveForm);
				}
				else
				{
					this.a(this.a == Form.ActiveForm);
				}
				if (!this.b() && Form.ActiveForm != null && Form.ActiveForm.ActiveMdiChild == this.a && this.a.MdiParent == Form.ActiveForm)
				{
					this.a(true);
				}
			}
			catch
			{
				this.a(true);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			Color color;
			if (this.b())
			{
				color = this.ColorScheme.aw;
			}
			else
			{
				color = this.ColorScheme.aA;
			}
			Color color2 = Color.FromArgb(100, this.ColorScheme.ax);
			Pen pen = new Pen(color);
			A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right, A_2.Y);
			A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.X, A_2.Bottom);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_1.DrawLine(pen, A_2.Right - 1, A_2.Bottom, A_2.Right - 1, A_2.Y);
			pen.Dispose();
			pen = new Pen(color2);
			A_1.DrawLine(pen, A_2.X + 1, A_2.Bottom - 2, A_2.Right - 2, A_2.Bottom - 2);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0002E714 File Offset: 0x0002C914
		internal virtual void PaintFormBorder(Graphics g, bool drawCaption, Rectangle rect)
		{
			new Rectangle(rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
			Rectangle a_ = new Rectangle(rect.X, rect.Y, rect.Width, this.b + this.e() - 1);
			Color color;
			Color color2;
			Color color3;
			if (this.b())
			{
				color = this.ColorScheme.aw;
				color2 = this.ColorScheme.ax;
				color3 = this.ColorScheme.ay;
				Color az = this.ColorScheme.az;
				if (drawCaption)
				{
					this.a(g, a_);
				}
			}
			else
			{
				color = this.ColorScheme.aA;
				color2 = this.ColorScheme.aB;
				color3 = this.ColorScheme.aC;
				Color aD = this.ColorScheme.aD;
				if (drawCaption)
				{
					this.b(g, a_);
				}
			}
			using (Pen pen = new Pen(this.ColorScheme.au))
			{
				g.DrawLine(pen, rect.X, rect.Y + this.b + this.e() - 1, rect.Right, rect.Y + this.b + this.e() - 1);
			}
			Pen pen2 = new Pen(color2);
			Pen pen3 = new Pen(color);
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.HighQuality;
			Pen pen4 = new Pen(color, 3f);
			g.DrawArc(pen4, rect.X, rect.Y, JNSR.c, JNSR.c, 180, 90);
			g.DrawArc(pen4, rect.Right - JNSR.c - 1, rect.Y, JNSR.c, JNSR.c, 270, 90);
			g.SmoothingMode = smoothingMode;
			g.DrawLine(pen3, rect.X, rect.Y, rect.Right, rect.Y);
			g.DrawLine(pen3, rect.X, rect.Y, rect.X, rect.Bottom);
			g.DrawLine(pen3, rect.X + 1, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
			g.DrawLine(pen3, rect.Right - 1, rect.Bottom, rect.Right - 1, rect.Y);
			pen3.Dispose();
			pen3 = new Pen(color2);
			rect.Y += this.b + this.e() - 1;
			rect.Height -= this.b + this.e() - 1;
			g.DrawLine(pen3, rect.X + 1, rect.Y, rect.X + 1, rect.Bottom - 2);
			g.DrawLine(pen3, rect.Right - 2, rect.Bottom - 2, rect.Right - 2, rect.Y);
			g.DrawLine(pen2, rect.X + 1, rect.Bottom - 2, rect.Right - 2, rect.Bottom - 2);
			pen3.Dispose();
			pen3 = new Pen(color3);
			g.DrawLine(pen3, rect.X + 2, rect.Y, rect.X + 2, rect.Bottom - 3);
			g.DrawLine(pen3, rect.Right - 3, rect.Bottom - 3, rect.Right - 3, rect.Y);
			g.DrawLine(pen2, rect.X + 1, rect.Bottom - 3, rect.Right - 2, rect.Bottom - 3);
			g.DrawLine(pen2, rect.X + 3, rect.Y, rect.X + 3, rect.Bottom - 4);
			g.DrawLine(pen2, rect.X + 1, rect.Bottom - 4, rect.Right - 2, rect.Bottom - 4);
			g.DrawLine(pen2, rect.Right - 4, rect.Bottom - 4, rect.Right - 4, rect.Y);
			if (this.a > 4)
			{
				for (int i = 1; i <= this.a - 4; i++)
				{
					g.DrawLine(pen3, rect.X + 3 + i, rect.Y, rect.X + 3 + i, rect.Bottom - 4 - i);
					g.DrawLine(pen2, rect.X + 2 + i, rect.Bottom - 4 - i, rect.Right - 3 - i, rect.Bottom - 4 - i);
					g.DrawLine(pen2, rect.Right - 4 - i, rect.Bottom - 4 - i, rect.Right - 4 - i, rect.Y);
				}
			}
			pen4.Dispose();
			pen3.Dispose();
			pen2.Dispose();
			this.a(g);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0002EC48 File Offset: 0x0002CE48
		internal void d(Graphics A_1, Rectangle A_2)
		{
			Pen pen;
			if (this.b())
			{
				pen = new Pen(this.ColorScheme.aw, 3f);
			}
			else
			{
				pen = new Pen(this.ColorScheme.aA, 3f);
			}
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.DrawArc(pen, A_2.X, A_2.Bottom - JNSR.c - 1, JNSR.c, JNSR.c, 90, 90);
			A_1.DrawArc(pen, A_2.Right - JNSR.c - 1, A_2.Bottom - JNSR.c - 1, JNSR.c, JNSR.c, 0, 90);
			A_1.SmoothingMode = smoothingMode;
			pen.Dispose();
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0002ED04 File Offset: 0x0002CF04
		internal GraphicsPath a(Rectangle A_1)
		{
			GraphicsPath graphicsPath = new GraphicsPath();
			int num = JNSR.c / 2;
			graphicsPath.AddArc(A_1.X, A_1.Y, JNSR.c, JNSR.c, 180f, 90f);
			graphicsPath.AddLine(A_1.X + num, A_1.Y, A_1.Right - num, A_1.Y);
			graphicsPath.AddArc(A_1.Right - JNSR.c - 1, A_1.Y, JNSR.c, JNSR.c, 270f, 90f);
			graphicsPath.AddLine(A_1.Right, A_1.Y + num + 1, A_1.Right, A_1.Bottom - num);
			graphicsPath.AddArc(A_1.Right - JNSR.c - 1, A_1.Bottom - JNSR.c - 1, JNSR.c, JNSR.c, 0f, 90f);
			graphicsPath.AddLine(A_1.Right - num, A_1.Bottom, A_1.X + num, A_1.Bottom);
			graphicsPath.AddArc(A_1.X, A_1.Bottom - JNSR.c - 1, JNSR.c, JNSR.c, 90f, 90f);
			graphicsPath.AddLine(A_1.X, A_1.Bottom - num, A_1.X, A_1.Top + num);
			return graphicsPath;
		}

		// Token: 0x04000459 RID: 1113
		internal const int _Deleted;

		// Token: 0x0400045A RID: 1114
		internal const int $FD$BD;

		// Token: 0x0400045B RID: 1115
		internal bool a;

		// Token: 0x0400045C RID: 1116
		protected Form a;

		// Token: 0x0400045D RID: 1117
		protected internal int a;

		// Token: 0x0400045E RID: 1118
		protected Ribbon a;

		// Token: 0x0400045F RID: 1119
		protected int b;

		// Token: 0x04000460 RID: 1120
		private JNSCP a;

		// Token: 0x04000461 RID: 1121
		private JNSAU.c a;

		// Token: 0x04000462 RID: 1122
		private bool b;

		// Token: 0x04000463 RID: 1123
		private bool c;

		// Token: 0x04000464 RID: 1124
		private JNSC a;

		// Token: 0x04000465 RID: 1125
		private JNSC b;

		// Token: 0x04000466 RID: 1126
		internal BufferedGraphics a;

		// Token: 0x04000467 RID: 1127
		internal BufferedGraphics b;

		// Token: 0x04000468 RID: 1128
		internal BufferedGraphics c;

		// Token: 0x04000469 RID: 1129
		internal BufferedGraphics d;

		// Token: 0x0400046A RID: 1130
		internal Font a;

		// Token: 0x0400046B RID: 1131
		internal bool d;

		// Token: 0x0400046C RID: 1132
		internal JNSC c;

		// Token: 0x0400046D RID: 1133
		internal JNSC d;

		// Token: 0x0400046E RID: 1134
		internal JNSC e;

		// Token: 0x0400046F RID: 1135
		internal JNSC f;

		// Token: 0x04000470 RID: 1136
		internal RibbonStatusBar a;

		// Token: 0x04000471 RID: 1137
		internal bool e;

		// Token: 0x04000472 RID: 1138
		private bool f;

		// Token: 0x04000473 RID: 1139
		internal static int c = 7;
	}
}
