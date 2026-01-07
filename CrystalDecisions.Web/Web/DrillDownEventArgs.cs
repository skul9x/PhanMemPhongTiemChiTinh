using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000038 RID: 56
	public class DrillDownEventArgs : ViewerEventArgs
	{
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00018330 File Offset: 0x00017330
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00018348 File Offset: 0x00017348
		public string ObjectName
		{
			get
			{
				return this.m_sObjectName;
			}
			set
			{
				this.m_sObjectName = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00018354 File Offset: 0x00017354
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x0001836C File Offset: 0x0001736C
		public string DataContext
		{
			get
			{
				return this.m_sDataContext;
			}
			set
			{
				this.m_sDataContext = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00018378 File Offset: 0x00017378
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00018390 File Offset: 0x00017390
		public ReportPartIDs DrillDownParts
		{
			get
			{
				return this.m_DrillDownNodes;
			}
			set
			{
				this.m_DrillDownNodes = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0001839C File Offset: 0x0001739C
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x000183B4 File Offset: 0x000173B4
		public string GroupName
		{
			get
			{
				return this.m_sGroupName;
			}
			set
			{
				this.m_sGroupName = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x000183C0 File Offset: 0x000173C0
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x000183D8 File Offset: 0x000173D8
		public string GroupPath
		{
			get
			{
				return this.m_sGroupPath;
			}
			set
			{
				this.m_sGroupPath = value;
			}
		}

		// Token: 0x04000251 RID: 593
		private string m_sObjectName = string.Empty;

		// Token: 0x04000252 RID: 594
		private string m_sDataContext = string.Empty;

		// Token: 0x04000253 RID: 595
		private ReportPartIDs m_DrillDownNodes = null;

		// Token: 0x04000254 RID: 596
		private string m_sGroupName;

		// Token: 0x04000255 RID: 597
		private string m_sGroupPath;
	}
}
