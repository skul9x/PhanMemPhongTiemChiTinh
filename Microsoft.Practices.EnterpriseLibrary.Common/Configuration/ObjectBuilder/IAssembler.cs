using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x0200007F RID: 127
	public interface IAssembler<TObject, TConfiguration> where TObject : class where TConfiguration : class
	{
		// Token: 0x0600033A RID: 826
		TObject Assemble(IBuilderContext context, TConfiguration objectConfiguration, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache);
	}
}
