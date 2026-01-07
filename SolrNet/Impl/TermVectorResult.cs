using System;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x0200008F RID: 143
	public class TermVectorResult
	{
		// Token: 0x06000321 RID: 801 RVA: 0x00009A1A File Offset: 0x00007C1A
		public TermVectorResult(string field, string term, int? tf, int? df, double? tfIdf, ICollection<Offset> offsets, ICollection<int> positions)
		{
			this.Field = field;
			this.Term = term;
			this.Tf = tf;
			this.Df = df;
			this.Tf_Idf = tfIdf;
			this.Offsets = offsets;
			this.Positions = positions;
		}

		// Token: 0x0400013D RID: 317
		public readonly string Field;

		// Token: 0x0400013E RID: 318
		public readonly string Term;

		// Token: 0x0400013F RID: 319
		public readonly int? Tf;

		// Token: 0x04000140 RID: 320
		public readonly int? Df;

		// Token: 0x04000141 RID: 321
		public readonly double? Tf_Idf;

		// Token: 0x04000142 RID: 322
		public readonly ICollection<Offset> Offsets;

		// Token: 0x04000143 RID: 323
		public readonly ICollection<int> Positions;
	}
}
