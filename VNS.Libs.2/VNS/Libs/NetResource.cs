using System;
using System.Runtime.InteropServices;

namespace VNS.Libs
{
	// Token: 0x0200005F RID: 95
	[StructLayout(LayoutKind.Sequential)]
	public class NetResource
	{
		// Token: 0x040002BE RID: 702
		public ResourceScope Scope;

		// Token: 0x040002BF RID: 703
		public ResourceType ResourceType;

		// Token: 0x040002C0 RID: 704
		public ResourceDisplaytype DisplayType;

		// Token: 0x040002C1 RID: 705
		public int Usage;

		// Token: 0x040002C2 RID: 706
		public string LocalName;

		// Token: 0x040002C3 RID: 707
		public string RemoteName;

		// Token: 0x040002C4 RID: 708
		public string Comment;

		// Token: 0x040002C5 RID: 709
		public string Provider;
	}
}
