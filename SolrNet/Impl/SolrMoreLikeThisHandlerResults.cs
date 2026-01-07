using System;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x02000082 RID: 130
	public class SolrMoreLikeThisHandlerResults<T> : AbstractSolrQueryResults<T>
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00008C90 File Offset: 0x00006E90
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x00008CA7 File Offset: 0x00006EA7
		public T Match { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00008CB0 File Offset: 0x00006EB0
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00008CC7 File Offset: 0x00006EC7
		public IList<KeyValuePair<string, float>> InterestingTerms { get; set; }

		// Token: 0x060002EC RID: 748 RVA: 0x00008CD0 File Offset: 0x00006ED0
		public SolrMoreLikeThisHandlerResults()
		{
			this.InterestingTerms = new List<KeyValuePair<string, float>>();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00008CE8 File Offset: 0x00006EE8
		public override R Switch<R>(Func<SolrQueryResults<T>, R> query, Func<SolrMoreLikeThisHandlerResults<T>, R> moreLikeThis)
		{
			return moreLikeThis(this);
		}
	}
}
