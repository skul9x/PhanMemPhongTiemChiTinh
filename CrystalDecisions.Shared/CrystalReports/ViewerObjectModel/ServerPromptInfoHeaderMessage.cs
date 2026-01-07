using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B6 RID: 438
	public class ServerPromptInfoHeaderMessage : ServerMessage
	{
		// Token: 0x06000918 RID: 2328 RVA: 0x0001FE7A File Offset: 0x0001EE7A
		public ServerPromptInfoHeaderMessage()
		{
			this.m_Kind = ServerMessageKind.PromptInfoRecordMessage;
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0001FE8C File Offset: 0x0001EE8C
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0001FEA4 File Offset: 0x0001EEA4
		public int NumberOfPrompts
		{
			get
			{
				return this.m_NItems;
			}
			set
			{
				this.m_NItems = value;
			}
		}

		// Token: 0x0400107A RID: 4218
		private int m_NItems;
	}
}
