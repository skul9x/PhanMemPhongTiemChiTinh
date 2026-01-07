using System;
using System.Collections;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x02000054 RID: 84
	public class JanusSortFieldCollectionBase : JanusCollectionBase, IJanusSortFieldCollection, IEnumerable
	{
		// Token: 0x06000690 RID: 1680 RVA: 0x00013884 File Offset: 0x00012884
		internal static JanusSortFieldCollectionBase a(JanusTableBase A_0)
		{
			return new JanusSortFieldCollectionBase
			{
				owner = A_0
			};
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001389F File Offset: 0x0001289F
		private JanusSortFieldCollectionBase() : base(null)
		{
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000138A8 File Offset: 0x000128A8
		protected JanusSortFieldCollectionBase(JanusTableBase table) : base(table)
		{
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x000138B1 File Offset: 0x000128B1
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)this.owner;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000138BE File Offset: 0x000128BE
		protected int BaseAdd(JanusSortFieldBase sortField)
		{
			return base.List.Add(sortField);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x000138CC File Offset: 0x000128CC
		protected JanusSortFieldBase BaseGet(int index)
		{
			return (JanusSortFieldBase)base.List[index];
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x000138E0 File Offset: 0x000128E0
		protected JanusSortFieldBase BaseGet(JanusFieldBase field)
		{
			foreach (object obj in this)
			{
				IJanusSortField janusSortField = (IJanusSortField)obj;
				if (janusSortField.Field == field)
				{
					return (JanusSortFieldBase)janusSortField;
				}
			}
			return null;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00013944 File Offset: 0x00012944
		protected int BaseIndexOf(string fieldKey)
		{
			if (fieldKey == null || fieldKey.Length == 0)
			{
				return -1;
			}
			for (int i = 0; i < base.Count; i++)
			{
				IJanusSortField janusSortField = this.BaseGet(i);
				if (janusSortField.Field != null)
				{
					IJanusField field = janusSortField.Field;
					if (string.Compare(field.Key, fieldKey, true, CultureInfo.InvariantCulture) == 0)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x000139A0 File Offset: 0x000129A0
		protected JanusSortFieldBase BaseGet(string fieldKey)
		{
			int num = this.BaseIndexOf(fieldKey);
			if (num == -1)
			{
				return null;
			}
			return this.BaseGet(num);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x000139C2 File Offset: 0x000129C2
		protected void BaseRemove(JanusSortFieldBase sortField)
		{
			base.List.Remove(sortField);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000139D0 File Offset: 0x000129D0
		protected void BaseRemove(string fieldKey)
		{
			int index = this.BaseIndexOf(fieldKey);
			base.List.RemoveAt(index);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x000139F1 File Offset: 0x000129F1
		protected void BaseRemoveAt(int index)
		{
			base.List.RemoveAt(index);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00013A00 File Offset: 0x00012A00
		protected override bool OnInsert(int index, object value)
		{
			JanusSortFieldBase janusSortFieldBase = (JanusSortFieldBase)value;
			if (janusSortFieldBase.a() != null)
			{
				throw new InvalidOperationException(this.GetErrorMessage(4));
			}
			IJanusSortField janusSortField = janusSortFieldBase;
			if (janusSortField.Field == null)
			{
				throw new ArgumentException(this.GetErrorMessage(11));
			}
			if (janusSortField.Field.Table != this.BaseTable)
			{
				throw new InvalidOperationException(this.GetErrorMessage(12));
			}
			return base.OnInsert(index, value);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00013A6C File Offset: 0x00012A6C
		protected override string GetErrorMessage(int errorCode)
		{
			if (errorCode == 4)
			{
				return global::a.a("ᒬᓊᓗᓗᓘᓝᒉᓊᓍᓍᒉᓊᒉᓜᓘᓛᓝᒉᓏᓒᓎᓕᓍᒉᓠᓑᓎᓗᒉᓒᓝᒉᓒᓜᒉᓘᓠᓗᓎᓍᒉᓋᓢᒉᓊᓗᓘᓝᓑᓎᓛᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗᑳᑶᑳᒻᓎᓖᓘᓟᓎᒉᓝᓑᓎᒉᓏᓒᓎᓕᓍᒉᓏᓛᓘᓖᒉᓒᓝᓜᒉᓘᓠᓗᓎᓛᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓊᓗᓍᒉᓝᓛᓢᒉᓊᓐᓊᓒᓗᒗ");
			}
			switch (errorCode)
			{
			case 11:
				return global::a.a("ᒯᓒᓎᓕᓍᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓙᓎᓌᓒᓏᓒᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᒼᓘᓛᓝᒯᓒᓎᓕᓍᒉᓋᓎᓏᓘᓛᓎᒉᓊᓍᓍᓒᓗᓐᒉᓒᓝᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
			case 12:
				return global::a.a("ᒽᓑᓎᒉᒯᓒᓎᓕᓍᒉᓜᓙᓎᓌᓒᓏᓒᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᒼᓘᓛᓝᒯᓒᓎᓕᓍᒉᓋᓎᓒᓗᓐᒉᓊᓍᓍᓎᓍᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓋᓎᓕᓘᓗᓐᓜᒗ");
			default:
				return base.GetErrorMessage(errorCode);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00013ABA File Offset: 0x00012ABA
		IJanusTable IJanusSortFieldCollection.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x170001E0 RID: 480
		IJanusSortField IJanusSortFieldCollection.this[int index]
		{
			get
			{
				return (IJanusSortField)base.List[index];
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00013AD5 File Offset: 0x00012AD5
		int IJanusSortFieldCollection.Add(IJanusSortField sortField)
		{
			return this.BaseAdd((JanusSortFieldBase)sortField);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00013AE3 File Offset: 0x00012AE3
		void IJanusSortFieldCollection.Clear()
		{
			base.Clear();
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00013AEB File Offset: 0x00012AEB
		void IJanusSortFieldCollection.Remove(IJanusSortField sortField)
		{
			this.BaseRemove((JanusSortFieldBase)sortField);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00013AF9 File Offset: 0x00012AF9
		void IJanusSortFieldCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}

		// Token: 0x0400018C RID: 396
		protected const int ErrorCodeFieldNotSet = 11;

		// Token: 0x0400018D RID: 397
		protected const int ErrorCodeFieldNotInTable = 12;
	}
}
