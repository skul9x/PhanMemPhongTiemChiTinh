using System;
using System.Reflection;

namespace SolrNet.Mapping
{
	// Token: 0x02000100 RID: 256
	public interface IMappingManager : IReadOnlyMappingManager
	{
		// Token: 0x06000549 RID: 1353
		void Add(PropertyInfo property);

		// Token: 0x0600054A RID: 1354
		void Add(PropertyInfo property, string fieldName);

		// Token: 0x0600054B RID: 1355
		void Add(PropertyInfo property, string fieldName, float? boost);

		// Token: 0x0600054C RID: 1356
		void SetUniqueKey(PropertyInfo property);
	}
}
