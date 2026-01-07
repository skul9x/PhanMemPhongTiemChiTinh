using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000B3 RID: 179
	public sealed class ReferenceCollectionResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		// Token: 0x060003F1 RID: 1009 RVA: 0x0000B5B4 File Offset: 0x0000A5B4
		public ReferenceCollectionResolverPolicy(Type collectionType, Type elementType, IEnumerable<string> keys)
		{
			this.collectionType = collectionType;
			this.elementType = elementType;
			this.keys = keys;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000B5D4 File Offset: 0x0000A5D4
		object IDependencyResolverPolicy.Resolve(IBuilderContext context)
		{
			IList list = (IList)Activator.CreateInstance(this.collectionType);
			foreach (string name in this.keys)
			{
				IBuilderContext builderContext = context.CloneForNewBuild(new NamedTypeBuildKey(this.elementType, name), null);
				list.Add(builderContext.Strategies.ExecuteBuildUp(builderContext));
			}
			return list;
		}

		// Token: 0x04000122 RID: 290
		private readonly Type collectionType;

		// Token: 0x04000123 RID: 291
		private readonly Type elementType;

		// Token: 0x04000124 RID: 292
		private readonly IEnumerable<string> keys;
	}
}
