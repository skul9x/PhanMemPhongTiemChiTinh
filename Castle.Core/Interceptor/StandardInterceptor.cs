using System;

namespace Castle.Core.Interceptor
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class StandardInterceptor : MarshalByRefObject, IInterceptor
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002248 File Offset: 0x00001248
		public void Intercept(IInvocation invocation)
		{
			this.PreProceed(invocation);
			invocation.Proceed();
			this.PostProceed(invocation);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000225E File Offset: 0x0000125E
		protected virtual void PreProceed(IInvocation invocation)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002260 File Offset: 0x00001260
		protected virtual void PostProceed(IInvocation invocation)
		{
		}
	}
}
