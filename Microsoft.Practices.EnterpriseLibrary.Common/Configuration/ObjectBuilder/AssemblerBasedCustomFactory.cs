using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200007C RID: 124
	public abstract class AssemblerBasedCustomFactory<TObject, TConfiguration> : AssemblerBasedObjectFactory<TObject, TConfiguration>, ICustomFactory where TObject : class where TConfiguration : class
	{
		// Token: 0x06000327 RID: 807 RVA: 0x00009188 File Offset: 0x00008188
		public TObject Create(IBuilderContext context, string name, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "name");
			}
			TConfiguration configuration = this.GetConfiguration(name, configurationSource);
			if (configuration == null)
			{
				throw new ConfigurationErrorsException(string.Format(Resources.Culture, Resources.ExceptionNamedConfigurationNotFound, new object[]
				{
					name,
					base.GetType().FullName
				}));
			}
			return this.Create(context, configuration, configurationSource, reflectionCache);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000091FA File Offset: 0x000081FA
		public object CreateObject(IBuilderContext context, string name, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			return this.Create(context, name, configurationSource, reflectionCache);
		}

		// Token: 0x06000329 RID: 809
		protected abstract TConfiguration GetConfiguration(string name, IConfigurationSource configurationSource);
	}
}
