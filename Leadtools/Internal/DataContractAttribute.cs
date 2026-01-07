using System;
using System.Runtime.InteropServices;

namespace Leadtools.Internal
{
	// Token: 0x0200024D RID: 589
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum, Inherited = false, AllowMultiple = false)]
	internal sealed class DataContractAttribute : Attribute
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00004204 File Offset: 0x00003604
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00004218 File Offset: 0x00003618
		public bool IsReference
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0000422C File Offset: 0x0000362C
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00004240 File Offset: 0x00003640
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00004254 File Offset: 0x00003654
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00004268 File Offset: 0x00003668
		public string Namespace
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x040007DB RID: 2011
		private bool a;

		// Token: 0x040007DC RID: 2012
		private string a;

		// Token: 0x040007DD RID: 2013
		private string b;
	}
}
