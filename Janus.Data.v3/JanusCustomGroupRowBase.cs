using System;
using Janus.Data.Internal;

namespace Janus.Data
{
	// Token: 0x0200004B RID: 75
	public class JanusCustomGroupRowBase : JanusCollectionElement, IJanusCustomGroupRow, IComparable
	{
		// Token: 0x0600063E RID: 1598 RVA: 0x000135FF File Offset: 0x000125FF
		protected JanusCustomGroupRowBase()
		{
			this.a = global::a.a("");
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00013618 File Offset: 0x00012618
		internal static JanusCustomGroupRowBase a(JNSL A_0)
		{
			return new JanusCustomGroupRowBase
			{
				b = true,
				a = false
			};
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0001363A File Offset: 0x0001263A
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00013642 File Offset: 0x00012642
		protected JanusConditionBase BaseCondition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00013654 File Offset: 0x00012654
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x0001365C File Offset: 0x0001265C
		protected string BaseGroupCaption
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

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00013665 File Offset: 0x00012665
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x0001366D File Offset: 0x0001266D
		protected bool BaseShowWhenEmpty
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

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00013676 File Offset: 0x00012676
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00013680 File Offset: 0x00012680
		protected bool BaseShowRemainingRows
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					JanusCustomGroupRowCollectionBase janusCustomGroupRowCollectionBase = this.a();
					if (janusCustomGroupRowCollectionBase != null)
					{
						if (value)
						{
							janusCustomGroupRowCollectionBase.a(this);
						}
						else
						{
							janusCustomGroupRowCollectionBase.a(null);
						}
					}
					this.b = value;
				}
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000136BA File Offset: 0x000126BA
		private new JanusCustomGroupRowCollectionBase a()
		{
			return base.a() as JanusCustomGroupRowCollectionBase;
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x000136C7 File Offset: 0x000126C7
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x000136CF File Offset: 0x000126CF
		IJanusCondition IJanusCustomGroupRow.Condition
		{
			get
			{
				return this.BaseCondition;
			}
			set
			{
				this.BaseCondition = (JanusConditionBase)value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x000136DD File Offset: 0x000126DD
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x000136E5 File Offset: 0x000126E5
		string IJanusCustomGroupRow.GroupCaption
		{
			get
			{
				return this.BaseGroupCaption;
			}
			set
			{
				this.BaseGroupCaption = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x000136EE File Offset: 0x000126EE
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x000136F6 File Offset: 0x000126F6
		bool IJanusCustomGroupRow.ShowWhenEmpty
		{
			get
			{
				return this.BaseShowWhenEmpty;
			}
			set
			{
				this.BaseShowWhenEmpty = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x000136FF File Offset: 0x000126FF
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00013707 File Offset: 0x00012707
		bool IJanusCustomGroupRow.ShowRemainingRows
		{
			get
			{
				return this.BaseShowRemainingRows;
			}
			set
			{
				this.BaseShowRemainingRows = value;
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00013710 File Offset: 0x00012710
		int IComparable.CompareTo(object o)
		{
			JanusCustomGroupRowBase janusCustomGroupRowBase = (JanusCustomGroupRowBase)o;
			return this.Index.CompareTo(janusCustomGroupRowBase.Index);
		}

		// Token: 0x04000183 RID: 387
		private new string a;

		// Token: 0x04000184 RID: 388
		private new JanusConditionBase a;

		// Token: 0x04000185 RID: 389
		private new bool a;

		// Token: 0x04000186 RID: 390
		internal bool b;
	}
}
