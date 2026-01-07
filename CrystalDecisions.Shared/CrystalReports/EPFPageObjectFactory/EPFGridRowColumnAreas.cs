using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E0 RID: 480
	internal class EPFGridRowColumnAreas
	{
		// Token: 0x06000A6B RID: 2667 RVA: 0x00026FA8 File Offset: 0x00025FA8
		internal EPFGridRowColumnAreas()
		{
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00026FC0 File Offset: 0x00025FC0
		internal int Count
		{
			get
			{
				return this.m_RowColumnAreas.Count;
			}
		}

		// Token: 0x170002B0 RID: 688
		internal EPFGridRowColumnArea this[int index]
		{
			get
			{
				return (EPFGridRowColumnArea)this.m_RowColumnAreas[index];
			}
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00027004 File Offset: 0x00026004
		internal IEnumerator GetEnumerator()
		{
			return this.m_RowColumnAreas.GetEnumerator();
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00027021 File Offset: 0x00026021
		internal void Add(EPFGridRowColumnArea textLine)
		{
			this.m_RowColumnAreas.Add(textLine);
		}

		// Token: 0x04001140 RID: 4416
		private ArrayList m_RowColumnAreas = new ArrayList();
	}
}
