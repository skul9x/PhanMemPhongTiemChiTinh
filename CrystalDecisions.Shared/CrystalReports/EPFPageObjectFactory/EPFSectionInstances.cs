using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001F0 RID: 496
	internal class EPFSectionInstances
	{
		// Token: 0x06000ACD RID: 2765 RVA: 0x000285CD File Offset: 0x000275CD
		internal EPFSectionInstances()
		{
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x000285E4 File Offset: 0x000275E4
		internal int Count
		{
			get
			{
				return this.m_Sections.Count;
			}
		}

		// Token: 0x170002C9 RID: 713
		internal EPFSectionInstance this[int index]
		{
			get
			{
				return (EPFSectionInstance)this.m_Sections[index];
			}
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00028628 File Offset: 0x00027628
		internal IEnumerator GetEnumerator()
		{
			return this.m_Sections.GetEnumerator();
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00028645 File Offset: 0x00027645
		internal void Add(EPFSectionInstance section)
		{
			this.m_Sections.Add(section);
		}

		// Token: 0x04001191 RID: 4497
		private ArrayList m_Sections = new ArrayList();
	}
}
