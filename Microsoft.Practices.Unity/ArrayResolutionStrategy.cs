using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000022 RID: 34
	public class ArrayResolutionStrategy : BuilderStrategy
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x0000333C File Offset: 0x0000233C
		public override void PreBuildUp(IBuilderContext context)
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(context, "context");
			Type type = BuildKey.GetType(context.BuildKey);
			if (type.IsArray && type.GetArrayRank() == 1)
			{
				Type elementType = type.GetElementType();
				MethodInfo method = ArrayResolutionStrategy.genericResolveArrayMethod.MakeGenericMethod(new Type[]
				{
					elementType
				});
				ArrayResolutionStrategy.ArrayResolver arrayResolver = (ArrayResolutionStrategy.ArrayResolver)Delegate.CreateDelegate(typeof(ArrayResolutionStrategy.ArrayResolver), method);
				context.Existing = arrayResolver(context);
				context.BuildComplete = true;
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000033BC File Offset: 0x000023BC
		private static object ResolveArray<T>(IBuilderContext context)
		{
			IUnityContainer unityContainer = BuilderContext.NewBuildUp<IUnityContainer>(context);
			List<T> list = new List<T>(unityContainer.ResolveAll<T>());
			return list.ToArray();
		}

		// Token: 0x04000024 RID: 36
		private static readonly MethodInfo genericResolveArrayMethod = typeof(ArrayResolutionStrategy).GetMethod("ResolveArray", BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.NonPublic);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000CB RID: 203
		private delegate object ArrayResolver(IBuilderContext context);
	}
}
