using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;

namespace log4net.Util
{
	// Token: 0x0200006D RID: 109
	[Serializable]
	public class ReadOnlyPropertiesDictionary : ISerializable, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x00008AFC File Offset: 0x00007AFC
		public ReadOnlyPropertiesDictionary()
		{
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00008B10 File Offset: 0x00007B10
		public ReadOnlyPropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary)
		{
			foreach (object obj in ((IEnumerable)propertiesDictionary))
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.InnerHashtable.Add(dictionaryEntry.Key, dictionaryEntry.Value);
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00008B88 File Offset: 0x00007B88
		protected ReadOnlyPropertiesDictionary(SerializationInfo info, StreamingContext context)
		{
			foreach (SerializationEntry serializationEntry in info)
			{
				this.InnerHashtable[XmlConvert.DecodeName(serializationEntry.Name)] = serializationEntry.Value;
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00008BDC File Offset: 0x00007BDC
		public string[] GetKeys()
		{
			string[] array = new string[this.InnerHashtable.Count];
			this.InnerHashtable.Keys.CopyTo(array, 0);
			return array;
		}

		// Token: 0x170000A1 RID: 161
		public virtual object this[string key]
		{
			get
			{
				return this.InnerHashtable[key];
			}
			set
			{
				throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00008C27 File Offset: 0x00007C27
		public bool Contains(string key)
		{
			return this.InnerHashtable.Contains(key);
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00008C35 File Offset: 0x00007C35
		protected Hashtable InnerHashtable
		{
			get
			{
				return this.m_hashtable;
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00008C40 File Offset: 0x00007C40
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			foreach (object obj in this.InnerHashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = dictionaryEntry.Key as string;
				object value = dictionaryEntry.Value;
				if (text != null && value != null && value.GetType().IsSerializable)
				{
					info.AddValue(XmlConvert.EncodeLocalName(text), value);
				}
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00008CCC File Offset: 0x00007CCC
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return this.InnerHashtable.GetEnumerator();
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00008CD9 File Offset: 0x00007CD9
		void IDictionary.Remove(object key)
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00008CE5 File Offset: 0x00007CE5
		bool IDictionary.Contains(object key)
		{
			return this.InnerHashtable.Contains(key);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00008CF3 File Offset: 0x00007CF3
		public virtual void Clear()
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00008CFF File Offset: 0x00007CFF
		void IDictionary.Add(object key, object value)
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00008D0B File Offset: 0x00007D0B
		bool IDictionary.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A4 RID: 164
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string");
				}
				return this.InnerHashtable[key];
			}
			set
			{
				throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00008D3B File Offset: 0x00007D3B
		ICollection IDictionary.Values
		{
			get
			{
				return this.InnerHashtable.Values;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00008D48 File Offset: 0x00007D48
		ICollection IDictionary.Keys
		{
			get
			{
				return this.InnerHashtable.Keys;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00008D55 File Offset: 0x00007D55
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this.InnerHashtable.IsFixedSize;
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00008D62 File Offset: 0x00007D62
		void ICollection.CopyTo(Array array, int index)
		{
			this.InnerHashtable.CopyTo(array, index);
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00008D71 File Offset: 0x00007D71
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerHashtable.IsSynchronized;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00008D7E File Offset: 0x00007D7E
		public int Count
		{
			get
			{
				return this.InnerHashtable.Count;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00008D8B File Offset: 0x00007D8B
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerHashtable.SyncRoot;
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00008D98 File Offset: 0x00007D98
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this.InnerHashtable).GetEnumerator();
		}

		// Token: 0x040000E9 RID: 233
		private Hashtable m_hashtable = new Hashtable();
	}
}
