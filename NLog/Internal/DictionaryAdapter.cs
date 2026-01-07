using System;
using System.Collections;
using System.Collections.Generic;

namespace NLog.Internal
{
	/// <summary>
	/// Provides untyped IDictionary interface on top of generic IDictionary.
	/// </summary>
	/// <typeparam name="TKey">The type of the key.</typeparam>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x02000054 RID: 84
	internal class DictionaryAdapter<TKey, TValue> : IDictionary, ICollection, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the DictionaryAdapter class.
		/// </summary>
		/// <param name="implementation">The implementation.</param>
		// Token: 0x06000224 RID: 548 RVA: 0x00007B3E File Offset: 0x00005D3E
		public DictionaryAdapter(IDictionary<TKey, TValue> implementation)
		{
			this.implementation = implementation;
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// An <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.IDictionary" /> object.
		/// </returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00007B4D File Offset: 0x00005D4D
		public ICollection Values
		{
			get
			{
				return new List<TValue>(this.implementation.Values);
			}
		}

		/// <summary>
		/// Gets the number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// The number of elements contained in the <see cref="T:System.Collections.ICollection" />.
		/// </returns>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00007B5F File Offset: 0x00005D5F
		public int Count
		{
			get
			{
				return this.implementation.Count;
			}
		}

		/// <summary>
		/// Gets a value indicating whether access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe).
		/// </summary>
		/// <value></value>
		/// <returns>true if access to the <see cref="T:System.Collections.ICollection" /> is synchronized (thread safe); otherwise, false.
		/// </returns>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000227 RID: 551 RVA: 0x00007B6C File Offset: 0x00005D6C
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.
		/// </returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00007B6F File Offset: 0x00005D6F
		public object SyncRoot
		{
			get
			{
				return this.implementation;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> object has a fixed size.
		/// </summary>
		/// <value></value>
		/// <returns>true if the <see cref="T:System.Collections.IDictionary" /> object has a fixed size; otherwise, false.
		/// </returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000229 RID: 553 RVA: 0x00007B77 File Offset: 0x00005D77
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> object is read-only.
		/// </summary>
		/// <value></value>
		/// <returns>true if the <see cref="T:System.Collections.IDictionary" /> object is read-only; otherwise, false.
		/// </returns>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00007B7A File Offset: 0x00005D7A
		public bool IsReadOnly
		{
			get
			{
				return this.implementation.IsReadOnly;
			}
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.ICollection" /> object containing the keys of the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// An <see cref="T:System.Collections.ICollection" /> object containing the keys of the <see cref="T:System.Collections.IDictionary" /> object.
		/// </returns>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600022B RID: 555 RVA: 0x00007B87 File Offset: 0x00005D87
		public ICollection Keys
		{
			get
			{
				return new List<TKey>(this.implementation.Keys);
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="T:System.Object" /> with the specified key.
		/// </summary>
		/// <param name="key">Dictionary key.</param>
		/// <returns>Value corresponding to key or null if not found</returns>
		// Token: 0x1700006C RID: 108
		public object this[object key]
		{
			get
			{
				TValue tvalue;
				if (this.implementation.TryGetValue((TKey)((object)key), out tvalue))
				{
					return tvalue;
				}
				return null;
			}
			set
			{
				this.implementation[(TKey)((object)key)] = (TValue)((object)value);
			}
		}

		/// <summary>
		/// Adds an element with the provided key and value to the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <param name="key">The <see cref="T:System.Object" /> to use as the key of the element to add.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to use as the value of the element to add.</param>
		// Token: 0x0600022E RID: 558 RVA: 0x00007BDF File Offset: 0x00005DDF
		public void Add(object key, object value)
		{
			this.implementation.Add((TKey)((object)key), (TValue)((object)value));
		}

		/// <summary>
		/// Removes all elements from the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		// Token: 0x0600022F RID: 559 RVA: 0x00007BF8 File Offset: 0x00005DF8
		public void Clear()
		{
			this.implementation.Clear();
		}

		/// <summary>
		/// Determines whether the <see cref="T:System.Collections.IDictionary" /> object contains an element with the specified key.
		/// </summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.IDictionary" /> object.</param>
		/// <returns>
		/// True if the <see cref="T:System.Collections.IDictionary" /> contains an element with the key; otherwise, false.
		/// </returns>
		// Token: 0x06000230 RID: 560 RVA: 0x00007C05 File Offset: 0x00005E05
		public bool Contains(object key)
		{
			return this.implementation.ContainsKey((TKey)((object)key));
		}

		/// <summary>
		/// Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.IDictionary" /> object.
		/// </returns>
		// Token: 0x06000231 RID: 561 RVA: 0x00007C18 File Offset: 0x00005E18
		public IDictionaryEnumerator GetEnumerator()
		{
			return new DictionaryAdapter<TKey, TValue>.MyEnumerator(this.implementation.GetEnumerator());
		}

		/// <summary>
		/// Removes the element with the specified key from the <see cref="T:System.Collections.IDictionary" /> object.
		/// </summary>
		/// <param name="key">The key of the element to remove.</param>
		// Token: 0x06000232 RID: 562 RVA: 0x00007C2A File Offset: 0x00005E2A
		public void Remove(object key)
		{
			this.implementation.Remove((TKey)((object)key));
		}

		/// <summary>
		/// Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.
		/// </summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000233 RID: 563 RVA: 0x00007C3E File Offset: 0x00005E3E
		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
		/// </returns>
		// Token: 0x06000234 RID: 564 RVA: 0x00007C45 File Offset: 0x00005E45
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040000A1 RID: 161
		private readonly IDictionary<TKey, TValue> implementation;

		/// <summary>
		/// Wrapper IDictionaryEnumerator.
		/// </summary>
		// Token: 0x02000055 RID: 85
		private class MyEnumerator : IDictionaryEnumerator, IEnumerator
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:NLog.Internal.DictionaryAdapter`2.MyEnumerator" /> class.
			/// </summary>
			/// <param name="wrapped">The wrapped.</param>
			// Token: 0x06000235 RID: 565 RVA: 0x00007C4D File Offset: 0x00005E4D
			public MyEnumerator(IEnumerator<KeyValuePair<TKey, TValue>> wrapped)
			{
				this.wrapped = wrapped;
			}

			/// <summary>
			/// Gets both the key and the value of the current dictionary entry.
			/// </summary>
			/// <value></value>
			/// <returns>
			/// A <see cref="T:System.Collections.DictionaryEntry" /> containing both the key and the value of the current dictionary entry.
			/// </returns>
			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000236 RID: 566 RVA: 0x00007C5C File Offset: 0x00005E5C
			public DictionaryEntry Entry
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.wrapped.Current;
					object key = keyValuePair.Key;
					KeyValuePair<TKey, TValue> keyValuePair2 = this.wrapped.Current;
					return new DictionaryEntry(key, keyValuePair2.Value);
				}
			}

			/// <summary>
			/// Gets the key of the current dictionary entry.
			/// </summary>
			/// <value></value>
			/// <returns>
			/// The key of the current element of the enumeration.
			/// </returns>
			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000237 RID: 567 RVA: 0x00007CA0 File Offset: 0x00005EA0
			public object Key
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.wrapped.Current;
					return keyValuePair.Key;
				}
			}

			/// <summary>
			/// Gets the value of the current dictionary entry.
			/// </summary>
			/// <value></value>
			/// <returns>
			/// The value of the current element of the enumeration.
			/// </returns>
			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000238 RID: 568 RVA: 0x00007CC8 File Offset: 0x00005EC8
			public object Value
			{
				get
				{
					KeyValuePair<TKey, TValue> keyValuePair = this.wrapped.Current;
					return keyValuePair.Value;
				}
			}

			/// <summary>
			/// Gets the current element in the collection.
			/// </summary>
			/// <value></value>
			/// <returns>
			/// The current element in the collection.
			/// </returns>
			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000239 RID: 569 RVA: 0x00007CED File Offset: 0x00005EED
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			/// <summary>
			/// Advances the enumerator to the next element of the collection.
			/// </summary>
			/// <returns>
			/// True if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the collection.
			/// </returns>
			// Token: 0x0600023A RID: 570 RVA: 0x00007CFA File Offset: 0x00005EFA
			public bool MoveNext()
			{
				return this.wrapped.MoveNext();
			}

			/// <summary>
			/// Sets the enumerator to its initial position, which is before the first element in the collection.
			/// </summary>
			// Token: 0x0600023B RID: 571 RVA: 0x00007D07 File Offset: 0x00005F07
			public void Reset()
			{
				this.wrapped.Reset();
			}

			// Token: 0x040000A2 RID: 162
			private IEnumerator<KeyValuePair<TKey, TValue>> wrapped;
		}
	}
}
