using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using SolrNet.Utils;

namespace SolrNet.Impl.FacetQuerySerializers
{
	// Token: 0x020000AD RID: 173
	public class SolrFacetDateQuerySerializer : SingleTypeFacetQuerySerializer<SolrFacetDateQuery>
	{
		// Token: 0x060003BD RID: 957 RVA: 0x0000C58A File Offset: 0x0000A78A
		public SolrFacetDateQuerySerializer(ISolrFieldSerializer fieldSerializer)
		{
			this.fieldSerializer = fieldSerializer;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000C59C File Offset: 0x0000A79C
		public string SerializeSingle(object o)
		{
			return this.fieldSerializer.Serialize(o).First<PropertyNode>().FieldValue;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000CB08 File Offset: 0x0000AD08
		public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrFacetDateQuery q)
		{
			string fieldWithoutLocalParams = SolrFacetDateQuerySerializer.localParamsRx.Replace(q.Field, "");
			yield return KV.Create<string, string>("facet.date", q.Field);
			yield return KV.Create<string, string>(string.Format("f.{0}.facet.date.start", fieldWithoutLocalParams), this.SerializeSingle(q.Start));
			yield return KV.Create<string, string>(string.Format("f.{0}.facet.date.end", fieldWithoutLocalParams), this.SerializeSingle(q.End));
			yield return KV.Create<string, string>(string.Format("f.{0}.facet.date.gap", fieldWithoutLocalParams), q.Gap);
			if (q.HardEnd != null)
			{
				yield return KV.Create<string, string>(string.Format("f.{0}.facet.date.hardend", fieldWithoutLocalParams), this.SerializeSingle(q.HardEnd.Value));
			}
			if (q.Other != null && q.Other.Count > 0)
			{
				foreach (FacetDateOther o in q.Other)
				{
					yield return KV.Create<string, string>(string.Format("f.{0}.facet.date.other", fieldWithoutLocalParams), o.ToString());
				}
			}
			if (q.Include != null && q.Include.Count > 0)
			{
				foreach (FacetDateInclude i in q.Include)
				{
					yield return KV.Create<string, string>(string.Format("f.{0}.facet.date.include", fieldWithoutLocalParams), i.ToString());
				}
			}
			yield break;
		}

		// Token: 0x04000185 RID: 389
		private static readonly Regex localParamsRx = new Regex("\\{![^\\}]+\\}", RegexOptions.Compiled);

		// Token: 0x04000186 RID: 390
		private readonly ISolrFieldSerializer fieldSerializer;
	}
}
