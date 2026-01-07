using System;

namespace Castle.MicroKernel.ComponentActivator
{
	// Token: 0x02000006 RID: 6
	internal struct DecomissioningResponsibilityReference
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002247 File Offset: 0x00001247
		public DecomissioningResponsibilityReference(object instance, IHandler handler)
		{
			this.instance = instance;
			this.handler = handler;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002257 File Offset: 0x00001257
		public object Instance
		{
			get
			{
				return this.instance;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000225F File Offset: 0x0000125F
		public IHandler Handler
		{
			get
			{
				return this.handler;
			}
		}

		// Token: 0x04000006 RID: 6
		private object instance;

		// Token: 0x04000007 RID: 7
		private IHandler handler;
	}
}
