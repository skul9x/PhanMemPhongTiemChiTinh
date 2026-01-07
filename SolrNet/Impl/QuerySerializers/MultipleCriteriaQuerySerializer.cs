using System;
using System.Text;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D6 RID: 214
	public class MultipleCriteriaQuerySerializer : SingleTypeQuerySerializer<SolrMultipleCriteriaQuery>
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x0000F8AA File Offset: 0x0000DAAA
		public MultipleCriteriaQuerySerializer(ISolrQuerySerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000F8BC File Offset: 0x0000DABC
		public override string Serialize(SolrMultipleCriteriaQuery q)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ISolrQuery solrQuery in q.Queries)
			{
				if (solrQuery != null)
				{
					string value = this.serializer.Serialize(solrQuery);
					if (!string.IsNullOrEmpty(value))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.AppendFormat(" {0} ", q.Oper);
						}
						stringBuilder.Append(value);
					}
				}
			}
			string text = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				text = "(" + text + ")";
			}
			return text;
		}

		// Token: 0x0400019E RID: 414
		private readonly ISolrQuerySerializer serializer;
	}
}
