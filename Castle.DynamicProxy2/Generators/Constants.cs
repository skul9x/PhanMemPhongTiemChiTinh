using System;
using System.Reflection;
using Castle.Core.Interceptor;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000042 RID: 66
	public abstract class Constants
	{
		// Token: 0x04000072 RID: 114
		public static ConstructorInfo AbstractInvocationConstructorWithTargetMethod = typeof(AbstractInvocation).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[]
		{
			typeof(object),
			typeof(object),
			typeof(IInterceptor[]),
			typeof(Type),
			typeof(MethodInfo),
			typeof(MethodInfo),
			typeof(object[])
		}, null);

		// Token: 0x04000073 RID: 115
		public static ConstructorInfo AbstractInvocationConstructorWithoutTargetMethod = typeof(AbstractInvocation).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[]
		{
			typeof(object),
			typeof(object),
			typeof(IInterceptor[]),
			typeof(Type),
			typeof(MethodInfo),
			typeof(object[])
		}, null);

		// Token: 0x04000074 RID: 116
		public static MethodInfo AbstractInvocationProceed = typeof(AbstractInvocation).GetMethod("Proceed", BindingFlags.Instance | BindingFlags.Public);

		// Token: 0x04000075 RID: 117
		public static MethodInfo GetMethodFromHandle1 = typeof(MethodBase).GetMethod("GetMethodFromHandle", BindingFlags.Static | BindingFlags.Public, null, new Type[]
		{
			typeof(RuntimeMethodHandle)
		}, null);

		// Token: 0x04000076 RID: 118
		public static MethodInfo GetMethodFromHandle2 = typeof(MethodBase).GetMethod("GetMethodFromHandle", BindingFlags.Static | BindingFlags.Public, null, new Type[]
		{
			typeof(RuntimeMethodHandle),
			typeof(RuntimeTypeHandle)
		}, null);
	}
}
