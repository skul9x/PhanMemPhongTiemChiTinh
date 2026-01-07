using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200014B RID: 331
	[CLSCompliant(true)]
	[XmlRoot]
	public class TotallerRequestContext : ReportPageRequestContext
	{
		// Token: 0x06000525 RID: 1317 RVA: 0x00014F0D File Offset: 0x00013F0D
		public TotallerRequestContext()
		{
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00014F3E File Offset: 0x00013F3E
		public TotallerRequestContext(ReportPageRequestContext requestContext) : base(requestContext)
		{
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00014F70 File Offset: 0x00013F70
		public TotallerRequestContext(TotallerRequestContext reqContext) : base(reqContext)
		{
			this.m_iStartingChildNumber = reqContext.m_iStartingChildNumber;
			this.m_nNumLevelsPastRoot = reqContext.m_nNumLevelsPastRoot;
			if (reqContext.m_MaxNodeCounts != null)
			{
				this.m_MaxNodeCounts = (int[])reqContext.m_MaxNodeCounts.Clone();
			}
			else
			{
				this.m_MaxNodeCounts = null;
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00014FF8 File Offset: 0x00013FF8
		public override object Clone()
		{
			return new TotallerRequestContext(this);
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00015010 File Offset: 0x00014010
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x00015028 File Offset: 0x00014028
		[XmlAttribute]
		public int StartingChildNumber
		{
			get
			{
				return this.m_iStartingChildNumber;
			}
			set
			{
				this.m_iStartingChildNumber = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00015034 File Offset: 0x00014034
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x0001504C File Offset: 0x0001404C
		[XmlAttribute]
		public short NumLevelsPastRoot
		{
			get
			{
				return this.m_nNumLevelsPastRoot;
			}
			set
			{
				this.m_nNumLevelsPastRoot = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00015058 File Offset: 0x00014058
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00015070 File Offset: 0x00014070
		[XmlArray]
		[XmlArrayItem(typeof(int))]
		public int[] RootGroupPath
		{
			get
			{
				return this.m_RootGroupPath;
			}
			set
			{
				this.m_RootGroupPath = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001507C File Offset: 0x0001407C
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x000150B2 File Offset: 0x000140B2
		[XmlArray]
		[XmlArrayItem(typeof(int))]
		public int[] MaxNodeCounts
		{
			get
			{
				if (this.m_MaxNodeCounts == null)
				{
					this.m_MaxNodeCounts = new int[0];
				}
				return this.m_MaxNodeCounts;
			}
			set
			{
				this.m_MaxNodeCounts = value;
			}
		}

		// Token: 0x04000E5E RID: 3678
		private int m_iStartingChildNumber = 0;

		// Token: 0x04000E5F RID: 3679
		private short m_nNumLevelsPastRoot = 0;

		// Token: 0x04000E60 RID: 3680
		private int[] m_MaxNodeCounts = new int[0];

		// Token: 0x04000E61 RID: 3681
		private int[] m_RootGroupPath = new int[0];
	}
}
