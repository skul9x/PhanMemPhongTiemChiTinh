using System;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200004C RID: 76
	internal class JNSAT : IMessageFilter
	{
		// Token: 0x06000E2E RID: 3630 RVA: 0x00050B04 File Offset: 0x0004ED04
		internal JNSAT(UIPanelManager manager, UIPanelBase panel, Point offset)
		{
			this.a = manager;
			this.a = panel;
			this.a = offset;
			this.a = Rectangle.Empty;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00050B2C File Offset: 0x0004ED2C
		internal UIPanelManager a()
		{
			return this.a;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00050B34 File Offset: 0x0004ED34
		internal Point a()
		{
			return this.a;
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00050B3C File Offset: 0x0004ED3C
		internal void a(Point A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x00050B48 File Offset: 0x0004ED48
		internal virtual void StartDrag()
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
			this.ContinueDrag();
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x00050BA0 File Offset: 0x0004EDA0
		protected virtual void ContinueDrag()
		{
			PanelDropInfo panelDropInfo = this.a().a(this.a, Cursor.Position);
			if (panelDropInfo != null && panelDropInfo.b)
			{
				if (this.a != panelDropInfo.a || this.b != panelDropInfo.b)
				{
					JNSBD.a(this.a());
					this.a = panelDropInfo.a;
					this.b = panelDropInfo.b;
					JNSBD.a(this.a());
					return;
				}
			}
			else
			{
				this.a();
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00050C2C File Offset: 0x0004EE2C
		private Rectangle[] a()
		{
			if (!this.b.IsEmpty)
			{
				Rectangle rectangle = new Rectangle(this.b.X + 4, this.b.Y - 4, this.b.Width - 8, 8);
				return new Rectangle[]
				{
					this.a,
					this.b,
					rectangle
				};
			}
			return new Rectangle[]
			{
				this.a
			};
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00050CC9 File Offset: 0x0004EEC9
		private void a()
		{
			if (!this.a.IsEmpty)
			{
				JNSBD.a(this.a());
				this.a = Rectangle.Empty;
				this.b = Rectangle.Empty;
			}
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x00050CFC File Offset: 0x0004EEFC
		internal virtual void EndDrag(bool cancel)
		{
			if (!this.a.IsEmpty)
			{
				JNSBD.a(this.a());
				this.a = Rectangle.Empty;
				this.b = Rectangle.Empty;
			}
			if (!cancel)
			{
				Point position = Cursor.Position;
				PanelDropInfo panelDropInfo = this.a.a(this.a, position);
				if (panelDropInfo != null)
				{
					this.a.b(this.a, panelDropInfo);
				}
			}
			else
			{
				this.a.F();
			}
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
			for (Control control = this.a; control != null; control = JNSBD.b(control))
			{
				if (control.Capture)
				{
					JNSBD.a(control, false);
					return;
				}
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x00050DD4 File Offset: 0x0004EFD4
		bool IMessageFilter.PreFilterMessage(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 168)
			{
				if (msg <= 32)
				{
					if (msg == 11 || msg == 15)
					{
						this.a();
						return false;
					}
					if (msg != 32)
					{
						return false;
					}
				}
				else if (msg != 162 && msg != 165 && msg != 168)
				{
					return false;
				}
			}
			else if (msg <= 514)
			{
				if (msg != 172)
				{
					if (msg == 256)
					{
						if ((int)m.WParam == 27)
						{
							this.EndDrag(true);
						}
						else
						{
							this.ContinueDrag();
						}
						return true;
					}
					switch (msg)
					{
					case 512:
						this.ContinueDrag();
						return true;
					case 513:
						return false;
					case 514:
						this.EndDrag(false);
						return false;
					default:
						return false;
					}
				}
			}
			else if (msg != 517 && msg != 520 && msg != 524)
			{
				return false;
			}
			return true;
		}

		// Token: 0x04000507 RID: 1287
		private UIPanelManager a;

		// Token: 0x04000508 RID: 1288
		internal Rectangle a;

		// Token: 0x04000509 RID: 1289
		internal Rectangle b;

		// Token: 0x0400050A RID: 1290
		internal UIPanelBase a;

		// Token: 0x0400050B RID: 1291
		internal Point a;
	}
}
