using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000098 RID: 152
	public class NameTypeFactoryBase<T>
	{
		// Token: 0x0600037E RID: 894 RVA: 0x00009F72 File Offset: 0x00008F72
		protected NameTypeFactoryBase() : this(ConfigurationSourceFactory.Create())
		{
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00009F7F File Offset: 0x00008F7F
		protected NameTypeFactoryBase(IConfigurationSource configurationSource)
		{
			this.configurationSource = configurationSource;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00009F8E File Offset: 0x00008F8E
		public T CreateDefault()
		{
			return EnterpriseLibraryFactory.BuildUp<T>(this.configurationSource);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00009F9B File Offset: 0x00008F9B
		public T Create(string name)
		{
			return EnterpriseLibraryFactory.BuildUp<T>(name, this.configurationSource);
		}

		// Token: 0x04000101 RID: 257
		private IConfigurationSource configurationSource;
	}
}
