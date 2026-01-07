using System;
using System.Collections.Generic;

namespace SolrNet.Impl.FacetQuerySerializers
{
	// Token: 0x02000089 RID: 137
	public abstract class SingleTypeFacetQuerySerializer<T> : ISolrFacetQuerySerializer
	{
		// Token: 0x0600030F RID: 783 RVA: 0x00009260 File Offset: 0x00007460
		public bool CanHandleType(Type t)
		{
			return t == typeof(T);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00009284 File Offset: 0x00007484
		public IEnumerable<KeyValuePair<string, string>> Serialize(object q)
		{
			return this.Serialize((T)((object)q));
		}

		// Token: 0x06000311 RID: 785
		public abstract IEnumerable<KeyValuePair<string, string>> Serialize(T q);
	}
}
