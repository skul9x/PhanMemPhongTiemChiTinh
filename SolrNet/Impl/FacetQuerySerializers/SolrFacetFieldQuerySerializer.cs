using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using SolrNet.Utils;

namespace SolrNet.Impl.FacetQuerySerializers
{
	// Token: 0x020000AE RID: 174
	public class SolrFacetFieldQuerySerializer : SingleTypeFacetQuerySerializer<SolrFacetFieldQuery>
	{
		// Token: 0x060003C1 RID: 961 RVA: 0x0000CF98 File Offset: 0x0000B198
		public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrFacetFieldQuery q)
		{
			yield return KV.Create<string, string>("facet.field", q.Field);
			string fieldWithoutLocalParams = SolrFacetFieldQuerySerializer.localParamsRx.Replace(q.Field, "");
			if (q.Prefix != null)
			{
				yield return KV.Create<string, string>(string.Format("f.{0}.facet.prefix", fieldWithoutLocalParams), q.Prefix);
			}
			if (q.Sort != null)
			{
				yield return KV.Create<string, string>(string.Format("f.{0}.facet.sort", fieldWithoutLocalParams), q.Sort.ToString().ToLowerInvariant());
			}
			if (q.Limit != null)
			{
				yield return KV.Create<string, string>(string.Format("f.{0}.facet.limit", fieldWithoutLocalParams), q.Limit.ToString());
			}
			if (q.Offset != null)
			{
				yield return KV.Create<string, string>(string.Format("f.{0}.facet.offset", fieldWithoutLocalParams), q.Offset.ToString());
			}
			if (q.MinCount != null)
			{
				yield return KV.Create<string, string>(string.Format("f.{0}.facet.mincount", fieldWithoutLocalParams), q.MinCount.ToString());
			}
			if (q.Missing != null)
			{
				yield return KV.Create<string, string>(string.Format("f.{0}.facet.missing", fieldWithoutLocalParams), q.Missing.ToString().ToLowerInvariant());
			}
			if (q.EnumCacheMinDf != null)
			{
				yield return KV.Create<string, string>(string.Format("f.{0}.facet.enum.cache.minDf", fieldWithoutLocalParams), q.EnumCacheMinDf.ToString());
			}
			yield break;
		}

		// Token: 0x04000187 RID: 391
		private static readonly Regex localParamsRx = new Regex("\\{![^\\}]+\\}", RegexOptions.Compiled);
	}
}
