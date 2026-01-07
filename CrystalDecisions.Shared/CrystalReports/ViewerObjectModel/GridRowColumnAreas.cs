using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200018A RID: 394
	public class GridRowColumnAreas
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0001C2A4 File Offset: 0x0001B2A4
		public int Count
		{
			get
			{
				return this.m_RowColumnAreas.Count;
			}
		}

		// Token: 0x17000197 RID: 407
		public GridRowColumnArea this[int index]
		{
			get
			{
				return (GridRowColumnArea)this.m_RowColumnAreas[index];
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0001C2E8 File Offset: 0x0001B2E8
		public IEnumerator GetEnumerator()
		{
			return this.m_RowColumnAreas.GetEnumerator();
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001C305 File Offset: 0x0001B305
		public void Add(GridRowColumnArea textLine)
		{
			this.m_RowColumnAreas.Add(textLine);
		}

		// Token: 0x04000FCC RID: 4044
		private ArrayList m_RowColumnAreas = new ArrayList();
	}
}
