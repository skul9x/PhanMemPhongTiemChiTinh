using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000095 RID: 149
	public class InstrumentationAttachmentStrategy
	{
		// Token: 0x06000373 RID: 883 RVA: 0x00009D54 File Offset: 0x00008D54
		public void AttachInstrumentation(object createdObject, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			InstrumentationAttachmentStrategy.ArgumentGenerator arguments = new InstrumentationAttachmentStrategy.ArgumentGenerator();
			this.AttachInstrumentation(arguments, createdObject, configurationSource, reflectionCache);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00009D74 File Offset: 0x00008D74
		public void AttachInstrumentation(string instanceName, object createdObject, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			InstrumentationAttachmentStrategy.ArgumentGenerator arguments = new InstrumentationAttachmentStrategy.ArgumentGenerator(instanceName);
			this.AttachInstrumentation(arguments, createdObject, configurationSource, reflectionCache);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00009D94 File Offset: 0x00008D94
		private void AttachInstrumentation(InstrumentationAttachmentStrategy.ArgumentGenerator arguments, object createdObject, IConfigurationSource configurationSource, ConfigurationReflectionCache reflectionCache)
		{
			InstrumentationConfigurationSection configurationSection = this.GetConfigurationSection(configurationSource);
			if (configurationSection.InstrumentationIsEntirelyDisabled)
			{
				return;
			}
			if (createdObject is IInstrumentationEventProvider)
			{
				createdObject = ((IInstrumentationEventProvider)createdObject).GetInstrumentationEventProvider();
			}
			object[] constructorArgs = arguments.ToArguments(configurationSection);
			this.BindInstrumentationTo(createdObject, constructorArgs, reflectionCache);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00009DDC File Offset: 0x00008DDC
		private void BindInstrumentationTo(object createdObject, object[] constructorArgs, ConfigurationReflectionCache reflectionCache)
		{
			IInstrumentationAttacher instrumentationAttacher = this.attacherFactory.CreateBinder(createdObject, constructorArgs, reflectionCache);
			instrumentationAttacher.BindInstrumentation();
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00009E00 File Offset: 0x00008E00
		private InstrumentationConfigurationSection GetConfigurationSection(IConfigurationSource configurationSource)
		{
			InstrumentationConfigurationSection instrumentationConfigurationSection = (InstrumentationConfigurationSection)configurationSource.GetSection("instrumentationConfiguration");
			if (instrumentationConfigurationSection == null)
			{
				instrumentationConfigurationSection = new InstrumentationConfigurationSection(false, false, false);
			}
			return instrumentationConfigurationSection;
		}

		// Token: 0x040000FF RID: 255
		private InstrumentationAttacherFactory attacherFactory = new InstrumentationAttacherFactory();

		// Token: 0x02000096 RID: 150
		private class ArgumentGenerator
		{
			// Token: 0x06000379 RID: 889 RVA: 0x00009E3E File Offset: 0x00008E3E
			public ArgumentGenerator(string instanceName)
			{
				this.instanceName = instanceName;
			}

			// Token: 0x0600037A RID: 890 RVA: 0x00009E4D File Offset: 0x00008E4D
			public ArgumentGenerator()
			{
			}

			// Token: 0x0600037B RID: 891 RVA: 0x00009E58 File Offset: 0x00008E58
			public object[] ToArguments(InstrumentationConfigurationSection configSection)
			{
				if (this.instanceName != null)
				{
					return new object[]
					{
						this.instanceName,
						configSection.PerformanceCountersEnabled,
						configSection.EventLoggingEnabled,
						configSection.WmiEnabled,
						configSection.ApplicationInstanceName
					};
				}
				return new object[]
				{
					configSection.PerformanceCountersEnabled,
					configSection.EventLoggingEnabled,
					configSection.WmiEnabled,
					configSection.ApplicationInstanceName
				};
			}

			// Token: 0x04000100 RID: 256
			private string instanceName;
		}
	}
}
