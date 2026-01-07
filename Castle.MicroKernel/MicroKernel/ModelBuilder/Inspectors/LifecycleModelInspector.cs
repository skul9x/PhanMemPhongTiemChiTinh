using System;
using System.ComponentModel;
using Castle.Core;
using Castle.MicroKernel.LifecycleConcerns;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x02000051 RID: 81
	[Serializable]
	public class LifecycleModelInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000170 RID: 368 RVA: 0x00006884 File Offset: 0x00005884
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			if (typeof(IInitializable).IsAssignableFrom(model.Implementation))
			{
				model.LifecycleSteps.Add(LifecycleStepType.Commission, InitializationConcern.Instance);
			}
			if (typeof(ISupportInitialize).IsAssignableFrom(model.Implementation))
			{
				model.LifecycleSteps.Add(LifecycleStepType.Commission, SupportInitializeConcern.Instance);
			}
			if (typeof(IDisposable).IsAssignableFrom(model.Implementation))
			{
				model.LifecycleSteps.Add(LifecycleStepType.Decommission, DisposalConcern.Instance);
			}
		}
	}
}
