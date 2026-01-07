using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200000F RID: 15
	[XmlRoot]
	[CLSCompliant(true)]
	public class PageRequestContext : ReportPageRequestContext
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00005036 File Offset: 0x00004036
		public PageRequestContext()
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005048 File Offset: 0x00004048
		public PageRequestContext(PageRequestContext pageRequestContext) : base(pageRequestContext)
		{
			if (pageRequestContext != null)
			{
				this.pageNumber = pageRequestContext.PageNumber;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005080 File Offset: 0x00004080
		public override object Clone()
		{
			return new PageRequestContext(this);
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00005098 File Offset: 0x00004098
		// (set) Token: 0x0600008F RID: 143 RVA: 0x000050B0 File Offset: 0x000040B0
		[XmlAttribute]
		public int PageNumber
		{
			get
			{
				return this.pageNumber;
			}
			set
			{
				this.pageNumber = value;
			}
		}

		// Token: 0x0400004C RID: 76
		private int pageNumber = 0;
	}
}
