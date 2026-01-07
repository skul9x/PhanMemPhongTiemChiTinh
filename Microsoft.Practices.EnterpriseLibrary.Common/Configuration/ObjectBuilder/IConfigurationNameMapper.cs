using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000094 RID: 148
	public interface IConfigurationNameMapper
	{
		// Token: 0x06000372 RID: 882
		string MapName(string name, IConfigurationSource configSource);
	}
}
