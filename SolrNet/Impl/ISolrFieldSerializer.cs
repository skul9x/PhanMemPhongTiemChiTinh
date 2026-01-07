using System;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x02000054 RID: 84
	public interface ISolrFieldSerializer
	{
		// Token: 0x0600017F RID: 383
		bool CanHandleType(Type t);

		// Token: 0x06000180 RID: 384
		IEnumerable<PropertyNode> Serialize(object obj);
	}
}
