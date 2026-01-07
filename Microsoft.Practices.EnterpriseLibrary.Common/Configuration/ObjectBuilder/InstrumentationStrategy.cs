using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000097 RID: 151
	public class InstrumentationStrategy : EnterpriseLibraryBuilderStrategy
	{
		// Token: 0x0600037C RID: 892 RVA: 0x00009EF0 File Offset: 0x00008EF0
		public override void PreBuildUp(IBuilderContext context)
		{
			base.PreBuildUp(context);
			if (context.Existing != null && context.Existing is IInstrumentationEventProvider)
			{
				IConfigurationSource configurationSource = EnterpriseLibraryBuilderStrategy.GetConfigurationSource(context);
				ConfigurationReflectionCache reflectionCache = EnterpriseLibraryBuilderStrategy.GetReflectionCache(context);
				string name = ((NamedTypeBuildKey)context.BuildKey).Name;
				InstrumentationAttachmentStrategy instrumentationAttachmentStrategy = new InstrumentationAttachmentStrategy();
				if (ConfigurationNameProvider.IsMadeUpName(name))
				{
					instrumentationAttachmentStrategy.AttachInstrumentation(context.Existing, configurationSource, reflectionCache);
					return;
				}
				instrumentationAttachmentStrategy.AttachInstrumentation(name, context.Existing, configurationSource, reflectionCache);
			}
		}
	}
}
