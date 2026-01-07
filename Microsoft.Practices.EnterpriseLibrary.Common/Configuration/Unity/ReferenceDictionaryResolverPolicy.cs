using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000B4 RID: 180
	public sealed class ReferenceDictionaryResolverPolicy<TDictionary, T, TKey> : IDependencyResolverPolicy, IBuilderPolicy where TDictionary : IDictionary<TKey, T>, new()
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x0000B658 File Offset: 0x0000A658
		public ReferenceDictionaryResolverPolicy(IEnumerable<KeyValuePair<string, TKey>> dependencyKeys)
		{
			this.dependencyKeys = dependencyKeys;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000B668 File Offset: 0x0000A668
		object IDependencyResolverPolicy.Resolve(IBuilderContext context)
		{
			TDictionary tdictionary = (default(TDictionary) == null) ? Activator.CreateInstance<TDictionary>() : default(TDictionary);
			foreach (KeyValuePair<string, TKey> keyValuePair in this.dependencyKeys)
			{
				IBuilderContext builderContext = context.CloneForNewBuild(NamedTypeBuildKey.Make<T>(keyValuePair.Key), null);
				T value = (T)((object)builderContext.Strategies.ExecuteBuildUp(builderContext));
				tdictionary.Add(keyValuePair.Value, value);
			}
			return tdictionary;
		}

		// Token: 0x04000125 RID: 293
		private readonly IEnumerable<KeyValuePair<string, TKey>> dependencyKeys;
	}
}
