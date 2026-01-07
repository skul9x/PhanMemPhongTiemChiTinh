using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001BD RID: 445
	public class TabStops
	{
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x0002024C File Offset: 0x0001F24C
		public int Count
		{
			get
			{
				return this.m_TabStops.Count;
			}
		}

		// Token: 0x1700025C RID: 604
		public TabStop this[int index]
		{
			get
			{
				return (TabStop)this.m_TabStops[index];
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00020290 File Offset: 0x0001F290
		public IEnumerator GetEnumerator()
		{
			return this.m_TabStops.GetEnumerator();
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x000202AD File Offset: 0x0001F2AD
		public void Add(TabStop tabStop)
		{
			this.m_TabStops.Add(tabStop);
		}

		// Token: 0x04001089 RID: 4233
		private ArrayList m_TabStops = new ArrayList();
	}
}
