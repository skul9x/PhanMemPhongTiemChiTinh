using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000058 RID: 88
	public class JanusCustomGroupCollectionBase : JanusCollectionBase, IJanusCustomGroupCollection, IEnumerable
	{
		// Token: 0x060006D6 RID: 1750 RVA: 0x00013FA3 File Offset: 0x00012FA3
		internal static JanusCustomGroupCollectionBase a(JanusTableBase A_0)
		{
			return new JanusCustomGroupCollectionBase(A_0);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00013FAB File Offset: 0x00012FAB
		protected JanusCustomGroupCollectionBase(JanusTableBase owner) : base(owner)
		{
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00013FB4 File Offset: 0x00012FB4
		protected int BaseAdd(JanusCustomGroupBase item)
		{
			return base.List.Add(item);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00013FC2 File Offset: 0x00012FC2
		protected void BaseInsert(int index, JanusCustomGroupBase customGroup)
		{
			base.List.Insert(index, customGroup);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00013FD1 File Offset: 0x00012FD1
		protected JanusCustomGroupBase BaseGet(int index)
		{
			return (JanusCustomGroupBase)base.List[index];
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00013FE4 File Offset: 0x00012FE4
		protected JanusCustomGroupBase BaseGet(string key)
		{
			return this.BaseGet(this.BaseIndexOf(key));
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00013FF3 File Offset: 0x00012FF3
		protected void BaseRemove(JanusCustomGroupBase item)
		{
			base.List.Remove(item);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00014004 File Offset: 0x00013004
		protected void BaseRemove(string key)
		{
			int index = this.BaseIndexOf(key);
			this.BaseRemoveAt(index);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00014020 File Offset: 0x00013020
		protected void BaseRemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0001402E File Offset: 0x0001302E
		protected int BaseIndexOf(JanusCustomGroupBase item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001403C File Offset: 0x0001303C
		protected int BaseIndexOf(string key)
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				IJanusCustomGroup janusCustomGroup = (IJanusCustomGroup)base.List[i];
				if (string.Compare(janusCustomGroup.Key, key, true) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00014083 File Offset: 0x00013083
		protected bool BaseContains(string key)
		{
			return this.BaseIndexOf(key) != -1;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00014092 File Offset: 0x00013092
		protected bool BaseContains(JanusCustomGroupBase customGroup)
		{
			return base.List.Contains(customGroup);
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x000140A0 File Offset: 0x000130A0
		int IJanusCustomGroupCollection.Count
		{
			get
			{
				return base.Count;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x000140A8 File Offset: 0x000130A8
		IJanusTable IJanusCustomGroupCollection.Table
		{
			get
			{
				return (IJanusTable)base.a();
			}
		}

		// Token: 0x170001F0 RID: 496
		IJanusCustomGroup IJanusCustomGroupCollection.this[int index]
		{
			get
			{
				return this.BaseGet(index);
			}
		}

		// Token: 0x170001F1 RID: 497
		IJanusCustomGroup IJanusCustomGroupCollection.this[string key]
		{
			get
			{
				return this.BaseGet(key);
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x000140C7 File Offset: 0x000130C7
		int IJanusCustomGroupCollection.Add(IJanusCustomGroup customGroup)
		{
			return this.BaseAdd((JanusCustomGroupBase)customGroup);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x000140D5 File Offset: 0x000130D5
		void IJanusCustomGroupCollection.Remove(IJanusCustomGroup customGroup)
		{
			this.BaseRemove((JanusCustomGroupBase)customGroup);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x000140E3 File Offset: 0x000130E3
		void IJanusCustomGroupCollection.Remove(string key)
		{
			this.BaseRemove(key);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x000140EC File Offset: 0x000130EC
		void IJanusCustomGroupCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x000140F5 File Offset: 0x000130F5
		void IJanusCustomGroupCollection.Insert(int index, IJanusCustomGroup customGroup)
		{
			this.BaseInsert(index, (JanusCustomGroupBase)customGroup);
		}
	}
}
