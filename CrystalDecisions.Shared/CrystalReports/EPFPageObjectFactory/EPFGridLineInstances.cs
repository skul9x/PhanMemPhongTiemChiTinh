using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001DD RID: 477
	internal class EPFGridLineInstances
	{
		// Token: 0x06000A5E RID: 2654 RVA: 0x00026C0F File Offset: 0x00025C0F
		internal EPFGridLineInstances()
		{
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x00026C28 File Offset: 0x00025C28
		internal int Count
		{
			get
			{
				return this.m_GridLines.Count;
			}
		}

		// Token: 0x170002AB RID: 683
		internal EPFGridLineInstance this[int index]
		{
			get
			{
				return (EPFGridLineInstance)this.m_GridLines[index];
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00026C6C File Offset: 0x00025C6C
		internal IEnumerator GetEnumerator()
		{
			return this.m_GridLines.GetEnumerator();
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00026C89 File Offset: 0x00025C89
		internal void Add(EPFGridLineInstance gridLine)
		{
			this.m_GridLines.Add(gridLine);
		}

		// Token: 0x04001136 RID: 4406
		private ArrayList m_GridLines = new ArrayList();
	}
}
