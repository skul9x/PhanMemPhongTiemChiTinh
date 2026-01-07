using System;
using Castle.Core;

namespace Castle.MicroKernel.Releasers
{
	// Token: 0x0200005F RID: 95
	[Serializable]
	public class LifecycledComponentsReleasePolicy : AllComponentsReleasePolicy
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x000074EC File Offset: 0x000064EC
		public override void Track(object instance, IHandler handler)
		{
			ComponentModel componentModel = handler.ComponentModel;
			if (componentModel.LifecycleSteps.HasDecommissionSteps || componentModel.LifestyleType == LifestyleType.Pooled)
			{
				base.Track(instance, handler);
			}
		}
	}
}
