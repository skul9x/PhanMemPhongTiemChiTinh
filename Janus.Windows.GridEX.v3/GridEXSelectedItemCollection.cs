using System;
using System.Collections;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000E9 RID: 233
	public class GridEXSelectedItemCollection : ICollection, IEnumerable
	{
		// Token: 0x060016E5 RID: 5861 RVA: 0x0008CBB0 File Offset: 0x0008ADB0
		internal GridEXSelectedItemCollection(GridEX gridEX)
		{
			this.a = gridEX;
			this.a = new ArrayList();
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x0008CBCA File Offset: 0x0008ADCA
		internal GridEX a()
		{
			return this.a;
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x0008CBD2 File Offset: 0x0008ADD2
		public GridEXSelectedItem Add(int position)
		{
			return this.a.r(position);
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x0008CBE0 File Offset: 0x0008ADE0
		internal void a(GridEXSelectedItem A_1)
		{
			this.a.Add(A_1);
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x0008CBEF File Offset: 0x0008ADEF
		internal void a(int A_1, GridEXSelectedItem A_2)
		{
			this.a.Insert(A_1, A_2);
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x0008CBFE File Offset: 0x0008ADFE
		public void Remove(GridEXSelectedItem item)
		{
			this.a.Remove(item);
			this.a.a(item);
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x0008CC18 File Offset: 0x0008AE18
		public void Clear()
		{
			this.a.au();
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x0008CC25 File Offset: 0x0008AE25
		internal void a()
		{
			this.a.Clear();
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x0008CC34 File Offset: 0x0008AE34
		internal void b()
		{
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				if (!((GridEXSelectedItem)this.a[i]).a)
				{
					this.a.RemoveAt(i);
				}
			}
		}

		// Token: 0x1700044A RID: 1098
		public GridEXSelectedItem this[int index]
		{
			get
			{
				return (GridEXSelectedItem)this.a[index];
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060016EF RID: 5871 RVA: 0x0008CC90 File Offset: 0x0008AE90
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x0008CC9D File Offset: 0x0008AE9D
		void ICollection.CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x0008CCAC File Offset: 0x0008AEAC
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060016F2 RID: 5874 RVA: 0x0008CCB9 File Offset: 0x0008AEB9
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x0008CCC6 File Offset: 0x0008AEC6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x0008CCD3 File Offset: 0x0008AED3
		public void Sort()
		{
			this.a.Sort(new JNSBI());
		}

		// Token: 0x04000883 RID: 2179
		private ArrayList a;

		// Token: 0x04000884 RID: 2180
		private GridEX a;
	}
}
