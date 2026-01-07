using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000099 RID: 153
	public class TypeInstantiationAssembler<TObject, TConfiguration> : IAssembler<TObject, TConfiguration> where TObject : class where TConfiguration : NameTypeConfigurationElement
	{
		// Token: 0x06000382 RID: 898 RVA: 0x00009FA9 File Offset: 0x00008FA9
		public TObject Assemble(IBuilderContext context, TConfiguration objectConfiguration, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			return (TObject)((object)Activator.CreateInstance(objectConfiguration.Type));
		}
	}
}
