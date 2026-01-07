using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001C6 RID: 454
	public class TabUnits
	{
		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00020D44 File Offset: 0x0001FD44
		public int Count
		{
			get
			{
				return this.m_TabUnits.Count;
			}
		}

		// Token: 0x17000280 RID: 640
		public TabUnit this[int index]
		{
			get
			{
				return (TabUnit)this.m_TabUnits[index];
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00020D88 File Offset: 0x0001FD88
		public IEnumerator GetEnumerator()
		{
			return this.m_TabUnits.GetEnumerator();
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00020DA5 File Offset: 0x0001FDA5
		public void Add(TabUnit tabUnit)
		{
			this.m_TabUnits.Add(tabUnit);
		}

		// Token: 0x040010AB RID: 4267
		private ArrayList m_TabUnits = new ArrayList();
	}
}
