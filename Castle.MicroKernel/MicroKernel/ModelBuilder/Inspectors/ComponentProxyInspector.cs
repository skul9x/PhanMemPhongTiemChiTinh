using System;
using System.Configuration;
using Castle.Core;
using Castle.MicroKernel.Proxy;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class ComponentProxyInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000158 RID: 344 RVA: 0x0000625F File Offset: 0x0000525F
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			this.ReadProxyBehavior(kernel, model);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000626C File Offset: 0x0000526C
		protected virtual void ReadProxyBehavior(IKernel kernel, ComponentModel model)
		{
			ComponentProxyBehaviorAttribute componentProxyBehaviorAttribute = this.GetProxyBehaviorFromType(model.Implementation);
			if (componentProxyBehaviorAttribute == null)
			{
				componentProxyBehaviorAttribute = new ComponentProxyBehaviorAttribute();
			}
			string text = (model.Configuration != null) ? model.Configuration.Attributes["useSingleInterfaceProxy"] : null;
			string text2 = (model.Configuration != null) ? model.Configuration.Attributes["marshalByRefProxy"] : null;
			ITypeConverter typeConverter = (ITypeConverter)kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
			if (text != null)
			{
				try
				{
					componentProxyBehaviorAttribute.UseSingleInterfaceProxy = (bool)typeConverter.PerformConversion(text, typeof(bool));
				}
				catch (ConverterException inner)
				{
					throw new ConfigurationErrorsException("Could not convert attribute 'useSingleInterfaceProxy' to bool. Value is " + text, inner);
				}
			}
			if (text2 != null)
			{
				try
				{
					componentProxyBehaviorAttribute.UseMarshalByRefProxy = (bool)typeConverter.PerformConversion(text2, typeof(bool));
				}
				catch (ConverterException inner2)
				{
					throw new ConfigurationErrorsException("Could not convert attribute 'marshalByRefProxy' to bool. Value is " + text2, inner2);
				}
			}
			ComponentProxyInspector.ApplyProxyBehavior(componentProxyBehaviorAttribute, model);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006374 File Offset: 0x00005374
		protected virtual ComponentProxyBehaviorAttribute GetProxyBehaviorFromType(Type implementation)
		{
			object[] customAttributes = implementation.GetCustomAttributes(typeof(ComponentProxyBehaviorAttribute), true);
			if (customAttributes.Length != 0)
			{
				return (ComponentProxyBehaviorAttribute)customAttributes[0];
			}
			return null;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000063A4 File Offset: 0x000053A4
		private static void ApplyProxyBehavior(ComponentProxyBehaviorAttribute behavior, ComponentModel model)
		{
			if (behavior.UseSingleInterfaceProxy || behavior.UseMarshalByRefProxy)
			{
				ComponentProxyInspector.EnsureComponentRegisteredWithInterface(model);
			}
			ProxyOptions proxyOptions = ProxyUtil.ObtainProxyOptions(model, true);
			proxyOptions.UseSingleInterfaceProxy = behavior.UseSingleInterfaceProxy;
			proxyOptions.AddAdditionalInterfaces(behavior.AdditionalInterfaces);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000063E8 File Offset: 0x000053E8
		private static void EnsureComponentRegisteredWithInterface(ComponentModel model)
		{
			if (!model.Service.IsInterface)
			{
				string message = string.Format("The class {0} requested a single interface proxy, however the service {1} does not represent an interface", model.Implementation.FullName, model.Service.FullName);
				throw new ComponentRegistrationException(message);
			}
		}
	}
}
