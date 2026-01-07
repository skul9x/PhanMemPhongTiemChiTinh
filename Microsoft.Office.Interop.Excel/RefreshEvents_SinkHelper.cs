using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A1 RID: 929
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class RefreshEvents_SinkHelper : RefreshEvents
	{
		// Token: 0x06004865 RID: 18533 RVA: 0x000056B4 File Offset: 0x000046B4
		public void AfterRefresh(bool A_1)
		{
			if (this.m_AfterRefreshDelegate != null)
			{
				this.m_AfterRefreshDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004866 RID: 18534 RVA: 0x000056E4 File Offset: 0x000046E4
		public void BeforeRefresh(ref bool A_1)
		{
			if (this.m_BeforeRefreshDelegate != null)
			{
				this.m_BeforeRefreshDelegate(ref A_1);
				return;
			}
		}

		// Token: 0x06004867 RID: 18535 RVA: 0x00005714 File Offset: 0x00004714
		internal RefreshEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_AfterRefreshDelegate = null;
			this.m_BeforeRefreshDelegate = null;
		}

		// Token: 0x040008F0 RID: 2288
		public RefreshEvents_AfterRefreshEventHandler m_AfterRefreshDelegate;

		// Token: 0x040008F1 RID: 2289
		public RefreshEvents_BeforeRefreshEventHandler m_BeforeRefreshDelegate;

		// Token: 0x040008F2 RID: 2290
		public int m_dwCookie;
	}
}
