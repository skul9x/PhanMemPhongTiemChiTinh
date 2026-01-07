using System;
using System.ComponentModel;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000066 RID: 102
	internal class JNSCM : Panel
	{
		// Token: 0x06001008 RID: 4104 RVA: 0x00061314 File Offset: 0x0005F514
		internal JNSCM(UIPanelManager panelManager, UIPanelBase panel, UIAutoHideStrip parentStrip)
		{
			this.f();
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
			this.a = parentStrip;
			this.a = panel;
			panel.a(this);
			this.a = panelManager;
			this.a = parentStrip.AutoHideDock;
			this.a = this.a.a(this.a, panel);
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0006137C File Offset: 0x0005F57C
		internal void a(bool A_1, bool A_2)
		{
			this.a.X();
			this.a = JNSBD.b(this.a);
			this.a = this.a.Dock;
			Rectangle bounds = this.a;
			switch (this.a)
			{
			case AutoHideStripDock.Left:
				base.DockPadding.Right = 1;
				this.a.a(DockStyle.Right);
				bounds.Width = 0;
				break;
			case AutoHideStripDock.Top:
				base.DockPadding.Bottom = 1;
				this.a.a(DockStyle.Bottom);
				bounds.Height = 0;
				break;
			case AutoHideStripDock.Bottom:
				base.DockPadding.Top = 1;
				this.a.a(DockStyle.Top);
				bounds.Y = bounds.Bottom;
				bounds.Height = 0;
				break;
			case AutoHideStripDock.Right:
				base.DockPadding.Left = 1;
				this.a.a(DockStyle.Left);
				bounds.X = bounds.Right;
				bounds.Width = 0;
				break;
			}
			base.Bounds = bounds;
			this.a.ContainerControl.Controls.Add(this);
			base.BringToFront();
			base.Visible = true;
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				this.a.Parent = this;
				this.a.Visible = true;
				this.a.Resize += this.e;
				base.Parent.Resize += this.a;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (this.a == null || this.a.AllowAutoHideAnimation)
			{
				this.a = new Timer();
				this.a.Interval = 25;
				this.a = 4;
				this.a.Tick += this.b;
				if (this.a != null)
				{
					this.a.i(this.a);
				}
				if (this.a != null)
				{
					this.a.Start();
				}
			}
			else
			{
				if (this.a != null)
				{
					this.a.i(this.a);
				}
				this.a.i();
				if (!base.ContainsFocus)
				{
					this.c();
				}
			}
			if (A_2)
			{
				this.a.Activate();
			}
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x000615D0 File Offset: 0x0005F7D0
		protected override void OnParentVisibleChanged(EventArgs e)
		{
			base.OnParentVisibleChanged(e);
			this.d();
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x000615DF File Offset: 0x0005F7DF
		private void a(object A_1, EventArgs A_2)
		{
			this.d();
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x000615E8 File Offset: 0x0005F7E8
		private void b(object A_1, EventArgs A_2)
		{
			this.a += 8;
			Rectangle bounds = base.Bounds;
			bool flag = false;
			switch (this.a)
			{
			case AutoHideStripDock.Left:
				bounds.Width += this.a;
				break;
			case AutoHideStripDock.Top:
				bounds.Height += this.a;
				break;
			case AutoHideStripDock.Bottom:
				bounds.Y -= this.a;
				bounds.Height += this.a;
				break;
			case AutoHideStripDock.Right:
				bounds.X -= this.a;
				bounds.Width += this.a;
				break;
			}
			switch (this.a)
			{
			case AutoHideStripDock.Left:
			case AutoHideStripDock.Right:
				if (bounds.Width > this.a.Width)
				{
					flag = true;
					bounds = this.a;
				}
				break;
			case AutoHideStripDock.Top:
			case AutoHideStripDock.Bottom:
				if (bounds.Height > this.a.Height)
				{
					flag = true;
					bounds = this.a;
				}
				break;
			}
			base.Bounds = bounds;
			base.Update();
			if (flag)
			{
				this.a();
				if (!base.ContainsFocus)
				{
					this.c();
				}
			}
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x00061728 File Offset: 0x0005F928
		private void a()
		{
			try
			{
				if (this.a != null)
				{
					Timer timer = this.a;
					this.a = null;
					timer.Stop();
					timer.Tick -= this.b;
					timer.Dispose();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00061780 File Offset: 0x0005F980
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a.j().DrawPanelBorder(e.Graphics, this.a, base.ClientRectangle);
			base.OnPaint(e);
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x000617AC File Offset: 0x0005F9AC
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				if (base.IsDisposed)
				{
					this.b();
					this.a(false);
				}
				else
				{
					bool flag = true;
					Point pt = base.PointToClient(Cursor.Position);
					if (!this.a.w())
					{
						flag = false;
					}
					else if (this.a.Capture || base.ClientRectangle.Contains(pt))
					{
						flag = false;
					}
					else if (this.a != null)
					{
						pt = this.a.PointToClient(Cursor.Position);
						if (this.a.a(this.a.PanelFromPoint(pt.X, pt.Y)) == this.a)
						{
							flag = false;
						}
					}
					if (flag)
					{
						this.b();
						this.a(true);
					}
				}
			}
			catch
			{
				this.b();
				this.a(false);
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x00061890 File Offset: 0x0005FA90
		private void b()
		{
			try
			{
				if (this.b != null)
				{
					Timer timer = this.b;
					this.b = null;
					timer.Stop();
					timer.Tick -= this.c;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x000618EC File Offset: 0x0005FAEC
		private void c()
		{
			if (this.b != null)
			{
				this.b();
			}
			this.a = 4;
			this.b = new Timer();
			this.b.Interval = 1000;
			this.b.Tick += this.c;
			this.b.Start();
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0006194B File Offset: 0x0005FB4B
		protected override void OnEnter(EventArgs e)
		{
			this.b();
			base.OnEnter(e);
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x0006195A File Offset: 0x0005FB5A
		protected override void OnLeave(EventArgs e)
		{
			this.c();
			base.OnLeave(e);
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x00061969 File Offset: 0x0005FB69
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			base.Invalidate();
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x00061978 File Offset: 0x0005FB78
		internal void a(bool A_1)
		{
			if (this.a || (this.e() != null && !this.e().r()))
			{
				return;
			}
			if (A_1 && this.a.AllowAutoHideAnimation)
			{
				this.a();
				this.a = true;
				this.a = new Timer();
				this.a.Interval = 22;
				this.a.Tick += this.d;
				this.a.Start();
				return;
			}
			this.d();
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00061A04 File Offset: 0x0005FC04
		private void d(object A_1, EventArgs A_2)
		{
			this.a += 8;
			Rectangle bounds = base.Bounds;
			bool flag = false;
			switch (this.a)
			{
			case AutoHideStripDock.Left:
				bounds.Width -= this.a;
				break;
			case AutoHideStripDock.Top:
				bounds.Height -= this.a;
				break;
			case AutoHideStripDock.Bottom:
				bounds.Y += this.a;
				bounds.Height -= this.a;
				break;
			case AutoHideStripDock.Right:
				bounds.X += this.a;
				bounds.Width -= this.a;
				break;
			}
			switch (this.a)
			{
			case AutoHideStripDock.Left:
			case AutoHideStripDock.Right:
				if (bounds.Width <= 0)
				{
					flag = true;
				}
				break;
			case AutoHideStripDock.Top:
			case AutoHideStripDock.Bottom:
				if (bounds.Height <= 0)
				{
					flag = true;
				}
				break;
			}
			if (flag)
			{
				this.d();
				return;
			}
			base.Bounds = bounds;
			base.Update();
			Control control = JNSBD.b(this);
			if (control != null && !control.IsDisposed)
			{
				control.Update();
			}
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00061B30 File Offset: 0x0005FD30
		private void a(Control A_1, Control A_2)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				Control parent = A_1.Parent;
				if (A_2 != parent)
				{
					Form form = null;
					if (A_1.TopLevelControl is Form)
					{
						form = (Form)A_1.TopLevelControl;
					}
					if (form != null && (form.ActiveControl == A_1 || A_1.Contains(form.ActiveControl)))
					{
						A_1.Hide();
						form.SelectNextControl(A_1, true, true, true, true);
						A_1.Show();
					}
					A_1.Parent = A_2;
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x00061BC4 File Offset: 0x0005FDC4
		internal void d()
		{
			try
			{
				base.Visible = false;
				this.b();
				this.a();
				this.a.Resize -= this.e;
				Control control = JNSBD.b(this);
				if (control != null)
				{
					control.Resize -= this.a;
				}
				this.a.a(null);
				this.a = false;
				this.a.a(this.a);
				if (this.a != null)
				{
					this.a.b(this.a);
				}
				else
				{
					this.a.b(null);
				}
				this.a(this, null);
				base.Dispose();
				this.b();
				if (this.a != null)
				{
					this.a.d();
				}
				if (this.a != null)
				{
					this.a.i(this.a);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00061CB8 File Offset: 0x0005FEB8
		internal UIPanelBase e()
		{
			return this.a;
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x00061CC0 File Offset: 0x0005FEC0
		private void e(object A_1, EventArgs A_2)
		{
			switch (this.a)
			{
			case AutoHideStripDock.Left:
				base.Width = this.a.Width + 1;
				return;
			case AutoHideStripDock.Top:
				base.Height = this.a.Height + 1;
				return;
			case AutoHideStripDock.Bottom:
			{
				Rectangle bounds = base.Bounds;
				bounds.Y = bounds.Bottom - (this.a.Height + 1);
				bounds.Height = this.a.Height + 1;
				base.Bounds = bounds;
				return;
			}
			case AutoHideStripDock.Right:
			{
				Rectangle bounds = base.Bounds;
				bounds.X = bounds.Right - (this.a.Width + 1);
				bounds.Width = this.a.Width + 1;
				base.Bounds = bounds;
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00061D90 File Offset: 0x0005FF90
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			this.b();
			base.Dispose(disposing);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00061DB5 File Offset: 0x0005FFB5
		private void f()
		{
			base.ClientSize = new Size(272, 248);
			base.Name = global::a.a("ᒪᓞᓝᓘᒱᓒᓍᓎᒬᓘᓗᓝᓊᓒᓗᓎᓛ");
		}

		// Token: 0x040005E1 RID: 1505
		private Container a;

		// Token: 0x040005E2 RID: 1506
		private Timer a;

		// Token: 0x040005E3 RID: 1507
		private Timer b;

		// Token: 0x040005E4 RID: 1508
		private UIPanelBase a;

		// Token: 0x040005E5 RID: 1509
		private UIPanelManager a;

		// Token: 0x040005E6 RID: 1510
		private AutoHideStripDock a;

		// Token: 0x040005E7 RID: 1511
		private Rectangle a;

		// Token: 0x040005E8 RID: 1512
		private UIAutoHideStrip a;

		// Token: 0x040005E9 RID: 1513
		private Control a;

		// Token: 0x040005EA RID: 1514
		private DockStyle a;

		// Token: 0x040005EB RID: 1515
		private int a;

		// Token: 0x040005EC RID: 1516
		private bool a;
	}
}
