using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A5 RID: 933
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class OLEObjectEvents_SinkHelper : OLEObjectEvents
	{
		// Token: 0x060048D2 RID: 18642 RVA: 0x000096D0 File Offset: 0x000086D0
		public void LostFocus()
		{
			if (this.m_LostFocusDelegate != null)
			{
				this.m_LostFocusDelegate();
				return;
			}
		}

		// Token: 0x060048D3 RID: 18643 RVA: 0x000096FC File Offset: 0x000086FC
		public void GotFocus()
		{
			if (this.m_GotFocusDelegate != null)
			{
				this.m_GotFocusDelegate();
				return;
			}
		}

		// Token: 0x060048D4 RID: 18644 RVA: 0x00009728 File Offset: 0x00008728
		internal OLEObjectEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_LostFocusDelegate = null;
			this.m_GotFocusDelegate = null;
		}

		// Token: 0x04000919 RID: 2329
		public OLEObjectEvents_LostFocusEventHandler m_LostFocusDelegate;

		// Token: 0x0400091A RID: 2330
		public OLEObjectEvents_GotFocusEventHandler m_GotFocusDelegate;

		// Token: 0x0400091B RID: 2331
		public int m_dwCookie;
	}
}
