using System;
using System.Runtime.InteropServices;

namespace VBIDE
{
	// Token: 0x0200005B RID: 91
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _dispCommandBarControlEvents_SinkHelper : _dispCommandBarControlEvents
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00002050 File Offset: 0x00001050
		public void Click(object A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_ClickDelegate != null)
			{
				this.m_ClickDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00002088 File Offset: 0x00001088
		internal _dispCommandBarControlEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ClickDelegate = null;
		}

		// Token: 0x0400003D RID: 61
		public _dispCommandBarControlEvents_ClickEventHandler m_ClickDelegate;

		// Token: 0x0400003E RID: 62
		public int m_dwCookie;
	}
}
