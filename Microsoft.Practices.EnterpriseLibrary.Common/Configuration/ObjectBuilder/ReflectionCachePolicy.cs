using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000087 RID: 135
	internal class ReflectionCachePolicy : IReflectionCachePolicy, IBuilderPolicy
	{
		// Token: 0x06000348 RID: 840 RVA: 0x000097B8 File Offset: 0x000087B8
		internal ReflectionCachePolicy(ConfigurationReflectionCache reflectionCache)
		{
			this.reflectionCache = reflectionCache;
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000349 RID: 841 RVA: 0x000097C7 File Offset: 0x000087C7
		public ConfigurationReflectionCache ReflectionCache
		{
			get
			{
				return this.reflectionCache;
			}
		}

		// Token: 0x040000F2 RID: 242
		private ConfigurationReflectionCache reflectionCache;
	}
}
