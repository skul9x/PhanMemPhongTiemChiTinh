using System;
using System.Collections;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000147 RID: 327
	[CLSCompliant(true)]
	public class TotallerNodeIDs
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x000148B0 File Offset: 0x000138B0
		public int Count
		{
			get
			{
				return this.m_NodeIDs.Count;
			}
		}

		// Token: 0x17000106 RID: 262
		public TotallerNodeID this[int index]
		{
			get
			{
				return (TotallerNodeID)this.m_NodeIDs[index];
			}
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000148F4 File Offset: 0x000138F4
		public IEnumerator GetEnumerator()
		{
			return this.m_NodeIDs.GetEnumerator();
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00014911 File Offset: 0x00013911
		public void Add(TotallerNodeID totallerID)
		{
			this.m_NodeIDs.Add(totallerID);
		}

		// Token: 0x04000E4D RID: 3661
		private ArrayList m_NodeIDs = new ArrayList();
	}
}
