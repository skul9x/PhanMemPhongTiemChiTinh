using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000159 RID: 345
	[XmlRoot]
	[CLSCompliant(true)]
	public class ReportPartRequestContextBase : RequestContext
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x00017A28 File Offset: 0x00016A28
		public ReportPartRequestContextBase()
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00017A3E File Offset: 0x00016A3E
		public ReportPartRequestContextBase(ReportPartRequestContextBase src) : base(src)
		{
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00017A58 File Offset: 0x00016A58
		public override object Clone()
		{
			return new ReportPartRequestContextBase(this);
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00017A70 File Offset: 0x00016A70
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x00017A88 File Offset: 0x00016A88
		[XmlElement("ReportPartID", typeof(ReportPartID))]
		public ReportPartIDs ReportPartIDs
		{
			get
			{
				return this.reportPartIDs;
			}
			set
			{
				this.reportPartIDs = value;
			}
		}

		// Token: 0x04000EC7 RID: 3783
		private ReportPartIDs reportPartIDs = new ReportPartIDs();
	}
}
