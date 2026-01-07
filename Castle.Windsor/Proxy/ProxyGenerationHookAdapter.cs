using System;
using System.Reflection;
using Castle.DynamicProxy;
using Castle.MicroKernel.Proxy;

namespace Castle.Windsor.Proxy
{
	// Token: 0x02000029 RID: 41
	internal class ProxyGenerationHookAdapter : IProxyGenerationHook
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00004E27 File Offset: 0x00003E27
		public ProxyGenerationHookAdapter(IProxyHook hook)
		{
			if (hook == null)
			{
				throw new ArgumentNullException("hook");
			}
			this.hook = hook;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00004E44 File Offset: 0x00003E44
		bool IProxyGenerationHook.ShouldInterceptMethod(Type type, MethodInfo memberInfo)
		{
			return this.hook.ShouldInterceptMethod(type, memberInfo);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00004E53 File Offset: 0x00003E53
		void IProxyGenerationHook.NonVirtualMemberNotification(Type type, MemberInfo memberInfo)
		{
			this.hook.NonVirtualMemberNotification(type, memberInfo);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00004E62 File Offset: 0x00003E62
		void IProxyGenerationHook.MethodsInspected()
		{
			this.hook.MethodsInspected();
		}

		// Token: 0x0400003B RID: 59
		private readonly IProxyHook hook;
	}
}
