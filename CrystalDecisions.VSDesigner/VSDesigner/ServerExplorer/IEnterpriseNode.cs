using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.VSDesigner.ServerExplorer
{
	// Token: 0x02000011 RID: 17
	public interface IEnterpriseNode : IReportAppServerNodeBase
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000083 RID: 131
		// (set) Token: 0x06000084 RID: 132
		EnterpriseReport EnterpriseObjectInfo { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000085 RID: 133
		// (set) Token: 0x06000086 RID: 134
		string EnterpriseUri { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000087 RID: 135
		// (set) Token: 0x06000088 RID: 136
		bool IsInstance { get; set; }
	}
}
