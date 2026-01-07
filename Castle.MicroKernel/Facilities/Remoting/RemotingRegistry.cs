using System;
using System.Collections;
using Castle.Core;
using Castle.MicroKernel;

namespace Castle.Facilities.Remoting
{
	// Token: 0x02000025 RID: 37
	public class RemotingRegistry : MarshalByRefObject, IDisposable
	{
		// Token: 0x0600009F RID: 159 RVA: 0x000042BF File Offset: 0x000032BF
		public RemotingRegistry(IKernel kernel)
		{
			this.kernel = kernel;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000042EE File Offset: 0x000032EE
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000042F1 File Offset: 0x000032F1
		public void AddComponentEntry(ComponentModel model)
		{
			if (model.Service.IsGenericType)
			{
				this.genericEntries[model.Service] = model;
				return;
			}
			this.entries[model.Name] = model;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004325 File Offset: 0x00003325
		public object CreateRemoteInstance(string key)
		{
			this.GetModel(key);
			return this.kernel[key];
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000433C File Offset: 0x0000333C
		private ComponentModel GetModel(string key)
		{
			ComponentModel componentModel = (ComponentModel)this.entries[key];
			if (componentModel == null)
			{
				throw new KernelException(string.Format("No remote/available component found for key {0}", key));
			}
			return componentModel;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004370 File Offset: 0x00003370
		public void Publish(string key)
		{
			ComponentModel model = this.GetModel(key);
			MarshalByRefObject instance = (MarshalByRefObject)this.kernel[key];
			RemoteMarshallerActivator.Marshal(instance, model);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000043A0 File Offset: 0x000033A0
		private ComponentModel GetModel(Type serviceType)
		{
			ComponentModel componentModel = (ComponentModel)this.genericEntries[serviceType];
			if (componentModel == null)
			{
				throw new KernelException(string.Format("No remote/available component found for service type {0}", serviceType));
			}
			return componentModel;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000043D4 File Offset: 0x000033D4
		public object CreateRemoteInstance(Type serviceType)
		{
			return this.kernel[serviceType];
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000043E4 File Offset: 0x000033E4
		public void Publish(Type serviceType)
		{
			ComponentModel model = this.GetModel(serviceType);
			MarshalByRefObject instance = (MarshalByRefObject)this.kernel[serviceType];
			RemoteMarshallerActivator.Marshal(instance, model);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004412 File Offset: 0x00003412
		public void Dispose()
		{
			this.entries.Clear();
			this.genericEntries.Clear();
		}

		// Token: 0x0400002D RID: 45
		private readonly IKernel kernel;

		// Token: 0x0400002E RID: 46
		private readonly IDictionary entries = Hashtable.Synchronized(new Hashtable());

		// Token: 0x0400002F RID: 47
		private readonly IDictionary genericEntries = Hashtable.Synchronized(new Hashtable());
	}
}
