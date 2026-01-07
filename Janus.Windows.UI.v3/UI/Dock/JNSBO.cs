using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000067 RID: 103
	internal class JNSBO : JNSAT
	{
		// Token: 0x0600101D RID: 4125 RVA: 0x00061DDC File Offset: 0x0005FFDC
		internal JNSBO(UIPanelManager manager, UIPanelBase panel, Point offset) : base(manager, panel, offset)
		{
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00061DE8 File Offset: 0x0005FFE8
		internal override void StartDrag()
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode));
			permissionSet.AddPermission(new UIPermission(UIPermissionWindow.AllWindows));
			permissionSet.Assert();
			try
			{
				Application.AddMessageFilter(this);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			this.a(true);
			this.d();
			this.ContinueDrag();
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00061E50 File Offset: 0x00060050
		private new bool a(PanelDropInfo A_1)
		{
			A_1 = base.a().d(this.a, A_1);
			if (!A_1.b)
			{
				return false;
			}
			Rectangle bounds = A_1.a;
			GraphicsPath graphicsPath = null;
			if (A_1.a)
			{
				if (A_1.a == PanelGroupStyle.Tab)
				{
					bounds.Height += A_1.b.Height;
					graphicsPath = new GraphicsPath();
					graphicsPath.AddRectangle(new Rectangle(Point.Empty, A_1.a.Size));
					graphicsPath.AddRectangle(new Rectangle(A_1.b.X - A_1.a.X, A_1.b.Y - A_1.a.Y, A_1.b.Width, A_1.b.Height));
					graphicsPath.CloseAllFigures();
				}
			}
			else if (A_1.a is UIPanelGroup)
			{
				UIPanelGroup uipanelGroup = A_1.a as UIPanelGroup;
				if (uipanelGroup.k())
				{
					bool flag = true;
					if (this.a is UIPanelGroup && !((UIPanelGroup)this.a).StaticGroup)
					{
						flag = false;
					}
					if (flag)
					{
						uipanelGroup.Panels.Insert(A_1.a, this.a);
						base.a().RemoveRedundantGroups();
						if (this.f != null)
						{
							this.f.Dispose();
							this.f = null;
						}
						return true;
					}
				}
			}
			if (this.f == null)
			{
				this.f = new JNSBZ(base.a(), DropTargetType.Preview);
			}
			this.f.a(graphicsPath);
			this.f.Bounds = bounds;
			this.f.c();
			return true;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00061FF4 File Offset: 0x000601F4
		private new void a()
		{
			PanelDockState dockState = this.a.DockState;
			int width = this.a.Width;
			PanelDropInfo panelDropInfo = base.a().d(this.a, Cursor.Position);
			panelDropInfo = base.a().d(this.a, panelDropInfo);
			if (!panelDropInfo.b)
			{
				return;
			}
			this.a.a(null, panelDropInfo.a, panelDropInfo.a);
			if (width != this.a.Width)
			{
				int x = (int)((float)base.a().X / (float)width * (float)this.a.Width);
				base.a(new Point(x, base.a().Y));
			}
			this.a.FloatingLocation = panelDropInfo.a.Location;
			this.a.FloatingSize = panelDropInfo.a.Size;
			if (this.a.FloatingWindow != null)
			{
				this.a.FloatingWindow.Update();
			}
			if (dockState != PanelDockState.Floating)
			{
				this.a(true);
			}
			base.a().RemoveRedundantGroups();
			base.a().H();
			base.a().I();
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x00062124 File Offset: 0x00060324
		private new void b()
		{
			if (this.a != null)
			{
				this.a.Hide();
			}
			if (this.b != null)
			{
				this.b.Hide();
			}
			if (this.d != null)
			{
				this.d.Hide();
			}
			if (this.c != null)
			{
				this.c.Hide();
			}
			if (this.e != null)
			{
				this.e.Hide();
			}
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x00062190 File Offset: 0x00060390
		private void c()
		{
			if (this.a != null)
			{
				this.a.c();
			}
			if (this.b != null)
			{
				this.b.c();
			}
			if (this.d != null)
			{
				this.d.c();
			}
			if (this.c != null)
			{
				this.c.c();
			}
			if (this.e != null)
			{
				if (this.a != null && this.a is UIPanelGroup)
				{
					UIPanelGroup uipanelGroup = this.a as UIPanelGroup;
					if (uipanelGroup != null && !uipanelGroup.k())
					{
						return;
					}
				}
				this.e.c();
			}
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x00062229 File Offset: 0x00060429
		private new void a(PanelDropInfo A_1)
		{
			this.b();
			this.a(A_1);
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0006223C File Offset: 0x0006043C
		protected override void ContinueDrag()
		{
			Point position = Cursor.Position;
			PanelDropInfo panelDropInfo = base.a().b(this.a, position);
			if (panelDropInfo.a || (panelDropInfo.a != PanelGroupStyle.HorizontalTiles && panelDropInfo.a != PanelGroupStyle.VerticalTiles))
			{
				panelDropInfo = base.a().d(this.a, panelDropInfo);
				if (panelDropInfo.b)
				{
					this.a(panelDropInfo);
				}
				return;
			}
			this.c();
			if (this.a.Bounds.Contains(position))
			{
				PanelDropInfo a_ = this.a.b(this.a, position);
				if (this.a(a_))
				{
					return;
				}
			}
			else if (this.b.Bounds.Contains(position))
			{
				PanelDropInfo a_2 = this.b.b(this.a, position);
				if (this.a(a_2))
				{
					return;
				}
			}
			else if (this.c.Bounds.Contains(position))
			{
				PanelDropInfo a_3 = this.c.b(this.a, position);
				if (this.a(a_3))
				{
					return;
				}
			}
			else if (this.d.Bounds.Contains(position))
			{
				PanelDropInfo a_4 = this.d.b(this.a, position);
				if (this.a(a_4))
				{
					return;
				}
			}
			if (this.e != null)
			{
				PanelDropInfo panelDropInfo2 = this.e.b(this.a, position);
				if (panelDropInfo2 != null && this.a(panelDropInfo2))
				{
					return;
				}
			}
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			this.a();
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x000623C8 File Offset: 0x000605C8
		internal override void EndDrag(bool cancel)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.RemoveMessageFilter(this);
			}
			catch
			{
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (cancel)
			{
				base.a().F();
			}
			else
			{
				Point position = Cursor.Position;
				PanelDropInfo panelDropInfo = base.a().b(this.a, position);
				if (!panelDropInfo.a && (panelDropInfo.a == PanelGroupStyle.HorizontalTiles || panelDropInfo.a == PanelGroupStyle.VerticalTiles))
				{
					if (this.a.Bounds.Contains(position))
					{
						panelDropInfo = this.a.b(this.a, position);
					}
					else if (this.b.Bounds.Contains(position))
					{
						panelDropInfo = this.b.b(this.a, position);
					}
					else if (this.c.Bounds.Contains(position))
					{
						panelDropInfo = this.c.b(this.a, position);
					}
					else if (this.d.Bounds.Contains(position))
					{
						panelDropInfo = this.d.b(this.a, position);
					}
					else if (this.e != null && this.e.Bounds.Contains(position))
					{
						panelDropInfo = this.e.b(this.a, position);
					}
					else
					{
						panelDropInfo = base.a().d(this.a, position);
					}
				}
				if (panelDropInfo != null)
				{
					panelDropInfo = base.a().d(this.a, panelDropInfo);
					base.a().b(this.a, panelDropInfo);
				}
				this.a.Activate();
			}
			this.f();
			for (Control control = this.a; control != null; control = JNSBD.b(control))
			{
				if (control.Capture)
				{
					JNSBD.a(control, false);
					return;
				}
			}
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x000625B8 File Offset: 0x000607B8
		private new void a(bool A_1)
		{
			if (this.a() == null && !base.a().t())
			{
				A_1 = false;
			}
			if (this.e == null)
			{
				this.e = new JNSBZ(base.a(), DropTargetType.All, A_1);
			}
			else
			{
				this.e.a(A_1);
			}
			Rectangle rectangle;
			if (this.a != null)
			{
				if (this.a is UIPanelGroup)
				{
					UIPanelGroup uipanelGroup = this.a as UIPanelGroup;
					if (uipanelGroup.SelectedPanel != null)
					{
						rectangle = uipanelGroup.SelectedPanel.DisplayRectangle;
						rectangle.Location = uipanelGroup.SelectedPanel.PointToScreen(rectangle.Location);
					}
					else
					{
						rectangle = uipanelGroup.DisplayRectangle;
						rectangle.Location = this.a.PointToScreen(rectangle.Location);
					}
				}
				else
				{
					rectangle = this.a.DisplayRectangle;
					rectangle.Location = this.a.PointToScreen(rectangle.Location);
				}
			}
			else
			{
				rectangle = base.a().C();
				rectangle.Location = base.a().ContainerControl.PointToScreen(rectangle.Location);
			}
			int x = rectangle.X + (rectangle.Width - 88) / 2;
			int y = rectangle.Y + (rectangle.Height - 88) / 2;
			this.e.Bounds = new Rectangle(x, y, 88, 88);
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x0006270C File Offset: 0x0006090C
		private void d()
		{
			this.a = new JNSBZ(base.a(), DropTargetType.Top);
			this.b = new JNSBZ(base.a(), DropTargetType.Left);
			this.c = new JNSBZ(base.a(), DropTargetType.Bottom);
			this.d = new JNSBZ(base.a(), DropTargetType.Right);
			Rectangle rectangle = base.a().B();
			rectangle.Location = base.a().ContainerControl.PointToScreen(rectangle.Location);
			int x = rectangle.X + (rectangle.Width - 30) / 2;
			int y = rectangle.Y + (rectangle.Height - 30) / 2;
			Rectangle bounds = new Rectangle(x, rectangle.Y + 15, 30, 33);
			Rectangle bounds2 = new Rectangle(rectangle.X + 15, y, 33, 30);
			Rectangle bounds3 = new Rectangle(rectangle.Right - 48, y, 33, 30);
			Rectangle bounds4 = new Rectangle(x, rectangle.Bottom - 48, 30, 33);
			this.a.Bounds = bounds;
			this.b.Bounds = bounds2;
			this.d.Bounds = bounds3;
			this.c.Bounds = bounds4;
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x00062840 File Offset: 0x00060A40
		private void e()
		{
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0006285C File Offset: 0x00060A5C
		internal void f()
		{
			this.a.Dispose();
			this.b.Dispose();
			this.c.Dispose();
			this.d.Dispose();
			if (this.e != null)
			{
				this.e.Dispose();
			}
			if (this.f != null)
			{
				this.f.Dispose();
			}
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x000628BB File Offset: 0x00060ABB
		internal new UIPanelBase a()
		{
			return this.a;
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x000628C4 File Offset: 0x00060AC4
		internal new void a(UIPanelBase A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a() is UIPanelGroup)
				{
					UIPanelGroup uipanelGroup = this.a as UIPanelGroup;
					if (!uipanelGroup.k())
					{
						this.e();
						return;
					}
					this.a(!uipanelGroup.StaticGroup);
					return;
				}
				else
				{
					this.a(true);
				}
			}
		}

		// Token: 0x040005ED RID: 1517
		private new JNSBZ a;

		// Token: 0x040005EE RID: 1518
		private new JNSBZ b;

		// Token: 0x040005EF RID: 1519
		private JNSBZ c;

		// Token: 0x040005F0 RID: 1520
		private JNSBZ d;

		// Token: 0x040005F1 RID: 1521
		private JNSBZ e;

		// Token: 0x040005F2 RID: 1522
		private JNSBZ f;

		// Token: 0x040005F3 RID: 1523
		private new UIPanelBase a;
	}
}
