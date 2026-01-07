using System;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.ComponentActivator;

namespace Castle.Facilities.Remoting
{
	// Token: 0x0200001E RID: 30
	public class RemoteActivatorThroughRegistry : DefaultComponentActivator
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00003A26 File Offset: 0x00002A26
		public RemoteActivatorThroughRegistry(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003A34 File Offset: 0x00002A34
		protected override object Instantiate(CreationContext context)
		{
			RemotingRegistry remotingRegistry = (RemotingRegistry)base.Model.ExtendedProperties["remoting.remoteregistry"];
			if (base.Model.Service.IsGenericType)
			{
				return remotingRegistry.CreateRemoteInstance(base.Model.Service);
			}
			return remotingRegistry.CreateRemoteInstance(base.Model.Name);
		}
	}
}
