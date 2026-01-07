using System;
using Castle.Core;

namespace Castle.MicroKernel.ComponentActivator
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public abstract class AbstractComponentActivator : IComponentActivator
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020D0 File Offset: 0x000010D0
		public AbstractComponentActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction)
		{
			this.model = model;
			this.kernel = kernel;
			this.onCreation = onCreation;
			this.onDestruction = onDestruction;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020F5 File Offset: 0x000010F5
		public IKernel Kernel
		{
			get
			{
				return this.kernel;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020FD File Offset: 0x000010FD
		public ComponentModel Model
		{
			get
			{
				return this.model;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002105 File Offset: 0x00001105
		public ComponentInstanceDelegate OnCreation
		{
			get
			{
				return this.onCreation;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000210D File Offset: 0x0000110D
		public ComponentInstanceDelegate OnDestruction
		{
			get
			{
				return this.onDestruction;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002118 File Offset: 0x00001118
		public virtual object Create(CreationContext context)
		{
			object obj = this.InternalCreate(context);
			this.onCreation(this.model, obj);
			return obj;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002140 File Offset: 0x00001140
		public virtual void Destroy(object instance)
		{
			this.InternalDestroy(instance);
			this.onDestruction(this.model, instance);
		}

		// Token: 0x0600000A RID: 10
		protected abstract object InternalCreate(CreationContext context);

		// Token: 0x0600000B RID: 11
		protected abstract void InternalDestroy(object instance);

		// Token: 0x04000001 RID: 1
		private IKernel kernel;

		// Token: 0x04000002 RID: 2
		private ComponentModel model;

		// Token: 0x04000003 RID: 3
		private ComponentInstanceDelegate onCreation;

		// Token: 0x04000004 RID: 4
		private ComponentInstanceDelegate onDestruction;
	}
}
