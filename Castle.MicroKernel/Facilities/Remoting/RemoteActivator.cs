using System;
using System.Runtime.Remoting;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.ComponentActivator;

namespace Castle.Facilities.Remoting
{
	// Token: 0x0200001C RID: 28
	public class RemoteActivator : DefaultComponentActivator
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00003935 File Offset: 0x00002935
		public RemoteActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003944 File Offset: 0x00002944
		protected override object Instantiate(CreationContext context)
		{
			string url = (string)base.Model.ExtendedProperties["remoting.uri"];
			return RemotingServices.Connect(base.Model.Service, url);
		}
	}
}
