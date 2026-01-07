using System;
using System.Reflection;
using log4net.Core;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x02000077 RID: 119
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public sealed class SecurityContextProviderAttribute : ConfiguratorAttribute
	{
		// Token: 0x06000333 RID: 819 RVA: 0x0000A7E4 File Offset: 0x000097E4
		public SecurityContextProviderAttribute(Type providerType) : base(100)
		{
			this.m_providerType = providerType;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000A7F5 File Offset: 0x000097F5
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0000A7FD File Offset: 0x000097FD
		public Type ProviderType
		{
			get
			{
				return this.m_providerType;
			}
			set
			{
				this.m_providerType = value;
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000A808 File Offset: 0x00009808
		public override void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			if (this.m_providerType == null)
			{
				LogLog.Error("SecurityContextProviderAttribute: Attribute specified on assembly [" + sourceAssembly.FullName + "] with null ProviderType.");
				return;
			}
			LogLog.Debug("SecurityContextProviderAttribute: Creating provider of type [" + this.m_providerType.FullName + "]");
			SecurityContextProvider securityContextProvider = Activator.CreateInstance(this.m_providerType) as SecurityContextProvider;
			if (securityContextProvider == null)
			{
				LogLog.Error("SecurityContextProviderAttribute: Failed to create SecurityContextProvider instance of type [" + this.m_providerType.Name + "].");
				return;
			}
			SecurityContextProvider.DefaultProvider = securityContextProvider;
		}

		// Token: 0x0400010E RID: 270
		private Type m_providerType;
	}
}
