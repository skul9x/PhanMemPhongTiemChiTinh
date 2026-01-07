using System;
using System.Collections.Generic;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000042 RID: 66
	public interface IConfigurationAccessor
	{
		// Token: 0x060001A6 RID: 422
		ConfigurationSection GetSection(string sectionName);

		// Token: 0x060001A7 RID: 423
		void RemoveSection(string sectionName);

		// Token: 0x060001A8 RID: 424
		IEnumerable<string> GetRequestedSectionNames();
	}
}
