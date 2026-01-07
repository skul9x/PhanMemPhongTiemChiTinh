using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001EC RID: 492
	internal class EPFReportObjectInstances
	{
		// Token: 0x06000ABC RID: 2748 RVA: 0x000280B9 File Offset: 0x000270B9
		internal EPFReportObjectInstances()
		{
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x000280D0 File Offset: 0x000270D0
		internal int Count
		{
			get
			{
				return this.m_ReportObjects.Count;
			}
		}

		// Token: 0x170002C4 RID: 708
		internal EPFReportObjectInstance this[int index]
		{
			get
			{
				EPFReportObjectInstance result;
				if (index >= 0 && index < this.m_ReportObjects.Count)
				{
					result = (EPFReportObjectInstance)this.m_ReportObjects[index];
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00028134 File Offset: 0x00027134
		internal IEnumerator GetEnumerator()
		{
			return this.m_ReportObjects.GetEnumerator();
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00028151 File Offset: 0x00027151
		internal void Add(EPFReportObjectInstance reportObject)
		{
			this.m_ReportObjects.Add(reportObject);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00028164 File Offset: 0x00027164
		internal void Remove(int index)
		{
			if (index >= 0 && index < this.m_ReportObjects.Count)
			{
				this.m_ReportObjects.RemoveAt(index);
			}
		}

		// Token: 0x0400117C RID: 4476
		private ArrayList m_ReportObjects = new ArrayList();
	}
}
