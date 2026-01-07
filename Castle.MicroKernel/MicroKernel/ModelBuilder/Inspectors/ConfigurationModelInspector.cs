using System;
using Castle.Core;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class ConfigurationModelInspector : IContributeComponentModelConstruction
	{
		// Token: 0x0600015E RID: 350 RVA: 0x00006434 File Offset: 0x00005434
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			IConfiguration configuration = kernel.ConfigurationStore.GetComponentConfiguration(model.Name);
			if (configuration == null)
			{
				configuration = kernel.ConfigurationStore.GetBootstrapComponentConfiguration(model.Name);
			}
			model.Configuration = configuration;
		}
	}
}
