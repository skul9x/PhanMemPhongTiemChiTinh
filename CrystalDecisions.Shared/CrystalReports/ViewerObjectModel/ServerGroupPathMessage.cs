using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B3 RID: 435
	public class ServerGroupPathMessage : ServerMessage
	{
		// Token: 0x0600090B RID: 2315 RVA: 0x0001FD7E File Offset: 0x0001ED7E
		public ServerGroupPathMessage()
		{
			this.m_Kind = ServerMessageKind.GroupPathMessage;
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0001FDA8 File Offset: 0x0001EDA8
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x0001FDC0 File Offset: 0x0001EDC0
		public string GroupName
		{
			get
			{
				return this.m_GroupName;
			}
			set
			{
				this.m_GroupName = value;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0001FDCC File Offset: 0x0001EDCC
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x0001FDE4 File Offset: 0x0001EDE4
		public int[] GroupPath
		{
			get
			{
				return this.m_GroupPath;
			}
			set
			{
				this.m_GroupPath = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0001FDF0 File Offset: 0x0001EDF0
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0001FE08 File Offset: 0x0001EE08
		public int GroupLevel
		{
			get
			{
				return this.m_GroupLevel;
			}
			set
			{
				this.m_GroupLevel = value;
			}
		}

		// Token: 0x04001075 RID: 4213
		private string m_GroupName = null;

		// Token: 0x04001076 RID: 4214
		private int[] m_GroupPath = null;

		// Token: 0x04001077 RID: 4215
		private int m_GroupLevel = 0;
	}
}
