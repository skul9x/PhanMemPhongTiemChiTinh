using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000010 RID: 16
	public class InjectedMembers : UnityContainerExtension
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002823 File Offset: 0x00001823
		protected override void Initialize()
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002825 File Offset: 0x00001825
		public InjectedMembers ConfigureInjectionFor<TTypeToInject>(params InjectionMember[] injectionMembers)
		{
			return this.ConfigureInjectionFor(typeof(TTypeToInject), null, injectionMembers);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002839 File Offset: 0x00001839
		public InjectedMembers ConfigureInjectionFor<TTypeToInject>(string name, params InjectionMember[] injectionMembers)
		{
			return this.ConfigureInjectionFor(typeof(TTypeToInject), name, injectionMembers);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000284D File Offset: 0x0000184D
		public InjectedMembers ConfigureInjectionFor(Type typeToInject, params InjectionMember[] injectionMembers)
		{
			return this.ConfigureInjectionFor(typeToInject, null, injectionMembers);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002858 File Offset: 0x00001858
		public InjectedMembers ConfigureInjectionFor(Type typeToInject, string name, params InjectionMember[] injectionMembers)
		{
			Guard.ArgumentNotNull(typeToInject, "typeToInject");
			this.ClearExistingBuildPlan(typeToInject, name);
			foreach (InjectionMember injectionMember in injectionMembers)
			{
				injectionMember.AddPolicies(typeToInject, name, base.Context.Policies);
			}
			return this;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000028A0 File Offset: 0x000018A0
		private void ClearExistingBuildPlan(Type typeToInject, string name)
		{
			NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(typeToInject, name);
			base.Context.Policies.Clear<IBuildPlanPolicy>(namedTypeBuildKey);
			DependencyResolverTrackerPolicy.RemoveResolvers(base.Context.Policies, namedTypeBuildKey);
		}
	}
}
