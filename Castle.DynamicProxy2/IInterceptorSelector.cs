using System;
using System.Reflection;
using Castle.Core.Interceptor;

namespace Castle.DynamicProxy
{
	// Token: 0x02000052 RID: 82
	public interface IInterceptorSelector
	{
		// Token: 0x060001D0 RID: 464
		IInterceptor[] SelectInterceptors(Type type, MethodInfo method, IInterceptor[] interceptors);
	}
}
