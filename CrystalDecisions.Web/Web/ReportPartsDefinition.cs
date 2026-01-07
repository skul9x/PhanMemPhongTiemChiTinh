using System;
using System.Xml.Serialization;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x0200003A RID: 58
	[XmlRoot]
	public class ReportPartsDefinition
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000185C8 File Offset: 0x000175C8
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x000185E0 File Offset: 0x000175E0
		[XmlAttribute]
		public string DataContext
		{
			get
			{
				return this.m_DataContext;
			}
			set
			{
				this.m_DataContext = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x000185EC File Offset: 0x000175EC
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00018604 File Offset: 0x00017604
		[XmlAttribute]
		public string Title
		{
			get
			{
				return this.m_sTitle;
			}
			set
			{
				this.m_sTitle = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00018610 File Offset: 0x00017610
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00018628 File Offset: 0x00017628
		[XmlElement("ReportPartNodes", typeof(ReportPartNodes))]
		public ReportPartNodes ReportPartNodes
		{
			get
			{
				return this.m_Nodes;
			}
			set
			{
				this.m_Nodes = value;
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00018634 File Offset: 0x00017634
		public ReportPartIDs GetReportPartIDs()
		{
			return this.m_Nodes.GetReportPartIDs();
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00018654 File Offset: 0x00017654
		public ReportPartIDs FindDrillDownParts(string name)
		{
			return this.m_Nodes.FindDrillDownParts(name);
		}

		// Token: 0x04000257 RID: 599
		private ReportPartNodes m_Nodes = new ReportPartNodes();

		// Token: 0x04000258 RID: 600
		private string m_DataContext = string.Empty;

		// Token: 0x04000259 RID: 601
		private string m_sTitle = null;
	}
}
