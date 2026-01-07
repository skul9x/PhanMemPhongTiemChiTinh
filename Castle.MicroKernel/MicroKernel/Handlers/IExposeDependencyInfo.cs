using System;
using System.Collections;

namespace Castle.MicroKernel.Handlers
{
	// Token: 0x0200002F RID: 47
	public interface IExposeDependencyInfo
	{
		// Token: 0x060000D1 RID: 209
		string ObtainDependencyDetails(IList dependenciesChecked);
	}
}
