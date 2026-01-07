using System;

namespace Janus.Data
{
	// Token: 0x02000041 RID: 65
	public class JanusGroupTotalBase : JanusCollectionElement, IJanusGroupTotal, IConditionOwner
	{
		// Token: 0x060005F5 RID: 1525 RVA: 0x00012DA2 File Offset: 0x00011DA2
		public JanusGroupTotalBase()
		{
			this.a = global::a.a("");
			this.a = AggregateFunction.None;
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00012DC1 File Offset: 0x00011DC1
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00012DC9 File Offset: 0x00011DC9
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

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00012DDB File Offset: 0x00011DDB
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00012DE3 File Offset: 0x00011DE3
		protected JanusFieldBase BaseField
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

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00012DEC File Offset: 0x00011DEC
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x00012DF4 File Offset: 0x00011DF4
		protected AggregateFunction BaseAggregateFunction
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00012DFD File Offset: 0x00011DFD
		protected JanusTableBase BaseTable
		{
			get
			{
				return (JanusTableBase)base.CollectionOwner;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00012E0A File Offset: 0x00011E0A
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00012E12 File Offset: 0x00011E12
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

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00012E1B File Offset: 0x00011E1B
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x00012E23 File Offset: 0x00011E23
		AggregateFunction IJanusGroupTotal.AggregateFunction
		{
			get
			{
				return this.BaseAggregateFunction;
			}
			set
			{
				this.BaseAggregateFunction = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00012E2C File Offset: 0x00011E2C
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x00012E34 File Offset: 0x00011E34
		IJanusField IJanusGroupTotal.Field
		{
			get
			{
				return this.BaseField;
			}
			set
			{
				this.BaseField = (JanusFieldBase)value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00012E42 File Offset: 0x00011E42
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x00012E4A File Offset: 0x00011E4A
		IJanusCondition IJanusGroupTotal.Condition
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

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00012E58 File Offset: 0x00011E58
		IJanusTable IJanusGroupTotal.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00012E60 File Offset: 0x00011E60
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x00012E68 File Offset: 0x00011E68
		string IJanusGroupTotal.Key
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00012E71 File Offset: 0x00011E71
		IJanusTable IConditionOwner.Table
		{
			get
			{
				return this.BaseTable;
			}
		}

		// Token: 0x04000163 RID: 355
		private new JanusFieldBase a;

		// Token: 0x04000164 RID: 356
		private new AggregateFunction a;

		// Token: 0x04000165 RID: 357
		private new string a;

		// Token: 0x04000166 RID: 358
		private new JanusConditionBase a;
	}
}
