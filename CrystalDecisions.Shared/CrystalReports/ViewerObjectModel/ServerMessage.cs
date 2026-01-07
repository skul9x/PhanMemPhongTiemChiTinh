using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B1 RID: 433
	public class ServerMessage
	{
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x0001FD0C File Offset: 0x0001ED0C
		public ServerMessageKind Kind
		{
			get
			{
				return this.m_Kind;
			}
		}

		// Token: 0x04001072 RID: 4210
		protected ServerMessageKind m_Kind = (ServerMessageKind)0;
	}
}
