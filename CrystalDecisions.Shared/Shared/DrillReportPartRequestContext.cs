using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200015B RID: 347
	[CLSCompliant(true)]
	[XmlRoot]
	public class DrillReportPartRequestContext : ReportPartRequestContextBase
	{
		// Token: 0x060005EB RID: 1515 RVA: 0x00017C0A File Offset: 0x00016C0A
		public DrillReportPartRequestContext()
		{
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00017C23 File Offset: 0x00016C23
		public DrillReportPartRequestContext(DrillReportPartRequestContext requestContext) : base(requestContext)
		{
			this.xOffset = requestContext.xOffset;
			this.yOffset = requestContext.yOffset;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00017C58 File Offset: 0x00016C58
		public override object Clone()
		{
			return new DrillReportPartRequestContext(this);
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00017C70 File Offset: 0x00016C70
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00017C88 File Offset: 0x00016C88
		[XmlAttribute]
		public int XOffset
		{
			get
			{
				return this.xOffset;
			}
			set
			{
				this.xOffset = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00017C94 File Offset: 0x00016C94
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x00017CAC File Offset: 0x00016CAC
		[XmlAttribute]
		public int YOffset
		{
			get
			{
				return this.yOffset;
			}
			set
			{
				this.yOffset = value;
			}
		}

		// Token: 0x04000ECD RID: 3789
		private int xOffset = 0;

		// Token: 0x04000ECE RID: 3790
		private int yOffset = 0;
	}
}
