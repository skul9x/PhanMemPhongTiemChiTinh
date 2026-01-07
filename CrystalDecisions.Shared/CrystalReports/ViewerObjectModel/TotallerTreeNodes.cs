using System;
using System.Collections;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001CA RID: 458
	public class TotallerTreeNodes
	{
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00021548 File Offset: 0x00020548
		public int Count
		{
			get
			{
				return this.m_TreeNodes.Count;
			}
		}

		// Token: 0x17000291 RID: 657
		public TotallerTreeNode this[int index]
		{
			get
			{
				return (TotallerTreeNode)this.m_TreeNodes[index];
			}
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0002158C File Offset: 0x0002058C
		public IEnumerator GetEnumerator()
		{
			return this.m_TreeNodes.GetEnumerator();
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x000215A9 File Offset: 0x000205A9
		public void Add(TotallerTreeNode node)
		{
			this.m_TreeNodes.Add(node);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000215BC File Offset: 0x000205BC
		public void Remove(int index)
		{
			if (index >= 0 && index < this.m_TreeNodes.Count)
			{
				this.m_TreeNodes.RemoveAt(index);
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000215F3 File Offset: 0x000205F3
		public void Remove(object node)
		{
			this.m_TreeNodes.Remove(node);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00021604 File Offset: 0x00020604
		public int IndexOf(object node)
		{
			return this.m_TreeNodes.IndexOf(node);
		}

		// Token: 0x040010BA RID: 4282
		private ArrayList m_TreeNodes = new ArrayList();
	}
}
