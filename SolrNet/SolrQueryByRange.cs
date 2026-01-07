using System;
using SolrNet.Impl;

namespace SolrNet
{
	// Token: 0x02000138 RID: 312
	public class SolrQueryByRange<RT> : AbstractSolrQuery, ISolrQueryByRange
	{
		// Token: 0x06000674 RID: 1652 RVA: 0x0001C86C File Offset: 0x0001AA6C
		public SolrQueryByRange(string fieldName, RT from, RT to) : this(fieldName, from, to, true)
		{
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001C87B File Offset: 0x0001AA7B
		public SolrQueryByRange(string fieldName, RT from, RT to, bool inclusive) : this(fieldName, from, to, inclusive, inclusive)
		{
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001C88D File Offset: 0x0001AA8D
		public SolrQueryByRange(string fieldName, RT from, RT to, bool inclusiveFrom, bool inclusiveTo)
		{
			this.fieldName = fieldName;
			this.from = from;
			this.to = to;
			this.inclusiveFrom = inclusiveFrom;
			this.inclusiveTo = inclusiveTo;
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0001C8C0 File Offset: 0x0001AAC0
		public string FieldName
		{
			get
			{
				return this.fieldName;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0001C8D8 File Offset: 0x0001AAD8
		public RT From
		{
			get
			{
				return this.from;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0001C8F0 File Offset: 0x0001AAF0
		object ISolrQueryByRange.From
		{
			get
			{
				return this.from;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0001C910 File Offset: 0x0001AB10
		public RT To
		{
			get
			{
				return this.to;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0001C928 File Offset: 0x0001AB28
		object ISolrQueryByRange.To
		{
			get
			{
				return this.to;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0001C948 File Offset: 0x0001AB48
		public bool Inclusive
		{
			get
			{
				return this.inclusiveFrom && this.inclusiveTo;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0001C96C File Offset: 0x0001AB6C
		public bool InclusiveFrom
		{
			get
			{
				return this.inclusiveFrom;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001C984 File Offset: 0x0001AB84
		public bool InclusiveTo
		{
			get
			{
				return this.inclusiveTo;
			}
		}

		// Token: 0x04000265 RID: 613
		private readonly string fieldName;

		// Token: 0x04000266 RID: 614
		private readonly RT from;

		// Token: 0x04000267 RID: 615
		private readonly RT to;

		// Token: 0x04000268 RID: 616
		private readonly bool inclusiveFrom;

		// Token: 0x04000269 RID: 617
		private readonly bool inclusiveTo;
	}
}
