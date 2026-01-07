using System;
using System.Xml.Serialization;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000035 RID: 53
	[XmlRoot]
	public class ReportPartNode
	{
		// Token: 0x0600039A RID: 922 RVA: 0x0001802B File Offset: 0x0001702B
		public ReportPartNode()
		{
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0001804C File Offset: 0x0001704C
		public ReportPartNode(ReportPartNode part)
		{
			this.Name = part.Name;
			this.DrillDownPath = part.DrillDownPath;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00018088 File Offset: 0x00017088
		public ReportPartID GetReportPartID()
		{
			return new ReportPartID
			{
				ObjectName = this.Name
			};
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600039D RID: 925 RVA: 0x000180B0 File Offset: 0x000170B0
		// (set) Token: 0x0600039E RID: 926 RVA: 0x000180C8 File Offset: 0x000170C8
		[XmlAttribute]
		public string Name
		{
			get
			{
				return this.m_sName;
			}
			set
			{
				this.m_sName = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600039F RID: 927 RVA: 0x000180D4 File Offset: 0x000170D4
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x000180EC File Offset: 0x000170EC
		[XmlElement("ReportPartNodes", typeof(ReportPartNodes))]
		public ReportPartNodes DrillDownPath
		{
			get
			{
				return this.m_DrillDownPath;
			}
			set
			{
				this.m_DrillDownPath = value;
			}
		}

		// Token: 0x0400024E RID: 590
		private string m_sName = string.Empty;

		// Token: 0x0400024F RID: 591
		private ReportPartNodes m_DrillDownPath = new ReportPartNodes();
	}
}
