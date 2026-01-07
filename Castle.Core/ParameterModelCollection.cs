using System;
using System.Collections;
using Castle.Core.Configuration;

namespace Castle.Core
{
	// Token: 0x0200004D RID: 77
	[Serializable]
	public class ParameterModelCollection : IEnumerable
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x0000415C File Offset: 0x0000315C
		public ParameterModelCollection()
		{
			this.dictionary = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00004174 File Offset: 0x00003174
		public void Add(string name, string value)
		{
			this.dictionary.Add(name, new ParameterModel(name, value));
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00004189 File Offset: 0x00003189
		public void Add(string name, IConfiguration configNode)
		{
			this.dictionary.Add(name, new ParameterModel(name, configNode));
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000419E File Offset: 0x0000319E
		public bool Contains(object key)
		{
			return this.dictionary.Contains(key);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000041AC File Offset: 0x000031AC
		public void Add(object key, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000041B3 File Offset: 0x000031B3
		public void Clear()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000041BA File Offset: 0x000031BA
		public void Remove(object key)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001EE RID: 494 RVA: 0x000041C1 File Offset: 0x000031C1
		public ICollection Keys
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001EF RID: 495 RVA: 0x000041C8 File Offset: 0x000031C8
		public ICollection Values
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x000041CF File Offset: 0x000031CF
		public bool IsReadOnly
		{
			get
			{
				return this.dictionary.IsReadOnly;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x000041DC File Offset: 0x000031DC
		public bool IsFixedSize
		{
			get
			{
				return this.dictionary.IsFixedSize;
			}
		}

		// Token: 0x1700007C RID: 124
		public ParameterModel this[object key]
		{
			get
			{
				return (ParameterModel)this.dictionary[key];
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x000041FC File Offset: 0x000031FC
		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00004203 File Offset: 0x00003203
		public int Count
		{
			get
			{
				return this.dictionary.Count;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00004210 File Offset: 0x00003210
		public object SyncRoot
		{
			get
			{
				return this.dictionary.SyncRoot;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000421D File Offset: 0x0000321D
		public bool IsSynchronized
		{
			get
			{
				return this.dictionary.IsSynchronized;
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000422A File Offset: 0x0000322A
		public IEnumerator GetEnumerator()
		{
			return this.dictionary.Values.GetEnumerator();
		}

		// Token: 0x0400006F RID: 111
		private Hashtable dictionary;
	}
}
