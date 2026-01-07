using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x020000F2 RID: 242
	public interface IReadOnlyMappingManager
	{
		// Token: 0x060004D1 RID: 1233
		IDictionary<string, SolrFieldModel> GetFields(Type type);

		// Token: 0x060004D2 RID: 1234
		SolrFieldModel GetUniqueKey(Type type);

		// Token: 0x060004D3 RID: 1235
		ICollection<Type> GetRegisteredTypes();
	}
}
