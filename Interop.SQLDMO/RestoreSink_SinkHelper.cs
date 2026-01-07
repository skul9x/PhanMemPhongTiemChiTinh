using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200022A RID: 554
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class RestoreSink_SinkHelper : RestoreSink
	{
		// Token: 0x060032D2 RID: 13010 RVA: 0x00003DD8 File Offset: 0x00002DD8
		public void PercentComplete(string A_1, int A_2)
		{
			if (this.m_PercentCompleteDelegate != null)
			{
				this.m_PercentCompleteDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060032D3 RID: 13011 RVA: 0x00003E0C File Offset: 0x00002E0C
		public void NextMedia(string A_1)
		{
			if (this.m_NextMediaDelegate != null)
			{
				this.m_NextMediaDelegate(A_1);
				return;
			}
		}

		// Token: 0x060032D4 RID: 13012 RVA: 0x00003E3C File Offset: 0x00002E3C
		public void Complete(string A_1)
		{
			if (this.m_CompleteDelegate != null)
			{
				this.m_CompleteDelegate(A_1);
				return;
			}
		}

		// Token: 0x060032D5 RID: 13013 RVA: 0x00003E6C File Offset: 0x00002E6C
		internal RestoreSink_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_PercentCompleteDelegate = null;
			this.m_NextMediaDelegate = null;
			this.m_CompleteDelegate = null;
		}

		// Token: 0x0400058C RID: 1420
		public RestoreSink_PercentCompleteEventHandler m_PercentCompleteDelegate;

		// Token: 0x0400058D RID: 1421
		public RestoreSink_NextMediaEventHandler m_NextMediaDelegate;

		// Token: 0x0400058E RID: 1422
		public RestoreSink_CompleteEventHandler m_CompleteDelegate;

		// Token: 0x0400058F RID: 1423
		public int m_dwCookie;
	}
}
