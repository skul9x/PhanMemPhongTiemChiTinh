using System;
using System.Collections;

namespace System.Windows.Forms.Layout
{
	/// <summary>Represents a collection of objects.</summary>
	// Token: 0x020004C6 RID: 1222
	public class ArrangedElementCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x0600501D RID: 20509 RVA: 0x0014D240 File Offset: 0x0014B440
		internal ArrangedElementCollection()
		{
			this._innerList = new ArrayList(4);
		}

		// Token: 0x0600501E RID: 20510 RVA: 0x0014D254 File Offset: 0x0014B454
		internal ArrangedElementCollection(ArrayList innerList)
		{
			this._innerList = innerList;
		}

		// Token: 0x0600501F RID: 20511 RVA: 0x0014D263 File Offset: 0x0014B463
		private ArrangedElementCollection(int size)
		{
			this._innerList = new ArrayList(size);
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06005020 RID: 20512 RVA: 0x0014D277 File Offset: 0x0014B477
		internal ArrayList InnerList
		{
			get
			{
				return this._innerList;
			}
		}

		// Token: 0x17001383 RID: 4995
		internal virtual IArrangedElement this[int index]
		{
			get
			{
				return (IArrangedElement)this.InnerList[index];
			}
		}

		/// <summary>Determines whether two <see cref="T:System.Windows.Forms.Layout.ArrangedElementCollection" /> instances are equal.</summary>
		/// <returns>true if the specified <see cref="T:System.Windows.Forms.Layout.ArrangedElementCollection" /> is equal to the current <see cref="T:System.Windows.Forms.Layout.ArrangedElementCollection" />; otherwise, false.</returns>
		/// <param name="obj">The <see cref="T:System.Windows.Forms.Layout.ArrangedElementCollection" /> to compare with the current <see cref="T:System.Windows.Forms.Layout.ArrangedElementCollection" />.</param>
		// Token: 0x06005022 RID: 20514 RVA: 0x0014D294 File Offset: 0x0014B494
		public override bool Equals(object obj)
		{
			ArrangedElementCollection arrangedElementCollection = obj as ArrangedElementCollection;
			if (arrangedElementCollection == null || this.Count != arrangedElementCollection.Count)
			{
				return false;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (this.InnerList[i] != arrangedElementCollection.InnerList[i])
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Windows.Forms.Layout.ArrangedElementCollection" />.</returns>
		// Token: 0x06005023 RID: 20515 RVA: 0x0014D2E9 File Offset: 0x0014B4E9
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06005024 RID: 20516 RVA: 0x0014D2F4 File Offset: 0x0014B4F4
		internal void MoveElement(IArrangedElement element, int fromIndex, int toIndex)
		{
			int num = toIndex - fromIndex;
			if (num == -1 || num == 1)
			{
				this.InnerList[fromIndex] = this.InnerList[toIndex];
			}
			else
			{
				int sourceIndex;
				int destinationIndex;
				if (num > 0)
				{
					sourceIndex = fromIndex + 1;
					destinationIndex = fromIndex;
				}
				else
				{
					sourceIndex = toIndex;
					destinationIndex = toIndex + 1;
					num = -num;
				}
				ArrangedElementCollection.Copy(this, sourceIndex, this, destinationIndex, num);
			}
			this.InnerList[toIndex] = element;
		}

		// Token: 0x06005025 RID: 20517 RVA: 0x0014D358 File Offset: 0x0014B558
		private static void Copy(ArrangedElementCollection sourceList, int sourceIndex, ArrangedElementCollection destinationList, int destinationIndex, int length)
		{
			if (sourceIndex < destinationIndex)
			{
				sourceIndex += length;
				destinationIndex += length;
				while (length > 0)
				{
					destinationList.InnerList[--destinationIndex] = sourceList.InnerList[--sourceIndex];
					length--;
				}
				return;
			}
			while (length > 0)
			{
				destinationList.InnerList[destinationIndex++] = sourceList.InnerList[sourceIndex++];
				length--;
			}
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IList.Clear" /> method.</summary>
		// Token: 0x06005026 RID: 20518 RVA: 0x0014D3D2 File Offset: 0x0014B5D2
		void IList.Clear()
		{
			this.InnerList.Clear();
		}

		/// <summary>For a description of this member, see the <see cref="P:System.Collections.IList.IsFixedSize" /> property.</summary>
		/// <returns>true if the <see cref="T:System.Collections.IList" /> has a fixed size; otherwise, false.</returns>
		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x06005027 RID: 20519 RVA: 0x0011C9D8 File Offset: 0x0011ABD8
		bool IList.IsFixedSize
		{
			get
			{
				return this.InnerList.IsFixedSize;
			}
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IList.Contains(System.Object)" /> method.</summary>
		/// <returns>true if the <see cref="T:System.Object" /> is found in the <see cref="T:System.Collections.IList" />; otherwise, false.</returns>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x06005028 RID: 20520 RVA: 0x0011C764 File Offset: 0x0011A964
		bool IList.Contains(object value)
		{
			return this.InnerList.Contains(value);
		}

		/// <summary>Gets a value indicating whether the collection is read-only.</summary>
		/// <returns>true if the collection is read-only; otherwise, false. The default is false.</returns>
		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x06005029 RID: 20521 RVA: 0x0014D3DF File Offset: 0x0014B5DF
		public virtual bool IsReadOnly
		{
			get
			{
				return this.InnerList.IsReadOnly;
			}
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IList.RemoveAt(System.Int32)" /> method.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		// Token: 0x0600502A RID: 20522 RVA: 0x0014D3EC File Offset: 0x0014B5EC
		void IList.RemoveAt(int index)
		{
			this.InnerList.RemoveAt(index);
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IList.Remove(System.Object)" /> method.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to remove from the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x0600502B RID: 20523 RVA: 0x0014D3FA File Offset: 0x0014B5FA
		void IList.Remove(object value)
		{
			this.InnerList.Remove(value);
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IList.Add(System.Object)" /> method.</summary>
		/// <returns>The position into which the new element was inserted.</returns>
		/// <param name="value">The <see cref="T:System.Object" /> to add to the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x0600502C RID: 20524 RVA: 0x0014D408 File Offset: 0x0014B608
		int IList.Add(object value)
		{
			return this.InnerList.Add(value);
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IList.IndexOf(System.Object)" /> method.</summary>
		/// <returns>The index of <paramref name="value" /> if found in the list; otherwise, -1.</returns>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x0600502D RID: 20525 RVA: 0x0011CAC8 File Offset: 0x0011ACC8
		int IList.IndexOf(object value)
		{
			return this.InnerList.IndexOf(value);
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Collections.IList.Insert(System.Int32,System.Object)" /> method.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to insert into the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x0600502E RID: 20526 RVA: 0x0000A337 File Offset: 0x00008537
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		/// <summary>For a description of this member, see the <see cref="P:System.Collections.IList.Item(System.Int32)" /> property.</summary>
		/// <returns>The element at the specified index.</returns>
		/// <param name="index">The zero-based index of the element to get.</param>
		// Token: 0x17001386 RID: 4998
		object IList.this[int index]
		{
			get
			{
				return this.InnerList[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets the number of elements in the collection.</summary>
		/// <returns>The number of elements currently contained in the collection.</returns>
		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x06005031 RID: 20529 RVA: 0x0014D416 File Offset: 0x0014B616
		public virtual int Count
		{
			get
			{
				return this.InnerList.Count;
			}
		}

		/// <summary>For a description of this member, see the <see cref="P:System.Collections.ICollection.SyncRoot" /> property.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Windows.Forms.Layout.ArrangedElementCollection" />.</returns>
		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x06005032 RID: 20530 RVA: 0x0014D423 File Offset: 0x0014B623
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerList.SyncRoot;
			}
		}

		/// <summary>Copies the entire contents of this collection to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the current collection. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.-or-The number of elements in the source collection is greater than the available space from <paramref name="index" /> to the end of <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source element cannot be cast automatically to the type of <paramref name="array" />.</exception>
		// Token: 0x06005033 RID: 20531 RVA: 0x0011CCA5 File Offset: 0x0011AEA5
		public void CopyTo(Array array, int index)
		{
			this.InnerList.CopyTo(array, index);
		}

		/// <summary>For a description of this member, see the <see cref="P:System.Collections.ICollection.IsSynchronized" /> property.</summary>
		/// <returns>true if access to the <see cref="T:System.Windows.Forms.Layout.ArrangedElementCollection" /> is synchronized (thread safe); otherwise, false.</returns>
		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x06005034 RID: 20532 RVA: 0x0014D430 File Offset: 0x0014B630
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerList.IsSynchronized;
			}
		}

		/// <summary>Returns an enumerator for the entire collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the entire collection.</returns>
		// Token: 0x06005035 RID: 20533 RVA: 0x0014D43D File Offset: 0x0014B63D
		public virtual IEnumerator GetEnumerator()
		{
			return this.InnerList.GetEnumerator();
		}

		// Token: 0x0400346E RID: 13422
		internal static ArrangedElementCollection Empty = new ArrangedElementCollection(0);

		// Token: 0x0400346F RID: 13423
		private ArrayList _innerList;
	}
}
