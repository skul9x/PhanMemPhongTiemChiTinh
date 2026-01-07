using System;
using System.Collections;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x0200006C RID: 108
	public class JanusStoredFilterCollectionBase : JanusCollectionBase, IJanusStoredFilterCollection, IEnumerable
	{
		// Token: 0x06000817 RID: 2071 RVA: 0x00016D48 File Offset: 0x00015D48
		internal static JanusStoredFilterCollectionBase a(JanusTableBase A_0)
		{
			return new JanusStoredFilterCollectionBase
			{
				owner = A_0
			};
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00016D63 File Offset: 0x00015D63
		private JanusStoredFilterCollectionBase() : base(null)
		{
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00016D6C File Offset: 0x00015D6C
		protected JanusStoredFilterCollectionBase(JanusTableBase table) : base(table)
		{
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x00016D75 File Offset: 0x00015D75
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)base.a();
			}
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00016D82 File Offset: 0x00015D82
		protected int BaseAdd(JanusStoredFilterBase storedFilter)
		{
			return base.List.Add(storedFilter);
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00016D90 File Offset: 0x00015D90
		protected JanusStoredFilterBase BaseGet(int index)
		{
			return (JanusStoredFilterBase)base.List[index];
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00016DA4 File Offset: 0x00015DA4
		protected int BaseIndexOf(string key)
		{
			if (key == null || key.Length == 0)
			{
				return -1;
			}
			for (int i = 0; i < base.Count; i++)
			{
				IJanusStoredFilter janusStoredFilter = (IJanusStoredFilter)base.List[i];
				if (string.Compare(janusStoredFilter.Key, key, true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00016DF8 File Offset: 0x00015DF8
		protected int BaseIndexOf(JanusStoredFilterBase storedFilter)
		{
			return base.List.IndexOf(storedFilter);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00016E06 File Offset: 0x00015E06
		protected bool BaseContains(JanusStoredFilterBase storedFilter)
		{
			return base.List.Contains(storedFilter);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00016E14 File Offset: 0x00015E14
		protected bool BaseContains(string key)
		{
			return this.BaseIndexOf(key) != -1;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00016E24 File Offset: 0x00015E24
		protected JanusStoredFilterBase BaseGet(string key)
		{
			int num = this.BaseIndexOf(key);
			if (num == -1)
			{
				return null;
			}
			return this.BaseGet(num);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00016E46 File Offset: 0x00015E46
		protected void BaseRemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00016E54 File Offset: 0x00015E54
		protected void BaseRemove(JanusStoredFilterBase storedFilter)
		{
			base.List.Remove(storedFilter);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00016E64 File Offset: 0x00015E64
		protected void BaseRemove(string key)
		{
			int index = this.BaseIndexOf(key);
			base.List.RemoveAt(index);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00016E85 File Offset: 0x00015E85
		protected void BaseInsert(int index, JanusStoredFilterBase storedFilter)
		{
			base.List.Insert(index, storedFilter);
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00016E94 File Offset: 0x00015E94
		IJanusTable IJanusStoredFilterCollection.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x1700023B RID: 571
		IJanusStoredFilter IJanusStoredFilterCollection.this[int index]
		{
			get
			{
				return (IJanusStoredFilter)base.List[index];
			}
		}

		// Token: 0x1700023C RID: 572
		IJanusStoredFilter IJanusStoredFilterCollection.this[string key]
		{
			get
			{
				return this.BaseGet(key);
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00016EB8 File Offset: 0x00015EB8
		void IJanusStoredFilterCollection.Clear()
		{
			base.Clear();
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00016EC0 File Offset: 0x00015EC0
		int IJanusStoredFilterCollection.Add(IJanusStoredFilter storedFilter)
		{
			return this.BaseAdd((JanusStoredFilterBase)storedFilter);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00016ECE File Offset: 0x00015ECE
		void IJanusStoredFilterCollection.Remove(string key)
		{
			this.BaseRemove(key);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00016ED7 File Offset: 0x00015ED7
		void IJanusStoredFilterCollection.Remove(IJanusStoredFilter storedFilter)
		{
			this.BaseRemove((JanusStoredFilterBase)storedFilter);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00016EE5 File Offset: 0x00015EE5
		void IJanusStoredFilterCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}
	}
}
