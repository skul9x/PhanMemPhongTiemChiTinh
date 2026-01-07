using System;
using System.Collections;
using Castle.Core;
using Castle.MicroKernel.ModelBuilder.Inspectors;

namespace Castle.MicroKernel.ModelBuilder
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public class DefaultComponentModelBuilder : IComponentModelBuilder
	{
		// Token: 0x0600018A RID: 394 RVA: 0x00007000 File Offset: 0x00006000
		public DefaultComponentModelBuilder(IKernel kernel)
		{
			this.kernel = kernel;
			this.contributors = new ArrayList();
			this.InitializeContributors();
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00007020 File Offset: 0x00006020
		public ComponentModel BuildModel(string key, Type service, Type classType, IDictionary extendedProperties)
		{
			ComponentModel componentModel = new ComponentModel(key, service, classType);
			if (extendedProperties != null)
			{
				componentModel.ExtendedProperties = extendedProperties;
			}
			foreach (object obj in this.contributors)
			{
				IContributeComponentModelConstruction contributeComponentModelConstruction = (IContributeComponentModelConstruction)obj;
				contributeComponentModelConstruction.ProcessModel(this.kernel, componentModel);
			}
			return componentModel;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00007098 File Offset: 0x00006098
		public IContributeComponentModelConstruction[] Contributors
		{
			get
			{
				return (IContributeComponentModelConstruction[])this.contributors.ToArray(typeof(IContributeComponentModelConstruction));
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000070B4 File Offset: 0x000060B4
		public void AddContributor(IContributeComponentModelConstruction contributor)
		{
			this.contributors.Add(contributor);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000070C3 File Offset: 0x000060C3
		public void RemoveContributor(IContributeComponentModelConstruction contributor)
		{
			this.contributors.Remove(contributor);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000070D4 File Offset: 0x000060D4
		protected virtual void InitializeContributors()
		{
			this.AddContributor(new GenericInspector());
			this.AddContributor(new ConfigurationModelInspector());
			this.AddContributor(new LifestyleModelInspector());
			this.AddContributor(new ConstructorDependenciesModelInspector());
			this.AddContributor(new PropertiesDependenciesModelInspector());
			this.AddContributor(new LifecycleModelInspector());
			this.AddContributor(new ConfigurationParametersInspector());
			this.AddContributor(new InterceptorInspector());
			this.AddContributor(new ComponentActivatorInspector());
			this.AddContributor(new ComponentProxyInspector());
		}

		// Token: 0x04000067 RID: 103
		private readonly IKernel kernel;

		// Token: 0x04000068 RID: 104
		private readonly ArrayList contributors;
	}
}
