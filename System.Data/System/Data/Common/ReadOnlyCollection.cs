using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Data.Common
{
	// Token: 0x020002E9 RID: 745
	[Serializable]
	internal sealed class ReadOnlyCollection<T> : ICollection, IEnumerable, ICollection<T>, IEnumerable<T>
	{
		// Token: 0x06002F29 RID: 12073 RVA: 0x0012A37C File Offset: 0x0012977C
		internal ReadOnlyCollection(T[] items)
		{
			this._items = items;
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x0012A398 File Offset: 0x00129798
		public void CopyTo(T[] array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._items.Length);
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x0012A3BC File Offset: 0x001297BC
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._items.Length);
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x0012A3E0 File Offset: 0x001297E0
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return new ReadOnlyCollection<T>.Enumerator<T>(this._items);
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x0012A400 File Offset: 0x00129800
		public IEnumerator GetEnumerator()
		{
			return new ReadOnlyCollection<T>.Enumerator<T>(this._items);
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002F2E RID: 12078 RVA: 0x0012A420 File Offset: 0x00129820
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002F2F RID: 12079 RVA: 0x0012A430 File Offset: 0x00129830
		object ICollection.SyncRoot
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x0012A444 File Offset: 0x00129844
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x0012A454 File Offset: 0x00129854
		void ICollection<!0>.Add(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x0012A468 File Offset: 0x00129868
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x0012A47C File Offset: 0x0012987C
		bool ICollection<!0>.Contains(T value)
		{
			return Array.IndexOf<T>(this._items, value) >= 0;
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x0012A49C File Offset: 0x0012989C
		bool ICollection<!0>.Remove(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x0012A4B0 File Offset: 0x001298B0
		public int Count
		{
			get
			{
				return this._items.Length;
			}
		}

		// Token: 0x04001CDB RID: 7387
		private T[] _items;

		// Token: 0x02000434 RID: 1076
		[Serializable]
		internal struct Enumerator<K> : IEnumerator<K>, IDisposable, IEnumerator
		{
			// Token: 0x0600362F RID: 13871 RVA: 0x001492C8 File Offset: 0x001486C8
			internal Enumerator(K[] items)
			{
				this._items = items;
				this._index = -1;
			}

			// Token: 0x06003630 RID: 13872 RVA: 0x001492E4 File Offset: 0x001486E4
			public void Dispose()
			{
			}

			// Token: 0x06003631 RID: 13873 RVA: 0x001492F4 File Offset: 0x001486F4
			public bool MoveNext()
			{
				int num = this._index + 1;
				this._index = num;
				return num < this._items.Length;
			}

			// Token: 0x17000877 RID: 2167
			// (get) Token: 0x06003632 RID: 13874 RVA: 0x0014931C File Offset: 0x0014871C
			public K Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			// Token: 0x17000878 RID: 2168
			// (get) Token: 0x06003633 RID: 13875 RVA: 0x0014933C File Offset: 0x0014873C
			object IEnumerator.Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			// Token: 0x06003634 RID: 13876 RVA: 0x00149360 File Offset: 0x00148760
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x0400233B RID: 9019
			private K[] _items;

			// Token: 0x0400233C RID: 9020
			private int _index;
		}
	}
}
