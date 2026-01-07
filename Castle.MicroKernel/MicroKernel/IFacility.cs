using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel
{
	// Token: 0x02000015 RID: 21
	public interface IFacility
	{
		// Token: 0x06000055 RID: 85
		void Init(IKernel kernel, IConfiguration facilityConfig);

		// Token: 0x06000056 RID: 86
		void Terminate();
	}
}
