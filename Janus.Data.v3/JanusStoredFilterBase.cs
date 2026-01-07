using System;

namespace Janus.Data
{
	// Token: 0x02000051 RID: 81
	public class JanusStoredFilterBase : JanusCollectionElement, IFilterCondition, IConditionOwner, IJanusStoredFilter
	{
		// Token: 0x0600066C RID: 1644 RVA: 0x00013738 File Offset: 0x00012738
		public JanusStoredFilterBase()
		{
			this.a = global::a.a("");
			this.b = global::a.a("");
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00013760 File Offset: 0x00012760
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x00013768 File Offset: 0x00012768
		protected JanusConditionBase BaseFilterCondition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value != null && value.a() != null)
					{
						throw new InvalidOperationException(global::a.a("ᒬᓊᓗᓗᓘᓝᒉᓞᓜᓎᒉᓊᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓊᓜᓜᓘᓌᓒᓊᓝᓎᓍᒉᓠᓒᓝᓑᒉᓊᓗᓘᓝᓑᓎᓛᒉᓜᓝᓘᓛᓎᓍᒉᓏᓒᓕᓝᓎᓛᒉᓘᓛᒉᓊᓜᓜᓒᓐᓗᓎᓍᒉᓊᓜᒉᓏᓒᓕᓝᓎᓛᒉᓒᓗᒉᓊᒉᓝᓊᓋᓕᓎᒗ"));
					}
					if (this.a != null)
					{
						this.a.a(null);
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a(this);
					}
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x000137C8 File Offset: 0x000127C8
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x000137D0 File Offset: 0x000127D0
		protected string BaseKey
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x000137D9 File Offset: 0x000127D9
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x000137E1 File Offset: 0x000127E1
		protected string BaseDescription
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x000137EA File Offset: 0x000127EA
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x000137F2 File Offset: 0x000127F2
		protected object BaseTag
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x000137FB File Offset: 0x000127FB
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)base.CollectionOwner;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00013808 File Offset: 0x00012808
		IJanusCondition IFilterCondition.FilterCondition
		{
			get
			{
				return this.BaseFilterCondition;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00013810 File Offset: 0x00012810
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00013818 File Offset: 0x00012818
		string IJanusStoredFilter.Key
		{
			get
			{
				return this.BaseKey;
			}
			set
			{
				this.BaseKey = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00013821 File Offset: 0x00012821
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x00013829 File Offset: 0x00012829
		object IJanusStoredFilter.Tag
		{
			get
			{
				return this.BaseTag;
			}
			set
			{
				this.BaseTag = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00013832 File Offset: 0x00012832
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x0001383A File Offset: 0x0001283A
		string IJanusStoredFilter.Description
		{
			get
			{
				return this.BaseDescription;
			}
			set
			{
				this.BaseDescription = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00013843 File Offset: 0x00012843
		IJanusTable IJanusStoredFilter.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001384B File Offset: 0x0001284B
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x00013853 File Offset: 0x00012853
		IJanusCondition IJanusStoredFilter.Condition
		{
			get
			{
				return this.BaseFilterCondition;
			}
			set
			{
				this.BaseFilterCondition = (JanusConditionBase)value;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00013861 File Offset: 0x00012861
		IJanusTable IConditionOwner.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00013869 File Offset: 0x00012869
		internal void a(bool A_1)
		{
			this.BaseIsCurrent = A_1;
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00013872 File Offset: 0x00012872
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x0001387A File Offset: 0x0001287A
		protected bool BaseIsCurrent
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000187 RID: 391
		private new JanusConditionBase a;

		// Token: 0x04000188 RID: 392
		private new string a;

		// Token: 0x04000189 RID: 393
		private string b;

		// Token: 0x0400018A RID: 394
		private new object a;

		// Token: 0x0400018B RID: 395
		private new bool a;
	}
}
