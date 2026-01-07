using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B4 RID: 436
	public class ServerPageNumberMessage : ServerMessage
	{
		// Token: 0x06000912 RID: 2322 RVA: 0x0001FE12 File Offset: 0x0001EE12
		public ServerPageNumberMessage()
		{
			this.m_Kind = ServerMessageKind.PageNumberMessage;
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0001FE24 File Offset: 0x0001EE24
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0001FE3C File Offset: 0x0001EE3C
		public int PageNumber
		{
			get
			{
				return this.m_PageNumber;
			}
			set
			{
				this.m_PageNumber = value;
			}
		}

		// Token: 0x04001078 RID: 4216
		private int m_PageNumber;
	}
}
