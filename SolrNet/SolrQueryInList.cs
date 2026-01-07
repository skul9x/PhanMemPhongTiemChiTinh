using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000139 RID: 313
	public class SolrQueryInList : AbstractSolrQuery
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x0001C99C File Offset: 0x0001AB9C
		public SolrQueryInList(string fieldName, IEnumerable<string> list)
		{
			this.fieldName = fieldName;
			this.list = list;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001C9B5 File Offset: 0x0001ABB5
		public SolrQueryInList(string fieldName, params string[] values) : this(fieldName, (IEnumerable<string>)values)
		{
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0001C9C8 File Offset: 0x0001ABC8
		public string FieldName
		{
			get
			{
				return this.fieldName;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
		public IEnumerable<string> List
		{
			get
			{
				return this.list;
			}
		}

		// Token: 0x0400026A RID: 618
		private readonly string fieldName;

		// Token: 0x0400026B RID: 619
		private readonly IEnumerable<string> list;
	}
}
