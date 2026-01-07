using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration
{
	// Token: 0x02000006 RID: 6
	public interface IDatabaseAssembler
	{
		// Token: 0x06000018 RID: 24
		Database Assemble(string name, ConnectionStringSettings connectionStringSettings, IConfigurationSource configurationSource);
	}
}
