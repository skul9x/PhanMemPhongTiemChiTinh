using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000007 RID: 7
	public abstract class UnityContainerExtension : IUnityContainerExtensionConfigurator
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002116 File Offset: 0x00001116
		public void InitializeExtension(ExtensionContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.container = context.Container;
			this.context = context;
			this.Initialize();
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000213F File Offset: 0x0000113F
		public IUnityContainer Container
		{
			get
			{
				return this.container;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002147 File Offset: 0x00001147
		protected ExtensionContext Context
		{
			get
			{
				return this.context;
			}
		}

		// Token: 0x0600000D RID: 13
		protected abstract void Initialize();

		// Token: 0x0600000E RID: 14 RVA: 0x0000214F File Offset: 0x0000114F
		public virtual void Remove()
		{
		}

		// Token: 0x04000002 RID: 2
		private IUnityContainer container;

		// Token: 0x04000003 RID: 3
		private ExtensionContext context;
	}
}
