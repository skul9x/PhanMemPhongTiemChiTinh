using System;
using Castle.Core.Resource;
using Castle.MicroKernel;

namespace Castle.Windsor.Configuration
{
	// Token: 0x02000022 RID: 34
	public interface IConfigurationInterpreter
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000D0 RID: 208
		// (set) Token: 0x060000D1 RID: 209
		string EnvironmentName { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D2 RID: 210
		IResource Source { get; }

		// Token: 0x060000D3 RID: 211
		void ProcessResource(IResource resource, IConfigurationStore store);
	}
}
