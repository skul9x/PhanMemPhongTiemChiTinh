using System;
using Castle.Core;

namespace Castle.MicroKernel.Lifestyle
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public abstract class AbstractLifestyleManager : ILifestyleManager, IDisposable
	{
		// Token: 0x0600012E RID: 302 RVA: 0x00005C79 File Offset: 0x00004C79
		public virtual void Init(IComponentActivator componentActivator, IKernel kernel, ComponentModel model)
		{
			this.componentActivator = componentActivator;
			this.kernel = kernel;
			this.model = model;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00005C90 File Offset: 0x00004C90
		public virtual object Resolve(CreationContext context)
		{
			return this.componentActivator.Create(context);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005C9E File Offset: 0x00004C9E
		public virtual void Release(object instance)
		{
			this.componentActivator.Destroy(instance);
		}

		// Token: 0x06000131 RID: 305
		public abstract void Dispose();

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00005CAC File Offset: 0x00004CAC
		protected IKernel Kernel
		{
			get
			{
				return this.kernel;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00005CB4 File Offset: 0x00004CB4
		protected IComponentActivator ComponentActivator
		{
			get
			{
				return this.componentActivator;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00005CBC File Offset: 0x00004CBC
		protected ComponentModel Model
		{
			get
			{
				return this.model;
			}
		}

		// Token: 0x04000053 RID: 83
		private IKernel kernel;

		// Token: 0x04000054 RID: 84
		private IComponentActivator componentActivator;

		// Token: 0x04000055 RID: 85
		private ComponentModel model;
	}
}
