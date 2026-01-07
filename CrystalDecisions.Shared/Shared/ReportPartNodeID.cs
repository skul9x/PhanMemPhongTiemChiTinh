using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200015C RID: 348
	[CLSCompliant(true)]
	[XmlRoot]
	public class ReportPartNodeID : TotallerNodeID
	{
		// Token: 0x060005F2 RID: 1522 RVA: 0x00017CB6 File Offset: 0x00016CB6
		public ReportPartNodeID()
		{
			this.sGroupNamePath = string.Empty;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00017CCC File Offset: 0x00016CCC
		public ReportPartNodeID(ReportPartNodeID nodeID) : base(nodeID)
		{
			this.sGroupNamePath = nodeID.sGroupNamePath;
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00017CE4 File Offset: 0x00016CE4
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x00017CFC File Offset: 0x00016CFC
		[XmlAttribute]
		public new string GroupNamePath
		{
			get
			{
				return this.sGroupNamePath;
			}
			set
			{
				this.sGroupNamePath = value;
			}
		}

		// Token: 0x04000ECF RID: 3791
		private string sGroupNamePath;
	}
}
