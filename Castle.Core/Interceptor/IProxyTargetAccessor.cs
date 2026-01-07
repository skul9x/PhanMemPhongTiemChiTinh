using System;

namespace Castle.Core.Interceptor
{
	// Token: 0x02000012 RID: 18
	public interface IProxyTargetAccessor
	{
		// Token: 0x06000032 RID: 50
		object DynProxyGetTarget();

		// Token: 0x06000033 RID: 51
		IInterceptor[] GetInterceptors();
	}
}
