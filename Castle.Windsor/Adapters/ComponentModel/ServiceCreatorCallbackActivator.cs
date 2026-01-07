using System;
using System.ComponentModel.Design;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.ComponentActivator;

namespace Castle.Windsor.Adapters.ComponentModel
{
	// Token: 0x02000008 RID: 8
	internal class ServiceCreatorCallbackActivator : AbstractComponentActivator
	{
		// Token: 0x06000034 RID: 52 RVA: 0x000029CE File Offset: 0x000019CE
		public ServiceCreatorCallbackActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000029DC File Offset: 0x000019DC
		protected override object InternalCreate(CreationContext context)
		{
			IServiceContainer container = (IServiceContainer)base.Model.ExtendedProperties[ServiceCreatorCallbackActivator.ServiceContainerKey];
			ServiceCreatorCallback serviceCreatorCallback = (ServiceCreatorCallback)base.Model.ExtendedProperties[ServiceCreatorCallbackActivator.ServiceCreatorCallbackKey];
			Type service = base.Model.Service;
			object obj = serviceCreatorCallback(container, service);
			if (obj != null && !obj.GetType().IsCOMObject && !service.IsAssignableFrom(obj.GetType()))
			{
				obj = null;
			}
			return obj;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002A55 File Offset: 0x00001A55
		protected override void InternalDestroy(object instance)
		{
		}

		// Token: 0x0400000B RID: 11
		public static readonly string ServiceContainerKey = "serviceContainer";

		// Token: 0x0400000C RID: 12
		public static readonly string ServiceCreatorCallbackKey = "serviceCreatorCallback";
	}
}
