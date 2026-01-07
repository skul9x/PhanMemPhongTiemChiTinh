using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000226 RID: 550
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class ReplicationSink_SinkHelper : ReplicationSink
	{
		// Token: 0x060032BC RID: 12988 RVA: 0x000031E0 File Offset: 0x000021E0
		public void StatusMessage(string A_1)
		{
			if (this.m_StatusMessageDelegate != null)
			{
				this.m_StatusMessageDelegate(A_1);
				return;
			}
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x00003210 File Offset: 0x00002210
		public void PercentComplete(string A_1, int A_2)
		{
			if (this.m_PercentCompleteDelegate != null)
			{
				this.m_PercentCompleteDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x00003244 File Offset: 0x00002244
		internal ReplicationSink_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_StatusMessageDelegate = null;
			this.m_PercentCompleteDelegate = null;
		}

		// Token: 0x04000580 RID: 1408
		public ReplicationSink_StatusMessageEventHandler m_StatusMessageDelegate;

		// Token: 0x04000581 RID: 1409
		public ReplicationSink_PercentCompleteEventHandler m_PercentCompleteDelegate;

		// Token: 0x04000582 RID: 1410
		public int m_dwCookie;
	}
}
