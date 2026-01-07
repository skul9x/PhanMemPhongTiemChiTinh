using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x0200002A RID: 42
	public class DatabaseMapper : IConfigurationNameMapper
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00005674 File Offset: 0x00004674
		public string MapName(string name, IConfigurationSource configSource)
		{
			if (name != null)
			{
				return name;
			}
			return new DatabaseConfigurationView(configSource).DefaultName;
		}
	}
}
