using System;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000AA RID: 170
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _CommandBarsEvents_SinkHelper : _CommandBarsEvents
	{
		// Token: 0x060005FF RID: 1535 RVA: 0x00002464 File Offset: 0x00001464
		public void OnUpdate()
		{
			if (this.m_OnUpdateDelegate != null)
			{
				this.m_OnUpdateDelegate();
				return;
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00002490 File Offset: 0x00001490
		internal _CommandBarsEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_OnUpdateDelegate = null;
		}

		// Token: 0x040004F0 RID: 1264
		public _CommandBarsEvents_OnUpdateEventHandler m_OnUpdateDelegate;

		// Token: 0x040004F1 RID: 1265
		public int m_dwCookie;
	}
}
