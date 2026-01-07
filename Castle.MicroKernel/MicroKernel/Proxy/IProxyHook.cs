using System;
using System.Reflection;

namespace Castle.MicroKernel.Proxy
{
	// Token: 0x02000058 RID: 88
	public interface IProxyHook
	{
		// Token: 0x06000192 RID: 402
		bool ShouldInterceptMethod(Type type, MethodInfo memberInfo);

		// Token: 0x06000193 RID: 403
		void NonVirtualMemberNotification(Type type, MemberInfo memberInfo);

		// Token: 0x06000194 RID: 404
		void MethodsInspected();
	}
}
