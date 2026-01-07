using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200002A RID: 42
	public abstract class MethodSelectorPolicyBase<TMarkerAttribute> : IMethodSelectorPolicy, IBuilderPolicy where TMarkerAttribute : Attribute
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00003E24 File Offset: 0x00002E24
		public virtual IEnumerable<SelectedMethod> SelectMethods(IBuilderContext context)
		{
			MethodSelectorPolicyBase<TMarkerAttribute>.<SelectMethods>d__0 <SelectMethods>d__ = new MethodSelectorPolicyBase<TMarkerAttribute>.<SelectMethods>d__0(-2);
			<SelectMethods>d__.<>4__this = this;
			<SelectMethods>d__.<>3__context = context;
			return <SelectMethods>d__;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003E48 File Offset: 0x00002E48
		private SelectedMethod CreateSelectedMethod(IBuilderContext context, MethodInfo method)
		{
			SelectedMethod selectedMethod = new SelectedMethod(method);
			foreach (ParameterInfo parameter in method.GetParameters())
			{
				string text = Guid.NewGuid().ToString();
				IDependencyResolverPolicy policy = this.CreateResolver(parameter);
				context.PersistentPolicies.Set<IDependencyResolverPolicy>(policy, text);
				DependencyResolverTrackerPolicy.TrackKey(context.PersistentPolicies, context.BuildKey, text);
				selectedMethod.AddParameterKey(text);
			}
			return selectedMethod;
		}

		// Token: 0x060000B8 RID: 184
		protected abstract IDependencyResolverPolicy CreateResolver(ParameterInfo parameter);
	}
}
