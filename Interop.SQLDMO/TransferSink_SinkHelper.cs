using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000222 RID: 546
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class TransferSink_SinkHelper : TransferSink
	{
		// Token: 0x0600329D RID: 12957 RVA: 0x00002050 File Offset: 0x00001050
		public void StatusMessage(string A_1)
		{
			if (this.m_StatusMessageDelegate != null)
			{
				this.m_StatusMessageDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x00002080 File Offset: 0x00001080
		public void PercentCompleteAtStep(string A_1, int A_2)
		{
			if (this.m_PercentCompleteAtStepDelegate != null)
			{
				this.m_PercentCompleteAtStepDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x000020B4 File Offset: 0x000010B4
		public void ScriptTransferPercentComplete(string A_1, int A_2)
		{
			if (this.m_ScriptTransferPercentCompleteDelegate != null)
			{
				this.m_ScriptTransferPercentCompleteDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x000020E8 File Offset: 0x000010E8
		public void TransferPercentComplete(string A_1, int A_2)
		{
			if (this.m_TransferPercentCompleteDelegate != null)
			{
				this.m_TransferPercentCompleteDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060032A1 RID: 12961 RVA: 0x0000211C File Offset: 0x0000111C
		internal TransferSink_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_StatusMessageDelegate = null;
			this.m_PercentCompleteAtStepDelegate = null;
			this.m_ScriptTransferPercentCompleteDelegate = null;
			this.m_TransferPercentCompleteDelegate = null;
		}

		// Token: 0x04000571 RID: 1393
		public TransferSink_StatusMessageEventHandler m_StatusMessageDelegate;

		// Token: 0x04000572 RID: 1394
		public TransferSink_PercentCompleteAtStepEventHandler m_PercentCompleteAtStepDelegate;

		// Token: 0x04000573 RID: 1395
		public TransferSink_ScriptTransferPercentCompleteEventHandler m_ScriptTransferPercentCompleteDelegate;

		// Token: 0x04000574 RID: 1396
		public TransferSink_TransferPercentCompleteEventHandler m_TransferPercentCompleteDelegate;

		// Token: 0x04000575 RID: 1397
		public int m_dwCookie;
	}
}
