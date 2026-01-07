using System;
using Castle.Core;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class GenericInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000167 RID: 359 RVA: 0x000066D6 File Offset: 0x000056D6
		public void ProcessModel(IKernel kernel, ComponentModel model)
		{
			model.RequiresGenericArguments = model.Service.IsGenericTypeDefinition;
		}
	}
}
