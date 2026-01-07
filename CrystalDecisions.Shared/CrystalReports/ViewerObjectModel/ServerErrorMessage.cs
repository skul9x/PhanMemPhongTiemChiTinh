using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B2 RID: 434
	public class ServerErrorMessage : ServerMessage
	{
		// Token: 0x06000906 RID: 2310 RVA: 0x0001FD24 File Offset: 0x0001ED24
		public ServerErrorMessage()
		{
			this.m_Kind = ServerMessageKind.ErrorMessage;
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x0001FD38 File Offset: 0x0001ED38
		// (set) Token: 0x06000908 RID: 2312 RVA: 0x0001FD50 File Offset: 0x0001ED50
		public int ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
			set
			{
				this.m_ErrorCode = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0001FD5C File Offset: 0x0001ED5C
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0001FD74 File Offset: 0x0001ED74
		public string ErrorMsg
		{
			get
			{
				return this.m_ErrorMsg;
			}
			set
			{
				this.m_ErrorMsg = value;
			}
		}

		// Token: 0x04001073 RID: 4211
		private int m_ErrorCode;

		// Token: 0x04001074 RID: 4212
		private string m_ErrorMsg;
	}
}
