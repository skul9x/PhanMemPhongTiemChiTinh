using System;
using System.IO;

namespace Aspose.Words.NS039
{
	// Token: 0x0200035F RID: 863
	internal class c000177
	{
		// Token: 0x06001EB6 RID: 7862 RVA: 0x000A68C4 File Offset: 0x000A4AC4
		internal c000177()
		{
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x000A68CC File Offset: 0x000A4ACC
		internal void m00001a(BinaryReader p0)
		{
			this.f000731 = p0.ReadUInt16();
			this.f000732 = p0.ReadUInt16();
			this.f000085 = p0.ReadUInt16();
			this.f000733 = p0.ReadUInt32();
			this.f000734 = p0.ReadUInt16();
			this.f000735 = p0.ReadUInt32();
			this.f000736 = p0.ReadUInt16();
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x000A6930 File Offset: 0x000A4B30
		internal int p0000eb
		{
			get
			{
				return (int)this.f000734;
			}
		}

		// Token: 0x040019EC RID: 6636
		private ushort f000731;

		// Token: 0x040019ED RID: 6637
		private ushort f000732;

		// Token: 0x040019EE RID: 6638
		private ushort f000085;

		// Token: 0x040019EF RID: 6639
		private uint f000733;

		// Token: 0x040019F0 RID: 6640
		private ushort f000734;

		// Token: 0x040019F1 RID: 6641
		private uint f000735;

		// Token: 0x040019F2 RID: 6642
		private ushort f000736;
	}
}
