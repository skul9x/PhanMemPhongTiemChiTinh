using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000146 RID: 326
	[CLSCompliant(true)]
	[XmlRoot]
	public class TotallerNodeID
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x000146EC File Offset: 0x000136EC
		public TotallerNodeID()
		{
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00014714 File Offset: 0x00013714
		public TotallerNodeID(TotallerNodeID totallerNodeID)
		{
			if (totallerNodeID != null)
			{
				this.m_GroupLevel = totallerNodeID.GroupLevel;
				this.m_GroupName = totallerNodeID.GroupName;
				this.m_GroupNamePath = totallerNodeID.GroupNamePath;
				if (totallerNodeID.GroupPath != null)
				{
					this.m_GroupPath = (int[])totallerNodeID.GroupPath.Clone();
				}
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0001479C File Offset: 0x0001379C
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x000147B4 File Offset: 0x000137B4
		[XmlAttribute]
		public short GroupLevel
		{
			get
			{
				return this.m_GroupLevel;
			}
			set
			{
				this.m_GroupLevel = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x000147C0 File Offset: 0x000137C0
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x000147D8 File Offset: 0x000137D8
		[XmlAttribute]
		public string GroupName
		{
			get
			{
				return this.m_GroupName;
			}
			set
			{
				this.m_GroupName = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x000147E4 File Offset: 0x000137E4
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x000147FC File Offset: 0x000137FC
		[XmlAttribute]
		public string GroupNamePath
		{
			get
			{
				return this.m_GroupNamePath;
			}
			set
			{
				this.m_GroupNamePath = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00014808 File Offset: 0x00013808
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00014820 File Offset: 0x00013820
		[XmlArrayItem(typeof(int))]
		[XmlArray]
		public int[] GroupPath
		{
			get
			{
				return this.m_GroupPath;
			}
			set
			{
				this.m_GroupPath = value;
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001482C File Offset: 0x0001382C
		public bool matchID(TotallerNodeID totallerID)
		{
			bool result = false;
			if (totallerID.GroupLevel == this.m_GroupLevel)
			{
				result = true;
				int[] groupPath = totallerID.GroupPath;
				for (int i = 0; i < (int)this.m_GroupLevel; i++)
				{
					if (groupPath[i] != this.m_GroupPath[i])
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x04000E49 RID: 3657
		private short m_GroupLevel = 0;

		// Token: 0x04000E4A RID: 3658
		private string m_GroupName = null;

		// Token: 0x04000E4B RID: 3659
		private int[] m_GroupPath = null;

		// Token: 0x04000E4C RID: 3660
		private string m_GroupNamePath = null;
	}
}
