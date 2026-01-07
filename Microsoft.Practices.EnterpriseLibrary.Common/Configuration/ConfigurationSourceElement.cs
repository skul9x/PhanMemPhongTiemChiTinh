using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000019 RID: 25
	public class ConfigurationSourceElement : NameTypeConfigurationElement
	{
		// Token: 0x060000AB RID: 171 RVA: 0x00003473 File Offset: 0x00002473
		public ConfigurationSourceElement()
		{
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000347B File Offset: 0x0000247B
		public ConfigurationSourceElement(string name, Type type) : base(name, type)
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003485 File Offset: 0x00002485
		public virtual IConfigurationSource CreateSource()
		{
			throw new ConfigurationErrorsException(Resources.ExceptionBaseConfigurationSourceElementIsInvalid);
		}
	}
}
