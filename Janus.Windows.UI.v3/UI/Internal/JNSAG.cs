using System;
using System.Security.Permissions;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000101 RID: 257
	internal class JNSAG
	{
		// Token: 0x06001A5D RID: 6749 RVA: 0x000AB0E5 File Offset: 0x000A92E5
		internal JNSAG()
		{
			this.a = IntPtr.Zero;
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x000AB0F8 File Offset: 0x000A92F8
		internal IntPtr a()
		{
			return this.a;
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x000AB100 File Offset: 0x000A9300
		internal void a(IntPtr A_1)
		{
			if (!this.a.Equals(A_1))
			{
				this.a = A_1;
				this.a = new JNSBI.k(this.a);
				this.b = JNSBI.a(this.a, -4, this.a);
			}
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x000AB158 File Offset: 0x000A9358
		internal void a()
		{
			if (this.a != IntPtr.Zero)
			{
				JNSBI.a(this.a, -4, this.b);
				this.a = IntPtr.Zero;
				this.b = IntPtr.Zero;
				this.a = null;
			}
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x000AB1A8 File Offset: 0x000A93A8
		private IntPtr a(IntPtr A_1, int A_2, IntPtr A_3, IntPtr A_4)
		{
			return this.WndProc(A_1, A_2, A_3, A_4);
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x000AB1C2 File Offset: 0x000A93C2
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected virtual IntPtr WndProc(IntPtr hWnd, int iMsg, IntPtr wParam, IntPtr lParam)
		{
			return JNSBI.a(this.b, hWnd, iMsg, wParam, lParam);
		}

		// Token: 0x04000B0C RID: 2828
		private IntPtr a;

		// Token: 0x04000B0D RID: 2829
		private JNSBI.k a;

		// Token: 0x04000B0E RID: 2830
		private IntPtr b;
	}
}
