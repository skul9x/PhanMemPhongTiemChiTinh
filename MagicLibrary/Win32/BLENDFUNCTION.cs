using System;
using System.Runtime.InteropServices;

namespace Crownwood.Magic.Win32
{
	// Token: 0x020000AC RID: 172
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct BLENDFUNCTION
	{
		// Token: 0x04000683 RID: 1667
		public byte BlendOp;

		// Token: 0x04000684 RID: 1668
		public byte BlendFlags;

		// Token: 0x04000685 RID: 1669
		public byte SourceConstantAlpha;

		// Token: 0x04000686 RID: 1670
		public byte AlphaFormat;
	}
}
