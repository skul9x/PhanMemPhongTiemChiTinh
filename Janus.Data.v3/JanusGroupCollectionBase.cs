using System;
using System.Collections;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x02000056 RID: 86
	public class JanusGroupCollectionBase : JanusCollectionBase, IJanusGroupCollection, IEnumerable
	{
		// Token: 0x060006B4 RID: 1716 RVA: 0x00013C9C File Offset: 0x00012C9C
		internal static JanusGroupCollectionBase a(JanusTableBase A_0)
		{
			return new JanusGroupCollectionBase
			{
				owner = A_0
			};
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00013CB7 File Offset: 0x00012CB7
		private JanusGroupCollectionBase() : base(null)
		{
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00013CC0 File Offset: 0x00012CC0
		protected JanusGroupCollectionBase(JanusTableBase table) : base(table)
		{
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00013CC9 File Offset: 0x00012CC9
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)base.a();
			}
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00013CD6 File Offset: 0x00012CD6
		protected int BaseAdd(JanusGroupBase group)
		{
			return base.List.Add(group);
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00013CE4 File Offset: 0x00012CE4
		protected JanusGroupBase BaseGet(int index)
		{
			return (JanusGroupBase)base.List[index];
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00013CF8 File Offset: 0x00012CF8
		public int IndexOf(string fieldKey)
		{
			if (fieldKey == null || fieldKey.Length == 0)
			{
				return -1;
			}
			for (int i = 0; i < base.Count; i++)
			{
				IJanusGroup janusGroup = this.BaseGet(i);
				if (janusGroup.Field != null && string.Compare(janusGroup.Field.Key, fieldKey, true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00013D50 File Offset: 0x00012D50
		protected JanusGroupBase BaseGet(string fieldKey)
		{
			int num = this.IndexOf(fieldKey);
			if (num == -1)
			{
				return null;
			}
			return this.BaseGet(num);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00013D72 File Offset: 0x00012D72
		protected bool BaseContains(JanusGroupBase group)
		{
			return base.List.Contains(group);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00013D80 File Offset: 0x00012D80
		protected int BaseIndexOf(JanusGroupBase group)
		{
			return base.List.IndexOf(group);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00013D8E File Offset: 0x00012D8E
		protected void BaseRemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00013D9C File Offset: 0x00012D9C
		protected void BaseRemove(JanusGroupBase group)
		{
			base.List.Remove(group);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00013DAC File Offset: 0x00012DAC
		protected void BaseRemove(string fieldKey)
		{
			int index = this.IndexOf(fieldKey);
			base.List.RemoveAt(index);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00013DCD File Offset: 0x00012DCD
		protected void BaseInsert(int index, JanusGroupBase group)
		{
			base.List.Insert(index, group);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00013DDC File Offset: 0x00012DDC
		protected override bool OnInsert(int index, object value)
		{
			JanusGroupBase janusGroupBase = (JanusGroupBase)value;
			if (janusGroupBase.a() != null)
			{
				throw new InvalidOperationException(this.GetErrorMessage(4));
			}
			IJanusGroup janusGroup = (IJanusGroup)value;
			if (janusGroup.Field == null && janusGroup.CustomGroup == null && janusGroup.Fields == null)
			{
				throw new ArgumentException(this.GetErrorMessage(11));
			}
			if (janusGroup.Field != null && janusGroup.Field.MultipleValues)
			{
				foreach (object obj in this)
				{
					IJanusGroup janusGroup2 = (IJanusGroup)obj;
					if (janusGroup2.Field != null && janusGroup2.Field.MultipleValues)
					{
						throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓐᓛᓘᓞᓙᒉᓋᓢᒉᓖᓘᓛᓎᒉᓝᓑᓊᓗᒉᓘᓗᓎᒉᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᒉᓏᓒᓎᓕᓍᓜᒉᓊᓝᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᓝᓒᓖᓎᒗ"));
					}
				}
			}
			if (!this.BaseTable.a(janusGroupBase))
			{
				throw new InvalidOperationException(this.GetErrorMessage(12));
			}
			return base.OnInsert(index, value);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00013ED4 File Offset: 0x00012ED4
		protected override string GetErrorMessage(int errorCode)
		{
			if (errorCode == 4)
			{
				return global::a.a("ᒬᓊᓗᓗᓘᓝᒉᓊᓍᓍᒉᓊᒉᓐᓛᓘᓞᓙᒉᓠᓑᓎᓗᒉᓒᓝᒉᓒᓜᒉᓘᓠᓗᓎᓍᒉᓋᓢᒉᓊᓗᓘᓝᓑᓎᓛᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗᑳᑶᑳᒻᓎᓖᓘᓟᓎᒉᓝᓑᓎᒉᓐᓛᓘᓞᓙᒉᓏᓛᓘᓖᒉᓒᓝᓜᒉᓘᓠᓗᓎᓛᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓊᓗᓍᒉᓝᓛᓢᒉᓊᓐᓊᓒᓗᒗ");
			}
			switch (errorCode)
			{
			case 11:
				return global::a.a("ᒯᓒᓎᓕᓍᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓙᓎᓌᓒᓏᓒᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓐᓛᓘᓞᓙᒉᓋᓎᓏᓘᓛᓎᒉᓊᓍᓍᓒᓗᓐᒉᓒᓝᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
			case 12:
				return global::a.a("ᒽᓑᓎᒉᒯᓒᓎᓕᓍᒉᓜᓙᓎᓌᓒᓏᓒᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓐᓛᓘᓞᓙᒉᓋᓎᓒᓗᓐᒉᓊᓍᓍᓎᓍᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓋᓎᓕᓘᓗᓐᓜᒗ");
			default:
				return base.GetErrorMessage(errorCode);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00013F22 File Offset: 0x00012F22
		IJanusTable IJanusGroupCollection.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x170001E9 RID: 489
		IJanusGroup IJanusGroupCollection.this[int index]
		{
			get
			{
				return (IJanusGroup)base.List[index];
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00013F3D File Offset: 0x00012F3D
		int IJanusGroupCollection.Add(IJanusGroup group)
		{
			return this.BaseAdd((JanusGroupBase)group);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00013F4C File Offset: 0x00012F4C
		IJanusGroup IJanusGroupCollection.Add(IJanusField field, SortOrder sortOrder)
		{
			IJanusGroup janusGroup = this.CreateGroup();
			janusGroup.Field = field;
			janusGroup.SortOrder = sortOrder;
			this.BaseAdd((JanusGroupBase)janusGroup);
			return janusGroup;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00013F7C File Offset: 0x00012F7C
		void IJanusGroupCollection.Remove(IJanusGroup group)
		{
			this.BaseRemove((JanusGroupBase)group);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00013F8A File Offset: 0x00012F8A
		void IJanusGroupCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00013F93 File Offset: 0x00012F93
		internal new JanusGroupBase a()
		{
			return this.CreateGroup();
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00013F9B File Offset: 0x00012F9B
		protected virtual JanusGroupBase CreateGroup()
		{
			return JanusGroupBase.a(null);
		}

		// Token: 0x04000193 RID: 403
		protected const int ErrorCodeFieldNotSet = 11;

		// Token: 0x04000194 RID: 404
		protected const int ErrorCodeFieldNotInTable = 12;

		// Token: 0x04000195 RID: 405
		protected const int ErrorCodeGroupCollectionCustom = 20;
	}
}
