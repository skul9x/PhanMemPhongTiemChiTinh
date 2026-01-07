using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x0200006E RID: 110
	public class JanusConditionCollectionBase : JanusCollectionBase, IJanusConditionCollection, IEnumerable
	{
		// Token: 0x06000830 RID: 2096 RVA: 0x00016EF0 File Offset: 0x00015EF0
		internal static JanusConditionCollectionBase a(JanusConditionBase A_0)
		{
			return new JanusConditionCollectionBase
			{
				owner = A_0
			};
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00016F0B File Offset: 0x00015F0B
		private JanusConditionCollectionBase() : base(null)
		{
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00016F14 File Offset: 0x00015F14
		protected JanusConditionCollectionBase(JanusConditionBase owner) : base(owner)
		{
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00016F1D File Offset: 0x00015F1D
		protected int BaseAdd(JanusConditionBase condition)
		{
			return base.List.Add(condition);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00016F2C File Offset: 0x00015F2C
		internal void a(JanusConditionBase A_1)
		{
			if (((IJanusCondition)A_1).LogicalOperator == LogicalOperator.None)
			{
				((IJanusCondition)A_1).LogicalOperator = LogicalOperator.And;
			}
			base.List.Add(A_1);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00016F58 File Offset: 0x00015F58
		internal void a(LogicalOperator A_1, JanusConditionBase A_2)
		{
			((IJanusCondition)A_2).LogicalOperator = A_1;
			this.a(A_2);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00016F75 File Offset: 0x00015F75
		internal void b(JanusConditionBase A_1)
		{
			base.List.Remove(A_1);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00016F83 File Offset: 0x00015F83
		protected JanusConditionBase BaseGet(int index)
		{
			return (JanusConditionBase)base.List[index];
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00016F96 File Offset: 0x00015F96
		protected override bool OnInsert(int index, object value)
		{
			if (!(value is JanusConditionBase))
			{
				throw new ArgumentException(global::a.a("ᒸᓗᓕᓢᒉᒳᓊᓗᓞᓜᒬᓘᓗᓍᓒᓝᓒᓘᓗᒫᓊᓜᓎᒉᓘᓋᓓᓎᓌᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
			return base.OnInsert(index, value);
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00016FB8 File Offset: 0x00015FB8
		int IJanusConditionCollection.Count
		{
			get
			{
				return base.Count;
			}
		}

		// Token: 0x17000240 RID: 576
		IJanusCondition IJanusConditionCollection.this[int index]
		{
			get
			{
				return this.BaseGet(index);
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00016FCC File Offset: 0x00015FCC
		internal void a(JanusConditionCollectionBase A_1)
		{
			foreach (object obj in A_1)
			{
				JanusConditionBase janusConditionBase = (JanusConditionBase)obj;
				JanusConditionBase condition = (JanusConditionBase)((ICloneable)janusConditionBase).Clone();
				this.BaseAdd(condition);
			}
		}
	}
}
