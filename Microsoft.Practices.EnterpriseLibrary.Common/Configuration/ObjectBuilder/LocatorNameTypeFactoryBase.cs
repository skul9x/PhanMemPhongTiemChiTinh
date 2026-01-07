using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200008B RID: 139
	public class LocatorNameTypeFactoryBase<T>
	{
		// Token: 0x06000353 RID: 851 RVA: 0x000098B0 File Offset: 0x000088B0
		protected LocatorNameTypeFactoryBase() : this(ConfigurationSourceFactory.Create())
		{
		}

		// Token: 0x06000354 RID: 852 RVA: 0x000098BD File Offset: 0x000088BD
		protected LocatorNameTypeFactoryBase(IConfigurationSource configurationSource)
		{
			this.configurationSource = configurationSource;
			this.locator = new Locator();
			this.lifetimeContainer = new LifetimeContainer();
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000098E2 File Offset: 0x000088E2
		public T CreateDefault()
		{
			return EnterpriseLibraryFactory.BuildUp<T>(this.locator, this.lifetimeContainer, this.configurationSource);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000098FB File Offset: 0x000088FB
		public T Create(string name)
		{
			return EnterpriseLibraryFactory.BuildUp<T>(this.locator, this.lifetimeContainer, name, this.configurationSource);
		}

		// Token: 0x040000F6 RID: 246
		private readonly IReadWriteLocator locator;

		// Token: 0x040000F7 RID: 247
		private readonly ILifetimeContainer lifetimeContainer;

		// Token: 0x040000F8 RID: 248
		private readonly IConfigurationSource configurationSource;
	}
}
