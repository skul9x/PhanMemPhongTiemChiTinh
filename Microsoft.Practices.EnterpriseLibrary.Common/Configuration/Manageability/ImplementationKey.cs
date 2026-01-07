using System;
using System.Globalization;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000052 RID: 82
	public struct ImplementationKey
	{
		// Token: 0x06000202 RID: 514 RVA: 0x00006A40 File Offset: 0x00005A40
		public ImplementationKey(string fileName, string applicationName, bool enableGroupPolicies)
		{
			this.FileName = ((fileName != null) ? fileName.ToLower(CultureInfo.CurrentCulture) : null);
			this.ApplicationName = ((applicationName != null) ? applicationName.ToLower(CultureInfo.CurrentCulture) : null);
			this.EnableGroupPolicies = enableGroupPolicies;
		}

		// Token: 0x040000A4 RID: 164
		public string ApplicationName;

		// Token: 0x040000A5 RID: 165
		public bool EnableGroupPolicies;

		// Token: 0x040000A6 RID: 166
		public string FileName;
	}
}
