using System;
using System.Collections;
using Castle.Core;
using Castle.MicroKernel.ModelBuilder;

namespace Castle.MicroKernel
{
	// Token: 0x02000055 RID: 85
	public interface IComponentModelBuilder
	{
		// Token: 0x06000186 RID: 390
		ComponentModel BuildModel(string key, Type service, Type classType, IDictionary extendedProperties);

		// Token: 0x06000187 RID: 391
		void AddContributor(IContributeComponentModelConstruction contributor);

		// Token: 0x06000188 RID: 392
		void RemoveContributor(IContributeComponentModelConstruction contributor);

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000189 RID: 393
		IContributeComponentModelConstruction[] Contributors { get; }
	}
}
