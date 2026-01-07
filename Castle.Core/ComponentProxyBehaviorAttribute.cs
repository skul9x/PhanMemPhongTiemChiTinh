using System;

namespace Castle.Core
{
	// Token: 0x02000005 RID: 5
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class ComponentProxyBehaviorAttribute : Attribute
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000214B File Offset: 0x0000114B
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002153 File Offset: 0x00001153
		public bool UseMarshalByRefProxy
		{
			get
			{
				return this.useMarshalByRefProxy;
			}
			set
			{
				this.useMarshalByRefProxy = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000215C File Offset: 0x0000115C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002164 File Offset: 0x00001164
		public bool UseSingleInterfaceProxy
		{
			get
			{
				return this.useSingleInterfaceProxy;
			}
			set
			{
				this.useSingleInterfaceProxy = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000216D File Offset: 0x0000116D
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002183 File Offset: 0x00001183
		public Type[] AdditionalInterfaces
		{
			get
			{
				if (this.additionalInterfaces != null)
				{
					return this.additionalInterfaces;
				}
				return Type.EmptyTypes;
			}
			set
			{
				this.additionalInterfaces = value;
			}
		}

		// Token: 0x04000005 RID: 5
		private bool useSingleInterfaceProxy;

		// Token: 0x04000006 RID: 6
		private bool useMarshalByRefProxy;

		// Token: 0x04000007 RID: 7
		private Type[] additionalInterfaces;
	}
}
