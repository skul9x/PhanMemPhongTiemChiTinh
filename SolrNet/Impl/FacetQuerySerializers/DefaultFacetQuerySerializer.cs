using System;
using System.Collections.Generic;

namespace SolrNet.Impl.FacetQuerySerializers
{
	// Token: 0x020000AC RID: 172
	public class DefaultFacetQuerySerializer : ISolrFacetQuerySerializer
	{
		// Token: 0x060003BA RID: 954 RVA: 0x0000C500 File Offset: 0x0000A700
		public DefaultFacetQuerySerializer(ISolrQuerySerializer querySerializer, ISolrFieldSerializer fieldSerializer)
		{
			this.serializer = new AggregateFacetQuerySerializer(new ISolrFacetQuerySerializer[]
			{
				new SolrFacetQuerySerializer(querySerializer),
				new SolrFacetDateQuerySerializer(fieldSerializer),
				new SolrFacetFieldQuerySerializer(),
				new SolrFacetPivotQuerySerializer()
			});
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000C54C File Offset: 0x0000A74C
		public bool CanHandleType(Type t)
		{
			return this.serializer.CanHandleType(t);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000C56C File Offset: 0x0000A76C
		public IEnumerable<KeyValuePair<string, string>> Serialize(object q)
		{
			return this.serializer.Serialize(q);
		}

		// Token: 0x04000184 RID: 388
		private readonly AggregateFacetQuerySerializer serializer;
	}
}
