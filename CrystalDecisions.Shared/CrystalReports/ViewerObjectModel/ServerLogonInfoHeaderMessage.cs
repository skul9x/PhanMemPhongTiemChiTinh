using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B5 RID: 437
	public class ServerLogonInfoHeaderMessage : ServerMessage
	{
		// Token: 0x06000915 RID: 2325 RVA: 0x0001FE46 File Offset: 0x0001EE46
		public ServerLogonInfoHeaderMessage()
		{
			this.m_Kind = ServerMessageKind.LogonInfoRecordMessage;
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0001FE58 File Offset: 0x0001EE58
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0001FE70 File Offset: 0x0001EE70
		public int NumberOfLogons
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

		// Token: 0x04001079 RID: 4217
		private int m_NItems;
	}
}
