using System;
using System.IO;

namespace Aspose.Words.NS038
{
	// Token: 0x0200035A RID: 858
	internal class c0001fc
	{
		// Token: 0x06001E94 RID: 7828 RVA: 0x000A6480 File Offset: 0x000A4680
		internal c0001fc()
		{
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x000A6494 File Offset: 0x000A4694
		internal void m00001a(BinaryReader p0)
		{
			this.f000354 = p0.ReadUInt16();
			this.f000a80 = p0.ReadUInt32();
			this.f000abc = p0.ReadUInt16();
			this.f000abd = p0.ReadUInt16();
			this.f000abe = p0.ReadUInt32();
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x000A64D4 File Offset: 0x000A46D4
		internal void m000006(BinaryWriter p0)
		{
			p0.Write(this.f000354);
			p0.Write(this.f000a80);
			p0.Write(this.f000abc);
			p0.Write(this.f000abd);
			p0.Write(this.f000abe);
		}

		// Token: 0x040019C4 RID: 6596
		public const int f0000d5 = 14;

		// Token: 0x040019C5 RID: 6597
		internal ushort f000354 = 19778;

		// Token: 0x040019C6 RID: 6598
		internal uint f000a80;

		// Token: 0x040019C7 RID: 6599
		internal ushort f000abc;

		// Token: 0x040019C8 RID: 6600
		internal ushort f000abd;

		// Token: 0x040019C9 RID: 6601
		internal uint f000abe;
	}
}
