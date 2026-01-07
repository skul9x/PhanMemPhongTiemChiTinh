using System;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x02000059 RID: 89
	public class QueryByFieldRegexSerializer : SingleTypeQuerySerializer<SolrQueryByFieldRegex>
	{
		// Token: 0x0600018E RID: 398 RVA: 0x0000545C File Offset: 0x0000365C
		public override string Serialize(SolrQueryByFieldRegex q)
		{
			string result;
			if (q == null || q.FieldName == null || q.Expression == null)
			{
				result = null;
			}
			else
			{
				string text = q.Expression;
				if (text.StartsWith("/") && text.EndsWith("/"))
				{
					text = text.Substring(1, text.Length - 2);
				}
				result = string.Format("{0}:/{1}/", QueryByFieldSerializer.EscapeSpaces(q.FieldName), text);
			}
			return result;
		}
	}
}
