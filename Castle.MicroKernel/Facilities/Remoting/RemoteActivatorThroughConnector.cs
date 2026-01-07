using System;
using System.Runtime.Remoting;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.ComponentActivator;

namespace Castle.Facilities.Remoting
{
	// Token: 0x0200001D RID: 29
	public class RemoteActivatorThroughConnector : DefaultComponentActivator
	{
		// Token: 0x06000081 RID: 129 RVA: 0x0000397D File Offset: 0x0000297D
		public RemoteActivatorThroughConnector(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000398C File Offset: 0x0000298C
		protected override object Instantiate(CreationContext context)
		{
			string url = (string)base.Model.ExtendedProperties["remoting.uri"];
			RemotingRegistry remotingRegistry = (RemotingRegistry)base.Model.ExtendedProperties["remoting.remoteregistry"];
			if (base.Model.Service.IsGenericType)
			{
				remotingRegistry.Publish(base.Model.Service);
				return RemotingServices.Connect(base.Model.Service, url);
			}
			remotingRegistry.Publish(base.Model.Name);
			return RemotingServices.Connect(base.Model.Service, url);
		}
	}
}
