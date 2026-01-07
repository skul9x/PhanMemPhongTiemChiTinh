using System;
using System.Security.Permissions;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000E6 RID: 230
	internal class JNSCI
	{
		// Token: 0x06000F78 RID: 3960 RVA: 0x000690C4 File Offset: 0x000672C4
		internal JNSCI()
		{
			this.a = IntPtr.Zero;
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x000690D7 File Offset: 0x000672D7
		internal IntPtr a()
		{
			return this.a;
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x000690E0 File Offset: 0x000672E0
		internal virtual void AssignHandle(IntPtr handle)
		{
			if (!this.a.Equals(handle))
			{
				this.a = handle;
				this.a = new JNSAU.q(this.a);
				this.b = JNSAU.a(this.a, -4, this.a);
			}
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00069138 File Offset: 0x00067338
		internal virtual void ReleaseHandle()
		{
			if (this.a != IntPtr.Zero)
			{
				JNSAU.a(this.a, -4, this.b);
				this.a = IntPtr.Zero;
				this.b = IntPtr.Zero;
				this.a = null;
			}
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00069188 File Offset: 0x00067388
		private IntPtr a(IntPtr A_1, int A_2, IntPtr A_3, IntPtr A_4)
		{
			return this.WndProc(A_1, A_2, A_3, A_4);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x000691A2 File Offset: 0x000673A2
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected virtual IntPtr WndProc(IntPtr hWnd, int iMsg, IntPtr wParam, IntPtr lParam)
		{
			if (this.b != IntPtr.Zero)
			{
				return JNSAU.a(this.b, hWnd, iMsg, wParam, lParam);
			}
			return IntPtr.Zero;
		}

		// Token: 0x04000821 RID: 2081
		private IntPtr a;

		// Token: 0x04000822 RID: 2082
		private JNSAU.q a;

		// Token: 0x04000823 RID: 2083
		internal IntPtr b;
	}
}
