using System;
using Castle.Core;
using Castle.Core.Configuration;
using Castle.MicroKernel.Facilities;

namespace Castle.Facilities.FactorySupport
{
	// Token: 0x0200001B RID: 27
	public class FactorySupportFacility : AbstractFacility
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00003710 File Offset: 0x00002710
		protected override void Init()
		{
			base.Kernel.ComponentModelCreated += this.Kernel_ComponentModelCreated;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000372C File Offset: 0x0000272C
		private void Kernel_ComponentModelCreated(ComponentModel model)
		{
			if (model.Configuration == null)
			{
				return;
			}
			string text = model.Configuration.Attributes["instance-accessor"];
			string text2 = model.Configuration.Attributes["factoryId"];
			string text3 = model.Configuration.Attributes["factoryCreate"];
			if ((text2 != null && text3 == null) || (text2 == null && text3 != null))
			{
				string message = string.Format("When a factoryId is specified, you must specify the factoryCreate (which is the method to be called) as well - component {0}", model.Name);
				throw new FacilityException(message);
			}
			if (text != null)
			{
				model.Constructors.Clear();
				model.ExtendedProperties.Add("instance.accessor", text);
				model.CustomComponentActivator = typeof(AccessorActivator);
				return;
			}
			if (text2 != null)
			{
				model.Constructors.Clear();
				model.ExtendedProperties.Add("factoryId", text2);
				model.ExtendedProperties.Add("factoryCreate", text3);
				model.CustomComponentActivator = typeof(FactoryActivator);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003818 File Offset: 0x00002818
		public void AddAccessor<TService, TFactory>(string serviceKey, string instanceAccessorMethod)
		{
			this.AddAccessor<TService, TFactory>(serviceKey, instanceAccessorMethod, typeof(TFactory).FullName);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003834 File Offset: 0x00002834
		public void AddAccessor<TService, TFactory>(string serviceKey, string instanceAccessorMethod, string factoryId)
		{
			IConfiguration configuration = new MutableConfiguration(serviceKey);
			configuration.Attributes["instance-accessor"] = instanceAccessorMethod;
			this.AddFactoryComponent<TService, TFactory>(configuration, factoryId, serviceKey);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003862 File Offset: 0x00002862
		public void AddFactory<TService, TFactory>(string serviceKey, string factoryCreateMethodName)
		{
			this.AddFactory<TService, TFactory>(serviceKey, factoryCreateMethodName, typeof(TFactory).FullName);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000387C File Offset: 0x0000287C
		public void AddFactory<TService, TFactory>(string serviceKey, string factoryCreateMethodName, string factoryId)
		{
			IConfiguration configuration = new MutableConfiguration(serviceKey);
			configuration.Attributes["factoryCreate"] = factoryCreateMethodName;
			this.AddFactoryComponent<TService, TFactory>(configuration, factoryId, serviceKey);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000038AC File Offset: 0x000028AC
		private void AddFactoryComponent<TService, TFactory>(IConfiguration cfg, string factoryId, string serviceKey)
		{
			Type typeFromHandle = typeof(TFactory);
			Type typeFromHandle2 = typeof(TService);
			this.EnsureFactoryIsRegistered(factoryId, typeFromHandle);
			ComponentModel componentModel = base.Kernel.ComponentModelBuilder.BuildModel(serviceKey, typeFromHandle2, typeFromHandle, null);
			cfg.Attributes["factoryId"] = factoryId;
			componentModel.Configuration = cfg;
			base.Kernel.AddCustomComponent(componentModel);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003910 File Offset: 0x00002910
		private void EnsureFactoryIsRegistered(string factoryId, Type factoryType)
		{
			if (!base.Kernel.HasComponent(factoryType))
			{
				base.Kernel.AddComponent(factoryId, factoryType);
			}
		}
	}
}
