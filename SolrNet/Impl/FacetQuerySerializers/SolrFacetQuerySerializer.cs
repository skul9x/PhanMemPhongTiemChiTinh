using System;
using System.Collections.Generic;

namespace SolrNet.Impl.FacetQuerySerializers
{
	// Token: 0x020000AF RID: 175
	public class SolrFacetQuerySerializer : SingleTypeFacetQuerySerializer<SolrFacetQuery>
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x0000CFDA File Offset: 0x0000B1DA
		public SolrFacetQuerySerializer(ISolrQuerySerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000D140 File Offset: 0x0000B340
		public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrFacetQuery q)
		{
			yield return new KeyValuePair<string, string>("facet.query", this.serializer.Serialize(q.Query));
			yield break;
		}

		// Token: 0x04000188 RID: 392
		private readonly ISolrQuerySerializer serializer;
	}
}
