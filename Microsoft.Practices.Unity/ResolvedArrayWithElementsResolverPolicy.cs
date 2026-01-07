using System;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000029 RID: 41
	public class ResolvedArrayWithElementsResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00003570 File Offset: 0x00002570
		public ResolvedArrayWithElementsResolverPolicy(Type elementType, params IDependencyResolverPolicy[] elementPolicies)
		{
			Guard.ArgumentNotNull(elementType, "elementType");
			MethodInfo method = typeof(ResolvedArrayWithElementsResolverPolicy).GetMethod("DoResolve", BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[]
			{
				elementType
			});
			this.resolver = (ResolvedArrayWithElementsResolverPolicy.Resolver)Delegate.CreateDelegate(typeof(ResolvedArrayWithElementsResolverPolicy.Resolver), method);
			this.elementPolicies = elementPolicies;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000035D8 File Offset: 0x000025D8
		public object Resolve(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			return this.resolver(context, this.elementPolicies);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000035F8 File Offset: 0x000025F8
		private static object DoResolve<T>(IBuilderContext context, IDependencyResolverPolicy[] elementPolicies)
		{
			T[] array = new T[elementPolicies.Length];
			for (int i = 0; i < elementPolicies.Length; i++)
			{
				array[i] = (T)((object)elementPolicies[i].Resolve(context));
			}
			return array;
		}

		// Token: 0x04000028 RID: 40
		private readonly ResolvedArrayWithElementsResolverPolicy.Resolver resolver;

		// Token: 0x04000029 RID: 41
		private readonly IDependencyResolverPolicy[] elementPolicies;

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000DE RID: 222
		private delegate object Resolver(IBuilderContext context, IDependencyResolverPolicy[] elementPolicies);
	}
}
