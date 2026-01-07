using System;
using System.Reflection;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x0200001B RID: 27
	public interface IShimBehavior
	{
		// Token: 0x06000069 RID: 105
		bool TryGetShimMethod(MethodBase method, out Delegate shim);
	}
}
