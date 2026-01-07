using System;
using Castle.Core;

namespace Castle.MicroKernel.ModelBuilder
{
	// Token: 0x02000023 RID: 35
	public interface IContributeComponentModelConstruction
	{
		// Token: 0x06000091 RID: 145
		void ProcessModel(IKernel kernel, ComponentModel model);
	}
}
