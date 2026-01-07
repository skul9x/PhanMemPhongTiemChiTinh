using System;
using System.Collections.Generic;
using System.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.FacetQuerySerializers
{
	// Token: 0x0200008A RID: 138
	public class SolrFacetPivotQuerySerializer : SingleTypeFacetQuerySerializer<SolrFacetPivotQuery>
	{
		// Token: 0x06000313 RID: 787 RVA: 0x0000953C File Offset: 0x0000773C
		public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrFacetPivotQuery q)
		{
			foreach (PivotFields pivotQ in q.Fields)
			{
				yield return KV.Create<string, string>("facet.pivot", string.Join(",", pivotQ.ToArray<string>()));
			}
			if (q.MinCount != null)
			{
				yield return KV.Create<string, string>("facet.pivot.mincount", q.MinCount.ToString());
			}
			yield break;
		}
	}
}
