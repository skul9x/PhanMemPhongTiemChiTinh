using System;
using System.Collections.Generic;

namespace MySql.Data.Common
{
	// Token: 0x0200005B RID: 91
	internal class Cache<KeyType, ValueType>
	{
		// Token: 0x06000483 RID: 1155 RVA: 0x0001B4AA File Offset: 0x0001A4AA
		public Cache(int initialCapacity, int capacity)
		{
			this._capacity = capacity;
			this._contents = new Dictionary<KeyType, ValueType>(initialCapacity);
			if (capacity > 0)
			{
				this._keyQ = new Queue<KeyType>(initialCapacity);
			}
		}

		// Token: 0x17000128 RID: 296
		public ValueType this[KeyType key]
		{
			get
			{
				ValueType result;
				if (this._contents.TryGetValue(key, out result))
				{
					return result;
				}
				return default(ValueType);
			}
			set
			{
				this.InternalAdd(key, value);
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001B50A File Offset: 0x0001A50A
		public void Add(KeyType key, ValueType value)
		{
			this.InternalAdd(key, value);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001B514 File Offset: 0x0001A514
		private void InternalAdd(KeyType key, ValueType value)
		{
			if (!this._contents.ContainsKey(key) && this._capacity > 0)
			{
				this._keyQ.Enqueue(key);
				if (this._keyQ.Count > this._capacity)
				{
					this._contents.Remove(this._keyQ.Dequeue());
				}
			}
			this._contents[key] = value;
		}

		// Token: 0x040002FC RID: 764
		private int _capacity;

		// Token: 0x040002FD RID: 765
		private Queue<KeyType> _keyQ;

		// Token: 0x040002FE RID: 766
		private Dictionary<KeyType, ValueType> _contents;
	}
}
