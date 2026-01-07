using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001B0 RID: 432
	public class SectionInstances
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x0001FC4C File Offset: 0x0001EC4C
		public int Count
		{
			get
			{
				return this.m_Sections.Count;
			}
		}

		// Token: 0x17000242 RID: 578
		public SectionInstance this[int index]
		{
			get
			{
				return (SectionInstance)this.m_Sections[index];
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0001FC90 File Offset: 0x0001EC90
		public IEnumerator GetEnumerator()
		{
			return this.m_Sections.GetEnumerator();
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0001FCAD File Offset: 0x0001ECAD
		public void Add(SectionInstance section)
		{
			this.m_Sections.Add(section);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0001FCC0 File Offset: 0x0001ECC0
		public void Insert(int index, SectionInstance section)
		{
			if (index >= 0 && index <= this.m_Sections.Count)
			{
				this.m_Sections.Insert(index, section);
			}
		}

		// Token: 0x04001071 RID: 4209
		private ArrayList m_Sections = new ArrayList();
	}
}
