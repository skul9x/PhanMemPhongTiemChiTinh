using System;
using System.Linq;
using SolrNet.Exceptions;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D0 RID: 208
	public class AggregateQuerySerializer : ISolrQuerySerializer
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x0000F57C File Offset: 0x0000D77C
		public AggregateQuerySerializer(ISolrQuerySerializer[] serializers)
		{
			this.serializers = serializers;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000F5B8 File Offset: 0x0000D7B8
		public bool CanHandleType(Type t)
		{
			return this.serializers.Any((ISolrQuerySerializer s) => s.CanHandleType(t));
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000F5F0 File Offset: 0x0000D7F0
		public string Serialize(object q)
		{
			if (q != null)
			{
				Type type = q.GetType();
				foreach (ISolrQuerySerializer solrQuerySerializer in this.serializers)
				{
					if (solrQuerySerializer.CanHandleType(type))
					{
						return solrQuerySerializer.Serialize(q);
					}
				}
				throw new SolrNetException(string.Format("Couldn't serialize query '{0}' of type '{1}'", q, type));
			}
			return string.Empty;
		}

		// Token: 0x04000198 RID: 408
		private readonly ISolrQuerySerializer[] serializers;
	}
}
