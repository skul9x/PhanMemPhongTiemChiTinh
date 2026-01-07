using System;

namespace Castle.Windsor.Adapters.ComponentModel
{
	// Token: 0x02000005 RID: 5
	public class ContainerAdapter : ContainerWrapper
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000028B8 File Offset: 0x000018B8
		public ContainerAdapter() : this(null, null)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000028C2 File Offset: 0x000018C2
		public ContainerAdapter(IServiceProvider parentProvider) : this(null, parentProvider)
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000028CC File Offset: 0x000018CC
		public ContainerAdapter(IWindsorContainer container) : base(container, null)
		{
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000028D6 File Offset: 0x000018D6
		public ContainerAdapter(IWindsorContainer container, IServiceProvider parentProvider) : base(container, parentProvider)
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000028E0 File Offset: 0x000018E0
		protected override IWindsorContainer CreateDefaultWindsorContainer()
		{
			return new WindsorContainer();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000028E7 File Offset: 0x000018E7
		protected override void InternalDisposeContainer()
		{
			base.Container.Dispose();
		}
	}
}
