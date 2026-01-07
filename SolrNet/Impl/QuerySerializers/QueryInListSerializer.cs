using System;
using System.Linq;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000DA RID: 218
	public class QueryInListSerializer : SingleTypeQuerySerializer<SolrQueryInList>
	{
		// Token: 0x06000457 RID: 1111 RVA: 0x0000FB83 File Offset: 0x0000DD83
		public QueryInListSerializer(ISolrQuerySerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000FBC0 File Offset: 0x0000DDC0
		public override string Serialize(SolrQueryInList q)
		{
			string result;
			if (string.IsNullOrEmpty(q.FieldName) || q.List == null || !q.List.Any<string>())
			{
				result = null;
			}
			else
			{
				string[] value = (from x in q.List
				select "(" + QueryByFieldSerializer.Quote(x) + ")").ToArray<string>();
				result = "(" + this.serializer.Serialize(new SolrQueryByField(QueryByFieldSerializer.EscapeSpaces(q.FieldName), string.Join(" OR ", value))
				{
					Quoted = false
				}) + ")";
			}
			return result;
		}

		// Token: 0x040001A2 RID: 418
		private readonly ISolrQuerySerializer serializer;
	}
}
