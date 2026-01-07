using System;

namespace SolrNet.Impl
{
	// Token: 0x02000057 RID: 87
	public interface ISolrQuerySerializer
	{
		// Token: 0x06000188 RID: 392
		bool CanHandleType(Type t);

		// Token: 0x06000189 RID: 393
		string Serialize(object q);
	}
}
