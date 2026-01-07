using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000080 RID: 128
	public class CustomProviderAssembler<TObject, TConfiguration, TConcreteConfiguration> : IAssembler<TObject, TConfiguration> where TObject : class where TConfiguration : class, IObjectWithNameAndType where TConcreteConfiguration : class, TConfiguration, ICustomProviderData
	{
		// Token: 0x0600033B RID: 827 RVA: 0x000095D4 File Offset: 0x000085D4
		public TObject Assemble(IBuilderContext context, TConfiguration objectConfiguration, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			TConcreteConfiguration tconcreteConfiguration = (TConcreteConfiguration)((object)objectConfiguration);
			return (TObject)((object)Activator.CreateInstance(objectConfiguration.Type, new object[]
			{
				tconcreteConfiguration.Attributes
			}));
		}
	}
}
