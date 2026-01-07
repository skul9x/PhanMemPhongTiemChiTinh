using System;
using System.Collections;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x02000062 RID: 98
	public class JanusGroupTotalCollectionBase : JanusCollectionBase, IJanusGroupTotalCollection, IEnumerable
	{
		// Token: 0x06000790 RID: 1936 RVA: 0x000157F0 File Offset: 0x000147F0
		internal static JanusGroupTotalCollectionBase a(JanusTableBase A_0)
		{
			return new JanusGroupTotalCollectionBase
			{
				owner = A_0
			};
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0001580B File Offset: 0x0001480B
		private JanusGroupTotalCollectionBase() : base(null)
		{
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00015814 File Offset: 0x00014814
		protected JanusGroupTotalCollectionBase(JanusTableBase table) : base(table)
		{
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x0001581D File Offset: 0x0001481D
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)base.a();
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0001582A File Offset: 0x0001482A
		protected int BaseAdd(JanusGroupTotalBase group)
		{
			return base.List.Add(group);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00015838 File Offset: 0x00014838
		protected JanusGroupTotalBase BaseGet(int index)
		{
			return (JanusGroupTotalBase)base.List[index];
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0001584C File Offset: 0x0001484C
		public int IndexOf(string key)
		{
			if (key == null || key.Length == 0)
			{
				return -1;
			}
			for (int i = 0; i < base.Count; i++)
			{
				IJanusGroupTotal janusGroupTotal = this.BaseGet(i);
				if (string.Compare(janusGroupTotal.Key, key, true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00015898 File Offset: 0x00014898
		protected JanusGroupTotalBase BaseGet(string key)
		{
			int num = this.IndexOf(key);
			if (num == -1)
			{
				return null;
			}
			return this.BaseGet(num);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x000158BA File Offset: 0x000148BA
		protected bool BaseContains(JanusGroupTotalBase groupTotal)
		{
			return base.List.Contains(groupTotal);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000158C8 File Offset: 0x000148C8
		protected bool BaseContains(string key)
		{
			return this.BaseIndexOf(key) != -1;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x000158D7 File Offset: 0x000148D7
		protected int BaseIndexOf(JanusGroupTotalBase groupTotal)
		{
			return base.List.IndexOf(groupTotal);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x000158E8 File Offset: 0x000148E8
		protected int BaseIndexOf(string key)
		{
			for (int i = 0; i < base.Count; i++)
			{
				IJanusGroupTotal janusGroupTotal = (IJanusGroupTotal)base.List[i];
				if (string.Compare(janusGroupTotal.Key, key, true) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0001592A File Offset: 0x0001492A
		protected void BaseRemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00015938 File Offset: 0x00014938
		protected void BaseRemove(JanusGroupTotalBase groupTotal)
		{
			base.List.Remove(groupTotal);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00015948 File Offset: 0x00014948
		protected void BaseRemove(string key)
		{
			int index = this.IndexOf(key);
			base.List.RemoveAt(index);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00015969 File Offset: 0x00014969
		protected void BaseInsert(int index, JanusGroupTotalBase groupTotal)
		{
			base.List.Insert(index, groupTotal);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00015978 File Offset: 0x00014978
		protected override bool OnInsert(int index, object value)
		{
			JanusGroupTotalBase janusGroupTotalBase = (JanusGroupTotalBase)value;
			if (janusGroupTotalBase.a() != null)
			{
				throw new InvalidOperationException(this.GetErrorMessage(4));
			}
			return base.OnInsert(index, value);
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x000159A9 File Offset: 0x000149A9
		IJanusTable IJanusGroupTotalCollection.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x1700021A RID: 538
		IJanusGroupTotal IJanusGroupTotalCollection.this[int index]
		{
			get
			{
				return (IJanusGroupTotal)base.List[index];
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x000159C4 File Offset: 0x000149C4
		int IJanusGroupTotalCollection.Add(IJanusGroupTotal groupTotal)
		{
			return this.BaseAdd((JanusGroupTotalBase)groupTotal);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x000159D2 File Offset: 0x000149D2
		void IJanusGroupTotalCollection.Remove(IJanusGroupTotal groupTotal)
		{
			this.BaseRemove((JanusGroupTotalBase)groupTotal);
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x000159E0 File Offset: 0x000149E0
		void IJanusGroupTotalCollection.Remove(string key)
		{
			this.BaseRemove(key);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000159E9 File Offset: 0x000149E9
		void IJanusGroupTotalCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}

		// Token: 0x1700021B RID: 539
		IJanusGroupTotal IJanusGroupTotalCollection.this[string key]
		{
			get
			{
				return this.BaseGet(key);
			}
		}

		// Token: 0x040001BC RID: 444
		protected const int ErrorCodeFieldNotSet = 11;

		// Token: 0x040001BD RID: 445
		protected const int ErrorCodeFieldNotInTable = 12;

		// Token: 0x040001BE RID: 446
		protected const int ErrorCodeGroupCollectionCustom = 20;
	}
}
