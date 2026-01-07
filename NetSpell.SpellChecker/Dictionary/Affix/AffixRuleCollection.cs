using System;
using System.Collections;

namespace NetSpell.SpellChecker.Dictionary.Affix
{
	// Token: 0x02000010 RID: 16
	public class AffixRuleCollection : IDictionary, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00005358 File Offset: 0x00004358
		public AffixRuleCollection()
		{
			this.innerHash = new Hashtable();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005378 File Offset: 0x00004378
		public AffixRuleCollection(AffixRuleCollection original)
		{
			this.innerHash = new Hashtable(original.innerHash);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000539C File Offset: 0x0000439C
		public AffixRuleCollection(IDictionary dictionary)
		{
			this.innerHash = new Hashtable(dictionary);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000053BC File Offset: 0x000043BC
		public AffixRuleCollection(int capacity)
		{
			this.innerHash = new Hashtable(capacity);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000053DC File Offset: 0x000043DC
		public AffixRuleCollection(IDictionary dictionary, float loadFactor)
		{
			this.innerHash = new Hashtable(dictionary, loadFactor);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000053FC File Offset: 0x000043FC
		public AffixRuleCollection(IHashCodeProvider codeProvider, IComparer comparer)
		{
			this.innerHash = new Hashtable(codeProvider, comparer);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000541C File Offset: 0x0000441C
		public AffixRuleCollection(int capacity, int loadFactor)
		{
			this.innerHash = new Hashtable(capacity, (float)loadFactor);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005440 File Offset: 0x00004440
		public AffixRuleCollection(IDictionary dictionary, IHashCodeProvider codeProvider, IComparer comparer)
		{
			this.innerHash = new Hashtable(dictionary, codeProvider, comparer);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005464 File Offset: 0x00004464
		public AffixRuleCollection(int capacity, IHashCodeProvider codeProvider, IComparer comparer)
		{
			this.innerHash = new Hashtable(capacity, codeProvider, comparer);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005488 File Offset: 0x00004488
		public AffixRuleCollection(IDictionary dictionary, float loadFactor, IHashCodeProvider codeProvider, IComparer comparer)
		{
			this.innerHash = new Hashtable(dictionary, loadFactor, codeProvider, comparer);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000054AC File Offset: 0x000044AC
		public AffixRuleCollection(int capacity, float loadFactor, IHashCodeProvider codeProvider, IComparer comparer)
		{
			this.innerHash = new Hashtable(capacity, loadFactor, codeProvider, comparer);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000054D0 File Offset: 0x000044D0
		public AffixRuleEnumerator GetEnumerator()
		{
			return new AffixRuleEnumerator(this);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000054E4 File Offset: 0x000044E4
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new AffixRuleEnumerator(this);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000054F8 File Offset: 0x000044F8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000550C File Offset: 0x0000450C
		public void Remove(string key)
		{
			this.innerHash.Remove(key);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005528 File Offset: 0x00004528
		void IDictionary.Remove(object key)
		{
			this.Remove((string)key);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005544 File Offset: 0x00004544
		public bool Contains(string key)
		{
			return this.innerHash.Contains(key);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005560 File Offset: 0x00004560
		bool IDictionary.Contains(object key)
		{
			return this.Contains((string)key);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000557C File Offset: 0x0000457C
		public void Clear()
		{
			this.innerHash.Clear();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005594 File Offset: 0x00004594
		public void Add(string key, AffixRule value)
		{
			this.innerHash.Add(key, value);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000055B0 File Offset: 0x000045B0
		void IDictionary.Add(object key, object value)
		{
			this.Add((string)key, (AffixRule)value);
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000055D0 File Offset: 0x000045D0
		public bool IsReadOnly
		{
			get
			{
				return this.innerHash.IsReadOnly;
			}
		}

		// Token: 0x17000029 RID: 41
		public AffixRule this[string key]
		{
			get
			{
				return (AffixRule)this.innerHash[key];
			}
			set
			{
				this.innerHash[key] = value;
			}
		}

		// Token: 0x1700002A RID: 42
		object IDictionary.this[object key]
		{
			get
			{
				return this[(string)key];
			}
			set
			{
				this[(string)key] = (AffixRule)value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005660 File Offset: 0x00004660
		public ICollection Values
		{
			get
			{
				return this.innerHash.Values;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005678 File Offset: 0x00004678
		public ICollection Keys
		{
			get
			{
				return this.innerHash.Keys;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005690 File Offset: 0x00004690
		public bool IsFixedSize
		{
			get
			{
				return this.innerHash.IsFixedSize;
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000056A8 File Offset: 0x000046A8
		public void CopyTo(Array array, int index)
		{
			this.innerHash.CopyTo(array, index);
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000056C4 File Offset: 0x000046C4
		public bool IsSynchronized
		{
			get
			{
				return this.innerHash.IsSynchronized;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000056DC File Offset: 0x000046DC
		public int Count
		{
			get
			{
				return this.innerHash.Count;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000056F4 File Offset: 0x000046F4
		public object SyncRoot
		{
			get
			{
				return this.innerHash.SyncRoot;
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000570C File Offset: 0x0000470C
		public AffixRuleCollection Clone()
		{
			return new AffixRuleCollection
			{
				innerHash = (Hashtable)this.innerHash.Clone()
			};
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005738 File Offset: 0x00004738
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000574C File Offset: 0x0000474C
		public bool ContainsKey(string key)
		{
			return this.innerHash.ContainsKey(key);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005768 File Offset: 0x00004768
		public bool ContainsValue(AffixRule value)
		{
			return this.innerHash.ContainsValue(value);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005784 File Offset: 0x00004784
		public static AffixRuleCollection Synchronized(AffixRuleCollection nonSync)
		{
			return new AffixRuleCollection
			{
				innerHash = Hashtable.Synchronized(nonSync.innerHash)
			};
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000057AC File Offset: 0x000047AC
		internal Hashtable InnerHash
		{
			get
			{
				return this.innerHash;
			}
		}

		// Token: 0x04000038 RID: 56
		protected Hashtable innerHash;
	}
}
