using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000173 RID: 371
	[XmlRoot]
	[CLSCompliant(true)]
	public class ReportPartNavigationResult : ICloneable
	{
		// Token: 0x0600063A RID: 1594 RVA: 0x000186A8 File Offset: 0x000176A8
		public virtual object Clone()
		{
			ReportPartNavigationResult reportPartNavigationResult = new ReportPartNavigationResult();
			this.CopyTo(reportPartNavigationResult, true);
			return reportPartNavigationResult;
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000186CC File Offset: 0x000176CC
		public void CopyTo(ReportPartNavigationResult destObject, bool bDeepCopy)
		{
			destObject.PageNumber = this.m_nPageNumber;
			destObject.SectionNumber = this.m_nSectionNumber;
			if (this.m_DrillDownContext != null && bDeepCopy)
			{
				destObject.DrillDownContext = new TotallerNodeID(this.m_DrillDownContext);
			}
			else
			{
				destObject.DrillDownContext = this.m_DrillDownContext;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0001872C File Offset: 0x0001772C
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x00018744 File Offset: 0x00017744
		[XmlAttribute]
		public int PageNumber
		{
			get
			{
				return this.m_nPageNumber;
			}
			set
			{
				this.m_nPageNumber = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00018750 File Offset: 0x00017750
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00018768 File Offset: 0x00017768
		[XmlAttribute]
		public int SectionNumber
		{
			get
			{
				return this.m_nSectionNumber;
			}
			set
			{
				this.m_nSectionNumber = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00018774 File Offset: 0x00017774
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x0001878C File Offset: 0x0001778C
		[XmlElement("DrillDownContext", typeof(TotallerNodeID), IsNullable = true)]
		public TotallerNodeID DrillDownContext
		{
			get
			{
				return this.m_DrillDownContext;
			}
			set
			{
				this.m_DrillDownContext = value;
			}
		}

		// Token: 0x04000EF1 RID: 3825
		private int m_nPageNumber = 1;

		// Token: 0x04000EF2 RID: 3826
		private int m_nSectionNumber = 1;

		// Token: 0x04000EF3 RID: 3827
		private TotallerNodeID m_DrillDownContext = null;
	}
}
