using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000172 RID: 370
	[XmlRoot]
	[CLSCompliant(true)]
	public class ReportPartNavigationRequest : ReportPageRequestContext
	{
		// Token: 0x06000635 RID: 1589 RVA: 0x000185F8 File Offset: 0x000175F8
		public override object Clone()
		{
			ReportPartNavigationRequest reportPartNavigationRequest = new ReportPartNavigationRequest();
			this.CopyTo(reportPartNavigationRequest, true);
			return reportPartNavigationRequest;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001861C File Offset: 0x0001761C
		public void CopyTo(ReportPartNavigationRequest destObject, bool bDeepCopy)
		{
			if (this.m_ReportPart != null && bDeepCopy)
			{
				destObject.ReportPart = new ReportPartID(this.m_ReportPart);
			}
			else
			{
				destObject.ReportPart = this.m_ReportPart;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x00018664 File Offset: 0x00017664
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0001867C File Offset: 0x0001767C
		[XmlElement("ReportPart", typeof(ReportPartID), IsNullable = true)]
		public ReportPartID ReportPart
		{
			get
			{
				return this.m_ReportPart;
			}
			set
			{
				this.m_ReportPart = value;
			}
		}

		// Token: 0x04000EF0 RID: 3824
		private ReportPartID m_ReportPart = null;
	}
}
