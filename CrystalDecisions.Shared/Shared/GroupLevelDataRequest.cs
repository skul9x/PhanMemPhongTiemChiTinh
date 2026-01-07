using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000014 RID: 20
	[CLSCompliant(true)]
	[XmlRoot]
	public class GroupLevelDataRequest : RequestContext
	{
		// Token: 0x060000AD RID: 173 RVA: 0x000053C6 File Offset: 0x000043C6
		public GroupLevelDataRequest()
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000053E4 File Offset: 0x000043E4
		public GroupLevelDataRequest(GroupLevelDataRequest request) : base(request)
		{
			if (request.m_groupPath != null)
			{
				this.m_groupPath = (int[])request.m_groupPath.Clone();
			}
			else
			{
				this.m_groupPath = new int[0];
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005444 File Offset: 0x00004444
		public override object Clone()
		{
			return new GroupLevelDataRequest(this);
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000545C File Offset: 0x0000445C
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00005474 File Offset: 0x00004474
		[XmlAttribute]
		public int NumChildren
		{
			get
			{
				return this.m_iNumChildren;
			}
			set
			{
				this.m_iNumChildren = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005480 File Offset: 0x00004480
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000054B6 File Offset: 0x000044B6
		[XmlArrayItem(ElementName = "i", IsNullable = false, Type = typeof(int))]
		[XmlArray]
		public int[] GroupPath
		{
			get
			{
				if (this.m_groupPath == null)
				{
					this.m_groupPath = new int[0];
				}
				return this.m_groupPath;
			}
			set
			{
				this.m_groupPath = value;
			}
		}

		// Token: 0x04000053 RID: 83
		private int m_iNumChildren = 0;

		// Token: 0x04000054 RID: 84
		private int[] m_groupPath = new int[0];
	}
}
