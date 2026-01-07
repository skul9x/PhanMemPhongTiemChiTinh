using System;
using System.Collections;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200002A RID: 42
	internal class JNSI : NativeWindow
	{
		// Token: 0x060005FE RID: 1534 RVA: 0x0002481C File Offset: 0x00022A1C
		internal static void a(MdiClient A_0)
		{
			if (JNSI.a == null)
			{
				JNSI.a = new ArrayList();
			}
			foreach (object obj in JNSI.a)
			{
				JNSI jnsi = (JNSI)obj;
				if (jnsi.a == A_0)
				{
					return;
				}
			}
			JNSI value = new JNSI(A_0, true, false);
			JNSI.a.Add(value);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x000248A0 File Offset: 0x00022AA0
		internal static void b(MdiClient A_0)
		{
			if (JNSI.a == null || A_0 == null)
			{
				return;
			}
			JNSI jnsi = null;
			foreach (object obj in JNSI.a)
			{
				JNSI jnsi2 = (JNSI)obj;
				if (jnsi2.a == A_0)
				{
					jnsi = jnsi2;
					break;
				}
			}
			if (jnsi != null)
			{
				jnsi.a();
				JNSI.a.Remove(jnsi);
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00024920 File Offset: 0x00022B20
		private JNSI(MdiClient ctl, bool menu, bool tabs)
		{
			this.a = ctl;
			if (ctl.Visible)
			{
				base.AssignHandle(ctl.Handle);
			}
			ctl.VisibleChanged += this.a;
			ctl.HandleDestroyed += this.b;
			ctl.HandleCreated += this.c;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00024984 File Offset: 0x00022B84
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null && this.a.Visible && !this.a)
			{
				base.AssignHandle(this.a.Handle);
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000249B4 File Offset: 0x00022BB4
		private void b(object A_1, EventArgs A_2)
		{
			this.ReleaseHandle();
			this.a = false;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000249C3 File Offset: 0x00022BC3
		private void c(object A_1, EventArgs A_2)
		{
			base.AssignHandle(this.a.Handle);
			this.a = true;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000249E0 File Offset: 0x00022BE0
		internal void a()
		{
			this.ReleaseHandle();
			this.a.VisibleChanged -= this.a;
			this.a.HandleCreated -= this.c;
			this.a.HandleDestroyed -= this.b;
			this.a = null;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00024A3F File Offset: 0x00022C3F
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 560 || m.Msg == 564)
			{
				m.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x04000413 RID: 1043
		private static ArrayList a;

		// Token: 0x04000414 RID: 1044
		private MdiClient a;

		// Token: 0x04000415 RID: 1045
		private bool a;
	}
}
