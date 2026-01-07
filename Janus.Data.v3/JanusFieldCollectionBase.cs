using System;
using System.Collections;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x0200006A RID: 106
	public class JanusFieldCollectionBase : JanusCollectionBase, IJanusFieldCollection, IEnumerable
	{
		// Token: 0x060007E6 RID: 2022 RVA: 0x0001696C File Offset: 0x0001596C
		internal static JanusFieldCollectionBase a(JanusTableBase A_0)
		{
			return new JanusFieldCollectionBase
			{
				owner = A_0
			};
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00016987 File Offset: 0x00015987
		private JanusFieldCollectionBase() : base(null)
		{
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00016990 File Offset: 0x00015990
		protected JanusFieldCollectionBase(JanusTableBase table) : base(table)
		{
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00016999 File Offset: 0x00015999
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)base.a();
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x000169A6 File Offset: 0x000159A6
		protected void BaseInsert(int index, JanusFieldBase field)
		{
			base.List.Insert(index, field);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x000169B5 File Offset: 0x000159B5
		protected int BaseAdd(JanusFieldBase field)
		{
			return base.List.Add(field);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x000169C3 File Offset: 0x000159C3
		protected JanusFieldBase BaseGet(int index)
		{
			return (JanusFieldBase)base.List[index];
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000169D8 File Offset: 0x000159D8
		protected int BaseIndexOf(string key)
		{
			if (key == null || key.Length == 0)
			{
				return -1;
			}
			for (int i = 0; i < base.Count; i++)
			{
				IJanusField janusField = this.BaseGet(i);
				if (string.Compare(janusField.Key, key, true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00016A22 File Offset: 0x00015A22
		protected int BaseIndexOf(JanusFieldBase field)
		{
			return base.List.IndexOf(field);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00016A30 File Offset: 0x00015A30
		protected bool BaseContains(string key)
		{
			return this.BaseIndexOf(key) != -1;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00016A3F File Offset: 0x00015A3F
		protected bool BaseContains(JanusFieldBase field)
		{
			return base.List.Contains(field);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00016A50 File Offset: 0x00015A50
		protected JanusFieldBase BaseGet(string key)
		{
			int num = this.BaseIndexOf(key);
			if (num == -1)
			{
				return null;
			}
			return this.BaseGet(num);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00016A72 File Offset: 0x00015A72
		protected void BaseRemove(JanusFieldBase field)
		{
			base.List.Remove(field);
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00016A80 File Offset: 0x00015A80
		protected void BaseRemove(string key)
		{
			base.List.Remove(this.BaseGet(key));
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00016A94 File Offset: 0x00015A94
		protected void BaseRemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00016AA2 File Offset: 0x00015AA2
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.BaseTable.c = true;
			this.BaseTable.a(null);
			this.BaseTable.c = false;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00016ACE File Offset: 0x00015ACE
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.BaseTable.b((JanusFieldBase)value);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00016AE9 File Offset: 0x00015AE9
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			this.BaseTable.a((JanusFieldBase)value);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00016B04 File Offset: 0x00015B04
		int IJanusFieldCollection.Add(IJanusField field)
		{
			return this.BaseAdd((JanusFieldBase)field);
		}

		// Token: 0x17000232 RID: 562
		IJanusField IJanusFieldCollection.this[int index]
		{
			get
			{
				return (IJanusField)base.List[index];
			}
		}

		// Token: 0x17000233 RID: 563
		IJanusField IJanusFieldCollection.this[string key]
		{
			get
			{
				return this.BaseGet(key);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x00016B2E File Offset: 0x00015B2E
		IJanusTable IJanusFieldCollection.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00016B36 File Offset: 0x00015B36
		void IJanusFieldCollection.Insert(int index, IJanusField field)
		{
			this.BaseInsert(index, (JanusFieldBase)field);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00016B45 File Offset: 0x00015B45
		void IJanusFieldCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00016B4E File Offset: 0x00015B4E
		void IJanusFieldCollection.Remove(IJanusField field)
		{
			this.BaseRemove((JanusFieldBase)field);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00016B5C File Offset: 0x00015B5C
		void IJanusFieldCollection.Remove(string key)
		{
			this.BaseRemove(key);
		}
	}
}
