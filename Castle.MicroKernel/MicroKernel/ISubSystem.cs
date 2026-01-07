using System;

namespace Castle.MicroKernel
{
	// Token: 0x02000064 RID: 100
	public interface ISubSystem
	{
		// Token: 0x060001D0 RID: 464
		void Init(IKernel kernel);

		// Token: 0x060001D1 RID: 465
		void Terminate();
	}
}
