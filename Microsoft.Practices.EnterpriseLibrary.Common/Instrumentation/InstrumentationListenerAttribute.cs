using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x02000008 RID: 8
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	public sealed class InstrumentationListenerAttribute : Attribute
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002388 File Offset: 0x00001388
		public Type ListenerType
		{
			get
			{
				return this.listenerType;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002390 File Offset: 0x00001390
		public Type ListenerBinderType
		{
			get
			{
				return this.listenerBinderType;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002398 File Offset: 0x00001398
		public InstrumentationListenerAttribute(Type listenerType)
		{
			this.listenerType = listenerType;
			this.listenerBinderType = null;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000023AE File Offset: 0x000013AE
		public InstrumentationListenerAttribute(Type listenerType, Type listenerBinderType)
		{
			this.listenerType = listenerType;
			this.listenerBinderType = listenerBinderType;
		}

		// Token: 0x0400000A RID: 10
		private Type listenerType;

		// Token: 0x0400000B RID: 11
		private Type listenerBinderType;
	}
}
