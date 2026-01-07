using System;
using System.Collections;
using System.Xml.Serialization;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000036 RID: 54
	[XmlRoot]
	public class ReportPartNodes
	{
		// Token: 0x060003A1 RID: 929 RVA: 0x000180F6 File Offset: 0x000170F6
		public ReportPartNodes()
		{
			this.m_ArrayList = new ArrayList();
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0001810C File Offset: 0x0001710C
		[XmlIgnore]
		public int Count
		{
			get
			{
				return this.m_ArrayList.Count;
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00018129 File Offset: 0x00017129
		public void Add(ReportPartNode node)
		{
			this.m_ArrayList.Add(node);
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0001813C File Offset: 0x0001713C
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00018154 File Offset: 0x00017154
		[XmlArrayItem(typeof(ReportPartNode))]
		public ArrayList ContainedItems
		{
			get
			{
				return this.m_ArrayList;
			}
			set
			{
				this.m_ArrayList = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		[XmlIgnore]
		public ReportPartNode this[int i]
		{
			get
			{
				return (ReportPartNode)this.m_ArrayList[i];
			}
		}

		// Token: 0x170000FA RID: 250
		[XmlIgnore]
		public ReportPartNode this[string name]
		{
			get
			{
				if (name == null)
				{
					name = string.Empty;
				}
				for (int i = 0; i < this.Count; i++)
				{
					ReportPartNode reportPartNode = (ReportPartNode)this.m_ArrayList[i];
					if (string.Compare(name, reportPartNode.Name, false) == 0)
					{
						return reportPartNode;
					}
				}
				return null;
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000181F0 File Offset: 0x000171F0
		public ReportPartIDs GetReportPartIDs()
		{
			ReportPartIDs reportPartIDs = new ReportPartIDs();
			for (int i = 0; i < this.Count; i++)
			{
				ReportPartNode reportPartNode = (ReportPartNode)this.m_ArrayList[i];
				ReportPartID reportPartID = reportPartNode.GetReportPartID();
				reportPartIDs.Add(reportPartID);
			}
			return reportPartIDs;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00018248 File Offset: 0x00017248
		public ReportPartIDs FindDrillDownParts(string name)
		{
			ReportPartNode reportPartNode = this[name];
			ReportPartIDs result;
			if (reportPartNode != null)
			{
				if (reportPartNode.DrillDownPath.Count > 0)
				{
					result = reportPartNode.DrillDownPath.GetReportPartIDs();
				}
				else
				{
					ReportPartIDs reportPartIDs = new ReportPartIDs();
					ReportPartID reportPartID = reportPartNode.GetReportPartID();
					reportPartIDs.Add(reportPartID);
					result = reportPartIDs;
				}
			}
			else
			{
				for (int i = 0; i < this.Count; i++)
				{
					ReportPartIDs reportPartIDs = this[i].DrillDownPath.FindDrillDownParts(name);
					if (reportPartIDs != null)
					{
						return reportPartIDs;
					}
				}
				result = new ReportPartIDs
				{
					new ReportPartID
					{
						ObjectName = name
					}
				};
			}
			return result;
		}

		// Token: 0x04000250 RID: 592
		private ArrayList m_ArrayList;
	}
}
