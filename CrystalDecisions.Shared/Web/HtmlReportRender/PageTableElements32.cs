using System;
using System.Collections;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200022A RID: 554
	internal class PageTableElements32
	{
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x000336CC File Offset: 0x000326CC
		public int Count
		{
			get
			{
				return this.m_Elements.Count;
			}
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x000336EC File Offset: 0x000326EC
		public IEnumerator GetEnumerator()
		{
			return this.m_Elements.GetEnumerator();
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0003370C File Offset: 0x0003270C
		public void Remove(int index)
		{
			if (index >= 0 && index < this.m_Elements.Count)
			{
				this.m_Elements.RemoveAt(index);
			}
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00033744 File Offset: 0x00032744
		public virtual void Sort()
		{
			ArrayList arrayList = new ArrayList();
			while (this.m_Elements.Count > 0)
			{
				int minOffsetIndex = this.GetMinOffsetIndex();
				arrayList.Add(this.m_Elements[minOffsetIndex]);
				this.m_Elements.RemoveAt(minOffsetIndex);
			}
			this.m_Elements = arrayList;
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0003379C File Offset: 0x0003279C
		private int GetMinOffsetIndex()
		{
			int num = 268435455;
			int num2 = 0;
			for (int i = this.Count - 1; i >= 0; i--)
			{
				if (num == ((PageTableElement32)this.m_Elements[i]).Offset)
				{
					this.Remove(i);
					if (num2 > 0)
					{
						num2--;
					}
				}
				else if (((PageTableElement32)this.m_Elements[i]).Offset < num)
				{
					num = ((PageTableElement32)this.m_Elements[i]).Offset;
					num2 = i;
				}
			}
			return num2;
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00033858 File Offset: 0x00032858
		public int GetPositionIndex(int offset)
		{
			int i;
			for (i = 0; i < this.Count; i++)
			{
				if (offset == ((PageTableElement32)this.m_Elements[i]).Offset)
				{
					break;
				}
			}
			int result;
			if (i >= this.Count)
			{
				result = -1;
			}
			else
			{
				result = i;
			}
			return result;
		}

		// Token: 0x040012C3 RID: 4803
		protected ArrayList m_Elements = new ArrayList();
	}
}
