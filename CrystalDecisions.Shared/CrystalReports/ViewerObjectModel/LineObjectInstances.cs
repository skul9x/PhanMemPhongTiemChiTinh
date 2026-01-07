using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001CD RID: 461
	public class LineObjectInstances
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00021850 File Offset: 0x00020850
		public int Count
		{
			get
			{
				return this.m_Lines.Count;
			}
		}

		// Token: 0x17000299 RID: 665
		public LineObjectInstance this[int index]
		{
			get
			{
				return (LineObjectInstance)this.m_Lines[index];
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00021894 File Offset: 0x00020894
		public IEnumerator GetEnumerator()
		{
			return this.m_Lines.GetEnumerator();
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x000218B1 File Offset: 0x000208B1
		public void Add(LineObjectInstance line)
		{
			this.m_Lines.Add(line);
		}

		// Token: 0x040010C1 RID: 4289
		private ArrayList m_Lines = new ArrayList();
	}
}
