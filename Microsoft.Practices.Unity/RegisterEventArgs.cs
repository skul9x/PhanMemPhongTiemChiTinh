using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200000B RID: 11
	public class RegisterEventArgs : NamedEventArgs
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00002291 File Offset: 0x00001291
		public RegisterEventArgs(Type typeFrom, Type typeTo, string name, LifetimeManager lifetimeManager) : base(name)
		{
			this.typeFrom = typeFrom;
			this.typeTo = typeTo;
			this.lifetimeManager = lifetimeManager;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022B0 File Offset: 0x000012B0
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000022B8 File Offset: 0x000012B8
		public Type TypeFrom
		{
			get
			{
				return this.typeFrom;
			}
			set
			{
				this.typeFrom = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022C1 File Offset: 0x000012C1
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022C9 File Offset: 0x000012C9
		public Type TypeTo
		{
			get
			{
				return this.typeTo;
			}
			set
			{
				this.typeTo = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022D2 File Offset: 0x000012D2
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000022DA File Offset: 0x000012DA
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

		// Token: 0x04000005 RID: 5
		private Type typeFrom;

		// Token: 0x04000006 RID: 6
		private Type typeTo;

		// Token: 0x04000007 RID: 7
		private LifetimeManager lifetimeManager;
	}
}
