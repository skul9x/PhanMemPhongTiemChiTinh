using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200001F RID: 31
	public class LifetimeManagerFactory : ILifetimeFactoryPolicy, IBuilderPolicy
	{
		// Token: 0x060000BB RID: 187 RVA: 0x00003260 File Offset: 0x00002260
		public LifetimeManagerFactory(ExtensionContext containerContext, Type lifetimeType)
		{
			this.containerContext = containerContext;
			this.lifetimeType = lifetimeType;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00003278 File Offset: 0x00002278
		public ILifetimePolicy CreateLifetimePolicy()
		{
			LifetimeManager lifetimeManager = (LifetimeManager)this.containerContext.Container.Resolve(this.lifetimeType);
			if (lifetimeManager is IDisposable)
			{
				this.containerContext.Lifetime.Add(lifetimeManager);
			}
			lifetimeManager.InUse = true;
			return lifetimeManager;
		}

		// Token: 0x04000020 RID: 32
		private ExtensionContext containerContext;

		// Token: 0x04000021 RID: 33
		private Type lifetimeType;
	}
}
