using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000004 RID: 4
	public class DrillDownDocument : ReportDocumentBase
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00003DB6 File Offset: 0x00002DB6
		public DrillDownDocument(TotallerNodeID groupInfo)
		{
			this.groupInfo = groupInfo;
			this.Name = groupInfo.GroupName;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003DDC File Offset: 0x00002DDC
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00003DF4 File Offset: 0x00002DF4
		public TotallerNodeID GroupInfo
		{
			get
			{
				return this.groupInfo;
			}
			set
			{
				this.groupInfo = value;
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003E00 File Offset: 0x00002E00
		public override bool IsDrilldownDocument()
		{
			return true;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003E14 File Offset: 0x00002E14
		public bool MatchGroup(TotallerNodeID groupInfo)
		{
			return this.groupInfo.matchID(groupInfo);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003E34 File Offset: 0x00002E34
		public override bool GetRequestContext(ReportPageRequestContext context)
		{
			context.ViewContext = this.groupInfo;
			ViewerDocument reportDocument = base.GetReportDocument();
			return reportDocument.GetRequestContext(context);
		}

		// Token: 0x0400001A RID: 26
		protected TotallerNodeID groupInfo = null;
	}
}
