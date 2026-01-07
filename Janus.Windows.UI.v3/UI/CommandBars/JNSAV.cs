using System;
using System.ComponentModel;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000AD RID: 173
	internal partial class JNSAV : Form
	{
		// Token: 0x06001351 RID: 4945 RVA: 0x00076198 File Offset: 0x00074398
		public JNSAV(UICommandBar commandBar)
		{
			base.ShowInTaskbar = false;
			base.Size = commandBar.FloatingSize;
			this.a = JNSBD.a(commandBar.CommandManager.ContainerControl);
			if (this.a != null)
			{
				this.Font = this.a.Font;
			}
			this.a(commandBar);
			base.Location = commandBar.FloatingLocation;
			commandBar.Location = Point.Empty;
			this.a();
			this.Text = commandBar.Text;
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.Selectable, true);
			this.d().CommandManager.D().a(this);
			base.Owner = this.a;
			if (this.d().CommandManager.ContainerControl != null)
			{
				this.d().CommandManager.ContainerControl.VisibleChanged += this.a;
			}
			if (this.a != null)
			{
				this.a.Activated += this.b;
				this.a.Deactivate += this.c;
			}
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x000762F6 File Offset: 0x000744F6
		private void a(object A_1, EventArgs A_2)
		{
			if (!base.IsDisposed && this.b() != null && this.b().ContainerControl != null)
			{
				base.Visible = this.b().ContainerControl.Visible;
			}
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x0007632B File Offset: 0x0007452B
		private void b(object A_1, EventArgs A_2)
		{
			if (!base.IsDisposed)
			{
				base.Visible = true;
			}
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x0007633C File Offset: 0x0007453C
		private void c(object A_1, EventArgs A_2)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (!base.IsDisposed && Form.ActiveForm == null && !this.g())
				{
					base.Visible = false;
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x00076484 File Offset: 0x00074684
		private void a()
		{
			base.FormBorderStyle = FormBorderStyle.None;
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x0007648D File Offset: 0x0007468D
		public UICommandManager b()
		{
			if (this.a != null)
			{
				return this.a.CommandManager;
			}
			return null;
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x000764A4 File Offset: 0x000746A4
		private JanusColorScheme c()
		{
			if (this.b() != null)
			{
				return this.b().o();
			}
			return null;
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x000764BB File Offset: 0x000746BB
		public UICommandBar d()
		{
			return this.a;
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x000764C4 File Offset: 0x000746C4
		public void a(UICommandBar A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					if (!base.Controls.Contains(this.a))
					{
						base.Controls.Add(this.a);
						return;
					}
				}
				else
				{
					base.Dispose();
				}
			}
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00076514 File Offset: 0x00074714
		public string e()
		{
			return this.a;
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x0007651C File Offset: 0x0007471C
		public void a(string A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x00076528 File Offset: 0x00074728
		internal void a(Point A_1)
		{
			UICommandManager commandManager = this.d().CommandManager;
			JNSBI.a(base.Handle, new IntPtr(0), A_1.X, A_1.Y, 0, 0, 17U);
			JNSBI.a(base.Handle, 4);
			if (!base.Visible)
			{
				JNSBI.a(base.Handle, 1);
			}
			if (!base.Visible)
			{
				base.Show();
			}
			foreach (object obj in commandManager.CommandBars)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (uicommandBar.P() != null)
				{
					JNSCZ jnscz = uicommandBar.P();
					JNSBI.a(jnscz.Handle, new IntPtr(0), 0, 0, 0, 0, 19U);
					while (jnscz.ChildMenu != null)
					{
						jnscz = jnscz.ChildMenu;
						JNSBI.a(jnscz.Handle, new IntPtr(0), 0, 0, 0, 0, 19U);
					}
					break;
				}
			}
			base.Bounds = base.Bounds;
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x0007663C File Offset: 0x0007483C
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style = int.MinValue;
				createParams.Style |= 67108864;
				createParams.Style |= 33554432;
				createParams.ExStyle += 128;
				if (Environment.OSVersion.Platform != PlatformID.Win32NT)
				{
					createParams.ExStyle += 134217728;
				}
				else if (Environment.OSVersion.Version.Major > 4)
				{
					createParams.ExStyle += 134217728;
				}
				return createParams;
			}
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x000766D8 File Offset: 0x000748D8
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 6)
			{
				if (msg == 28)
				{
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						if (Form.ActiveForm == null && !this.g())
						{
							base.Visible = false;
						}
						else
						{
							base.Visible = true;
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					if (base.Visible)
					{
						JNSBI.a(base.Handle);
						this.a(base.Location);
					}
					base.WndProc(ref m);
					return;
				}
				switch (msg)
				{
				case 32:
					if (this.f() != null && this.f().Modal && base.Enabled && !base.CanFocus)
					{
						base.Enabled = false;
						base.Enabled = true;
					}
					base.WndProc(ref m);
					return;
				case 33:
					m.Result = (IntPtr)3;
					return;
				default:
					base.WndProc(ref m);
					break;
				}
			}
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x000767CC File Offset: 0x000749CC
		public Form f()
		{
			return this.a;
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x000767D4 File Offset: 0x000749D4
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.d != null && this.d.c.Contains(e.X, e.Y) && this.d == this.b)
			{
				this.d().d(true);
			}
			this.b(null);
			this.a = Point.Empty;
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x00076854 File Offset: 0x00074A54
		private bool g()
		{
			return this.b() != null && this.b().q;
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0007686C File Offset: 0x00074A6C
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			if (this.a != null)
			{
				Point pt = base.PointToClient(Cursor.Position);
				if (this.a.c.Contains(pt) && this.a(pt.X, pt.Y) == null)
				{
					this.d().ag();
				}
			}
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x000768CC File Offset: 0x00074ACC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				JNSBI.a(base.Handle, new IntPtr(0), base.Location.X, base.Location.Y, 0, 0, 17U);
				JNSD jnsd = null;
				if (!this.g())
				{
					jnsd = this.a(e.X, e.Y);
				}
				if (jnsd != null)
				{
					this.b(jnsd);
					if (jnsd == this.a)
					{
						Point a_ = base.PointToScreen(this.a.c.Location);
						this.b = true;
						this.d().a(this.a, a_);
						this.b = false;
						base.Invalidate();
						return;
					}
				}
				else
				{
					this.d().CommandManager.a(null);
					if (this.a.c.Contains(e.X, e.Y))
					{
						this.a = Cursor.Position;
						this.a = ResizeMode.Floating;
					}
					if (e.X <= base.ClientRectangle.X + 3)
					{
						this.a = Cursor.Position;
						this.a = ResizeMode.Left;
						return;
					}
					if (e.X >= base.ClientRectangle.Right - 3)
					{
						this.a = Cursor.Position;
						this.a = ResizeMode.Right;
						return;
					}
					if (e.Y <= base.ClientRectangle.Top + 3)
					{
						this.a = Cursor.Position;
						this.a = ResizeMode.Top;
						return;
					}
					if (e.Y >= base.ClientRectangle.Bottom - 3)
					{
						this.a = Cursor.Position;
						this.a = ResizeMode.Bottom;
						return;
					}
				}
			}
			else if (e.Button == MouseButtons.Right && !this.g() && this.d().CommandManager.ShowQuickCustomizeMenu)
			{
				this.d().CommandManager.b(this);
			}
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x00076ABC File Offset: 0x00074CBC
		internal JNSD h()
		{
			return this.c;
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x00076AC4 File Offset: 0x00074CC4
		internal void a(JNSD A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.c(false);
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.c.c(true);
				}
			}
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x00076AFE File Offset: 0x00074CFE
		internal JNSD i()
		{
			return this.d;
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00076B08 File Offset: 0x00074D08
		internal void b(JNSD A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.d(false);
					if (this.a != null)
					{
						this.a.DestroyHandle();
						this.a = null;
					}
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.d.d(true);
				}
			}
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x00076B68 File Offset: 0x00074D68
		private JNSD a(int A_1, int A_2)
		{
			if (this.b != null && this.b.c.Contains(A_1, A_2))
			{
				return this.b;
			}
			if (this.a != null && this.a.c.Contains(A_1, A_2))
			{
				return this.a;
			}
			return null;
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x00076BBC File Offset: 0x00074DBC
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(null);
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x00076BCC File Offset: 0x00074DCC
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (!this.a.IsEmpty)
			{
				if (this.a == null)
				{
					this.a = new JNSCT(this.a, this.a, this.a, base.PointToClient(this.a));
				}
				this.a.b(Cursor.Position);
				return;
			}
			if (!this.g())
			{
				JNSD a_ = this.a(e.X, e.Y);
				this.a(a_);
			}
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00076C54 File Offset: 0x00074E54
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.a != null)
			{
				Size size = base.Size;
				size.Height -= 6;
				size.Width -= 6;
				this.a.FloatingSize = size;
			}
			this.j();
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x00076CA7 File Offset: 0x00074EA7
		internal void j()
		{
			if (this.a != null)
			{
				this.a.X();
			}
			this.c = true;
			base.Invalidate(true);
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x00076CCC File Offset: 0x00074ECC
		// (set) Token: 0x0600136F RID: 4975 RVA: 0x00076D9C File Offset: 0x00074F9C
		public override Cursor Cursor
		{
			get
			{
				if (Control.MouseButtons == MouseButtons.None && this.d() != null && !this.a.u)
				{
					Point point = base.PointToClient(Cursor.Position);
					if (this.h() != null)
					{
						return base.Cursor;
					}
					if (point.X <= base.ClientRectangle.X + 3)
					{
						return Cursors.SizeWE;
					}
					if (point.X >= base.ClientRectangle.Right - 3)
					{
						return Cursors.SizeWE;
					}
					if (point.Y <= base.ClientRectangle.Top + 3)
					{
						return Cursors.SizeNS;
					}
					if (point.Y >= base.ClientRectangle.Bottom - 3)
					{
						return Cursors.SizeNS;
					}
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x00076DA8 File Offset: 0x00074FA8
		private void a(Graphics A_1)
		{
			Rectangle a_ = this.a.c;
			a_.Inflate(3, 3);
			a_.Height -= 3;
			JNSAX jnsax = new JNSAX(global::a.a("ᒻᓎᓋᓊᓛ"), VisualStyle.Standard, Office2007ColorScheme.Default, Color.Empty);
			jnsax.a(A_1, base.ClientRectangle, a_, this.b);
			if (this.a != null)
			{
				this.a(A_1, this.a.c.Width - 2, JNSBD.a(ColorName.HighlightText, this.c()));
				Pen pen = new Pen(JNSBD.a(ColorName.HighlightText, this.c()));
				if (this.a.d())
				{
					Rectangle rectangle = this.a.c;
					rectangle.Inflate(-2, 0);
					rectangle.Y += 2;
					rectangle.Height -= 2;
					A_1.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.X, rectangle.Bottom - 1);
					A_1.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.Right - 1, rectangle.Y);
					A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Y, rectangle.Right - 1, rectangle.Bottom - 1);
				}
				else if (this.a.c())
				{
					Rectangle a_2 = this.a.c;
					a_2.Inflate(-2, -2);
					JNSBD.a(A_1, pen, a_2);
				}
				pen.Dispose();
			}
			JNSBW jnsbw = new JNSBW(!this.d().k());
			jnsbw.a(false);
			jnsbw.b(StringAlignment.Center);
			Rectangle a_3 = this.a.b;
			if (this.a != null)
			{
				a_3.Width = this.a.c.Left;
			}
			else if (this.b != null)
			{
				a_3.Width = this.b.c.Left;
			}
			jnsbw.a(A_1, this.d().Text, a_3, this.d().Font, JNSBD.a(ColorName.HighlightText, this.c()));
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Y += this.a.c.Height;
			clientRectangle.Height -= this.a.c.Height;
			clientRectangle.Inflate(-3, -3);
			jnsax.a(A_1, clientRectangle, clientRectangle, true, DockStyle.Top, VisualStyle.Standard);
			jnsax.a();
			jnsbw.c();
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0007703C File Offset: 0x0007523C
		private void a(Graphics A_1, UIFormatStyle A_2, Color A_3)
		{
			JNSBW jnsbw = new JNSBW(!this.d().k());
			jnsbw.a(false);
			jnsbw.a(StringAlignment.Near);
			jnsbw.b(StringAlignment.Center);
			Brush brush = new SolidBrush(A_3);
			A_1.FillRectangle(brush, this.a.c);
			brush.Dispose();
			jnsbw.a(A_1, this.d().Text, this.a.b, A_2.a(this.d().Font), A_2.c());
			jnsbw.c();
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x000770D0 File Offset: 0x000752D0
		private void a(Graphics A_1, UIStateStyles A_2)
		{
			bool flag = this.b.c() || this.b.d();
			bool flag2 = this.b.c() && this.b.d();
			UIFormatStyle uiformatStyle;
			Image a_;
			if (this.a.D() == VisualStyle.Standard)
			{
				Rectangle rectangle = this.b.c;
				flag = true;
				uiformatStyle = new UIFormatStyle(A_2.FormatStyle);
				uiformatStyle.BackColor = JNSBD.a(ColorName.Control, this.c());
				uiformatStyle.ForeColor = JNSBD.a(ColorName.ControlText, this.c());
				Brush brush = uiformatStyle.a(rectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
				}
			}
			else
			{
				if (this.a.D() == VisualStyle.Office2007)
				{
					uiformatStyle = new UIFormatStyle(A_2.FormatStyle);
					if (this.a == null)
					{
						this.a = new JNSAX(global::a.a("ᒽᓘᓘᓕᓋᓊᓛ"), VisualStyle.Office2007, this.a.E(), this.a.F());
					}
					Color color = Color.Empty;
					if (flag2)
					{
						uiformatStyle.ForeColor = SystemColors.ControlText;
						if (flag)
						{
							uiformatStyle.BackColor = this.a.E;
							color = this.a.G;
						}
						else
						{
							uiformatStyle.BackColor = this.a.D;
							color = this.a.H;
						}
					}
					else if (flag)
					{
						uiformatStyle.BackColor = this.a.C;
						uiformatStyle.ForeColor = SystemColors.ControlText;
						color = this.a.F;
					}
					a_ = JNSBD.a(JNSAC.i());
					JNSBD.a(A_1, this.b, a_, this.d().D(), uiformatStyle, this.c(), flag, this.b.d());
					uiformatStyle.b();
					if (!color.IsEmpty)
					{
						using (Pen pen = new Pen(color))
						{
							JNSBD.a(A_1, pen, this.b.c);
						}
					}
					return;
				}
				uiformatStyle = this.a.a(A_2, flag, flag2, true, false);
			}
			a_ = JNSBD.a(JNSAC.i());
			JNSBD.a(A_1, this.b, a_, this.d().D(), uiformatStyle, this.c(), flag, this.b.d());
			uiformatStyle.b();
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0007732C File Offset: 0x0007552C
		private void b(Graphics A_1, UIStateStyles A_2)
		{
			bool flag = this.a.c();
			bool flag2 = this.a.d() || this.b;
			if (this.d().D() == VisualStyle.Standard || flag2)
			{
				flag = false;
			}
			UIFormatStyle uiformatStyle;
			if (this.a.D() != VisualStyle.Office2007)
			{
				uiformatStyle = this.a.a(A_2, flag, flag2, true, false);
				if (flag2 && this.d().D() != VisualStyle.Standard)
				{
					uiformatStyle.ForeColor = JNSBD.a(ColorName.ControlText, this.c());
					using (Brush brush = new SolidBrush(JNSBD.a(ColorName.Control, this.c())))
					{
						A_1.FillRectangle(brush, this.a.c);
					}
				}
				JNSBD.a(A_1, this.a, null, this.d().D(), uiformatStyle, this.c(), flag, flag2);
				this.a(A_1, this.a.c.Width, uiformatStyle.ForeColor);
				uiformatStyle.b();
				return;
			}
			uiformatStyle = new UIFormatStyle(A_2.FormatStyle);
			if (this.a == null)
			{
				this.a = new JNSAX(global::a.a("ᒽᓘᓘᓕᓋᓊᓛ"), VisualStyle.Office2007, this.a.E(), this.a.F());
			}
			if (flag2)
			{
				uiformatStyle.ForeColor = JNSBD.a(ColorName.ControlText, this.c());
				using (Brush brush2 = new SolidBrush(this.a.a))
				{
					A_1.FillRectangle(brush2, this.a.c);
				}
				using (Pen pen = new Pen(this.a.T))
				{
					Rectangle rectangle = this.a.c;
					A_1.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.X, rectangle.Bottom - 1);
					A_1.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.Right - 1, rectangle.Y);
					A_1.DrawLine(pen, rectangle.Right - 1, rectangle.Y, rectangle.Right - 1, rectangle.Bottom - 1);
				}
				this.a(A_1, this.a.c.Width, uiformatStyle.ForeColor);
				uiformatStyle.b();
				return;
			}
			Color color = Color.Empty;
			if (flag2)
			{
				uiformatStyle.ForeColor = SystemColors.ControlText;
				if (flag)
				{
					uiformatStyle.BackColor = this.a.E;
					color = this.a.G;
				}
				else
				{
					uiformatStyle.BackColor = this.a.D;
					color = this.a.H;
				}
			}
			else if (flag)
			{
				uiformatStyle.BackColor = this.a.C;
				uiformatStyle.ForeColor = SystemColors.ControlText;
				color = this.a.F;
			}
			JNSBD.a(A_1, this.a, null, this.d().D(), uiformatStyle, this.c(), flag, flag2);
			this.a(A_1, this.a.c.Width, uiformatStyle.ForeColor);
			uiformatStyle.b();
			if (!color.IsEmpty)
			{
				using (Pen pen2 = new Pen(color))
				{
					JNSBD.a(A_1, pen2, this.a.c);
				}
			}
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x000776AC File Offset: 0x000758AC
		private void a(Graphics A_1, int A_2, Color A_3)
		{
			int i = (A_2 + 1) / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			Rectangle rectangle = this.a.c;
			Pen pen = new Pen(A_3);
			int num2 = rectangle.Top + (rectangle.Height - num) / 2;
			int num3 = rectangle.Left + (rectangle.Width - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_1.DrawLine(pen, num3, num2 - 1, num3, num2);
				}
				else
				{
					A_1.DrawLine(pen, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2++;
			}
			pen.Dispose();
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0007774C File Offset: 0x0007594C
		internal void b(Graphics A_1)
		{
			if (this.a.b)
			{
				this.a.Z();
			}
			bool flag = false;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			Size size = new Size(6, 6);
			int num = size.Width / 2;
			int num2 = size.Height / 2;
			int num3 = (int)this.d().Font.GetHeight() + 5;
			if (!this.d().w())
			{
				this.a.Location = new Point(num, num2 + num3 + 1);
				base.Size = new Size(this.a.Width + size.Width, this.a.Height + num3 + size.Height + 1);
			}
			else
			{
				this.a.Location = new Point(num, num2 + num3);
				base.Size = new Size(this.a.Width + size.Width, this.a.Height + num3 + size.Height);
			}
			this.a = new JNSD();
			this.a.c = new Rectangle(num, num2, base.Width - size.Width, num3);
			this.a.b = this.a.c;
			int num4 = this.a.c.Right - num3;
			if (this.d().p())
			{
				this.b = new JNSD(this);
				if (this.a.D() != VisualStyle.Standard || this.d().t())
				{
					this.b.c = new Rectangle(num4, num2, num3, num3);
					num4 -= num3 + 1;
				}
				else
				{
					this.b.c = new Rectangle(num4 + 2, num2 + 2, num3 - 4, num3 - 4);
					num4 -= num3;
				}
			}
			if (this.a.n())
			{
				if (this.a == null)
				{
					this.a = new JNSE(null, global::a.a(""));
					this.a.a = this;
				}
				if (this.a.D() == VisualStyle.Standard && !this.a.t())
				{
					this.a.c = new Rectangle(num + 2, num2 + 2, num3 - 4, num3 - 4);
					JNSD jnsd = this.a;
					jnsd.b.X = jnsd.b.X + num3;
					JNSD jnsd2 = this.a;
					jnsd2.b.Width = jnsd2.b.Width - num3;
				}
				else
				{
					this.a.c = new Rectangle(num4, num2, num3, num3);
					num4 -= num3;
				}
			}
			else
			{
				this.a = null;
			}
			this.a.b.Width = num4 - this.a.c.Left;
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
			this.c = false;
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00077A30 File Offset: 0x00075C30
		protected override void OnPaint(PaintEventArgs e)
		{
			VisualStyle visualStyle = this.a.D();
			if (this.c)
			{
				this.b(e.Graphics);
			}
			UIStateStyles uistateStyles = this.a.Y();
			Color color = JNSBD.a(ColorName.Control, this.c());
			Color color2 = JNSBD.a(ColorName.ControlDark, this.c());
			Color color3 = color2;
			Color a_ = color3;
			uistateStyles.FormatStyle.FontBold = TriState.True;
			uistateStyles.FormatStyle.ForeColor = Color.White;
			if (visualStyle == VisualStyle.Office2003 || visualStyle == VisualStyle.VS2005 || visualStyle == VisualStyle.Office2007)
			{
				if ((this.a.t() && visualStyle != VisualStyle.VS2005) || visualStyle == VisualStyle.Office2007)
				{
					this.a = new JNSAX(global::a.a("ᒻᓎᓋᓊᓛ"), visualStyle, this.a.E(), this.a.F());
					this.a.a(e.Graphics, base.ClientRectangle, base.ClientRectangle, true, DockStyle.Top, visualStyle);
					this.a.a();
					this.a = null;
					color3 = JNSAX.a(visualStyle, this.a.E(), this.a.F());
					a_ = color3;
				}
				else
				{
					Color a_2 = ControlPaint.DarkDark(color);
					color3 = JNSBD.a(color2, a_2, 0.85f);
				}
			}
			else if (this.a.t())
			{
				this.a(e.Graphics);
				return;
			}
			if (visualStyle != VisualStyle.Standard)
			{
				Pen pen = new Pen(color3);
				Rectangle a_3 = base.ClientRectangle;
				a_3 = JNSBD.a(e.Graphics, pen, a_3);
				a_3 = JNSBD.a(e.Graphics, pen, a_3);
				if (this.d().D() != VisualStyle.Standard)
				{
					e.Graphics.DrawLine(pen, a_3.Left, a_3.Top, a_3.Left + 1, a_3.Top + 1);
					e.Graphics.DrawLine(pen, a_3.Left, a_3.Bottom - 1, a_3.Left + 1, a_3.Bottom);
					e.Graphics.DrawLine(pen, a_3.Right - 1, a_3.Top, a_3.Right, a_3.Top + 1);
					e.Graphics.DrawLine(pen, a_3.Right - 1, a_3.Bottom - 1, a_3.Right, a_3.Bottom);
				}
			}
			else
			{
				a_ = JNSBD.a(ColorName.Highlight, this.c());
				uistateStyles.FormatStyle.ForeColor = JNSBD.a(ColorName.HighlightText, this.c());
				JNSBD.a(e.Graphics, color, base.ClientRectangle, BorderStyle.Raised);
			}
			this.a(e.Graphics, uistateStyles.FormatStyle, a_);
			if (this.b != null)
			{
				this.a(e.Graphics, uistateStyles);
			}
			if (this.a != null)
			{
				this.b(e.Graphics, uistateStyles);
			}
			if (!this.d().t() && this.d != null && this.d().D() == VisualStyle.OfficeXP && this.d == this.a)
			{
				UIStateStyles a_4 = uistateStyles.a(this.a.a.ac());
				UIFormatStyle uiformatStyle = this.d().a(a_4, false, false, true, false);
				this.a(e.Graphics, this.d.c, uiformatStyle);
				uiformatStyle.b();
			}
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			uistateStyles.FormatStyle.b();
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x00077D9C File Offset: 0x00075F9C
		private void a(Graphics A_1, Rectangle A_2, UIFormatStyle A_3)
		{
			JNSCZ jnscz = this.d().P();
			if (jnscz != null)
			{
				Rectangle empty = Rectangle.Empty;
				Color.FromArgb(75, 0, 0, 0);
				Color.FromArgb(0, 0, 0, 0);
				Color baseColor = A_3.BackColor;
				if (baseColor.IsEmpty)
				{
					baseColor = JNSBD.a(ColorName.Control, this.c());
				}
				Pen pen = new Pen(ControlPaint.Dark(baseColor, 0.4f));
				if (jnscz.d)
				{
					if (!jnscz.e)
					{
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
						A_1.DrawLine(pen, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
						A_1.DrawLine(pen, A_2.X, A_2.Bottom, A_2.Right - 1, A_2.Bottom);
					}
					else
					{
						A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
						A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
						A_1.DrawLine(pen, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
					}
				}
				else if (!jnscz.e)
				{
					A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.X, A_2.Bottom - 1);
					A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
					A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
					A_1.DrawLine(pen, A_2.Right, A_2.Y, A_2.Right, A_2.Bottom - 1);
				}
				else
				{
					A_1.DrawLine(pen, A_2.Right - 1, A_2.Y, A_2.Right - 1, A_2.Bottom - 1);
					A_1.DrawLine(pen, A_2.X, A_2.Y, A_2.Right - 1, A_2.Y);
					A_1.DrawLine(pen, A_2.X, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
				}
				A_2.Location = base.PointToScreen(A_2.Location);
				A_2.Width += 4;
				A_2.Height += 4;
				if (this.a == null && JNSG.b())
				{
					this.a = new JNSAR();
					this.a.b = jnscz.e;
					this.a.a(A_2, this.d().t(), this.d().D(), this.c());
				}
				else
				{
					this.a.a(A_2);
				}
				pen.Dispose();
			}
		}

		// Token: 0x04000752 RID: 1874
		internal JNSD a;

		// Token: 0x04000753 RID: 1875
		private JNSE a;

		// Token: 0x04000754 RID: 1876
		private JNSD b;

		// Token: 0x04000755 RID: 1877
		private JNSAR a;

		// Token: 0x04000758 RID: 1880
		private string a = global::a.a("");

		// Token: 0x0400075A RID: 1882
		internal ResizeMode a;

		// Token: 0x0400075B RID: 1883
		internal JNSCT a;

		// Token: 0x0400075C RID: 1884
		internal Point a = Point.Empty;

		// Token: 0x0400075D RID: 1885
		private bool b;

		// Token: 0x0400075E RID: 1886
		private JNSD c;

		// Token: 0x0400075F RID: 1887
		private JNSD d;

		// Token: 0x04000760 RID: 1888
		private bool c = true;

		// Token: 0x04000761 RID: 1889
		private JNSAX a;
	}
}
