using System;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000DD RID: 221
	public class SelfSerializingQuerySerializer : ISolrQuerySerializer
	{
		// Token: 0x06000462 RID: 1122 RVA: 0x0000FDFC File Offset: 0x0000DFFC
		public bool CanHandleType(Type t)
		{
			return typeof(ISelfSerializingQuery).IsAssignableFrom(t);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0000FE20 File Offset: 0x0000E020
		public string Serialize(object q)
		{
			ISelfSerializingQuery selfSerializingQuery = (ISelfSerializingQuery)q;
			return selfSerializingQuery.Query;
		}
	}
}
