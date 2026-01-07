using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000016 RID: 22
	public class DatabaseProviderFactory : NameTypeFactoryBase<Database>
	{
		// Token: 0x06000076 RID: 118 RVA: 0x000035AB File Offset: 0x000025AB
		protected DatabaseProviderFactory()
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000035B3 File Offset: 0x000025B3
		public DatabaseProviderFactory(IConfigurationSource configurationSource) : base(configurationSource)
		{
		}
	}
}
