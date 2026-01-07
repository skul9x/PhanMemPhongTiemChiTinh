using System;
using Castle.Core;

namespace Castle.MicroKernel.LifecycleConcerns
{
	// Token: 0x02000027 RID: 39
	public interface ILifecycleConcern
	{
		// Token: 0x060000B1 RID: 177
		void Apply(ComponentModel model, object component);
	}
}
