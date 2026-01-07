using System;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x0200008E RID: 142
	public class TermVectorDocumentResult
	{
		// Token: 0x06000320 RID: 800 RVA: 0x000099E0 File Offset: 0x00007BE0
		public TermVectorDocumentResult(string uniqueKey, ICollection<TermVectorResult> termVector)
		{
			if (termVector == null)
			{
				throw new ArgumentNullException("termVector");
			}
			this.UniqueKey = uniqueKey;
			this.TermVector = termVector;
		}

		// Token: 0x0400013B RID: 315
		public readonly string UniqueKey;

		// Token: 0x0400013C RID: 316
		public readonly ICollection<TermVectorResult> TermVector;
	}
}
