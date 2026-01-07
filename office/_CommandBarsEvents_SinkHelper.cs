using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000100 RID: 256
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _CommandBarsEvents_SinkHelper : _CommandBarsEvents
	{
		// Token: 0x0600089F RID: 2207 RVA: 0x00002464 File Offset: 0x00001464
		public void OnUpdate()
		{
			if (this.m_OnUpdateDelegate != null)
			{
				this.m_OnUpdateDelegate();
				return;
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00002490 File Offset: 0x00001490
		internal _CommandBarsEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_OnUpdateDelegate = null;
		}

		// Token: 0x0400061B RID: 1563
		public _CommandBarsEvents_OnUpdateEventHandler m_OnUpdateDelegate;

		// Token: 0x0400061C RID: 1564
		public int m_dwCookie;
	}
}
