using System;
using System.Configuration;
using Castle.Core;
using Castle.Core.Configuration;
using Castle.MicroKernel;
using Castle.MicroKernel.Facilities;
using Castle.MicroKernel.Proxy;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.Facilities.TypedFactory
{
	// Token: 0x0200002D RID: 45
	public class TypedFactoryFacility : AbstractFacility
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x000048E0 File Offset: 0x000038E0
		public void AddTypedFactoryEntry(FactoryEntry entry)
		{
			ComponentModel componentModel = new ComponentModel(entry.Id, entry.FactoryInterface, typeof(Empty));
			componentModel.LifestyleType = LifestyleType.Singleton;
			componentModel.ExtendedProperties["typed.fac.entry"] = entry;
			componentModel.Interceptors.Add(new InterceptorReference(typeof(FactoryInterceptor)));
			ProxyOptions proxyOptions = ProxyUtil.ObtainProxyOptions(componentModel, true);
			proxyOptions.OmitTarget = true;
			base.Kernel.AddCustomComponent(componentModel);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004958 File Offset: 0x00003958
		protected override void Init()
		{
			base.Kernel.AddComponent("typed.fac.interceptor", typeof(FactoryInterceptor));
			ITypeConverter converter = (ITypeConverter)base.Kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
			this.AddFactories(base.FacilityConfig, converter);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000049A4 File Offset: 0x000039A4
		protected virtual void AddFactories(IConfiguration facilityConfig, ITypeConverter converter)
		{
			if (facilityConfig != null)
			{
				foreach (object obj in facilityConfig.Children["factories"].Children)
				{
					IConfiguration configuration = (IConfiguration)obj;
					string id = configuration.Attributes["id"];
					string creationMethod = configuration.Attributes["creation"];
					string destructionMethod = configuration.Attributes["destruction"];
					Type factoryInterface = (Type)converter.PerformConversion(configuration.Attributes["interface"], typeof(Type));
					try
					{
						this.AddTypedFactoryEntry(new FactoryEntry(id, factoryInterface, creationMethod, destructionMethod));
					}
					catch (Exception)
					{
						string message = "Invalid factory entry in configuration";
						throw new ConfigurationErrorsException(message);
					}
				}
			}
		}
	}
}
