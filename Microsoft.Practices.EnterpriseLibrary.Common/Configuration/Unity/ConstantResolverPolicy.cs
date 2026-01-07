using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000A2 RID: 162
	public sealed class ConstantResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		// Token: 0x060003BE RID: 958 RVA: 0x0000A84B File Offset: 0x0000984B
		public ConstantResolverPolicy(object value)
		{
			this.value = value;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000A85A File Offset: 0x0000985A
		object IDependencyResolverPolicy.Resolve(IBuilderContext context)
		{
			return this.value;
		}

		// Token: 0x04000110 RID: 272
		private readonly object value;
	}
}
