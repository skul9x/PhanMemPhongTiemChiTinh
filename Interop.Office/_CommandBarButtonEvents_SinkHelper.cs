using System;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000A8 RID: 168
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _CommandBarButtonEvents_SinkHelper : _CommandBarButtonEvents
	{
		// Token: 0x060005F7 RID: 1527 RVA: 0x00002050 File Offset: 0x00001050
		public void Click(CommandBarButton A_1, ref bool A_2)
		{
			if (this.m_ClickDelegate != null)
			{
				this.m_ClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00002084 File Offset: 0x00001084
		internal _CommandBarButtonEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ClickDelegate = null;
		}

		// Token: 0x040004EB RID: 1259
		public _CommandBarButtonEvents_ClickEventHandler m_ClickDelegate;

		// Token: 0x040004EC RID: 1260
		public int m_dwCookie;
	}
}
