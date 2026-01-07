using System;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x02000334 RID: 820
	[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
	internal static class PrivilegedConfigurationManager
	{
		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x0013D544 File Offset: 0x0013C944
		internal static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x0013D558 File Offset: 0x0013C958
		internal static object GetSection(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
