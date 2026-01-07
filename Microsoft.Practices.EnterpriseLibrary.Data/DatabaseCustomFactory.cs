using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000021 RID: 33
	public class DatabaseCustomFactory : ICustomFactory
	{
		// Token: 0x0600009A RID: 154 RVA: 0x000038E8 File Offset: 0x000028E8
		public IDatabaseAssembler GetAssembler(Type type, string name, ConfigurationReflectionCache reflectionCache)
		{
			bool flag = false;
			IDatabaseAssembler databaseAssembler;
			lock (this.assemblersMappingLock)
			{
				flag = this.assemblersMapping.TryGetValue(type, out databaseAssembler);
			}
			if (!flag)
			{
				DatabaseAssemblerAttribute customAttribute = reflectionCache.GetCustomAttribute<DatabaseAssemblerAttribute>(type);
				if (customAttribute == null)
				{
					throw new InvalidOperationException(string.Format(Resources.Culture, Resources.ExceptionDatabaseTypeDoesNotHaveAssemblerAttribute, new object[]
					{
						type.FullName,
						name
					}));
				}
				databaseAssembler = (IDatabaseAssembler)Activator.CreateInstance(customAttribute.AssemblerType);
				lock (this.assemblersMappingLock)
				{
					this.assemblersMapping[type] = databaseAssembler;
				}
			}
			return databaseAssembler;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000039AC File Offset: 0x000029AC
		public object CreateObject(IBuilderContext context, string name, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			DatabaseConfigurationView databaseConfigurationView = new DatabaseConfigurationView(configurationSource);
			ConnectionStringSettings connectionStringSettings = databaseConfigurationView.GetConnectionStringSettings(name);
			DbProviderMapping providerMapping = databaseConfigurationView.GetProviderMapping(name, connectionStringSettings.ProviderName);
			IDatabaseAssembler assembler = this.GetAssembler(providerMapping.DatabaseType, name, reflectionCache);
			return assembler.Assemble(name, connectionStringSettings, configurationSource);
		}

		// Token: 0x04000027 RID: 39
		private IDictionary<Type, IDatabaseAssembler> assemblersMapping = new Dictionary<Type, IDatabaseAssembler>(5);

		// Token: 0x04000028 RID: 40
		private object assemblersMappingLock = new object();
	}
}
