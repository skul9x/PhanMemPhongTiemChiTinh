using System;
using System.Runtime.Remoting.Activation;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.ComponentActivator;

namespace Castle.Facilities.Remoting
{
	// Token: 0x0200001F RID: 31
	public class RemoteClientActivatedActivator : DefaultComponentActivator
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00003A91 File Offset: 0x00002A91
		public RemoteClientActivatedActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003AA0 File Offset: 0x00002AA0
		protected override object Instantiate(CreationContext context)
		{
			string callsiteURL = (string)base.Model.ExtendedProperties["remoting.appuri"];
			return Activator.CreateInstance(base.Model.Implementation, null, new object[]
			{
				new UrlAttribute(callsiteURL)
			});
		}
	}
}
