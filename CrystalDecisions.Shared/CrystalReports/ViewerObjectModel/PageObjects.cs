using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A8 RID: 424
	public class PageObjects
	{
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x0001F370 File Offset: 0x0001E370
		public int Count
		{
			get
			{
				return this.m_Pages.Count;
			}
		}

		// Token: 0x17000224 RID: 548
		public PageObject this[int index]
		{
			get
			{
				return (PageObject)this.m_Pages[index];
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0001F3B4 File Offset: 0x0001E3B4
		public IEnumerator GetEnumerator()
		{
			return this.m_Pages.GetEnumerator();
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0001F3D1 File Offset: 0x0001E3D1
		public void Add(PageObject page)
		{
			this.m_Pages.Add(page);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0001F3E4 File Offset: 0x0001E3E4
		public void Remove(int index)
		{
			if (index >= 0 && index < this.m_Pages.Count)
			{
				this.m_Pages.RemoveAt(index);
			}
		}

		// Token: 0x04001057 RID: 4183
		private ArrayList m_Pages = new ArrayList();
	}
}
