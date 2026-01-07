using System;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200022C RID: 556
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ServerSink_SinkHelper : ServerSink
	{
		// Token: 0x060032E0 RID: 13024 RVA: 0x000045B0 File Offset: 0x000035B0
		public bool QueryTimeout(string A_1)
		{
			return this.m_QueryTimeoutDelegate != null && this.m_QueryTimeoutDelegate(A_1);
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x000045E0 File Offset: 0x000035E0
		public void ServerMessage(int A_1, int A_2, int A_3, string A_4)
		{
			if (this.m_ServerMessageDelegate != null)
			{
				this.m_ServerMessageDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x0000461C File Offset: 0x0000361C
		public bool ConnectionBroken(string A_1)
		{
			return this.m_ConnectionBrokenDelegate != null && this.m_ConnectionBrokenDelegate(A_1);
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x0000464C File Offset: 0x0000364C
		public void RemoteLoginFailed(int A_1, int A_2, int A_3, string A_4)
		{
			if (this.m_RemoteLoginFailedDelegate != null)
			{
				this.m_RemoteLoginFailedDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x00004688 File Offset: 0x00003688
		public void CommandSent(string A_1)
		{
			if (this.m_CommandSentDelegate != null)
			{
				this.m_CommandSentDelegate(A_1);
				return;
			}
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x000046B8 File Offset: 0x000036B8
		internal ServerSink_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_QueryTimeoutDelegate = null;
			this.m_ServerMessageDelegate = null;
			this.m_ConnectionBrokenDelegate = null;
			this.m_RemoteLoginFailedDelegate = null;
			this.m_CommandSentDelegate = null;
		}

		// Token: 0x04000593 RID: 1427
		public ServerSink_QueryTimeoutEventHandler m_QueryTimeoutDelegate;

		// Token: 0x04000594 RID: 1428
		public ServerSink_ServerMessageEventHandler m_ServerMessageDelegate;

		// Token: 0x04000595 RID: 1429
		public ServerSink_ConnectionBrokenEventHandler m_ConnectionBrokenDelegate;

		// Token: 0x04000596 RID: 1430
		public ServerSink_RemoteLoginFailedEventHandler m_RemoteLoginFailedDelegate;

		// Token: 0x04000597 RID: 1431
		public ServerSink_CommandSentEventHandler m_CommandSentDelegate;

		// Token: 0x04000598 RID: 1432
		public int m_dwCookie;
	}
}
