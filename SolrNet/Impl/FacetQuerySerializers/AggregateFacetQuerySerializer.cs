using System;
using System.Collections.Generic;
using System.Linq;
using SolrNet.Exceptions;

namespace SolrNet.Impl.FacetQuerySerializers
{
	// Token: 0x020000AB RID: 171
	public class AggregateFacetQuerySerializer : ISolrFacetQuerySerializer
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x0000C150 File Offset: 0x0000A350
		public AggregateFacetQuerySerializer(ISolrFacetQuerySerializer[] serializers)
		{
			this.serializers = serializers;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000C18C File Offset: 0x0000A38C
		public bool CanHandleType(Type t)
		{
			return this.serializers.Any((ISolrFacetQuerySerializer s) => s.CanHandleType(t));
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000C4D8 File Offset: 0x0000A6D8
		public IEnumerable<KeyValuePair<string, string>> Serialize(object q)
		{
			if (q == null)
			{
				yield break;
			}
			Type t = q.GetType();
			foreach (ISolrFacetQuerySerializer s in this.serializers)
			{
				if (s.CanHandleType(t))
				{
					foreach (KeyValuePair<string, string> i in s.Serialize(q))
					{
						yield return i;
					}
					yield break;
				}
			}
			throw new SolrNetException(string.Format("Couldn't serialize facet query '{0}' of type '{1}'", q, t));
		}

		// Token: 0x04000183 RID: 387
		private readonly ISolrFacetQuerySerializer[] serializers;
	}
}
