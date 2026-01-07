using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x020000A0 RID: 160
	public class SystemConfigurationSourceElement : ConfigurationSourceElement
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x0000A622 File Offset: 0x00009622
		public SystemConfigurationSourceElement() : this(Resources.SystemConfigurationSourceName)
		{
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0000A62F File Offset: 0x0000962F
		public SystemConfigurationSourceElement(string name) : base(name, typeof(SystemConfigurationSource))
		{
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0000A644 File Offset: 0x00009644
		public override IConfigurationSource CreateSource()
		{
			return new SystemConfigurationSource();
		}
	}
}
