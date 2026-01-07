using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000018 RID: 24
	public abstract class ConstructorSelectorPolicyBase<TInjectionConstructorMarkerAttribute> : IConstructorSelectorPolicy, IBuilderPolicy where TInjectionConstructorMarkerAttribute : Attribute
	{
		// Token: 0x0600006D RID: 109 RVA: 0x000029B4 File Offset: 0x000019B4
		public virtual SelectedConstructor SelectConstructor(IBuilderContext context)
		{
			Type type = BuildKey.GetType(context.BuildKey);
			ConstructorInfo constructorInfo = this.FindInjectionConstructor(type) ?? this.FindLongestConstructor(type);
			if (constructorInfo != null)
			{
				return this.CreateSelectedConstructor(context, constructorInfo);
			}
			return null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000029F0 File Offset: 0x000019F0
		private SelectedConstructor CreateSelectedConstructor(IBuilderContext context, ConstructorInfo ctor)
		{
			SelectedConstructor selectedConstructor = new SelectedConstructor(ctor);
			foreach (ParameterInfo param in ctor.GetParameters())
			{
				string text = Guid.NewGuid().ToString();
				IDependencyResolverPolicy policy = this.CreateResolver(param);
				context.PersistentPolicies.Set<IDependencyResolverPolicy>(policy, text);
				DependencyResolverTrackerPolicy.TrackKey(context.PersistentPolicies, context.BuildKey, text);
				selectedConstructor.AddParameterKey(text);
			}
			return selectedConstructor;
		}

		// Token: 0x0600006F RID: 111
		protected abstract IDependencyResolverPolicy CreateResolver(ParameterInfo param);

		// Token: 0x06000070 RID: 112 RVA: 0x00002A7C File Offset: 0x00001A7C
		private ConstructorInfo FindInjectionConstructor(Type typeToConstruct)
		{
			ConstructorInfo[] array = (from ctor in Seq.Make<ConstructorInfo>(typeToConstruct.GetConstructors())
			where ctor.IsDefined(typeof(TInjectionConstructorMarkerAttribute), true)
			select ctor).ToArray();
			switch (array.Length)
			{
			case 0:
				return null;
			case 1:
				return array[0];
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.MultipleInjectionConstructors, new object[]
				{
					typeToConstruct.Name
				}));
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002AFC File Offset: 0x00001AFC
		private ConstructorInfo FindLongestConstructor(Type typeToConstruct)
		{
			ConstructorInfo[] constructors = typeToConstruct.GetConstructors();
			Array.Sort<ConstructorInfo>(constructors, new ConstructorSelectorPolicyBase<TInjectionConstructorMarkerAttribute>.ConstructorLengthComparer());
			switch (constructors.Length)
			{
			case 0:
				return null;
			case 1:
				return constructors[0];
			default:
			{
				int num = constructors[0].GetParameters().Length;
				if (constructors[1].GetParameters().Length == num)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.AmbiguousInjectionConstructor, new object[]
					{
						typeToConstruct.Name,
						num
					}));
				}
				return constructors[0];
			}
			}
		}

		// Token: 0x04000019 RID: 25
		[CompilerGenerated]
		private static Predicate<ConstructorInfo> <>9__CachedAnonymousMethodDelegate1;

		// Token: 0x02000019 RID: 25
		private class ConstructorLengthComparer : IComparer<ConstructorInfo>
		{
			// Token: 0x06000074 RID: 116 RVA: 0x00002B87 File Offset: 0x00001B87
			public int Compare(ConstructorInfo x, ConstructorInfo y)
			{
				return y.GetParameters().Length - x.GetParameters().Length;
			}
		}
	}
}
