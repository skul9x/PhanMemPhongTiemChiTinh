using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200015A RID: 346
	[CLSCompliant(true)]
	[XmlRoot]
	public class ReportPartRequestContext : ReportPartRequestContextBase
	{
		// Token: 0x060005DE RID: 1502 RVA: 0x00017A92 File Offset: 0x00016A92
		public ReportPartRequestContext()
		{
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00017AC4 File Offset: 0x00016AC4
		public ReportPartRequestContext(ReportPartRequestContext requestContext) : base(requestContext)
		{
			this.sBookmark = requestContext.sBookmark;
			this.bSearchForward = requestContext.bSearchForward;
			this.nPageNumber = requestContext.nPageNumber;
			this.nPageSize = requestContext.nPageSize;
			this.nOptions = requestContext.nOptions;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00017B40 File Offset: 0x00016B40
		public override object Clone()
		{
			return new ReportPartRequestContext(this);
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00017B58 File Offset: 0x00016B58
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00017B70 File Offset: 0x00016B70
		[XmlAttribute]
		public string Bookmark
		{
			get
			{
				return this.sBookmark;
			}
			set
			{
				this.sBookmark = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00017B7C File Offset: 0x00016B7C
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00017B94 File Offset: 0x00016B94
		[XmlAttribute]
		public bool SearchForward
		{
			get
			{
				return this.bSearchForward;
			}
			set
			{
				this.bSearchForward = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00017BA0 File Offset: 0x00016BA0
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00017BB8 File Offset: 0x00016BB8
		[XmlAttribute]
		public int PageNumber
		{
			get
			{
				return this.nPageNumber;
			}
			set
			{
				this.nPageNumber = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00017BC4 File Offset: 0x00016BC4
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00017BDC File Offset: 0x00016BDC
		[XmlAttribute]
		public int PageSize
		{
			get
			{
				return this.nPageSize;
			}
			set
			{
				this.nPageSize = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00017BE8 File Offset: 0x00016BE8
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x00017C00 File Offset: 0x00016C00
		[XmlAttribute]
		public int Options
		{
			get
			{
				return this.nOptions;
			}
			set
			{
				this.nOptions = value;
			}
		}

		// Token: 0x04000EC8 RID: 3784
		private string sBookmark = string.Empty;

		// Token: 0x04000EC9 RID: 3785
		private bool bSearchForward = true;

		// Token: 0x04000ECA RID: 3786
		private int nPageNumber = 1;

		// Token: 0x04000ECB RID: 3787
		private int nPageSize = 1;

		// Token: 0x04000ECC RID: 3788
		private int nOptions = 0;
	}
}
