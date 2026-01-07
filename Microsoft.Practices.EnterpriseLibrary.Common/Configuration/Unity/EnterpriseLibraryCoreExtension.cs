using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.ObjectBuilder;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000A9 RID: 169
	public class EnterpriseLibraryCoreExtension : UnityContainerExtension
	{
		// Token: 0x060003D5 RID: 981 RVA: 0x0000AE84 File Offset: 0x00009E84
		public EnterpriseLibraryCoreExtension() : this(ConfigurationSourceFactory.Create())
		{
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000AE91 File Offset: 0x00009E91
		public EnterpriseLibraryCoreExtension(IConfigurationSource configurationSource)
		{
			this.configurationSource = configurationSource;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000AEA0 File Offset: 0x00009EA0
		protected override void Initialize()
		{
			base.Context.Policies.Set<IConfigurationObjectPolicy>(new ConfigurationObjectPolicy(this.configurationSource), typeof(IConfigurationSource));
			base.Context.Policies.Set<IReflectionCachePolicy>(new ReflectionCachePolicy(new ConfigurationReflectionCache()), typeof(IReflectionCachePolicy));
			base.Context.Strategies.AddNew<InstrumentationStrategy>(UnityBuildStage.PostInitialization);
		}

		// Token: 0x04000116 RID: 278
		private readonly IConfigurationSource configurationSource;
	}
}
