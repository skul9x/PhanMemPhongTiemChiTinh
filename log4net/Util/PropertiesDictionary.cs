using System;
using System.Collections;
using System.Runtime.Serialization;

namespace log4net.Util
{
	// Token: 0x020000E6 RID: 230
	[Serializable]
	public sealed class PropertiesDictionary : ReadOnlyPropertiesDictionary, ISerializable, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x0001444F File Offset: 0x0001344F
		public PropertiesDictionary()
		{
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00014457 File Offset: 0x00013457
		public PropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary) : base(propertiesDictionary)
		{
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00014460 File Offset: 0x00013460
		private PropertiesDictionary(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x17000163 RID: 355
		public override object this[string key]
		{
			get
			{
				return base.InnerHashtable[key];
			}
			set
			{
				base.InnerHashtable[key] = value;
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00014487 File Offset: 0x00013487
		public void Remove(string key)
		{
			base.InnerHashtable.Remove(key);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00014495 File Offset: 0x00013495
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return base.InnerHashtable.GetEnumerator();
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000144A2 File Offset: 0x000134A2
		void IDictionary.Remove(object key)
		{
			base.InnerHashtable.Remove(key);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x000144B0 File Offset: 0x000134B0
		bool IDictionary.Contains(object key)
		{
			return base.InnerHashtable.Contains(key);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000144BE File Offset: 0x000134BE
		public override void Clear()
		{
			base.InnerHashtable.Clear();
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000144CB File Offset: 0x000134CB
		void IDictionary.Add(object key, object value)
		{
			if (!(key is string))
			{
				throw new ArgumentException("key must be a string", "key");
			}
			base.InnerHashtable.Add(key, value);
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x000144F2 File Offset: 0x000134F2
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000165 RID: 357
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string", "key");
				}
				return base.InnerHashtable[key];
			}
			set
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string", "key");
				}
				base.InnerHashtable[key] = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00014542 File Offset: 0x00013542
		ICollection IDictionary.Values
		{
			get
			{
				return base.InnerHashtable.Values;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0001454F File Offset: 0x0001354F
		ICollection IDictionary.Keys
		{
			get
			{
				return base.InnerHashtable.Keys;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0001455C File Offset: 0x0001355C
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0001455F File Offset: 0x0001355F
		void ICollection.CopyTo(Array array, int index)
		{
			base.InnerHashtable.CopyTo(array, index);
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0001456E File Offset: 0x0001356E
		bool ICollection.IsSynchronized
		{
			get
			{
				return base.InnerHashtable.IsSynchronized;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0001457B File Offset: 0x0001357B
		object ICollection.SyncRoot
		{
			get
			{
				return base.InnerHashtable.SyncRoot;
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00014588 File Offset: 0x00013588
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)base.InnerHashtable).GetEnumerator();
		}
	}
}
