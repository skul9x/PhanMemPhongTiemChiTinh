using System;
using System.Reflection;

namespace Castle.DynamicProxy
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class AllMethodsHook : IProxyGenerationHook
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0000929C File Offset: 0x0000829C
		public bool ShouldInterceptMethod(Type type, MethodInfo methodInfo)
		{
			return methodInfo.DeclaringType != typeof(object) && methodInfo.DeclaringType != typeof(MarshalByRefObject) && methodInfo.DeclaringType != typeof(ContextBoundObject);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000092D9 File Offset: 0x000082D9
		public void NonVirtualMemberNotification(Type type, MemberInfo memberInfo)
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000092DB File Offset: 0x000082DB
		public void MethodsInspected()
		{
		}
	}
}
