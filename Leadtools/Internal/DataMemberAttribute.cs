using System;
using System.Runtime.InteropServices;

namespace Leadtools.Internal
{
	// Token: 0x0200024E RID: 590
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	internal sealed class DataMemberAttribute : Attribute
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00004290 File Offset: 0x00003690
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x000042A4 File Offset: 0x000036A4
		public bool EmitDefaultValue
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.a;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x000042B8 File Offset: 0x000036B8
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x000042CC File Offset: 0x000036CC
		public bool IsRequired
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.b;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x000042E0 File Offset: 0x000036E0
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x000042F4 File Offset: 0x000036F4
		public string Name
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00004308 File Offset: 0x00003708
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0000431C File Offset: 0x0000371C
		public int Order
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x040007DE RID: 2014
		private bool a;

		// Token: 0x040007DF RID: 2015
		private bool b;

		// Token: 0x040007E0 RID: 2016
		private string a;

		// Token: 0x040007E1 RID: 2017
		private int a;
	}
}
