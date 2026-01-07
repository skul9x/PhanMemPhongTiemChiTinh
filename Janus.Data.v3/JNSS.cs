using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Janus.Data
{
	// Token: 0x0200005C RID: 92
	internal class JNSS : IBindingList, IList, ICollection, IEnumerable, ITypedList
	{
		// Token: 0x06000725 RID: 1829 RVA: 0x00014EF3 File Offset: 0x00013EF3
		internal JNSS(JNSF manager, JNSI parent)
		{
			this.a = new ArrayList();
			this.a = manager;
			this.a = parent;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00014F14 File Offset: 0x00013F14
		internal void a(JNSI A_1)
		{
			int num = this.a.IndexOf(A_1);
			if (num >= 0 && num < this.a.Count)
			{
				this.a.RemoveAt(num);
				this.a(num);
			}
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00014F53 File Offset: 0x00013F53
		internal void a()
		{
			this.a.Clear();
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00014F60 File Offset: 0x00013F60
		internal void b()
		{
			this.a(new ListChangedEventArgs(ListChangedType.Reset, -1, -1));
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00014F70 File Offset: 0x00013F70
		internal void b(JNSI A_1)
		{
			int newIndex = this.a.IndexOf(A_1);
			this.a(new ListChangedEventArgs(ListChangedType.ItemChanged, newIndex, -1));
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00014F98 File Offset: 0x00013F98
		private JNSJ a()
		{
			if (this.a == null)
			{
				this.a = new JNSJ();
			}
			return this.a;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00014FB4 File Offset: 0x00013FB4
		internal void a(JNSI A_1, bool A_2)
		{
			int num = this.a.BinarySearch(A_1, this.a());
			if (num < 0)
			{
				num = -num - 1;
			}
			this.a.Insert(num, A_1);
			if (A_2)
			{
				this.a(new ListChangedEventArgs(ListChangedType.ItemAdded, num, -1));
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00014FFB File Offset: 0x00013FFB
		private void a(ListChangedEventArgs A_1)
		{
			if (this.a != null)
			{
				this.a(this, A_1);
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00015012 File Offset: 0x00014012
		private void a(int A_1)
		{
			if (this.a != null)
			{
				this.a(this, new ListChangedEventArgs(ListChangedType.ItemDeleted, A_1, -1));
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00015030 File Offset: 0x00014030
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0001503D File Offset: 0x0001403D
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0001504A File Offset: 0x0001404A
		void ICollection.CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00015059 File Offset: 0x00014059
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x00015066 File Offset: 0x00014066
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00015073 File Offset: 0x00014073
		int IList.Add(object value)
		{
			this.a.a(value);
			return this.a.IndexOf(value);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0001508D File Offset: 0x0001408D
		void IList.Clear()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00015094 File Offset: 0x00014094
		bool IList.Contains(object value)
		{
			foreach (object obj in this.a)
			{
				JNSI jnsi = (JNSI)obj;
				if (jnsi.c() == value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000150F8 File Offset: 0x000140F8
		int IList.IndexOf(object value)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSI jnsi = (JNSI)this.a[i];
				if (jnsi.c() == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00015139 File Offset: 0x00014139
		void IList.Insert(int index, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00015140 File Offset: 0x00014140
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x00015143 File Offset: 0x00014143
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00015148 File Offset: 0x00014148
		void IList.Remove(object value)
		{
			int num = ((IList)this).IndexOf(value);
			if (num >= 0 && num < this.a.Count)
			{
				JNSI jnsi = (JNSI)this.a[num];
				this.a.d(jnsi.a());
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00015198 File Offset: 0x00014198
		void IList.RemoveAt(int index)
		{
			if (index >= 0 && index < this.a.Count)
			{
				JNSI jnsi = (JNSI)this.a[index];
				this.a.d(jnsi.a());
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x170001FD RID: 509
		object IList.this[int index]
		{
			get
			{
				return this.a[index];
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x000151F5 File Offset: 0x000141F5
		void IBindingList.AddIndex(PropertyDescriptor property)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x000151FC File Offset: 0x000141FC
		object IBindingList.AddNew()
		{
			JNSI jnsi = this.a;
			return null;
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00015206 File Offset: 0x00014206
		bool IBindingList.AllowEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00015209 File Offset: 0x00014209
		bool IBindingList.AllowNew
		{
			get
			{
				return this.a == null;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00015216 File Offset: 0x00014216
		bool IBindingList.AllowRemove
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00015219 File Offset: 0x00014219
		void IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00015220 File Offset: 0x00014220
		int IBindingList.Find(PropertyDescriptor property, object key)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00015227 File Offset: 0x00014227
		bool IBindingList.IsSorted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0001522A File Offset: 0x0001422A
		[MethodImpl(MethodImplOptions.Synchronized)]
		private void a(ListChangedEventHandler A_1)
		{
			this.a = (ListChangedEventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00015243 File Offset: 0x00014243
		[MethodImpl(MethodImplOptions.Synchronized)]
		private void b(ListChangedEventHandler A_1)
		{
			this.a = (ListChangedEventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000748 RID: 1864 RVA: 0x0001525C File Offset: 0x0001425C
		// (remove) Token: 0x06000749 RID: 1865 RVA: 0x00015275 File Offset: 0x00014275
		event ListChangedEventHandler IBindingList.ListChanged
		{
			add
			{
				this.a = (ListChangedEventHandler)Delegate.Combine(this.a, value);
			}
			remove
			{
				this.a = (ListChangedEventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0001528E File Offset: 0x0001428E
		void IBindingList.RemoveIndex(PropertyDescriptor property)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00015295 File Offset: 0x00014295
		void IBindingList.RemoveSort()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0001529C File Offset: 0x0001429C
		ListSortDirection IBindingList.SortDirection
		{
			get
			{
				return ListSortDirection.Ascending;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x0001529F File Offset: 0x0001429F
		PropertyDescriptor IBindingList.SortProperty
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x000152A2 File Offset: 0x000142A2
		bool IBindingList.SupportsChangeNotification
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x000152A5 File Offset: 0x000142A5
		bool IBindingList.SupportsSearching
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x000152A8 File Offset: 0x000142A8
		bool IBindingList.SupportsSorting
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000152AB File Offset: 0x000142AB
		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] accessors)
		{
			return this.a.a();
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x000152B8 File Offset: 0x000142B8
		string ITypedList.GetListName(PropertyDescriptor[] accessors)
		{
			return global::a.a("");
		}

		// Token: 0x040001A9 RID: 425
		private ArrayList a;

		// Token: 0x040001AA RID: 426
		private JNSF a;

		// Token: 0x040001AB RID: 427
		private JNSI a;

		// Token: 0x040001AC RID: 428
		private JNSJ a;

		// Token: 0x040001AD RID: 429
		private ListChangedEventHandler a;
	}
}
