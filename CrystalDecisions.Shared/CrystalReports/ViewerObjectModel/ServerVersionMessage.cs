using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B7 RID: 439
	public class ServerVersionMessage : ServerMessage
	{
		// Token: 0x0600091B RID: 2331 RVA: 0x0001FEAE File Offset: 0x0001EEAE
		public ServerVersionMessage()
		{
			this.m_Kind = ServerMessageKind.ServerVersionRecordMessage;
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x0001FEC0 File Offset: 0x0001EEC0
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0001FED8 File Offset: 0x0001EED8
		[CLSCompliant(false)]
		public uint ServerVersion
		{
			get
			{
				return this.m_ServerVersion;
			}
			set
			{
				this.m_ServerVersion = value;
			}
		}

		// Token: 0x0400107B RID: 4219
		private uint m_ServerVersion;
	}
}
