using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public sealed class EmptyDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00002781 File Offset: 0x00001781
		private EmptyDictionary()
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002789 File Offset: 0x00001789
		public static EmptyDictionary Instance
		{
			get
			{
				return EmptyDictionary.s_instance;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002790 File Offset: 0x00001790
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002792 File Offset: 0x00001792
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002795 File Offset: 0x00001795
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002798 File Offset: 0x00001798
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000279B File Offset: 0x0000179B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return NullEnumerator.Instance;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000027A2 File Offset: 0x000017A2
		public void Add(object key, object value)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000027A9 File Offset: 0x000017A9
		public void Clear()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000027B0 File Offset: 0x000017B0
		public bool Contains(object key)
		{
			return false;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000027B3 File Offset: 0x000017B3
		public IDictionaryEnumerator GetEnumerator()
		{
			return NullDictionaryEnumerator.Instance;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000027BA File Offset: 0x000017BA
		public void Remove(object key)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000027C1 File Offset: 0x000017C1
		public bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000027C4 File Offset: 0x000017C4
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000027C7 File Offset: 0x000017C7
		public ICollection Keys
		{
			get
			{
				return EmptyCollection.Instance;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000027CE File Offset: 0x000017CE
		public ICollection Values
		{
			get
			{
				return EmptyCollection.Instance;
			}
		}

		// Token: 0x17000013 RID: 19
		public object this[object key]
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000012 RID: 18
		private static readonly EmptyDictionary s_instance = new EmptyDictionary();
	}
}
