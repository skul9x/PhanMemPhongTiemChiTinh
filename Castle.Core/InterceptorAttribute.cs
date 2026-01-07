using System;

namespace Castle.Core
{
	// Token: 0x02000007 RID: 7
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class InterceptorAttribute : Attribute
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002194 File Offset: 0x00001194
		public InterceptorAttribute(string componentKey)
		{
			this.interceptorRef = new InterceptorReference(componentKey);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000021A8 File Offset: 0x000011A8
		public InterceptorAttribute(Type interceptorType)
		{
			this.interceptorRef = new InterceptorReference(interceptorType);
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000021BC File Offset: 0x000011BC
		public InterceptorReference Interceptor
		{
			get
			{
				return this.interceptorRef;
			}
		}

		// Token: 0x04000008 RID: 8
		private InterceptorReference interceptorRef;
	}
}
