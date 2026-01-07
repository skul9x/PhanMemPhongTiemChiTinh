using System;
using Castle.Core;

namespace Castle.MicroKernel.ComponentActivator
{
	// Token: 0x02000008 RID: 8
	public class ExternalInstanceActivator : AbstractComponentActivator
	{
		// Token: 0x06000023 RID: 35 RVA: 0x000027D0 File Offset: 0x000017D0
		public ExternalInstanceActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000027DD File Offset: 0x000017DD
		protected override object InternalCreate(CreationContext context)
		{
			return base.Model.ExtendedProperties["instance"];
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000027F4 File Offset: 0x000017F4
		protected override void InternalDestroy(object instance)
		{
		}
	}
}
