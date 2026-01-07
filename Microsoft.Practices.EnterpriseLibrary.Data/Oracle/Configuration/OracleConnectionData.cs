using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Oracle.Configuration
{
	// Token: 0x02000020 RID: 32
	public class OracleConnectionData : NamedConfigurationElement
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000038D3 File Offset: 0x000028D3
		[ConfigurationProperty("packages", IsRequired = true)]
		public NamedElementCollection<OraclePackageData> Packages
		{
			get
			{
				return (NamedElementCollection<OraclePackageData>)base["packages"];
			}
		}

		// Token: 0x04000026 RID: 38
		private const string packagesProperty = "packages";
	}
}
