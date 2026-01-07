using System;
using System.Runtime.Remoting;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.ComponentActivator;

namespace Castle.Facilities.Remoting
{
	// Token: 0x02000020 RID: 32
	public class RemoteMarshallerActivator : DefaultComponentActivator
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00003AEA File Offset: 0x00002AEA
		public RemoteMarshallerActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003AF8 File Offset: 0x00002AF8
		protected override object Instantiate(CreationContext context)
		{
			object obj = base.Instantiate(context);
			RemoteMarshallerActivator.Marshal(obj, base.Model);
			return obj;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003B1C File Offset: 0x00002B1C
		internal static void Marshal(object instance, ComponentModel model)
		{
			MarshalByRefObject obj = (MarshalByRefObject)instance;
			if (!Convert.ToBoolean(model.ExtendedProperties["remoting.published"]))
			{
				string objURI = (string)model.ExtendedProperties["remoting.uri"];
				RemotingServices.Marshal(obj, objURI, model.Service);
				model.ExtendedProperties["remoting.published"] = true;
			}
		}
	}
}
