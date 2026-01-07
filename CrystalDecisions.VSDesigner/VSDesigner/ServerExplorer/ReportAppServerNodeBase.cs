using System;
using CrystalDecisions.CrystalReports.Engine;
using Microsoft.VSDesigner.ServerExplorer;

namespace CrystalDecisions.VSDesigner.ServerExplorer
{
	// Token: 0x02000010 RID: 16
	[UserContext("serveritem", "crystalservices")]
	[Serializable]
	internal abstract class ReportAppServerNodeBase : Node, IReportAppServerNodeBase
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000054A8 File Offset: 0x000044A8
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000054C0 File Offset: 0x000044C0
		public virtual ReportDocument ReportDocument
		{
			get
			{
				return this.m_ReportDoc;
			}
			set
			{
			}
		}

		// Token: 0x040000FA RID: 250
		protected ReportDocument m_ReportDoc = null;
	}
}
