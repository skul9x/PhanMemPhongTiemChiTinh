using System;
using DbLinq.Vendor;

namespace DbMetal.Generator
{
	// Token: 0x02000010 RID: 16
	public interface ISchemaLoaderFactory
	{
		// Token: 0x06000098 RID: 152
		ISchemaLoader Load(Parameters parameters);

		// Token: 0x06000099 RID: 153
		ISchemaLoader Load(string provider);

		// Token: 0x0600009A RID: 154
		ISchemaLoader Load(Parameters parameters, Type dbLinqSchemaLoaderType, Type databaseConnectionType);

		// Token: 0x0600009B RID: 155
		ISchemaLoader Load(Parameters parameters, string dbLinqSchemaLoaderTypeName, string databaseConnectionTypeName);
	}
}
