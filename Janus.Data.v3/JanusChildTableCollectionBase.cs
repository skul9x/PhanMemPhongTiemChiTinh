using System;
using System.Collections;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x0200006B RID: 107
	public class JanusChildTableCollectionBase : JanusCollectionBase, IJanusChildTableCollection, IEnumerable
	{
		// Token: 0x06000800 RID: 2048 RVA: 0x00016B68 File Offset: 0x00015B68
		internal static JanusChildTableCollectionBase a(JanusTableBase A_0)
		{
			return new JanusChildTableCollectionBase
			{
				owner = A_0
			};
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00016B83 File Offset: 0x00015B83
		private JanusChildTableCollectionBase() : base(null)
		{
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00016B8C File Offset: 0x00015B8C
		protected JanusChildTableCollectionBase(JanusTableBase table) : base(table)
		{
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x00016B95 File Offset: 0x00015B95
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)this.owner;
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00016BA2 File Offset: 0x00015BA2
		protected int BaseAdd(JanusTableBase table)
		{
			return base.List.Add(table);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00016BB0 File Offset: 0x00015BB0
		protected JanusTableBase BaseGet(int index)
		{
			return (JanusTableBase)base.List[index];
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00016BC3 File Offset: 0x00015BC3
		protected int BaseIndexOf(JanusTableBase table)
		{
			return base.List.IndexOf(table);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00016BD4 File Offset: 0x00015BD4
		protected int BaseIndexOf(string key)
		{
			if (key == null || key.Length == 0)
			{
				return -1;
			}
			for (int i = 0; i < base.Count; i++)
			{
				IJanusTable janusTable = this.BaseGet(i);
				if (string.Compare(janusTable.Key, key, true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00016C20 File Offset: 0x00015C20
		protected JanusTableBase BaseGet(string key)
		{
			int num = this.BaseIndexOf(key);
			if (num == -1)
			{
				return null;
			}
			return this.BaseGet(num);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00016C42 File Offset: 0x00015C42
		protected void BaseRemove(JanusTableBase table)
		{
			base.List.Remove(table);
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00016C50 File Offset: 0x00015C50
		protected void BaseRemove(string key)
		{
			int index = this.BaseIndexOf(key);
			base.List.RemoveAt(index);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00016C71 File Offset: 0x00015C71
		protected void BaseRemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00016C7F File Offset: 0x00015C7F
		protected bool BaseContains(string key)
		{
			return this.BaseIndexOf(key) != -1;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00016C8E File Offset: 0x00015C8E
		protected bool BaseContains(JanusTableBase table)
		{
			return base.List.Contains(table);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00016C9C File Offset: 0x00015C9C
		protected override bool OnInsert(int index, object value)
		{
			JanusTableBase janusTableBase = (JanusTableBase)value;
			if (janusTableBase.a() != null)
			{
				throw new InvalidOperationException(this.GetErrorMessage(4));
			}
			return base.OnInsert(index, value);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00016CD0 File Offset: 0x00015CD0
		protected override string GetErrorMessage(int errorCode)
		{
			if (errorCode == 4)
			{
				return global::a.a("ᒬᓊᓗᓗᓘᓝᒉᓊᓍᓍᒉᓊᒉᓝᓊᓋᓕᓎᒉᓠᓑᓎᓗᒉᓒᓝᒉᓒᓜᒉᓘᓠᓗᓎᓍᒉᓋᓢᒉᓊᓗᓘᓝᓑᓎᓛᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗᑳᑶᑳᒻᓎᓖᓘᓟᓎᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒉᓏᓛᓘᓖᒉᓒᓝᓜᒉᓘᓠᓗᓎᓛᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓊᓗᓍᒉᓝᓛᓢᒉᓊᓐᓊᓒᓗᒗ");
			}
			return base.GetErrorMessage(errorCode);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00016CF5 File Offset: 0x00015CF5
		int IJanusChildTableCollection.Add(IJanusTable table)
		{
			return this.BaseAdd((JanusTableBase)table);
		}

		// Token: 0x17000236 RID: 566
		IJanusTable IJanusChildTableCollection.this[int index]
		{
			get
			{
				return (IJanusTable)base.List[index];
			}
		}

		// Token: 0x17000237 RID: 567
		IJanusTable IJanusChildTableCollection.this[string key]
		{
			get
			{
				return this.BaseGet(key);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00016D1F File Offset: 0x00015D1F
		IJanusTable IJanusChildTableCollection.ParentTable
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00016D27 File Offset: 0x00015D27
		void IJanusChildTableCollection.Remove(IJanusTable table)
		{
			this.BaseRemove((JanusTableBase)table);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00016D35 File Offset: 0x00015D35
		void IJanusChildTableCollection.Remove(string key)
		{
			this.BaseRemove(key);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00016D3E File Offset: 0x00015D3E
		void IJanusChildTableCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}
	}
}
