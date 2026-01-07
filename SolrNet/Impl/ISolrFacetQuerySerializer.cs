using System;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x02000088 RID: 136
	public interface ISolrFacetQuerySerializer
	{
		// Token: 0x0600030D RID: 781
		bool CanHandleType(Type t);

		// Token: 0x0600030E RID: 782
		IEnumerable<KeyValuePair<string, string>> Serialize(object q);
	}
}
