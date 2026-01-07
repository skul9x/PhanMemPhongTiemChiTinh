using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200000E RID: 14
	[CLSCompliant(true)]
	[XmlRoot]
	public class ReportPageRequestContext : RequestContext
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00004F4E File Offset: 0x00003F4E
		public ReportPageRequestContext()
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004F68 File Offset: 0x00003F68
		public ReportPageRequestContext(ReportPageRequestContext requestContext) : base(requestContext)
		{
			if (requestContext != null)
			{
				if (requestContext.SubreportContext != null)
				{
					this.subreportContext = new SubreportContext(requestContext.SubreportContext);
				}
				if (requestContext.ViewContext != null)
				{
					this.viewContext = new TotallerNodeID(requestContext.ViewContext);
				}
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004FD8 File Offset: 0x00003FD8
		public override object Clone()
		{
			return new ReportPageRequestContext(this);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00004FF0 File Offset: 0x00003FF0
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00005008 File Offset: 0x00004008
		[XmlElement("SubreportContextItem", typeof(SubreportContext), IsNullable = true)]
		public SubreportContext SubreportContext
		{
			get
			{
				return this.subreportContext;
			}
			set
			{
				this.subreportContext = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00005014 File Offset: 0x00004014
		// (set) Token: 0x0600008A RID: 138 RVA: 0x0000502C File Offset: 0x0000402C
		[XmlElement("ViewContextItem", typeof(TotallerNodeID), IsNullable = true)]
		public TotallerNodeID ViewContext
		{
			get
			{
				return this.viewContext;
			}
			set
			{
				this.viewContext = value;
			}
		}

		// Token: 0x0400004A RID: 74
		private SubreportContext subreportContext = null;

		// Token: 0x0400004B RID: 75
		private TotallerNodeID viewContext = null;
	}
}
