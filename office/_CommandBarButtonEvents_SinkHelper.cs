using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FE RID: 254
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _CommandBarButtonEvents_SinkHelper : _CommandBarButtonEvents
	{
		// Token: 0x06000897 RID: 2199 RVA: 0x00002050 File Offset: 0x00001050
		public void Click(CommandBarButton A_1, ref bool A_2)
		{
			if (this.m_ClickDelegate != null)
			{
				this.m_ClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00002084 File Offset: 0x00001084
		internal _CommandBarButtonEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ClickDelegate = null;
		}

		// Token: 0x04000616 RID: 1558
		public _CommandBarButtonEvents_ClickEventHandler m_ClickDelegate;

		// Token: 0x04000617 RID: 1559
		public int m_dwCookie;
	}
}
