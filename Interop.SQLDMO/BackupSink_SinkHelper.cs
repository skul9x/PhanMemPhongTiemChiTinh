using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000224 RID: 548
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class BackupSink_SinkHelper : BackupSink
	{
		// Token: 0x060032AE RID: 12974 RVA: 0x00002A08 File Offset: 0x00001A08
		public void PercentComplete(string A_1, int A_2)
		{
			if (this.m_PercentCompleteDelegate != null)
			{
				this.m_PercentCompleteDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x00002A3C File Offset: 0x00001A3C
		public void NextMedia(string A_1)
		{
			if (this.m_NextMediaDelegate != null)
			{
				this.m_NextMediaDelegate(A_1);
				return;
			}
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x00002A6C File Offset: 0x00001A6C
		public void Complete(string A_1)
		{
			if (this.m_CompleteDelegate != null)
			{
				this.m_CompleteDelegate(A_1);
				return;
			}
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x00002A9C File Offset: 0x00001A9C
		internal BackupSink_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_PercentCompleteDelegate = null;
			this.m_NextMediaDelegate = null;
			this.m_CompleteDelegate = null;
		}

		// Token: 0x04000579 RID: 1401
		public BackupSink_PercentCompleteEventHandler m_PercentCompleteDelegate;

		// Token: 0x0400057A RID: 1402
		public BackupSink_NextMediaEventHandler m_NextMediaDelegate;

		// Token: 0x0400057B RID: 1403
		public BackupSink_CompleteEventHandler m_CompleteDelegate;

		// Token: 0x0400057C RID: 1404
		public int m_dwCookie;
	}
}
