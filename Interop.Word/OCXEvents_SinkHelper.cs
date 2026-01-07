using System;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001E1 RID: 481
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class OCXEvents_SinkHelper : OCXEvents
	{
		// Token: 0x060015F4 RID: 5620 RVA: 0x000039EC File Offset: 0x000029EC
		public void LostFocus()
		{
			if (this.m_LostFocusDelegate != null)
			{
				this.m_LostFocusDelegate();
				return;
			}
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x00003A18 File Offset: 0x00002A18
		public void GotFocus()
		{
			if (this.m_GotFocusDelegate != null)
			{
				this.m_GotFocusDelegate();
				return;
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00003A44 File Offset: 0x00002A44
		internal OCXEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_LostFocusDelegate = null;
			this.m_GotFocusDelegate = null;
		}

		// Token: 0x04000A6C RID: 2668
		public OCXEvents_LostFocusEventHandler m_LostFocusDelegate;

		// Token: 0x04000A6D RID: 2669
		public OCXEvents_GotFocusEventHandler m_GotFocusDelegate;

		// Token: 0x04000A6E RID: 2670
		public int m_dwCookie;
	}
}
