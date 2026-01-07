using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200000C RID: 12
	public class RegisterInstanceEventArgs : NamedEventArgs
	{
		// Token: 0x0600002A RID: 42 RVA: 0x000022E3 File Offset: 0x000012E3
		public RegisterInstanceEventArgs()
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000022EB File Offset: 0x000012EB
		public RegisterInstanceEventArgs(Type registeredType, object instance, string name, LifetimeManager lifetimeManager) : base(name)
		{
			this.registeredType = registeredType;
			this.instance = instance;
			this.lifetimeManager = lifetimeManager;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000230A File Offset: 0x0000130A
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002312 File Offset: 0x00001312
		public Type RegisteredType
		{
			get
			{
				return this.registeredType;
			}
			set
			{
				this.registeredType = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002E RID: 46 RVA: 0x0000231B File Offset: 0x0000131B
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002323 File Offset: 0x00001323
		public object Instance
		{
			get
			{
				return this.instance;
			}
			set
			{
				this.instance = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000232C File Offset: 0x0000132C
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002334 File Offset: 0x00001334
		public LifetimeManager LifetimeManager
		{
			get
			{
				return this.lifetimeManager;
			}
			set
			{
				this.lifetimeManager = value;
			}
		}

		// Token: 0x04000008 RID: 8
		private Type registeredType;

		// Token: 0x04000009 RID: 9
		private object instance;

		// Token: 0x0400000A RID: 10
		private LifetimeManager lifetimeManager;
	}
}
