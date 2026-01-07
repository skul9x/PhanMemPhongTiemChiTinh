using System;
using System.Reflection;

namespace Castle.DynamicProxy
{
	// Token: 0x0200004E RID: 78
	public interface IProxyGenerationHook
	{
		// Token: 0x060001B9 RID: 441
		bool ShouldInterceptMethod(Type type, MethodInfo memberInfo);

		// Token: 0x060001BA RID: 442
		void NonVirtualMemberNotification(Type type, MemberInfo memberInfo);

		// Token: 0x060001BB RID: 443
		void MethodsInspected();
	}
}
