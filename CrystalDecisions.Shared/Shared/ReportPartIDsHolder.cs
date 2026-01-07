using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200015E RID: 350
	[XmlRoot]
	[CLSCompliant(true)]
	public class ReportPartIDsHolder
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00017F88 File Offset: 0x00016F88
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x00017FA0 File Offset: 0x00016FA0
		[XmlElement("ReturnedReportPartID", typeof(ReportPartID))]
		public ReportPartIDs ReportPartIDs
		{
			get
			{
				return this.m_Parts;
			}
			set
			{
				this.m_Parts = value;
			}
		}

		// Token: 0x04000ED6 RID: 3798
		private ReportPartIDs m_Parts = null;
	}
}
