using System;
using System.Collections.Generic;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200007A RID: 122
	public abstract class AssemblerBasedObjectFactory<TObject, TConfiguration> where TObject : class where TConfiguration : class
	{
		// Token: 0x06000322 RID: 802 RVA: 0x00008FDC File Offset: 0x00007FDC
		public virtual TObject Create(IBuilderContext context, TConfiguration objectConfiguration, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			IAssembler<TObject, TConfiguration> assembler = this.GetAssembler(objectConfiguration);
			return assembler.Assemble(context, objectConfiguration, configurationSource, reflectionCache);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00009000 File Offset: 0x00008000
		private IAssembler<TObject, TConfiguration> GetAssembler(TConfiguration objectConfiguration)
		{
			bool flag = false;
			Type type = objectConfiguration.GetType();
			IAssembler<TObject, TConfiguration> assembler;
			lock (this.assemblersMappingLock)
			{
				flag = this.assemblersMapping.TryGetValue(type, out assembler);
			}
			if (flag)
			{
				return assembler;
			}
			AssemblerAttribute assemblerAttribute = this.GetAssemblerAttribute(type);
			if (!typeof(IAssembler<TObject, TConfiguration>).IsAssignableFrom(assemblerAttribute.AssemblerType))
			{
				throw new InvalidOperationException(string.Format(Resources.Culture, Resources.ExceptionAssemblerTypeNotCompatible, new object[]
				{
					objectConfiguration.GetType().FullName,
					typeof(IAssembler<TObject, TConfiguration>),
					assemblerAttribute.AssemblerType.FullName
				}));
			}
			assembler = (IAssembler<TObject, TConfiguration>)Activator.CreateInstance(assemblerAttribute.AssemblerType);
			lock (this.assemblersMappingLock)
			{
				this.assemblersMapping[type] = assembler;
			}
			return assembler;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00009110 File Offset: 0x00008110
		private AssemblerAttribute GetAssemblerAttribute(Type type)
		{
			AssemblerAttribute assemblerAttribute = Attribute.GetCustomAttribute(type, typeof(AssemblerAttribute)) as AssemblerAttribute;
			if (assemblerAttribute == null)
			{
				throw new InvalidOperationException(string.Format(Resources.Culture, Resources.ExceptionAssemblerAttributeNotSet, new object[]
				{
					type.FullName
				}));
			}
			return assemblerAttribute;
		}

		// Token: 0x040000DF RID: 223
		private IDictionary<Type, IAssembler<TObject, TConfiguration>> assemblersMapping = new Dictionary<Type, IAssembler<TObject, TConfiguration>>();

		// Token: 0x040000E0 RID: 224
		private object assemblersMappingLock = new object();

		// Token: 0x040000E1 RID: 225
		private ConfigurationReflectionCache reflectionCache = new ConfigurationReflectionCache();
	}
}
