using System;
using System.Reflection;

namespace Castle.Core.Interceptor
{
	// Token: 0x02000010 RID: 16
	public interface IInvocation
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000023 RID: 35
		object Proxy { get; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000024 RID: 36
		object InvocationTarget { get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000025 RID: 37
		Type TargetType { get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000026 RID: 38
		object[] Arguments { get; }

		// Token: 0x06000027 RID: 39
		void SetArgumentValue(int index, object value);

		// Token: 0x06000028 RID: 40
		object GetArgumentValue(int index);

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000029 RID: 41
		Type[] GenericArguments { get; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002A RID: 42
		MethodInfo Method { get; }

		// Token: 0x0600002B RID: 43
		MethodInfo GetConcreteMethod();

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002C RID: 44
		MethodInfo MethodInvocationTarget { get; }

		// Token: 0x0600002D RID: 45
		MethodInfo GetConcreteMethodInvocationTarget();

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002E RID: 46
		// (set) Token: 0x0600002F RID: 47
		object ReturnValue { get; set; }

		// Token: 0x06000030 RID: 48
		void Proceed();
	}
}
