using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001AE RID: 430
	public class ReportObjectInstances
	{
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x0001F760 File Offset: 0x0001E760
		public int Count
		{
			get
			{
				return this.m_ReportObjects.Count;
			}
		}

		// Token: 0x17000235 RID: 565
		public ReportObjectInstance this[int index]
		{
			get
			{
				return (ReportObjectInstance)this.m_ReportObjects[index];
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0001F7A4 File Offset: 0x0001E7A4
		public IEnumerator GetEnumerator()
		{
			return this.m_ReportObjects.GetEnumerator();
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0001F7C1 File Offset: 0x0001E7C1
		public void Add(ReportObjectInstance reportObject)
		{
			this.m_ReportObjects.Add(reportObject);
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0001F7D4 File Offset: 0x0001E7D4
		public void Remove(int index)
		{
			if (index >= 0 && index < this.m_ReportObjects.Count)
			{
				this.m_ReportObjects.RemoveAt(index);
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0001F80C File Offset: 0x0001E80C
		public void Insert(int index, ReportObjectInstance reportObject)
		{
			if (index >= 0 && index <= this.m_ReportObjects.Count)
			{
				this.m_ReportObjects.Insert(index, reportObject);
			}
		}

		// Token: 0x04001065 RID: 4197
		private ArrayList m_ReportObjects = new ArrayList();
	}
}
